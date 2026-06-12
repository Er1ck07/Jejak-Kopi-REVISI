using Jejak_Kopi.Controllers;
using System;
using System.Data;
using System.Windows.Forms;

namespace Jejak_Kopi
{
    public partial class Laporan : Form
    {
        private readonly FormUtamaAdmin _induk;
        private readonly LaporanController _laporanController;

        public Laporan(string adminName, FormUtamaAdmin induk)
        {
            InitializeComponent();
            label2.Text = adminName;
            label4.Text = adminName;
            _induk = induk;
            _laporanController = new LaporanController();
            TampilkanLaporan();
        }

        public void TampilkanLaporan()
        {
            try
            {
                DataTable dt = _laporanController.GetLaporanPesananSelesai();

                data_kopi.DataSource = null;
                data_kopi.Columns.Clear();
                data_kopi.AutoGenerateColumns = false;

                DataGridViewTextBoxColumn colId = new DataGridViewTextBoxColumn();
                colId.DataPropertyName = "id_pesanan";
                colId.HeaderText = "ID Pesanan";
                colId.Width = 90;
                data_kopi.Columns.Add(colId);

                DataGridViewTextBoxColumn colNama = new DataGridViewTextBoxColumn();
                colNama.DataPropertyName = "nama_pelanggan";
                colNama.HeaderText = "Nama Pelanggan";
                colNama.Width = 150;
                data_kopi.Columns.Add(colNama);

                DataGridViewTextBoxColumn colTanggal = new DataGridViewTextBoxColumn();
                colTanggal.DataPropertyName = "tanggal_pesanan";
                colTanggal.HeaderText = "Tanggal Transaksi";
                colTanggal.Width = 120;
                colTanggal.DefaultCellStyle.Format = "dd/MM/yyyy";
                data_kopi.Columns.Add(colTanggal);

                DataGridViewTextBoxColumn colStatus = new DataGridViewTextBoxColumn();
                colStatus.DataPropertyName = "status_pesanan";
                colStatus.HeaderText = "Status";
                colStatus.Width = 100;
                data_kopi.Columns.Add(colStatus);

                DataGridViewTextBoxColumn colTotal = new DataGridViewTextBoxColumn();
                colTotal.DataPropertyName = "total_bayar";
                colTotal.HeaderText = "Total Pembayaran";
                colTotal.Width = 130;
                colTotal.DefaultCellStyle.Format = "N0";
                data_kopi.Columns.Add(colTotal);

                data_kopi.DataSource = dt;
                data_kopi.ReadOnly = true;
                data_kopi.AllowUserToAddRows = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menampilkan data ke grid: " + ex.Message, "Sistem Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Dashboard_btn_Click(object sender, EventArgs e)
        {
            _induk.BukaPanel(_induk.FormAdmin);
        }

        private void Data_btn_Click(object sender, EventArgs e)
        {
            _induk.BukaPanel(_induk.FormDataBiji);
        }

        private void Daftar_pelanggan_btn_Click(object sender, EventArgs e)
        {
            _induk.BukaPanel(_induk.FormDaftarPelanggan);
        }

        private void Pesanan_btn_Click(object sender, EventArgs e)
        {
            _induk.BukaPanel(_induk.FormPesanan);
        }
    }
}
