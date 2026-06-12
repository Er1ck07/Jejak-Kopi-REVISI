using Jejak_Kopi.Database;

namespace Jejak_Kopi.Controllers
{
    // =========================================================
    //  CONTROLLER LAYER (MVC)
    //  Menjembatani View "Dashboard User" dengan DatabaseHelper.
    //  Mengubah data mentah dari database menjadi RingkasanBelanja
    //  yang siap ditampilkan View tanpa logika tambahan.
    // =========================================================
    public class DashboardController
    {
        private readonly DatabaseHelper _db;

        public DashboardController()
        {
            _db = new DatabaseHelper();
        }

        /// <summary>
        /// Mengambil ringkasan total belanja & total kopi yang dibeli
        /// oleh seorang pengguna.
        /// </summary>
        public RingkasanBelanja GetRingkasanBelanja(string username)
        {
            var row = _db.GetTotalBelanjaPengguna(username);

            if (row == null)
                return RingkasanBelanja.Kosong();

            long totalPembelian  = System.Convert.ToInt64(row["total_pembelian"]);
            long totalKopiDibeli = System.Convert.ToInt64(row["total_kopi_dibeli"]);

            return new RingkasanBelanja(totalPembelian, totalKopiDibeli);
        }
    }

    // =========================================================
    //  ENCAPSULATION: RingkasanBelanja membungkus data ringkasan
    //  dan menyediakan teks tampilan yang sudah diformat,
    //  sehingga View tidak perlu memformat sendiri.
    // =========================================================
    public class RingkasanBelanja
    {
        public long TotalPembelian { get; }
        public long TotalKopiDibeli { get; }

        public RingkasanBelanja(long totalPembelian, long totalKopiDibeli)
        {
            TotalPembelian = totalPembelian;
            TotalKopiDibeli = totalKopiDibeli;
        }

        public static RingkasanBelanja Kosong() => new RingkasanBelanja(0, 0);

        public string GetTotalPembelianText() => "Rp " + TotalPembelian.ToString("N0");

        public string GetTotalKopiDibeliText() => TotalKopiDibeli.ToString() + " Kg";
    }
}
