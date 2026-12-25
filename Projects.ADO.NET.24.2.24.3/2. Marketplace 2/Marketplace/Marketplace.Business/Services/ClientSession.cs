using Marketplace.Common.Contracts.Services;

namespace Marketplace.Business.Services;

public class ClientSession : IClientSession
{
    public int? ClientId { get; private set; }

    public void SignIn(int clientId) => ClientId = clientId;

    public void SignOut() => ClientId = null;

    public int RequireClientId() =>
        ClientId ?? throw new UnauthorizedAccessException("Войдите в учётную запись.");
}
