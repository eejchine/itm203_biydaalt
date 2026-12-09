namespace BIY_DAALT
{
    partial class FormButsah
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            picZurag = new PictureBox();
            lblGarchig = new Label();
            lblBichig = new Label();
            btnUrgeljluuleh = new Button();
            btnMangas = new Button();
            btnUndsen = new Button();
            ((System.ComponentModel.ISupportInitialize)picZurag).BeginInit();
            SuspendLayout();
            // 
            // picZurag
            // 
            picZurag.BackColor = Color.Transparent;
            picZurag.Location = new Point(172, 50);
            picZurag.Name = "picZurag";
            picZurag.Size = new Size(96, 96);
            picZurag.SizeMode = PictureBoxSizeMode.Zoom;
            picZurag.TabIndex = 0;
            picZurag.TabStop = false;
            // 
            // lblGarchig
            // 
            lblGarchig.BackColor = Color.Transparent;
            lblGarchig.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblGarchig.ForeColor = Color.FromArgb(255, 200, 60);
            lblGarchig.Location = new Point(10, 150);
            lblGarchig.Name = "lblGarchig";
            lblGarchig.Size = new Size(420, 44);
            lblGarchig.TabIndex = 1;
            lblGarchig.Text = "Гарчиг";
            lblGarchig.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblBichig
            // 
            lblBichig.BackColor = Color.Transparent;
            lblBichig.Font = new Font("Segoe UI", 11F);
            lblBichig.ForeColor = Color.White;
            lblBichig.Location = new Point(20, 194);
            lblBichig.Name = "lblBichig";
            lblBichig.Size = new Size(400, 52);
            lblBichig.TabIndex = 2;
            lblBichig.Text = "Бичиг";
            lblBichig.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnUrgeljluuleh
            // 
            btnUrgeljluuleh.BackColor = Color.FromArgb(200, 50, 60);
            btnUrgeljluuleh.Cursor = Cursors.Hand;
            btnUrgeljluuleh.DialogResult = DialogResult.OK;
            btnUrgeljluuleh.FlatAppearance.BorderSize = 0;
            btnUrgeljluuleh.FlatStyle = FlatStyle.Flat;
            btnUrgeljluuleh.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnUrgeljluuleh.ForeColor = Color.White;
            btnUrgeljluuleh.Location = new Point(70, 258);
            btnUrgeljluuleh.Name = "btnUrgeljluuleh";
            btnUrgeljluuleh.Size = new Size(300, 50);
            btnUrgeljluuleh.TabIndex = 3;
            btnUrgeljluuleh.Text = " Үргэлжлүүлэх";
            btnUrgeljluuleh.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnUrgeljluuleh.UseVisualStyleBackColor = false;
            // 
            // btnMangas
            // 
            btnMangas.BackColor = Color.FromArgb(60, 100, 190);
            btnMangas.Cursor = Cursors.Hand;
            btnMangas.DialogResult = DialogResult.Retry;
            btnMangas.FlatAppearance.BorderSize = 0;
            btnMangas.FlatStyle = FlatStyle.Flat;
            btnMangas.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnMangas.ForeColor = Color.White;
            btnMangas.Location = new Point(70, 318);
            btnMangas.Name = "btnMangas";
            btnMangas.Size = new Size(300, 50);
            btnMangas.TabIndex = 4;
            btnMangas.Text = " Мангас сонгох";
            btnMangas.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnMangas.UseVisualStyleBackColor = false;
            // 
            // btnUndsen
            // 
            btnUndsen.BackColor = Color.FromArgb(80, 76, 105);
            btnUndsen.Cursor = Cursors.Hand;
            btnUndsen.DialogResult = DialogResult.Abort;
            btnUndsen.FlatAppearance.BorderSize = 0;
            btnUndsen.FlatStyle = FlatStyle.Flat;
            btnUndsen.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnUndsen.ForeColor = Color.White;
            btnUndsen.Location = new Point(70, 378);
            btnUndsen.Name = "btnUndsen";
            btnUndsen.Size = new Size(300, 50);
            btnUndsen.TabIndex = 5;
            btnUndsen.Text = " Үндсэн цэс";
            btnUndsen.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnUndsen.UseVisualStyleBackColor = false;
            // 
            // FormButsah
            // 
            AcceptButton = btnUrgeljluuleh;
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(20, 16, 36);
            ClientSize = new Size(440, 450);
            Controls.Add(picZurag);
            Controls.Add(lblGarchig);
            Controls.Add(lblBichig);
            Controls.Add(btnUrgeljluuleh);
            Controls.Add(btnMangas);
            Controls.Add(btnUndsen);
            DoubleBuffered = true;
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            Name = "FormButsah";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Буцах";
            ((System.ComponentModel.ISupportInitialize)picZurag).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picZurag;
        private Label lblGarchig;
        private Label lblBichig;
        private Button btnUrgeljluuleh;
        private Button btnMangas;
        private Button btnUndsen;
    }
}
