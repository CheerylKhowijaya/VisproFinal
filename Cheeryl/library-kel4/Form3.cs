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
    public partial class Form3 : Form
    {
        public static List<int> IdBukuDipilih = new List<int>();
        private DataTable dtBuku;
        private Dictionary<int, bool> checkedItems = new Dictionary<int, bool>();

        public Form3()
        {
            InitializeComponent();
            this.Load += Form3_Load;
            txtCari.TextChanged += TxtCari_TextChanged;
            btnLanjutkan.Click += BtnLanjutkan_Click;
            btnKembali.Click += BtnKembali_Click;
            dgvBuku.CellValueChanged += DgvBuku_CellValueChanged;
            dgvBuku.CurrentCellDirtyStateChanged += DgvBuku_CurrentCellDirtyStateChanged;
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            LoadBuku();
            SetupDataGridView();
        }

        private void LoadBuku()
        {
            try
            {
                using (MySqlConnection conn = Koneksi.GetConn())
                {
                    conn.Open();
                    string query = "SELECT id, judul_buku, penulis, kategori, tahun_terbit, stok FROM tbl_buku WHERE stok > 0";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    dtBuku = new DataTable();
                    adapter.Fill(dtBuku);

                    dgvBuku.DataSource = dtBuku;
                    
                    // Enable word wrap
                    dgvBuku.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                    dgvBuku.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetupDataGridView()
        {
            if (dgvBuku.Columns["Pilih"] == null)
            {
                DataGridViewCheckBoxColumn checkBoxColumn = new DataGridViewCheckBoxColumn();
                checkBoxColumn.HeaderText = "Pilih";
                checkBoxColumn.Name = "Pilih";
                dgvBuku.Columns.Insert(0, checkBoxColumn);
            }

            dgvBuku.Columns["id"].HeaderText = "ID";
            dgvBuku.Columns["id"].Width = 50;
            
            dgvBuku.Columns["judul_buku"].HeaderText = "Judul Buku";
            dgvBuku.Columns["judul_buku"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvBuku.Columns["judul_buku"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            
            dgvBuku.Columns["penulis"].HeaderText = "Penulis";
            dgvBuku.Columns["penulis"].Width = 120;
            
            dgvBuku.Columns["kategori"].HeaderText = "Kategori";
            dgvBuku.Columns["kategori"].Width = 100;
            
            dgvBuku.Columns["tahun_terbit"].HeaderText = "Tahun Terbit";
            dgvBuku.Columns["tahun_terbit"].Width = 100;
            
            dgvBuku.Columns["stok"].HeaderText = "Stok";
            dgvBuku.Columns["stok"].Width = 60;
        }

        private void DgvBuku_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvBuku.IsCurrentCellDirty)
            {
                dgvBuku.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void DgvBuku_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvBuku.Columns[e.ColumnIndex].Name == "Pilih")
            {
                int idBuku = Convert.ToInt32(dgvBuku.Rows[e.RowIndex].Cells["id"].Value);
                bool isChecked = dgvBuku.Rows[e.RowIndex].Cells["Pilih"].Value != null && 
                                (bool)dgvBuku.Rows[e.RowIndex].Cells["Pilih"].Value;
                
                if (isChecked)
                {
                    if (!checkedItems.ContainsKey(idBuku))
                        checkedItems.Add(idBuku, true);
                    else
                        checkedItems[idBuku] = true;
                }
                else
                {
                    if (checkedItems.ContainsKey(idBuku))
                        checkedItems.Remove(idBuku);
                }
            }
        }

        private void TxtCari_TextChanged(object sender, EventArgs e)
        {
            if (dtBuku != null)
            {
                DataView dv = dtBuku.DefaultView;
                string searchText = txtCari.Text;
                dv.RowFilter = string.Format("judul_buku LIKE '%{0}%' OR penulis LIKE '%{0}%' OR kategori LIKE '%{0}%' OR CONVERT(tahun_terbit, 'System.String') LIKE '%{0}%'", searchText);
                dgvBuku.DataSource = dv;
                
                // Restore checked items setelah filter
                RestoreCheckedItems();
            }
        }

        private void RestoreCheckedItems()
        {
            foreach (DataGridViewRow row in dgvBuku.Rows)
            {
                if (row.Cells["id"].Value != null)
                {
                    int idBuku = Convert.ToInt32(row.Cells["id"].Value);
                    if (checkedItems.ContainsKey(idBuku) && checkedItems[idBuku])
                    {
                        row.Cells["Pilih"].Value = true;
                    }
                }
            }
        }

        private void BtnLanjutkan_Click(object sender, EventArgs e)
        {
            IdBukuDipilih.Clear();

            // Gunakan checkedItems dictionary untuk mendapatkan semua item yang diceklis
            foreach (var item in checkedItems)
            {
                if (item.Value)
                {
                    IdBukuDipilih.Add(item.Key);
                }
            }

            if (IdBukuDipilih.Count == 0)
            {
                MessageBox.Show("Pilih minimal 1 buku untuk dipinjam!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Form4 form4 = new Form4();
            form4.Show();
            this.Hide();
        }

        private void BtnKembali_Click(object sender, EventArgs e)
        {
            // Clear checked items saat kembali
            checkedItems.Clear();
            this.Close();
        }
    }
}
