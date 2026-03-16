using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace WordQuest
{
    public partial class frmLevels : Form
    {
        private int playerID;
        private string username;
        private int topicID;
        private string topicName;
        private string topicEmoji;

        // Lưu trạng thái hoàn thành từng màn
        private bool[] levelCompleted = { false, false, false };
        private int[] levelStars = { 0, 0, 0 };

        public frmLevels(int playerID, string username, int topicID, string topicName, string topicEmoji)
        {
            InitializeComponent();
            this.playerID = playerID;
            this.username = username;
            this.topicID = topicID;
            this.topicName = topicName;
            this.topicEmoji = topicEmoji;
            SetupUI();
            LoadProgress();
        }

        private void SetupUI()
        {
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = $"WordQuest - {topicName}";
            this.Size = new Size(980, 900);
            this.BackColor = Color.FromArgb(15, 12, 41);

            // Header
            var lblTitle = this.Controls.Find("lblTitle", true);

            // Màu nền các panel
            pnlLevel1.BackColor = Color.FromArgb(26, 21, 66);
            pnlLevel2.BackColor = Color.FromArgb(26, 21, 66);
            pnlLevel3.BackColor = Color.FromArgb(26, 21, 66);

            // Bo viền panel
            StylePanel(pnlLevel1, Color.FromArgb(78, 203, 113));
            StylePanel(pnlLevel2, Color.FromArgb(91, 156, 246));
            StylePanel(pnlLevel3, Color.FromArgb(247, 201, 72));

            // Nút Quay lại
            btnBack.BackColor = Color.FromArgb(26, 21, 66);
            btnBack.ForeColor = Color.FromArgb(139, 128, 176);
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.Cursor = Cursors.Hand;
            btnBack.Click += (s, e) =>
            {
                // Mở lại frmTopics
                var frmTopics = new frmTopics(playerID, username);
                frmTopics.Show();
                this.Close();
            };

            // Style nút Tiếng Việt
            StylePlayButton(btnPlayVI1, Color.FromArgb(78, 203, 113));
            StylePlayButton(btnPlayVI2, Color.FromArgb(91, 156, 246));
            StylePlayButton(btnPlayVI3, Color.FromArgb(247, 201, 72));

            // Style nút Tiếng Anh
            StyleOutlineButton(btnPlayEN1, Color.FromArgb(78, 203, 113));
            StyleOutlineButton(btnPlayEN2, Color.FromArgb(91, 156, 246));
            StyleOutlineButton(btnPlayEN3, Color.FromArgb(247, 201, 72));

            // Gán sự kiện click
            btnPlayVI1.Click += (s, e) => StartGame(0, "VI");
            btnPlayVI2.Click += (s, e) => StartGame(1, "VI");
            btnPlayVI3.Click += (s, e) => StartGame(2, "VI");
            btnPlayEN1.Click += (s, e) => StartGame(0, "EN");
            btnPlayEN2.Click += (s, e) => StartGame(1, "EN");
            btnPlayEN3.Click += (s, e) => StartGame(2, "EN");

            // Màu chữ các label
            foreach (Control c in this.Controls)
                StyleLabel(c);
        }

        private void StylePanel(Panel pnl, Color borderColor)
        {
            pnl.Paint += (s, e) =>
            {
                var g = e.Graphics;
                var pen = new System.Drawing.Pen(borderColor, 2);
                var rect = new Rectangle(0, 0, pnl.Width - 1, pnl.Height - 1);
                g.DrawRectangle(pen, rect);
            };
        }

        private void StylePlayButton(Button btn, Color color)
        {
            btn.BackColor = color;
            btn.ForeColor = Color.FromArgb(15, 12, 41);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.Size = new Size(160, 45); 
        }

        private void StyleOutlineButton(Button btn, Color color)
        {
            btn.BackColor = Color.FromArgb(15, 12, 41);
            btn.ForeColor = color;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderColor = color;
            btn.FlatAppearance.BorderSize = 1;
            btn.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
            btn.Size = new Size(160, 45);   
            btn.AutoSize = false;
        }

        private void StyleLabel(Control c)
        {
            if (c is Label lbl)
            {
                lbl.ForeColor = Color.White;
                if (lbl.Font.Size < 12)
                    lbl.ForeColor = Color.FromArgb(139, 128, 176);
            }
            foreach (Control child in c.Controls)
                StyleLabel(child);
        }

        private void LoadProgress()
        {
            try
            {
                string sql = @"SELECT LevelNum, Stars, IsCompleted 
                       FROM PlayerProgress 
                       WHERE PlayerID = @pid AND TopicID = @tid";
                var param = new SqlParameter[]
                {
            new SqlParameter("@pid", playerID),
            new SqlParameter("@tid", topicID)
                };
                DataTable dt = DatabaseHelper.ExecuteQuery(sql, param);

                foreach (DataRow row in dt.Rows)
                {
                    int lvl = Convert.ToInt32(row["LevelNum"]) - 1;
                    if (lvl >= 0 && lvl < 3)
                    {
                        levelStars[lvl] = Convert.ToInt32(row["Stars"]);
                        levelCompleted[lvl] = Convert.ToBoolean(row["IsCompleted"]);
                    }
                }
                UpdateLevelUI();
                UpdateStarLabels();
           
            }
            catch { }
        }

        private void UpdateStarLabels()
        {
            lblStar1.Text = "⭐⭐⭐";  // test cứng trước
            lblStar1.ForeColor = Color.FromArgb(247, 201, 72);
            lblStar1.BackColor = Color.Transparent;
            lblStar1.Font = new Font("Segoe UI", 14);
            lblStar1.Refresh();
        }

        private void UpdateLevelUI()
        {
            // Màn 1 luôn mở
            UpdateSingleLevel(pnlLevel1, btnPlayVI1, btnPlayEN1, 0, true);
            // Màn 2 mở khi hoàn thành màn 1
            UpdateSingleLevel(pnlLevel2, btnPlayVI2, btnPlayEN2, 1, levelCompleted[0]);
            // Màn 3 mở khi hoàn thành màn 2
            UpdateSingleLevel(pnlLevel3, btnPlayVI3, btnPlayEN3, 2, levelCompleted[1]);
        }

        private void UpdateSingleLevel(Panel pnl, Button btnVI, Button btnEN, int idx, bool unlocked)
        {
            // Tìm label sao trong panel
            foreach (Control c in pnl.Controls)
            {
                if (c is Label lbl)
                {
                    if (lbl.Name == $"lblStar{idx + 1}")
                    {
                        lbl.Text = GetStarText(levelStars[idx]);
                        lbl.ForeColor = Color.FromArgb(247, 201, 72);
                        lbl.Font = new Font("Segoe UI", 14);
                    }
                    if (lbl.Name == $"lblLock{idx + 1}")
                    {
                        lbl.Visible = !unlocked;
                        lbl.Text = idx == 1 ? "🔒 Hoàn thành Màn 1 trước" : "🔒 Hoàn thành Màn 2 trước";
                        lbl.ForeColor = Color.FromArgb(255, 107, 107);
                    }
                }
            }

            btnVI.Enabled = unlocked;
            btnEN.Enabled = unlocked;

            if (!unlocked)
            {
                btnVI.BackColor = Color.FromArgb(40, 38, 80);
                btnVI.ForeColor = Color.FromArgb(80, 75, 120);
                btnEN.BackColor = Color.FromArgb(40, 38, 80);
                btnEN.ForeColor = Color.FromArgb(80, 75, 120);
                btnEN.FlatAppearance.BorderColor = Color.FromArgb(80, 75, 120);
            }
        }

        private string GetStarText(int stars)
        {
            return stars switch
            {
                1 => "⭐☆☆",
                2 => "⭐⭐☆",
                3 => "⭐⭐⭐",
                _ => "☆☆☆"
            };
        }

        private void StartGame(int levelIdx, string mode)
        {
            var frm = new frmGame(
                playerID,
                username,
                topicID,
                topicName,
                topicEmoji,
                levelIdx + 1,  // levelNum (1, 2, hoặc 3)
                mode);         // "VI" hoặc "EN"
            frm.Show();
            this.Hide();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {

        }

        private void btnPlayVI1_Click(object sender, EventArgs e)
        {

        }

        private void btnPlayEN1_Click(object sender, EventArgs e)
        {

        }

        private void btnPlayVI2_Click(object sender, EventArgs e)
        {

        }

        private void btnPlayEN2_Click(object sender, EventArgs e)
        {

        }

        private void btnPlayVI3_Click(object sender, EventArgs e)
        {

        }

        private void btnPlayEN3_Click(object sender, EventArgs e)
        {

        }
    }
}