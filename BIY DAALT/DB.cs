using System.Data;
using Microsoft.Data.SqlClient;

namespace BIY_DAALT
{
    // SQL Server-тэй ажилладаг класс. Бүх цонх үүгээр дамжиж SQL рүү ханддаг.
    public static class DB
    {
        // Өөр компьютер дээр ажиллуулах бол Server= хэсгийг солино
        public static string Holbolt =
            "Server=localhost;Database=BaatarDB;Integrated Security=True;TrustServerCertificate=True";

        // SELECT: өгөгдөл уншаад хүснэгт болгож буцаана
        public static DataTable Unsh(string sql, params SqlParameter[] utguud)
        {
            using (SqlConnection con = new SqlConnection(Holbolt))
            {
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddRange(utguud);

                DataTable husnegt = new DataTable();
                new SqlDataAdapter(cmd).Fill(husnegt);
                return husnegt;
            }
        }

        // INSERT, UPDATE, DELETE: өгөгдөл өөрчилнө
        public static void Hiih(string sql, params SqlParameter[] utguud)
        {
            using (SqlConnection con = new SqlConnection(Holbolt))
            {
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddRange(utguud);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
