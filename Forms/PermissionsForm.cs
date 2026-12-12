using System;
using System.Data;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;

namespace BoardGame_Store
{
    public partial class PermissionsForm : Form
    {
        public PermissionsForm()
        {
            InitializeComponent();
            SetupGrid();
            LoadRoles();
        }

        private void LoadRoles()
        {
            DataTable dt = DatabaseHelper.ExecuteQuery("SELECT role_id, role_name FROM roles WHERE role_name != 'Администратор'");
            cmbRoles.DataSource = dt;
            cmbRoles.DisplayMember = "role_name";
            cmbRoles.ValueMember = "role_id";
            cmbRoles.SelectedIndexChanged += (s, e) => LoadPermissions();
            LoadPermissions();
        }

        private void SetupGrid()
        {
            dgv.Columns.Clear();
            dgv.Columns.Add("form", "Раздел (Форма)");
            dgv.Columns.Add(new DataGridViewCheckBoxColumn { Name = "view", HeaderText = "Просмотр" });
            dgv.Columns.Add(new DataGridViewCheckBoxColumn { Name = "add", HeaderText = "Добавление" });
            dgv.Columns.Add(new DataGridViewCheckBoxColumn { Name = "edit", HeaderText = "Изменение" });
            dgv.Columns.Add(new DataGridViewCheckBoxColumn { Name = "delete", HeaderText = "Удаление" });

            dgv.Columns["form"].ReadOnly = true;
            dgv.AllowUserToAddRows = false;
        }

        private void LoadPermissions()
        {
            if (cmbRoles.SelectedValue == null) return;
            int roleId = (int)cmbRoles.SelectedValue;
            dgv.Rows.Clear();

            string[] forms = { "Orders", "Games", "Users", "Catalogs", "Discounts", "Special" };
            string[] formNames = { "Заказы", "Товары", "Пользователи", "Справочники", "Скидки", "Спец. возможности" };

            var p = new Dictionary<string, object> { { "@rid", roleId } };
            DataTable dt = DatabaseHelper.ExecuteQuery("SELECT * FROM role_permissions WHERE role_id = @rid", p);

            for (int i = 0; i < forms.Length; i++)
            {
                string formCode = forms[i];
                DataRow row = dt.Select($"form_name = '{formCode}'").FirstOrDefault();

                bool v = row != null && Convert.ToBoolean(row["can_view"]);
                bool a = row != null && Convert.ToBoolean(row["can_add"]);
                bool e = row != null && Convert.ToBoolean(row["can_edit"]);
                bool d = row != null && Convert.ToBoolean(row["can_delete"]);

                dgv.Rows.Add(formNames[i], v, a, e, d);
                dgv.Rows[i].Tag = formCode;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cmbRoles.SelectedValue == null) return;
            int roleId = (int)cmbRoles.SelectedValue;

            try
            {
                foreach (DataGridViewRow row in dgv.Rows)
                {
                    string formCode = row.Tag.ToString();
                    bool v = Convert.ToBoolean(row.Cells["view"].Value ?? false);
                    bool a = Convert.ToBoolean(row.Cells["add"].Value ?? false);
                    bool t = Convert.ToBoolean(row.Cells["edit"].Value ?? false);
                    bool d = Convert.ToBoolean(row.Cells["delete"].Value ?? false);

                    string sql = @"REPLACE INTO role_permissions (role_id, form_name, can_view, can_add, can_edit, can_delete) 
                                   VALUES (@rid, @f, @v, @a, @e, @d)";
                    var p = new Dictionary<string, object> {
                        { "@rid", roleId }, { "@f", formCode },
                        { "@v", v }, { "@a", a }, { "@e", t }, { "@d", d }
                    };
                    DatabaseHelper.ExecuteNonQuery(sql, p);
                }
                MessageHelper.ShowInfo("Права успешно сохранены! Изменения вступят в силу после повторного входа.");
            }
            catch (Exception ex) { MessageHelper.ShowError("Ошибка: " + ex.Message); }
        }
    }
}