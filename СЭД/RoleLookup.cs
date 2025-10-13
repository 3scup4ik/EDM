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
    public partial class RoleLookup : Form
    {
        private string selectedRoleId = "";
        public string SelectedRoleId
        {
            get { return this.selectedRoleId; }
        }

        public RoleLookup()
        {
            InitializeComponent();
        }

        private void RoleLookup_Load(object sender, EventArgs e)
        {
            string connectionString = ConfigurationManager.ConnectionStrings["СЭД"].ConnectionString;

            using (var cnn = new SqlConnection(connectionString))
            {
                var da = new SqlDataAdapter("SELECT id, role, name, permissions FROM role", cnn);
                var ds = new DataSet();
                da.Fill(ds, "Roles");

                dataGridViewRoles.DataSource = ds.Tables["Roles"];
                this.selectedRoleId = "";
                btnSelect.DialogResult = DialogResult.OK;
            }
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (dataGridViewRoles.CurrentRow != null)
            {
                this.selectedRoleId = dataGridViewRoles
                    .CurrentRow.Cells["id"].Value.ToString();
            }
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.selectedRoleId = "";
            this.Close();
        }
    }
}