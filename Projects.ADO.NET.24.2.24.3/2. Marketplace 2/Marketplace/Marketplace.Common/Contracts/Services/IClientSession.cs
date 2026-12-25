namespace Marketplace.Common.Contracts.Services;

public interface IClientSession
{
    int? ClientId { get; }

    void SignIn(int clientId);

    void SignOut();

    /// <summary>Id вошедшего клиента или UnauthorizedAccessException.</summary>
    int RequireClientId();
}
