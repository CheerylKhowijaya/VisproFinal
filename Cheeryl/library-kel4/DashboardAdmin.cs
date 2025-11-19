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
    public partial class DashboardAdmin : Form
    {
        private string namaAdmin;

        public DashboardAdmin(string nama)
        {
            InitializeComponent();
            namaAdmin = nama;
            this.Load += DashboardAdmin_Load;
            btnAdd.Click += BtnAdd_Click;
            btnUpdate.Click += BtnUpdate_Click;
            btnDelete.Click += BtnDelete_Click;
            btnLogutAdmin.Click += BtnLogutAdmin_Click;
            dgvBuku.CellClick += DgvBuku_CellClick;
            
            // Set ID textbox readonly karena auto-increment
            txtID.ReadOnly = true;
            txtID.BackColor = Color.LightGray;
        }

        private void DashboardAdmin_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = "Selamat Datang Admin, " + namaAdmin;
            
            cmbRole.Items.Clear();
            cmbRole.Items.Add("Admin");
            cmbRole.Items.Add("User");
            cmbRole.SelectedIndex = 0;

            LoadUser();
        }

        private void LoadUser()
        {
            try
            {
                using (MySqlConnection conn = Koneksi.GetConn())
                {
                    conn.Open();
                    string query = "SELECT id AS ID, username AS Username, password AS Password, nama_lengkap AS 'Nama Lengkap', role AS Role FROM tbl_user";
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgvBuku.DataSource = dt;
                    dgvBuku.ReadOnly = true;
                    
                    // Enable word wrap
                    dgvBuku.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                    dgvBuku.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                    
                    // Set column widths
                    if (dgvBuku.Columns["ID"] != null)
                        dgvBuku.Columns["ID"].Width = 50;
                    
                    if (dgvBuku.Columns["Username"] != null)
                        dgvBuku.Columns["Username"].Width = 120;
                    
                    if (dgvBuku.Columns["Password"] != null)
                        dgvBuku.Columns["Password"].Width = 120;
                    
                    if (dgvBuku.Columns["Nama Lengkap"] != null)
                    {
                        dgvBuku.Columns["Nama Lengkap"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                        dgvBuku.Columns["Nama Lengkap"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                    }
                    
                    if (dgvBuku.Columns["Role"] != null)
                        dgvBuku.Columns["Role"].Width = 80;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvBuku_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvBuku.Rows[e.RowIndex];
                txtID.Text = row.Cells["ID"].Value.ToString();
                txtUsername.Text = row.Cells["Username"].Value.ToString();
                txtPassword.Text = row.Cells["Password"].Value.ToString();
                txtNamaLngkap.Text = row.Cells["Nama Lengkap"].Value.ToString();
                cmbRole.SelectedItem = row.Cells["Role"].Value.ToString();
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtUsername.Text) || string.IsNullOrEmpty(txtPassword.Text) || 
                string.IsNullOrEmpty(txtNamaLngkap.Text))
            {
                MessageBox.Show("Semua field harus diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection conn = Koneksi.GetConn())
                {
                    conn.Open();
                    // ID tidak perlu diinput karena auto-increment
                    string query = "INSERT INTO tbl_user (username, password, nama_lengkap, role) VALUES (@username, @password, @nama, @role)";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@username", txtUsername.Text);
                    cmd.Parameters.AddWithValue("@password", txtPassword.Text);
                    cmd.Parameters.AddWithValue("@nama", txtNamaLngkap.Text);
                    cmd.Parameters.AddWithValue("@role", cmbRole.SelectedItem.ToString());

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("User berhasil ditambahkan!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                    LoadUser();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text))
            {
                MessageBox.Show("Pilih user yang akan diupdate!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection conn = Koneksi.GetConn())
                {
                    conn.Open();
                    string query = "UPDATE tbl_user SET username=@username, password=@password, nama_lengkap=@nama, role=@role WHERE id=@id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", txtID.Text);
                    cmd.Parameters.AddWithValue("@username", txtUsername.Text);
                    cmd.Parameters.AddWithValue("@password", txtPassword.Text);
                    cmd.Parameters.AddWithValue("@nama", txtNamaLngkap.Text);
                    cmd.Parameters.AddWithValue("@role", cmbRole.SelectedItem.ToString());

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("User berhasil diupdate!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearFields();
                    LoadUser();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text))
            {
                MessageBox.Show("Pilih user yang akan dihapus!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Yakin ingin menghapus user ini?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    using (MySqlConnection conn = Koneksi.GetConn())
                    {
                        conn.Open();
                        string query = "DELETE FROM tbl_user WHERE id=@id";
                        MySqlCommand cmd = new MySqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@id", txtID.Text);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("User berhasil dihapus!", "Sukses", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearFields();
                        LoadUser();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnLogutAdmin_Click(object sender, EventArgs e)
        {
            this.Close();
            Form1 form1 = new Form1();
            form1.Show();
        }

        private void ClearFields()
        {
            txtID.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            txtNamaLngkap.Clear();
            cmbRole.SelectedIndex = 0;
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
