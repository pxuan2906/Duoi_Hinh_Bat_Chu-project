namespace WordQuest
{
    partial class frmLogin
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLogin));
            lblTitle = new Label();
            picLogo = new PictureBox();
            txtUsername = new TextBox();
            btnStart = new Button();
            lblError = new Label();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.Transparent;
            lblTitle.Font = new Font("Showcard Gothic", 26F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.Yellow;
            lblTitle.Location = new Point(308, 33);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(370, 66);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "WordQuest\r\n\r\n";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.UseMnemonic = false;
            // 
            // picLogo
            // 
            picLogo.BackColor = Color.Transparent;
            picLogo.Image = (Image)resources.GetObject("picLogo.Image");
            picLogo.Location = new Point(217, 120);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(568, 283);
            picLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            picLogo.TabIndex = 2;
            picLogo.TabStop = false;
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.FromArgb(255, 255, 200);
            txtUsername.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtUsername.ForeColor = Color.FromArgb(30, 30, 100);
            txtUsername.Location = new Point(327, 446);
            txtUsername.Multiline = true;
            txtUsername.Name = "txtUsername";
            txtUsername.RightToLeft = RightToLeft.No;
            txtUsername.Size = new Size(351, 64);
            txtUsername.TabIndex = 4;
            txtUsername.Text = "Nhập tên của bạn:...";
            txtUsername.TextAlign = HorizontalAlignment.Center;
            // 
            // btnStart
            // 
            btnStart.BackColor = Color.FromArgb(255, 128, 0);
            btnStart.Font = new Font("Showcard Gothic", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnStart.ForeColor = Color.White;
            btnStart.Location = new Point(380, 560);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(233, 70);
            btnStart.TabIndex = 5;
            btnStart.Text = "Bắt Đầu";
            btnStart.UseVisualStyleBackColor = false;
            btnStart.Click += btnStart_Click;
            // 
            // lblError
            // 
            lblError.AutoSize = true;
            lblError.BackColor = Color.Transparent;
            lblError.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblError.ForeColor = Color.White;
            lblError.Location = new Point(343, 691);
            lblError.Name = "lblError";
            lblError.RightToLeft = RightToLeft.No;
            lblError.Size = new Size(313, 32);
            lblError.TabIndex = 6;
            lblError.Text = "Vui chơi không quên học !";
            // 
            // frmLogin
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 12, 41);
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(958, 774);
            Controls.Add(lblError);
            Controls.Add(btnStart);
            Controls.Add(txtUsername);
            Controls.Add(picLogo);
            Controls.Add(lblTitle);
            Name = "frmLogin";
            RightToLeft = RightToLeft.No;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "WordQuest";
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private PictureBox picLogo;
        private TextBox txtUsername;
        private Button btnStart;
        private Label lblError;
    }
}
