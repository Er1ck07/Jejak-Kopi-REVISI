using System;

namespace Jejak_Kopi.Controllers
{
    // =========================================================
    //  ENCAPSULATION: CheckoutRequest menyimpan & memvalidasi
    //  input alamat pengiriman dan metode pembayaran.
    // =========================================================
    public class CheckoutRequest
    {
        private string _noJalan;
        private string _jalan;
        private string _kecamatan;
        private string _kabupaten;

        public string NoJalan
        {
            get => _noJalan;
            private set => _noJalan = value?.Trim() ?? string.Empty;
        }

        public string Jalan
        {
            get => _jalan;
            private set => _jalan = value?.Trim() ?? string.Empty;
        }

        public string Kecamatan
        {
            get => _kecamatan;
            private set => _kecamatan = value?.Trim() ?? string.Empty;
        }

        public string Kabupaten
        {
            get => _kabupaten;
            private set => _kabupaten = value?.Trim() ?? string.Empty;
        }

        public object MetodePembayaranTerpilih { get; }

        public CheckoutRequest(string noJalan, string jalan, string kecamatan,
                                string kabupaten, object metodePembayaranTerpilih)
        {
            NoJalan = noJalan;
            Jalan = jalan;
            Kecamatan = kecamatan;
            Kabupaten = kabupaten;
            MetodePembayaranTerpilih = metodePembayaranTerpilih;
        }

        /// <summary>
        /// Validasi seluruh input. Mengembalikan pesan error, atau null jika valid.
        /// </summary>
        public string Validate()
        {
            if (string.IsNullOrEmpty(Jalan) || string.IsNullOrEmpty(Kecamatan) || string.IsNullOrEmpty(Kabupaten))
                return "Semua kolom alamat (No, Jalan, Kecamatan, Kabupaten) wajib diisi untuk tujuan pengiriman!";

            if (MetodePembayaranTerpilih == null)
                return "Silakan pilih metode pembayaran terlebih dahulu!";

            return null;
        }
    }
}
