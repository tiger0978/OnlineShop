using OnlineShop.Domain.Enums;

namespace OnlineShop.Domain.Aggregates.Authentication
{
    public class User 
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public string? Address { get; private set; }
        public DateTime? Birth { get; private set; } 
        public int? Gender { get; private set; }
        public string? Phone { get; private set; }
        public string Email { get; private set; }
        public bool IsActive { get; private set; }
        public DateTime? LastLoginAt { get; private set; }

        private readonly List<Account> _accounts = new();
        public IReadOnlyCollection<Account> Accounts => _accounts.AsReadOnly();

        private User() { }

        public static User Load(Guid id, string name, string email, string? address,
            DateTime? birth, int? gender, string? phone, bool isActive, DateTime? lastLoginAt, IEnumerable<Account> accounts)
        {
            var user = new User
            {
                Id = id,
                Name = name,
                Email = email,
                Address = address,
                Birth = birth,
                Gender = gender,
                Phone = phone,
                IsActive = isActive,
                LastLoginAt = lastLoginAt
            };
            if (accounts != null)
            {
                user._accounts.AddRange(accounts);
            }
            return user;
        }

        // 情境 A：一般信箱密碼註冊
        public static User RegisterWithLocalAccount(string name, string email,string account, string hashedPassword, 
            string address = null, Gender? gender = null, string phone = null, DateTime? birth = null)
        {
            var user = new User
            {
                Id = Guid.NewGuid(),
                Name = name,
                Email = email,
                IsActive = false,
                Address = address,
                Birth = birth,
                Gender = gender != null ? (int)gender : null,
                Phone = phone
            };
            user._accounts.Add(Account.CreateLocalAccount(user.Id, account, hashedPassword));
            return user;
        }

        // 情境 B：第三方登入(首次)註冊
        public static User RegisterWithProvider(string name, string email, Provider provider, string providerKey)
        {
            var user = new User
            {
                Id = Guid.NewGuid(),
                Name = name,
                Email = email,
                IsActive = true
            };
            user._accounts.Add(Account.CreateProviderAccount(user.Id, provider, providerKey));
            return user;
        }

        // 業務行為：綁定新的第三方帳號 (例如原本是用 Email 註冊，後來從後台綁定 Line)
        public void LinkProviderAccount(Provider provider, string providerKey)
        {
            // 業務邏輯保護：檢查是否已經綁定過同一個 Provider
            if (_accounts.Any(a => a.Provider == provider.ToString()))
            {
                throw new Exception($"此帳號已經綁定過 {provider} 了！");
            }

            _accounts.Add(Account.CreateProviderAccount(this.Id, provider, providerKey));
        }
        // 業務行為：記錄登入成功
        public void RecordLoginSuccess()
        {
            // 這裡可以放一些商業邏輯，例如發現被停權就丟出 Exception
            if (!IsActive) throw new Exception("此帳號已被停權，無法登入。");

            LastLoginAt = DateTime.UtcNow;
        }
        // 業務行為：更新個人基本資料
        public void UpdateProfile(
         string? name = null,
         string? email = null,
         string? address = null,
         string? phone = null,
         DateTime? birth = null,
         Gender? gender = null)
        {
            if (!string.IsNullOrWhiteSpace(name))
            {
                Name = name;
            }
            if (!string.IsNullOrWhiteSpace(email))
            {
                Email = email;
            }
            if (address != null)
            {
                Address = address;
            }
            if (phone != null)
            {
                Phone = phone;
            }
            if (birth.HasValue)
            {
                Birth = birth;
            }
            if (gender.HasValue)
            {
                Gender = (int)gender.Value;
            }
        }
    }
}
