using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace WordQuest
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
            SetupUI();
        }

        private void SetupUI()
        {
            txtUsername.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                    btnStart_Click(null, EventArgs.Empty);
            };
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();

            if (string.IsNullOrEmpty(username))
            {
                lblError.Text = "⚠️ Vui lòng nhập tên của bạn!";
                txtUsername.Focus();
                return;
            }

            if (username.Length < 2)
            {
                lblError.Text = "⚠️ Tên phải có ít nhất 2 ký tự!";
                txtUsername.Focus();
                return;
            }

            if (!DatabaseHelper.TestConnection())
            {
                lblError.Text = "❌ Không kết nối được Database!";
                return;
            }

            int playerID = GetOrCreatePlayer(username);

            if (playerID > 0)
            {
                frmTopics frmTopics = new frmTopics(playerID, username);
                frmTopics.Show();
                this.Hide();
            }
            else
            {
                lblError.Text = "❌ Có lỗi xảy ra, thử lại!";
            }
        }

        private int GetOrCreatePlayer(string username)
        {
            try
            {
                string checkSql = "SELECT PlayerID FROM Players WHERE Username = @username";
                var checkParams = new SqlParameter[]
                {
                    new SqlParameter("@username", username)
                };

                object result = DatabaseHelper.ExecuteScalar(checkSql, checkParams);

                if (result != null)
                {
                    return Convert.ToInt32(result);
                }
                else
                {
                    string insertSql = @"INSERT INTO Players (Username) 
                                        OUTPUT INSERTED.PlayerID 
                                        VALUES (@username)";
                    var insertParams = new SqlParameter[]
                    {
                        new SqlParameter("@username", username)
                    };

                    object newID = DatabaseHelper.ExecuteScalar(insertSql, insertParams);
                    return Convert.ToInt32(newID);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
                return -1;
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            Application.Exit();
        }
    }
}