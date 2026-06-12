using Jejak_Kopi.Controllers;
using System;
using System.Windows.Forms;

namespace Jejak_Kopi
{
    // =========================================================
    //  VIEW LAYER (MVC)
    //  Dashboard_User HANYA menangani tampilan dan event UI.
    //  Semua logika diproses oleh DashboardController.
    // =========================================================
    public partial class Dashboard_User : Form
    {
        public string usern;
        private readonly FormUtama _induk;
        private readonly DashboardController _dashboardController;

        public Dashboard_User(string usern, FormUtama induk)
        {
            InitializeComponent();
            _induk = induk;
            label2.Text = usern;
            label4.Text = usern;
            this.usern = usern;
            _dashboardController = new DashboardController();
            MuatRingkasanBelanja();
        }

        /// <summary>
        /// Menampilkan ringkasan belanja ke label. Murni urusan tampilan —
        /// data & format sudah disiapkan oleh DashboardController.
        /// </summary>
        public void MuatRingkasanBelanja()
        {
            RingkasanBelanja ringkasan = _dashboardController.GetRingkasanBelanja(usern);

            label5.Text = ringkasan.GetTotalPembelianText();
            label7.Text = ringkasan.GetTotalKopiDibeliText();
        }

        private void Katalog_btn_Click(object sender, EventArgs e)
        {
            _induk?.BukaPanel(_induk.FormKatalogUser);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            _induk?.BukaPanel(_induk.FormKatalogUser);
        }

        private void Logout_btn_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private void Keranjang_btn_Click(object sender, EventArgs e)
        {
            _induk?.BukaPanel(_induk.FormKeranjang);
        }

        private void Riwayat_btn_Click(object sender, EventArgs e)
        {
            _induk.BukaPanel(_induk.FormRiwayat);
        }
    }
}
