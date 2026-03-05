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
    public partial class DataBuku : Form
    {
        public DataBuku()
        {
            InitializeComponent();
        }

        private void TampilData()
        {
            using (SqlConnection conn = Koneksi.GetConnection())
            {
                string query = "SELECT * FROM Buku";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                da.Fill(dt);
                dgvBuku.DataSource = dt;
            }
        }

        private void btnTutup_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            new TambahDataBuku().ShowDialog();

            TampilData();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            int IdBuku = Convert.ToInt32(dgvBuku.CurrentRow.Cells["IdBuku"].Value);
            string ISBN = dgvBuku.CurrentRow.Cells["ISBN"].Value.ToString();
            string JudulBuku = dgvBuku.CurrentRow.Cells["JudulBuku"].Value.ToString();
            string Penulis = dgvBuku.CurrentRow.Cells["Penulis"].Value.ToString();
            int TahunTerbit = Convert.ToInt32(dgvBuku.CurrentRow.Cells["TahunTerbit"].Value);
            int Stok = Convert.ToInt32(dgvBuku.CurrentRow.Cells["Stok"].Value);
            decimal Harga = Convert.ToDecimal(dgvBuku.CurrentRow.Cells["Harga"].Value);
            int IdPenerbit = Convert.ToInt32(dgvBuku.CurrentRow.Cells["IdPenerbit"].Value);
            //string foto = dgvBuku.CurrentRow.Cells["FotoSampul"].Value;

           EditBuku editbook = new EditBuku(IdBuku,ISBN,JudulBuku,Penulis,TahunTerbit,Stok,Harga,IdPenerbit);

            editbook.ShowDialog();
            TampilData();
        }

        private void DataBuku_Load(object sender, EventArgs e)
        {

        }
    }
}
