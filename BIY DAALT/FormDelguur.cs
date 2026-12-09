using System.Data;
using Microsoft.Data.SqlClient;

namespace BIY_DAALT
{
    // 6-р цонх: ДЭЛГҮҮР
    public partial class FormDelguur : Form
    {
        public FormDelguur()
        {
            InitializeComponent();
            Dizain.Tohiruulah(this, "dev_tsonh.png", true);
        }

        private void FormDelguur_Load(object sender, EventArgs e)
        {
            picAlt.Image = Dizain.Zurag("zoos.png", 48);
            lblAlt.Text = Togloogch.Alt.ToString();

            DataTable t = DB.Unsh("SELECT * FROM Zevseg ORDER BY Id");
            foreach (DataRow r in t.Rows)
            {
                string turul = r["Turul"].ToString();
                string nemegdel = "Довтолгоо +";
                if (turul == "Хуяг") nemegdel = "Хамгаалалт +";
                if (turul == "Эм") nemegdel = "Амь +";

                Button kart = Dizain.Kart(r["Zurag"].ToString(),
                    r["Ner"] + "\n\n" + nemegdel + r["Huch"] + "\nҮнэ: " + r["Une"] + " алт");
                kart.Tag = r;                 // аль бараа гэдгийг картад хадгална
                kart.Click += Kart_Click;
                flpBaraa.Controls.Add(kart);
            }
        }

        // Карт дээр дарахад худалдаж авна
        private void Kart_Click(object sender, EventArgs e)
        {
            DataRow r = (DataRow)((Button)sender).Tag;
            int une = (int)r["Une"];

            // Энэ бараа цүнхэнд байгаа эсэхийг шалгана
            DataTable bgaa = DB.Unsh("SELECT Id FROM Tsunh WHERE TogloogchId = @id AND ZevsegId = @zevseg",
                new SqlParameter("@id", Togloogch.Id),
                new SqlParameter("@zevseg", r["Id"]));

            if (bgaa.Rows.Count > 0 && r["Turul"].ToString() != "Эм")
            {
                Dizain.Medegdel(r["Ner"].ToString(), "Энэ танд аль хэдийн байна.", r["Zurag"].ToString());
                return;
            }
            if (Togloogch.Alt < une)
            {
                Dizain.Medegdel("Алт хүрэлцэхгүй", "Мангас ялж алт цуглуулаарай.", "zoos.png");
                return;
            }
            if (!Dizain.Asuult(r["Ner"].ToString(), une + " алтаар авах уу?", r["Zurag"].ToString())) return;

            // Алтыг хасна
            DB.Hiih("UPDATE Togloogch SET Alt = Alt - @une WHERE Id = @id",
                new SqlParameter("@une", une),
                new SqlParameter("@id", Togloogch.Id));

            // Цүнхэнд байгаа бол тоог нэмнэ, байхгүй бол шинээр нэмнэ
            if (bgaa.Rows.Count > 0)
                DB.Hiih("UPDATE Tsunh SET Too = Too + 1 WHERE Id = @tsunh",
                    new SqlParameter("@tsunh", bgaa.Rows[0]["Id"]));
            else
                DB.Hiih("INSERT INTO Tsunh (TogloogchId, ZevsegId) VALUES (@id, @zevseg)",
                    new SqlParameter("@id", Togloogch.Id),
                    new SqlParameter("@zevseg", r["Id"]));

            Togloogch.Shinechleh();
            lblAlt.Text = Togloogch.Alt.ToString();
            Dizain.Medegdel("Худалдаж авлаа!", r["Ner"] + " цүнхэнд орлоо.", r["Zurag"].ToString());
        }
    }
}
