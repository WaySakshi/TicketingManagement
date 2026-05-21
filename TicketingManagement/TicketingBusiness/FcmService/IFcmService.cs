namespace TicketingBusiness.FcmService
{
    public interface IFcmService
    {
        Task<bool> SendPushNotificationAsync(
            string target,
            string title,
            string body,
            IDictionary<string, string>? data = null,
            bool isTopic = false,
            string? projectId = null
        );
    }
}
