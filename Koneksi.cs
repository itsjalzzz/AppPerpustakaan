using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace AppPerpustakaan
{
    public class Koneksi
    {
        public static SqlConnection GetConnection() 
        {
            return new SqlConnection("Data Source=LAB-PDA-97\\SQLEXPRESS; Initial Catalog=AppPerpus; uid=sa; pwd=pplg");
        }
    }
}
