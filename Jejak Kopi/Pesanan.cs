using Jejak_Kopi.Controllers;
using Jejak_Kopi.Models;
using System;
using System.Windows.Forms;

namespace Jejak_Kopi
{
    public partial class Pesanan : Form
    {
        private readonly FormUtamaAdmin _induk;
        private readonly PesananController _pesananController;

        public Pesanan(string adminName, FormUtamaAdmin induk)
        {
            InitializeComponent();
            label4.Text = adminName;
            _induk = induk;
            _pesananController = new PesananController();
            LoadPesanan();
        }

        private void LoadPesanan()
        {
            dataGridView1.DataSource = _pesananController.GetPesanan();
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            BukaFormStatusPesanan();
        }

        private void BukaFormStatusPesanan()
        {
            StatusPesananPrepResult result = _pesananController.SiapkanUbahStatus(BuatPesananSelectionRequest());
            if (!result.Success)
            {
                MessageBox.Show(result.Message, "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (Status_pesanan form = new Status_pesanan(result.IdPesanan))
            {
                form.ShowDialog();
            }

            LoadPesanan();
        }

        private PesananSelectionRequest BuatPesananSelectionRequest()
        {
            bool adaBarisTerpilih = dataGridView1.SelectedRows.Count > 0;
            object? idPesanan = adaBarisTerpilih
                ? dataGridView1.SelectedRows[0].Cells["id_pesanan"].Value
                : null;

            return new PesananSelectionRequest(adaBarisTerpilih, idPesanan);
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

        private void Logout_btn_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private void Laporan_btn_Click(object sender, EventArgs e)
        {
            _induk.BukaPanel(_induk.FormLaporan);
        }
    }
}
