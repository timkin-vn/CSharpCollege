namespace Marketplace.Common.Contracts.Repositories;

public interface IAdminRepository
{
    bool IsAdmin(string login);
}
