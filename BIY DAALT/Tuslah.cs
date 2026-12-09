namespace BIY_DAALT
{
    // Олон цонхонд хэрэглэгддэг туслах функцууд
    public static class Tuslah
    {
        // Zurag хавтаснаас зураг уншина
        public static Image Zurag(string ner)
        {
            return Image.FromFile(Path.Combine(Application.StartupPath, "Zurag", ner));
        }

        // Зурагтай карт (товч) үүсгэнэ. Баатар, дэлгүүр, цүнх гурвуулаа ашигладаг.
        public static Button Kart(string zurag, string bichig)
        {
            Button kart = new Button();
            kart.Size = new Size(195, 220);
            kart.Image = new Bitmap(Zurag(zurag), 80, 80);
            kart.Text = bichig;
            kart.TextImageRelation = TextImageRelation.ImageAboveText;
            kart.FlatStyle = FlatStyle.Flat;
            kart.BackColor = Color.FromArgb(42, 38, 64);
            kart.ForeColor = Color.White;
            kart.Cursor = Cursors.Hand;
            return kart;
        }
    }
}
