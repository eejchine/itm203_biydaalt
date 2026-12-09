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
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            picLogo.Image = Tuslah.Zurag("selem3.png");

            // SQL Server ажиллаж байгаа эсэхийг шалгана
            try
            {
                DB.Unsh("SELECT TOP 1 Id FROM Togloogch");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("SQL Server-тэй холбогдож чадсангүй. BaatarDB.sql-ийг ажиллуулсан уу?\n\n" + ex.Message);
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
                MessageBox.Show("Нэр эсвэл нууц үг буруу байна.");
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
                MessageBox.Show("Нэрээ бичээд, 4-өөс дээш тэмдэгттэй нууц үг оруулна уу.");
                return;
            }

            DataTable t = DB.Unsh("SELECT Id FROM Togloogch WHERE Ner = @ner", new SqlParameter("@ner", ner));
            if (t.Rows.Count > 0)
            {
                MessageBox.Show("Ийм нэртэй тоглогч байна. Өөр нэр сонгоно уу.");
                return;
            }

            DB.Hiih("INSERT INTO Togloogch (Ner, NuutsUg) VALUES (@ner, HASHBYTES('SHA2_256', @nuuts))",
                new SqlParameter("@ner", ner),
                new SqlParameter("@nuuts", txtNuuts.Text));

            MessageBox.Show("Амжилттай бүртгэгдлээ! Одоо Нэвтрэх товчийг дарна уу.");
        }
    }
}
