using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace AppPerpustakaan
{
    public partial class DataPenerbit : Form
    {
        int id = 0;
        public DataPenerbit()
        {
            InitializeComponent();
        }


        private void TampilData() 
        {
            using (SqlConnection conn = Koneksi.GetConnection())
            {
                string query = "SELECT * FROM Penerbit";

                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                da.Fill(dt);
                dgvDataPenerbit.DataSource = dt;
            }
        }

        private void clear()
        {
            txtPencarian.Text = "";
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            int IdPenerbit = Convert.ToInt32(dgvDataPenerbit.CurrentRow.Cells["IdPenerbit"].Value);
            string NamaPenerbit = dgvDataPenerbit.CurrentRow.Cells["NamaPenerbit"].Value.ToString();
            string Alamat = dgvDataPenerbit.CurrentRow.Cells["Alamat"].Value.ToString();
            string Telepon = dgvDataPenerbit.CurrentRow.Cells["Telepon"].Value.ToString();

            EditPenerbit frmEditPenerbir = new EditPenerbit(IdPenerbit,NamaPenerbit,Alamat,Telepon);

            frmEditPenerbir.ShowDialog();

            TampilData();
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            new TambahPenerbit().ShowDialog();

            TampilData();
        }

        private void btnTutup_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            
            using (SqlConnection conn = Koneksi.GetConnection())
            {
                conn.Open();
                string query = "DELETE FROM Penerbit WHERE IdPenerbit = @IdPenerbit";

                SqlCommand cmd = new SqlCommand(query,conn);
                cmd.Parameters.AddWithValue("@IdPenerbit", id);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Berhasil menghapus Data");

                clear();
                TampilData();
            }
        }

        private void DataPenerbit_Load(object sender, EventArgs e)
        {
            TampilData();
        }

        private void dgvDataPenerbit_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void dgvDataPenerbit_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow data = dgvDataPenerbit.Rows[e.RowIndex];

            id = Convert.ToInt32(data.Cells["IdPenerbit"].Value.ToString());
            //txtPencarian.Text = id.ToString();
        }

        private void btnBuku_Click(object sender, EventArgs e)
        {
            new DataBuku().Show();
            this.Hide();
        }
    }
}
