namespace ClinicApp
{
    partial class AddPatientForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtFirstName = new TextBox();
            txtLastName = new TextBox();
            dtpDob = new DateTimePicker();
            cmbGender = new ComboBox();
            txtPhone = new TextBox();
            txtAddress = new TextBox();
            button1 = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtPersonalNumber = new TextBox();
            txtEMail = new TextBox();
            label7 = new Label();
            label8 = new Label();
            SuspendLayout();
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(279, 37);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(200, 23);
            txtFirstName.TabIndex = 0;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(279, 84);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(200, 23);
            txtLastName.TabIndex = 1;
            // 
            // dtpDob
            // 
            dtpDob.Location = new Point(279, 129);
            dtpDob.Name = "dtpDob";
            dtpDob.Size = new Size(200, 23);
            dtpDob.TabIndex = 2;
            // 
            // cmbGender
            // 
            cmbGender.FormattingEnabled = true;
            cmbGender.Location = new Point(279, 180);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(200, 23);
            cmbGender.TabIndex = 3;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(278, 228);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(200, 23);
            txtPhone.TabIndex = 4;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(278, 280);
            txtAddress.Multiline = true;
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(200, 39);
            txtAddress.TabIndex = 5;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            button1.Location = new Point(320, 449);
            button1.Name = "button1";
            button1.Size = new Size(106, 36);
            button1.TabIndex = 6;
            button1.Text = "შენახვა";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(279, 19);
            label1.Name = "label1";
            label1.Size = new Size(108, 15);
            label1.TabIndex = 15;
            label1.Text = "შეიყვანე სახელი";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(279, 66);
            label2.Name = "label2";
            label2.Size = new Size(97, 15);
            label2.TabIndex = 16;
            label2.Text = "შეიყვანე გვარი";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(279, 112);
            label3.Name = "label3";
            label3.Size = new Size(193, 15);
            label3.TabIndex = 17;
            label3.Text = "შეიყვანეთ დაბადების თარიღი";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(279, 162);
            label4.Name = "label4";
            label4.Size = new Size(95, 15);
            label4.TabIndex = 18;
            label4.Text = "შეიყვანე სქესი";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(279, 210);
            label5.Name = "label5";
            label5.Size = new Size(138, 15);
            label5.TabIndex = 19;
            label5.Text = "შეიყვანე ტელ ნომერი";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(279, 262);
            label6.Name = "label6";
            label6.Size = new Size(129, 15);
            label6.TabIndex = 20;
            label6.Text = "შეიყვანე მისამართი";
            // 
            // txtPersonalNumber
            // 
            txtPersonalNumber.Location = new Point(278, 349);
            txtPersonalNumber.Name = "txtPersonalNumber";
            txtPersonalNumber.Size = new Size(200, 23);
            txtPersonalNumber.TabIndex = 21;
            // 
            // txtEMail
            // 
            txtEMail.Location = new Point(278, 406);
            txtEMail.Name = "txtEMail";
            txtEMail.Size = new Size(200, 23);
            txtEMail.TabIndex = 22;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(278, 331);
            label7.Name = "label7";
            label7.Size = new Size(156, 15);
            label7.TabIndex = 23;
            label7.Text = "შეიყვანე პირადი ნომერი";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(278, 388);
            label8.Name = "label8";
            label8.Size = new Size(102, 15);
            label8.TabIndex = 24;
            label8.Text = "შეიყვანე მეილი";
            // 
            // AddPatientForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(796, 520);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(txtEMail);
            Controls.Add(txtPersonalNumber);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button1);
            Controls.Add(txtAddress);
            Controls.Add(txtPhone);
            Controls.Add(cmbGender);
            Controls.Add(dtpDob);
            Controls.Add(txtLastName);
            Controls.Add(txtFirstName);
            Name = "AddPatientForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AddPatientForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtFirstName;
        private TextBox txtLastName;
        private DateTimePicker dtpDob;
        private ComboBox cmbGender;
        private TextBox txtPhone;
        private TextBox txtAddress;
        private Button button1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox txtPersonalNumber;
        private TextBox txtEMail;
        private Label label7;
        private Label label8;
    }
}