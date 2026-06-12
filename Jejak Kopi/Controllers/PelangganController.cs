using Jejak_Kopi.Database;
using System.Data;

namespace Jejak_Kopi.Controllers
{
    public class PelangganController
    {
        private readonly DatabaseHelper _db;

        public PelangganController()
        {
            _db = new DatabaseHelper();
        }

        public DataTable GetDaftarPelanggan() => _db.GetDaftarPelanggan();
    }
}
