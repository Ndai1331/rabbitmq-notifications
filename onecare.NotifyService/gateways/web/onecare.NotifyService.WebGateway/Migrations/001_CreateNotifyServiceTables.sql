-- Migration script for NotifyService database (DB B)
-- This script creates the necessary tables for the notification service
-- Including ABP Event Inbox tables for idempotent processing

-- ABP will automatically create Event Inbox tables when the application starts
-- These are the standard ABP Event Inbox tables:
-- - AbpInboxEvents (for idempotent event processing)
-- - AbpOutboxEvents (if we need outbox functionality)

-- Note: ABP Event Inbox tables are created automatically by the framework
-- when you configure AbpDistributedEventBusOptions with Inbox enabled

-- Create DeliveryLogs table for tracking notifications
CREATE TABLE IF NOT EXISTS "DeliveryLogs" (
    "Id" uuid NOT NULL,
    "InboxMessageId" uuid,
    "UserId" uuid NOT NULL,
    "FcmToken" character varying(500) NOT NULL,
    "DeviceId" character varying(100),
    "EventType" character varying(100) NOT NULL,
    "Title" character varying(200) NOT NULL,
    "Body" character varying(500) NOT NULL,
    "Data" text,
    "Status" integer NOT NULL,
    "FcmMessageId" character varying(100),
    "FcmStatus" character varying(50),
    "ErrorMessage" character varying(1000),
    "ErrorCode" character varying(50),
    "RetryCount" integer NOT NULL,
    "MaxRetries" integer NOT NULL,
    "AttemptedAt" timestamp with time zone,
    "CompletedAt" timestamp with time zone,
    "CreatedAt" timestamp with time zone NOT NULL,
    "LastUpdatedAt" timestamp with time zone NOT NULL,
    "ProcessingDurationMs" bigint,
    "BackgroundJobId" character varying(100),
    CONSTRAINT "PK_DeliveryLogs" PRIMARY KEY ("Id")
);

-- Create indexes for performance
CREATE INDEX IF NOT EXISTS "IX_DeliveryLogs_UserId" ON "DeliveryLogs" ("UserId");
CREATE INDEX IF NOT EXISTS "IX_DeliveryLogs_FcmToken" ON "DeliveryLogs" ("FcmToken");
CREATE INDEX IF NOT EXISTS "IX_DeliveryLogs_Status" ON "DeliveryLogs" ("Status");
CREATE INDEX IF NOT EXISTS "IX_DeliveryLogs_EventType" ON "DeliveryLogs" ("EventType");
CREATE INDEX IF NOT EXISTS "IX_DeliveryLogs_CreatedAt" ON "DeliveryLogs" ("CreatedAt");
CREATE INDEX IF NOT EXISTS "IX_DeliveryLogs_InboxMessageId" ON "DeliveryLogs" ("InboxMessageId");
CREATE INDEX IF NOT EXISTS "IX_DeliveryLogs_BackgroundJobId" ON "DeliveryLogs" ("BackgroundJobId");

-- Note: Foreign key to ABP Event Inbox will be handled by ABP framework
-- ABP creates AbpInboxEvents table automatically

-- Insert sample data for testing (optional)
-- INSERT INTO "InboxMessages" ("Id", "MessageId", "EventType", "EventData", "Status", "ProcessingAttempts", "MaxProcessingAttempts", "ReceivedAt", "CreatedAt", "LastUpdatedAt")
-- VALUES 
--     (gen_random_uuid(), 'test-message-1', 'AppointmentCreatedEvent', '{"userId":"user123","appointmentId":"apt001"}', 0, 0, 3, NOW(), NOW(), NOW());

COMMIT;
