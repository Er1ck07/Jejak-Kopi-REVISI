using Jejak_Kopi.Controllers;
using System;
using System.Data;
using System.Windows.Forms;

namespace Jejak_Kopi
{
    public partial class Daftar_Pelanggan : Form
    {
        private readonly FormUtamaAdmin? _induk;
        private readonly PelangganController _pelangganController;

        public Daftar_Pelanggan()
        {
            InitializeComponent();
            _pelangganController = new PelangganController();
            LoadData();
        }

        public Daftar_Pelanggan(string adminName, FormUtamaAdmin induk) : this()
        {
            label2.Text = adminName;
            label4.Text = adminName;
            _induk = induk;
        }

        private void LoadData()
        {
            DataTable dt = _pelangganController.GetDaftarPelanggan();

            data_pelanggan.DataSource = null;
            data_pelanggan.AutoGenerateColumns = false;
            data_pelanggan.Columns.Clear();

            DataGridViewTextBoxColumn colId = new();
            colId.DataPropertyName = "id_pengguna";
            colId.HeaderText = "ID";
            colId.Width = 50;
            data_pelanggan.Columns.Add(colId);

            DataGridViewTextBoxColumn colNama = new();
            colNama.DataPropertyName = "nama_lengkap";
            colNama.HeaderText = "Nama Lengkap";
            colNama.Width = 160;
            data_pelanggan.Columns.Add(colNama);

            DataGridViewTextBoxColumn colUsername = new();
            colUsername.DataPropertyName = "username";
            colUsername.HeaderText = "Username";
            colUsername.Width = 120;
            data_pelanggan.Columns.Add(colUsername);

            DataGridViewTextBoxColumn colTelp = new();
            colTelp.DataPropertyName = "no_telpon";
            colTelp.HeaderText = "No. Telepon";
            colTelp.Width = 130;
            data_pelanggan.Columns.Add(colTelp);

            DataGridViewTextBoxColumn colEmail = new();
            colEmail.DataPropertyName = "email";
            colEmail.HeaderText = "Email";
            colEmail.Width = 170;
            data_pelanggan.Columns.Add(colEmail);

            DataGridViewTextBoxColumn colStatus = new();
            colStatus.DataPropertyName = "status";
            colStatus.HeaderText = "Status";
            colStatus.Width = 80;
            data_pelanggan.Columns.Add(colStatus);

            data_pelanggan.DataSource = dt;
            data_pelanggan.ReadOnly = true;
            data_pelanggan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void Dashboard_btn_Click(object sender, EventArgs e)
        {
            _induk?.BukaPanel(_induk.FormAdmin);
        }

        private void Data_btn_Click(object sender, EventArgs e)
        {
            _induk?.BukaPanel(_induk.FormDataBiji);
        }

        private void Pesanan_btn_Click(object sender, EventArgs e)
        {
            _induk?.BukaPanel(_induk.FormPesanan);
        }

        private void Logout_btn_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private void Laporan_btn_Click(object sender, EventArgs e)
        {
            _induk?.BukaPanel(_induk.FormLaporan);
        }
    }
}
