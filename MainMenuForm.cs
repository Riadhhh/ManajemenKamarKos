using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KamarKos
{
    public partial class MainMenuForm : Form
    {
        public MainMenuForm()
        {
            InitializeComponent();
        }

        private void btnKamar_Click(object sender, EventArgs e)
        {
            FormKamar frm = new FormKamar(this);
            this.Hide();
            frm.Show();

        }
        private void btnPenghuni_Click(object sender, EventArgs e)
        {
            FormPenghuni frm = new FormPenghuni(this);
            this.Hide();
            frm.Show();
        }

        private void btnPembayaran_Click(object sender, EventArgs e)
        {
            FormPembayaran frm = new FormPembayaran(this);
            this.Hide();
            frm.Show();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
              "Apakah Anda yakin ingin logout?",
              "Konfirmasi",
              MessageBoxButtons.YesNo,
              MessageBoxIcon.Question
          );

            if (result == DialogResult.Yes)
            {
                this.Hide();
                LoginForm login = new LoginForm();
                login.Show();
            }
        }

        private void MainMenuForm_Load(object sender, EventArgs e)
        {

        }
    }
}
