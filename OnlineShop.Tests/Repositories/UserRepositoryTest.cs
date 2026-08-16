using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Database.Entities;
using OnlineShop.Domain.Enums;
using OnlineShop.Infrastructure.Repositories.Authentication;
using Account = OnlineShop.Database.Entities.Account;
using User = OnlineShop.Database.Entities.User;

namespace OnlineShop.Tests.Repositories
{
    public class UserRepositoryTest
    {
        [Fact]
        public async Task ActivateUserTest()
        {
            var options = CreateNewContextOptions();
            var testUserId = Guid.NewGuid();

            // 建立測試用的 DBContext 並先塞入一筆初始資料 (模擬資料庫裡已經有這個人)
            using (var arrangeContext = new DBContext(options))
            {
                var initialUserEntity = new User
                {
                    Id = testUserId,
                    Name = "Test User",
                    IsActive = false // 初始狀態為未啟用
                };
                arrangeContext.Users.Add(initialUserEntity);
                await arrangeContext.SaveChangesAsync();
            }
            // 準備傳入 Repository 的 Domain Model (這裡只需要 Id 對得上即可)
            // 假設你的 Domain User 有一個可以用來測試的建立方式，或者可以直接 Mock 傳入
            // 這裡以簡單的反向建立示意，實際需依照你的 Domain Model 實作
            var domainUser = Domain.Aggregates.Authentication.User.Load(testUserId, "Test User", "test@test.com", null, null, null, null, false, null, null);

            // ==========================================
            // 2. Act (執行階段)
            // ==========================================
            bool result;
            // 使用一個新的 DBContext 實例來執行測試，模擬真實 Request 的行為
            using (var actContext = new DBContext(options))
            {
                var repository = new UserRepository(actContext);
                result = await repository.ActivateUserAsync(domainUser);
            }
            // ==========================================
            // 3. Assert (驗證階段)
            // ==========================================
            // 驗證 1: 方法的回傳值應該要是 true
            Assert.True(result);
            // 驗證 2: 再次開啟 DBContext，檢查資料庫裡的那筆資料是否真的被改為 true 了
            using (var assertContext = new DBContext(options))
            {
                var userInDb = await assertContext.Users.FirstAsync(u => u.Id == testUserId);
                Assert.True(userInDb.IsActive);
            }
        }
        [Fact]
        public async Task ActivateUserAsync_UserDoesNotExist_ShouldThrowException()
        {
            // ==========================================
            // 1. Arrange (準備階段)
            // ==========================================
            var options = CreateNewContextOptions();
            var fakeUserId = Guid.NewGuid();

            // 注意：這次我們「不」在資料庫塞入任何資料，模擬找不到人的情況
            var domainUser = Domain.Aggregates.Authentication.User.Load(fakeUserId, "Fake User", "fake@test.com", null, null, null, null, false, null, null);
            // ==========================================
            // 2. Act & 3. Assert (執行與驗證階段)
            // ==========================================
            using (var context = new DBContext(options))
            {
                var repository = new UserRepository(context);
                // 驗證執行 ActivateUserAsync 時，是否會拋出預期的 Exception
                var exception = await Assert.ThrowsAsync<Exception>(() => repository.ActivateUserAsync(domainUser));
                // 驗證錯誤訊息是否正確
                exception.Message.Should().Contain("未找到對應使用者資訊");
            }
        }
        //[Fact]
        //public async Task CreateUserAsync() 
        //{
        //    var options = CreateNewContextOptions();
        //    var userId = Guid.NewGuid();

        //    var accountEntity = new Account();

        //    using (var arrangeContext = new DBContext(options))
        //    {
        //        var initialUserEntity = new User
        //        {
        //            Id = userId,
        //            Name = "林小朋",
        //            Email = "test@test.com",
        //            Address = "",
        //            IsActive = false,
        //            Gender = 0
        //        };
        //        arrangeContext.Users.Add(initialUserEntity);

        //        accountEntity = new Account
        //        {
        //            Account1 = "Test",
        //            Password = "Test",
        //            Provider = "Local",
        //            UserId = userId,
        //        };
        //        arrangeContext.Accounts.Add(accountEntity);
        //        await arrangeContext.SaveChangesAsync();
        //    }
        //    Domain.Aggregates.Authentication.User user;
        //    // 使用一個新的 DBContext 實例來執行測試，模擬真實 Request 的行為
        //    using (var actContext = new DBContext(options))
        //    {
        //        var repository = new UserRepository(actContext);
        //        user = await repository.GetUserByIdAsync(userId);
        //    }
        //    // ==========================================
        //    // 3. Assert (驗證階段)
        //    // ==========================================
        //    Assert.Equal(user.Id, userId);
        //    var account = user.Accounts.FirstOrDefault(x => x.Id == accountEntity.Id);
        //    account.Should().NotBeNull();       
        //}

        [Fact]
        public async Task CreateUserAsync()
        {
            var options = CreateNewContextOptions();
            var userDomain =  Domain.Aggregates.Authentication.User.RegisterWithLocalAccount
                ("林小朋", "test@test.com", "Test", "Test", "", 0, null, null);
            var generatedUserId = userDomain.Id;
            using (var actContext = new DBContext(options))
            {
                var repository = new UserRepository(actContext);
                await repository.CreateLocalUserAsync(userDomain);
            }
            Domain.Aggregates.Authentication.User user;
            using (var actContext = new DBContext(options))
            {
                var repository = new UserRepository(actContext);
                user = await repository.GetUserByIdAsync(generatedUserId);
            }
            user.Equals(userDomain);
        }

