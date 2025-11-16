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
    public partial class FormDataView : Form
    {
        private SqlConnection cnn;
        private DataSet ds = new DataSet();
        private DataView dvUsers;
        private string connectionString = ConfigurationManager.ConnectionStrings["СЭД"].ConnectionString;

        public FormDataView()
        {
            InitializeComponent();
        }

        private void FormDataView_Load(object sender, EventArgs e)
        {
            try
            {
                // Загрузка данных
                LoadData();

                // Создание DataView
                dvUsers = new DataView(ds.Tables["Users"]);
                dvUsers.Sort = "FIO ASC";

                dataGridViewUsers.DataSource = dvUsers;

                // Заполнение ComboBox для фильтрации
                FillFilterComboBoxes();

                MessageBox.Show($"Форма загружена! Записей: {ds.Tables["Users"].Rows.Count}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки формы: {ex.Message}");
            }
        }

        private void LoadData()
        {
            try
            {
                using (cnn = new SqlConnection(connectionString))
                {
                    SqlDataAdapter daUsers = new SqlDataAdapter("SELECT * FROM [dbo].[user]", cnn);

                    if (ds.Tables.Contains("Users"))
                        ds.Tables.Remove("Users");

                    daUsers.Fill(ds, "Users");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        private void FillFilterComboBoxes()
        {
            comboBoxUserColumn.Items.AddRange(new string[] { "FIO", "user", "contact" });
            comboBoxUserColumn.SelectedIndex = 0;

            comboBoxUserOperation.Items.AddRange(new string[] { "=", "LIKE" });
            comboBoxUserOperation.SelectedIndex = 1;
        }

        private void btnApplyUserFilter_Click(object sender, EventArgs e)
        {
            if (dvUsers == null) return;

            string filter = $"{comboBoxUserColumn.Text} LIKE '%{textBoxUserValue.Text}%'";
            dvUsers.RowFilter = filter;
        }

        private void btnResetUserFilter_Click(object sender, EventArgs e)
        {
            if (dvUsers == null) return;

            dvUsers.RowFilter = "";
            textBoxUserValue.Text = "";
        }
    }
}
