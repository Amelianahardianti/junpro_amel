using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ResponsiJunpro_Amel
{
    public partial class Form1 : Form
    {

        private string lastStatusMessage;
        private string StatusMessage
        {
            get { return lastStatusMessage; }
            set { lastStatusMessage = value; }
        }

        private void ShowStatus(string message)
        {
            MessageBox.Show(message);
        }

        private void ShowStatus(string message, string tittle)
        {
            MessageBox.Show(message, tittle);
        }


        string connString = "Host=localhost;Port = 5432; Username=Databases;password=informatika;Database=junpro_amel,";
        public Form1()
        {
            InitializeComponent();
        }

        public void loadproyek()
        {
            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                string query = "SELECT id_proyek, nama_proyek FROM proyek ORDER BY id_proyek ASC";

                using (var da = new NpgsqlDataAdapter(query, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbnama_proyek.DataSource = dt;
                    cmbnama_proyek.DisplayMember = "nama_proyek";
                    cmbnama_proyek.ValueMember = "id_proyek";
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cmbnama_proyek_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtfitur_selesai_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtjumlah_bug_TextChanged(object sender, EventArgs e)
        {

        }

        public void LoadData()
        {
            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                string query = "SELECT * FROM kr_select()";

                using (var da = new NpgsqlDataAdapter(query, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                string query =
                    "SELECT kr_insert(@nama_dev, @fitur_selesai, @jumlah_bug, @id_proyek)";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nama_dev", txtnama_dev.Text);
                    cmd.Parameters.AddWithValue("@fitur_selesai", txtfitur_selesai.Text);
                    cmd.Parameters.AddWithValue("@jumlah_bug", txtjumlah_bug.Text);
                    cmd.Parameters.AddWithValue("@id_proyek", cmbnama_proyek.SelectedValue);

                    int result = (int)cmd.ExecuteScalar();
                    ShowStatus(result == 1 ? "Data berhasil ditambahkan" : "Gagal menambahkan data", "Insert");
                }
            }

            LoadData();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                string query =
                    "SELECT kr_update(@nama_dev, @fitur_selesai, @jumlah_bug, @id_proyek, @id_dev)";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nama_dev", txtnama_dev.Text);
                    cmd.Parameters.AddWithValue("@fitur_selesai", txtfitur_selesai.Text);
                    cmd.Parameters.AddWithValue("@jumlah_bug", txtjumlah_bug.Text);
                    cmd.Parameters.AddWithValue("@id_proyek", cmbnama_proyek.SelectedValue);
                    cmd.Parameters.AddWithValue("@id_dev", txtid_dev.Text);

                    int result = (int)cmd.ExecuteScalar();
                    ShowStatus(result == 1 ? "Data berhasil diupdate" : "Gagal update", "Update");
                }
            }

            LoadData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();
                string query = "SELECT kr_delete(@id_dev)";

                using (var cmd = new NpgsqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id_dev", txtid_dev.Text);

                    int result = (int)cmd.ExecuteScalar();
                    ShowStatus(result == 1 ? "Data terhapus" : "Gagal hapus", "Delete");
                }
            }

            LoadData();
        }


        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtid_dev.Text = dataGridView1.Rows[e.RowIndex].Cells["id_dev"].Value.ToString();
                txtnama_dev.Text = dataGridView1.Rows[e.RowIndex].Cells["nama_dev"].Value.ToString();
                txtfitur_selesai.Text = dataGridView1.Rows[e.RowIndex].Cells["fitur_selesai"].Value.ToString();
                txtjumlah_bug.Text = dataGridView1.Rows[e.RowIndex].Cells["jumlah_bug"].Value.ToString();
                cmbnama_proyek.SelectedValue = dataGridView1.Rows[e.RowIndex].Cells["id_proyek"].Value.ToString();
            }

        }

    }
}
    
