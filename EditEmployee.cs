using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Practice
{
    public partial class EditEmployee : Form
    {


        Employee? data = null;
        public EditEmployee()
        {
            InitializeComponent();
            foreach (var item in Employee.GenderProxyNames)
            {
                this.gender.Items.Add(item.Value);
            }
        }


        public Employee? ShowDialog(Employee emp)
        {

            this.fullname.Text = emp.fullname;
            this.gender.SelectedIndex = Employee.GenderProxyNames.Keys.ToList().IndexOf(emp.gender);
            this.dateBirthday.Value = emp.birthday;
            this.dateEmployeement.Value = emp.dateEmployment;
            this.education.Text = emp.education;
            this.serviceHouses.Text = emp.serviceHouses;
            this.serviceStreets.Text = emp.serviceStreet;

            base.ShowDialog();

            return data;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            data = new Employee();
            data.fullname = this.fullname.Text;
            data.gender = Employee.GenderProxyNames.Keys.ToList()[Employee.GenderProxyNames.Values.ToList().IndexOf(this.gender.Text)];
            data.dateEmployment = this.dateBirthday.Value;
            data.dateEmployment = this.dateEmployeement.Value;
            data.education = this.education.Text;
            data.serviceStreet = this.serviceStreets.Text;
            data.serviceHouses = this.serviceHouses.Text;

            this.Close();
       }
    }
}
