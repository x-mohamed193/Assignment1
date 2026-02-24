using Microsoft.EntityFrameworkCore;
using System;
using System.Xml.Linq;
using task_for_depi_windows_forms_CRUD.Data;

namespace WinFormsApp_task
{
    public partial class Form1 : Form
    {
        AppdbContext db = new AppdbContext();

        void LoadData()
        {
            dgvEmployees.DataSource = db.Employees.ToList();
        }

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
			try
			{
				    if (!decimal.TryParse(textBox3.Text, out decimal salary))
			        {
				    MessageBox.Show("يرجى إدخال رقم صحيح في خانة المرتب");
				    return;
			        }

			    employee emp = new employee
                {
                    Name = textBox1.Text,
                    Job = textBox2.Text,
                    Salary = salary,

                    imageURL = pictureBox1.Tag?.ToString() ?? string.Empty,
                };

                db.Employees.Add(emp);
                db.SaveChanges();

                MessageBox.Show("Saved Successfully");
                LoadData();
			}
			catch (Exception ex)
			{
				var innerMessage = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
				MessageBox.Show(innerMessage);
			}
		}

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {



                Guid id = Guid.Parse(dgvEmployees.CurrentRow!.Cells[0].Value!.ToString()!);

                var emp = db.Employees.Find(id);

                if (emp != null)
                {
                    emp.Name = textBox1.Text;
                    emp.Job = textBox2.Text;
                    emp.Salary = decimal.Parse(textBox3.Text);

                    db.SaveChanges();
                    MessageBox.Show("Updated Successfully");
                    LoadData();
                }

            }
            catch (Exception ex)
            {
                var innerMessage = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                MessageBox.Show(innerMessage);
            }
		}

        private void dgvEmployees_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvEmployees.CurrentRow == null) return;

            var emp = dgvEmployees.CurrentRow.DataBoundItem as employee;

            if (emp != null && !string.IsNullOrEmpty(emp.imageURL))
            {
                pictureBox1.Image = Image.FromFile(emp.imageURL);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                Guid id = Guid.Parse(dgvEmployees.CurrentRow!.Cells[0].Value!.ToString()!);

                var emp = db.Employees.Find(id);

                if (emp != null)
                {
                    db.Employees.Remove(emp);
                    db.SaveChanges();

                    MessageBox.Show("Deleted Successfully");
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                var innerMessage = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                MessageBox.Show(innerMessage);
            }
		}

        private void button4_Click(object sender, EventArgs e)
        {
            dgvEmployees.DataSource = db.Employees
                  .Where(e => e.Name.Contains(textBox4.Text))
                  .ToList();
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.png;*.jpeg";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                pictureBox1.Image = Image.FromFile(ofd.FileName);
                pictureBox1.Tag = ofd.FileName;
            }
        }

    }
}