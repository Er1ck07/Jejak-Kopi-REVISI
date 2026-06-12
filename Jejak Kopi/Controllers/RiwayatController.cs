using Jejak_Kopi.Database;
using System.Data;

namespace Jejak_Kopi.Controllers
{
    // =========================================================
    //  CONTROLLER LAYER (MVC)
    //  Menjembatani View "Riwayat Transaksi" dengan DatabaseHelper.
    // =========================================================
    public class RiwayatController
    {
        private readonly DatabaseHelper _db;

        public RiwayatController()
        {
            _db = new DatabaseHelper();
        }

        /// <summary>
        /// Mengambil riwayat pesanan milik seorang pengguna berdasarkan
        /// username. Mengembalikan tabel kosong jika pengguna tidak ditemukan.
        /// </summary>
        public DataTable GetRiwayat(string username)
        {
            var user = _db.GetUserByUsername(username);
            if (user == null)
                return new DataTable();

            return _db.GetRiwayatUser(user.id);
        }
    }
}
