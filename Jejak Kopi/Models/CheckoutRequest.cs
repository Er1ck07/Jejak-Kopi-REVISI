using System;

namespace Jejak_Kopi.Models
{
    public class CheckoutRequest
    {
        private readonly object? _metodePembayaranTerpilih;
        private string _noJalan = string.Empty;
        private string _jalan = string.Empty;
        private string _kecamatan = string.Empty;
        private string _kabupaten = string.Empty;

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

        public int IdMetodePembayaran { get; private set; }

        public CheckoutRequest(string noJalan, string jalan, string kecamatan,
                               string kabupaten, object? metodePembayaranTerpilih)
        {
            NoJalan = noJalan;
            Jalan = jalan;
            Kecamatan = kecamatan;
            Kabupaten = kabupaten;
            _metodePembayaranTerpilih = metodePembayaranTerpilih;
        }

        public string? Validate()
        {
            if (string.IsNullOrEmpty(NoJalan) || string.IsNullOrEmpty(Jalan) ||
                string.IsNullOrEmpty(Kecamatan) || string.IsNullOrEmpty(Kabupaten))
                return "Semua kolom alamat (No, Jalan, Kecamatan, Kabupaten) wajib diisi untuk tujuan pengiriman!";

            try
            {
                IdMetodePembayaran = Convert.ToInt32(_metodePembayaranTerpilih);
            }
            catch
            {
                return "Silakan pilih metode pembayaran terlebih dahulu!";
            }

            return IdMetodePembayaran > 0 ? null : "Silakan pilih metode pembayaran terlebih dahulu!";
        }
    }
}
