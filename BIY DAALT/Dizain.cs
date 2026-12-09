using System.Drawing.Drawing2D;

namespace BIY_DAALT
{
    // Бүх цонхны харагдах байдлыг (дизайныг) хариуцдаг класс
    public static class Dizain
    {
        static Color altanUngu = Color.FromArgb(255, 200, 60);
        static Color harUngu = Color.FromArgb(16, 12, 30);
        static Point darsanTseg;      // цонхыг чирэхэд хэрэглэнэ

        // ---------- ЦОНХ ----------

        // Цонхонд дэвсгэр зураг, алтан хүрээ, өөрийн гарчиг тавина. Цонх бүр эхлэхдээ дуудна.
        // butsahTovch = true бол X-ийн оронд алтан "Буцах" товч гарна.
        public static void Tohiruulah(Form tsonh, string devsger, bool butsahTovch)
        {
            tsonh.Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            tsonh.BackgroundImage = Zurag(devsger);
            tsonh.BackgroundImageLayout = ImageLayout.Stretch;
            tsonh.Padding = new Padding(2);
            tsonh.Paint += Huree_Paint;

            // Дээд талын гарчиг
            Label garchig = new Label();
            garchig.Text = tsonh.Text;
            garchig.Dock = DockStyle.Top;
            garchig.Height = 36;
            garchig.BackColor = harUngu;
            garchig.ForeColor = altanUngu;
            garchig.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            garchig.TextAlign = ContentAlignment.MiddleCenter;
            garchig.MouseDown += Garchig_MouseDown;
            garchig.MouseMove += Garchig_MouseMove;

            // Хаах буюу буцах товч
            Button haah = new Button();
            haah.Text = "X";
            haah.Dock = DockStyle.Right;
            haah.Width = 46;
            haah.FlatStyle = FlatStyle.Flat;
            haah.FlatAppearance.BorderSize = 0;
            haah.FlatAppearance.MouseOverBackColor = Color.FromArgb(200, 50, 60);
            haah.ForeColor = Color.White;
            haah.TabStop = false;
            haah.Click += Haah_Click;

            if (butsahTovch)
            {
                haah.Text = "← Буцах";
                haah.Dock = DockStyle.Left;
                haah.Width = 110;
                haah.BackColor = altanUngu;
                haah.ForeColor = harUngu;
                haah.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 225, 130);
                haah.Cursor = Cursors.Hand;
            }

            garchig.Controls.Add(haah);
            tsonh.Controls.Add(garchig);

            // Цонх аажмаар тодорч гарч ирнэ
            tsonh.Opacity = 0;
            tsonh.Shown += Tsonh_Shown;
        }

        // Цонхны эргэн тойронд алтан хүрээ зурна
        static void Huree_Paint(object sender, PaintEventArgs e)
        {
            Form tsonh = (Form)sender;
            e.Graphics.DrawRectangle(new Pen(altanUngu, 2), 1, 1, tsonh.Width - 2, tsonh.Height - 2);
        }

        // Гарчгаас нь чирж цонхыг зөөнө
        static void Garchig_MouseDown(object sender, MouseEventArgs e)
        {
            darsanTseg = e.Location;
        }

        static void Garchig_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;

            Form tsonh = ((Label)sender).FindForm();
            tsonh.Left += e.X - darsanTseg.X;
            tsonh.Top += e.Y - darsanTseg.Y;
        }

        static void Haah_Click(object sender, EventArgs e)
        {
            ((Button)sender).FindForm().Close();
        }

        static void Tsonh_Shown(object sender, EventArgs e)
        {
            System.Windows.Forms.Timer tsag = new System.Windows.Forms.Timer();
            tsag.Interval = 15;
            tsag.Tag = sender;        // аль цонх гэдгийг хадгална
            tsag.Tick += Todroh_Tick;
            tsag.Start();
        }

        static void Todroh_Tick(object sender, EventArgs e)
        {
            System.Windows.Forms.Timer tsag = (System.Windows.Forms.Timer)sender;
            Form tsonh = (Form)tsag.Tag;

            if (tsonh.IsDisposed || tsonh.Opacity >= 1) tsag.Dispose();
            else tsonh.Opacity += 0.1;
        }

        // ---------- МЭДЭГДЭЛ (цагаан MessageBox-ын оронд) ----------

        public static void Medegdel(string garchig, string bichig, string zurag)
        {
            new FormMedeelel(garchig, bichig, zurag, false).ShowDialog();
        }

        // Тийм гэвэл true, Үгүй гэвэл false буцаана
        public static bool Asuult(string garchig, string bichig, string zurag)
        {
            return new FormMedeelel(garchig, bichig, zurag, true).ShowDialog() == DialogResult.OK;
        }

        // ---------- ЗУРАГ, КАРТ ----------

        // Zurag хавтаснаас зураг уншина
        public static Image Zurag(string ner)
        {
            return Image.FromFile(Path.Combine(Application.StartupPath, "Zurag", ner));
        }

        // Зургийг хүссэн хэмжээгээр, тод хэвээр нь уншина
        public static Image Zurag(string ner, int hemjee)
        {
            Bitmap shine = new Bitmap(hemjee, hemjee);
            Graphics g = Graphics.FromImage(shine);
            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.PixelOffsetMode = PixelOffsetMode.Half;
            g.DrawImage(Zurag(ner), 0, 0, hemjee, hemjee);
            return shine;
        }

        // Зурагтай карт (товч) үүсгэнэ. Баатар, мангас, дэлгүүр, цүнх дөрвүүлээ ашигладаг.
        public static Button Kart(string zurag, string bichig)
        {
            Button kart = new Button();
            kart.Size = new Size(195, 220);
            kart.Image = Zurag(zurag, 96);
            kart.Text = bichig;
            kart.TextImageRelation = TextImageRelation.ImageAboveText;
            kart.FlatStyle = FlatStyle.Flat;
            kart.FlatAppearance.BorderColor = Color.FromArgb(96, 84, 140);
            kart.FlatAppearance.MouseOverBackColor = Color.FromArgb(120, 75, 180);
            kart.BackColor = Color.FromArgb(38, 33, 60);
            kart.ForeColor = Color.White;
            kart.Cursor = Cursors.Hand;
            return kart;
        }
    }
}
