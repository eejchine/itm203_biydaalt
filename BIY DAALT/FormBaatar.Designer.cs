namespace BIY_DAALT
{
    partial class FormBaatar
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
            flpBaatar = new FlowLayoutPanel();
            SuspendLayout();
            // 
            // lblGarchig
            // 
            lblGarchig.BackColor = Color.Transparent;
            lblGarchig.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblGarchig.ForeColor = Color.FromArgb(255, 200, 60);
            lblGarchig.Location = new Point(0, 48);
            lblGarchig.Name = "lblGarchig";
            lblGarchig.Size = new Size(680, 45);
            lblGarchig.TabIndex = 0;
            lblGarchig.Text = "БААТРАА СОНГО";
            lblGarchig.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTailbar
            // 
            lblTailbar.BackColor = Color.Transparent;
            lblTailbar.Font = new Font("Segoe UI", 10F);
            lblTailbar.ForeColor = Color.FromArgb(180, 175, 200);
            lblTailbar.Location = new Point(0, 94);
            lblTailbar.Name = "lblTailbar";
            lblTailbar.Size = new Size(680, 25);
            lblTailbar.TabIndex = 1;
            lblTailbar.Text = "Дараа нь солих боломжгүй тул сайн бодоорой!";
            lblTailbar.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // flpBaatar
            // 
            flpBaatar.AutoScroll = true;
            flpBaatar.BackColor = Color.Transparent;
            flpBaatar.Location = new Point(38, 136);
            flpBaatar.Name = "flpBaatar";
            flpBaatar.Size = new Size(620, 240);
            flpBaatar.TabIndex = 2;
            // 
            // FormBaatar
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(20, 16, 36);
            ClientSize = new Size(680, 400);
            Controls.Add(lblGarchig);
            Controls.Add(lblTailbar);
            Controls.Add(flpBaatar);
            DoubleBuffered = true;
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            Name = "FormBaatar";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Баатар сонгох";
            Load += FormBaatar_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblGarchig;
        private Label lblTailbar;
        private FlowLayoutPanel flpBaatar;
    }
}
