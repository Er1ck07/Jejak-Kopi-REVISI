using Jejak_Kopi.Database;
using Jejak_Kopi.Models;
using System;

namespace Jejak_Kopi.Controllers
{
    // =========================================================
    //  CONTROLLER LAYER (MVC)
    //  Menjembatani View (Form Login / Form Register) dengan
    //  Model (UserBase, UserFactory) dan Database (DatabaseHelper).
    //  Tidak ada logika bisnis/validasi di dalam View — semua
    //  diproses dan divalidasi di sini atau di dalam Model/Request.
    // =========================================================
    public class AuthController
    {
        private readonly DatabaseHelper _db;

        public AuthController()
        {
            _db = new DatabaseHelper();
        }

        /// <summary>
        /// Memproses percobaan login.
        /// </summary>
        public LoginResult Login(LoginRequest request)
        {
            if (request == null)
                return LoginResult.Fail("Data login tidak valid.");

            string? validationError = request.Validate();
            if (validationError != null)
                return LoginResult.Fail(validationError);

            User legacyUser = _db.AuthenticateUser(request.Username, request.Password);
            if (legacyUser == null)
                return LoginResult.Fail("Username atau Password Salah!!");

            // POLYMORPHISM via Factory: hasilnya bisa Admin atau Pelanggan
            UserBase currentUser = UserFactory.CreateFromLegacy(legacyUser);

            return LoginResult.Ok(currentUser);
        }

        /// <summary>
        /// Memproses pendaftaran pengguna baru.
        /// </summary>
        public RegisterResult Register(RegisterRequest request)
        {
            if (request == null)
                return RegisterResult.Fail(null, "Data registrasi tidak valid.");

            var (field, message) = request.Validate();
            if (field != null)
                return RegisterResult.Fail(field, message ?? "Data registrasi tidak valid.");

            if (_db.IsUsernameExists(request.Username))
                return RegisterResult.Fail("Username", "Username sudah terdaftar! Silakan gunakan username lain.");

            User newUser = new User
            {
                is_admin = false,
                nama = request.Nama,
                username = request.Username,
                password = request.Password,
                no_telepon = request.NoTelepon,
                email = request.Email
            };

            try
            {
                var (success, dbMessage) = _db.RegisterUser(newUser);

                if (!success)
                {
                    string? focusField = null;
                    if (dbMessage.Contains("Username")) focusField = "Username";
                    else if (dbMessage.Contains("Email")) focusField = "Email";
                    else if (dbMessage.Contains("Phone")) focusField = "NoTelepon";

                    return RegisterResult.Fail(focusField, dbMessage);
                }

                return RegisterResult.Ok(dbMessage);
            }
            catch (Exception ex)
            {
                return RegisterResult.Fail(null, $"Error: {ex.Message}");
            }
        }
    }

    // =========================================================
    //  ENCAPSULATION: hasil operasi login dibungkus dalam objek
    //  hasil agar View tidak perlu tahu detail proses internal.
    // =========================================================
    public class LoginResult
    {
        public bool Success { get; }
        public string? ErrorMessage { get; }
        public UserBase? User { get; }

        private LoginResult(bool success, string? errorMessage, UserBase? user)
        {
            Success = success;
            ErrorMessage = errorMessage;
            User = user;
        }

        public static LoginResult Ok(UserBase user) => new LoginResult(true, null, user);
        public static LoginResult Fail(string message) => new LoginResult(false, message, null);
    }

    // =========================================================
    //  ENCAPSULATION: hasil operasi registrasi, termasuk field
    //  mana yang sebaiknya difokuskan jika gagal.
    // =========================================================
    public class RegisterResult
    {
        public bool Success { get; }
        public string Message { get; }
        public string? FocusField { get; }

        private RegisterResult(bool success, string message, string? focusField)
        {
            Success = success;
            Message = message;
            FocusField = focusField;
        }

        public static RegisterResult Ok(string message) => new RegisterResult(true, message, null);
        public static RegisterResult Fail(string? focusField, string message) =>
            new RegisterResult(false, message, focusField);
    }
}
