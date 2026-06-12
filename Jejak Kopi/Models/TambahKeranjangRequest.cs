using System;

namespace Jejak_Kopi.Models
{
    public class TambahKeranjangRequest
    {
        private readonly object? _idKatalogValue;
        private readonly object? _hargaSatuanValue;

        public bool AdaBarisTerpilih { get; }
        public int IdKatalog { get; private set; }
        public int HargaSatuan { get; private set; }
        public string KuantitasText { get; }

        public TambahKeranjangRequest(bool adaBarisTerpilih, object? idKatalogValue,
                                      object? hargaSatuanValue, string kuantitasText)
        {
            AdaBarisTerpilih = adaBarisTerpilih;
            _idKatalogValue = idKatalogValue;
            _hargaSatuanValue = hargaSatuanValue;
            KuantitasText = kuantitasText?.Trim() ?? string.Empty;
        }

        public string? Validate(out int kuantitas)
        {
            kuantitas = 0;

            if (!AdaBarisTerpilih)
                return "Silakan pilih biji kopi dari tabel terlebih dahulu!";

            try
            {
                IdKatalog = Convert.ToInt32(_idKatalogValue);
                HargaSatuan = Convert.ToInt32(_hargaSatuanValue);
            }
            catch
            {
                return "Data biji kopi yang dipilih tidak valid.";
            }

            if (IdKatalog <= 0)
                return "ID katalog tidak valid.";

            if (HargaSatuan <= 0)
                return "Harga biji kopi tidak valid.";

            if (string.IsNullOrWhiteSpace(KuantitasText) || !int.TryParse(KuantitasText, out kuantitas))
                return "Silakan masukkan jumlah kuantitas yang valid (angka)!";

            if (kuantitas <= 0)
                return "Jumlah kuantitas pembelian minimal 1!";

            return null;
        }
    }
}
