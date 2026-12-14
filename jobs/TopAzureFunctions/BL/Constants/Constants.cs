namespace TopAzureFunctions.BL.Constants
{
    public enum EventType
    {
        CIAM = 1,
        RollForward = 2,
        LEDataSync = 3,
        UserDataSync = 4,
        DCDataSync = 5,
        AnnualRequestQueueJob = 6,
        FAHEmailTrigger = 7,
        LEDEmailTrigger = 8,
    }

    public static class InternalAPI
    {
        public const string AdjustDocumentation_ep = "/api/v1/LegalEntity/Reminder/AdjustDocumentation";
        public const string ReviewPeriodCreation_ep = "/api/v1/AnnualRequest/MFReviewPeriodCreation";
        public const string CRDraftReminder_ep = "/api/v1/ChangeRequest/Reminder/DraftCR";
    }
}
