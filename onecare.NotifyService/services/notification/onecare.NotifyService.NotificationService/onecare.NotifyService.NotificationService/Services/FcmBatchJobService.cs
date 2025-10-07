using onecare.NotifyService.WebGateway.Models.BackgroundJobs;
using onecare.NotifyService.WebGateway.Data;
using onecare.NotifyService.WebGateway.Data.Entities;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;

namespace onecare.NotifyService.WebGateway.Services;

/// <summary>
/// FCM batch job service implementation
/// </summary>
public class FcmBatchJobService : IFcmBatchJobService
{
    private readonly ILogger<FcmBatchJobService> _logger;
    private readonly IFirebaseNotificationService _firebaseService;
    private readonly IDeliveryLogService _deliveryLogService;
    private readonly NotifyServiceDbContext _dbContext;
    
    // In a real implementation, this would be stored in database or job queue
    // For now, using in-memory storage for demonstration
    private static readonly Dictionary<string, FcmBatchJob> _jobs = new();
    private static readonly Queue<string> _pendingJobIds = new();

    public FcmBatchJobService(
        ILogger<FcmBatchJobService> logger,
        IFirebaseNotificationService firebaseService,
        IDeliveryLogService deliveryLogService,
        NotifyServiceDbContext dbContext)
    {
        _logger = logger;
        _firebaseService = firebaseService;
        _deliveryLogService = deliveryLogService;
        _dbContext = dbContext;
    }

    public async Task<string> EnqueueJobAsync(FcmBatchJob job)
    {
        try
        {
            _jobs[job.JobId] = job;
            _pendingJobIds.Enqueue(job.JobId);
            
            _logger.LogInformation("FCM batch job enqueued: {JobId} with {TokenCount} tokens", 
                job.JobId, job.FcmTokens.Count);
            
            return job.JobId;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error enqueuing FCM batch job");
            throw;
        }
    }

    public async Task<FcmJobResult> ProcessJobAsync(string jobId)
    {
        var startTime = DateTime.UtcNow;
        
        try
        {
            if (!_jobs.TryGetValue(jobId, out var job))
            {
                throw new ArgumentException($"Job {jobId} not found");
            }

            if (!job.CanProcess)
            {
                throw new InvalidOperationException($"Job {jobId} cannot be processed");
            }

            // Update job status
            job.Status = FcmJobStatus.Processing;
            job.ProcessingAttempts++;
            _jobs[jobId] = job;

            _logger.LogInformation("Processing FCM batch job: {JobId} with {TokenCount} tokens", 
                job.JobId, job.FcmTokens.Count);

            // Create notification request
            var notificationRequest = new Models.NotificationRequest
            {
                Tokens = job.FcmTokens,
                Title = job.Title,
                Body = job.Body,
                Data = job.Data,
                AndroidChannelId = job.AndroidChannelId,
                Badge = job.Badge,
                Sound = job.Sound,
                ImageUrl = job.ImageUrl
            };

            // Create delivery logs for each token
            var deliveryLogs = new List<DeliveryLog>();
            foreach (var token in job.FcmTokens)
            {
                var deliveryLog = new DeliveryLog
                {
                    InboxMessageId = job.InboxMessageId, // Will be set by ABP Event Inbox
                    UserId = Guid.TryParse(job.UserId, out var userGuid) ? userGuid : Guid.Empty,
                    FcmToken = token,
                    EventType = job.EventType,
                    Title = job.Title,
                    Body = job.Body,
                    Data = job.Data != null ? System.Text.Json.JsonSerializer.Serialize(job.Data) : null,
                    Status = DeliveryStatus.Pending,
                    BackgroundJobId = job.JobId
                };
                deliveryLogs.Add(deliveryLog);
            }

            // Save delivery logs
            foreach (var log in deliveryLogs)
            {
                await _deliveryLogService.CreateDeliveryLogAsync(log);
            }

            // Update delivery logs to in progress
            foreach (var log in deliveryLogs)
            {
                await _deliveryLogService.UpdateDeliveryStatusAsync(log.Id, DeliveryStatus.InProgress);
            }

            // Send notifications
            var result = await _firebaseService.SendNotificationAsync(notificationRequest);

            // Update delivery logs based on result
            if (result.Success)
            {
                // Update successful deliveries
                for (int i = 0; i < result.SuccessCount; i++)
                {
                    if (i < deliveryLogs.Count)
                    {
                        await _deliveryLogService.UpdateDeliveryStatusAsync(
                            deliveryLogs[i].Id, 
                            DeliveryStatus.Delivered, 
                            fcmMessageId: $"fcm_{Guid.NewGuid()}");
                    }
                }

                // Update failed deliveries
                if (result.FailedNotifications != null)
                {
                    foreach (var failedNotification in result.FailedNotifications)
                    {
                        var deliveryLog = deliveryLogs.FirstOrDefault(d => d.FcmToken == failedNotification.Token);
                        if (deliveryLog != null)
                        {
                            await _deliveryLogService.UpdateDeliveryStatusAsync(
                                deliveryLog.Id, 
                                DeliveryStatus.Failed, 
                                errorMessage: failedNotification.ErrorDescription,
                                errorCode: failedNotification.ErrorCode);
                        }
                    }
                }
            }
            else
            {
                // Mark all as failed if overall result failed
                foreach (var log in deliveryLogs)
                {
                    await _deliveryLogService.UpdateDeliveryStatusAsync(
                        log.Id, 
                        DeliveryStatus.Failed, 
                        errorMessage: result.Message);
                }
            }

            // Create job result
            var jobResult = new FcmJobResult
            {
                TotalTokens = job.FcmTokens.Count,
                SuccessCount = result.SuccessCount,
                FailureCount = result.FailureCount,
                FailedTokens = result.FailedNotifications?.Select(f => new FailedToken
                {
                    Token = f.Token,
                    ErrorCode = f.ErrorCode,
                    ErrorDescription = f.ErrorDescription,
                    ShouldRemove = f.ErrorCode.Contains("UNREGISTERED") || f.ErrorCode.Contains("INVALID")
                }).ToList() ?? new List<FailedToken>(),
                ProcessingDuration = DateTime.UtcNow - startTime,
                CompletedAt = DateTime.UtcNow,
                ErrorMessage = result.Success ? null : result.Message
            };

            // Update job status
            job.Status = result.Success ? FcmJobStatus.Completed : FcmJobStatus.Failed;
            job.Result = jobResult;
            _jobs[jobId] = job;

            // Remove invalid tokens from user devices
            await RemoveInvalidTokensAsync(jobResult.FailedTokens.Where(t => t.ShouldRemove).ToList());

            _logger.LogInformation("FCM batch job completed: {JobId}. Success: {SuccessCount}, Failed: {FailureCount}", 
                job.JobId, jobResult.SuccessCount, jobResult.FailureCount);

            return jobResult;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing FCM batch job: {JobId}", jobId);
            
            // Update job status
            if (_jobs.TryGetValue(jobId, out var job))
            {
                job.Status = FcmJobStatus.Failed;
                job.Result = new FcmJobResult
                {
                    ErrorMessage = ex.Message,
                    ProcessingDuration = DateTime.UtcNow - startTime,
                    CompletedAt = DateTime.UtcNow
                };
                _jobs[jobId] = job;
            }

            throw;
        }
    }

