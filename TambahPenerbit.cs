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
    public partial class TambahPenerbit : Form
    {
        public TambahPenerbit()
        {
            InitializeComponent();
        }

        private void btnBatal_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void clear()
        {
            txtAlamat.Text = "";
            txtNama.Text = "";
            txtTelp.Text = "";
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            
            using (SqlConnection conn = Koneksi.GetConnection())
            {
                string query = "INSERT INTO Penerbit(NamaPenerbit,Alamat,Telepon)" +
                     "VALUES (@NamaPenerbit,@Alamat,@Telepon)";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@NamaPenerbit", txtNama.Text);
                cmd.Parameters.AddWithValue("@Alamat", txtAlamat.Text);
                cmd.Parameters.AddWithValue("@Telepon", txtTelp.Text);

                conn.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("Berhasil Menyimpan Data");
            }
            this.Close();
        }
    }
}
