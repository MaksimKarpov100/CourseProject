using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Drawing;
using System.Data;
using System.Collections.Generic;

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
            blockTimer.Interval = 1000;
            blockTimer.Tick += BlockTimer_Tick;
            LoadCaptcha();
            UpdateLoginButtonState();
            LoadUsers();
        }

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
                    if (dbLogin == "admin") continue;
                    cmbLogin.Items.Add(new ComboBoxItem(row["full_name"].ToString(), dbLogin));
                }

                if (cmbLogin.Items.Count > 0) cmbLogin.SelectedIndex = 0;
            }
            catch
            {
                if (cmbLogin.Items.Count == 0)
                    cmbLogin.Items.Add(new ComboBoxItem("Системный администратор (admin)", "admin"));
                cmbLogin.SelectedIndex = 0;
            }
        }

        private void LoadPermissions()
        {
            if (CurrentUser.Role == "Администратор") return;

            try
            {
                CurrentUser.Permissions.Clear();
                string sql = @"SELECT rp.form_name, rp.can_view, rp.can_add, rp.can_edit, rp.can_delete 
                               FROM role_permissions rp 
                               JOIN users u ON u.role_id = rp.role_id 
                               WHERE u.user_id = @uid";

                var p = new Dictionary<string, object> { { "@uid", CurrentUser.UserId } };
                DataTable dt = DatabaseHelper.ExecuteQuery(sql, p);

                foreach (DataRow row in dt.Rows)
                {
                    string form = row["form_name"].ToString();
                    var actions = new Dictionary<string, bool>
                    {
                        { "view", Convert.ToBoolean(row["can_view"]) },
                        { "add", Convert.ToBoolean(row["can_add"]) },
                        { "edit", Convert.ToBoolean(row["can_edit"]) },
                        { "delete", Convert.ToBoolean(row["can_delete"]) }
                    };
                    CurrentUser.Permissions[form] = actions;
                }
            }
            catch { }
        }

        private void UpdateLoginButtonState()
        {
            bool isLoginFilled = cmbLogin.SelectedIndex >= 0;
            bool isPasswordFilled = txtPassword.Text.Trim() != "";
            bool isCaptchaFilled = true;

            if (pbCaptcha.Visible) isCaptchaFilled = txtCaptcha.Text.Trim() != "";

            btnLogin.Enabled = isLoginFilled && isPasswordFilled && isCaptchaFilled;
            btnLogin.BackColor = btnLogin.Enabled ? Color.FromArgb(211, 47, 47) : Color.Gray;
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
            txtPassword.PasswordChar = txtPassword.PasswordChar == '●' ? '\0' : '●';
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

            if (pbCaptcha.Visible && !captchaGen.Validate(captcha))
            {
                lblError.Text = "Неверная капча!";
                lblError.Visible = true;
                StartBlock();
                LoadCaptcha();
                return;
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
                    MessageBox.Show("Ошибка БД: " + ex.Message);
                    return;
                }
            }

            if (isValid)
            {
                LoadPermissions();
                this.Hide();

                if (CurrentUser.Role == "Администратор")
                    new MainFormAdmin().ShowDialog();
                else if (CurrentUser.Role == "Товаровед")
                    new MainFormManager().ShowDialog();
                else if (CurrentUser.Role == "Продавец")
                    new MainFormSeller().ShowDialog();

                // Если форму закрыли через Application.Exit() — она уже уничтожена, выходим
                if (this.IsDisposed) return;

                // Сбрасываем поля и обновляем список пользователей (его мог изменить админ)
                txtPassword.Clear();
                txtCaptcha.Clear();
                lblError.Visible = false;
                failedAttempts = 0;
                pbCaptcha.Visible = false;
                txtCaptcha.Visible = false;
                lblCaptcha.Visible = false;
                lblCaptchaHint.Visible = false;
                lblTimer.Visible = false;

                LoadUsers();          // Обновляем список ФИО/логинов из БД
                LoadCaptcha();        // Новая капча на всякий случай
                UpdateLoginButtonState();
                this.Show();          // Возвращаем форму авторизации на экран
                this.Activate();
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

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Закрытие по команде Application.Exit() разрешаем
            if (e.CloseReason == CloseReason.ApplicationExitCall)
                return;

            // Крестик у формы авторизации блокируем, пока пользователь не нажал кнопку "Выйти"
            if (!_isExitConfirmed)
                e.Cancel = true;
        }
    }

    public class ComboBoxItem
    {
        public string Text { get; set; }
        public string Value { get; set; }
        public ComboBoxItem(string text, string value) { Text = text; Value = value; }
        public override string ToString() { return Text; }
    }
}