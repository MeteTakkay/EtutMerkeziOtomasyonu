using System;
using System.Data.SqlClient;

namespace EtutMerkeziOtomasyonu.DAL
{
    public class Baglanti
    {
        // SQL Server bağlantı cümlemiz (Connection String)
        public static SqlConnection bgl = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=DershaneDB;Integrated Security=True;TrustServerCertificate=True");
    }
}