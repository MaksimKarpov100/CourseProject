using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Drawing;
using System.Data;

namespace BoardGame_Store
{
    public partial class LoginForm : Form
    {
        private int failedAttempts = 0;
        private int blockSeconds = 0;
        private CaptchaGenerator captchaGen = new CaptchaGenerator();
        private Timer blockTimer = new Timer();
        private bool _isExitConfirmed = false;

        public LoginForm()
        {
            InitializeComponent();

            // Настройка таймера блокировки
            blockTimer.Interval = 1000;
            blockTimer.Tick += BlockTimer_Tick; // Ошибка CS0103 была здесь

            LoadCaptcha();
            UpdateLoginButtonState();
            LoadUsers();
        }

        // Загрузка пользователей в ComboBox
        private void LoadUsers()
        {
            try
            {
                cmbLogin.Items.Clear();
                cmbLogin.Items.Add(new ComboBoxItem("Системный администратор (admin)", "admin"));

                string sql = "SELECT full_name, login FROM users";
                DataTable dt = DatabaseHelper.ExecuteQuery(sql);
                foreach (DataRow row in dt.Rows)
                {
                    string dbLogin = row["login"].ToString();
                    if (dbLogin == "admin") continue; // Пропускаем, если он есть в БД
                    cmbLogin.Items.Add(new ComboBoxItem(row["full_name"].ToString(), dbLogin));
                }

                if (cmbLogin.Items.Count > 0)
                    cmbLogin.SelectedIndex = 0;
            }
            catch
            {
                if (cmbLogin.Items.Count == 0)
                    cmbLogin.Items.Add(new ComboBoxItem("Системный администратор (admin)", "admin"));
                cmbLogin.SelectedIndex = 0;
            }
        }

        private void UpdateLoginButtonState()
        {
            bool isLoginFilled = cmbLogin.SelectedIndex >= 0;
            bool isPasswordFilled = txtPassword.Text.Trim() != "";
            bool isCaptchaFilled = true;

            if (pbCaptcha.Visible == true)
                isCaptchaFilled = txtCaptcha.Text.Trim() != "";

            if (isLoginFilled && isPasswordFilled && isCaptchaFilled)
            {
                btnLogin.Enabled = true;
                btnLogin.BackColor = Color.FromArgb(211, 47, 47);
            }
            else
            {
                btnLogin.Enabled = false;
                btnLogin.BackColor = Color.Gray;
            }
        }

        private void LoadCaptcha()
        {
            pbCaptcha.Image = captchaGen.Generate();
            txtCaptcha.Clear();
            UpdateLoginButtonState();
        }

        private void cmbLogin_SelectedIndexChanged(object sender, EventArgs e) { UpdateLoginButtonState(); }
        private void txtPassword_TextChanged(object sender, EventArgs e) { UpdateLoginButtonState(); }
        private void txtCaptcha_TextChanged(object sender, EventArgs e) { UpdateLoginButtonState(); }
        private void pbCaptcha_Click(object sender, EventArgs e) { LoadCaptcha(); }

        private void btnShowPassword_Click(object sender, EventArgs e)
        {
            if (txtPassword.PasswordChar == '●') txtPassword.PasswordChar = '\0';
            else txtPassword.PasswordChar = '●';
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            SettingsForm settings = new SettingsForm();
            settings.ShowDialog();
            LoadUsers();
        }

        private void btnExitApp_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Вы уверены, что хотите выйти?", "Выход", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _isExitConfirmed = true;
                Application.Exit();
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (blockSeconds > 0) return;

            if (cmbLogin.SelectedItem == null) return;
            ComboBoxItem selectedUser = (ComboBoxItem)cmbLogin.SelectedItem;
            string login = selectedUser.Value;
            string password = txtPassword.Text;
            string captcha = txtCaptcha.Text.Trim();

            // Если капча видима, проверяем её в первую очередь
            if (pbCaptcha.Visible == true)
            {
                if (captchaGen.Validate(captcha) == false)
                {
                    lblError.Text = "Неверная капча!";
                    lblError.Visible = true;

                    // Блокировка на 10 секунд при неверной капче (по заданию)
                    StartBlock();
                    LoadCaptcha();
                    return;
                }
            }

            bool isValid = false;

            if (login == "admin" && password == "admin")
            {
                isValid = true;
                CurrentUser.UserId = 0;
                CurrentUser.FullName = "Системный администратор";
                CurrentUser.Role = "Администратор";
            }
            else
            {
                try
                {
                    using (MySqlConnection conn = new MySqlConnection(DbConfig.BuildConnectionString()))
                    {
                        conn.Open();
                        string hash = PasswordHelper.GetHash(password);
                        string sql = @"SELECT u.user_id, u.full_name, r.role_name 
                                       FROM users u 
                                       JOIN roles r ON u.role_id = r.role_id 
                                       WHERE u.login=@l AND u.password_hash=@p";

                        MySqlCommand cmd = new MySqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@l", login);
                        cmd.Parameters.AddWithValue("@p", hash);

                        using (MySqlDataReader r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                isValid = true;
                                CurrentUser.UserId = Convert.ToInt32(r["user_id"]);
                                CurrentUser.FullName = r["full_name"].ToString();
                                CurrentUser.Role = r["role_name"].ToString(); 
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка базы данных: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }

            if (isValid == true)
            {
                this.Hide();
                if (CurrentUser.Role == "Администратор") new MainFormAdmin().ShowDialog();
                else if (CurrentUser.Role == "Товаровед") new MainFormManager().ShowDialog();
                else if (CurrentUser.Role == "Продавец") new MainFormSeller().ShowDialog();

                txtPassword.Clear();
                txtCaptcha.Clear();
                lblError.Visible = false;
                failedAttempts = 0;
                pbCaptcha.Visible = false;
                txtCaptcha.Visible = false;
                lblCaptcha.Visible = false;
                lblCaptchaHint.Visible = false;
                lblTimer.Visible = false;
                this.Show();
                UpdateLoginButtonState();
            }
            else
            {
                failedAttempts++;

                lblError.Text = "Вы ввели неверный логин или пароль. Пожалуйста, проверьте ещё раз введенные данные";
                lblError.Visible = true;

                if (failedAttempts >= 1)
                {
                    lblCaptcha.Visible = true;
                    txtCaptcha.Visible = true;
                    pbCaptcha.Visible = true;
                    lblCaptchaHint.Visible = true;
                    LoadCaptcha();
                }

                txtPassword.Clear();
                UpdateLoginButtonState();
            }
        }

        private void StartBlock()
        {
            blockSeconds = 10;
            lblTimer.Visible = true;
            lblTimer.Text = "00:" + blockSeconds;
            btnLogin.Enabled = false;
            btnLogin.BackColor = Color.Gray;
            blockTimer.Start();
        }

        private void BlockTimer_Tick(object sender, EventArgs e)
        {
            blockSeconds--;
            if (blockSeconds > 0)
            {
                lblTimer.Text = "00:" + blockSeconds.ToString("D2");
            }
            else
            {
                blockTimer.Stop();
                lblTimer.Visible = false;
                failedAttempts = 0;
                lblError.Visible = false;
                UpdateLoginButtonState();
            }
        }

        // Этот метод тоже потерялся и вызывал ошибку
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!_isExitConfirmed) e.Cancel = true;
        }
    }

    // Вспомогательный класс для ComboBox
    public class ComboBoxItem
    {
        public string Text { get; set; }
        public string Value { get; set; }
        public ComboBoxItem(string text, string value) { Text = text; Value = value; }
        public override string ToString() { return Text; }
    }
}