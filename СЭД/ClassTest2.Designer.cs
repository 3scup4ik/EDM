namespace СЭД
{
    partial class ClassTest2
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.GroupBox groupBoxInput;
        private System.Windows.Forms.NumericUpDown numericNewId;
        private System.Windows.Forms.TextBox textBoxNewName;
        private System.Windows.Forms.TextBox textBoxNewContact;
        private System.Windows.Forms.DateTimePicker dateTimePickerNewBirth;
        private System.Windows.Forms.Button btnAddUser;
        private System.Windows.Forms.GroupBox groupBoxList;
        private System.Windows.Forms.ListBox listBoxUsers;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.GroupBox groupBoxDetails;
        private System.Windows.Forms.TextBox textBoxId;
        private System.Windows.Forms.TextBox textBoxName;
        private System.Windows.Forms.TextBox textBoxContact;
        private System.Windows.Forms.DateTimePicker dateTimePickerBirth;
        private System.Windows.Forms.GroupBox groupBoxMethods;
        private System.Windows.Forms.TextBox textBoxTest;
        private System.Windows.Forms.RichTextBox richTextBoxOutput;
        private System.Windows.Forms.PictureBox pictureBoxFoto;
        private System.Windows.Forms.Button btnLoadFoto;
        private System.Windows.Forms.Button btnTestMethods;
        private System.Windows.Forms.Button btnShowOnForm;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.OpenFileDialog openFileDialog;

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
            this.groupBoxInput = new System.Windows.Forms.GroupBox();
            this.numericNewId = new System.Windows.Forms.NumericUpDown();
            this.textBoxNewName = new System.Windows.Forms.TextBox();
            this.textBoxNewContact = new System.Windows.Forms.TextBox();
            this.dateTimePickerNewBirth = new System.Windows.Forms.DateTimePicker();
            this.btnAddUser = new System.Windows.Forms.Button();
            this.groupBoxList = new System.Windows.Forms.GroupBox();
            this.listBoxUsers = new System.Windows.Forms.ListBox();
            this.btnDelete = new System.Windows.Forms.Button();
            this.groupBoxDetails = new System.Windows.Forms.GroupBox();
            this.textBoxId = new System.Windows.Forms.TextBox();
            this.textBoxName = new System.Windows.Forms.TextBox();
            this.textBoxContact = new System.Windows.Forms.TextBox();
            this.dateTimePickerBirth = new System.Windows.Forms.DateTimePicker();
            this.groupBoxMethods = new System.Windows.Forms.GroupBox();
            this.textBoxTest = new System.Windows.Forms.TextBox();
            this.richTextBoxOutput = new System.Windows.Forms.RichTextBox();
            this.pictureBoxFoto = new System.Windows.Forms.PictureBox();
            this.btnLoadFoto = new System.Windows.Forms.Button();
            this.btnTestMethods = new System.Windows.Forms.Button();
            this.btnShowOnForm = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.openFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBoxInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericNewId)).BeginInit();
            this.groupBoxList.SuspendLayout();
            this.groupBoxDetails.SuspendLayout();
            this.groupBoxMethods.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxFoto)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBoxInput
            // 
            this.groupBoxInput.Controls.Add(this.label4);
            this.groupBoxInput.Controls.Add(this.label3);
            this.groupBoxInput.Controls.Add(this.label2);
            this.groupBoxInput.Controls.Add(this.label1);
            this.groupBoxInput.Controls.Add(this.numericNewId);
            this.groupBoxInput.Controls.Add(this.textBoxNewName);
            this.groupBoxInput.Controls.Add(this.textBoxNewContact);
            this.groupBoxInput.Controls.Add(this.dateTimePickerNewBirth);
            this.groupBoxInput.Controls.Add(this.btnAddUser);
            this.groupBoxInput.Location = new System.Drawing.Point(12, 12);
            this.groupBoxInput.Name = "groupBoxInput";
            this.groupBoxInput.Size = new System.Drawing.Size(300, 187);
            this.groupBoxInput.TabIndex = 0;
            this.groupBoxInput.TabStop = false;
            this.groupBoxInput.Text = "Ввод новых данных";
            // 
            // numericNewId
            // 
            this.numericNewId.Location = new System.Drawing.Point(10, 51);
            this.numericNewId.Maximum = new decimal(new int[] {
            999999,
            0,
            0,
            0});
            this.numericNewId.Minimum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numericNewId.Name = "numericNewId";
            this.numericNewId.Size = new System.Drawing.Size(120, 20);
            this.numericNewId.TabIndex = 0;
            this.numericNewId.Value = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            // 
            // textBoxNewName
            // 
            this.textBoxNewName.Location = new System.Drawing.Point(10, 99);
            this.textBoxNewName.Name = "textBoxNewName";
            this.textBoxNewName.Size = new System.Drawing.Size(200, 20);
            this.textBoxNewName.TabIndex = 1;
            // 
            // textBoxNewContact
            // 
            this.textBoxNewContact.Location = new System.Drawing.Point(10, 146);
            this.textBoxNewContact.Name = "textBoxNewContact";
            this.textBoxNewContact.Size = new System.Drawing.Size(200, 20);
            this.textBoxNewContact.TabIndex = 2;
            // 
            // dateTimePickerNewBirth
            // 
            this.dateTimePickerNewBirth.Location = new System.Drawing.Point(140, 52);
            this.dateTimePickerNewBirth.Name = "dateTimePickerNewBirth";
            this.dateTimePickerNewBirth.Size = new System.Drawing.Size(150, 20);
            this.dateTimePickerNewBirth.TabIndex = 3;
            // 
            // btnAddUser
            // 
            this.btnAddUser.Location = new System.Drawing.Point(220, 83);
            this.btnAddUser.Name = "btnAddUser";
            this.btnAddUser.Size = new System.Drawing.Size(70, 50);
            this.btnAddUser.TabIndex = 4;
            this.btnAddUser.Text = "Добавить";
            this.btnAddUser.UseVisualStyleBackColor = true;
            this.btnAddUser.Click += new System.EventHandler(this.btnAddUser_Click);
            // 
            // groupBoxList
            // 
            this.groupBoxList.Controls.Add(this.listBoxUsers);
            this.groupBoxList.Controls.Add(this.btnDelete);
            this.groupBoxList.Location = new System.Drawing.Point(12, 205);
            this.groupBoxList.Name = "groupBoxList";
            this.groupBoxList.Size = new System.Drawing.Size(300, 200);
            this.groupBoxList.TabIndex = 1;
            this.groupBoxList.TabStop = false;
            this.groupBoxList.Text = "Список пользователей";
            this.groupBoxList.Enter += new System.EventHandler(this.groupBoxList_Enter);
            // 
            // listBoxUsers
            // 
            this.listBoxUsers.FormattingEnabled = true;
            this.listBoxUsers.Location = new System.Drawing.Point(10, 20);
            this.listBoxUsers.Name = "listBoxUsers";
            this.listBoxUsers.Size = new System.Drawing.Size(280, 134);
            this.listBoxUsers.TabIndex = 0;
            this.listBoxUsers.SelectedIndexChanged += new System.EventHandler(this.listBoxUsers_SelectedIndexChanged);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(10, 160);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(280, 30);
            this.btnDelete.TabIndex = 1;
            this.btnDelete.Text = "Удалить выбранного";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // groupBoxDetails
            // 
            this.groupBoxDetails.Controls.Add(this.textBoxId);
            this.groupBoxDetails.Controls.Add(this.textBoxName);
            this.groupBoxDetails.Controls.Add(this.textBoxContact);
            this.groupBoxDetails.Controls.Add(this.dateTimePickerBirth);
            this.groupBoxDetails.Location = new System.Drawing.Point(320, 12);
            this.groupBoxDetails.Name = "groupBoxDetails";
            this.groupBoxDetails.Size = new System.Drawing.Size(300, 150);
            this.groupBoxDetails.TabIndex = 2;
            this.groupBoxDetails.TabStop = false;
            this.groupBoxDetails.Text = "Детали (привязанные данные)";
            // 
            // textBoxId
            // 
            this.textBoxId.Location = new System.Drawing.Point(10, 25);
            this.textBoxId.Name = "textBoxId";
            this.textBoxId.ReadOnly = true;
            this.textBoxId.Size = new System.Drawing.Size(280, 20);
            this.textBoxId.TabIndex = 0;
            // 
            // textBoxName
            // 
            this.textBoxName.Location = new System.Drawing.Point(10, 55);
            this.textBoxName.Name = "textBoxName";
            this.textBoxName.ReadOnly = true;
            this.textBoxName.Size = new System.Drawing.Size(280, 20);
            this.textBoxName.TabIndex = 1;
            // 
            // textBoxContact
            // 
            this.textBoxContact.Location = new System.Drawing.Point(10, 85);
            this.textBoxContact.Name = "textBoxContact";
            this.textBoxContact.ReadOnly = true;
            this.textBoxContact.Size = new System.Drawing.Size(280, 20);
            this.textBoxContact.TabIndex = 2;
            // 
            // dateTimePickerBirth
            // 
            this.dateTimePickerBirth.Location = new System.Drawing.Point(10, 115);
            this.dateTimePickerBirth.Name = "dateTimePickerBirth";
            this.dateTimePickerBirth.Size = new System.Drawing.Size(280, 20);
            this.dateTimePickerBirth.TabIndex = 3;
            // 
            // groupBoxMethods
            // 
            this.groupBoxMethods.Controls.Add(this.textBoxTest);
            this.groupBoxMethods.Controls.Add(this.richTextBoxOutput);
            this.groupBoxMethods.Controls.Add(this.pictureBoxFoto);
            this.groupBoxMethods.Controls.Add(this.btnLoadFoto);
            this.groupBoxMethods.Controls.Add(this.btnTestMethods);
            this.groupBoxMethods.Controls.Add(this.btnShowOnForm);
            this.groupBoxMethods.Controls.Add(this.btnClear);
            this.groupBoxMethods.Location = new System.Drawing.Point(320, 170);
            this.groupBoxMethods.Name = "groupBoxMethods";
            this.groupBoxMethods.Size = new System.Drawing.Size(450, 350);
            this.groupBoxMethods.TabIndex = 3;
            this.groupBoxMethods.TabStop = false;
            this.groupBoxMethods.Text = "Тестирование методов";
            // 
            // textBoxTest
            // 
            this.textBoxTest.Location = new System.Drawing.Point(10, 25);
            this.textBoxTest.Multiline = true;
            this.textBoxTest.Name = "textBoxTest";
            this.textBoxTest.ReadOnly = true;
            this.textBoxTest.Size = new System.Drawing.Size(430, 60);
            this.textBoxTest.TabIndex = 0;
            // 
            // richTextBoxOutput
            // 
            this.richTextBoxOutput.Location = new System.Drawing.Point(10, 95);
            this.richTextBoxOutput.Name = "richTextBoxOutput";
            this.richTextBoxOutput.Size = new System.Drawing.Size(430, 100);
            this.richTextBoxOutput.TabIndex = 1;
            this.richTextBoxOutput.Text = "";
            // 
            // pictureBoxFoto
            // 
            this.pictureBoxFoto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBoxFoto.Location = new System.Drawing.Point(10, 205);
            this.pictureBoxFoto.Name = "pictureBoxFoto";
            this.pictureBoxFoto.Size = new System.Drawing.Size(200, 120);
            this.pictureBoxFoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxFoto.TabIndex = 2;
            this.pictureBoxFoto.TabStop = false;
            // 
            // btnLoadFoto
            // 
            this.btnLoadFoto.Location = new System.Drawing.Point(220, 205);
            this.btnLoadFoto.Name = "btnLoadFoto";
            this.btnLoadFoto.Size = new System.Drawing.Size(100, 30);
            this.btnLoadFoto.TabIndex = 3;
            this.btnLoadFoto.Text = "Загрузить фото";
            this.btnLoadFoto.UseVisualStyleBackColor = true;
            this.btnLoadFoto.Click += new System.EventHandler(this.btnLoadFoto_Click);
            // 
            // btnTestMethods
            // 
            this.btnTestMethods.Location = new System.Drawing.Point(220, 245);
            this.btnTestMethods.Name = "btnTestMethods";
            this.btnTestMethods.Size = new System.Drawing.Size(100, 30);
            this.btnTestMethods.TabIndex = 4;
            this.btnTestMethods.Text = "Тест методов";
            this.btnTestMethods.UseVisualStyleBackColor = true;
            this.btnTestMethods.Click += new System.EventHandler(this.btnTestMethods_Click);
            // 
            // btnShowOnForm
            // 
            this.btnShowOnForm.Location = new System.Drawing.Point(220, 285);
            this.btnShowOnForm.Name = "btnShowOnForm";
            this.btnShowOnForm.Size = new System.Drawing.Size(100, 40);
            this.btnShowOnForm.TabIndex = 5;
            this.btnShowOnForm.Text = "Показать на форме";
            this.btnShowOnForm.UseVisualStyleBackColor = true;
            this.btnShowOnForm.Click += new System.EventHandler(this.btnShowOnForm_Click);
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(330, 205);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(110, 120);
            this.btnClear.TabIndex = 6;
            this.btnClear.Text = "Очистить всё";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // openFileDialog
            // 
            this.openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 83);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(34, 13);
            this.label1.TabIndex = 5;
            this.label1.Text = "ФИО";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(10, 130);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(37, 13);
            this.label2.TabIndex = 6;
            this.label2.Text = "Почта";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(10, 25);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(15, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "id";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(140, 25);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(86, 13);
            this.label4.TabIndex = 8;
            this.label4.Text = "Дата рождения";
            // 
            // ClassTest2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 561);
            this.Controls.Add(this.groupBoxMethods);
            this.Controls.Add(this.groupBoxDetails);
            this.Controls.Add(this.groupBoxList);
            this.Controls.Add(this.groupBoxInput);
            this.Name = "ClassTest2";
            this.Text = "Тестирование класса Users - Лаба 8";
            this.Load += new System.EventHandler(this.FormUsersTest_Load);
            this.groupBoxInput.ResumeLayout(false);
            this.groupBoxInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericNewId)).EndInit();
            this.groupBoxList.ResumeLayout(false);
            this.groupBoxDetails.ResumeLayout(false);
            this.groupBoxDetails.PerformLayout();
            this.groupBoxMethods.ResumeLayout(false);
            this.groupBoxMethods.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxFoto)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
    }
}