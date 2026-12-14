namespace TopAzureFunctions.BL.Interfaces
{
    public interface ITimerFunction
    {
        Task FormAPDueDateAlert();

        Task SendReminderForDraft();

        Task OPMSyncupLEFAH();
        Task ReviewPeriodCreationTask();

        Task AdjustDocumentationReminderTask();
        Task ChangeRequestDraftReminderTask();
    }
}
