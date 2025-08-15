
namespace Practice
{
    public partial class MainWindow : Form
    {
        List<Employee> employees = new List<Employee>();
        public MainWindow()
        {
            InitializeComponent();


        }

        private void AboutToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Учебная практика.\n\n(с) Студент группы ИВТ1-ЗО Тыркалов А.О.");
        }


        

        private void RerenderGrid()
        {
            this.dataGridView.Rows.Clear();
            foreach (var emp in employees)
                AddRow(emp);
        }

        void AddRow(Employee e)
        {
            int i = this.dataGridView.RowCount - 1;
            ref var grid = ref this.dataGridView;

            grid.Rows.Add();

            grid.Rows[i].Cells[0].Value = e.fullname;
            grid.Rows[i].Cells[1].Value = Employee.GenderProxyNames[e.gender];
            grid.Rows[i].Cells[2].Value = e.birthday.ToString("dd.MM.yyyy");
            grid.Rows[i].Cells[3].Value = e.dateEmployment.ToString("dd.MM.yyyy");
            grid.Rows[i].Cells[4].Value = e.education;
            grid.Rows[i].Cells[5].Value = e.serviceStreet;
            grid.Rows[i].Cells[6].Value = e.serviceHouses;

        }

        

        private void SaveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Employee.SaveFile(employees);
        }
        private void SaveAsToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            var pathDialog = new SaveFileDialog();
            pathDialog.FileName = "data.csv";
            if (pathDialog.ShowDialog() == DialogResult.OK)
                Employee.SaveFile(employees, pathDialog.FileName);
        }

        private void OpenFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.InitialDirectory = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
            var status = openFileDialog.ShowDialog();
            employees = Employee.LoadFromFile(openFileDialog.FileName);

            RerenderGrid();
        }

        private void MainWindow_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control)
            {
                switch (e.KeyCode)
                {
                    case Keys.S:
                        {
                            SaveToolStripMenuItem_Click(sender, e);
                            e.SuppressKeyPress = true;
                        }
                        break;
                    case Keys.O:
                        {
                            OpenFileToolStripMenuItem_Click(sender, e);
                            e.SuppressKeyPress = true;
                        }
                        break;
                }
                if (e.Shift && e.KeyCode == Keys.S)
                {
                    SaveAsToolStripMenuItem1_Click(sender, e);
                    e.SuppressKeyPress = true;
                }
            }
        }

        private void dataGridView_KeyDown(object sender, KeyEventArgs e)
        {
            MainWindow_KeyDown(sender, e);
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            if (employees.Count() < 1)
            {
                RerenderGrid();
                return;
            }

            HashSet<int> _idx = new HashSet<int>();
            foreach (DataGridViewCell cell in this.dataGridView.SelectedCells)
                _idx.Add(cell.RowIndex);
            var indexes = _idx.Where(e => e < employees.Count).ToList();
            indexes.Sort();
            int offset = 0;
            foreach (int i in indexes)
            {
                employees.RemoveAt(i - offset++);
            }
            RerenderGrid();
        }
        private void Addbutton_Click(object sender, EventArgs e)
        {
            EditEmployee editEmployee = new EditEmployee();
            var r = editEmployee.ShowDialog(new Employee());
            if (r != null)
            {
                AddRow(r);
                employees.Add(r);
            }
        }
        private void dataGridView_DoubleClick(object sender, EventArgs e)
        {
            if (this.dataGridView.SelectedCells.Count < 1) return;
            int index = this.dataGridView.SelectedCells[0].RowIndex;
            if (index >= employees.Count) return;

            EditEmployee editEmployee = new EditEmployee();
            var r = editEmployee.ShowDialog(employees[index]);
            if (r != null)
            {
                employees[index] = r;
                RerenderGrid();
            }
        }

        private void generalTaskButton_Click(object sender, EventArgs e)
        {
            GeneralTask t = new GeneralTask();
            t.ShowDialog(ref employees);
        }
    }
}
