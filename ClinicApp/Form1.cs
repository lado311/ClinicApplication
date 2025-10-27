using ClinicApp.Models;
using ClinicApp.Services;
using Microsoft.Data.SqlClient;
using System.Data;

namespace ClinicApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            PatientService.LoadPatients(dataGridView1);
            dataGridView1.RowsAdded += (s, ev) => PatientService.AdjustDataGridViewHeight(dataGridView1);
            dataGridView1.RowsRemoved += (s, ev) => PatientService.AdjustDataGridViewHeight(dataGridView1);
            PatientService.StyleDataGridView(dataGridView1);

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var addPatientDialog = new AddPatientForm().ShowDialog();
            if (addPatientDialog == DialogResult.OK)
            {
                PatientService.LoadPatients(dataGridView1);
            }
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            //check if any row is selected
            if (dataGridView1.SelectedRows.Count == 0) MessageBox.Show("აირჩიეთ პაციენტი წასაშლელად!");

            int id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["ID"].Value);
            var confirmDialog = MessageBox.Show("გსურთ მონიშნული ჩანაწერის წაშლა?", "დასტური", MessageBoxButtons.YesNo);

            //if user confirms deletion
            if (confirmDialog == DialogResult.Yes)
            {
                DataHelper.ExecuteNonQuery("sp_PatientDelete", new[] { new SqlParameter("@PatientId", id) });
                PatientService.LoadPatients(dataGridView1);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

            var patient = new Patient()
            {
                Id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["ID"].Value),
                FullName = dataGridView1.CurrentRow.Cells["FullName"].Value.ToString(),
                Dob = Convert.ToDateTime(dataGridView1.CurrentRow.Cells["Dob"].Value),
                Gender = dataGridView1.CurrentRow.Cells["Gender"].Value.ToString(),
                Phone = dataGridView1.CurrentRow.Cells["Phone"].Value?.ToString(),
                Address = dataGridView1.CurrentRow.Cells["Address"].Value?.ToString(),
                PersonalNumber = dataGridView1.CurrentRow.Cells["PersonalNumber"].Value?.ToString(),
                EMail = dataGridView1.CurrentRow.Cells["EMail"].Value?.ToString()
            };

            var updatePatientDialog = new AddPatientForm(patient).ShowDialog();
            if(updatePatientDialog == DialogResult.OK)
            {
                PatientService.LoadPatients(dataGridView1);
            }
        }
    }
}
