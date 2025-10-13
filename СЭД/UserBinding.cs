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
using System.Xml.Linq;

namespace СЭД
{
    public partial class UserBinding : Form
    {
        private SqlDataAdapter daUsers;
        private DataSet ds = new DataSet();
        private BindingSource bindingSource1 = new BindingSource();

        public UserBinding()
        {
            InitializeComponent();
        }

        private void UserBindingForm_Load(object sender, EventArgs e)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["СЭД"].ConnectionString;

            using (var cnn = new SqlConnection(connectionString))
            {
                daUsers = new SqlDataAdapter("SELECT * FROM [user]", cnn);
                var builder = new SqlCommandBuilder(daUsers);
                daUsers.Fill(ds, "Users");

                bindingSource2.DataSource = ds.Tables["Users"];

                // ПРОСТАЯ ПРИВЯЗКА данных к элементам управления
                txtId.DataBindings.Add("Text", bindingSource2, "id", true);
                txtUser.DataBindings.Add("Text", bindingSource2, "user", true);
                txtFIO.DataBindings.Add("Text", bindingSource2, "FIO", true);
                dtpDateBirth.DataBindings.Add("Value", bindingSource2, "datebirth", true);
                txtContact.DataBindings.Add("Text", bindingSource2, "contact", true);
                txtDepId.DataBindings.Add("Text", bindingSource2, "depid", true);
                txtRoleId.DataBindings.Add("Text", bindingSource2, "roleid", true);

                // Привязка списка
                listBoxUsers.DataSource = ds.Tables["Users"];
                listBoxUsers.DisplayMember = "FIO";
            }
        }

        // НАВИГАЦИЯ
        private void btnFirst_Click(object sender, EventArgs e) => bindingSource2.MoveFirst();
        private void btnPrev_Click(object sender, EventArgs e) => bindingSource2.MovePrevious();
        private void btnNext_Click(object sender, EventArgs e) => bindingSource2.MoveNext();
        private void btnLast_Click(object sender, EventArgs e) => bindingSource2.MoveLast();

        // УДАЛЕНИЕ записи
        private void btnDelete_Click(object sender, EventArgs e) => bindingSource2.RemoveCurrent();

        // ПОИСК по ФИО
        private void btnSearch_Click(object sender, EventArgs e)
        {
            int position = bindingSource2.Find("FIO", txtSearch.Text);
            if (position >= 0)
                bindingSource2.Position = position;
            else
                MessageBox.Show("Пользователь не найден!");
        }

        // ВЫБОР из списка
        private void listBoxUsers_SelectedIndexChanged(object sender, EventArgs e)
        {
            bindingSource2.Position = listBoxUsers.SelectedIndex;
        }

        // СОХРАНЕНИЕ при закрытии
        private void UserBindingForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (ds.Tables["Users"].GetChanges() != null)
            {
                daUsers.Update(ds, "Users");
            }
        }
    }
}

