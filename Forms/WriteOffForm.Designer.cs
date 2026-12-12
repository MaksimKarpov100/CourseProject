namespace BoardGame_Store
{
    partial class WriteOffForm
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
            this.dgv = new System.Windows.Forms.DataGridView();
            this.lblQty = new System.Windows.Forms.Label();
            this.nudQty = new System.Windows.Forms.NumericUpDown();
            this.lblReason = new System.Windows.Forms.Label();
            this.cmbReason = new System.Windows.Forms.ComboBox();
            this.btnWriteOff = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQty)).BeginInit();
            this.SuspendLayout();
            // 
            // dgv
            // 
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv.BackgroundColor = System.Drawing.Color.White;
            this.dgv.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv.Font = new System.Drawing.Font("Tahoma", 10F);
            this.dgv.Location = new System.Drawing.Point(12, 12);
            this.dgv.Name = "dgv";
            this.dgv.ReadOnly = true;
            this.dgv.RowHeadersVisible = false;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.Size = new System.Drawing.Size(760, 459);
            this.dgv.TabIndex = 0;
            this.dgv.SelectionChanged += new System.EventHandler(this.Dgv_SelectionChanged);
            // 
            // lblQty
            // 
            this.lblQty.AutoSize = true;
            this.lblQty.Font = new System.Drawing.Font("Tahoma", 10F);
            this.lblQty.Location = new System.Drawing.Point(21, 495);
            this.lblQty.Name = "lblQty";
            this.lblQty.Size = new System.Drawing.Size(90, 17);
            this.lblQty.TabIndex = 1;
            this.lblQty.Text = "Количество:";
            // 
            // nudQty
            // 
            this.nudQty.Font = new System.Drawing.Font("Tahoma", 10F);
            this.nudQty.Location = new System.Drawing.Point(117, 493);
            this.nudQty.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudQty.Name = "nudQty";
            this.nudQty.Size = new System.Drawing.Size(80, 24);
            this.nudQty.TabIndex = 2;
            this.nudQty.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudQty.ValueChanged += new System.EventHandler(this.nudQty_ValueChanged);
            // 
            // lblReason
            // 
            this.lblReason.AutoSize = true;
            this.lblReason.Font = new System.Drawing.Font("Tahoma", 10F);
            this.lblReason.Location = new System.Drawing.Point(203, 495);
            this.lblReason.Name = "lblReason";
            this.lblReason.Size = new System.Drawing.Size(133, 17);
            this.lblReason.TabIndex = 3;
            this.lblReason.Text = "Причина списания:";
            // 
            // cmbReason
            // 
            this.cmbReason.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReason.Font = new System.Drawing.Font("Tahoma", 10F);
            this.cmbReason.FormattingEnabled = true;
            this.cmbReason.Items.AddRange(new object[] {
            "Брак",
            "Повреждение при транспортировке",
            "Истек срок годности",
            "Утеря"});
            this.cmbReason.Location = new System.Drawing.Point(342, 492);
            this.cmbReason.Name = "cmbReason";
            this.cmbReason.Size = new System.Drawing.Size(250, 24);
            this.cmbReason.TabIndex = 4;
            // 
            // btnWriteOff
            // 
            this.btnWriteOff.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnWriteOff.BackColor = System.Drawing.Color.Firebrick;
            this.btnWriteOff.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnWriteOff.FlatAppearance.BorderSize = 0;
            this.btnWriteOff.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(85)))), ((int)(((byte)(85)))));
            this.btnWriteOff.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnWriteOff.Font = new System.Drawing.Font("Trebuchet MS", 11F, System.Drawing.FontStyle.Bold);
            this.btnWriteOff.ForeColor = System.Drawing.Color.White;
            this.btnWriteOff.Location = new System.Drawing.Point(12, 529);
            this.btnWriteOff.Name = "btnWriteOff";
            this.btnWriteOff.Size = new System.Drawing.Size(760, 45);
            this.btnWriteOff.TabIndex = 5;
            this.btnWriteOff.Text = "Списать и напечатать акт";
            this.btnWriteOff.UseVisualStyleBackColor = false;
            this.btnWriteOff.Click += new System.EventHandler(this.BtnWriteOff_Click);
            // 
            // WriteOffForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(784, 590);
            this.Controls.Add(this.btnWriteOff);
            this.Controls.Add(this.cmbReason);
            this.Controls.Add(this.lblReason);
            this.Controls.Add(this.nudQty);
            this.Controls.Add(this.lblQty);
            this.Controls.Add(this.dgv);
            this.Font = new System.Drawing.Font("Tahoma", 10F);
            this.Name = "WriteOffForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Списание товаров";
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQty)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.DataGridView dgv;
        private System.Windows.Forms.Label lblQty;
        private System.Windows.Forms.NumericUpDown nudQty;
        private System.Windows.Forms.Label lblReason;
        private System.Windows.Forms.ComboBox cmbReason;
        private System.Windows.Forms.Button btnWriteOff;
    }
}