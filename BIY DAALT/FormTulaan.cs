using System.Data;
using Microsoft.Data.SqlClient;

namespace BIY_DAALT
{
    // 4-р цонх: ТУЛААН
    public partial class FormTulaan : Form
    {
        Random sanamsargui = new Random();
        DataRow mangas;      // сонгосон мангасын мэдээлэл
        int baatarAmi;       // баатрын үлдсэн амь
        int mangasAmi;       // мангасын үлдсэн амь

        public FormTulaan()
        {
            InitializeComponent();
        }

        private void FormTulaan_Load(object sender, EventArgs e)
        {
            lblBaatarNer.Text = Togloogch.Ner;
            picBaatar.Image = Tuslah.Zurag(Togloogch.Zurag);
            MangasAchaalah();
            Tovchnuud(false);
        }

        // Тоглогчийн түвшин хүрсэн мангасуудыг жагсаалтад гаргана
        private void MangasAchaalah()
        {
            cmbMangas.DisplayMember = "Ner";
            cmbMangas.ValueMember = "Id";
            cmbMangas.DataSource = DB.Unsh("SELECT * FROM Mangas WHERE Tuvshin <= @tuvshin ORDER BY Tuvshin",
                new SqlParameter("@tuvshin", Togloogch.Tuvshin));
        }

        private void cmbMangas_SelectedIndexChanged(object sender, EventArgs e)
        {
            mangas = ((DataRowView)cmbMangas.SelectedItem).Row;
            lblMangasNer.Text = mangas["Ner"].ToString();
            picMangas.Image = Tuslah.Zurag(mangas["Zurag"].ToString());
            lblShagnal.Text = "Шагнал: " + mangas["Alt"] + " алт, " + mangas["Onoo"] + " оноо";
            AmiDuurgeh();
        }

        private void btnEhleh_Click(object sender, EventArgs e)
        {
            lstLog.Items.Clear();
            Log(mangas["Ner"] + " гарч ирлээ!");
            AmiDuurgeh();
            btnEhleh.Enabled = false;
            cmbMangas.Enabled = false;
            Tovchnuud(true);
        }

        // ---------- Тоглогчийн 4 үйлдэл ----------

        private void btnDovtloh_Click(object sender, EventArgs e)
        {
            MangasCohih(Hohirol(Togloogch.Dovtolgoo, (int)mangas["Hamgaalalt"]));
        }

        // Хүчтэй цохилт: 2 дахин их хохирол, гэхдээ 60%-ийн магадлалтай онодог
        private void btnHuchtei_Click(object sender, EventArgs e)
        {
            if (sanamsargui.Next(100) < 60)
            {
                MangasCohih(2 * Hohirol(Togloogch.Dovtolgoo, (int)mangas["Hamgaalalt"]));
            }
            else
            {
                Log("Та оносонгүй!");
                lblMangasHohirol.Text = "Алдлаа!";
                MangasiinEelj();
            }
        }

