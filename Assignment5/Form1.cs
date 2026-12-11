using System;
using System.Windows.Forms;

namespace Assignment5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.employeesTableAdapter.Insert(0, "John Doe"       , "Software Engineer", 75.00m);
            this.employeesTableAdapter.Insert(1, "Jane Smith"     , "Project Manager"  , 85.00m);
            this.employeesTableAdapter.Insert(2, "Michael Johnson", "Business Analyst" , 70.00m);
            this.employeesTableAdapter.Insert(3, "Emily Davis"    , "Quality Assurance", 65.00m);
            this.employeesTableAdapter.Insert(4, "David Wilson"   , "UI/UX Designer"   , 80.00m);

            this.employeesTableAdapter.Fill(this.personnelDataSet.Employees);
        }

        private void ClearTextBoxes()
        {
            EmployeeIDTextBox.Clear();
            EmployeeNameTextBox.Clear();
            PositionTextBox.Clear();
            HourlyPayRateTextBox.Clear();
        }

        private void InsertButton_Click(object sender, EventArgs e)
        {
            if (EmployeeIDTextBox.Text == "") { return; }

            try
            {
                int employeeID = int.Parse(EmployeeIDTextBox.Text);
                string name = EmployeeNameTextBox.Text;
                string position = PositionTextBox.Text;
                decimal hourlyRate = decimal.Parse(HourlyPayRateTextBox.Text);

                this.employeesTableAdapter.Insert(employeeID, name, position, hourlyRate);
                this.employeesTableAdapter.Fill(this.personnelDataSet.Employees);

                ClearTextBoxes();
            }
            catch
            {
                
            }
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (EmployeeIDTextBox.Text == "") { return; }

            try
            {
                int employeeID = int.Parse(EmployeeIDTextBox.Text);
                string name = EmployeeNameTextBox.Text;
                string position = PositionTextBox.Text;
                decimal hourlyRate = decimal.Parse(HourlyPayRateTextBox.Text);

                if (this.employeesTableAdapter.GetData().FindByEmployeeID(employeeID) == null) { return; }

                this.employeesTableAdapter.Delete(employeeID, name, position, hourlyRate);
                this.employeesTableAdapter.Fill(this.personnelDataSet.Employees);

                ClearTextBoxes();
            }
            catch
            {

            }
        }

        private void UpdateButton_Click(object sender, EventArgs e)
        {
            if (EmployeeIDTextBox.Text == "") { return; }

            try
            {
                int employeeID = int.Parse(EmployeeIDTextBox.Text);
                string name = EmployeeNameTextBox.Text;
                string position = PositionTextBox.Text;
                decimal hourlyRate = decimal.Parse(HourlyPayRateTextBox.Text);

                if (this.employeesTableAdapter.GetData().FindByEmployeeID(employeeID) == null) { return; }

                string originalName = this.employeesTableAdapter.GetData().FindByEmployeeID(employeeID).EmployeeName;
                string originalPosition = this.employeesTableAdapter.GetData().FindByEmployeeID(employeeID).Position;
                decimal originalHourlyPayRate = this.employeesTableAdapter.GetData().FindByEmployeeID(employeeID).HourlyPayRate;

                this.employeesTableAdapter.Update(name, position, hourlyRate, employeeID, originalName, originalPosition, originalHourlyPayRate);
                this.employeesTableAdapter.Fill(this.personnelDataSet.Employees);

                ClearTextBoxes();
            }
            catch
            {

            }
        }
    }
}

