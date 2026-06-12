using System;

namespace Jejak_Kopi.Controllers
{
    // =========================================================
    //  ENCAPSULATION: RegisterRequest menyimpan & memvalidasi
    //  seluruh input form registrasi sebelum diteruskan ke Model.
    // =========================================================
    public class RegisterRequest
    {
        private string _nama;
        private string _username;
        private string _password;
        private string _noTelepon;
        private string _email;

        public string Nama
        {
            get => _nama;
            private set => _nama = value?.Trim() ?? string.Empty;
        }

        public string Username
        {
            get => _username;
            private set => _username = value?.Trim() ?? string.Empty;
        }

        public string Password
        {
            get => _password;
            private set => _password = value?.Trim() ?? string.Empty;
        }

        public string NoTelepon
        {
            get => _noTelepon;
            private set => _noTelepon = value?.Trim() ?? string.Empty;
        }

        public string Email
        {
            get => _email;
            private set => _email = value?.Trim() ?? string.Empty;
        }

        public RegisterRequest(string nama, string username, string password,
                                string noTelepon, string email)
        {
            Nama      = nama;
            Username  = username;
            Password  = password;
            NoTelepon = noTelepon;
            Email     = email;
        }

        /// <summary>
        /// Validasi seluruh field. Mengembalikan nama field pertama yang
        /// gagal validasi beserta pesan, atau null jika semua valid.
        /// </summary>
        public (string Field, string Message) Validate()
        {
            if (string.IsNullOrWhiteSpace(Nama))
                return ("Nama", "Nama lengkap harus diisi!");

            if (string.IsNullOrWhiteSpace(Username))
                return ("Username", "Username harus diisi!");

            if (string.IsNullOrWhiteSpace(Password))
                return ("Password", "Password harus diisi!");

            if (string.IsNullOrWhiteSpace(NoTelepon))
                return ("NoTelepon", "Nomor telepon harus diisi!");

            if (string.IsNullOrWhiteSpace(Email))
                return ("Email", "Email harus diisi!");

            return (null, null);
        }

        public bool IsValid() => Validate().Field == null;
    }
}
