using System.Data;
using System.Drawing.Drawing2D;
using Microsoft.Data.SqlClient;

namespace BIY_DAALT
{
    // 5-р цонх: ТУЛААН
    public partial class FormTulaan : Form
    {
        Random sanamsargui = new Random();
        bool duussan;              // тулаан дууссан эсэх

        // Мангас
        DataRow mangas;            // SQL-ээс уншсан мэдээлэл
        string mangasNer;
        string chadvar;            // тусгай чадвар
        int mangasAmi, mangasDeedAmi;
        int mangasEelj;            // мангас хэд дэх ээлжээ хийж байна
        bool mangasBeldsen;        // хүчээ цуглуулсан, дараа нь хүчтэй довтолно
        bool amilsan;              // араг яс нэг удаа амилсан эсэх

        // Баатар
        int baatarAmi;
        bool hamgaalsan;           // энэ ээлжинд хамгаалсан эсэх
        bool huldsun;              // хөлдсөн бол нэг ээлж алдана
        int shatalt;               // хэдэн ээлж шатах

        // Цохилтын хэмжүүр
        bool hemjuurYavj;          // хэмжүүр гүйж байна
        bool huchtei;              // хүчтэй цохилт эсэх
        int zaagch;                // заагчийн байрлал: 0-ээс 400 хүртэл, дунд нь 200
        int zaagchHurd;            // заагчийн хурд

        // Хөдөлгөөн
        string hodolgoon = "";     // "baatar", "mangas", "belden", "em", "hamgaalah"
        string hoorohBichig = "";  // дээшээ хөөрөх бичиг, жишээ нь "-15"
        int alham;                 // хөдөлгөөний алхам: 0-ээс 30 хүртэл

        Image devsger, baatarZurag, mangasZurag, anhaarZurag, bambaiZurag;
        Font jijigFont = new Font("Segoe UI", 11, FontStyle.Bold);
        Font tomFont = new Font("Segoe UI", 26, FontStyle.Bold);

        public FormTulaan(DataRow songosonMangas)
        {
            InitializeComponent();
            Dizain.Tohiruulah(this, "dev_tsonh.png", true);
            mangas = songosonMangas;
        }

        private void FormTulaan_Load(object sender, EventArgs e)
        {
            // Мангас бүр өөрийн дэвсгэртэй: salst.png -> dev_salst.png
            devsger = Dizain.Zurag("dev_" + mangas["Zurag"]);
            baatarZurag = Dizain.Zurag(Togloogch.Zurag);
            mangasZurag = Dizain.Zurag(mangas["Zurag"].ToString());
            anhaarZurag = Dizain.Zurag("anhaar.png");
            bambaiZurag = Dizain.Zurag("bambai.png");

            btnDovtloh.Image = Dizain.Zurag("selem2.png", 32);
            btnHuchtei.Image = Dizain.Zurag("selem3.png", 32);
            btnHamgaalah.Image = Dizain.Zurag("bambai.png", 32);
            btnEm.Image = Dizain.Zurag("em1.png", 32);
            btnButsah.Image = Dizain.Zurag("haalga.png", 32);

            TulaanEhleh();
        }

        // Бүх зүйлийг эхний байдалд оруулна. Дахин тулалдахад бас дуудна.
        private void TulaanEhleh()
        {
            mangasNer = mangas["Ner"].ToString();
            chadvar = mangas["Chadvar"].ToString();
            mangasDeedAmi = (int)mangas["Ami"];
            mangasAmi = mangasDeedAmi;
            mangasEelj = 0;
            mangasBeldsen = false;
            amilsan = false;

            baatarAmi = Togloogch.Ami;
            hamgaalsan = false;
            huldsun = false;
            shatalt = 0;

            duussan = false;
            lstLog.Items.Clear();
            Log(mangasNer + " гарч ирлээ! Чадвар: " + chadvar + ". " + mangas["Tailbar"]);
            picTalbar.Invalidate();
        }

        // ========== ТОГЛОГЧИЙН ҮЙЛДЛҮҮД ==========
        // Хөдөлгөөн явж байхад (timer1.Enabled) товч ажиллахгүй

