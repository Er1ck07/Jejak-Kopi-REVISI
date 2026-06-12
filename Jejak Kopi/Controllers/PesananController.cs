using Jejak_Kopi.Database;
using Jejak_Kopi.Models;
using System;
using System.Collections.Generic;
using System.Data;

namespace Jejak_Kopi.Controllers
{
    public class PesananController
    {
        private readonly DatabaseHelper _db;

        public PesananController()
        {
            _db = new DatabaseHelper();
        }

        public DataTable GetPesanan() => _db.GetPesanan();

        public IReadOnlyList<string> GetStatusOptions() => StatusPesananRequest.GetStatusOptions();

        public StatusPesananPrepResult SiapkanUbahStatus(PesananSelectionRequest request)
        {
            string? validationError = request.Validate();
            if (validationError != null)
                return StatusPesananPrepResult.Fail(validationError);

            return StatusPesananPrepResult.Ok(request.IdPesanan);
        }

        public PesananActionResult UbahStatusPesanan(StatusPesananRequest request)
        {
            string? validationError = request.Validate();
            if (validationError != null)
                return PesananActionResult.Fail(validationError);

            try
            {
                bool berhasil = _db.UbahStatusPesanan(request.IdPesanan, request.Status);
                return berhasil
                    ? PesananActionResult.Ok("Status berhasil diubah.")
                    : PesananActionResult.Fail("Status gagal diubah.");
            }
            catch (Exception ex)
            {
                return PesananActionResult.Fail("Gagal mengubah status pesanan: " + ex.Message);
            }
        }
    }

    public class PesananActionResult
    {
        public bool Success { get; }
        public string Message { get; }

        private PesananActionResult(bool success, string message)
        {
            Success = success;
            Message = message;
        }

        public static PesananActionResult Ok(string message) => new PesananActionResult(true, message);
        public static PesananActionResult Fail(string message) => new PesananActionResult(false, message);
    }

    public class StatusPesananPrepResult
    {
        public bool Success { get; }
        public string Message { get; }
        public int IdPesanan { get; }

        private StatusPesananPrepResult(bool success, string message, int idPesanan)
        {
            Success = success;
            Message = message;
            IdPesanan = idPesanan;
        }

        public static StatusPesananPrepResult Ok(int idPesanan) =>
            new StatusPesananPrepResult(true, string.Empty, idPesanan);

        public static StatusPesananPrepResult Fail(string message) =>
            new StatusPesananPrepResult(false, message, 0);
    }
}
