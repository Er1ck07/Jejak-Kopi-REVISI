using Jejak_Kopi.Controllers;
using System;
using System.Windows.Forms;

namespace Jejak_Kopi
{
    // =========================================================
    //  VIEW LAYER (MVC)
    //  Form2 (Form Register) HANYA menangani tampilan dan event UI.
    //  Semua validasi & proses registrasi ditangani AuthController.
    // =========================================================
    public partial class Form2 : Form
    {
        private readonly AuthController _authController;

        public Form2()
        {
            InitializeComponent();
            _authController = new AuthController();
        }

        private void _PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyCode == Keys.Down || e.KeyCode == Keys.Up)
            {
                e.IsInputKey = true;
            }
        }

        private void Pindah(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
            {
                SelectNextControl((Control)sender, true, true, true, true);
            }
            if (e.KeyCode == Keys.Up)
            {
                SelectNextControl((Control)sender, false, true, true, true);
            }
        }

        private void Kembali1_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }

        private void Register2_Click_1(object sender, EventArgs e)
        {
            var request = new RegisterRequest(
                Nama.Text,
                Username.Text,
                Password.Text,
                No_Telp.Text,
                Email.Text
            );

            RegisterResult result = _authController.Register(request);

            if (!result.Success)
            {
                MessageBox.Show(result.Message, "Registrasi Gagal",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                FocusFailedField(result.FocusField);
                return;
            }

            MessageBox.Show(result.Message, "Registrasi Sukses",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            Form1 login = new Form1();
            login.Show();
            this.Hide();
        }

        /// <summary>
        /// Memindahkan fokus ke kontrol input sesuai nama field yang
        /// dikembalikan oleh AuthController. Hanya logika UI murni.
        /// </summary>
        private void FocusFailedField(string fieldName)
        {
            Control target = fieldName switch
            {
                "Nama"      => Nama,
                "Username"  => Username,
                "Password"  => Password,
                "NoTelepon" => No_Telp,
                "Email"     => Email,
                _           => null
            };

            if (target == null) return;

            target.Focus();
            if (target is TextBox textBox)
                textBox.SelectAll();
        }
    }
}
