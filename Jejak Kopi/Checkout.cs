using Jejak_Kopi.Controllers;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Jejak_Kopi
{
    // =========================================================
    //  VIEW LAYER (MVC)
    //  Checkout HANYA menangani tampilan dan event UI.
    //  Semua logika diproses oleh CheckoutController.
    // =========================================================
    public partial class Checkout : Form
    {
        private readonly int _idPengguna;
        private readonly List<int> _itemPilihan;
        private readonly Keranjang _formKeranjang;
        private readonly CheckoutController _checkoutController;

        public Checkout(int idPengguna, List<int> itemPilihan, Keranjang formKeranjang)
        {
            InitializeComponent();
            _checkoutController = new CheckoutController();
            _idPengguna = idPengguna;
            _itemPilihan = itemPilihan;
            _formKeranjang = formKeranjang;
            MuatMetodePembayaran();
        }

        /// <summary>
        /// Mengisi ComboBox metode pembayaran. Murni urusan tampilan —
        /// data sudah disiapkan oleh CheckoutController.
        /// </summary>
        private void MuatMetodePembayaran()
        {
            try
            {
                var dt = _checkoutController.GetMetodePembayaran();
                comboBox1.DataSource = dt;
                comboBox1.DisplayMember = "nama_metode_transaksi";
                comboBox1.ValueMember = "id_metode_transaksi";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat metode pembayaran: " + ex.Message, "Error");
            }
        }

        private void Register2_Click(object sender, EventArgs e)
        {
            var request = new CheckoutRequest(
                NoJalan.Text, Jalan.Text, Kecamatan.Text, Kabupaten.Text, comboBox1.SelectedValue);

            CheckoutProsesResult result = _checkoutController.Proses(_idPengguna, _itemPilihan, request);

            if (!result.Success)
            {
                if (result.Message != null)
                    MessageBox.Show(result.Message, "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(result.Message, "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
            _formKeranjang?.LoadKeranjang();
            this.Close();
        }
    }
}
