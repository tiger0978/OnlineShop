using Microsoft.EntityFrameworkCore;
using OnlineShop.Database.Entities;
using OnlineShop.Domain.Repositories;
using Account = OnlineShop.Domain.Aggregates.Authentication.Account;
using User = OnlineShop.Domain.Aggregates.Authentication.User;

namespace OnlineShop.Infrastructure.Repositories.Authentication
{
    public class UserRepository : IUserRepository
    {
        private readonly DBContext _db;
        public UserRepository(DBContext db)
        {
            _db = db;
        }
        public async Task<bool> ActivateUserAsync(User user)
        {
            var userEntity = await _db.Users.FirstOrDefaultAsync(u => u.Id == user.Id) ?? throw new Exception("未找到對應使用者資訊");
            userEntity.IsActive = true;
            return await _db.SaveChangesAsync() >= 1;
        }

        public async Task CreateLocalUserAsync(User user)
        {
            var userEnitiy = new Database.Entities.User 
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Address = user.Address,
                IsActive = user.IsActive,
                Birth = user.Birth,
                Phone = user.Phone,
                Gender = user.Gender
            };
            _db.Users.Add(userEnitiy);
            var account = user.Accounts.First();
            var accountEntity = new Database.Entities.Account
            {
                Account1 = account.AccountName,
                Password = account.Password,
                Provider = account.Provider,
                UserId = user.Id,
            };
            _db.Accounts.Add(accountEntity);
            await _db.SaveChangesAsync();
        }

        public async Task<bool> DeactivateUserAsync(User user)
        {
            var userEntity = await _db.Users.FirstOrDefaultAsync(u => u.Id == user.Id) ?? throw new Exception("未找到對應使用者資訊");
            userEntity.IsActive = false;
            return await _db.SaveChangesAsync() >= 1;
        }

        public async Task<bool> EditUserAccountPasswordAsync(Account account)
        {
            var accountEntity = await _db.Accounts.AsNoTracking().FirstOrDefaultAsync(x => x.Id == account.Id) ?? throw new Exception("未找到對應帳號資訊");
            _db.Entry(accountEntity).CurrentValues.SetValues(account);
            return await _db.SaveChangesAsync() >= 1;
        }

        public async Task EditUserInfoAsync(User user)
        {
            var userEntity = await _db.Users.FirstOrDefaultAsync(x=>x.Id == user.Id) ?? throw new Exception("未找到對應使用者資訊");
            userEntity.Email = user.Email ;
            userEntity.Gender = user.Gender;
            userEntity.Name = user.Name;
            userEntity.Address = user.Address;
            userEntity.Birth = user.Birth;
            await _db.SaveChangesAsync();
        }

        public async Task<Account> GetAccountByUserAccountIdAsync(Guid userAccountId)
        {
            var accountEntity = await _db.Accounts.AsNoTracking().FirstOrDefaultAsync(x => x.Id == userAccountId) ?? throw new Exception("未找到對應帳號資訊");
            return Account.Load(
                    id: accountEntity.Id,
                    userId: accountEntity.UserId,
                    accountName: accountEntity.Account1, // 把 DB 奇怪的命名對應到 Domain 好懂的命名
                    password: accountEntity.Password,
                    provider: accountEntity.Provider,
                    providerKey: accountEntity.ProviderKey,
                    refreshToken: accountEntity.RefreshToken,
                    refreshTokenExpiredTime: accountEntity.RefreshTokenExpiredTime,
                    resetToken: accountEntity.ResetToken,
                    resetTokenExpiredTime: accountEntity.ResetTokenExpiredTime,
                    isLocked: accountEntity.IsLocked ?? false, // 處理 nullable
                    lockedUntil: accountEntity.LockedUntil
            );
        }

        public async Task<User> GetUserByIdAsync(Guid id)
        {
            var userEntity = await _db.Users
                .AsNoTracking()
                .Include(u => u.Accounts)
                .FirstOrDefaultAsync(u => u.Id == id) ?? throw new Exception("未找到對應使用者資訊");

            var accountDomains = userEntity.Accounts.Select(a =>
                Account.Load(
                    id: a.Id,
                    userId: a.UserId,
                    accountName: a.Account1, // 把 DB 奇怪的命名對應到 Domain 好懂的命名
                    password: a.Password,
                    provider: a.Provider,
                    providerKey: a.ProviderKey,
                    refreshToken: a.RefreshToken,
                    refreshTokenExpiredTime: a.RefreshTokenExpiredTime,
                    resetToken: a.ResetToken,
                    resetTokenExpiredTime: a.ResetTokenExpiredTime,
                    isLocked: a.IsLocked ?? false, // 處理 nullable
                    lockedUntil: a.LockedUntil
                )
            ).ToList();

            return User.Load(
                id: userEntity.Id,
                name: userEntity.Name,
                email: userEntity.Email,
                address: userEntity.Address,
                birth: userEntity.Birth,
                gender: userEntity.Gender,
                phone: userEntity.Phone,
                isActive: userEntity.IsActive ?? false,
                lastLoginAt: userEntity.LastLoginAt,
                accounts: accountDomains
            );
        }
    }
}
