namespace ShakthiWindowsApp
{
    internal static class PasswordSecurity
    {
        public static string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        public static bool VerifyPassword(string password, string passwordHash)
        {
            return !string.IsNullOrWhiteSpace(passwordHash)
                && passwordHash.StartsWith("$2")
                && BCrypt.Net.BCrypt.Verify(password, passwordHash);
        }
    }
}
