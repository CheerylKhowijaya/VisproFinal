using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace library_kel4
{
    public partial class Form2 : Form
    {
        public static string NamaPeminjam = "";
        public static string JurusanPeminjam = "";

        public Form2()
        {
            InitializeComponent();
            btnLanjutkan.Click += BtnLanjutkan_Click;
            btnKembali.Click += BtnKembali_Click;
        }

        private void BtnLanjutkan_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtNama.Text.Trim()) || string.IsNullOrEmpty(txtJurusan.Text.Trim()))
            {
                MessageBox.Show("Nama dan Jurusan harus diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            NamaPeminjam = txtNama.Text.Trim();
            JurusanPeminjam = txtJurusan.Text.Trim();

            Form3 form3 = new Form3();
            form3.Show();
            this.Hide();
        }

        private void BtnKembali_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
