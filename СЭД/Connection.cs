using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Configuration;

namespace СЭД
{
    public partial class Connection : Form
    {
        // Поле для строки подключения
        private string connectionString;
        // Поле для соединения с БД
        private SqlConnection connection;

        public Connection()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Получаем строку подключения из App.config по имени "СЭД"
            connectionString = ConfigurationManager.ConnectionStrings["СЭД"].ConnectionString;
        }

        // Кнопка 1 — открыть соединение
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // Если соединение еще не создано - создаем его
                if (connection == null)
                {
                    connection = new SqlConnection(connectionString);
                }

                if (connection.State == ConnectionState.Closed)
                {
                    connection.Open();
                    textboxStatus.Text = "Соединение открыто!";
                }
                else
                {
                    textboxStatus.Text = "Соединение уже открыто.";
                }
            }
            catch (Exception ex)
            {
                textboxStatus.Text = "Ошибка: " + ex.Message;
            }
        }

        // Кнопка 2 — закрыть соединение
        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                // Проверяем, что соединение вообще было создано
                if (connection != null && connection.State == ConnectionState.Open)
                {
                    connection.Close();
                    textboxStatus.Text = "Соединение закрыто!";
                }
                else if (connection == null)
                {
                    textboxStatus.Text = "Соединение не было создано.";
                }
                else
                {
                    textboxStatus.Text = "Соединение уже закрыто.";
                }
            }
            catch (Exception ex)
            {
                textboxStatus.Text = "Ошибка: " + ex.Message;
            }
        }
    }
}