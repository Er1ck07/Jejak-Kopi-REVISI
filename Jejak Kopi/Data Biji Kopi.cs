using Jejak_Kopi.Controllers;
using Jejak_Kopi.Models;
using System;
using System.Data;
using System.Windows.Forms;

namespace Jejak_Kopi
{
    public partial class Data_Biji_Kopi : Form
    {
        private readonly KopiController _kopiController;
        private readonly FormUtamaAdmin _induk;

        public Data_Biji_Kopi(string adminName, FormUtamaAdmin induk)
        {
            InitializeComponent();
            label2.Text = adminName;
            label4.Text = adminName;
            _induk = induk;
            _kopiController = new KopiController();
            LoadDataKopi();
        }

        private void LoadDataKopi()
        {
            DataTable dt = _kopiController.GetDataKopi();

            data_kopi.DataSource = null;
            data_kopi.AutoGenerateColumns = false;
            data_kopi.Columns.Clear();

            DataGridViewTextBoxColumn colId = new DataGridViewTextBoxColumn();
            colId.DataPropertyName = "id_katalog";
            colId.HeaderText = "ID";
            colId.Width = 50;
            data_kopi.Columns.Add(colId);

            DataGridViewTextBoxColumn colNama = new DataGridViewTextBoxColumn();
            colNama.DataPropertyName = "nama_menu";
            colNama.HeaderText = "Nama Biji Kopi";
            colNama.Width = 180;
            data_kopi.Columns.Add(colNama);

            DataGridViewTextBoxColumn colStok = new DataGridViewTextBoxColumn();
            colStok.DataPropertyName = "stok_menu";
            colStok.HeaderText = "Stok (kg)";
            colStok.Width = 80;
            data_kopi.Columns.Add(colStok);

            DataGridViewTextBoxColumn colHarga = new DataGridViewTextBoxColumn();
            colHarga.DataPropertyName = "harga_menu";
            colHarga.HeaderText = "Harga (Rp)";
            colHarga.Width = 100;
            colHarga.DefaultCellStyle.Format = "N0";
            data_kopi.Columns.Add(colHarga);

            DataGridViewTextBoxColumn colJenis = new DataGridViewTextBoxColumn();
            colJenis.DataPropertyName = "jenis_menu";
            colJenis.HeaderText = "Jenis";
            colJenis.Width = 100;
            data_kopi.Columns.Add(colJenis);

            DataGridViewTextBoxColumn colDeskripsi = new DataGridViewTextBoxColumn();
            colDeskripsi.DataPropertyName = "deskripsi_menu";
            colDeskripsi.HeaderText = "Deskripsi";
            colDeskripsi.Width = 150;
            data_kopi.Columns.Add(colDeskripsi);

            data_kopi.DataSource = dt;
            data_kopi.ReadOnly = true;
            data_kopi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            BukaFormTambahKopi();
        }

        private void BukaFormTambahKopi()
        {
            using (Tambah_Kopi formTambah = new Tambah_Kopi())
            {
                formTambah.ShowDialog();
            }

            LoadDataKopi();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            BukaFormEditKopi();
        }

        private void BukaFormEditKopi()
        {
            KopiEditPrepResult result = _kopiController.SiapkanEditKopi(BuatKopiSelectionRequest());
            if (!result.Success)
            {
                MessageBox.Show(result.Message, "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (Kelola_stok formEdit = new Kelola_stok(result.Id, result.Nama, result.Stok, result.Harga, result.Kategori))
            {
                formEdit.ShowDialog();
            }

            LoadDataKopi();
        }

        private KopiSelectionRequest BuatKopiSelectionRequest()
        {
            bool adaBarisTerpilih = data_kopi.SelectedRows.Count > 0;
            DataGridViewRow? row = adaBarisTerpilih ? data_kopi.SelectedRows[0] : null;

            return new KopiSelectionRequest(
                adaBarisTerpilih,
                row?.Cells[0].Value,
                row?.Cells[1].Value,
                row?.Cells[2].Value,
                row?.Cells[3].Value,
                row?.Cells[4].Value);
        }

        private void Dashboard_btn_Click(object sender, EventArgs e)
        {
            _induk.BukaPanel(_induk.FormAdmin);
        }

        private void Daftar_pelanggan_btn_Click_1(object sender, EventArgs e)
        {
            _induk.BukaPanel(_induk.FormDaftarPelanggan);
        }

        private void Pesanan_btn_Click(object sender, EventArgs e)
        {
            _induk.BukaPanel(_induk.FormPesanan);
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
