using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using EmployeeNamespace;

namespace EmployeeApplicationn
{
    public partial class frmEmployeeDatabase : Form
    {
        public frmEmployeeDatabase()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void frmEmployeeDatabase_Load(object sender, EventArgs e)
        {

        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {

            Employee emp = new Employee(txtEmployee.Text, txtFirstname.Text, txtLastname.Text, txtPosition.Text);
            dgvEmplist.Rows.Add(emp.employeeID, emp.firstName, emp.lastName, emp.position);

            txtEmployee.Clear();
            txtFirstname.Clear();
            txtLastname.Clear();
            txtPosition.Clear();

        }
    }
}

