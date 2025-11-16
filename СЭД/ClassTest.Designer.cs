namespace СЭД
{
    partial class ClassTest
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.NumericUpDown numericId;
        private System.Windows.Forms.TextBox txtOutput;
        private System.Windows.Forms.Button btnTestDefault;
        private System.Windows.Forms.Button btnTestParams;
        private System.Windows.Forms.Button btnTestAll;
        private System.Windows.Forms.Button btnTestAccess;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblStaticInfo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;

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
            this.txtName = new System.Windows.Forms.TextBox();
            this.numericId = new System.Windows.Forms.NumericUpDown();
            this.txtOutput = new System.Windows.Forms.TextBox();
            this.btnTestDefault = new System.Windows.Forms.Button();
            this.btnTestParams = new System.Windows.Forms.Button();
            this.btnTestAll = new System.Windows.Forms.Button();
            this.btnTestAccess = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.lblStaticInfo = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.dtpBirthDate = new System.Windows.Forms.DateTimePicker();
            this.txtContact = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numericId)).BeginInit();
            this.SuspendLayout();
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(90, 41);
            this.txtName.Margin = new System.Windows.Forms.Padding(2);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(151, 20);
            this.txtName.TabIndex = 0;
            // 
            // numericId
            // 
            this.numericId.Location = new System.Drawing.Point(90, 16);
            this.numericId.Margin = new System.Windows.Forms.Padding(2);
            this.numericId.Name = "numericId";
            this.numericId.Size = new System.Drawing.Size(75, 20);
            this.numericId.TabIndex = 1;
            // 
            // txtOutput
            // 
            this.txtOutput.Location = new System.Drawing.Point(262, 16);
            this.txtOutput.Margin = new System.Windows.Forms.Padding(2);
            this.txtOutput.Multiline = true;
            this.txtOutput.Name = "txtOutput";
            this.txtOutput.ReadOnly = true;
            this.txtOutput.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtOutput.Size = new System.Drawing.Size(301, 244);
            this.txtOutput.TabIndex = 4;
            // 
            // btnTestDefault
            // 
            this.btnTestDefault.Location = new System.Drawing.Point(135, 164);
            this.btnTestDefault.Margin = new System.Windows.Forms.Padding(2);
            this.btnTestDefault.Name = "btnTestDefault";
            this.btnTestDefault.Size = new System.Drawing.Size(112, 38);
            this.btnTestDefault.TabIndex = 5;
            this.btnTestDefault.Text = "Тест по умолчанию";
            this.btnTestDefault.UseVisualStyleBackColor = true;
            this.btnTestDefault.Click += new System.EventHandler(this.btnTestDefault_Click);
            // 
            // btnTestParams
            // 
            this.btnTestParams.Location = new System.Drawing.Point(135, 122);
            this.btnTestParams.Margin = new System.Windows.Forms.Padding(2);
            this.btnTestParams.Name = "btnTestParams";
            this.btnTestParams.Size = new System.Drawing.Size(112, 38);
            this.btnTestParams.TabIndex = 6;
            this.btnTestParams.Text = "Тест с параметрами";
            this.btnTestParams.UseVisualStyleBackColor = true;
            this.btnTestParams.Click += new System.EventHandler(this.btnTestParams_Click);
            // 
            // btnTestAll
            // 
            this.btnTestAll.Location = new System.Drawing.Point(15, 122);
            this.btnTestAll.Margin = new System.Windows.Forms.Padding(2);
            this.btnTestAll.Name = "btnTestAll";
            this.btnTestAll.Size = new System.Drawing.Size(112, 24);
            this.btnTestAll.TabIndex = 7;
            this.btnTestAll.Text = "Тест всех конструкторов";
            this.btnTestAll.UseVisualStyleBackColor = true;
            this.btnTestAll.Click += new System.EventHandler(this.btnTestAll_Click);
            // 
            // btnTestAccess
            // 
            this.btnTestAccess.Location = new System.Drawing.Point(15, 150);
            this.btnTestAccess.Margin = new System.Windows.Forms.Padding(2);
            this.btnTestAccess.Name = "btnTestAccess";
            this.btnTestAccess.Size = new System.Drawing.Size(112, 24);
            this.btnTestAccess.TabIndex = 8;
            this.btnTestAccess.Text = "Тест доступа";
            this.btnTestAccess.UseVisualStyleBackColor = true;
            this.btnTestAccess.Click += new System.EventHandler(this.btnTestAccess_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(15, 178);
            this.btnClear.Margin = new System.Windows.Forms.Padding(2);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(112, 24);
            this.btnClear.TabIndex = 9;
            this.btnClear.Text = "Очистить";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // lblStaticInfo
            // 
            this.lblStaticInfo.AutoSize = true;
            this.lblStaticInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblStaticInfo.Location = new System.Drawing.Point(15, 228);
            this.lblStaticInfo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblStaticInfo.Name = "lblStaticInfo";
            this.lblStaticInfo.Size = new System.Drawing.Size(107, 13);
            this.lblStaticInfo.TabIndex = 10;
            this.lblStaticInfo.Text = "Статическая info";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(15, 20);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(21, 13);
            this.label1.TabIndex = 11;
            this.label1.Text = "ID:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(15, 45);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(37, 13);
            this.label2.TabIndex = 12;
            this.label2.Text = "ФИО:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(15, 93);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(65, 13);
            this.label4.TabIndex = 14;
            this.label4.Text = "Дата рожд:";
            // 
            // dtpBirthDate
            // 
            this.dtpBirthDate.Location = new System.Drawing.Point(90, 89);
            this.dtpBirthDate.Margin = new System.Windows.Forms.Padding(2);
            this.dtpBirthDate.Name = "dtpBirthDate";
            this.dtpBirthDate.Size = new System.Drawing.Size(151, 20);
            this.dtpBirthDate.TabIndex = 3;
            // 
            // txtContact
            // 
            this.txtContact.Location = new System.Drawing.Point(90, 65);
            this.txtContact.Margin = new System.Windows.Forms.Padding(2);
            this.txtContact.Name = "txtContact";
            this.txtContact.Size = new System.Drawing.Size(151, 20);
            this.txtContact.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(15, 69);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(51, 13);
            this.label3.TabIndex = 13;
            this.label3.Text = "Контакт:";
            // 
            // ClassTest
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(586, 287);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblStaticInfo);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnTestAccess);
            this.Controls.Add(this.btnTestAll);
            this.Controls.Add(this.btnTestParams);
            this.Controls.Add(this.btnTestDefault);
            this.Controls.Add(this.txtOutput);
            this.Controls.Add(this.dtpBirthDate);
            this.Controls.Add(this.txtContact);
            this.Controls.Add(this.numericId);
            this.Controls.Add(this.txtName);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "ClassTest";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Тестирование класса Employee";
            this.Load += new System.EventHandler(this.FormClassTest_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numericId)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dtpBirthDate;
        private System.Windows.Forms.TextBox txtContact;
        private System.Windows.Forms.Label label3;
    }
}