        [Fact]
        public async Task EditUserInfoAsync() 
        {
            var options = CreateNewContextOptions();
            var userId = Guid.NewGuid();
            var accountEntity = new Account();
            using (var arrangeContext = new DBContext(options))
            {
                var initialUserEntity = new User
                {
                    Id = userId,
                    Name = "林小朋",
                    Email = "test@test.com",
                    Address = "",
                    IsActive = false,
                    Gender = 0
                };
                arrangeContext.Users.Add(initialUserEntity);
                accountEntity = new Account
                {
                    Account1 = "Test",
                    Password = "Test",
                    Provider = "Local",
                    ProviderKey = "Local",
                    UserId = userId,
                };
                arrangeContext.Accounts.Add(accountEntity);
                await arrangeContext.SaveChangesAsync();
            }

            Domain.Aggregates.Authentication.User domainUser;
            Domain.Aggregates.Authentication.User editedDomainUser;

            // 使用一個新的 DBContext 實例來執行測試，模擬真實 Request 的行為
            using (var actContext = new DBContext(options))
            {
                var repository = new UserRepository(actContext);
                domainUser = await repository.GetUserByIdAsync(userId);
                domainUser.UpdateProfile("王大明", "faje@test.com", "台灣", "0978123456", DateTime.UtcNow, Gender.Female);
                await repository.EditUserInfoAsync(domainUser);
                editedDomainUser = await repository.GetUserByIdAsync(userId);
            }
            domainUser.Equals(editedDomainUser);

        }
        [Fact]
        public async Task EditUserInfoAsync_UserDoesNotExist_ShouldThrowException() 
        {
            var options = CreateNewContextOptions();
            var fakeUserId = Guid.NewGuid();
            var domainUser = Domain.Aggregates.Authentication.User.Load(fakeUserId, "Fake User", "fake@test.com", null, null, null, null, false, null, null);
            domainUser.UpdateProfile("王大明", "faje@test.com", "台灣", "0978123456", DateTime.UtcNow, Gender.Female);
            using (var actContext = new DBContext(options))
            {
                var repository = new UserRepository(actContext);
                var exception = await Assert.ThrowsAsync<Exception>(() => repository.EditUserInfoAsync(domainUser));
                exception.Message.Should().Contain("未找到對應使用者資訊");
            }
        }

        [Fact]
        public async Task EditUserAccountPasswordAsync()
        {
            var options = CreateNewContextOptions();
            var userId = Guid.NewGuid();
            var accountEntity = new Account();
            using (var arrangeContext = new DBContext(options))
            {
                var initialUserEntity = new User
                {
                    Id = userId,
                    Name = "林小朋",
                    Email = "test@test.com",
                    Address = "",
                    IsActive = false,
                    Gender = 0
                };
                arrangeContext.Users.Add(initialUserEntity);
                accountEntity = new Account
                {
                    Account1 = "Test",
                    Password = "Test",
                    Provider = "Local",
                    ProviderKey = "Local",
                    UserId = userId,
                };
                arrangeContext.Accounts.Add(accountEntity);
                await arrangeContext.SaveChangesAsync();
            }

            Domain.Aggregates.Authentication.Account domainAccount;
            Domain.Aggregates.Authentication.Account editedDomainAccount;


            using (var actContext = new DBContext(options))
            {
                var repository = new UserRepository(actContext);
                domainAccount = await repository.GetAccountByUserAccountIdAsync(accountEntity.Id);
                domainAccount.EditPassword("EditedPassword");
                await repository.EditUserAccountPasswordAsync(domainAccount);
                editedDomainAccount = await repository.GetAccountByUserAccountIdAsync(accountEntity.Id);

            }
            editedDomainAccount.Password.Equals("EditedPassword");
        }
        [Fact]
        public async Task EditUserAccountPasswordAsync_AccountDoesNotExist_ShouldThrowException()
        {
            var options = CreateNewContextOptions();
            var fakeAccountId = Guid.NewGuid();
            var fakeUserId = Guid.NewGuid();
            var domainAccount = Domain.Aggregates.Authentication.Account.Load(fakeAccountId, fakeUserId, "TEST", "TEST", "TEST", "TEST", null, null, null, null, false, null); ;
            domainAccount.EditPassword("editedPassword");
            using (var actContext = new DBContext(options))
            {
                var repository = new UserRepository(actContext);
                var exception = await Assert.ThrowsAsync<Exception>(() => repository.EditUserAccountPasswordAsync(domainAccount));
                exception.Message.Should().Contain("未找到對應帳號資訊");
            }
        }

        [Fact]
        public async Task GetUserByIdAsync()
        {
            var options = CreateNewContextOptions();
            var userId = Guid.NewGuid();
            var accountEntity = new Account();
            using (var arrangeContext = new DBContext(options))
            {
                var initialUserEntity = new User
                {
                    Id = userId,
                    Name = "林小朋",
                    Email = "test@test.com",
                    Address = "",
                    IsActive = false,
                    Gender = 0
                };
                arrangeContext.Users.Add(initialUserEntity);
                accountEntity = new Account
                {
                    Account1 = "Test",
                    Password = "Test",
                    Provider = "Local",
                    ProviderKey = "Local",
                    UserId = userId,
                };
                arrangeContext.Accounts.Add(accountEntity);
                await arrangeContext.SaveChangesAsync();
            }

            using (var actContext = new DBContext(options))
            {
                var repository = new UserRepository(actContext);
                var user = await repository.GetUserByIdAsync(userId);
                user.Should().NotBeNull();
            }

        }

        private DbContextOptions<DBContext> CreateNewContextOptions()
        {
            return new DbContextOptionsBuilder<DBContext>()
                // 使用 Guid 確保每次呼叫都產生一個全新的記憶體資料庫，避免測試互相干擾
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
        }
    }
}

   