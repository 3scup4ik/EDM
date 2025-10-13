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
    public partial class DepartmentLookup : Form
    {
        private string selectedDepartmentId = "";
        public string SelectedDepartmentId
        {
            get { return this.selectedDepartmentId; }
        }

        public DepartmentLookup()
        {
            InitializeComponent();
        }

        private void DepartmentLookup_Load(object sender, EventArgs e)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["СЭД"].ConnectionString;

            using (var cnn = new SqlConnection(connectionString))
            {
                var da = new SqlDataAdapter("SELECT id, department, FIO, contact FROM department", cnn);
                var ds = new DataSet();
                da.Fill(ds, "Departments");

                dataGridViewDepartments.DataSource = ds.Tables["Departments"];
                this.selectedDepartmentId = "";
                btnSelect.DialogResult = DialogResult.OK;
            }
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (dataGridViewDepartments.CurrentRow != null)
            {
                this.selectedDepartmentId = dataGridViewDepartments
                    .CurrentRow.Cells["id"].Value.ToString();
            }
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.selectedDepartmentId = "";
            this.Close();
        }
    }
}