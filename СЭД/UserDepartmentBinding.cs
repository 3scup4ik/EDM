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
    public partial class UserDepartmentBinding : Form
    {
        private DataSet ds = new DataSet();
        private BindingSource bsDepartments = new BindingSource();
        private BindingSource bsUsers = new BindingSource();
        private BindingSource bsRoles = new BindingSource();

        public UserDepartmentBinding()
        {
            InitializeComponent();
        }

        private void UserDepartmentForm_Load(object sender, EventArgs e)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["СЭД"].ConnectionString;

            using (var cnn = new SqlConnection(connectionString))
            {
                // Загрузка данных из трех таблиц
                var daDepartments = new SqlDataAdapter("SELECT * FROM department", cnn);
                var daUsers = new SqlDataAdapter("SELECT * FROM [user]", cnn);
                var daRoles = new SqlDataAdapter("SELECT * FROM role", cnn);

                daDepartments.Fill(ds, "Departments");
                daUsers.Fill(ds, "Users");
                daRoles.Fill(ds, "Roles");

                // ОТНОШЕНИЕ: Отдел → Пользователи
                ds.Relations.Add("DepartmentUsers",
                    ds.Tables["Departments"].Columns["id"],
                    ds.Tables["Users"].Columns["depid"]);

                // КОМПЛЕКСНАЯ ПРИВЯЗКА
                bsDepartments.DataSource = ds.Tables["Departments"];

                // ComboBox с отделами
                cmbDepartments.DataSource = bsDepartments;
                cmbDepartments.DisplayMember = "department";
                cmbDepartments.ValueMember = "id";

                // DataGridView с пользователями отдела
                bsUsers.DataSource = bsDepartments;
                bsUsers.DataMember = "DepartmentUsers";
                dgvUsers.DataSource = bsUsers;

                // DataGridView с ВСЕМИ ролями
                bsRoles.DataSource = new DataTable();
                dgvRoles.DataSource = bsRoles;
            }
        }

        // Показываем роль выбранного пользователя
        private void dgvUsers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow != null && dgvUsers.CurrentRow.Cells["roleid"].Value != null)
            {
                var roleId = Convert.ToInt32(dgvUsers.CurrentRow.Cells["roleid"].Value);

                // Фильтруем таблицу ролей - показываем ТОЛЬКО роль этого пользователя
                DataView roleView = new DataView(ds.Tables["Roles"]);
                roleView.RowFilter = $"id = {roleId}"; // Фильтр по ID роли

                bsRoles.DataSource = roleView;

                // Обновляем заголовок
                groupBox2.Text = "Роль выбранного пользователя";
            }
            else
            {
                // Если пользователь не выбран - очищаем правую таблицу
                bsRoles.DataSource = new DataTable();
                groupBox2.Text = "Роль пользователя";
            }
        }

        private void UserDepartmentForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Сохранение изменений в таблице пользователей
            if (ds.Tables["Users"].GetChanges() != null)
            {
                using (var cnn = new SqlConnection(ConfigurationManager.ConnectionStrings["СЭД"].ConnectionString))
                {
                    var daUsers = new SqlDataAdapter("SELECT * FROM [user]", cnn);
                    var builder = new SqlCommandBuilder(daUsers);
                    daUsers.Update(ds, "Users");
                }
            }
        }
    }
}