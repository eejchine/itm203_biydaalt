using System.Data;
using Microsoft.Data.SqlClient;

namespace BIY_DAALT
{
    // Одоо нэвтэрсэн байгаа тоглогчийн мэдээлэл. Бүх цонхноос харагдана.
    public static class Togloogch
    {
        public static int Id;
        public static string Ner;
        public static string Baatar;
        public static string Zurag;
        public static int Tuvshin;
        public static int Onoo;
        public static int Alt;
        public static int Ami;
        public static int Dovtolgoo;
        public static int Hamgaalalt;

        // SQL-ээс хамгийн сүүлийн мэдээллийг дахин уншина
        public static void Shinechleh()
        {
            DataTable t = DB.Unsh("SELECT * FROM vTogloogch WHERE Id = @id", new SqlParameter("@id", Id));
            DataRow r = t.Rows[0];

            Ner = r["Ner"].ToString();
            Baatar = r["Baatar"].ToString();
            Zurag = r["Zurag"].ToString();
            Tuvshin = (int)r["Tuvshin"];
            Onoo = (int)r["Onoo"];
            Alt = (int)r["Alt"];
            Ami = (int)r["Ami"];
            Dovtolgoo = (int)r["Dovtolgoo"];
            Hamgaalalt = (int)r["Hamgaalalt"];
        }
    }
}
