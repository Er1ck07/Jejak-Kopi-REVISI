using Jejak_Kopi.Database;
using System;
using System.Collections.Generic;
using System.Data;

namespace Jejak_Kopi.Controllers
{
    // =========================================================
    //  CONTROLLER LAYER (MVC)
    //  Menjembatani View "Checkout" dengan DatabaseHelper.
    //  Validasi alamat & metode pembayaran, serta proses
    //  penyimpanan alamat dan checkout dilakukan di sini.
    // =========================================================
    public class CheckoutController
    {
        private readonly DatabaseHelper _db;

        public CheckoutController()
        {
            _db = new DatabaseHelper();
        }

        /// <summary>
        /// Mengambil daftar metode pembayaran untuk mengisi ComboBox.
        /// </summary>
        public DataTable GetMetodePembayaran() => _db.GetMetodeTransaksi();

        /// <summary>
        /// Memproses transaksi checkout: validasi input, simpan alamat,
        /// lalu proses checkout item-item terpilih.
        /// </summary>
        public CheckoutProsesResult Proses(int idPengguna, List<int> itemPilihan, CheckoutRequest request)
        {
            string validationError = request.Validate();
            if (validationError != null)
                return CheckoutProsesResult.Fail(validationError);

            try
            {
                bool alamatTersimpan = _db.SimpanAlamat(
                    idPengguna, request.NoJalan, request.Jalan, request.Kecamatan, request.Kabupaten);

                if (!alamatTersimpan)
                    return CheckoutProsesResult.Fail(null); // pesan sudah ditampilkan oleh DatabaseHelper

                int idMetodePembayaran = Convert.ToInt32(request.MetodePembayaranTerpilih);
                bool suksesCheckout = _db.ProsesCheckoutPilihan(idPengguna, idMetodePembayaran, itemPilihan);

                return suksesCheckout
                    ? CheckoutProsesResult.Ok("Checkout Berhasil! Alamat disimpan dan pesanan Anda sedang diproses.")
                    : CheckoutProsesResult.Fail("Checkout gagal diproses.");
            }
            catch (Exception ex)
            {
                return CheckoutProsesResult.Fail("Terjadi kesalahan saat memproses transaksi: " + ex.Message);
            }
        }
    }

    // =========================================================
    //  ENCAPSULATION: hasil proses checkout dibungkus agar View
    //  hanya perlu menampilkan pesan dan menutup form jika sukses.
    // =========================================================
    public class CheckoutProsesResult
    {
        public bool Success { get; }
        public string Message { get; }

        private CheckoutProsesResult(bool success, string message)
        {
            Success = success;
            Message = message;
        }

        public static CheckoutProsesResult Ok(string message) => new CheckoutProsesResult(true, message);
        public static CheckoutProsesResult Fail(string message) => new CheckoutProsesResult(false, message);
    }
}
