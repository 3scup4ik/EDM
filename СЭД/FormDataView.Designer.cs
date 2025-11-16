namespace СЭД
{
    partial class FormDataView
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.DataGridView dataGridViewUsers;
        private System.Windows.Forms.GroupBox groupBoxFilter;
        private System.Windows.Forms.ComboBox comboBoxUserColumn;
        private System.Windows.Forms.TextBox textBoxUserValue;
        private System.Windows.Forms.ComboBox comboBoxUserOperation;
        private System.Windows.Forms.CheckBox checkBoxUserDesc;
        private System.Windows.Forms.Button btnApplyUserFilter;
        private System.Windows.Forms.Button btnResetUserFilter;
        private System.Windows.Forms.Label labelColumn;
        private System.Windows.Forms.Label labelOperation;
        private System.Windows.Forms.Label labelSort;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.dataGridViewUsers = new System.Windows.Forms.DataGridView();
            this.groupBoxFilter = new System.Windows.Forms.GroupBox();
            this.labelSort = new System.Windows.Forms.Label();
            this.labelOperation = new System.Windows.Forms.Label();
            this.labelColumn = new System.Windows.Forms.Label();
            this.btnResetUserFilter = new System.Windows.Forms.Button();
            this.btnApplyUserFilter = new System.Windows.Forms.Button();
            this.checkBoxUserDesc = new System.Windows.Forms.CheckBox();
            this.comboBoxUserOperation = new System.Windows.Forms.ComboBox();
            this.textBoxUserValue = new System.Windows.Forms.TextBox();
            this.comboBoxUserColumn = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewUsers)).BeginInit();
            this.groupBoxFilter.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridViewUsers
            // 
            this.dataGridViewUsers.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewUsers.Location = new System.Drawing.Point(12, 120);
            this.dataGridViewUsers.Name = "dataGridViewUsers";
            this.dataGridViewUsers.RowHeadersWidth = 51;
            this.dataGridViewUsers.Size = new System.Drawing.Size(960, 400);
            this.dataGridViewUsers.TabIndex = 0;
            // 
            // groupBoxFilter
            // 
            this.groupBoxFilter.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxFilter.Controls.Add(this.labelSort);
            this.groupBoxFilter.Controls.Add(this.labelOperation);
            this.groupBoxFilter.Controls.Add(this.labelColumn);
            this.groupBoxFilter.Controls.Add(this.btnResetUserFilter);
            this.groupBoxFilter.Controls.Add(this.btnApplyUserFilter);
            this.groupBoxFilter.Controls.Add(this.checkBoxUserDesc);
            this.groupBoxFilter.Controls.Add(this.comboBoxUserOperation);
            this.groupBoxFilter.Controls.Add(this.textBoxUserValue);
            this.groupBoxFilter.Controls.Add(this.comboBoxUserColumn);
            this.groupBoxFilter.Location = new System.Drawing.Point(12, 12);
            this.groupBoxFilter.Name = "groupBoxFilter";
            this.groupBoxFilter.Size = new System.Drawing.Size(960, 102);
            this.groupBoxFilter.TabIndex = 1;
            this.groupBoxFilter.TabStop = false;
            this.groupBoxFilter.Text = "Фильтрация и сортировка пользователей";
            // 
            // labelSort
            // 
            this.labelSort.AutoSize = true;
            this.labelSort.Location = new System.Drawing.Point(620, 25);
            this.labelSort.Name = "labelSort";
            this.labelSort.Size = new System.Drawing.Size(85, 16);
            this.labelSort.TabIndex = 8;
            this.labelSort.Text = "Сортировка";
            // 
            // labelOperation
            // 
            this.labelOperation.AutoSize = true;
            this.labelOperation.Location = new System.Drawing.Point(320, 25);
            this.labelOperation.Name = "labelOperation";
            this.labelOperation.Size = new System.Drawing.Size(77, 16);
            this.labelOperation.TabIndex = 7;
            this.labelOperation.Text = "Операция";
            // 
            // labelColumn
            // 
            this.labelColumn.AutoSize = true;
            this.labelColumn.Location = new System.Drawing.Point(20, 25);
            this.labelColumn.Name = "labelColumn";
            this.labelColumn.Size = new System.Drawing.Size(42, 16);
            this.labelColumn.TabIndex = 6;
            this.labelColumn.Text = "Поле";
            // 
            // btnResetUserFilter
            // 
            this.btnResetUserFilter.Location = new System.Drawing.Point(820, 55);
            this.btnResetUserFilter.Name = "btnResetUserFilter";
            this.btnResetUserFilter.Size = new System.Drawing.Size(120, 35);
            this.btnResetUserFilter.TabIndex = 5;
            this.btnResetUserFilter.Text = "Сбросить";
            this.btnResetUserFilter.UseVisualStyleBackColor = true;
            this.btnResetUserFilter.Click += new System.EventHandler(this.btnResetUserFilter_Click);
            // 
            // btnApplyUserFilter
            // 
            this.btnApplyUserFilter.Location = new System.Drawing.Point(820, 15);
            this.btnApplyUserFilter.Name = "btnApplyUserFilter";
            this.btnApplyUserFilter.Size = new System.Drawing.Size(120, 35);
            this.btnApplyUserFilter.TabIndex = 4;
            this.btnApplyUserFilter.Text = "Применить";
            this.btnApplyUserFilter.UseVisualStyleBackColor = true;
            this.btnApplyUserFilter.Click += new System.EventHandler(this.btnApplyUserFilter_Click);
            // 
            // checkBoxUserDesc
            // 
            this.checkBoxUserDesc.AutoSize = true;
            this.checkBoxUserDesc.Location = new System.Drawing.Point(620, 55);
            this.checkBoxUserDesc.Name = "checkBoxUserDesc";
            this.checkBoxUserDesc.Size = new System.Drawing.Size(175, 20);
            this.checkBoxUserDesc.TabIndex = 3;
            this.checkBoxUserDesc.Text = "По убыванию (DESC)";
            this.checkBoxUserDesc.UseVisualStyleBackColor = true;
            // 
            // comboBoxUserOperation
            // 
            this.comboBoxUserOperation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxUserOperation.FormattingEnabled = true;
            this.comboBoxUserOperation.Location = new System.Drawing.Point(320, 50);
            this.comboBoxUserOperation.Name = "comboBoxUserOperation";
            this.comboBoxUserOperation.Size = new System.Drawing.Size(280, 24);
            this.comboBoxUserOperation.TabIndex = 2;
            // 
            // textBoxUserValue
            // 
            this.textBoxUserValue.Location = new System.Drawing.Point(20, 50);
            this.textBoxUserValue.Name = "textBoxUserValue";
            this.textBoxUserValue.Size = new System.Drawing.Size(280, 22);
            this.textBoxUserValue.TabIndex = 1;
            // 
            // comboBoxUserColumn
            // 
            this.comboBoxUserColumn.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxUserColumn.FormattingEnabled = true;
            this.comboBoxUserColumn.Location = new System.Drawing.Point(20, 50);
            this.comboBoxUserColumn.Name = "comboBoxUserColumn";
            this.comboBoxUserColumn.Size = new System.Drawing.Size(280, 24);
            this.comboBoxUserColumn.TabIndex = 0;
            // 
            // FormDataView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 532);
            this.Controls.Add(this.groupBoxFilter);
            this.Controls.Add(this.dataGridViewUsers);
            this.Name = "FormDataView";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DataView - Пользователи системы";
            this.Load += new System.EventHandler(this.FormDataView_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewUsers)).EndInit();
            this.groupBoxFilter.ResumeLayout(false);
            this.groupBoxFilter.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
    }
}