using Jejak_Kopi.Controllers;
using Jejak_Kopi.Models;
using System.Windows.Forms;

namespace Jejak_Kopi
{
    public partial class Form1 : Form
    {
        private readonly AuthController _authController;

        public Form1()
        {
            InitializeComponent();
            AcceptButton = Login1;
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

        private void Login1_Click(object sender, System.EventArgs e)
        {
            Login();
        }

        private void Login()
        {
            LoginRequest request = new LoginRequest(Username.Text, Password.Text);
            LoginResult result = _authController.Login(request);

            if (!result.Success || result.User == null)
            {
                MessageBox.Show(result.ErrorMessage ?? "Login gagal.", "Login gagal");
                return;
            }

            UserBase currentUser = result.User;
            MessageBox.Show(
                $"Berhasil masuk sebagai {currentUser.GetRole()}!\n{currentUser.GetDashboardTitle()}",
                "Login Sukses");

            NavigateToDashboard(currentUser);
        }

        private void NavigateToDashboard(UserBase currentUser)
        {
            switch (currentUser.GetRole())
            {
                case "Admin":
                    FormUtamaAdmin formAdmin = new FormUtamaAdmin(currentUser.Username);
                    formAdmin.Show();
                    Hide();
                    break;

                case "Pelanggan":
                    FormUtama formUser = new FormUtama(currentUser.Username);
                    formUser.Show();
                    Hide();
                    break;

                default:
                    MessageBox.Show("Role tidak dikenali.", "Error");
                    break;
            }
        }

        private void Register1_Click(object sender, System.EventArgs e)
        {
            BukaFormRegister();
        }

        private void BukaFormRegister()
        {
            using (Form2 regist = new Form2())
            {
                Hide();
                regist.ShowDialog();
            }
        }
    }
}
