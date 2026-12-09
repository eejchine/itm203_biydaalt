namespace BIY_DAALT
{
    // БУЦАХ ЦОНХ: тулааныг түр зогсоох эсвэл дуусахад гарна
    // OK = үргэлжлүүлэх, Retry = мангас сонгох, Abort = үндсэн цэс
    public partial class FormButsah : Form
    {
        public FormButsah(string garchig, string bichig, string zurag, string ehniiTovch)
        {
            InitializeComponent();
            Dizain.Tohiruulah(this, "dev_tsonh.png", false);

            lblGarchig.Text = garchig;
            lblBichig.Text = bichig;
            picZurag.Image = Dizain.Zurag(zurag, 96);

            btnUrgeljluuleh.Text = " " + ehniiTovch;
            btnUrgeljluuleh.Image = Dizain.Zurag("selem2.png", 32);
            btnMangas.Image = Dizain.Zurag("salst.png", 32);
            btnUndsen.Image = Dizain.Zurag("haalga.png", 32);
        }
    }
}
