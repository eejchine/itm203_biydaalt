using System.Data;
using Microsoft.Data.SqlClient;

namespace BIY_DAALT
{
    // 7-р цонх: ЦҮНХ
    public partial class FormTsunh : Form
    {
        public FormTsunh()
        {
            InitializeComponent();
            Dizain.Tohiruulah(this, "dev_tsonh.png", true);
        }

        private void FormTsunh_Load(object sender, EventArgs e)
        {
            Haruulah();
        }

        // Цүнхэнд байгаа бүх зүйлийг карт болгож харуулна
        private void Haruulah()
        {
            flpTsunh.Controls.Clear();

            DataTable t = DB.Unsh(@"SELECT c.Id, c.Too, c.Omsson, z.Ner, z.Turul, z.Huch, z.Zurag
                                    FROM Tsunh c JOIN Zevseg z ON z.Id = c.ZevsegId
                                    WHERE c.TogloogchId = @id
                                    ORDER BY z.Id", new SqlParameter("@id", Togloogch.Id));

            if (t.Rows.Count == 0)
                lblTailbar.Text = "Цүнх хоосон байна. Дэлгүүрээс юм аваарай.";

            foreach (DataRow r in t.Rows)
            {
                string bichig = r["Ner"] + "\n\nХүч: +" + r["Huch"] + "\nТоо: " + r["Too"];
                Button kart = Dizain.Kart(r["Zurag"].ToString(), bichig);

                // Өмссөн зүйл ногоон өнгөтэй
                if ((bool)r["Omsson"])
                {
                    kart.Text += "\nӨМССӨН";
                    kart.BackColor = Color.FromArgb(50, 150, 80);
                }

                kart.Tag = r;
                kart.Click += Kart_Click;
                flpTsunh.Controls.Add(kart);
            }
        }

        // Карт дээр дарахад өмсөнө
        private void Kart_Click(object sender, EventArgs e)
        {
            DataRow r = (DataRow)((Button)sender).Tag;

            if (r["Turul"].ToString() == "Эм")
            {
                Dizain.Medegdel(r["Ner"].ToString(), "Эмийг тулааны үед ууна.", r["Zurag"].ToString());
                return;
            }

            // Эхлээд ижил төрлийн зүйлийг тайлна (нэг сэлэм, нэг хуяг л өмсөнө)
            DB.Hiih(@"UPDATE Tsunh SET Omsson = 0
                      WHERE TogloogchId = @id AND ZevsegId IN (SELECT Id FROM Zevseg WHERE Turul = @turul)",
                new SqlParameter("@id", Togloogch.Id),
                new SqlParameter("@turul", r["Turul"]));

            // Дараа нь сонгосныг өмсөнө
            DB.Hiih("UPDATE Tsunh SET Omsson = 1 WHERE Id = @tsunh", new SqlParameter("@tsunh", r["Id"]));

            Haruulah();
        }
    }
}
