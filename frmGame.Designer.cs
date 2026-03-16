namespace WordQuest
{
    partial class frmGame
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmGame));
            btnExit = new Button();
            lblTopic = new Label();
            pnlHeader = new Panel();
            lblStreak = new Label();
            lblLives = new Label();
            lblQuestion = new Label();
            pbTime = new ProgressBar();
            lblTimer = new Label();
            picWord = new PictureBox();
            pnlAnswer = new Panel();
            pnlLetters = new Panel();
            btnHint = new Button();
            gameTimer = new System.Windows.Forms.Timer(components);
            lblEnglish = new Label();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picWord).BeginInit();
            SuspendLayout();
            // 
            // btnExit
            // 
            btnExit.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnExit.Location = new Point(27, 19);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(131, 56);
            btnExit.TabIndex = 1;
            btnExit.Text = "← Quay lại";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // lblTopic
            // 
            lblTopic.AutoSize = true;
            lblTopic.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTopic.Location = new Point(362, 30);
            lblTopic.Name = "lblTopic";
            lblTopic.Size = new Size(204, 32);
            lblTopic.TabIndex = 2;
            lblTopic.Text = "Động vật - Màn 1";
            // 
            // pnlHeader
            // 
            pnlHeader.Controls.Add(lblStreak);
            pnlHeader.Controls.Add(lblLives);
            pnlHeader.Controls.Add(lblTopic);
            pnlHeader.Controls.Add(btnExit);
            pnlHeader.Location = new Point(4, 4);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(953, 105);
            pnlHeader.TabIndex = 3;
            // 
            // lblStreak
            // 
            lblStreak.AutoSize = true;
            lblStreak.Location = new Point(853, 30);
            lblStreak.Name = "lblStreak";
            lblStreak.Size = new Size(37, 25);
            lblStreak.TabIndex = 4;
            lblStreak.Text = "🔥";
            // 
            // lblLives
            // 
            lblLives.AutoSize = true;
            lblLives.Location = new Point(698, 30);
            lblLives.Name = "lblLives";
            lblLives.Size = new Size(87, 25);
            lblLives.TabIndex = 3;
            lblLives.Text = "❤️❤️❤️";
            // 
            // lblQuestion
            // 
            lblQuestion.AutoSize = true;
            lblQuestion.Location = new Point(80, 155);
            lblQuestion.Name = "lblQuestion";
            lblQuestion.Size = new Size(84, 25);
            lblQuestion.TabIndex = 4;
            lblQuestion.Text = "Câu 1/15";
            // 
            // pbTime
            // 
            pbTime.Location = new Point(527, 146);
            pbTime.Name = "pbTime";
            pbTime.Size = new Size(219, 34);
            pbTime.TabIndex = 5;
            // 
            // lblTimer
            // 
            lblTimer.AutoSize = true;
            lblTimer.Location = new Point(765, 155);
            lblTimer.Name = "lblTimer";
            lblTimer.Size = new Size(75, 25);
            lblTimer.TabIndex = 6;
            lblTimer.Text = "60s ⏱️ ";
            // 
            // picWord
            // 
            picWord.Image = (Image)resources.GetObject("picWord.Image");
            picWord.Location = new Point(235, 207);
            picWord.Name = "picWord";
            picWord.Size = new Size(484, 331);
            picWord.SizeMode = PictureBoxSizeMode.StretchImage;
            picWord.TabIndex = 7;
            picWord.TabStop = false;
            // 
            // pnlAnswer
            // 
            pnlAnswer.Location = new Point(257, 606);
            pnlAnswer.Name = "pnlAnswer";
            pnlAnswer.Size = new Size(428, 55);
            pnlAnswer.TabIndex = 8;
            // 
            // pnlLetters
            // 
            pnlLetters.Location = new Point(112, 685);
            pnlLetters.Name = "pnlLetters";
            pnlLetters.Size = new Size(749, 68);
            pnlLetters.TabIndex = 9;
            // 
            // btnHint
            // 
            btnHint.Location = new Point(244, 150);
            btnHint.Name = "btnHint";
            btnHint.Size = new Size(112, 34);
            btnHint.TabIndex = 10;
            btnHint.Text = "💡 Gợi ý";
            btnHint.UseVisualStyleBackColor = true;
            btnHint.Click += btnHint_Click;
            // 
            // gameTimer
            // 
            gameTimer.Tick += gameTimer_Tick;
            // 
            // lblEnglish
            // 
            lblEnglish.Location = new Point(366, 541);
            lblEnglish.Name = "lblEnglish";
            lblEnglish.Size = new Size(219, 62);
            lblEnglish.TabIndex = 11;
            lblEnglish.Text = "Chữ tiếng anh hiện ở đây";
            lblEnglish.Visible = false;
            // 
            // frmGame
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(958, 774);
            Controls.Add(lblEnglish);
            Controls.Add(btnHint);
            Controls.Add(pnlLetters);
            Controls.Add(pnlAnswer);
            Controls.Add(picWord);
            Controls.Add(lblTimer);
            Controls.Add(pbTime);
            Controls.Add(lblQuestion);
            Controls.Add(pnlHeader);
            Name = "frmGame";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "WordQuest";
            Load += frmGame_Load;
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picWord).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnExit;
        private Label lblTopic;
        private Panel pnlHeader;
        private Label lblStreak;
        private Label lblLives;
        private Label lblQuestion;
        private ProgressBar pbTime;
        private Label lblTimer;
        private PictureBox picWord;
        private Panel pnlAnswer;
        private Panel pnlLetters;
        private Button btnHint;
        private System.Windows.Forms.Timer gameTimer;
        private Label lblEnglish;
    }
}