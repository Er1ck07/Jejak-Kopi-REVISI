using Jejak_Kopi.Controllers;
using Jejak_Kopi.Models;
using System;
using System.Windows.Forms;

namespace Jejak_Kopi
{
    public partial class Tambah_Kopi : Form
    {
        private readonly KopiController _kopiController;

        public Tambah_Kopi()
        {
            InitializeComponent();
            _kopiController = new KopiController();
        }

        private void tambah_btn_Click(object sender, EventArgs e)
        {
            SimpanKopi();
        }

        private void SimpanKopi()
        {
            KopiRequest request = new KopiRequest(nama_kopi.Text, stok.Text, harga.Text, kategori.Text);
            KopiOperationResult result = _kopiController.TambahKopi(request);

            MessageBoxIcon icon = result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning;
            MessageBox.Show(result.Message, "Data Kopi", MessageBoxButtons.OK, icon);

            if (result.Success)
                Close();
        }
    }
}
