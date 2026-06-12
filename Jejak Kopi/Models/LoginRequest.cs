namespace Jejak_Kopi.Models
{
    public class LoginRequest
    {
        private string _username = string.Empty;
        private string _password = string.Empty;

        public string Username
        {
            get => _username;
            private set => _username = value?.Trim() ?? string.Empty;
        }

        public string Password
        {
            get => _password;
            private set => _password = value ?? string.Empty;
        }

        public LoginRequest(string username, string password)
        {
            Username = username;
            Password = password;
        }

        public string? Validate()
        {
            if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(Password))
                return "Username dan password harus diisi.";

            return null;
        }
    }
}
