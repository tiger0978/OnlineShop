using OnlineShop.Domain.Enums;

namespace OnlineShop.Domain.Aggregates.Authentication
{
    public class Account 
    {
        // Identity
        public Guid Id { get; private set; }
        public Guid UserId { get; private set; } // 保留供 EF Core 關聯使用

        // 核心商業資料
        public string AccountName { get; private set; } // Entity 叫 Account1，Domain 可以改成好懂的名字
        public string Password { get; private set; }
        public string Provider { get; private set; }
        public string ProviderKey { get; private set; }

        // Token 狀態
        public string? RefreshToken { get; private set; }
        public DateTime? RefreshTokenExpiredTime { get; private set; }
        public string? ResetToken { get; private set; }
        public DateTime? ResetTokenExpiredTime { get; private set; }

        // 帳號鎖定狀態
        public bool IsLocked { get; private set; }
        public DateTime? LockedUntil { get; private set; }

        private Account() { }

        public static Account Load(
                Guid id,
                Guid userId,
                string accountName,
                string password,
                string provider,
                string providerKey,
                string? refreshToken,
                DateTime? refreshTokenExpiredTime,
                string? resetToken,
                DateTime? resetTokenExpiredTime,
                bool isLocked,
                DateTime? lockedUntil)
        {
            return new Account
            {
                Id = id,
                UserId = userId,
                AccountName = accountName,
                Password = password,
                Provider = provider,
                ProviderKey = providerKey,
                RefreshToken = refreshToken,
                RefreshTokenExpiredTime = refreshTokenExpiredTime,
                ResetToken = resetToken,
                ResetTokenExpiredTime = resetTokenExpiredTime,
                IsLocked = isLocked,
                LockedUntil = lockedUntil
            };
        }

        public void EditPassword(string password) 
        {
            Password = password;
        }

        public static Account CreateLocalAccount(Guid userId,string userAccount, string hashedPassword)
        {
            return new Account
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Provider = Enums.Provider.Local.ToString(),
                AccountName = userAccount,
                Password = hashedPassword,
            };
        }
        public static Account CreateProviderAccount(Guid userId, Provider provider, string providerKey)
        {
            return new Account
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Provider = provider.ToString(),
                ProviderKey = providerKey,
            };
        }
    }
}
