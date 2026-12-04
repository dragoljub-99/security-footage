namespace SecurityFootage.Domain
{
    public enum ProcessingStatus
    {
        Pending,
        Processing,
        Completed,
        Failed,
        FootageNotFound,
        SasGenerationFailed
    }
}