        private void btnEm_Click(object sender, EventArgs e)
        {
            DataTable t = DB.Unsh(@"SELECT c.Id, z.Ner, z.Huch
                                    FROM Tsunh c JOIN Zevseg z ON z.Id = c.ZevsegId
                                    WHERE c.TogloogchId = @id AND z.Turul = N'Эм'
                                    ORDER BY z.Huch DESC", new SqlParameter("@id", Togloogch.Id));
            if (t.Rows.Count == 0)
            {
                MessageBox.Show("Танд эм алга. Дэлгүүрээс худалдаж аваарай.");
                return;
            }

            DataRow em = t.Rows[0];
            baatarAmi = Math.Min(Togloogch.Ami, baatarAmi + (int)em["Huch"]);
            Log("Та " + em["Ner"] + " уулаа. Амь +" + em["Huch"]);
            AmiHaruulah();

            // Эмийн тоог нэгээр хасна, дууссан бол устгана
            DB.Hiih(@"UPDATE Tsunh SET Too = Too - 1 WHERE Id = @em;
                      DELETE FROM Tsunh WHERE Id = @em AND Too = 0", new SqlParameter("@em", em["Id"]));

            MangasiinEelj();
        }

        private void btnZugtah_Click(object sender, EventArgs e)
        {
            Log("Та зугтлаа...");
            TulaanTugsuh();
        }

        // ---------- Тулааны дүрэм ----------

        // Хохирол = довтолгоо - хамгаалалт + санамсаргүй тоо. Хамгийн багадаа 1.
        private int Hohirol(int dovtolgoo, int hamgaalalt)
        {
            return Math.Max(1, dovtolgoo - hamgaalalt + sanamsargui.Next(-3, 4));
        }

        private void MangasCohih(int hohirol)
        {
            mangasAmi = Math.Max(0, mangasAmi - hohirol);
            lblMangasHohirol.Text = "-" + hohirol;
            Log("Та " + hohirol + " хохирол учрууллаа.");
            AmiHaruulah();

            if (mangasAmi == 0) Duusgah(true);
            else MangasiinEelj();
        }

        // Товчнуудыг түр хааж, timer ажиллуулна. 0.6 секундийн дараа мангас довтолно.
        private void MangasiinEelj()
        {
            Tovchnuud(false);
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();

            int hohirol = Hohirol((int)mangas["Dovtolgoo"], Togloogch.Hamgaalalt);
            baatarAmi = Math.Max(0, baatarAmi - hohirol);
            lblBaatarHohirol.Text = "-" + hohirol;
            Log(mangas["Ner"] + " танд " + hohirol + " хохирол учрууллаа.");
            AmiHaruulah();

            if (baatarAmi == 0) Duusgah(false);
            else Tovchnuud(true);
        }

        // Тулаан дуусахад үр дүнг SQL-д хадгална
        private void Duusgah(bool yalsan)
        {
            DB.Hiih("INSERT INTO Tulaan (TogloogchId, MangasId, Yalsan) VALUES (@id, @mangas, @yalsan)",
                new SqlParameter("@id", Togloogch.Id),
                new SqlParameter("@mangas", mangas["Id"]),
                new SqlParameter("@yalsan", yalsan));

            if (yalsan)
            {
                DB.Hiih("UPDATE Togloogch SET Alt = Alt + @alt, Onoo = Onoo + @onoo WHERE Id = @id",
                    new SqlParameter("@alt", mangas["Alt"]),
                    new SqlParameter("@onoo", mangas["Onoo"]),
                    new SqlParameter("@id", Togloogch.Id));

                int huuchinTuvshin = Togloogch.Tuvshin;
                Togloogch.Shinechleh();

                string medeelel = "ЯЛАЛТ!\n\n+" + mangas["Alt"] + " алт, +" + mangas["Onoo"] + " оноо";
                if (Togloogch.Tuvshin > huuchinTuvshin)
                    medeelel += "\n\nТҮВШИН АХИЛАА! Та " + Togloogch.Tuvshin + "-р түвшинд хүрлээ.";
                MessageBox.Show(medeelel);
            }
            else
            {
                MessageBox.Show("Та ялагдлаа... Зэвсэг, хуяг аваад дахин оролдоорой.");
            }

            TulaanTugsuh();
        }

        // Дараагийн тулаанд бэлдэнэ
        private void TulaanTugsuh()
        {
            object songosonMangas = cmbMangas.SelectedValue;
            MangasAchaalah();
            cmbMangas.SelectedValue = songosonMangas;

            btnEhleh.Enabled = true;
            cmbMangas.Enabled = true;
            Tovchnuud(false);
        }

        // ---------- Туслах функцууд ----------

        private void AmiDuurgeh()
        {
            baatarAmi = Togloogch.Ami;
            mangasAmi = (int)mangas["Ami"];
            lblBaatarHohirol.Text = "";
            lblMangasHohirol.Text = "";
            AmiHaruulah();
        }

        // Амины тоо болон өнгөт зурвасыг шинэчилнэ
        private void AmiHaruulah()
        {
            int mangasDeedAmi = (int)mangas["Ami"];

            lblBaatarAmi.Text = baatarAmi + " / " + Togloogch.Ami;
            pnlBaatarAmi.Width = pnlBaatarHuree.Width * baatarAmi / Togloogch.Ami;

            lblMangasAmi.Text = mangasAmi + " / " + mangasDeedAmi;
            pnlMangasAmi.Width = pnlMangasHuree.Width * mangasAmi / mangasDeedAmi;
        }

        private void Tovchnuud(bool idevhtei)
        {
            btnDovtloh.Enabled = idevhtei;
            btnHuchtei.Enabled = idevhtei;
            btnEm.Enabled = idevhtei;
            btnZugtah.Enabled = idevhtei;
        }

        private void Log(string bichig)
        {
            lstLog.Items.Add(bichig);
            lstLog.TopIndex = lstLog.Items.Count - 1;   // хамгийн сүүлийн мөр рүү гүйлгэнэ
        }
    }
}