    public async Task<FcmBatchJob?> GetJobAsync(string jobId)
    {
        try
        {
            _jobs.TryGetValue(jobId, out var job);
            return job;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting FCM batch job: {JobId}", jobId);
            return null;
        }
    }

    public async Task<List<FcmBatchJob>> GetPendingJobsAsync(int maxJobs = 10)
    {
        try
        {
            var pendingJobs = new List<FcmBatchJob>();
            var processedIds = new List<string>();

            while (pendingJobs.Count < maxJobs && _pendingJobIds.Count > 0)
            {
                var jobId = _pendingJobIds.Dequeue();
                
                if (_jobs.TryGetValue(jobId, out var job) && job.CanProcess)
                {
                    pendingJobs.Add(job);
                }
                else
                {
                    processedIds.Add(jobId);
                }
            }

            // Re-enqueue processed IDs that are not actually pending
            foreach (var id in processedIds)
            {
                _pendingJobIds.Enqueue(id);
            }

            return pendingJobs;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting pending FCM batch jobs");
            return new List<FcmBatchJob>();
        }
    }

    public async Task<bool> UpdateJobResultAsync(string jobId, FcmJobResult result)
    {
        try
        {
            if (_jobs.TryGetValue(jobId, out var job))
            {
                job.Result = result;
                job.Status = FcmJobStatus.Completed;
                _jobs[jobId] = job;
                return true;
            }
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating FCM batch job result: {JobId}", jobId);
            return false;
        }
    }

    public async Task<int> CleanupCompletedJobsAsync(TimeSpan maxAge)
    {
        try
        {
            var cutoffTime = DateTime.UtcNow - maxAge;
            var jobsToRemove = _jobs.Values
                .Where(j => j.Status == FcmJobStatus.Completed && j.CreatedAt < cutoffTime)
                .ToList();

            foreach (var job in jobsToRemove)
            {
                _jobs.Remove(job.JobId);
            }

            _logger.LogInformation("Cleaned up {Count} completed FCM batch jobs", jobsToRemove.Count);
            return jobsToRemove.Count;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error cleaning up completed FCM batch jobs");
            return 0;
        }
    }

    private async Task RemoveInvalidTokensAsync(List<FailedToken> failedTokens)
    {
        try
        {
            foreach (var failedToken in failedTokens)
            {
                // In a real implementation, you would remove these tokens from your database
                // For now, just log them
                _logger.LogWarning("Removing invalid FCM token: {Token} - {Error}", 
                    failedToken.Token, failedToken.ErrorDescription);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error removing invalid FCM tokens");
        }
    }
}
