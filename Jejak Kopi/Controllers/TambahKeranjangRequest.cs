using System;

namespace Jejak_Kopi.Controllers
{
    // =========================================================
    //  ENCAPSULATION: TambahKeranjangRequest memvalidasi pilihan
    //  katalog & input kuantitas sebelum diproses Controller.
    // =========================================================
    public class TambahKeranjangRequest
    {
        public bool AdaBarisTerpilih { get; }
        public int IdKatalog { get; }
        public int HargaSatuan { get; }
        public string KuantitasText { get; }

        public TambahKeranjangRequest(bool adaBarisTerpilih, int idKatalog, int hargaSatuan, string kuantitasText)
        {
            AdaBarisTerpilih = adaBarisTerpilih;
            IdKatalog = idKatalog;
            HargaSatuan = hargaSatuan;
            KuantitasText = kuantitasText ?? string.Empty;
        }

        /// <summary>
        /// Validasi input. Mengembalikan pesan error, atau null jika valid.
        /// Jika valid, kuantitas hasil parsing dikeluarkan lewat out parameter.
        /// </summary>
        public string Validate(out int kuantitas)
        {
            kuantitas = 0;

            if (!AdaBarisTerpilih)
                return "Silakan pilih biji kopi dari tabel terlebih dahulu!";

            if (string.IsNullOrWhiteSpace(KuantitasText) || !int.TryParse(KuantitasText, out kuantitas))
                return "Silakan masukkan jumlah kuantitas yang valid (angka)!";

            if (kuantitas <= 0)
                return "Jumlah kuantitas pembelian minimal 1!";

            return null;
        }
    }
}
