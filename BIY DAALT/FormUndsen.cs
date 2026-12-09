namespace BIY_DAALT
{
    // 3-р цонх: ҮНДСЭН ЦЭС
    public partial class FormUndsen : Form
    {
        public FormUndsen()
        {
            InitializeComponent();
        }

        private void FormUndsen_Load(object sender, EventArgs e)
        {
            picBaatar.Image = Tuslah.Zurag(Togloogch.Zurag);
            Haruulah();
        }

        // Тоглогчийн мэдээллийг SQL-ээс уншиж дэлгэцэнд гаргана
        private void Haruulah()
        {
            Togloogch.Shinechleh();

            lblNer.Text = Togloogch.Ner;
            lblBaatar.Text = Togloogch.Baatar + ", " + Togloogch.Tuvshin + "-р түвшин";
            lblAmi.Text = "Амь: " + Togloogch.Ami;
            lblDovtolgoo.Text = "Довтолгоо: " + Togloogch.Dovtolgoo;
            lblHamgaalalt.Text = "Хамгаалалт: " + Togloogch.Hamgaalalt;
            lblAlt.Text = "Алт: " + Togloogch.Alt;

            // 100 оноо тутамд түвшин ахина. % нь хуваасны үлдэгдэл.
            int onoo = Togloogch.Onoo % 100;
            pnlOnoo.Width = pnlOnooHuree.Width * onoo / 100;
            lblOnoo.Text = "Дараагийн түвшин хүртэл " + (100 - onoo) + " оноо";
        }

        private void btnTulaan_Click(object sender, EventArgs e)
        {
            new FormTulaan().ShowDialog();
            Haruulah();
        }

        private void btnDelguur_Click(object sender, EventArgs e)
        {
            new FormDelguur().ShowDialog();
            Haruulah();
        }

        private void btnTsunh_Click(object sender, EventArgs e)
        {
            new FormTsunh().ShowDialog();
            Haruulah();
        }

        private void btnShildeg_Click(object sender, EventArgs e)
        {
            new FormShildeg().ShowDialog();
        }

        private void btnGarah_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
