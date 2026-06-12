using Jejak_Kopi.Controllers;
using Jejak_Kopi.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace Jejak_Kopi
{
    public partial class Keranjang : Form
    {
        public string usrn;
        private readonly FormUtama _induk;
        private readonly KeranjangController _keranjangController;

        public Keranjang(string usrn, FormUtama induk)
        {
            InitializeComponent();
            _induk = induk;
            this.usrn = usrn;
            label4.Text = usrn;
            _keranjangController = new KeranjangController();
            LoadKeranjang();
        }

        public void LoadKeranjang()
        {
            try
            {
                DataTable dt = _keranjangController.GetKeranjang(usrn);

                dataGridView1.DataSource = null;
                dataGridView1.Columns.Clear();
                dataGridView1.AutoGenerateColumns = false;

                DataGridViewCheckBoxColumn colCheck = new DataGridViewCheckBoxColumn();
                colCheck.Name = "pilih_item";
                colCheck.HeaderText = "Pilih";
                colCheck.Width = 40;
                dataGridView1.Columns.Add(colCheck);

                DataGridViewTextBoxColumn colIdKrz = new DataGridViewTextBoxColumn();
                colIdKrz.DataPropertyName = "id_keranjang";
                colIdKrz.Name = "id_keranjang";
                colIdKrz.Visible = false;
                dataGridView1.Columns.Add(colIdKrz);

                DataGridViewTextBoxColumn colNama = new DataGridViewTextBoxColumn();
                colNama.DataPropertyName = "nama_biji_kopi";
                colNama.HeaderText = "Biji Kopi";
                colNama.Width = 140;
                dataGridView1.Columns.Add(colNama);

                DataGridViewTextBoxColumn colJenis = new DataGridViewTextBoxColumn();
                colJenis.DataPropertyName = "tipe_biji";
                colJenis.HeaderText = "Jenis";
                colJenis.Width = 90;
                dataGridView1.Columns.Add(colJenis);

                DataGridViewTextBoxColumn colHarga = new DataGridViewTextBoxColumn();
                colHarga.DataPropertyName = "harga_satuan";
                colHarga.HeaderText = "Harga";
                colHarga.Width = 80;
                colHarga.DefaultCellStyle.Format = "N0";
                dataGridView1.Columns.Add(colHarga);

                DataGridViewTextBoxColumn colQty = new DataGridViewTextBoxColumn();
                colQty.DataPropertyName = "jumlah_beli";
                colQty.HeaderText = "Jumlah";
                colQty.Width = 60;
                dataGridView1.Columns.Add(colQty);

                DataGridViewTextBoxColumn colSubtotal = new DataGridViewTextBoxColumn();
                colSubtotal.DataPropertyName = "subtotal";
                colSubtotal.HeaderText = "Subtotal";
                colSubtotal.Width = 90;
                colSubtotal.DefaultCellStyle.Format = "N0";
                dataGridView1.Columns.Add(colSubtotal);

                dataGridView1.DataSource = dt;
                dataGridView1.ReadOnly = false;

                foreach (DataGridViewColumn col in dataGridView1.Columns)
                {
                    if (col.Name != "pilih_item") col.ReadOnly = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data keranjang: " + ex.Message, "Database Error");
            }
        }

        private void Dashboard_btn_Click(object sender, EventArgs e)
        {
            _induk?.BukaPanel(_induk.FormUser);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            BukaCheckout();
        }

        private void BukaCheckout()
        {
            dataGridView1.EndEdit();
            CheckoutPrepResult result = _keranjangController.SiapkanCheckout(usrn, BuatKeranjangSelectionRequest());

            if (!result.Success)
            {
                MessageBox.Show(result.Message, "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (Checkout checkoutForm = new Checkout(result.IdPengguna, result.ItemTerpilih, this))
            {
                checkoutForm.ShowDialog();
            }
        }

        private KeranjangSelectionRequest BuatKeranjangSelectionRequest()
        {
            List<object?> itemTerpilih = new List<object?>();

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["pilih_item"].Value is bool dipilih && dipilih)
                    itemTerpilih.Add(row.Cells["id_keranjang"].Value);
            }

            return new KeranjangSelectionRequest(itemTerpilih);
        }

        private void Katalog_btn_Click(object sender, EventArgs e)
        {
            _induk.BukaPanel(_induk.FormKatalogUser);
        }

        private void Riwayat_btn_Click(object sender, EventArgs e)
        {
            _induk.BukaPanel(_induk.FormRiwayat);
        }

        private void Logout_btn_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }
    }
}
