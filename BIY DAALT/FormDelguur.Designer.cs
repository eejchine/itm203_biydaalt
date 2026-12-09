namespace BIY_DAALT
{
    partial class FormDelguur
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
            picAlt = new PictureBox();
            lblAlt = new Label();
            flpBaraa = new FlowLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)picAlt).BeginInit();
            SuspendLayout();
            // 
            // lblGarchig
            // 
            lblGarchig.BackColor = Color.Transparent;
            lblGarchig.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblGarchig.ForeColor = Color.FromArgb(255, 200, 60);
            lblGarchig.Location = new Point(38, 48);
            lblGarchig.Name = "lblGarchig";
            lblGarchig.Size = new Size(400, 48);
            lblGarchig.TabIndex = 0;
            lblGarchig.Text = "ДЭЛГҮҮР";
            lblGarchig.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // picAlt
            // 
            picAlt.BackColor = Color.Transparent;
            picAlt.Location = new Point(792, 48);
            picAlt.Name = "picAlt";
            picAlt.Size = new Size(48, 48);
            picAlt.SizeMode = PictureBoxSizeMode.Zoom;
            picAlt.TabIndex = 1;
            picAlt.TabStop = false;
            // 
            // lblAlt
            // 
            lblAlt.BackColor = Color.Transparent;
            lblAlt.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblAlt.ForeColor = Color.FromArgb(255, 200, 60);
            lblAlt.Location = new Point(590, 48);
            lblAlt.Name = "lblAlt";
            lblAlt.Size = new Size(200, 48);
            lblAlt.TabIndex = 2;
            lblAlt.Text = "0";
            lblAlt.TextAlign = ContentAlignment.MiddleRight;
            // 
            // flpBaraa
            // 
            flpBaraa.AutoScroll = true;
            flpBaraa.BackColor = Color.Transparent;
            flpBaraa.Location = new Point(38, 108);
            flpBaraa.Name = "flpBaraa";
            flpBaraa.Size = new Size(830, 468);
            flpBaraa.TabIndex = 3;
            // 
            // FormDelguur
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(20, 16, 36);
            ClientSize = new Size(880, 590);
            Controls.Add(lblGarchig);
            Controls.Add(picAlt);
            Controls.Add(lblAlt);
            Controls.Add(flpBaraa);
            DoubleBuffered = true;
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            Name = "FormDelguur";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Дэлгүүр";
            Load += FormDelguur_Load;
            ((System.ComponentModel.ISupportInitialize)picAlt).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblGarchig;
        private PictureBox picAlt;
        private Label lblAlt;
        private FlowLayoutPanel flpBaraa;
    }
}
