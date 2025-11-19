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
    public partial class FormRiwayat : Form
    {
        private DataTable dtRiwayat;

        public FormRiwayat()
        {
            InitializeComponent();
            this.Load += FormRiwayat_Load;
            txtCari.TextChanged += TxtCari_TextChanged;
            btnKembali.Click += BtnKembali_Click;
        }

        private void FormRiwayat_Load(object sender, EventArgs e)
        {
            LoadRiwayat();
        }

        private void LoadRiwayat()
        {
            try
            {
                using (MySqlConnection conn = Koneksi.GetConn())
                {
                    conn.Open();
                    string query = @"SELECT 
                                        p.id AS 'ID Peminjaman',
                                        p.nama_peminjam AS 'Nama Peminjam',
                                        p.jurusan AS 'Jurusan',
                                        p.tanggal_pinjam AS 'Tanggal Pinjam',
                                        GROUP_CONCAT(b.judul_buku SEPARATOR ', ') AS 'Buku Dipinjam'
                                    FROM tbl_peminjaman p
                                    LEFT JOIN tbl_detail_pinjam dp ON p.id = dp.id_peminjaman
                                    LEFT JOIN tbl_buku b ON dp.id_buku = b.id
                                    GROUP BY p.id, p.nama_peminjam, p.jurusan, p.tanggal_pinjam
                                    ORDER BY p.tanggal_pinjam DESC";
                    
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    dtRiwayat = new DataTable();
                    adapter.Fill(dtRiwayat);

                    dgvRiwayat.DataSource = dtRiwayat;
                    dgvRiwayat.ReadOnly = true;
                    
                    // Enable word wrap untuk semua cells
                    dgvRiwayat.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                    dgvRiwayat.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                    // Format kolom tanggal
                    if (dgvRiwayat.Columns["Tanggal Pinjam"] != null)
                    {
                        dgvRiwayat.Columns["Tanggal Pinjam"].DefaultCellStyle.Format = "dd/MM/yyyy";
                        dgvRiwayat.Columns["Tanggal Pinjam"].Width = 120;
                    }

                    // Set column widths
                    if (dgvRiwayat.Columns["ID Peminjaman"] != null)
                        dgvRiwayat.Columns["ID Peminjaman"].Width = 120;
                    
                    if (dgvRiwayat.Columns["Nama Peminjam"] != null)
                        dgvRiwayat.Columns["Nama Peminjam"].Width = 150;
                    
                    if (dgvRiwayat.Columns["Jurusan"] != null)
                        dgvRiwayat.Columns["Jurusan"].Width = 120;
                    
                    if (dgvRiwayat.Columns["Buku Dipinjam"] != null)
                    {
                        dgvRiwayat.Columns["Buku Dipinjam"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                        dgvRiwayat.Columns["Buku Dipinjam"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                        dgvRiwayat.Columns["Buku Dipinjam"].MinimumWidth = 200;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TxtCari_TextChanged(object sender, EventArgs e)
        {
            if (dtRiwayat != null)
            {
                DataView dv = dtRiwayat.DefaultView;
                string searchText = txtCari.Text;
                dv.RowFilter = string.Format("[Nama Peminjam] LIKE '%{0}%' OR Jurusan LIKE '%{0}%' OR [Buku Dipinjam] LIKE '%{0}%'", searchText);
                dgvRiwayat.DataSource = dv;
            }
        }

        private void BtnKembali_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
