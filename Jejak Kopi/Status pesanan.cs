using Jejak_Kopi.Controllers;
using Jejak_Kopi.Models;
using System;
using System.Windows.Forms;

namespace Jejak_Kopi
{
    public partial class Status_pesanan : Form
    {
        private readonly PesananController _pesananController;
        private readonly int _idPesanan;

        public Status_pesanan(int id)
        {
            InitializeComponent();
            _idPesanan = id;
            _pesananController = new PesananController();
            MuatStatusOptions();
        }

        private void MuatStatusOptions()
        {
            comboBox2.DataSource = _pesananController.GetStatusOptions();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SimpanStatusPesanan();
        }

        private void SimpanStatusPesanan()
        {
            StatusPesananRequest request = new StatusPesananRequest(_idPesanan, comboBox2.SelectedItem);
            PesananActionResult result = _pesananController.UbahStatusPesanan(request);

            MessageBoxIcon icon = result.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning;
            MessageBox.Show(result.Message, "Status Pesanan", MessageBoxButtons.OK, icon);

            if (result.Success)
                Close();
        }
    }
}
