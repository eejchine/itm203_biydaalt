namespace BIY_DAALT
{
    partial class FormMangas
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
            flpMangas = new FlowLayoutPanel();
            SuspendLayout();
            // 
            // lblGarchig
            // 
            lblGarchig.BackColor = Color.Transparent;
            lblGarchig.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblGarchig.ForeColor = Color.FromArgb(255, 200, 60);
            lblGarchig.Location = new Point(0, 50);
            lblGarchig.Name = "lblGarchig";
            lblGarchig.Size = new Size(1074, 48);
            lblGarchig.TabIndex = 0;
            lblGarchig.Text = "ХЭНТЭЙ ТУЛАЛДАХ ВЭ?";
            lblGarchig.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // flpMangas
            // 
            flpMangas.AutoScroll = true;
            flpMangas.BackColor = Color.Transparent;
            flpMangas.Location = new Point(34, 116);
            flpMangas.Name = "flpMangas";
            flpMangas.Size = new Size(1020, 466);
            flpMangas.TabIndex = 1;
            // 
            // FormMangas
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(20, 16, 36);
            ClientSize = new Size(1074, 600);
            Controls.Add(lblGarchig);
            Controls.Add(flpMangas);
            DoubleBuffered = true;
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            Name = "FormMangas";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Мангас сонгох";
            Load += FormMangas_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblGarchig;
        private FlowLayoutPanel flpMangas;
    }
}
