namespace BIY_DAALT
{
    partial class FormTsunh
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
            lblGarchig = new Label();
            lblTailbar = new Label();
            flpTsunh = new FlowLayoutPanel();
            SuspendLayout();
            // 
            // lblGarchig
            // 
            lblGarchig.BackColor = Color.Transparent;
            lblGarchig.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblGarchig.ForeColor = Color.FromArgb(255, 200, 60);
            lblGarchig.Location = new Point(28, 15);
            lblGarchig.Name = "lblGarchig";
            lblGarchig.Size = new Size(250, 45);
            lblGarchig.TabIndex = 0;
            lblGarchig.Text = "ЦҮНХ";
            lblGarchig.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblTailbar
            // 
            lblTailbar.BackColor = Color.Transparent;
            lblTailbar.Font = new Font("Segoe UI", 10F);
            lblTailbar.ForeColor = Color.FromArgb(180, 175, 200);
            lblTailbar.Location = new Point(380, 15);
            lblTailbar.Name = "lblTailbar";
            lblTailbar.Size = new Size(450, 45);
            lblTailbar.TabIndex = 1;
            lblTailbar.Text = "Зэвсэг, хуяг дээр дарж өмсөнө. Эмийг тулааны үед ууна.";
            lblTailbar.TextAlign = ContentAlignment.MiddleRight;
            // 
            // flpTsunh
            // 
            flpTsunh.AutoScroll = true;
            flpTsunh.BackColor = Color.FromArgb(28, 25, 44);
            flpTsunh.Location = new Point(28, 75);
            flpTsunh.Name = "flpTsunh";
            flpTsunh.Size = new Size(820, 470);
            flpTsunh.TabIndex = 2;
            // 
            // FormTsunh
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(28, 25, 44);
            ClientSize = new Size(860, 560);
            Controls.Add(lblGarchig);
            Controls.Add(lblTailbar);
            Controls.Add(flpTsunh);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormTsunh";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Цүнх";
            Load += FormTsunh_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblGarchig;
        private Label lblTailbar;
        private FlowLayoutPanel flpTsunh;
    }
}
