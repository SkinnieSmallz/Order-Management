namespace AngularDemoAPI.Utilities
{
    public class PasswordHasher
    {
        public static string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        public static bool VerifyPassword(string password, string hash)
        {
            return BCrypt.Net.BCrypt.Verify(password, hash);
        }
    }
}

// To create the test user password hash, use:
// var hash = BCrypt.Net.BCrypt.HashPassword("Test@123");
// Insert this hash into the database for the test user
