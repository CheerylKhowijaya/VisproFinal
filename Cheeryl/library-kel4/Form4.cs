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
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
            this.Load += Form4_Load;
            btnKonfirmasi.Click += BtnKonfirmasi_Click;
            btnKembali.Click += BtnKembali_Click;
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            lblNama.Text = Form2.NamaPeminjam;
            lblJurusan.Text = Form2.JurusanPeminjam;

            LoadBukuDipilih();
        }

        private void LoadBukuDipilih()
        {
            try
            {
                DataTable dt = new DataTable();
                dt.Columns.Add("ID");
                dt.Columns.Add("Judul Buku");
                dt.Columns.Add("Penulis");
                dt.Columns.Add("Kategori");
                dt.Columns.Add("Tahun Terbit");
                dt.Columns.Add("Stok");

                using (MySqlConnection conn = Koneksi.GetConn())
                {
                    conn.Open();

                    foreach (int idBuku in Form3.IdBukuDipilih)
                    {
                        string query = "SELECT id, judul_buku, penulis, kategori, tahun_terbit, stok FROM tbl_buku WHERE id=@id";
                        MySqlCommand cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@id", idBuku);

                        MySqlDataReader reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            dt.Rows.Add(reader["id"], reader["judul_buku"], reader["penulis"], reader["kategori"], reader["tahun_terbit"], reader["stok"]);
                        }
                        reader.Close();
                    }
                }

                dgvRingkasan.DataSource = dt;
                dgvRingkasan.ReadOnly = true;
                
                // Set column widths
                if (dgvRingkasan.Columns["ID"] != null)
                    dgvRingkasan.Columns["ID"].Width = 50;
                
                if (dgvRingkasan.Columns["Judul Buku"] != null)
                    dgvRingkasan.Columns["Judul Buku"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                
                if (dgvRingkasan.Columns["Penulis"] != null)
                    dgvRingkasan.Columns["Penulis"].Width = 120;
                
                if (dgvRingkasan.Columns["Kategori"] != null)
                    dgvRingkasan.Columns["Kategori"].Width = 100;
                
                if (dgvRingkasan.Columns["Tahun Terbit"] != null)
                    dgvRingkasan.Columns["Tahun Terbit"].Width = 100;
                
                if (dgvRingkasan.Columns["Stok"] != null)
                    dgvRingkasan.Columns["Stok"].Width = 60;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnKonfirmasi_Click(object sender, EventArgs e)
        {
            try
            {
                using (MySqlConnection conn = Koneksi.GetConn())
                {
                    conn.Open();

                    // Insert ke tbl_peminjaman
                    string queryPeminjaman = "INSERT INTO tbl_peminjaman (nama_peminjam, jurusan, tanggal_pinjam) VALUES (@nama, @jurusan, @tanggal)";
                    MySqlCommand cmdPeminjaman = new MySqlCommand(queryPeminjaman, conn);
                    cmdPeminjaman.Parameters.AddWithValue("@nama", Form2.NamaPeminjam);
                    cmdPeminjaman.Parameters.AddWithValue("@jurusan", Form2.JurusanPeminjam);
                    cmdPeminjaman.Parameters.AddWithValue("@tanggal", DateTime.Now.Date);
                    cmdPeminjaman.ExecuteNonQuery();

                    // Get last inserted ID
                    long idPeminjaman = cmdPeminjaman.LastInsertedId;

                    // Insert ke tbl_detail_pinjam dan kurangi stok
                    foreach (int idBuku in Form3.IdBukuDipilih)
                    {
                        string queryDetail = "INSERT INTO tbl_detail_pinjam (id_peminjaman, id_buku) VALUES (@idPeminjaman, @idBuku)";
                        MySqlCommand cmdDetail = new MySqlCommand(queryDetail, conn);
                        cmdDetail.Parameters.AddWithValue("@idPeminjaman", idPeminjaman);
                        cmdDetail.Parameters.AddWithValue("@idBuku", idBuku);
                        cmdDetail.ExecuteNonQuery();

                        // Kurangi stok buku
                        string queryUpdateStok = "UPDATE tbl_buku SET stok = stok - 1 WHERE id = @idBuku";
                        MySqlCommand cmdUpdateStok = new MySqlCommand(queryUpdateStok, conn);
                        cmdUpdateStok.Parameters.AddWithValue("@idBuku", idBuku);
                        cmdUpdateStok.ExecuteNonQuery();
                    }

                    MessageBox.Show("Peminjaman berhasil disimpan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Reset data
                    Form2.NamaPeminjam = "";
                    Form2.JurusanPeminjam = "";
                    Form3.IdBukuDipilih.Clear();

                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnKembali_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
