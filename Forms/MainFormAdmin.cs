using System;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using BoardGame_Store.Helpers;

namespace BoardGame_Store
{
    public partial class MainFormAdmin : Form
    {
        private UsersForm usersForm;
        private CatalogsForm catalogsForm;
        private SpecialForm specialForm;
        private PermissionsForm permissionsForm; // Новая форма

        private Timer inactivityTimer;
        private int inactivitySeconds = 0;
        private int TimeoutLimit = 30;
        private bool isLoggingOut = false;

        public MainFormAdmin()
        {
            InitializeComponent();

            lblUserInfo.Text = CurrentUser.FullName + " (" + CurrentUser.Role + ")";

            // Читаем настройку времени бездействия
            try { TimeoutLimit = Properties.Settings.Default.IdleTimeoutSeconds; } catch { TimeoutLimit = 30; }

            // 1. Убираем лишние вкладки у Админа
            tabMain.TabPages.Remove(tabOrders);
            tabMain.TabPages.Remove(tabGames);
            tabMain.TabPages.Remove(tabDiscounts);

            // 2. Добавляем вкладку "Права доступа"
            TabPage tabPerms = new TabPage("🔐 Права доступа");
            permissionsForm = new PermissionsForm();
            permissionsForm.TopLevel = false;
            permissionsForm.FormBorderStyle = FormBorderStyle.None;
            permissionsForm.Dock = DockStyle.Fill;
            tabPerms.Controls.Add(permissionsForm);
            permissionsForm.Show();
            tabMain.TabPages.Add(tabPerms);

            // 3. Открываем по умолчанию Пользователей
            tabMain.SelectedTab = tabUsers;
            if (usersForm == null || usersForm.IsDisposed)
            {
                usersForm = new UsersForm();
                LoadFormInTab(usersForm, tabUsers);
            }

            SetupInactivityTimer();

            // Автобэкап при входе в фоне
            Task.Run(() => MakeAutoBackup("вход"));
        }

        private void MakeAutoBackup(string reason)
        {
            try
            {
                string backupFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "BoardGameStore_Backups");
                if (!Directory.Exists(backupFolder)) Directory.CreateDirectory(backupFolder);

                string fileName = $"auto_backup_{reason}_{DateTime.Now:yyyyMMdd_HHmmss}.sql";
                string filePath = Path.Combine(backupFolder, fileName);

                BackupHelper helper = new BackupHelper();
                helper.CreateBackup(filePath, out string _);
            }
            catch { }
        }

        private void SetupInactivityTimer()
        {
            inactivityTimer = new Timer();
            inactivityTimer.Interval = 1000;
            inactivityTimer.Tick += InactivityTimer_Tick;
            inactivityTimer.Start();

            this.MouseMove += ResetInactivity;
            this.KeyDown += ResetInactivity;
            this.MouseClick += ResetInactivity;
            this.KeyPress += ResetInactivity;
        }

        private void ResetInactivity(object sender, EventArgs e) { inactivitySeconds = 0; }

        private void InactivityTimer_Tick(object sender, EventArgs e)
        {
            inactivitySeconds++;

            if (inactivitySeconds >= TimeoutLimit)
            {
                inactivityTimer.Stop();
                MessageBox.Show("Система заблокирована из-за отсутствия активности более " + TimeoutLimit + " секунд.", "Блокировка", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                isLoggingOut = true;
                this.Hide();

                LoginForm login = new LoginForm();
                login.ShowDialog();

                this.Close();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageHelper.AskConfirm("Вы уверены, что хотите выйти из программы?") == true)
            {
                MakeAutoBackup("выход");
                isLoggingOut = true;
                Application.Exit(); 
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!isLoggingOut)
            {
                MakeAutoBackup("выход");
                isLoggingOut = true;
            }
            base.OnFormClosing(e);
        }

        private void LoadFormInTab(Form form, TabPage page)
        {
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            page.Controls.Add(form);
            form.Show();

            foreach (Control c in form.Controls)
            {
                if (c.Name == "btnBack") c.Visible = false;
            }
        }

        private void tabMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (tabMain.SelectedTab == tabUsers)
                {
                    if (usersForm == null || usersForm.IsDisposed) { usersForm = new UsersForm(); LoadFormInTab(usersForm, tabUsers); }
                    else { usersForm.RefreshData(); }
                }
                else if (tabMain.SelectedTab == tabCatalogs)
                {
                    if (catalogsForm == null || catalogsForm.IsDisposed) { catalogsForm = new CatalogsForm(0); LoadFormInTab(catalogsForm, tabCatalogs); }
                    else { catalogsForm.RefreshData(); }
                }
                else if (tabMain.SelectedTab == tabSpecial)
                {
                    if (specialForm == null || specialForm.IsDisposed) { specialForm = new SpecialForm(); LoadFormInTab(specialForm, tabSpecial); }
                }
            }
            catch (Exception ex) { MessageHelper.ShowError("Ошибка при переключении вкладки: " + ex.Message); }
        }
    }
}