using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Библиотек_классов_СЭД;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace СЭД
{
    public partial class ClassTest2 : Form
    {
        private List<Users> usersList = new List<Users>();
        private BindingSource bindingSource = new BindingSource();

        public ClassTest2()
        {
            InitializeComponent();
            this.BackColor = Users.BackColor; // Используем статическое поле из класса
        }

        private void FormUsersTest_Load(object sender, EventArgs e)
        {
            // Настройка привязки данных
            bindingSource.DataSource = usersList;
            listBoxUsers.DataSource = bindingSource;
            listBoxUsers.DisplayMember = "Name";

            // Привязка к текстовым полям (двусторонняя)
            textBoxId.DataBindings.Add("Text", bindingSource, "UserId", true, DataSourceUpdateMode.OnPropertyChanged);
            textBoxName.DataBindings.Add("Text", bindingSource, "Name", true, DataSourceUpdateMode.OnPropertyChanged);
            textBoxContact.DataBindings.Add("Text", bindingSource, "Contact", true, DataSourceUpdateMode.OnPropertyChanged);
            dateTimePickerBirth.DataBindings.Add("Value", bindingSource, "DateOfBirth", true, DataSourceUpdateMode.OnPropertyChanged);

            // Заполнение тестовыми данными
            usersList.Add(new Users(123456, "иванов а.а.", "ivanov@mail.ru", new DateTime(1985, 5, 15))); // Проверка строчной буквы
            usersList.Add(new Users(654321, "Петров П.П.", "petrov@mail.ru", new DateTime(1990, 8, 20)));

            bindingSource.ResetBindings(false);
        }

        // ДОБАВЛЕНИЕ ПОЛЬЗОВАТЕЛЯ
        private void btnAddUser_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(textBoxNewName.Text))
                {
                    MessageBox.Show("Введите ФИО пользователя");
                    return;
                }

                int id = (int)numericNewId.Value;
                string name = textBoxNewName.Text;
                string contact = textBoxNewContact.Text;
                DateTime birthDate = dateTimePickerNewBirth.Value;

                Users newUser = new Users(id, name, contact, birthDate);
                usersList.Add(newUser);

                bindingSource.ResetBindings(false);

                textBoxNewName.Clear();
                textBoxNewContact.Clear();

                MessageBox.Show("Пользователь добавлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ЗАГРУЗКА ФОТО
        private void btnLoadFoto_Click(object sender, EventArgs e)
        {
            if (listBoxUsers.SelectedItem == null)
            {
                MessageBox.Show("Выберите пользователя из списка", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    Users selectedUser = (Users)listBoxUsers.SelectedItem;
                    selectedUser.SetFoto(openFileDialog.FileName);

                    // Отображаем фото
                    Image foto = selectedUser.GetFoto();
                    if (foto != null)
                    {
                        pictureBoxFoto.Image = foto;
                        MessageBox.Show("Фото загружено!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки фото: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ТЕСТИРОВАНИЕ МЕТОДОВ
        private void btnTestMethods_Click(object sender, EventArgs e)
        {
            if (listBoxUsers.SelectedItem == null)
            {
                MessageBox.Show("Выберите пользователя из списка", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Users user = (Users)listBoxUsers.SelectedItem;

            // Тест разных методов
            textBoxTest.Text = user.GetInfo(true); // Подробная информация

            // Добавляем в RichTextBox
            richTextBoxOutput.AppendText($"=== Тест методов для {user.Name} ===" + Environment.NewLine);
            richTextBoxOutput.AppendText($"GetInfo(): {user.GetInfo()}" + Environment.NewLine);
            richTextBoxOutput.AppendText($"GetInfo(true): {user.GetInfo(true)}" + Environment.NewLine);
            richTextBoxOutput.AppendText($"GetReadOnlyInfo(): {user.GetReadOnlyInfo()}" + Environment.NewLine);
            richTextBoxOutput.AppendText(Environment.NewLine);

            // Показ информации в MessageBox
            MessageBox.Show(user.GetInfo(true), "Подробная информация о пользователе");
        }

        // ОЧИСТКА
        private void btnClear_Click(object sender, EventArgs e)
        {
            richTextBoxOutput.Clear();
            textBoxTest.Clear();
            pictureBoxFoto.Image = null;
        }

        // УДАЛЕНИЕ ПОЛЬЗОВАТЕЛЯ
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (listBoxUsers.SelectedItem != null)
            {
                var result = MessageBox.Show("Удалить выбранного пользователя?", "Подтверждение",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    usersList.Remove((Users)listBoxUsers.SelectedItem);
                    bindingSource.ResetBindings(false);
                    pictureBoxFoto.Image = null; // Очищаем фото
                }
            }
        }

        // ПОКАЗ ФОТО НА ФОРМЕ
        private void btnShowOnForm_Click(object sender, EventArgs e)
        {
            if (listBoxUsers.SelectedItem == null)
            {
                MessageBox.Show("Выберите пользователя из списка", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Users user = (Users)listBoxUsers.SelectedItem;
            Image foto = user.GetFoto();

            if (foto != null)
            {
                // Создаем временную форму для показа фото
                Form fotoForm = new Form();
                fotoForm.Text = $"Фото: {user.Name}";
                fotoForm.Size = new Size(400, 400);
                fotoForm.StartPosition = FormStartPosition.CenterScreen;

                PictureBox pb = new PictureBox();
                pb.Dock = DockStyle.Fill;
                pb.SizeMode = PictureBoxSizeMode.Zoom;
                pb.Image = foto;

                fotoForm.Controls.Add(pb);
                fotoForm.Show();
            }
            else
            {
                MessageBox.Show("Фото не загружено для этого пользователя", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ОБНОВЛЕНИЕ ФОТО ПРИ ВЫБОРЕ ПОЛЬЗОВАТЕЛЯ
        private void listBoxUsers_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxUsers.SelectedItem != null)
            {
                Users user = (Users)listBoxUsers.SelectedItem;
                Image foto = user.GetFoto();
                pictureBoxFoto.Image = foto;
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void groupBoxList_Enter(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
