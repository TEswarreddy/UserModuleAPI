namespace UserModuleAPI.Configurations.Context
{
    public interface IUserContext
    {
        Guid UserId { get; }
        string Email { get; }
        string IPAddress { get; }
        bool IsAuthenticated { get; }
    }
}