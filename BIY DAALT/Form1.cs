using System.Data;
using Microsoft.Data.SqlClient;

namespace BIY_DAALT
{
    // 1-р цонх: НЭВТРЭХ, БҮРТГҮҮЛЭХ
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            Dizain.Tohiruulah(this, "dev_undsen.png", false);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            picDaichin.Image = Dizain.Zurag("daichin.png", 128);
            picHarvaach.Image = Dizain.Zurag("harvaach.png", 128);
            picShidten.Image = Dizain.Zurag("shidten.png", 128);

            // SQL Server ажиллаж байгаа эсэхийг шалгана
            try
            {
                DB.Unsh("SELECT TOP 1 Id FROM Togloogch");
            }
            catch (SqlException)
            {
                Dizain.Medegdel("SQL холбогдсонгүй", "SQL Server асаалттай эсэх, BaatarDB.sql-ийг\nажиллуулсан эсэхээ шалгана уу.", "anhaar.png");
                btnNevtreh.Enabled = false;
                btnBurtguuleh.Enabled = false;
            }
        }

        private void btnNevtreh_Click(object sender, EventArgs e)
        {
            // Нууц үгийг SQL дээр шифрлэж (HASHBYTES) хадгалдаг тул шифрлээд харьцуулна
            DataTable t = DB.Unsh(
                "SELECT Id, BaatarId FROM Togloogch WHERE Ner = @ner AND NuutsUg = HASHBYTES('SHA2_256', @nuuts)",
                new SqlParameter("@ner", txtNer.Text.Trim()),
                new SqlParameter("@nuuts", txtNuuts.Text));

            if (t.Rows.Count == 0)
            {
                Dizain.Medegdel("Анхаар", "Нэр эсвэл нууц үг буруу байна.", "anhaar.png");
                return;
            }

            Togloogch.Id = (int)t.Rows[0]["Id"];
            txtNuuts.Clear();

            // Анх удаа орж байвал эхлээд баатраа сонгоно
            if (t.Rows[0]["BaatarId"] == DBNull.Value)
            {
                if (new FormBaatar().ShowDialog() != DialogResult.OK) return;
            }

            Togloogch.Shinechleh();
            Hide();
            new FormUndsen().ShowDialog();
            Show();
        }

        private void btnBurtguuleh_Click(object sender, EventArgs e)
        {
            string ner = txtNer.Text.Trim();

            if (ner == "" || txtNuuts.Text.Length < 4)
            {
                Dizain.Medegdel("Анхаар", "Нэрээ бичээд, 4-өөс дээш тэмдэгттэй\nнууц үг оруулна уу.", "anhaar.png");
                return;
            }

            DataTable t = DB.Unsh("SELECT Id FROM Togloogch WHERE Ner = @ner", new SqlParameter("@ner", ner));
            if (t.Rows.Count > 0)
            {
                Dizain.Medegdel("Анхаар", "Ийм нэртэй тоглогч байна.\nӨөр нэр сонгоно уу.", "anhaar.png");
                return;
            }

            DB.Hiih("INSERT INTO Togloogch (Ner, NuutsUg) VALUES (@ner, HASHBYTES('SHA2_256', @nuuts))",
                new SqlParameter("@ner", ner),
                new SqlParameter("@nuuts", txtNuuts.Text));

            Dizain.Medegdel("Амжилттай!", "Та бүртгэгдлээ.\nОдоо Нэвтрэх товчийг дарна уу.", "od.png");
        }
    }
}
