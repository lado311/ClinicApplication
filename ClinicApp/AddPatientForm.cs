using ClinicApp.Models;
using ClinicApp.Services;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClinicApp
{
    public partial class AddPatientForm : Form
    {
        private Patient _patient;
        public AddPatientForm(Patient patient = null)
        {
            InitializeComponent();
            _patient = patient;

            if (_patient != null)
            {
                // Edit mode
                cmbGender.DataSource = DataHelper.ExecuteDataTable("sp_GetGenders");
                cmbGender.DisplayMember = "GenderName";
                cmbGender.ValueMember = "GenderID";
                cmbGender.SelectedIndex = -1;
                cmbGender.Text = _patient.Gender;

                txtFirstName.Text = _patient.FullName.Split(' ')[0];
                txtLastName.Text = _patient.FullName.Split(' ')[1];

                dtpDob.Value = _patient.Dob;
                txtPhone.Text = _patient.Phone;
                txtAddress.Text = _patient.Address;
                txtPersonalNumber.Text = _patient.PersonalNumber;
                txtEMail.Text = _patient.EMail;
                button1.Text = "შენახვა (რედაქტირება)";
                this.Text = "პაციენტის რედაქტირება";
            }
            else
            {
                LoadGenders();
                // Add mode
                button1.Text = "დამატება";
                this.Text = "პაციენტის დამატება";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            bool isValidData = ValidationService.ValidatePatientData(txtFirstName.Text, txtLastName.Text, dtpDob.Value, txtPhone.Text, cmbGender.SelectedIndex, txtPersonalNumber.Text);
            if (isValidData)
            {
                if(_patient == null)
                    AddPatient();
                else
                    UpdatePatient();
            }
        }

        private void LoadGenders()
        {
            cmbGender.DataSource = DataHelper.ExecuteDataTable("sp_GetGenders");
            cmbGender.DisplayMember = "GenderName";
            cmbGender.ValueMember = "GenderID";
            cmbGender.SelectedIndex = -1;
            cmbGender.Text = "აირჩიეთ სქესი";
        }


        public void AddPatient()
        {
            DataHelper.ExecuteNonQuery("sp_AddPatient", new[]
                {
                    new SqlParameter("@FullName", $"{txtFirstName.Text} {txtLastName.Text}"),
                    new SqlParameter("@Dob", dtpDob.Value),
                    new SqlParameter("@GenderId", (int)cmbGender.SelectedValue),
                    new SqlParameter("@Phone", txtPhone.Text),
                    new SqlParameter("@Address", txtAddress.Text),
                    new SqlParameter("@PersonalNumber", txtPersonalNumber.Text),
                    new SqlParameter("@EMail", txtEMail.Text),
                });

            MessageBox.Show("პაციენტი წარმატებით დაემატა!", "ინფორმაცია", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }

        public void UpdatePatient()
        {
            if (_patient == null) 
                _patient = new Patient();

            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@ID", _patient?.Id),
                new SqlParameter("@FullName", string.IsNullOrWhiteSpace($"{txtFirstName.Text} {txtLastName.Text}") ? (object)DBNull.Value : $"{txtFirstName.Text} {txtLastName.Text}"),
                new SqlParameter("@Dob", dtpDob.Value.Date),
                new SqlParameter("@GenderID", (int)cmbGender.SelectedValue),
                new SqlParameter("@Phone", string.IsNullOrWhiteSpace(txtPhone.Text) ? (object)DBNull.Value : txtPhone.Text),
                new SqlParameter("@Address", string.IsNullOrWhiteSpace(txtAddress.Text) ? (object)DBNull.Value : txtAddress.Text),
                new SqlParameter("@PersonalNumber", string.IsNullOrWhiteSpace(txtPersonalNumber.Text) ? (object)DBNull.Value : txtPersonalNumber.Text),
                new SqlParameter("@EMail", string.IsNullOrWhiteSpace(txtEMail.Text) ? (object)DBNull.Value : txtEMail.Text)
            };

            // Check if any data has changed
            if (isChanged())
            {
                MessageBox.Show("ცვლილება არ დაფიქსირდა.", "შეტყობინება", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataHelper.ExecuteNonQuery("sp_AddPatient", parameters.ToArray());

            MessageBox.Show("პაციენტის ინფორმაცია წარმატებით შეინახა!", "ინფორმაცია", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }

        private bool isChanged() => 
            $"{txtFirstName.Text} {txtLastName.Text}" == _patient.FullName &&
            dtpDob.Value.Date == _patient.Dob.Date &&
            _patient.Gender == cmbGender.Text &&
            txtPhone.Text == (_patient.Phone ?? string.Empty) &&
            txtAddress.Text == (_patient.Address ?? string.Empty) &&
            txtPersonalNumber.Text == (_patient.PersonalNumber ?? string.Empty) &&
            txtEMail.Text == (_patient.EMail ?? string.Empty);
    }
}
