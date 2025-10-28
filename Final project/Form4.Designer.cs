namespace Final_project
{
    partial class Form4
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form4));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btndelet = new System.Windows.Forms.Button();
            this.btnclear = new System.Windows.Forms.Button();
            this.btnupdate = new System.Windows.Forms.Button();
            this.btnRegister = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.txtContact = new System.Windows.Forms.TextBox();
            this.ContactNo = new System.Windows.Forms.Label();
            this.txtNic = new System.Windows.Forms.TextBox();
            this.NIC = new System.Windows.Forms.Label();
            this.txtparent = new System.Windows.Forms.TextBox();
            this.ParentName = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.txthome = new System.Windows.Forms.TextBox();
            this.txtMobile = new System.Windows.Forms.TextBox();
            this.HomePhone = new System.Windows.Forms.Label();
            this.MobilePhone = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.Email = new System.Windows.Forms.Label();
            this.txtAddrees = new System.Windows.Forms.TextBox();
            this.Address = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.txtlastname = new System.Windows.Forms.TextBox();
            this.txtFirstname = new System.Windows.Forms.TextBox();
            this.Gender = new System.Windows.Forms.Label();
            this.DateofBirth = new System.Windows.Forms.Label();
            this.LastName = new System.Windows.Forms.Label();
            this.Firstname = new System.Windows.Forms.Label();
            this.Regno = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
            this.linkLabel2 = new System.Windows.Forms.LinkLabel();
            this.cmdRegNo = new System.Windows.Forms.ComboBox();
            this.groupBox1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.PowderBlue;
            this.groupBox1.Controls.Add(this.cmdRegNo);
            this.groupBox1.Controls.Add(this.btndelet);
            this.groupBox1.Controls.Add(this.btnclear);
            this.groupBox1.Controls.Add(this.btnupdate);
            this.groupBox1.Controls.Add(this.btnRegister);
            this.groupBox1.Controls.Add(this.groupBox3);
            this.groupBox1.Controls.Add(this.groupBox4);
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Controls.Add(this.Regno);
            this.groupBox1.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(44, 56);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(553, 617);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Student Registration";
            // 
            // btndelet
            // 
            this.btndelet.Location = new System.Drawing.Point(449, 587);
            this.btndelet.Name = "btndelet";
            this.btndelet.Size = new System.Drawing.Size(75, 23);
            this.btndelet.TabIndex = 7;
            this.btndelet.Text = "Delete";
            this.btndelet.UseVisualStyleBackColor = true;
            this.btndelet.Click += new System.EventHandler(this.btndelet_Click);
            // 
            // btnclear
            // 
            this.btnclear.Location = new System.Drawing.Point(368, 587);
            this.btnclear.Name = "btnclear";
            this.btnclear.Size = new System.Drawing.Size(75, 23);
            this.btnclear.TabIndex = 7;
            this.btnclear.Text = "Clear";
            this.btnclear.UseVisualStyleBackColor = true;
            this.btnclear.Click += new System.EventHandler(this.btnclear_Click);
            // 
            // btnupdate
            // 
            this.btnupdate.Location = new System.Drawing.Point(131, 587);
            this.btnupdate.Name = "btnupdate";
            this.btnupdate.Size = new System.Drawing.Size(75, 23);
            this.btnupdate.TabIndex = 7;
            this.btnupdate.Text = "Update";
            this.btnupdate.UseVisualStyleBackColor = true;
            this.btnupdate.Click += new System.EventHandler(this.btnupdate_Click);
            // 
            // btnRegister
            // 
            this.btnRegister.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnRegister.Location = new System.Drawing.Point(50, 587);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(75, 23);
            this.btnRegister.TabIndex = 7;
            this.btnRegister.Text = "Register";
            this.btnRegister.UseVisualStyleBackColor = true;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.BackColor = System.Drawing.Color.LightBlue;
            this.groupBox3.Controls.Add(this.txtContact);
            this.groupBox3.Controls.Add(this.ContactNo);
            this.groupBox3.Controls.Add(this.txtNic);
            this.groupBox3.Controls.Add(this.NIC);
            this.groupBox3.Controls.Add(this.txtparent);
            this.groupBox3.Controls.Add(this.ParentName);
            this.groupBox3.Location = new System.Drawing.Point(50, 409);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(474, 172);
            this.groupBox3.TabIndex = 5;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Parent Details";
            // 
            // txtContact
            // 
            this.txtContact.Location = new System.Drawing.Point(127, 122);
            this.txtContact.Name = "txtContact";
            this.txtContact.Size = new System.Drawing.Size(101, 21);
            this.txtContact.TabIndex = 5;
            // 
            // ContactNo
            // 
            this.ContactNo.AutoSize = true;
            this.ContactNo.Location = new System.Drawing.Point(28, 122);
            this.ContactNo.Name = "ContactNo";
            this.ContactNo.Size = new System.Drawing.Size(71, 15);
            this.ContactNo.TabIndex = 4;
            this.ContactNo.Text = "Contact No";
            // 
            // txtNic
            // 
            this.txtNic.Location = new System.Drawing.Point(127, 83);
            this.txtNic.Name = "txtNic";
            this.txtNic.Size = new System.Drawing.Size(101, 21);
            this.txtNic.TabIndex = 3;
            // 
            // NIC
            // 
            this.NIC.AutoSize = true;
            this.NIC.Location = new System.Drawing.Point(31, 83);
            this.NIC.Name = "NIC";
            this.NIC.Size = new System.Drawing.Size(29, 15);
            this.NIC.TabIndex = 2;
            this.NIC.Text = "NIC";
            // 
            // txtparent
            // 
            this.txtparent.Location = new System.Drawing.Point(127, 39);
            this.txtparent.Multiline = true;
            this.txtparent.Name = "txtparent";
            this.txtparent.Size = new System.Drawing.Size(313, 22);
            this.txtparent.TabIndex = 1;
            // 
            // ParentName
            // 
            this.ParentName.AutoSize = true;
            this.ParentName.Location = new System.Drawing.Point(28, 39);
            this.ParentName.Name = "ParentName";
            this.ParentName.Size = new System.Drawing.Size(84, 15);
            this.ParentName.TabIndex = 0;
            this.ParentName.Text = "Parent Name";
            // 
            // groupBox4
            // 
            this.groupBox4.BackColor = System.Drawing.Color.LightBlue;
            this.groupBox4.Controls.Add(this.txthome);
            this.groupBox4.Controls.Add(this.txtMobile);
            this.groupBox4.Controls.Add(this.HomePhone);
            this.groupBox4.Controls.Add(this.MobilePhone);
            this.groupBox4.Controls.Add(this.txtEmail);
            this.groupBox4.Controls.Add(this.Email);
            this.groupBox4.Controls.Add(this.txtAddrees);
            this.groupBox4.Controls.Add(this.Address);
            this.groupBox4.Location = new System.Drawing.Point(50, 231);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(474, 172);
            this.groupBox4.TabIndex = 5;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Contact Details";
            // 
            // txthome
            // 
            this.txthome.Location = new System.Drawing.Point(328, 131);
            this.txthome.Name = "txthome";
            this.txthome.Size = new System.Drawing.Size(110, 21);
            this.txthome.TabIndex = 5;
            // 
            // txtMobile
            // 
            this.txtMobile.Location = new System.Drawing.Point(127, 128);
            this.txtMobile.Name = "txtMobile";
            this.txtMobile.Size = new System.Drawing.Size(101, 21);
            this.txtMobile.TabIndex = 5;
            // 
            // HomePhone
            // 
            this.HomePhone.AutoSize = true;
            this.HomePhone.Location = new System.Drawing.Point(243, 134);
            this.HomePhone.Name = "HomePhone";
            this.HomePhone.Size = new System.Drawing.Size(79, 15);
            this.HomePhone.TabIndex = 4;
            this.HomePhone.Text = "Home Phone";
            // 
            // MobilePhone
            // 
            this.MobilePhone.AutoSize = true;
            this.MobilePhone.Location = new System.Drawing.Point(28, 128);
            this.MobilePhone.Name = "MobilePhone";
            this.MobilePhone.Size = new System.Drawing.Size(83, 15);
            this.MobilePhone.TabIndex = 4;
            this.MobilePhone.Text = "Mobile Phone";
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(127, 80);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(313, 21);
            this.txtEmail.TabIndex = 3;
            // 
            // Email
            // 
            this.Email.AutoSize = true;
            this.Email.Location = new System.Drawing.Point(31, 83);
            this.Email.Name = "Email";
            this.Email.Size = new System.Drawing.Size(42, 15);
            this.Email.TabIndex = 2;
            this.Email.Text = "Email\r\n";
            // 
            // txtAddrees
            // 
            this.txtAddrees.Location = new System.Drawing.Point(127, 36);
            this.txtAddrees.Multiline = true;
            this.txtAddrees.Name = "txtAddrees";
            this.txtAddrees.Size = new System.Drawing.Size(313, 33);
            this.txtAddrees.TabIndex = 1;
            // 
            // Address
            // 
            this.Address.AutoSize = true;
            this.Address.Location = new System.Drawing.Point(28, 39);
            this.Address.Name = "Address";
            this.Address.Size = new System.Drawing.Size(52, 15);
            this.Address.TabIndex = 0;
            this.Address.Text = "Address";
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.LightBlue;
            this.groupBox2.Controls.Add(this.radioButton2);
            this.groupBox2.Controls.Add(this.radioButton1);
            this.groupBox2.Controls.Add(this.dateTimePicker1);
            this.groupBox2.Controls.Add(this.txtlastname);
            this.groupBox2.Controls.Add(this.txtFirstname);
            this.groupBox2.Controls.Add(this.Gender);
            this.groupBox2.Controls.Add(this.DateofBirth);
            this.groupBox2.Controls.Add(this.LastName);
            this.groupBox2.Controls.Add(this.Firstname);
            this.groupBox2.Location = new System.Drawing.Point(50, 59);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(474, 166);
            this.groupBox2.TabIndex = 3;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Basic Details";
            // 
            // radioButton2
            // 
            this.radioButton2.AutoSize = true;
            this.radioButton2.Location = new System.Drawing.Point(332, 135);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new System.Drawing.Size(67, 19);
            this.radioButton2.TabIndex = 3;
            this.radioButton2.TabStop = true;
            this.radioButton2.Text = "Female\r\n";
            this.radioButton2.UseVisualStyleBackColor = true;
            // 
            // radioButton1
            // 
            this.radioButton1.AutoSize = true;
            this.radioButton1.Location = new System.Drawing.Point(129, 135);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(53, 19);
            this.radioButton1.TabIndex = 3;
            this.radioButton1.TabStop = true;
            this.radioButton1.Text = "Male";
            this.radioButton1.UseVisualStyleBackColor = true;
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(129, 99);
            this.dateTimePicker1.MinDate = new System.DateTime(2024, 9, 24, 23, 59, 59, 0);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(313, 21);
            this.dateTimePicker1.TabIndex = 2;
            this.dateTimePicker1.Value = new System.DateTime(2024, 9, 24, 23, 59, 59, 0);
            // 
            // txtlastname
            // 
            this.txtlastname.Location = new System.Drawing.Point(129, 72);
            this.txtlastname.Name = "txtlastname";
            this.txtlastname.Size = new System.Drawing.Size(313, 21);
            this.txtlastname.TabIndex = 1;
            // 
            // txtFirstname
            // 
            this.txtFirstname.Location = new System.Drawing.Point(129, 39);
            this.txtFirstname.Name = "txtFirstname";
            this.txtFirstname.Size = new System.Drawing.Size(313, 21);
            this.txtFirstname.TabIndex = 1;
            // 
            // Gender
            // 
            this.Gender.AutoSize = true;
            this.Gender.Location = new System.Drawing.Point(31, 135);
            this.Gender.Name = "Gender";
            this.Gender.Size = new System.Drawing.Size(49, 15);
            this.Gender.TabIndex = 0;
            this.Gender.Text = "Gender";
            // 
            // DateofBirth
            // 
            this.DateofBirth.AutoSize = true;
            this.DateofBirth.Location = new System.Drawing.Point(28, 99);
            this.DateofBirth.Name = "DateofBirth";
            this.DateofBirth.Size = new System.Drawing.Size(81, 15);
            this.DateofBirth.TabIndex = 0;
            this.DateofBirth.Text = "Date of Birth";
            // 
            // LastName
            // 
            this.LastName.AutoSize = true;
            this.LastName.Location = new System.Drawing.Point(28, 72);
            this.LastName.Name = "LastName";
            this.LastName.Size = new System.Drawing.Size(69, 15);
            this.LastName.TabIndex = 0;
            this.LastName.Text = "Last Name";
            // 
            // Firstname
            // 
            this.Firstname.AutoSize = true;
            this.Firstname.Location = new System.Drawing.Point(28, 39);
            this.Firstname.Name = "Firstname";
            this.Firstname.Size = new System.Drawing.Size(72, 15);
            this.Firstname.TabIndex = 0;
            this.Firstname.Text = "First Name";
            // 
            // Regno
            // 
            this.Regno.AutoSize = true;
            this.Regno.Font = new System.Drawing.Font("Georgia", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Regno.Location = new System.Drawing.Point(110, 30);
            this.Regno.Name = "Regno";
            this.Regno.Size = new System.Drawing.Size(47, 15);
            this.Regno.TabIndex = 1;
            this.Regno.Text = "Reg No";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Georgia", 17.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(227, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(211, 27);
            this.label1.TabIndex = 4;
            this.label1.Text = "Skills International\r\n";
            // 
            // linkLabel1
            // 
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.Location = new System.Drawing.Point(30, 17);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(40, 13);
            this.linkLabel1.TabIndex = 3;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "Logout";
            this.linkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            // 
            // linkLabel2
            // 
            this.linkLabel2.AutoSize = true;
            this.linkLabel2.Cursor = System.Windows.Forms.Cursors.Default;
            this.linkLabel2.Font = new System.Drawing.Font("Georgia", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkLabel2.Location = new System.Drawing.Point(538, 682);
            this.linkLabel2.Name = "linkLabel2";
            this.linkLabel2.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.linkLabel2.Size = new System.Drawing.Size(34, 14);
            this.linkLabel2.TabIndex = 9;
            this.linkLabel2.TabStop = true;
            this.linkLabel2.Text = "Back";
            this.linkLabel2.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel2_LinkClicked);
            // 
            // cmdRegNo
            // 
            this.cmdRegNo.FormattingEnabled = true;
            this.cmdRegNo.Location = new System.Drawing.Point(229, 22);
            this.cmdRegNo.Name = "cmdRegNo";
            this.cmdRegNo.Size = new System.Drawing.Size(143, 23);
            this.cmdRegNo.TabIndex = 8;
            this.cmdRegNo.SelectedIndexChanged += new System.EventHandler(this.cmdRegNo_SelectedIndexChanged_1);
            // 
            // Form4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(630, 706);
            this.Controls.Add(this.linkLabel2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.linkLabel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form4";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form4";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btndelet;
        private System.Windows.Forms.Button btnclear;
        private System.Windows.Forms.Button btnupdate;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox txtContact;
        private System.Windows.Forms.Label ContactNo;
        private System.Windows.Forms.TextBox txtNic;
        private System.Windows.Forms.Label NIC;
        private System.Windows.Forms.TextBox txtparent;
        private System.Windows.Forms.Label ParentName;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.TextBox txthome;
        private System.Windows.Forms.TextBox txtMobile;
        private System.Windows.Forms.Label HomePhone;
        private System.Windows.Forms.Label MobilePhone;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label Email;
        private System.Windows.Forms.TextBox txtAddrees;
        private System.Windows.Forms.Label Address;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton radioButton2;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.TextBox txtlastname;
        private System.Windows.Forms.TextBox txtFirstname;
        private System.Windows.Forms.Label Gender;
        private System.Windows.Forms.Label DateofBirth;
        private System.Windows.Forms.Label LastName;
        private System.Windows.Forms.Label Firstname;
        private System.Windows.Forms.Label Regno;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.LinkLabel linkLabel1;
        private System.Windows.Forms.LinkLabel linkLabel2;
        private System.Windows.Forms.ComboBox cmdRegNo;
    }
}