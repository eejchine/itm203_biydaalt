using System.Data;

namespace BIY_DAALT
{
    // 4-р цонх: МАНГАС СОНГОХ
    public partial class FormMangas : Form
    {
        public FormMangas()
        {
            InitializeComponent();
            Dizain.Tohiruulah(this, "dev_tsonh.png", true);
        }

        private void FormMangas_Load(object sender, EventArgs e)
        {
            Haruulah();
        }

        // Бүх мангасыг карт болгож харуулна
        private void Haruulah()
        {
            flpMangas.Controls.Clear();

            DataTable t = DB.Unsh("SELECT * FROM Mangas ORDER BY Tuvshin");
            foreach (DataRow r in t.Rows)
            {
                Button kart;
                if (Togloogch.Tuvshin >= (int)r["Tuvshin"])
                {
                    kart = Dizain.Kart(r["Zurag"].ToString(),
                        r["Ner"] + "\n\nАмь: " + r["Ami"] + "   Довтолгоо: " + r["Dovtolgoo"] +
                        "\nЧадвар: " + r["Chadvar"] +
                        "\nШагнал: " + r["Alt"] + " алт");
                    kart.Tag = r;                 // аль мангас гэдгийг картад хадгална
                    kart.Click += Kart_Click;
                }
                else
                {
                    // Түвшин хүрээгүй бол цоожтой
                    kart = Dizain.Kart("tsooj.png", r["Ner"] + "\n\n" + r["Tuvshin"] + "-р түвшинд нээгдэнэ");
                    kart.ForeColor = Color.Gray;
                }
                flpMangas.Controls.Add(kart);
            }
        }

        private void Kart_Click(object sender, EventArgs e)
        {
            DataRow r = (DataRow)((Button)sender).Tag;
            DialogResult hariu = new FormTulaan(r).ShowDialog();

            // Буцах цонхон дээр "Үндсэн цэс" дарсан бол энэ цонх бас хаагдана
            if (hariu == DialogResult.Abort)
            {
                Close();
                return;
            }
            Haruulah();     // түвшин ахисан бол шинэ мангас нээгдэнэ
        }
    }
}
