using Jejak_Kopi.Controllers;
using System;
using System.Data;
using System.Windows.Forms;

namespace Jejak_Kopi
{
    public partial class Form3 : Form
    {
        private readonly FormUtamaAdmin _induk;
        private readonly AdminDashboardController _dashboardController;

        public Form3(string adminName, FormUtamaAdmin induk)
        {
            InitializeComponent();
            label2.Text = adminName;
            label4.Text = adminName;
            _induk = induk;
            _dashboardController = new AdminDashboardController();
            LoadStat();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            _induk.BukaPanel(_induk.FormDaftarPelanggan);
        }

        private void LoadStat()
        {
            try
            {
                DataTable dt = _dashboardController.GetStatistikKopi();

                dataGridView1.DataSource = null;
                dataGridView1.AutoGenerateColumns = false;
                dataGridView1.Columns.Clear();

                DataGridViewTextBoxColumn colId = new();
                colId.DataPropertyName = "nama_menu";
                colId.HeaderText = "Nama";
                colId.Width = 140;
                dataGridView1.Columns.Add(colId);

                DataGridViewTextBoxColumn colTerjual = new();
                colTerjual.DataPropertyName = "total_jual";
                colTerjual.HeaderText = "Terjual";
                colTerjual.Width = 60;
                dataGridView1.Columns.Add(colTerjual);

                DataGridViewTextBoxColumn colOmset = new();
                colOmset.DataPropertyName = "total_omset";
                colOmset.HeaderText = "Omset";
                colOmset.Width = 52;
                dataGridView1.Columns.Add(colOmset);

                DataGridViewTextBoxColumn colFrek = new();
                colFrek.DataPropertyName = "frekuensi";
                colFrek.HeaderText = "Frekuensi";
                colFrek.Width = 70;
                dataGridView1.Columns.Add(colFrek);

                dataGridView1.DataSource = dt;
                dataGridView1.ReadOnly = true;
                dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal terhubung ke database: " + ex.Message, "Database Error");
            }
        }

        private void Logout_btn_Click1(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private void Data_btn_Click(object sender, EventArgs e)
        {
            _induk.BukaPanel(_induk.FormDataBiji);
        }

        private void Pesanan_btn_Click(object sender, EventArgs e)
        {
            _induk.BukaPanel(_induk.FormPesanan);
        }

        private void Laporan_btn_Click(object sender, EventArgs e)
        {
            _induk.BukaPanel(_induk.FormLaporan);
        }
    }
}
