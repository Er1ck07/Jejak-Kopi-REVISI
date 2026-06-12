using System;

namespace Jejak_Kopi.Controllers
{
    // =========================================================
    //  ENCAPSULATION: LoginRequest menyimpan input dari View dan
    //  memvalidasi dirinya sendiri sebelum diproses Controller.
    // =========================================================
    public class LoginRequest
    {
        private string _username;
        private string _password;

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

        /// <summary>
        /// Validasi input. Mengembalikan pesan error, atau null jika valid.
        /// </summary>
        public string Validate()
        {
            if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(Password))
                return "Username dan password harus diisi.";

            return null;
        }
    }
}
