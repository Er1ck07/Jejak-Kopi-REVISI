using System;

namespace Jejak_Kopi.Models
{
    public class KopiRequest
    {
        private readonly string _stokText;
        private readonly string _hargaText;
        private string _nama = string.Empty;
        private string _kategori = string.Empty;

        public string Nama
        {
            get => _nama;
            private set => _nama = value?.Trim() ?? string.Empty;
        }

        public decimal Stok { get; private set; }
        public int Harga { get; private set; }

        public string Kategori
        {
            get => _kategori;
            private set => _kategori = value?.Trim() ?? string.Empty;
        }

        public KopiRequest(string nama, string stokText, string hargaText, string kategori)
        {
            Nama = nama;
            _stokText = stokText?.Trim() ?? string.Empty;
            _hargaText = hargaText?.Trim() ?? string.Empty;
            Kategori = kategori;
        }

        public string? Validate()
        {
            if (string.IsNullOrWhiteSpace(Nama))
                return "Nama biji kopi harus diisi.";

            if (!decimal.TryParse(_stokText, out decimal stok))
                return "Stok harus berupa angka.";

            if (stok < 0)
                return "Stok tidak boleh negatif.";

            if (!int.TryParse(_hargaText, out int harga))
                return "Harga harus berupa angka.";

            if (harga <= 0)
                return "Harga harus lebih dari 0.";

            if (string.IsNullOrWhiteSpace(Kategori))
                return "Kategori biji kopi harus diisi.";

            Stok = stok;
            Harga = harga;
            return null;
        }
    }
}
