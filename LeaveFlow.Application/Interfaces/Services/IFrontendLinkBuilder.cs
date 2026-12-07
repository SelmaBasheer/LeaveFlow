namespace LeaveFlow.Application.Interfaces.Services;

// Knows where the frontend lives, so the application layer never hard-codes a URL.
public interface IFrontendLinkBuilder
{
    string SetPasswordLink(string email, string token);
}
