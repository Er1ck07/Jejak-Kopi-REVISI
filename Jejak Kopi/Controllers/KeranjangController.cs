using Jejak_Kopi.Database;
using Jejak_Kopi.Models;
using System.Collections.Generic;
using System.Data;

namespace Jejak_Kopi.Controllers
{
    // =========================================================
    //  CONTROLLER LAYER (MVC)
    //  Menjembatani View "Keranjang" dengan DatabaseHelper.
    //  Validasi pemilihan item checkout dilakukan di sini,
    //  tidak di dalam event handler View.
    // =========================================================
    public class KeranjangController
    {
        private readonly DatabaseHelper _db;

        public KeranjangController()
        {
            _db = new DatabaseHelper();
        }

        /// <summary>
        /// Mengambil isi keranjang milik seorang pengguna untuk ditampilkan di grid.
        /// </summary>
        public DataTable GetKeranjang(string username) => _db.GetKeranjangByUsername(username);

        /// <summary>
        /// Memvalidasi pilihan item keranjang dan menyiapkan data
        /// yang diperlukan untuk membuka form Checkout.
        /// </summary>
        public CheckoutPrepResult SiapkanCheckout(string username, KeranjangSelectionRequest request)
        {
            string? validationError = request.Validate();
            if (validationError != null)
                return CheckoutPrepResult.Fail(validationError);

            User userAktif = _db.GetUserByUsername(username);
            if (userAktif == null)
                return CheckoutPrepResult.Fail("Sesi pengguna tidak valid.");

            return CheckoutPrepResult.Ok(userAktif.id, new List<int>(request.ItemTerpilih));
        }
    }

    // =========================================================
    //  ENCAPSULATION: hasil validasi sebelum membuka form Checkout.
    // =========================================================
    public class CheckoutPrepResult
    {
        public bool Success { get; }
        public string? Message { get; }
        public int IdPengguna { get; }
        public List<int> ItemTerpilih { get; }

        private CheckoutPrepResult(bool success, string? message, int idPengguna, List<int> itemTerpilih)
        {
            Success = success;
            Message = message;
            IdPengguna = idPengguna;
            ItemTerpilih = itemTerpilih;
        }

        public static CheckoutPrepResult Ok(int idPengguna, List<int> itemTerpilih) =>
            new CheckoutPrepResult(true, null, idPengguna, itemTerpilih);

        public static CheckoutPrepResult Fail(string message) =>
            new CheckoutPrepResult(false, message, 0, new List<int>());
    }
}
