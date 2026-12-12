using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Collections.Generic;

namespace BoardGame_Store
{
    public partial class UserEditForm : Form
    {
        private int userId = 0; // 0 - значит добавляем нового, иначе редактируем существующего

        // Конструктор для создания нового пользователя
        public UserEditForm()
        {
            InitializeComponent();
            lblTitle.Text = "Добавление пользователя";
        }

        // Конструктор для редактирования (принимает ID)
        public UserEditForm(int id)
        {
            InitializeComponent();
            this.userId = id;
            lblTitle.Text = "Редактирование пользователя";
        }

        private void UserEditForm_Load(object sender, EventArgs e)
        {
            try
            {
                // Грузим роли из БД
                DataTable dtRoles = DatabaseHelper.ExecuteQuery("SELECT role_id, role_name FROM roles");
                cmbRole.DataSource = dtRoles;
                cmbRole.DisplayMember = "role_name";
                cmbRole.ValueMember = "role_id";

                if (userId > 0) LoadUserData();
            }
            catch (Exception ex) { MessageHelper.ShowError("Ошибка загрузки ролей: " + ex.Message); }
        }

        private void LoadUserData()
        {
            try
            {
                Dictionary<string, object> parameters = new Dictionary<string, object>();
                parameters.Add("@id", userId);
                string sql = "SELECT full_name, login, role_id, phone FROM users WHERE user_id=@id";
                DataTable dt = DatabaseHelper.ExecuteQuery(sql, parameters);

                if (dt.Rows.Count > 0)
                {
                    txtName.Text = dt.Rows[0]["full_name"].ToString();
                    txtLogin.Text = dt.Rows[0]["login"].ToString();
                    cmbRole.SelectedValue = dt.Rows[0]["role_id"]; // Выбираем роль по ID
                    mtxtPhone.Text = dt.Rows[0]["phone"].ToString();
                }
            }
            catch (Exception ex) { MessageHelper.ShowError("Ошибка: " + ex.Message); }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;

            // Валидации оставляем как были...
            if (string.IsNullOrWhiteSpace(name)) { MessageHelper.ShowWarning("Введите ФИО!"); return; }
            if (!ValidationHelper.IsRussianText(name)) { MessageHelper.ShowWarning("Только русские буквы!"); return; }
            if (login.Length < 4 || login.Length > 32) { MessageHelper.ShowWarning("Логин 4-32 символа!"); return; }
            if ((userId == 0 || !string.IsNullOrWhiteSpace(password)) && (password.Length < 8 || password.Length > 64)) { MessageHelper.ShowWarning("Пароль 8-64 символа!"); return; }
            if (cmbRole.SelectedIndex == -1) { MessageHelper.ShowWarning("Выберите роль!"); return; }

            try
            {
                Dictionary<string, object> parameters = new Dictionary<string, object>();
                parameters.Add("@n", name);
                parameters.Add("@l", login);
                parameters.Add("@rid", cmbRole.SelectedValue);
                parameters.Add("@ph", mtxtPhone.Text);

                if (userId == 0)
                {
                    parameters.Add("@p", PasswordHelper.GetHash(password));
                    string sql = "INSERT INTO users (full_name, login, password_hash, role_id, phone) VALUES (@n, @l, @p, @rid, @ph)";
                    DatabaseHelper.ExecuteNonQuery(sql, parameters);
                }
                else
                {
                    parameters.Add("@id", userId);
                    if (!string.IsNullOrWhiteSpace(password))
                    {
                        parameters.Add("@p", PasswordHelper.GetHash(password));
                        string sql = "UPDATE users SET full_name=@n, login=@l, role_id=@rid, phone=@ph, password_hash=@p WHERE user_id=@id";
                        DatabaseHelper.ExecuteNonQuery(sql, parameters);
                    }
                    else
                    {
                        string sql = "UPDATE users SET full_name=@n, login=@l, role_id=@rid, phone=@ph WHERE user_id=@id";
                        DatabaseHelper.ExecuteNonQuery(sql, parameters);
                    }
                }

                MessageHelper.ShowInfo("Данные сохранены!");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (MySqlException ex)
            {
                if (ex.Number == 1062) MessageHelper.ShowError("Логин уже существует!");
                else MessageHelper.ShowError("Ошибка БД: " + ex.Message);
            }
        }

        // Переключение видимости пароля (иконка глазика)
        private void btnShowPass_Click(object sender, EventArgs e)
        {
            if (txtPassword.PasswordChar == '●')
            {
                txtPassword.PasswordChar = '\0';
                btnShowPass.Text = "🙈"; // Меняем иконку на "обезьянку"
            }
            else
            {
                txtPassword.PasswordChar = '●';
                btnShowPass.Text = "👁"; // Возвращаем "глаз"
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Автоматическое форматирование ФИО (заглавные буквы)
        private void txtName_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtName.Text) == true)
            {
                return;
            }

            string formattedText = ValidationHelper.CapitalizeWords(txtName.Text);

            if (txtName.Text != formattedText)
            {
                // Запоминаем позицию курсора, чтобы он не перескакивал в начало
                int cursorPosition = txtName.SelectionStart;
                txtName.Text = formattedText;
                txtName.SelectionStart = cursorPosition;
            }
        }
    }
}