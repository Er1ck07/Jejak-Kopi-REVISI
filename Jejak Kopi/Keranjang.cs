using Jejak_Kopi.Controllers;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;

namespace Jejak_Kopi
{
    // =========================================================
    //  VIEW LAYER (MVC)
    //  Keranjang HANYA menangani tampilan dan event UI.
    //  Semua logika diproses oleh KeranjangController.
    // =========================================================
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

        /// <summary>
        /// Memuat isi keranjang ke dalam grid. Murni urusan tampilan —
        /// data sudah disiapkan oleh KeranjangController.
        /// </summary>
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
            dataGridView1.EndEdit(); // Hentikan edit grid agar status check terbaru tersimpan

            List<int> itemTerpilih = new List<int>();
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["pilih_item"].Value != null && (bool)row.Cells["pilih_item"].Value == true)
                {
                    int idKrz = Convert.ToInt32(row.Cells["id_keranjang"].Value);
                    itemTerpilih.Add(idKrz);
                }
            }

            CheckoutPrepResult result = _keranjangController.SiapkanCheckout(usrn, itemTerpilih);

            if (!result.Success)
            {
                MessageBox.Show(result.Message, "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Checkout checkoutForm = new Checkout(result.IdPengguna, result.ItemTerpilih, this);
            checkoutForm.ShowDialog();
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
