using BCryptHelper = BCrypt.Net.BCrypt;

namespace OnlineShop.Shared.Bcrypt
{
    public class Cryptography
    {
        public static string Hash(string Text)
        {
            var salt = BCryptHelper.GenerateSalt();
            return BCryptHelper.HashPassword(Text, salt);
        }
        public static bool VerifyHash(string Text, string HashedText)
        {
            return BCryptHelper.Verify(Text, HashedText);
        }

    }
}
