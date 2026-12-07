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
            // Если передан ID, значит это редактирование - грузим данные
            if (userId > 0)
            {
                LoadUserData();
            }
        }

        // Метод загрузки данных пользователя из БД
        private void LoadUserData()
        {
            try
            {
                Dictionary<string, object> parameters = new Dictionary<string, object>();
                parameters.Add("@id", userId);

                string sql = "SELECT full_name, login, role, phone FROM users WHERE user_id=@id";
                DataTable dt = DatabaseHelper.ExecuteQuery(sql, parameters);

                if (dt.Rows.Count > 0)
                {
                    // Заполняем поля на форме полученными данными
                    txtName.Text = dt.Rows[0]["full_name"].ToString();
                    txtLogin.Text = dt.Rows[0]["login"].ToString();
                    cmbRole.SelectedItem = dt.Rows[0]["role"].ToString();
                    mtxtPhone.Text = dt.Rows[0]["phone"].ToString(); // Используем маску для телефона
                }
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Ошибка загрузки данных пользователя: " + ex.Message);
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

        // Сохранение пользователя (добавление или обновление)
        private void btnSave_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;

            // Валидация ФИО
            if (string.IsNullOrWhiteSpace(name) == true)
            {
                MessageHelper.ShowWarning("Введите ФИО!");
                return;
            }

            if (ValidationHelper.IsRussianText(name) == false)
            {
                MessageHelper.ShowWarning("ФИО должно содержать только русские буквы и дефис!");
                return;
            }

            // Валидация длины логина
            if (login.Length < 4 || login.Length > 32)
            {
                MessageHelper.ShowWarning("Логин должен быть от 4 до 32 символов!");
                return;
            }

            // Валидация пароля (только если создаем нового или если поле не пустое при редактировании)
            if (userId == 0 || string.IsNullOrWhiteSpace(password) == false)
            {
                if (password.Length < 8 || password.Length > 64)
                {
                    MessageHelper.ShowWarning("Пароль должен быть от 8 до 64 символов!");
                    return;
                }
            }

            // Проверка, что выбрана роль
            if (cmbRole.SelectedIndex == -1)
            {
                MessageHelper.ShowWarning("Выберите роль!");
                return;
            }

            try
            {
                if (userId == 0)
                {
                    // Хэшируем пароль перед сохранением
                    string hash = PasswordHelper.GetHash(password);

                    Dictionary<string, object> parameters = new Dictionary<string, object>();
                    parameters.Add("@n", name);
                    parameters.Add("@l", login);
                    parameters.Add("@p", hash);
                    parameters.Add("@r", cmbRole.SelectedItem.ToString());
                    parameters.Add("@ph", mtxtPhone.Text);

                    string sql = "INSERT INTO users (full_name, login, password_hash, role, phone) VALUES (@n, @l, @p, @r, @ph)";
                    DatabaseHelper.ExecuteNonQuery(sql, parameters);
                }
                else
                {
                    // Обновляем данные существующего пользователя
                    Dictionary<string, object> parameters = new Dictionary<string, object>();
                    parameters.Add("@n", name);
                    parameters.Add("@l", login);
                    parameters.Add("@r", cmbRole.SelectedItem.ToString());
                    parameters.Add("@ph", mtxtPhone.Text);
                    parameters.Add("@id", userId);

                    // Если ввели новый пароль - обновляем и его, иначе оставляем старый
                    if (string.IsNullOrWhiteSpace(password) == false)
                    {
                        parameters.Add("@p", PasswordHelper.GetHash(password));
                        string sqlWithPass = "UPDATE users SET full_name=@n, login=@l, role=@r, phone=@ph, password_hash=@p WHERE user_id=@id";
                        DatabaseHelper.ExecuteNonQuery(sqlWithPass, parameters);
                    }
                    else
                    {
                        string sqlWithoutPass = "UPDATE users SET full_name=@n, login=@l, role=@r, phone=@ph WHERE user_id=@id";
                        DatabaseHelper.ExecuteNonQuery(sqlWithoutPass, parameters);
                    }
                }

                MessageHelper.ShowInfo("Данные успешно сохранены!");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (MySqlException ex)
            {
                // Обработка ошибки дубликата логина (в MySQL это код 1062)
                if (ex.Number == 1062)
                {
                    MessageHelper.ShowError("Пользователь с таким логином уже существует!");
                }
                else
                {
                    MessageHelper.ShowError("Ошибка базы данных: " + ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageHelper.ShowError("Неизвестная ошибка: " + ex.Message);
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