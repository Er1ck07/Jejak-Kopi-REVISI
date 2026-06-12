using Jejak_Kopi.Controllers;
using Jejak_Kopi.Models;
using System;
using System.Windows.Forms;

namespace Jejak_Kopi
{
    public partial class Kelola_stok : Form
    {
        private readonly KopiController _kopiController;
        private int _idKatalog;

        public Kelola_stok()
        {
            InitializeComponent();
            _kopiController = new KopiController();
        }

        public Kelola_stok(int id, string nama, decimal stokValue, int hargaValue, string kategoriValue) : this()
        {
            _idKatalog = id;
            nama_kopi.Text = nama;
            stok.Text = stokValue.ToString();
            harga.Text = hargaValue.ToString();
            kategori.Text = kategoriValue;
        }

        private void edit_btn_Click_1(object sender, EventArgs e)
        {
            UpdateKopi();
        }

        private void UpdateKopi()
        {
            KopiRequest request = new KopiRequest(nama_kopi.Text, stok.Text, harga.Text, kategori.Text);
            KopiOperationResult result = _kopiController.EditKopi(_idKatalog, request);
            TampilkanHasil(result);
        }

        private void hapus_btn_Click(object sender, EventArgs e)
        {
            HapusKopi();
        }

        private void HapusKopi()
        {
            DialogResult konfirmasi = MessageBox.Show(
                "Yakin ingin menghapus data kopi ini?",
                "Konfirmasi Hapus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (konfirmasi != DialogResult.Yes)
                return;

            KopiOperationResult result = _kopiController.HapusKopi(_idKatalog);
            TampilkanHasil(result);
        }

        private void TampilkanHasil(KopiOperationResult result)
        {
            MessageBoxIcon icon = result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning;
            MessageBox.Show(result.Message, "Data Kopi", MessageBoxButtons.OK, icon);

            if (result.Success)
                Close();
        }
    }
}
