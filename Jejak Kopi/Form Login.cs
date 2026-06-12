using Jejak_Kopi.Controllers;
using Jejak_Kopi.Models;

namespace Jejak_Kopi
{
    // =========================================================
    //  VIEW LAYER (MVC)
    //  Form1 (Form Login) HANYA menangani tampilan dan event UI.
    //  Semua logika validasi & proses login ditangani AuthController.
    // =========================================================
    public partial class Form1 : Form
    {
        private readonly AuthController _authController;

        public Form1()
        {
            InitializeComponent();
            this.AcceptButton = Login1;
            _authController = new AuthController();
        }

        private void _PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (e.KeyCode == Keys.Down || e.KeyCode == Keys.Up)
                e.IsInputKey = true;
        }

        private void Pindah(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
                SelectNextControl((Control)sender, true, true, true, true);
            if (e.KeyCode == Keys.Up)
                SelectNextControl((Control)sender, false, true, true, true);
        }

        private void Login1_Click(object sender, EventArgs e)
        {
            var request = new LoginRequest(Username.Text, Password.Text);
            LoginResult result = _authController.Login(request);

            if (!result.Success)
            {
                MessageBox.Show(result.ErrorMessage, "Login gagal");
                return;
            }

            MessageBox.Show(
                $"Berhasil masuk sebagai {result.User.GetRole()}!\n{result.User.GetDashboardTitle()}",
                "Login Sukses"
            );

            NavigateToDashboard(result.User);
        }

        private void NavigateToDashboard(UserBase currentUser)
        {
            switch (currentUser.GetRole())
            {
                case "Admin":
                    FormUtamaAdmin formAdmin = new FormUtamaAdmin(currentUser.Username);
                    formAdmin.Show();
                    this.Hide();
                    break;

                case "Pelanggan":
                    FormUtama formUser = new FormUtama(currentUser.Username);
                    formUser.Show();
                    this.Hide();
                    break;

                default:
                    MessageBox.Show("Role tidak dikenali.", "Error");
                    break;
            }
        }

        private void Register1_Click(object sender, EventArgs e)
        {
            using (Form2 regist = new Form2())
            {
                this.Hide();
                regist.ShowDialog();
            }
        }
    }
}