        private void btnDovtloh_Click(object sender, EventArgs e)
        {
            Zorih(false);
        }

        private void btnHuchtei_Click(object sender, EventArgs e)
        {
            Zorih(true);
        }

        // Хэмжүүр гүйж байхад талбар дээр дарж бас цохиж болно
        private void picTalbar_Click(object sender, EventArgs e)
        {
            if (hemjuurYavj) Tsohih();
        }

        private void btnHamgaalah_Click(object sender, EventArgs e)
        {
            if (timer1.Enabled) return;

            hamgaalsan = true;
            Log("Та бамбайгаа өргөлөө.");
            HodolgoonEhleh("hamgaalah", "Хамгаал!");
        }

        private void btnEm_Click(object sender, EventArgs e)
        {
            if (timer1.Enabled) return;

            DataTable t = DB.Unsh(@"SELECT c.Id, z.Ner, z.Huch
                                    FROM Tsunh c JOIN Zevseg z ON z.Id = c.ZevsegId
                                    WHERE c.TogloogchId = @id AND z.Turul = N'Эм'
                                    ORDER BY z.Huch DESC", new SqlParameter("@id", Togloogch.Id));
            if (t.Rows.Count == 0)
            {
                Dizain.Medegdel("Эм алга", "Дэлгүүрээс эм худалдаж аваарай.", "em1.png");
                return;
            }

            DataRow em = t.Rows[0];
            baatarAmi = Math.Min(Togloogch.Ami, baatarAmi + (int)em["Huch"]);

            // Эмийн тоог нэгээр хасна, дууссан бол устгана
            DB.Hiih(@"UPDATE Tsunh SET Too = Too - 1 WHERE Id = @em;
                      DELETE FROM Tsunh WHERE Id = @em AND Too = 0", new SqlParameter("@em", em["Id"]));

            Log("Та " + em["Ner"] + " уулаа. Амь +" + em["Huch"]);
            HodolgoonEhleh("em", "+" + em["Huch"]);
        }

        private void btnButsah_Click(object sender, EventArgs e)
        {
            Close();       // FormTulaan_FormClosing дуудагдаж, буцах цонх гарна
        }

        // ========== ЦОХИЛТЫН ХЭМЖҮҮР ==========

        // Эхний даралт: хэмжүүр гүйж эхэлнэ. Хоёр дахь даралт: зогсоож цохино.
        private void Zorih(bool huchteiTsohilt)
        {
            if (hemjuurYavj) { Tsohih(); return; }
            if (timer1.Enabled) return;

            huchtei = huchteiTsohilt;
            hemjuurYavj = true;
            zaagch = 0;

            // Мангас хүчтэй байх тусам хэмжүүр хурдан гүйнэ
            zaagchHurd = 6 + (int)mangas["Tuvshin"] / 2;
            if (huchtei) zaagchHurd += 3;
            if (chadvar == "Тор шидэх") zaagchHurd += 4;
            timer1.Start();
        }

        // Заагч дундаа (200) ойр байх тусам хохирол их
        private void Tsohih()
        {
            hemjuurYavj = false;
            int zai = Math.Abs(zaagch - 200);

            double urjih = 0.5;                   // улаан: сул цохилт
            string unelgee = "Сул";
            if (zai <= 80) { urjih = 1; unelgee = "Сайн"; }      // шар
            if (zai <= 20) { urjih = 1.5; unelgee = "ТӨГС"; }    // ногоон

            // Хүчтэй цохилт 2 дахин их хохиролтой, гэхдээ улаан дээр бол алдана
            if (huchtei)
            {
                urjih = urjih * 2;
                if (zai > 80) urjih = 0;
            }

            // Бүдгэрсэн сүнс 25%-ийн магадлалтай мултарна
            if (chadvar == "Бүдгэрэх" && sanamsargui.Next(100) < 25)
            {
                urjih = 0;
                Log(mangasNer + " бүдгэрч мултарлаа!");
            }

            if (urjih == 0)
            {
                Log("Та оносонгүй!");
                HodolgoonEhleh("baatar", "Алдлаа!");
                return;
            }

            int hohirol = Hohirol(Togloogch.Dovtolgoo, (int)mangas["Hamgaalalt"], urjih);
            mangasAmi = Math.Max(0, mangasAmi - hohirol);
            Log(unelgee + " цохилт! Та " + hohirol + " хохирол учрууллаа.");
            HodolgoonEhleh("baatar", "-" + hohirol);
        }

        // ========== ТУЛААНЫ ДҮРЭМ ==========

        // Хохирол = (довтолгоо - хамгаалалт + санамсаргүй тоо) x үржих. Хамгийн багадаа 1.
        private int Hohirol(int dovtolgoo, int hamgaalalt, double urjih)
        {
            int hohirol = Math.Max(1, dovtolgoo - hamgaalalt + sanamsargui.Next(-3, 4));
            return Math.Max(1, (int)(hohirol * urjih));
        }

        private void MangasEelj()
        {
            mangasEelj++;

            // 3 дахь ээлж бүртээ хүчээ цуглуулна. Энэ ээлжинд довтлохгүй.
            if (!mangasBeldsen && mangasEelj % 3 == 0)
            {
                mangasBeldsen = true;
                hamgaalsan = false;
                Log("АНХААР! " + mangasNer + " хүчээ цуглуулж байна. Хамгаал!");

                if (chadvar == "Сэргэх")
                {
                    mangasAmi = Math.Min(mangasDeedAmi, mangasAmi + mangasDeedAmi / 6);
                    Log(mangasNer + " амиа нөхлөө.");
                }
                HodolgoonEhleh("belden", "Аюул!");
                return;
            }

            // Хохирлыг бодно
            double urjih = 1;
            if (mangasBeldsen) urjih = 2.2;
            if (mangasBeldsen && chadvar == "Галт амьсгал") urjih = 3;
            if (chadvar == "Уурлах" && mangasAmi < mangasDeedAmi / 2) urjih = urjih * 1.4;

            // Хамгаалбал хохирол 30% болно. Эрлэг хааны хар шидийн эсрэг 60%.
            if (hamgaalsan && chadvar == "Хар шид") urjih = urjih * 0.6;
            else if (hamgaalsan) urjih = urjih * 0.3;

            int hohirol = Hohirol((int)mangas["Dovtolgoo"], Togloogch.Hamgaalalt, urjih);
            baatarAmi = Math.Max(0, baatarAmi - hohirol);
            Log(mangasNer + " танд " + hohirol + " хохирол учрууллаа.");

            if (hamgaalsan && mangasBeldsen)
            {
                // Хүчтэй довтолгоог хамгаалбал хариу цохино
                int hariu = Hohirol(Togloogch.Dovtolgoo, (int)mangas["Hamgaalalt"], 1);
                mangasAmi = Math.Max(0, mangasAmi - hariu);
                Log("Хариу цохилт! Та " + hariu + " хохирол учрууллаа.");
            }
            if (!hamgaalsan)
            {
                // Хамгаалаагүй бол тусгай чадвар үйлчилнэ
                if (chadvar == "Цус сорох") mangasAmi = Math.Min(mangasDeedAmi, mangasAmi + hohirol / 2);
                if (chadvar == "Шатаах") shatalt = 2;
                if (chadvar == "Хөлдөөх" && mangasBeldsen) huldsun = true;
            }

            mangasBeldsen = false;
            hamgaalsan = false;
            HodolgoonEhleh("mangas", "-" + hohirol);
        }

        // Баатрын ээлж эхлэхэд шатах, хөлдөхийг шалгана
        private void BaatarEelj()
        {
            if (shatalt > 0)
            {
                shatalt--;
                int hohirol = (int)mangas["Dovtolgoo"] / 5;
                baatarAmi = Math.Max(0, baatarAmi - hohirol);
                Log("Та шатаж, " + hohirol + " амь алдлаа.");
                if (baatarAmi == 0) { Duusgah(false); return; }
            }

            if (huldsun)
            {
                huldsun = false;
                Log("Та хөлдсөн тул ээлжээ алдлаа!");
                MangasEelj();
            }
        }

        // ========== ХӨДӨЛГӨӨН ==========

        private void HodolgoonEhleh(string hen, string bichig)
        {
            hodolgoon = hen;
            hoorohBichig = bichig;
            alham = 0;
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            picTalbar.Invalidate();        // picTalbar_Paint дахин ажиллаж, шинээр зурна

            // Хэмжүүр гүйж байвал зөвхөн заагчийг хөдөлгөнө
            if (hemjuurYavj)
            {
                zaagch += zaagchHurd;
                if (zaagch <= 0 || zaagch >= 400) zaagchHurd = -zaagchHurd;   // захад хүрээд буцна
                return;
            }

            alham++;
            if (alham < 30) return;

            // Хөдөлгөөн дууслаа. Дараа нь юу болох вэ?
            timer1.Stop();
            if (mangasAmi == 0 && chadvar == "Амилах" && !amilsan)
            {
                amilsan = true;
                mangasAmi = mangasDeedAmi * 4 / 10;
                Log(mangasNer + " дахин амиллаа!");
                HodolgoonEhleh("belden", "Амиллаа!");
            }
            else if (mangasAmi == 0) Duusgah(true);
            else if (baatarAmi == 0) Duusgah(false);
            else if (hodolgoon == "mangas" || hodolgoon == "belden") BaatarEelj();
            else MangasEelj();
        }

        // ========== ЗУРАХ ==========

        private void picTalbar_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.InterpolationMode = InterpolationMode.NearestNeighbor;   // пиксел зураг тод харагдана
            g.PixelOffsetMode = PixelOffsetMode.Half;

            bool hodolj = timer1.Enabled && !hemjuurYavj;
            int baatarX = 130;
            int mangasX = 550;
            if (hodolj)
            {
                int uragsh = alham <= 15 ? alham * 8 : (30 - alham) * 8;   // урагш гүйгээд буцна
                int chichreh = alham % 4 < 2 ? 6 : -6;                     // цохиулаад чичирнэ

                if (hodolgoon == "baatar") { baatarX += uragsh; mangasX += chichreh; }
                if (hodolgoon == "mangas") { mangasX -= uragsh; baatarX += chichreh; }
                if (hodolgoon == "belden") { mangasX += chichreh; }
            }

            g.DrawImage(devsger, 0, 0, 840, 330);

            Brush suuder = new SolidBrush(Color.FromArgb(110, 0, 0, 0));
            g.FillEllipse(suuder, baatarX + 10, 286, 140, 24);
            g.FillEllipse(suuder, mangasX + 10, 286, 140, 24);
            g.DrawImage(baatarZurag, baatarX, 140, 160, 160);
            g.DrawImage(mangasZurag, mangasX, 140, 160, 160);

            if (hamgaalsan) g.DrawImage(bambaiZurag, baatarX + 110, 190, 96, 96);
            if (mangasBeldsen) g.DrawImage(anhaarZurag, mangasX + 56, 88, 48, 48);

            AmiZurah(g, 20, Togloogch.Ner, baatarAmi, Togloogch.Ami, Brushes.LimeGreen);
            AmiZurah(g, 540, mangasNer, mangasAmi, mangasDeedAmi, Brushes.Crimson);

            if (shatalt > 0) g.DrawString("Шатаж байна!", jijigFont, Brushes.Orange, 30, 82);
            if (huldsun) g.DrawString("Хөлдсөн!", jijigFont, Brushes.LightBlue, 30, 82);

            if (hemjuurYavj) HemjuurZurah(g);

            // Хохирлын тоо дээшээ хөөрнө
            if (hodolj)
            {
                int x = hodolgoon == "baatar" || hodolgoon == "belden" ? 580 : 160;
                Brush ungu = hodolgoon == "em" || hodolgoon == "hamgaalah" ? Brushes.LightGreen : Brushes.Yellow;
                g.DrawString(hoorohBichig, tomFont, Brushes.Black, x + 2, 142 - alham * 2);
                g.DrawString(hoorohBichig, tomFont, ungu, x, 140 - alham * 2);
            }
        }

        // Нэр болон амины зурвасыг зурна
        private void AmiZurah(Graphics g, int x, string ner, int ami, int deedAmi, Brush ungu)
        {
            g.FillRectangle(new SolidBrush(Color.FromArgb(190, 16, 12, 30)), x, 16, 280, 62);
            g.DrawString(ner, jijigFont, Brushes.White, x + 10, 20);
            g.DrawString(ami + " / " + deedAmi, jijigFont, Brushes.Gold, x + 190, 20);
            g.FillRectangle(Brushes.Black, x + 12, 50, 256, 16);
            g.FillRectangle(ungu, x + 12, 50, 256 * ami / deedAmi, 16);
        }

        // Улаан, шар, ногоон хэмжүүр зурна
        private void HemjuurZurah(Graphics g)
        {
            g.FillRectangle(new SolidBrush(Color.FromArgb(200, 16, 12, 30)), 205, 88, 430, 78);
            g.DrawString("Ногоон дээр ирэхэд дахин дар!", jijigFont, Brushes.White, 300, 92);
            g.FillRectangle(Brushes.Firebrick, 220, 124, 400, 24);
            g.FillRectangle(Brushes.Goldenrod, 340, 124, 160, 24);
            g.FillRectangle(Brushes.LimeGreen, 400, 124, 40, 24);
            g.FillRectangle(Brushes.White, 217 + zaagch, 116, 6, 40);
        }

        // ========== ТУЛААН ДУУСАХ, БУЦАХ ==========

        // Үр дүнг SQL-д хадгална
        private void Duusgah(bool yalsan)
        {
            duussan = true;
            picTalbar.Invalidate();

            DB.Hiih("INSERT INTO Tulaan (TogloogchId, MangasId, Yalsan) VALUES (@id, @mangas, @yalsan)",
                new SqlParameter("@id", Togloogch.Id),
                new SqlParameter("@mangas", mangas["Id"]),
                new SqlParameter("@yalsan", yalsan));

            string garchig = "ЯЛАГДАЛ";
            string bichig = "Бүү шантар! Зэвсэг, хуяг, эм аваад\nдахин оролдоорой.";
            string zurag = "yalagdal.png";

            if (yalsan)
            {
                DB.Hiih("UPDATE Togloogch SET Alt = Alt + @alt, Onoo = Onoo + @onoo WHERE Id = @id",
                    new SqlParameter("@alt", mangas["Alt"]),
                    new SqlParameter("@onoo", mangas["Onoo"]),
                    new SqlParameter("@id", Togloogch.Id));

                int huuchinTuvshin = Togloogch.Tuvshin;
                Togloogch.Shinechleh();
                if (Togloogch.Tuvshin > huuchinTuvshin)
                    Dizain.Medegdel("ТҮВШИН АХИЛАА!", "Та " + Togloogch.Tuvshin + "-р түвшинд хүрлээ.\nАмь, довтолгоо, хамгаалалт нэмэгдлээ.", "od.png");

                garchig = "ЯЛАЛТ!";
                bichig = "+" + mangas["Alt"] + " алт\n+" + mangas["Onoo"] + " оноо";
                zurag = "tsom.png";
            }

            DialogResult hariu = new FormButsah(garchig, bichig, zurag, "Дахин тулалдах").ShowDialog();
            if (hariu == DialogResult.OK) TulaanEhleh();
            else DialogResult = hariu;       // цонх хаагдаж, хариу нь FormMangas руу очно
        }

        // Тулааны дундуур хаавал буцах цонх гарна
        private void FormTulaan_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (duussan) return;

            bool yavjBaisan = timer1.Enabled;
            timer1.Stop();

            DialogResult hariu = new FormButsah("ТҮР ЗОГСЛОО", "Тулаанаас буцвал шагнал авахгүй.", "haalga.png", "Үргэлжлүүлэх").ShowDialog();
            if (hariu == DialogResult.Retry || hariu == DialogResult.Abort)
            {
                DialogResult = hariu;        // буцна
            }
            else
            {
                e.Cancel = true;             // хаахгүй, тулаан үргэлжилнэ
                if (yavjBaisan) timer1.Start();
            }
        }

        private void Log(string bichig)
        {
            lstLog.Items.Add("  " + bichig);
            if (lstLog.Items.Count > 5) lstLog.Items.RemoveAt(0);   // сүүлийн 5 мөрийг л үлдээнэ
        }
    }
}
