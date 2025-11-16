using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace СЭД
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
        }

        private void connectionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Connection f = new Connection();
            f.Show();
        }

        private void zxcToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CRUD f = new CRUD();
            f.Show();
        }

        private void disconnectedToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Disconnected f = new Disconnected();
            f.Show();
        }

        private void documentBindingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UserBinding f = new UserBinding();
            f.Show();
        }

        private void complexBindingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UserDepartmentBinding f = new UserDepartmentBinding();
            f.Show();
        }

        private void dataViewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormDataView f = new FormDataView();
            f.Show();
        }

        private void classToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ClassTest f = new ClassTest();
            f.Show();
        }

        private void classTest2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ClassTest2 f = new ClassTest2();
            f.Show();
        }
    }
}
