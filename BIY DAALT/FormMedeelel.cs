namespace BIY_DAALT
{
    // Мэдэгдэл, асуулт харуулдаг цонх (MessageBox-ын оронд)
    public partial class FormMedeelel : Form
    {
        public FormMedeelel(string garchig, string bichig, string zurag, bool asuult)
        {
            InitializeComponent();
            Dizain.Tohiruulah(this, "dev_tsonh.png", false);

            lblGarchig.Text = garchig;
            lblBichig.Text = bichig;
            picZurag.Image = Dizain.Zurag(zurag, 96);

            // Асуулт биш бол ганц "За" товч харагдана
            if (!asuult)
            {
                btnUgui.Visible = false;
                btnTiim.Text = "За";
                btnTiim.Left = 140;
            }
        }
    }
}
