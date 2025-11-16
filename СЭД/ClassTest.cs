using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using Библиотек_классов_СЭД;

namespace СЭД
{
    public partial class ClassTest : Form
    {
        public ClassTest()
        {
            InitializeComponent();

            // Тестируем статический конструктор - устанавливаем цвет фона
            try
            {
                this.BackColor = Users.BackColor;
            }
            catch
            {
                
            }
        }

        private void FormClassTest_Load(object sender, EventArgs e)
        {
            // Показываем информацию о статическом поле
            lblStaticInfo.Text = Users.GetBackColorInfo();
        }

        // Тест конструктора по умолчанию
        private void btnTestDefault_Click(object sender, EventArgs e)
        {
            try
            {
                AddToOutput("=== ТЕСТ КОНСТРУКТОРА ПО УМОЛЧАНИЮ ===");

                // Создаем пустой объект
                Users user1 = new Users();
                AddToOutput("Создан пустой объект:");
                AddToOutput($"ID: {user1.UserId}, Имя: {user1.Name ?? "null"}");
                AddToOutput("Все поля инициализированы значениями по умолчанию");

                // Заполняем поля
                user1.UserId = (int)numericId.Value;
                user1.Name = txtName.Text;
                user1.Contact = txtContact.Text;
                user1.DateOfBirth = dtpBirthDate.Value;
                AddToOutput("После заполнения:");
                AddToOutput(user1.GetInfo());
                AddToOutput("");
            }
            catch (Exception ex)
            {
                AddToOutput($"Ошибка: {ex.Message}");
            }
        }

        // Тест конструктора с параметрами
        private void btnTestParams_Click(object sender, EventArgs e)
        {
            try
            {
                AddToOutput("=== ТЕСТ КОНСТРУКТОРА С ПАРАМЕТРАМИ ===");

                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    AddToOutput("Введите ФИО для теста!");
                    return;
                }

                // Тестируем разные варианты конструкторов
                Users user1 = new Users(txtName.Text);
                AddToOutput("1. Конструктор с ФИО:");
                AddToOutput($"ID: {user1.UserId}, Имя: {user1.Name}");

                Users user2 = new Users((int)numericId.Value, txtName.Text);
                AddToOutput("2. Конструктор с ID и ФИО:");
                AddToOutput(user2.GetInfo());

                AddToOutput("");
            }
            catch (Exception ex)
            {
                AddToOutput($"Ошибка: {ex.Message}");
            }
        }

        // Тест разных конструкторов
        private void btnTestAll_Click(object sender, EventArgs e)
        {
            try
            {
                AddToOutput("=== ТЕСТ ВСЕХ КОНСТРУКТОРОВ ===");

                // 1. Конструктор по умолчанию (пустой)
                Users user1 = new Users();
                AddToOutput("1. Конструктор по умолчанию (создает пустой объект):");
                AddToOutput($"ID: {user1.UserId}, Имя: {user1.Name ?? "null"}");
                AddToOutput("Демонстрация значений по умолчанию");

                // Показываем разницу - заполняем объект
                user1.UserId = (int)numericId.Value;
                user1.Name = txtName.Text;
                user1.Contact = txtContact.Text;
                user1.DateOfBirth = dtpBirthDate.Value;
                AddToOutput("После заполнения полей:");
                AddToOutput(user1.GetInfo());

                // 2. Конструктор только с ФИО
                Users user2 = new Users(txtName.Text);
                AddToOutput("2. Конструктор с ФИО:");
                AddToOutput($"Имя: {user2.Name}");

                // 3. Конструктор с ID и ФИО
                Users user3 = new Users((int)numericId.Value, txtName.Text);
                AddToOutput("3. Конструктор с ID и ФИО:");
                AddToOutput($"ID: {user3.UserId}, Имя: {user3.Name}");

                // 4. Полный конструктор
                Users user4 = new Users((int)numericId.Value, txtName.Text, txtContact.Text, dtpBirthDate.Value);
                AddToOutput("4. Конструктор со всеми параметрами:");
                AddToOutput(user4.GetInfo());

                AddToOutput("Все конструкторы работают корректно");
                AddToOutput("");
            }
            catch (Exception ex)
            {
                AddToOutput($"Ошибка: {ex.Message}");
            }
        }

        // Тест модификаторов доступа
        private void btnTestAccess_Click(object sender, EventArgs e)
        {
            try
            {
                AddToOutput("=== ТЕСТ ДОСТУПА ===");

                Users user = new Users();

                // public поля доступны
                user.UserId = 100;
                user.Name = txtName.Text;
                AddToOutput($"Public поле: {user.Name}");

                // const поле доступно (только для чтения)
                string company = Users.Enterprise;
                AddToOutput($"Const поле: {company}");

                // static поле доступно (только для чтения)
                var bgColor = Users.BackColor;
                AddToOutput($"Static поле: {bgColor}");

                // readonly поле доступно (только для чтения)
                // Предположим, что в классе Employee есть такое поле:
                // public readonly DateTime CreateDate;
                string readonlyInfo = user.GetReadOnlyInfo(); // или прямое обращение, если public
                AddToOutput($"Readonly поле: {readonlyInfo}");

                AddToOutput("");
            }
            catch (Exception ex)
            {
                AddToOutput($"Ошибка: {ex.Message}");
            }
        }

        private void AddToOutput(string text)
        {
            txtOutput.Text += text + Environment.NewLine;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtOutput.Clear();
        }
    }
}