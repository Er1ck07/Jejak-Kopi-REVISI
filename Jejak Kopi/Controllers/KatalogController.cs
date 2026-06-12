using Jejak_Kopi.Database;
using Jejak_Kopi.Models;
using System.Data;

namespace Jejak_Kopi.Controllers
{
    // =========================================================
    //  CONTROLLER LAYER (MVC)
    //  Menjembatani View "Katalog Kopi User" dengan DatabaseHelper.
    //  Semua logika (load data, validasi, tambah ke keranjang)
    //  diproses di sini — View hanya menampilkan hasil.
    // =========================================================
    public class KatalogController
    {
        private readonly DatabaseHelper _db;

        public KatalogController()
        {
            _db = new DatabaseHelper();
        }

        /// <summary>
        /// Mengambil seluruh data katalog kopi untuk ditampilkan di grid.
        /// </summary>
        public DataTable GetKatalog() => _db.GetKopiUser();

        /// <summary>
        /// Memproses penambahan item ke keranjang milik seorang pengguna.
        /// </summary>
        public TambahKeranjangResult TambahKeKeranjang(string username, TambahKeranjangRequest request)
        {
            string? validationError = request.Validate(out int kuantitas);
            if (validationError != null)
                return TambahKeranjangResult.Fail(validationError);

            User userAktif = _db.GetUserByUsername(username);
            if (userAktif == null)
                return TambahKeranjangResult.Fail("Sesi pengguna tidak valid.");

            bool berhasil = _db.TambahItemKeKeranjang(userAktif.id, request.IdKatalog, kuantitas, request.HargaSatuan);

            return berhasil
                ? TambahKeranjangResult.Ok("Biji kopi berhasil dimasukkan ke keranjang belanja!")
                : TambahKeranjangResult.Fail("Gagal memproses item.");
        }
    }

    // =========================================================
    //  ENCAPSULATION: hasil operasi tambah-ke-keranjang dibungkus
    //  agar View tidak perlu mengetahui detail proses internal.
    // =========================================================
    public class TambahKeranjangResult
    {
        public bool Success { get; }
        public string Message { get; }

        private TambahKeranjangResult(bool success, string message)
        {
            Success = success;
            Message = message;
        }

        public static TambahKeranjangResult Ok(string message) => new TambahKeranjangResult(true, message);
        public static TambahKeranjangResult Fail(string message) => new TambahKeranjangResult(false, message);
    }
}
