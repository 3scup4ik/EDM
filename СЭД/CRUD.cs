using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Configuration;

namespace СЭД
{
    public partial class CRUD : Form
    {
        private string connectionString = ConfigurationManager.ConnectionStrings["СЭД"].ConnectionString;

        public CRUD()
        {
            InitializeComponent();
        }

        private int GetNextId()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT ISNULL(MAX(id), 0) + 1 FROM [dbo].[user]";
                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        // ==================== КОД ДЛЯ ПОКАЗА ДАННЫХ ====================
        private void btnShow_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT * FROM [dbo].[user]"; 
                    SqlCommand cmd = new SqlCommand(query, conn);

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader(); // ExecuteReader для чтения данных

                    DataTable table = new DataTable();
                    table.Load(reader);
                    dataGridView1.DataSource = table; // Заполняем DataGridView данными

                    MessageBox.Show("Данные успешно загружены!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке данных: " + ex.Message);
            }
        }

        // ==================== КОД ДЛЯ ДОБАВЛЕНИЯ ====================
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {

                    string query = @"INSERT INTO [dbo].[user] (id, [user], FIO, datebirth, contact, depid, roleid) 
                 VALUES (@id, @user, @fio, @date, @contact, @depid, @roleid)";

                    SqlCommand cmd = new SqlCommand(query, conn);

                    // Добавляем параметры
                    cmd.Parameters.AddWithValue("@id", GetNextId()); 
                    cmd.Parameters.AddWithValue("@user", txtUser.Text);
                    cmd.Parameters.AddWithValue("@fio", txtFIO.Text);
                    cmd.Parameters.AddWithValue("@date", dateTimePicker1.Value);
                    cmd.Parameters.AddWithValue("@contact", txtContact.Text);
                    cmd.Parameters.AddWithValue("@depid", numericDepId.Value);
                    cmd.Parameters.AddWithValue("@roleid", numericRolled.Value);
                   

                    conn.Open();
                    int result = cmd.ExecuteNonQuery();

                    if (result > 0)
                    {
                        MessageBox.Show($"Добавлен {result} пользователь!");
                        // Очищаем поля после добавления
                        txtUser.Clear();
                        txtFIO.Clear();
                        txtContact.Clear();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при добавлении: " + ex.Message);
            }
        }

        // ==================== КОД ДЛЯ ПОДСЧЕТА ====================
        private void btnCount_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT COUNT(*) FROM [dbo].[user]"; 
                    SqlCommand cmd = new SqlCommand(query, conn);

                    conn.Open();
                    int count = (int)cmd.ExecuteScalar(); // ExecuteScalar для получения одного значения

                    MessageBox.Show($"Всего работников в базе: {count}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при подсчете: " + ex.Message);
            }
        }

        // Метод для изменения выбранной в таблице записи
        // Метод для изменения выбранной в таблице записи
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        string query = @"INSERT INTO [dbo].[user] ([user], FIO, datebirth, contact, depid, roleid) 
                 VALUES (@user, @fio, @date, @contact, @depid, @roleid)";

                        SqlCommand cmd = new SqlCommand(query, conn);

                        // Берем ID из выделенной строки в таблице
                        int selectedId = (int)dataGridView1.CurrentRow.Cells["id"].Value;

                        cmd.Parameters.AddWithValue("@id", selectedId);
                        cmd.Parameters.AddWithValue("@user", txtUser.Text);
                        cmd.Parameters.AddWithValue("@fio", txtFIO.Text);
                        cmd.Parameters.AddWithValue("@date", dateTimePicker1.Value);
                        cmd.Parameters.AddWithValue("@contact", txtContact.Text);
                        cmd.Parameters.AddWithValue("@depid", numericDepId.Value);
                        cmd.Parameters.AddWithValue("@roleid", numericRolled.Value);

                        conn.Open();
                        int result = cmd.ExecuteNonQuery();

                        if (result > 0)
                        {
                            MessageBox.Show("Запись обновлена!");
                            btnShow_Click(null, null); // Обновляем таблицу
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при обновлении: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Выберите запись для изменения!");
            }
        }

        // ==================== КОД ДЛЯ УДАЛЕНИЯ ====================
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "DELETE FROM [dbo].[user] WHERE id = @id"; 
                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@id", numericEmployeeId.Value);

                    conn.Open();
                    int result = cmd.ExecuteNonQuery(); // ExecuteNonQuery для удаления

                    if (result > 0)
                        MessageBox.Show($"Удален {result} работник!");
                    else
                        MessageBox.Show("Работник с таким ID не найден!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при удалении: " + ex.Message);
            }
        }

        private void CRUD_Load(object sender, EventArgs e)
        {

        }
    }
}