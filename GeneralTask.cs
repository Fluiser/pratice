using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Practice
{
    public partial class GeneralTask : Form
    {
        List<Employee> _empl;
        public GeneralTask()
        {
            InitializeComponent();
        }

        public void ShowDialog(ref List<Employee> employees)
        {
            _empl = employees;

            if (employees.Count < 1)
            {
                base.ShowDialog();
                return;
            }

            HashSet<string> educations = new HashSet<string>();
            foreach (Employee e in employees)
                educations.Add(e.education);
            var edu = educations.ToList();

            firstComboBox.Items.AddRange(educations.ToArray());
            secondComboBox.Items.AddRange(educations.ToArray());


            firstComboBox.SelectedIndex = int.Max(edu.IndexOf("Водопроводчик"), 0);
            secondComboBox.SelectedIndex = int.Max(edu.IndexOf("Слесарь"), 0);

            base.ShowDialog();
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void searchButton_Click(object sender, EventArgs __e)
        {
                             // first, second, total
            Dictionary<string, (int, int, int)> stats = new Dictionary<string, (int, int, int)>();
            Dictionary<string, HashSet<string>> serviceSteets = new Dictionary<string, HashSet<string>>();

            foreach(var e in _empl)
            {
                if (!stats.ContainsKey(e.serviceStreet))
                    stats.Add(e.serviceStreet, (0, 0, 0));
                if (!serviceSteets.ContainsKey(e.serviceStreet))
                    serviceSteets.Add(e.serviceStreet, new HashSet<string>());

                var d = stats[e.serviceStreet];
                if (e.education == firstComboBox.SelectedItem.ToString())
                {
                    ++d.Item1;
                    stats[e.serviceStreet] = d;
                }
                if (e.education == secondComboBox.SelectedItem.ToString())
                {
                    ++d.Item2;
                    stats[e.serviceStreet] = d;
                }
                ++d.Item3;


                stats[e.serviceStreet] = d;
                foreach (var sh in Regex.Replace(e.serviceHouses, @"\s+", " ").Split(','))
                    serviceSteets[e.serviceStreet].Add(sh);
            }
            foreach(var key in stats.Keys)
            {
                if (stats[key].Item1 < this.firstNum.Value || stats[key].Item2 < this.secondNum.Value)
                {
                    stats.Remove(key);
                }
            }
            var streets = stats.Keys;

            this.dataGridView1.Rows.Clear();
            foreach (var street in streets)
            {
                int i = this.dataGridView1.RowCount - 1;
                ref var grid = ref this.dataGridView1;

                grid.Rows.Add();

                grid.Rows[i].Cells[0].Value = street;
                grid.Rows[i].Cells[1].Value = $"{firstComboBox.SelectedItem.ToString()} x{stats[street].Item1} {secondComboBox.SelectedItem.ToString()} x{stats[street].Item2}";
                grid.Rows[i].Cells[2].Value = $"{stats[street].Item3}";
                grid.Rows[i].Cells[3].Value = $"{String.Join(", ", serviceSteets[street])}";
            }
        }
    }
}
