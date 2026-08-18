namespace FastBI.Domain.Enums;

public enum ReportRunStatus
{
    Scheduled = 1,
    Running = 2,
    Completed = 3,
    Failed = 4,
    Cancelled = 5,
    AwaitingApproval = 6
}