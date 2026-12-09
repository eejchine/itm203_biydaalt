namespace BIY_DAALT
{
    partial class FormMedeelel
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
            btnTiim = new Button();
            btnUgui = new Button();
            ((System.ComponentModel.ISupportInitialize)picZurag).BeginInit();
            SuspendLayout();
            // 
            // picZurag
            // 
            picZurag.BackColor = Color.Transparent;
            picZurag.Location = new Point(172, 52);
            picZurag.Name = "picZurag";
            picZurag.Size = new Size(96, 96);
            picZurag.SizeMode = PictureBoxSizeMode.Zoom;
            picZurag.TabIndex = 0;
            picZurag.TabStop = false;
            // 
            // lblGarchig
            // 
            lblGarchig.BackColor = Color.Transparent;
            lblGarchig.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblGarchig.ForeColor = Color.FromArgb(255, 200, 60);
            lblGarchig.Location = new Point(10, 154);
            lblGarchig.Name = "lblGarchig";
            lblGarchig.Size = new Size(420, 42);
            lblGarchig.TabIndex = 1;
            lblGarchig.Text = "Гарчиг";
            lblGarchig.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblBichig
            // 
            lblBichig.BackColor = Color.Transparent;
            lblBichig.Font = new Font("Segoe UI", 11F);
            lblBichig.ForeColor = Color.White;
            lblBichig.Location = new Point(20, 196);
            lblBichig.Name = "lblBichig";
            lblBichig.Size = new Size(400, 72);
            lblBichig.TabIndex = 2;
            lblBichig.Text = "Бичиг";
            lblBichig.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnTiim
            // 
            btnTiim.BackColor = Color.FromArgb(255, 200, 60);
            btnTiim.Cursor = Cursors.Hand;
            btnTiim.DialogResult = DialogResult.OK;
            btnTiim.FlatAppearance.BorderSize = 0;
            btnTiim.FlatStyle = FlatStyle.Flat;
            btnTiim.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnTiim.ForeColor = Color.FromArgb(20, 16, 36);
            btnTiim.Location = new Point(50, 278);
            btnTiim.Name = "btnTiim";
            btnTiim.Size = new Size(160, 44);
            btnTiim.TabIndex = 3;
            btnTiim.Text = "Тийм";
            btnTiim.UseVisualStyleBackColor = false;
            // 
            // btnUgui
            // 
            btnUgui.BackColor = Color.FromArgb(80, 76, 105);
            btnUgui.Cursor = Cursors.Hand;
            btnUgui.DialogResult = DialogResult.Cancel;
            btnUgui.FlatAppearance.BorderSize = 0;
            btnUgui.FlatStyle = FlatStyle.Flat;
            btnUgui.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnUgui.ForeColor = Color.White;
            btnUgui.Location = new Point(230, 278);
            btnUgui.Name = "btnUgui";
            btnUgui.Size = new Size(160, 44);
            btnUgui.TabIndex = 4;
            btnUgui.Text = "Үгүй";
            btnUgui.UseVisualStyleBackColor = false;
            // 
            // FormMedeelel
            // 
            AcceptButton = btnTiim;
            CancelButton = btnUgui;
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(20, 16, 36);
            ClientSize = new Size(440, 340);
            Controls.Add(picZurag);
            Controls.Add(lblGarchig);
            Controls.Add(lblBichig);
            Controls.Add(btnTiim);
            Controls.Add(btnUgui);
            DoubleBuffered = true;
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            Name = "FormMedeelel";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Мэдээлэл";
            ((System.ComponentModel.ISupportInitialize)picZurag).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picZurag;
        private Label lblGarchig;
        private Label lblBichig;
        private Button btnTiim;
        private Button btnUgui;
    }
}
