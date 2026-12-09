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
            lblAlt = new Label();
            flpBaraa = new FlowLayoutPanel();
            SuspendLayout();
            // 
            // lblGarchig
            // 
            lblGarchig.BackColor = Color.Transparent;
            lblGarchig.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblGarchig.ForeColor = Color.FromArgb(255, 200, 60);
            lblGarchig.Location = new Point(28, 15);
            lblGarchig.Name = "lblGarchig";
            lblGarchig.Size = new Size(400, 45);
            lblGarchig.TabIndex = 0;
            lblGarchig.Text = "ДЭЛГҮҮР";
            lblGarchig.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblAlt
            // 
            lblAlt.BackColor = Color.Transparent;
            lblAlt.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblAlt.ForeColor = Color.FromArgb(255, 200, 60);
            lblAlt.Location = new Point(530, 15);
            lblAlt.Name = "lblAlt";
            lblAlt.Size = new Size(300, 45);
            lblAlt.TabIndex = 1;
            lblAlt.Text = "Алт";
            lblAlt.TextAlign = ContentAlignment.MiddleRight;
            // 
            // flpBaraa
            // 
            flpBaraa.AutoScroll = true;
            flpBaraa.BackColor = Color.FromArgb(28, 25, 44);
            flpBaraa.Location = new Point(28, 75);
            flpBaraa.Name = "flpBaraa";
            flpBaraa.Size = new Size(820, 470);
            flpBaraa.TabIndex = 2;
            // 
            // FormDelguur
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(28, 25, 44);
            ClientSize = new Size(860, 560);
            Controls.Add(lblGarchig);
            Controls.Add(lblAlt);
            Controls.Add(flpBaraa);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormDelguur";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Дэлгүүр";
            Load += FormDelguur_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblGarchig;
        private Label lblAlt;
        private FlowLayoutPanel flpBaraa;
    }
}
