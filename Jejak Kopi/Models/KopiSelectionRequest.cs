using System;

namespace Jejak_Kopi.Models
{
    public class KopiSelectionRequest
    {
        private readonly object? _idValue;
        private readonly object? _namaValue;
        private readonly object? _stokValue;
        private readonly object? _hargaValue;
        private readonly object? _kategoriValue;

        public bool AdaBarisTerpilih { get; }
        public int Id { get; private set; }
        public string Nama { get; private set; } = string.Empty;
        public decimal Stok { get; private set; }
        public int Harga { get; private set; }
        public string Kategori { get; private set; } = string.Empty;

        public KopiSelectionRequest(bool adaBarisTerpilih, object? idValue, object? namaValue,
                                    object? stokValue, object? hargaValue, object? kategoriValue)
        {
            AdaBarisTerpilih = adaBarisTerpilih;
            _idValue = idValue;
            _namaValue = namaValue;
            _stokValue = stokValue;
            _hargaValue = hargaValue;
            _kategoriValue = kategoriValue;
        }

        public string? Validate()
        {
            if (!AdaBarisTerpilih)
                return "Pilih data kopi terlebih dahulu.";

            try
            {
                Id = Convert.ToInt32(_idValue);
                Nama = _namaValue?.ToString()?.Trim() ?? string.Empty;
                Stok = Convert.ToDecimal(_stokValue);
                Harga = Convert.ToInt32(_hargaValue);
                Kategori = _kategoriValue?.ToString()?.Trim() ?? string.Empty;
            }
            catch
            {
                return "Data kopi yang dipilih tidak valid.";
            }

            if (Id <= 0)
                return "ID kopi yang dipilih tidak valid.";

            KopiRequest kopi = new KopiRequest(Nama, Stok.ToString(), Harga.ToString(), Kategori);
            return kopi.Validate();
        }
    }
}
