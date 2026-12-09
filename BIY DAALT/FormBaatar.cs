using System.Data;
using Microsoft.Data.SqlClient;

namespace BIY_DAALT
{
    // 2-р цонх: БААТАР СОНГОХ
    public partial class FormBaatar : Form
    {
        public FormBaatar()
        {
            InitializeComponent();
            Dizain.Tohiruulah(this, "dev_tsonh.png", true);
        }

        private void FormBaatar_Load(object sender, EventArgs e)
        {
            DataTable t = DB.Unsh("SELECT * FROM Baatar");

            // Баатар бүрт нэг карт үүсгэнэ
            foreach (DataRow r in t.Rows)
            {
                Button kart = Dizain.Kart(r["Zurag"].ToString(),
                    r["Ner"] + "\n\nАмь: " + r["Ami"] +
                    "\nДовтолгоо: " + r["Dovtolgoo"] +
                    "\nХамгаалалт: " + r["Hamgaalalt"]);
                kart.Tag = r;                 // аль баатар гэдгийг картад хадгална
                kart.Click += Kart_Click;
                flpBaatar.Controls.Add(kart);
            }
        }

        private void Kart_Click(object sender, EventArgs e)
        {
            DataRow r = (DataRow)((Button)sender).Tag;

            if (!Dizain.Asuult(r["Ner"].ToString(), "Энэ баатрыг сонгох уу?", r["Zurag"].ToString())) return;

            DB.Hiih("UPDATE Togloogch SET BaatarId = @baatar WHERE Id = @id",
                new SqlParameter("@baatar", r["Id"]),
                new SqlParameter("@id", Togloogch.Id));

            DialogResult = DialogResult.OK;   // цонх хаагдана
        }
    }
}
