namespace BoardGame_Store
{
    partial class CatalogsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CatalogsForm));

            this.lblTitle = new System.Windows.Forms.Label();
            this.tabCatalogs = new System.Windows.Forms.TabControl();

            // --- Вкладка Категории ---
            this.tabCategories = new System.Windows.Forms.TabPage();
            this.tlpCat = new System.Windows.Forms.TableLayoutPanel();
            this.panelCatTop = new System.Windows.Forms.Panel();
            this.txtSearchCat = new System.Windows.Forms.TextBox();
            this.cmbSortCat = new System.Windows.Forms.ComboBox();
            this.dgvCategories = new System.Windows.Forms.DataGridView();
            this.flowCatBottom = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCatAdd = new System.Windows.Forms.Button();
            this.btnCatEdit = new System.Windows.Forms.Button();
            this.btnCatDelete = new System.Windows.Forms.Button();

            // --- Вкладка Клиенты ---
            this.tabCustomers = new System.Windows.Forms.TabPage();
            this.tlpCust = new System.Windows.Forms.TableLayoutPanel();
            this.panelCustTop = new System.Windows.Forms.Panel();
            this.txtSearchCust = new System.Windows.Forms.TextBox();
            this.cmbSortCust = new System.Windows.Forms.ComboBox();
            this.dgvCustomers = new System.Windows.Forms.DataGridView();
            this.flowCustBottom = new System.Windows.Forms.FlowLayoutPanel();
            this.btnCustAdd = new System.Windows.Forms.Button();
            this.btnCustEdit = new System.Windows.Forms.Button();
            this.btnCustDelete = new System.Windows.Forms.Button();

            // --- Вкладка Статусы ---
            this.tabStatuses = new System.Windows.Forms.TabPage();
            this.dgvStatuses = new System.Windows.Forms.DataGridView();

            this.tabCatalogs.SuspendLayout();

            this.tabCategories.SuspendLayout();
            this.tlpCat.SuspendLayout();
            this.panelCatTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategories)).BeginInit();
            this.flowCatBottom.SuspendLayout();

            this.tabCustomers.SuspendLayout();
            this.tlpCust.SuspendLayout();
            this.panelCustTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomers)).BeginInit();
            this.flowCustBottom.SuspendLayout();

            this.tabStatuses.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStatuses)).BeginInit();
            this.SuspendLayout();

            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Trebuchet MS", 18F, System.Drawing.FontStyle.Regular);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(45)))), ((int)(((byte)(48)))));
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(900, 40);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Справочники";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // 
            // tabCatalogs
            // 
            this.tabCatalogs.Controls.Add(this.tabCategories);
            this.tabCatalogs.Controls.Add(this.tabCustomers);
            this.tabCatalogs.Controls.Add(this.tabStatuses);
            this.tabCatalogs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabCatalogs.Font = new System.Drawing.Font("Trebuchet MS", 10F, System.Drawing.FontStyle.Regular);
            this.tabCatalogs.Location = new System.Drawing.Point(0, 40);
            this.tabCatalogs.Name = "tabCatalogs";
            this.tabCatalogs.SelectedIndex = 0;
            this.tabCatalogs.Size = new System.Drawing.Size(900, 660);
            this.tabCatalogs.TabIndex = 0;

            // ==========================================
            // ВКЛАДКА 1: КАТЕГОРИИ (TableLayoutPanel)
            // ==========================================
            this.tabCategories.Controls.Add(this.tlpCat);
            this.tabCategories.Location = new System.Drawing.Point(4, 27);
            this.tabCategories.Name = "tabCategories";
            this.tabCategories.Padding = new System.Windows.Forms.Padding(3);
            this.tabCategories.Size = new System.Drawing.Size(892, 629);
            this.tabCategories.TabIndex = 0;
            this.tabCategories.Text = "Категории";
            this.tabCategories.UseVisualStyleBackColor = true;

            this.tlpCat.ColumnCount = 1;
            this.tlpCat.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCat.Controls.Add(this.panelCatTop, 0, 0);
            this.tlpCat.Controls.Add(this.dgvCategories, 0, 1);
            this.tlpCat.Controls.Add(this.flowCatBottom, 0, 2);
            this.tlpCat.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpCat.Location = new System.Drawing.Point(3, 3);
            this.tlpCat.Name = "tlpCat";
            this.tlpCat.RowCount = 3;
            this.tlpCat.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F)); // Верхняя панель (поиск)
            this.tlpCat.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F)); // Таблица (занимает всё место)
            this.tlpCat.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F)); // Панель кнопок
            this.tlpCat.Size = new System.Drawing.Size(886, 623);
            this.tlpCat.TabIndex = 0;

            // panelCatTop
            this.panelCatTop.Controls.Add(this.txtSearchCat);
            this.panelCatTop.Controls.Add(this.cmbSortCat);
            this.panelCatTop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCatTop.Location = new System.Drawing.Point(3, 3);
            this.panelCatTop.Name = "panelCatTop";
            this.panelCatTop.Size = new System.Drawing.Size(880, 44);
            this.panelCatTop.TabIndex = 0;

            this.txtSearchCat.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearchCat.Font = new System.Drawing.Font("Tahoma", 10F);
            this.txtSearchCat.Location = new System.Drawing.Point(10, 10);
            this.txtSearchCat.Name = "txtSearchCat";
            this.txtSearchCat.Size = new System.Drawing.Size(400, 24);
            this.txtSearchCat.TabIndex = 0;
            this.txtSearchCat.TextChanged += new System.EventHandler(this.txtSearchCat_TextChanged);

            this.cmbSortCat.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbSortCat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSortCat.Font = new System.Drawing.Font("Tahoma", 10F);
            this.cmbSortCat.Items.AddRange(new object[] { "По названию (А-Я)", "По названию (Я-А)" });
            this.cmbSortCat.Location = new System.Drawing.Point(670, 9);
            this.cmbSortCat.Name = "cmbSortCat";
            this.cmbSortCat.Size = new System.Drawing.Size(200, 24);
            this.cmbSortCat.TabIndex = 1;
            this.cmbSortCat.SelectedIndexChanged += new System.EventHandler(this.cmbSortCat_SelectedIndexChanged);

            // dgvCategories
            this.dgvCategories.AllowUserToAddRows = false;
            this.dgvCategories.AllowUserToDeleteRows = false;
            this.dgvCategories.AllowUserToOrderColumns = false;
            this.dgvCategories.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCategories.BackgroundColor = System.Drawing.Color.White;
            this.dgvCategories.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCategories.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCategories.Location = new System.Drawing.Point(3, 53);
            this.dgvCategories.Name = "dgvCategories";
            this.dgvCategories.ReadOnly = true;               // только просмотр
            this.dgvCategories.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically; // запрет редактирования кликом
            this.dgvCategories.RowHeadersVisible = false;
            this.dgvCategories.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCategories.MultiSelect = false;
            this.dgvCategories.Size = new System.Drawing.Size(880, 507);
            this.dgvCategories.TabIndex = 1;
            this.dgvCategories.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCategories_CellDoubleClick);

            // dgvCustomers — аналогично
            this.dgvCustomers.AllowUserToAddRows = false;
            this.dgvCustomers.AllowUserToDeleteRows = false;
            this.dgvCustomers.AllowUserToOrderColumns = false;
            this.dgvCustomers.ReadOnly = true;
            this.dgvCustomers.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.dgvCustomers.MultiSelect = false;

            // dgvStatuses — аналогично
            this.dgvStatuses.AllowUserToAddRows = false;
            this.dgvStatuses.AllowUserToDeleteRows = false;
            this.dgvStatuses.AllowUserToOrderColumns = false;
            this.dgvStatuses.ReadOnly = true;
            this.dgvStatuses.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.dgvStatuses.MultiSelect = false;

            // flowCatBottom (Кнопки)
            this.flowCatBottom.Controls.Add(this.btnCatAdd);
            this.flowCatBottom.Controls.Add(this.btnCatEdit);
            this.flowCatBottom.Controls.Add(this.btnCatDelete);
            this.flowCatBottom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowCatBottom.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.flowCatBottom.Location = new System.Drawing.Point(3, 566);
            this.flowCatBottom.Name = "flowCatBottom";
            this.flowCatBottom.Padding = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.flowCatBottom.Size = new System.Drawing.Size(880, 54);
            this.flowCatBottom.TabIndex = 2;
            this.flowCatBottom.WrapContents = false;

            // Кнопки Категорий
            this.btnCatAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnCatAdd.FlatAppearance.BorderSize = 0;
            this.btnCatAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCatAdd.Font = new System.Drawing.Font("Trebuchet MS", 10F, System.Drawing.FontStyle.Regular);
            this.btnCatAdd.ForeColor = System.Drawing.Color.White;
            this.btnCatAdd.Location = new System.Drawing.Point(10, 10);
            this.btnCatAdd.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnCatAdd.Name = "btnCatAdd";
            this.btnCatAdd.Size = new System.Drawing.Size(150, 40);
            this.btnCatAdd.TabIndex = 0;
            this.btnCatAdd.Text = "Добавить";
            this.btnCatAdd.UseVisualStyleBackColor = false;
            this.btnCatAdd.Click += new System.EventHandler(this.btnCatAdd_Click);

            this.btnCatEdit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnCatEdit.FlatAppearance.BorderSize = 0;
            this.btnCatEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCatEdit.Font = new System.Drawing.Font("Trebuchet MS", 10F, System.Drawing.FontStyle.Regular);
            this.btnCatEdit.ForeColor = System.Drawing.Color.White;
            this.btnCatEdit.Location = new System.Drawing.Point(170, 10);
            this.btnCatEdit.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnCatEdit.Name = "btnCatEdit";
            this.btnCatEdit.Size = new System.Drawing.Size(150, 40);
            this.btnCatEdit.TabIndex = 1;
            this.btnCatEdit.Text = "Изменить";
            this.btnCatEdit.UseVisualStyleBackColor = false;
            this.btnCatEdit.Click += new System.EventHandler(this.btnCatEdit_Click);

            this.btnCatDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnCatDelete.FlatAppearance.BorderSize = 0;
            this.btnCatDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCatDelete.Font = new System.Drawing.Font("Trebuchet MS", 10F, System.Drawing.FontStyle.Regular);
            this.btnCatDelete.ForeColor = System.Drawing.Color.White;
            this.btnCatDelete.Location = new System.Drawing.Point(330, 10);
            this.btnCatDelete.Margin = new System.Windows.Forms.Padding(0);
            this.btnCatDelete.Name = "btnCatDelete";
            this.btnCatDelete.Size = new System.Drawing.Size(150, 40);
            this.btnCatDelete.TabIndex = 2;
            this.btnCatDelete.Text = "Удалить";
            this.btnCatDelete.UseVisualStyleBackColor = false;
            this.btnCatDelete.Click += new System.EventHandler(this.btnCatDelete_Click);

            // ==========================================
            // ВКЛАДКА 2: КЛИЕНТЫ (Аналогично)
            // ==========================================
            this.tabCustomers.Controls.Add(this.tlpCust);
            this.tabCustomers.Location = new System.Drawing.Point(4, 27);
            this.tabCustomers.Name = "tabCustomers";
            this.tabCustomers.Padding = new System.Windows.Forms.Padding(3);
            this.tabCustomers.Size = new System.Drawing.Size(892, 629);
            this.tabCustomers.TabIndex = 1;
            this.tabCustomers.Text = "Клиенты";
            this.tabCustomers.UseVisualStyleBackColor = true;

            this.tlpCust.ColumnCount = 1;
            this.tlpCust.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCust.Controls.Add(this.panelCustTop, 0, 0);
            this.tlpCust.Controls.Add(this.dgvCustomers, 0, 1);
            this.tlpCust.Controls.Add(this.flowCustBottom, 0, 2);
            this.tlpCust.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpCust.Location = new System.Drawing.Point(3, 3);
            this.tlpCust.Name = "tlpCust";
            this.tlpCust.RowCount = 3;
            this.tlpCust.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.tlpCust.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpCust.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tlpCust.Size = new System.Drawing.Size(886, 623);
            this.tlpCust.TabIndex = 0;

            this.panelCustTop.Controls.Add(this.txtSearchCust);
            this.panelCustTop.Controls.Add(this.cmbSortCust);
            this.panelCustTop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCustTop.Location = new System.Drawing.Point(3, 3);
            this.panelCustTop.Name = "panelCustTop";
            this.panelCustTop.Size = new System.Drawing.Size(880, 44);
            this.panelCustTop.TabIndex = 0;

            this.txtSearchCust.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtSearchCust.Font = new System.Drawing.Font("Tahoma", 10F);
            this.txtSearchCust.Location = new System.Drawing.Point(10, 10);
            this.txtSearchCust.Name = "txtSearchCust";
            this.txtSearchCust.Size = new System.Drawing.Size(400, 24);
            this.txtSearchCust.TabIndex = 0;
            this.txtSearchCust.TextChanged += new System.EventHandler(this.txtSearchCust_TextChanged);

            this.cmbSortCust.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbSortCust.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSortCust.Font = new System.Drawing.Font("Tahoma", 10F);
            this.cmbSortCust.Items.AddRange(new object[] { "По ФИО (А-Я)", "По ФИО (Я-А)" });
            this.cmbSortCust.Location = new System.Drawing.Point(670, 9);
            this.cmbSortCust.Name = "cmbSortCust";
            this.cmbSortCust.Size = new System.Drawing.Size(200, 24);
            this.cmbSortCust.TabIndex = 1;
            this.cmbSortCust.SelectedIndexChanged += new System.EventHandler(this.cmbSortCust_SelectedIndexChanged);

            this.dgvCustomers.AllowUserToAddRows = false;
            this.dgvCustomers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCustomers.BackgroundColor = System.Drawing.Color.White;
            this.dgvCustomers.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCustomers.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCustomers.Location = new System.Drawing.Point(3, 53);
            this.dgvCustomers.Name = "dgvCustomers";
            this.dgvCustomers.ReadOnly = true;
            this.dgvCustomers.RowHeadersVisible = false;
            this.dgvCustomers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCustomers.Size = new System.Drawing.Size(880, 507);
            this.dgvCustomers.TabIndex = 1;
            this.dgvCustomers.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCustomers_CellDoubleClick);

            this.flowCustBottom.Controls.Add(this.btnCustAdd);
            this.flowCustBottom.Controls.Add(this.btnCustEdit);
            this.flowCustBottom.Controls.Add(this.btnCustDelete);
            this.flowCustBottom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowCustBottom.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            this.flowCustBottom.Location = new System.Drawing.Point(3, 566);
            this.flowCustBottom.Name = "flowCustBottom";
            this.flowCustBottom.Padding = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.flowCustBottom.Size = new System.Drawing.Size(880, 54);
            this.flowCustBottom.TabIndex = 2;
            this.flowCustBottom.WrapContents = false;

            this.btnCustAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnCustAdd.FlatAppearance.BorderSize = 0;
            this.btnCustAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCustAdd.Font = new System.Drawing.Font("Trebuchet MS", 10F, System.Drawing.FontStyle.Regular);
            this.btnCustAdd.ForeColor = System.Drawing.Color.White;
            this.btnCustAdd.Location = new System.Drawing.Point(10, 10);
            this.btnCustAdd.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnCustAdd.Name = "btnCustAdd";
            this.btnCustAdd.Size = new System.Drawing.Size(150, 40);
            this.btnCustAdd.TabIndex = 0;
            this.btnCustAdd.Text = "Добавить";
            this.btnCustAdd.UseVisualStyleBackColor = false;
            this.btnCustAdd.Click += new System.EventHandler(this.btnCustAdd_Click);

            this.btnCustEdit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnCustEdit.FlatAppearance.BorderSize = 0;
            this.btnCustEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCustEdit.Font = new System.Drawing.Font("Trebuchet MS", 10F, System.Drawing.FontStyle.Regular);
            this.btnCustEdit.ForeColor = System.Drawing.Color.White;
            this.btnCustEdit.Location = new System.Drawing.Point(170, 10);
            this.btnCustEdit.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.btnCustEdit.Name = "btnCustEdit";
            this.btnCustEdit.Size = new System.Drawing.Size(150, 40);
            this.btnCustEdit.TabIndex = 1;
            this.btnCustEdit.Text = "Изменить";
            this.btnCustEdit.UseVisualStyleBackColor = false;
            this.btnCustEdit.Click += new System.EventHandler(this.btnCustEdit_Click);

            this.btnCustDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnCustDelete.FlatAppearance.BorderSize = 0;
            this.btnCustDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCustDelete.Font = new System.Drawing.Font("Trebuchet MS", 10F, System.Drawing.FontStyle.Regular);
            this.btnCustDelete.ForeColor = System.Drawing.Color.White;
            this.btnCustDelete.Location = new System.Drawing.Point(330, 10);
            this.btnCustDelete.Margin = new System.Windows.Forms.Padding(0);
            this.btnCustDelete.Name = "btnCustDelete";
            this.btnCustDelete.Size = new System.Drawing.Size(150, 40);
            this.btnCustDelete.TabIndex = 2;
            this.btnCustDelete.Text = "Удалить";
            this.btnCustDelete.UseVisualStyleBackColor = false;
            this.btnCustDelete.Click += new System.EventHandler(this.btnCustDelete_Click);

            // ==========================================
            // ВКЛАДКА 3: СТАТУСЫ (Только таблица)
            // ==========================================
            this.tabStatuses.Controls.Add(this.dgvStatuses);
            this.tabStatuses.Location = new System.Drawing.Point(4, 27);
            this.tabStatuses.Name = "tabStatuses";
            this.tabStatuses.Padding = new System.Windows.Forms.Padding(3);
            this.tabStatuses.Size = new System.Drawing.Size(892, 629);
            this.tabStatuses.TabIndex = 2;
            this.tabStatuses.Text = "Статусы";
            this.tabStatuses.UseVisualStyleBackColor = true;

            this.dgvStatuses.AllowUserToAddRows = false;
            this.dgvStatuses.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvStatuses.BackgroundColor = System.Drawing.Color.White;
            this.dgvStatuses.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvStatuses.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvStatuses.Location = new System.Drawing.Point(3, 3);
            this.dgvStatuses.Name = "dgvStatuses";
            this.dgvStatuses.ReadOnly = true;
            this.dgvStatuses.RowHeadersVisible = false;
            this.dgvStatuses.Size = new System.Drawing.Size(886, 623);
            this.dgvStatuses.TabIndex = 0;

            // 
            // CatalogsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 700);
            this.ControlBox = false;
            this.Controls.Add(this.tabCatalogs);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Tahoma", 10F);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(800, 600); 
            this.Name = "CatalogsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Справочники";
            this.Load += new System.EventHandler(this.CatalogsForm_Load);

            this.tabCatalogs.ResumeLayout(false);

            this.tabCategories.ResumeLayout(false);
            this.tlpCat.ResumeLayout(false);
            this.panelCatTop.ResumeLayout(false);
            this.panelCatTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategories)).EndInit();
            this.flowCatBottom.ResumeLayout(false);

            this.tabCustomers.ResumeLayout(false);
            this.tlpCust.ResumeLayout(false);
            this.panelCustTop.ResumeLayout(false);
            this.panelCustTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomers)).EndInit();
            this.flowCustBottom.ResumeLayout(false);

            this.tabStatuses.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvStatuses)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TabControl tabCatalogs;

        private System.Windows.Forms.TabPage tabCategories;
        private System.Windows.Forms.TableLayoutPanel tlpCat;
        private System.Windows.Forms.Panel panelCatTop;
        private System.Windows.Forms.TextBox txtSearchCat;
        private System.Windows.Forms.ComboBox cmbSortCat;
        private System.Windows.Forms.DataGridView dgvCategories;
        private System.Windows.Forms.FlowLayoutPanel flowCatBottom;
        private System.Windows.Forms.Button btnCatAdd;
        private System.Windows.Forms.Button btnCatEdit;
        private System.Windows.Forms.Button btnCatDelete;

        private System.Windows.Forms.TabPage tabCustomers;
        private System.Windows.Forms.TableLayoutPanel tlpCust;
        private System.Windows.Forms.Panel panelCustTop;
        private System.Windows.Forms.TextBox txtSearchCust;
        private System.Windows.Forms.ComboBox cmbSortCust;
        private System.Windows.Forms.DataGridView dgvCustomers;
        private System.Windows.Forms.FlowLayoutPanel flowCustBottom;
        private System.Windows.Forms.Button btnCustAdd;
        private System.Windows.Forms.Button btnCustEdit;
        private System.Windows.Forms.Button btnCustDelete;

        private System.Windows.Forms.TabPage tabStatuses;
        private System.Windows.Forms.DataGridView dgvStatuses;
    }
}