using Jejak_Kopi.Database;
using System.Data;

namespace Jejak_Kopi.Controllers
{
    public class AdminDashboardController
    {
        private readonly DatabaseHelper _db;

        public AdminDashboardController()
        {
            _db = new DatabaseHelper();
        }

        public DataTable GetStatistikKopi() => _db.GetStat();
    }
}
