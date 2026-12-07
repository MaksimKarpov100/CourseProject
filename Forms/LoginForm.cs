using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Drawing;

namespace BoardGame_Store
{
    public partial class LoginForm : Form
    {
        private int failedAttempts = 0; // Счетчик неудачных попыток
        private int blockSeconds = 0; // Осталось секунд блокировки
        private CaptchaGenerator captchaGen = new CaptchaGenerator();
        private Timer blockTimer = new Timer();
        private bool _isExitConfirmed = false; // Флаг, чтобы разрешить закрытие программы

        public LoginForm()
        {
            InitializeComponent();

            blockTimer.Interval = 1000;
            blockTimer.Tick += BlockTimer_Tick;

            LoadCaptcha();
            UpdateLoginButtonState();
        }

        // Блокируем кнопку "Войти", если поля не заполнены
        private void UpdateLoginButtonState()
        {
            bool isLoginFilled = txtLogin.Text.Trim() != "";
            bool isPasswordFilled = txtPassword.Text.Trim() != "";
            bool isCaptchaFilled = true;

            if (pbCaptcha.Visible == true)
            {
                isCaptchaFilled = txtCaptcha.Text.Trim() != "";
            }

            if (isLoginFilled == true && isPasswordFilled == true && isCaptchaFilled == true)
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

        // Генерируем новую картинку капчи
        private void LoadCaptcha()
        {
            pbCaptcha.Image = captchaGen.Generate();
            txtCaptcha.Clear();
            UpdateLoginButtonState();
        }

        private void txtLogin_TextChanged(object sender, EventArgs e) { UpdateLoginButtonState(); }
        private void txtPassword_TextChanged(object sender, EventArgs e) { UpdateLoginButtonState(); }
        private void txtCaptcha_TextChanged(object sender, EventArgs e) { UpdateLoginButtonState(); }

        private void pbCaptcha_Click(object sender, EventArgs e) { LoadCaptcha(); }

        // Показать/скрыть пароль
        private void btnShowPassword_Click(object sender, EventArgs e)
        {
            if (txtPassword.PasswordChar == '●')
            {
                txtPassword.PasswordChar = '\0';
            }
            else
            {
                txtPassword.PasswordChar = '●';
            }
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            SettingsForm settings = new SettingsForm();
            settings.ShowDialog();
        }

        // Подтверждение выхода
        private void btnExitApp_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Вы уверены, что хотите выйти из системы?",
                "Подтверждение выхода",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                _isExitConfirmed = true;
                Application.Exit();
            }
        }

        // Блокируем закрытие крестиком, чтобы случайно не закрыть программу
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!_isExitConfirmed)
            {
                e.Cancel = true;
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (blockSeconds > 0) return; // Если идет блокировка, ничего не делаем

            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;
            string captcha = txtCaptcha.Text.Trim();

            // Валидация длины логина и пароля
            if (login.Length < 4 || login.Length > 32)
            {
                lblError.Text = "Логин должен быть от 4 до 32 символов!";
                lblError.Visible = true;
                return;
            }

            if (password.Length < 8 || password.Length > 64)
            {
                lblError.Text = "Пароль должен быть от 8 до 64 символов!";
                lblError.Visible = true;
                return;
            }

            // Проверка капчи
            if (pbCaptcha.Visible == true)
            {
                if (captchaGen.Validate(captcha) == false)
                {
                    lblError.Text = "Неверная капча!";
                    lblError.Visible = true;
                    failedAttempts++;

                    if (failedAttempts >= 3) StartBlock();

                    LoadCaptcha();
                    return;
                }
            }

            bool isValid = false;

            try
            {
                // Хэшируем пароль и ищем пользователя в БД
                using (MySqlConnection conn = new MySqlConnection(DbConfig.BuildConnectionString()))
                {
                    conn.Open();
                    string hash = PasswordHelper.GetHash(password);

                    string sql = "SELECT user_id, full_name, role FROM users WHERE login=@l AND password_hash=@p";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@l", login);
                    cmd.Parameters.AddWithValue("@p", hash);

                    using (MySqlDataReader r = cmd.ExecuteReader())
                    {
                        if (r.Read() == true)
                        {
                            isValid = true;
                            CurrentUser.UserId = Convert.ToInt32(r["user_id"]);
                            CurrentUser.FullName = r["full_name"].ToString();
                            CurrentUser.Role = r["role"].ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка базы данных: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (isValid == true)
            {
                this.Hide();

                // Открываем нужную форму в зависимости от роли
                if (CurrentUser.Role == "Администратор")
                {
                    MainFormAdmin adminForm = new MainFormAdmin();
                    adminForm.ShowDialog();
                }
                else if (CurrentUser.Role == "Товаровед")
                {
                    MainFormManager managerForm = new MainFormManager();
                    managerForm.ShowDialog();
                }
                else if (CurrentUser.Role == "Продавец")
                {
                    MainFormSeller sellerForm = new MainFormSeller();
                    sellerForm.ShowDialog();
                }

                // Очищаем поля и сбрасываем ошибки при выходе из системы
                txtLogin.Clear();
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
            }
            else
            {
                failedAttempts++;
                lblError.Text = "Неверный логин или пароль!";
                lblError.Visible = true;

                // С 1-й ошибки показываем капчу
                if (failedAttempts >= 1)
                {
                    lblCaptcha.Visible = true;
                    txtCaptcha.Visible = true;
                    pbCaptcha.Visible = true;
                    lblCaptchaHint.Visible = true;
                    LoadCaptcha();
                }

                // С 3-й ошибки блокируем
                if (failedAttempts >= 3) StartBlock();

                txtPassword.Clear();
                UpdateLoginButtonState();
            }
        }

        // Запускаем 10-секундную блокировку
        private void StartBlock()
        {
            blockSeconds = 10;
            lblTimer.Visible = true;
            lblTimer.Text = "00:" + blockSeconds;
            btnLogin.Enabled = false;
            btnLogin.BackColor = Color.Gray;
            blockTimer.Start();
        }

        // Тик таймера блокировки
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
    }
}