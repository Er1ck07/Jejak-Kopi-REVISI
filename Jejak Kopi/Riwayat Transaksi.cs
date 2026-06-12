using Jejak_Kopi.Controllers;
using System;
using System.Data;
using System.Windows.Forms;

namespace Jejak_Kopi
{
    // =========================================================
    //  VIEW LAYER (MVC)
    //  Riwayat_Transaksi HANYA menangani tampilan dan event UI.
    //  Semua logika pengambilan data diproses oleh RiwayatController.
    // =========================================================
    public partial class Riwayat_Transaksi : Form
    {
        private readonly string usern;
        private readonly FormUtama _induk;
        private readonly RiwayatController _riwayatController;

        public Riwayat_Transaksi(string usern, FormUtama induk)
        {
            InitializeComponent();
            this.usern = usern;
            label4.Text = usern;
            _induk = induk;
            _riwayatController = new RiwayatController();
            LoadRiwayat();
        }

        /// <summary>
        /// Memuat riwayat transaksi ke dalam grid. Murni urusan tampilan —
        /// data sudah disiapkan oleh RiwayatController.
        /// </summary>
        public void LoadRiwayat()
        {
            try
            {
                DataTable dt = _riwayatController.GetRiwayat(usern);

                dataGridView1.DataSource = null;
                dataGridView1.Columns.Clear();
                dataGridView1.AutoGenerateColumns = false;

                DataGridViewTextBoxColumn coltanggalpesan = new DataGridViewTextBoxColumn();
                coltanggalpesan.DataPropertyName = "tanggal_pesanan";
                coltanggalpesan.HeaderText = "Tanggal Pesan";
                coltanggalpesan.Width = 100;
                dataGridView1.Columns.Add(coltanggalpesan);

                DataGridViewTextBoxColumn colstatus = new DataGridViewTextBoxColumn();
                colstatus.DataPropertyName = "status_pesanan";
                colstatus.HeaderText = "Status Pesanan";
                colstatus.Width = 100;
                dataGridView1.Columns.Add(colstatus);

                DataGridViewTextBoxColumn coltanggalpengiriman = new DataGridViewTextBoxColumn();
                coltanggalpengiriman.DataPropertyName = "tanggal_pengiriman";
                coltanggalpengiriman.HeaderText = "Tanggal Pengiriman";
                coltanggalpengiriman.Width = 100;
                dataGridView1.Columns.Add(coltanggalpengiriman);

                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat riwayat transaksi: " + ex.Message, "Database Error");
            }
        }

        private void Logout_btn_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private void Dashboard_btn_Click(object sender, EventArgs e)
        {
            _induk.BukaPanel(_induk.FormUser);
        }

        private void Katalog_btn_Click(object sender, EventArgs e)
        {
            _induk.BukaPanel(_induk.FormKatalogUser);
        }

        private void Keranjang_btn_Click(object sender, EventArgs e)
        {
            _induk.BukaPanel(_induk.FormKeranjang);
        }
    }
}
