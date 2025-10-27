using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ClinicApp.Services
{
    internal static class ValidationService
    {
        public static bool ValidatePatientData(string firstName, string lastName, DateTime dob, string phone, int gender, string personalNumber)
        {
            if (string.IsNullOrWhiteSpace(firstName))
            {
                MessageBox.Show("გთხოვთ შეიყვანოთ სახელი", "შეცდომა", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (string.IsNullOrWhiteSpace(lastName))
            {
                MessageBox.Show("გთხოვთ შეიყვანოთ გვარი", "შეცდომა", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (gender == -1)
            {
                MessageBox.Show("გთხოვთ აირჩიოთ სქესი", "შეცდომა", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (dob.Date > DateTime.Today)
            {
                MessageBox.Show("დაბადების თარიღი არ შეიძლება იყოს მომავალში", "შეცდომა", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (!string.IsNullOrWhiteSpace(phone))
            {
                if (!Regex.IsMatch(phone, @"^5\d{8}$"))
                {
                    MessageBox.Show("მობილურის ნომერი უნდა იწყებოდეს 5-ით და შედგებოდეს 9 ციფრისგან", "შეცდომა", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
            if (!string.IsNullOrWhiteSpace(personalNumber))
            {
                if (!Regex.IsMatch(personalNumber, @"^\d{11}$"))
                {
                    MessageBox.Show("პირადობის ნომერი უნდა შედგებოდეს ზუსტად 11 ციფრისგან","შეცდომა", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
            return true;
        }
    }
}
