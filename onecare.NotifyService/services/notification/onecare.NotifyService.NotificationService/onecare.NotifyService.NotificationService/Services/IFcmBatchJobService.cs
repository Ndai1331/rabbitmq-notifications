using onecare.NotifyService.WebGateway.Models.BackgroundJobs;

namespace onecare.NotifyService.WebGateway.Services;

/// <summary>
/// Service for managing FCM batch background jobs
/// </summary>
public interface IFcmBatchJobService
{
    /// <summary>
    /// Enqueue FCM batch job
    /// </summary>
    /// <param name="job">FCM batch job</param>
    /// <returns>Job ID</returns>
    Task<string> EnqueueJobAsync(FcmBatchJob job);

    /// <summary>
    /// Process FCM batch job
    /// </summary>
    /// <param name="jobId">Job ID</param>
    /// <returns>Processing result</returns>
    Task<FcmJobResult> ProcessJobAsync(string jobId);

    /// <summary>
    /// Get job status
    /// </summary>
    /// <param name="jobId">Job ID</param>
    /// <returns>Job status</returns>
    Task<FcmBatchJob?> GetJobAsync(string jobId);

    /// <summary>
    /// Get pending jobs for processing
    /// </summary>
    /// <param name="maxJobs">Maximum number of jobs to return</param>
    /// <returns>List of pending jobs</returns>
    Task<List<FcmBatchJob>> GetPendingJobsAsync(int maxJobs = 10);

    /// <summary>
    /// Update job result
    /// </summary>
    /// <param name="jobId">Job ID</param>
    /// <param name="result">Job result</param>
    /// <returns>Success status</returns>
    Task<bool> UpdateJobResultAsync(string jobId, FcmJobResult result);

    /// <summary>
    /// Clean up completed jobs older than specified age
    /// </summary>
    /// <param name="maxAge">Maximum age of jobs to keep</param>
    /// <returns>Number of jobs cleaned up</returns>
    Task<int> CleanupCompletedJobsAsync(TimeSpan maxAge);
}
