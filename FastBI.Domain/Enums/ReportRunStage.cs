namespace FastBI.Domain.Enums;

public enum ReportRunStage
{
    Scheduled = 1,
    DataCollection = 2,
    DataProcessing = 3,
    Rendering = 4,
    Review = 5,
    Approved = 6,
    Delivered = 7,
    Failed = 8
}