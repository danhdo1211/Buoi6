using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Buoi6
{
    public partial class Form1 : Form
    {
        private BindingList<Student> listStudent;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            StudentContext context = new StudentContext();
            listStudent = new BindingList<Student>(context.Students.ToList());
            dgvListStudent.DataSource = listStudent;

            var listFaculty = context.Faculties.ToList();
            cmbListFaculaty.DataSource = listFaculty;
            cmbListFaculaty.DisplayMember = "fa_name";
            cmbListFaculaty.ValueMember = "fa_id";

        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            StudentContext context = new StudentContext();
            Student student = new Student()
            {
                st_id = int.Parse(txtMaSo.Text),
                st_name = txtHoTen.Text,
                st_point = float.Parse(txtDiemTB.Text),
                fa_id = cmbListFaculaty.SelectedIndex + 1

            };
            context.Students.Add(student);
            context.SaveChanges();
            listStudent.Add(student);

        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvListStudent.SelectedRows.Count > 0)
            {
                StudentContext context = new StudentContext();
                int studentID = int.Parse(dgvListStudent.SelectedRows[0].Cells[0].Value.ToString());
                var student = context.Students.Where(s => s.st_id == studentID).FirstOrDefault();
                if (student != null)
                {
                    student.st_name = txtHoTen.Text;
                    student.st_point = float.Parse(txtDiemTB.Text);
                    student.fa_id = cmbListFaculaty.SelectedIndex + 1;
                    context.SaveChanges();
                    var studentInList = listStudent.Where(s => s.st_id == studentID).FirstOrDefault();
                    if (studentInList != null)
                    {
                        studentInList.st_name = student.st_name;
                        studentInList.st_point = student.st_point;
                        studentInList.fa_id = student.fa_id;
                        dgvListStudent.Refresh();
                    }
                }
            }

        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvListStudent.SelectedRows.Count > 0)
            {
                StudentContext context = new StudentContext();

                int studentID = int.Parse(dgvListStudent.SelectedRows[0].Cells[0].Value.ToString());
              
                var student = context.Students.Where(s => s.st_id == studentID).FirstOrDefault();
            
                DataGridViewRow selectedRow = dgvListStudent.SelectedRows[0];

                int indexSelected = int.Parse(selectedRow.Cells[0].Value.ToString());
                if (student != null)
                {
                    dgvListStudent.Rows.RemoveAt(indexSelected - 1);
                    
                    context.Students.Remove(student);
                    context.SaveChanges();
                }

            }

        }
    }
    }
