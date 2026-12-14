namespace TopAzureFunctions.BL.Interfaces
{
    public interface IEventSent
    {
        Task CallEvent(string Message);
    }
}
