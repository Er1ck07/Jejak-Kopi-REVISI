using Jejak_Kopi.Database;
using System.Data;

namespace Jejak_Kopi.Controllers
{
    public class LaporanController
    {
        private readonly DatabaseHelper _db;

        public LaporanController()
        {
            _db = new DatabaseHelper();
        }

        public DataTable GetLaporanPesananSelesai() => _db.GetLaporanPesananSelesai();
    }
}
