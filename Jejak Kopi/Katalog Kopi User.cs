using Jejak_Kopi.Controllers;
using System;
using System.Data;
using System.Windows.Forms;

namespace Jejak_Kopi
{
    // =========================================================
    //  VIEW LAYER (MVC)
    //  Katalog_Kopi_User HANYA menangani tampilan dan event UI.
    //  Semua logika diproses oleh KatalogController.
    // =========================================================
    public partial class Katalog_Kopi_User : Form
    {
        private readonly string inusern;
        private readonly FormUtama _induk;
        private readonly KatalogController _katalogController;

        public Katalog_Kopi_User(FormUtama induk, string usern)
        {
            InitializeComponent();
            _katalogController = new KatalogController();
            _induk = induk;
            inusern = usern;
            label2.Text = usern;
            label4.Text = usern;
            MuatKatalog();
        }

        /// <summary>
        /// Memuat data katalog ke dalam grid. Murni urusan tampilan —
        /// data sudah disiapkan oleh KatalogController.
        /// </summary>
        private void MuatKatalog()
        {
            try
            {
                DataTable dt = _katalogController.GetKatalog();

                dataGridView1.DataSource = null;
                dataGridView1.Columns.Clear();
                dataGridView1.AutoGenerateColumns = false;

                DataGridViewTextBoxColumn IdKatalog = new DataGridViewTextBoxColumn();
                IdKatalog.DataPropertyName = "id_katalog";
                IdKatalog.Name = "id_katalog";
                IdKatalog.Visible = false;
                dataGridView1.Columns.Add(IdKatalog);

                DataGridViewTextBoxColumn colId = new();
                colId.DataPropertyName = "nama_menu";
                colId.HeaderText = "Biji Kopi";
                colId.Width = 160;
                dataGridView1.Columns.Add(colId);

                DataGridViewTextBoxColumn colNama = new();
                colNama.DataPropertyName = "stok_menu";
                colNama.HeaderText = "Stok";
                colNama.Width = 40;
                dataGridView1.Columns.Add(colNama);

                DataGridViewTextBoxColumn colUsername = new();
                colUsername.DataPropertyName = "harga_menu";
                colUsername.HeaderText = "Harga";
                colUsername.Name = "harga_menu";
                colUsername.Width = 52;
                dataGridView1.Columns.Add(colUsername);

                DataGridViewTextBoxColumn colTelp = new();
                colTelp.DataPropertyName = "jenis_menu";
                colTelp.HeaderText = "Jenis";
                colTelp.Width = 130;
                dataGridView1.Columns.Add(colTelp);

                dataGridView1.DataSource = dt;
                dataGridView1.ReadOnly = true;
                dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal terhubung ke database: " + ex.Message, "Database Error");
            }
        }

        private void Logout_btn_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private void Dashboard_btn_Click(object sender, EventArgs e)
        {
            _induk?.BukaPanel(_induk.FormUser);
        }

        private void tambah_btn_Click(object sender, EventArgs e)
        {
            bool adaBarisTerpilih = dataGridView1.SelectedRows.Count > 0;

            int idKatalog = 0;
            int hargaMenu = 0;
            if (adaBarisTerpilih)
            {
                idKatalog = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id_katalog"].Value);
                hargaMenu = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["harga_menu"].Value);
            }

            var request = new TambahKeranjangRequest(adaBarisTerpilih, idKatalog, hargaMenu, textBox1.Text);
            TambahKeranjangResult result = _katalogController.TambahKeKeranjang(inusern, request);

            if (!result.Success)
            {
                MessageBox.Show(result.Message, "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(result.Message, "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
            _induk.FormKeranjang.LoadKeranjang();
        }

        private void Riwayat_btn_Click(object sender, EventArgs e)
        {
            _induk.BukaPanel(_induk.FormRiwayat);
        }

        private void Keranjang_btn_Click(object sender, EventArgs e)
        {
            _induk.BukaPanel(_induk.FormKeranjang);
        }
    }
}
