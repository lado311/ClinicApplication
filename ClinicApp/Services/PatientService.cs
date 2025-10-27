using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClinicApp.Services
{
    internal static class PatientService
    {
        //load patients into dataGridView
        public static void LoadPatients(DataGridView dataGridView) => 
            dataGridView.DataSource = DataHelper.ExecuteDataTable("sp_GetPatients");


        //design dataGridView
        public static void StyleDataGridView(DataGridView dgv)
        {
            dgv.BorderStyle = BorderStyle.None;
            dgv.BackgroundColor = Color.White;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.ReadOnly = true;
            dgv.RowHeadersVisible = false;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Color.FromArgb(230, 230, 230);

            dgv.EnableHeadersVisualStyles = true;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245); // ღია ნაცრისფერი
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgv.ColumnHeadersHeight = 35;

            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = Color.Black;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(235, 235, 235); // მსუბუქი ნაცრისფერი არჩევისას
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;

            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 250, 250);

            dgv.DefaultCellStyle.Padding = new Padding(5, 0, 5, 0);
            dgv.RowTemplate.Height = 28;
            dgv.ScrollBars = ScrollBars.None;
        }

        //adjust dataGridView height based on rows
        public static void AdjustDataGridViewHeight(DataGridView dgv)
        {
            int totalHeight = dgv.ColumnHeadersHeight;

            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.Visible)
                    totalHeight += row.Height;
            }

            totalHeight += 2;

            if (totalHeight < 80)
                totalHeight = 80;

            dgv.Height = totalHeight;
        }
    }
}
