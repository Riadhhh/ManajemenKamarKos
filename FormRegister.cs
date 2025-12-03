using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using KamarKos.Koneksi;
using MySql.Data.MySqlClient;
using System.Data.SqlClient;

namespace KamarKos
{
    public partial class FormRegister : Form
    {
        MySqlConnection conn;
        public FormRegister()
        {
            InitializeComponent();
            // Ambil koneksi dari class KoneksiDatabase.cs
            KoneksiDatabase db = new KoneksiDatabase();
            conn = db.GetConn();
        }

        private void FormRegister_Load(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text == "" || txtPassword.Text == "" || txtConfirmPassword.Text == "")
            {
                MessageBox.Show("Semua field wajib diisi!");
                return;
            }

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Password dan Konfirmasi Password tidak cocok!");
                return;
            }
        }
    }
}
