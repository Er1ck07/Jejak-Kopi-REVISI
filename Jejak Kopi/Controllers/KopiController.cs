using Jejak_Kopi.Database;
using Jejak_Kopi.Models;
using System;
using System.Data;

namespace Jejak_Kopi.Controllers
{
    public class KopiController
    {
        private readonly DatabaseHelper _db;

        public KopiController()
        {
            _db = new DatabaseHelper();
        }

        public DataTable GetDataKopi() => _db.GetDataKopi();

        public KopiEditPrepResult SiapkanEditKopi(KopiSelectionRequest request)
        {
            string? validationError = request.Validate();
            if (validationError != null)
                return KopiEditPrepResult.Fail(validationError);

            return KopiEditPrepResult.Ok(request.Id, request.Nama, request.Stok, request.Harga, request.Kategori);
        }

        public KopiOperationResult TambahKopi(KopiRequest request)
        {
            string? validationError = request.Validate();
            if (validationError != null)
                return KopiOperationResult.Fail(validationError);

            try
            {
                bool berhasil = _db.TambahKopi(request.Nama, request.Stok, request.Harga, request.Kategori);
                return berhasil
                    ? KopiOperationResult.Ok("Data berhasil ditambahkan.")
                    : KopiOperationResult.Fail("Data gagal ditambahkan.");
            }
            catch (Exception ex)
            {
                return KopiOperationResult.Fail("Gagal menambahkan data kopi: " + ex.Message);
            }
        }

        public KopiOperationResult EditKopi(int idKatalog, KopiRequest request)
        {
            if (idKatalog <= 0)
                return KopiOperationResult.Fail("ID kopi tidak valid.");

            string? validationError = request.Validate();
            if (validationError != null)
                return KopiOperationResult.Fail(validationError);

            try
            {
                bool berhasil = _db.EditKopi(idKatalog, request.Nama, request.Stok, request.Harga, request.Kategori);
                return berhasil
                    ? KopiOperationResult.Ok("Data berhasil diupdate.")
                    : KopiOperationResult.Fail("Data gagal diupdate.");
            }
            catch (Exception ex)
            {
                return KopiOperationResult.Fail("Gagal mengupdate data kopi: " + ex.Message);
            }
        }

        public KopiOperationResult HapusKopi(int idKatalog)
        {
            if (idKatalog <= 0)
                return KopiOperationResult.Fail("ID kopi tidak valid.");

            try
            {
                bool berhasil = _db.HapusKopi(idKatalog);
                return berhasil
                    ? KopiOperationResult.Ok("Data berhasil dihapus.")
                    : KopiOperationResult.Fail("Data gagal dihapus.");
            }
            catch (Exception ex)
            {
                return KopiOperationResult.Fail("Gagal menghapus data kopi: " + ex.Message);
            }
        }
    }

    public class KopiOperationResult
    {
        public bool Success { get; }
        public string Message { get; }

        private KopiOperationResult(bool success, string message)
        {
            Success = success;
            Message = message;
        }

        public static KopiOperationResult Ok(string message) => new KopiOperationResult(true, message);
        public static KopiOperationResult Fail(string message) => new KopiOperationResult(false, message);
    }

    public class KopiEditPrepResult
    {
        public bool Success { get; }
        public string Message { get; }
        public int Id { get; }
        public string Nama { get; }
        public decimal Stok { get; }
        public int Harga { get; }
        public string Kategori { get; }

        private KopiEditPrepResult(bool success, string message, int id, string nama, decimal stok, int harga, string kategori)
        {
            Success = success;
            Message = message;
            Id = id;
            Nama = nama;
            Stok = stok;
            Harga = harga;
            Kategori = kategori;
        }

        public static KopiEditPrepResult Ok(int id, string nama, decimal stok, int harga, string kategori) =>
            new KopiEditPrepResult(true, string.Empty, id, nama, stok, harga, kategori);

        public static KopiEditPrepResult Fail(string message) =>
            new KopiEditPrepResult(false, message, 0, string.Empty, 0, 0, string.Empty);
    }
}
