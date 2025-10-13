using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace СЭД
{
    public partial class Disconnected : Form
    {
        private SqlDataAdapter dataAdapter;
        private DataSet dataSet = new DataSet();
        private string connectionString = ConfigurationManager.ConnectionStrings["СЭД"].ConnectionString;

        // Формы-справочники
        private DepartmentLookup depForm = new DepartmentLookup();
        private RoleLookup roleForm = new RoleLookup();

        public Disconnected()
        {
            InitializeComponent();
        }

        private int lastUsedId = 0;

        private int GetNextId()
        {
            // Первый вызов - получаем максимальный ID из БД
            if (lastUsedId == 0)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        SqlCommand cmd = new SqlCommand("SELECT ISNULL(MAX(id), 0) FROM [user]", conn);
                        lastUsedId = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
                catch
                {
                    lastUsedId = 0;
                }
            }

            // Увеличиваем на 1 для каждого нового вызова
            lastUsedId++;
            return lastUsedId;
        }

        // Загрузка данных при открытии формы
        private void CRUD_Load(object sender, EventArgs e)
        {
            try
            {
                // Создаем DataAdapter и автоматически генерируем команды
                dataAdapter = new SqlDataAdapter("SELECT * FROM [dbo].[user]", connectionString);
                SqlCommandBuilder commandBuilder = new SqlCommandBuilder(dataAdapter);

                // Загружаем данные в DataSet
                dataAdapter.Fill(dataSet, "[dbo].[user]");

                // Привязываем DataSet к DataGridView
                dataGridView1.DataSource = dataSet.Tables["[dbo].[user]"];

                MessageBox.Show("Данные загружены в локальное хранилище!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message);
            }
        }

        // ДОБАВИТЬ запись (работает с локальным DataSet)
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                // Создаем новую строку
                DataRow newRow = dataSet.Tables["[dbo].[user]"].NewRow();

                // Заполняем поля из интерфейса
                newRow["id"] = GetNextId();
                newRow["user"] = txtUser.Text;
                newRow["FIO"] = txtFIO.Text;
                newRow["datebirth"] = dateTimePicker1.Value;
                newRow["contact"] = txtContact.Text;
                newRow["depid"] = numericDepId.Value;
                newRow["roleid"] = numericRolled.Value;

                // Добавляем строку в локальную таблицу
                dataSet.Tables["[dbo].[user]"].Rows.Add(newRow);

                MessageBox.Show("Запись добавлена в локальное хранилище!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления: " + ex.Message);
            }
        }

        // УДАЛИТЬ запись (помечаем на удаление в DataSet)
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Проверка инициализации
                if (dataSet == null)
                {
                    MessageBox.Show("DataSet не инициализирован!");
                    return;
                }

                if (dataSet.Tables["[dbo].[user]"] == null)
                {
                    MessageBox.Show("Таблица 'user' не найдена!");
                    return;
                }

                if (numericEmployeeId == null)
                {
                    MessageBox.Show("Поле для ввода ID не инициализировано!");
                    return;
                }

                // 2. Получаем ID для удаления
                int idToDelete = (int)numericEmployeeId.Value;

                if (idToDelete <= 0)
                {
                    MessageBox.Show("Введите корректный ID!");
                    return;
                }

                // 3. Ищем строки для удаления (безопасный способ)
                List<DataRow> rowsToDelete = new List<DataRow>();

                foreach (DataRow row in dataSet.Tables["[dbo].[user]"].Rows)
                {
                    // Пропускаем удаленные строки и строки без ID
                    if (row.RowState == DataRowState.Deleted || row.IsNull("id"))
                        continue;

                    // Проверяем ID
                    if (Convert.ToInt32(row["id"]) == idToDelete)
                    {
                        rowsToDelete.Add(row);
                    }
                }

                // 4. Удаляем найденные строки
                if (rowsToDelete.Count > 0)
                {
                    foreach (DataRow row in rowsToDelete)
                    {
                        row.Delete();
                    }
                    MessageBox.Show($"Найдено и удалено {rowsToDelete.Count} записей с ID {idToDelete}");
                }
                else
                {
                    MessageBox.Show($"Записи с ID {idToDelete} не найдены!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления: " + ex.Message);
            }
        }

        // СОХРАНИТЬ все изменения в БД
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // Отправляем ВСЕ изменения одной командой
                int affectedRows = dataAdapter.Update(dataSet, "[dbo].[user]");
                MessageBox.Show($"Сохранено изменений: {affectedRows}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения: " + ex.Message);
            }
        }

        // ОТМЕНИТЬ все изменения
        private void btnCancel_Click(object sender, EventArgs e)
        {
            // Отменяем ВСЕ несохраненные изменения
            dataSet.RejectChanges();
            dataGridView1.Refresh();
            MessageBox.Show("Все изменения отменены!");
        }

        // ВЕРНУТЬ исходное значение для выбранной ячейки
        private void btnRevert_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentCell != null)
            {
                int rowIndex = dataGridView1.CurrentCell.RowIndex;
                int columnIndex = dataGridView1.CurrentCell.ColumnIndex;
                string columnName = dataGridView1.Columns[columnIndex].Name;

                // Возвращаем оригинальное значение
                dataSet.Tables["[dbo].[user]"].Rows[rowIndex][columnName] =
                    dataSet.Tables["[dbo].[user]"].Rows[rowIndex][columnName, DataRowVersion.Original];

                dataGridView1.Refresh();
                MessageBox.Show("Значение восстановлено!");
            }
        }

        // ОБНОВИТЬ запись (если нужно редактировать существующую)
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int rowIndex = dataGridView1.CurrentRow.Index;

                // Обновляем значения в выбранной строке
                dataSet.Tables["[dbo].[user]"].Rows[rowIndex]["user"] = GetNextId();
                dataSet.Tables["[dbo].[user]"].Rows[rowIndex]["user"] = txtUser.Text;
                dataSet.Tables["[dbo].[user]"].Rows[rowIndex]["FIO"] = txtFIO.Text;
                dataSet.Tables["[dbo].[user]"].Rows[rowIndex]["datebirth"] = dateTimePicker1.Value;
                dataSet.Tables["[dbo].[user]"].Rows[rowIndex]["contact"] = txtContact.Text;
                dataSet.Tables["[dbo].[user]"].Rows[rowIndex]["depid"] = numericDepId.Value;
                dataSet.Tables["[dbo].[user]"].Rows[rowIndex]["roleid"] = numericRolled.Value;

                MessageBox.Show("Запись обновлена в локальном хранилище!");
            }
        }

        // Обработчик клика по ячейке для выбора из справочников
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                string columnName = dataGridView1.Columns[e.ColumnIndex].Name;

                // Если кликнули на ячейку depid - открываем справочник отделов
                if (columnName == "depid")
                {
                    depForm.ShowDialog();
                    if (depForm.DialogResult == DialogResult.OK && !string.IsNullOrEmpty(depForm.SelectedDepartmentId))
                    {
                        dataGridView1[e.ColumnIndex, e.RowIndex].Value = depForm.SelectedDepartmentId;
                    }
                }
                // Если кликнули на ячейку roleid - открываем справочник ролей
                else if (columnName == "roleid")
                {
                    roleForm.ShowDialog();
                    if (roleForm.DialogResult == DialogResult.OK && !string.IsNullOrEmpty(roleForm.SelectedRoleId))
                    {
                        dataGridView1[e.ColumnIndex, e.RowIndex].Value = roleForm.SelectedRoleId;
                    }
                }
            }
        }
    }
}
