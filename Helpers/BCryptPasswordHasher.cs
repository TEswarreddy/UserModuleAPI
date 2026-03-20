using BCrypt.Net;
namespace UserModuleAPI.Helpers
{
    public  class BCryptPasswordHasher : IPasswordHasher
    {
        private const int WorkFactor = 12; 

       
        public string HashPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Password cannot be empty.");

            return BCrypt.Net.BCrypt.HashPassword(password, WorkFactor);
        }

        
        public bool Verify(string password, string passwordHash)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Password cannot be empty.");

            if (string.IsNullOrWhiteSpace(passwordHash))
                throw new ArgumentException("Invalid password hash.");

            return BCrypt.Net.BCrypt.Verify(password, passwordHash);
        }
    }

}