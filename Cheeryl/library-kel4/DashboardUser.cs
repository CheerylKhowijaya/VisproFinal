using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace library_kel4
{
    public partial class DashboardUser : Form
    {
        private string namaUser;
        private DataTable dtBuku;

        public DashboardUser(string nama)
        {
            InitializeComponent();
            namaUser = nama;
            this.Load += DashboardUser_Load;
            txtCari.TextChanged += TxtCari_TextChanged;
            btnInputPeminjam.Click += BtnInputPeminjam_Click;
            btnRiwayat.Click += BtnRiwayat_Click;
            btnLogoutUser.Click += BtnLogoutUser_Click;
        }

        private void DashboardUser_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = "Selamat Datang, " + namaUser;
            LoadBuku();
        }

        private void LoadBuku()
        {
            try
            {
                using (MySqlConnection conn = Koneksi.GetConn())
                {
                    conn.Open();
                    string query = "SELECT id AS ID, judul_buku AS 'Judul Buku', penulis AS Penulis, kategori AS Kategori, tahun_terbit AS 'Tahun Terbit', stok AS Stok FROM tbl_buku";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    dtBuku = new DataTable();
                    adapter.Fill(dtBuku);

                    dgvBuku.DataSource = dtBuku;
                    dgvBuku.ReadOnly = true;
                    
                    // Enable word wrap untuk semua cells
                    dgvBuku.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                    dgvBuku.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                    
                    // Set column widths
                    if (dgvBuku.Columns["ID"] != null)
                        dgvBuku.Columns["ID"].Width = 50;
                    
                    if (dgvBuku.Columns["Judul Buku"] != null)
                    {
                        dgvBuku.Columns["Judul Buku"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                        dgvBuku.Columns["Judul Buku"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                    }
                    
                    if (dgvBuku.Columns["Penulis"] != null)
                        dgvBuku.Columns["Penulis"].Width = 120;
                    
                    if (dgvBuku.Columns["Kategori"] != null)
                        dgvBuku.Columns["Kategori"].Width = 100;
                    
                    if (dgvBuku.Columns["Tahun Terbit"] != null)
                        dgvBuku.Columns["Tahun Terbit"].Width = 100;
                    
                    if (dgvBuku.Columns["Stok"] != null)
                        dgvBuku.Columns["Stok"].Width = 60;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TxtCari_TextChanged(object sender, EventArgs e)
        {
            if (dtBuku != null)
            {
                DataView dv = dtBuku.DefaultView;
                string searchText = txtCari.Text;
                dv.RowFilter = string.Format("[Judul Buku] LIKE '%{0}%' OR Penulis LIKE '%{0}%' OR Kategori LIKE '%{0}%' OR CONVERT([Tahun Terbit], 'System.String') LIKE '%{0}%'", searchText);
                dgvBuku.DataSource = dv;
            }
        }

        private void BtnInputPeminjam_Click(object sender, EventArgs e)
        {
            Form2 form2 = new Form2();
            form2.Show();
        }

        private void BtnRiwayat_Click(object sender, EventArgs e)
        {
            FormRiwayat formRiwayat = new FormRiwayat();
            formRiwayat.Show();
        }

        private void BtnLogoutUser_Click(object sender, EventArgs e)
        {
            this.Close();
            Form1 form1 = new Form1();
            form1.Show();
        }
    }
}
