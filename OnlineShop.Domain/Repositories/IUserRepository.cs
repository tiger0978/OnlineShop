using OnlineShop.Domain.Aggregates.Authentication;

namespace OnlineShop.Domain.Repositories
{
    public interface IUserRepository
    {
        Task<User> GetUserByIdAsync(Guid id);
        Task CreateLocalUserAsync(User user);
        Task EditUserInfoAsync(User user);
        Task<bool> ActivateUserAsync(User user);
        Task<bool> DeactivateUserAsync(User user);
        Task<Account> GetAccountByUserAccountIdAsync(Guid userAccountId);
        Task<bool> EditUserAccountPasswordAsync(Account account);
    }
}
