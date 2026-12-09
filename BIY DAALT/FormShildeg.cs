using Microsoft.Data.SqlClient;

namespace BIY_DAALT
{
    // 7-р цонх: ШИЛДГҮҮД
    public partial class FormShildeg : Form
    {
        public FormShildeg()
        {
            InitializeComponent();
        }

        private void FormShildeg_Load(object sender, EventArgs e)
        {
            // Хамгийн өндөр оноотой 10 тоглогч
            dgvShildeg.DataSource = DB.Unsh(@"
                SELECT TOP 10
                       ROW_NUMBER() OVER (ORDER BY v.Onoo DESC) AS [Байр],
                       v.Ner     AS [Нэр],
                       v.Baatar  AS [Баатар],
                       v.Tuvshin AS [Түвшин],
                       v.Onoo    AS [Оноо],
                       (SELECT COUNT(*) FROM Tulaan t WHERE t.TogloogchId = v.Id AND t.Yalsan = 1) AS [Ялалт]
                FROM vTogloogch v
                ORDER BY v.Onoo DESC");

            // Миний сүүлийн 10 тулаан
            dgvTulaan.DataSource = DB.Unsh(@"
                SELECT TOP 10
                       m.Ner AS [Мангас],
                       CASE WHEN t.Yalsan = 1 THEN N'Ялсан' ELSE N'Ялагдсан' END AS [Үр дүн],
                       CONVERT(VARCHAR(16), t.Ognoo, 120) AS [Огноо]
                FROM Tulaan t
                JOIN Mangas m ON m.Id = t.MangasId
                WHERE t.TogloogchId = @id
                ORDER BY t.Id DESC", new SqlParameter("@id", Togloogch.Id));
        }
    }
}
