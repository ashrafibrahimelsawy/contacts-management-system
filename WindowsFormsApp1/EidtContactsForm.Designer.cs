namespace WindowsFormsApp1
{
    partial class EidtContactsForm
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
            this.Editlabel = new System.Windows.Forms.Label();
            this.Idlabel = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.idlabel2 = new System.Windows.Forms.Label();
            this.FIrstname = new System.Windows.Forms.Label();
            this.Phone = new System.Windows.Forms.Label();
            this.Email = new System.Windows.Forms.Label();
            this.Lastname = new System.Windows.Forms.Label();
            this.DAteofbirth = new System.Windows.Forms.Label();
            this.Adress = new System.Windows.Forms.Label();
            this.Country = new System.Windows.Forms.Label();
            this.Firstnamebox = new System.Windows.Forms.TextBox();
            this.LastNameBox = new System.Windows.Forms.TextBox();
            this.Emailbox = new System.Windows.Forms.TextBox();
            this.Phonebox = new System.Windows.Forms.TextBox();
            this.Dataofbirthpicker = new System.Windows.Forms.DateTimePicker();
            this.Addressbox = new System.Windows.Forms.TextBox();
            this.CbCountry = new System.Windows.Forms.ComboBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Editlabel
            // 
            this.Editlabel.AutoSize = true;
            this.Editlabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Editlabel.Location = new System.Drawing.Point(75, 34);
            this.Editlabel.Name = "Editlabel";
            this.Editlabel.Size = new System.Drawing.Size(151, 25);
            this.Editlabel.TabIndex = 0;
            this.Editlabel.Text = "Edit contact Id =";
            // 
            // Idlabel
            // 
            this.Idlabel.AutoSize = true;
            this.Idlabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Idlabel.Location = new System.Drawing.Point(232, 35);
            this.Idlabel.Name = "Idlabel";
            this.Idlabel.Size = new System.Drawing.Size(60, 24);
            this.Idlabel.TabIndex = 1;
            this.Idlabel.Text = "label1";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 100);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(113, 25);
            this.label1.TabIndex = 2;
            this.label1.Text = "contact Id =";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // idlabel2
            // 
            this.idlabel2.AutoSize = true;
            this.idlabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.idlabel2.Location = new System.Drawing.Point(131, 101);
            this.idlabel2.Name = "idlabel2";
            this.idlabel2.Size = new System.Drawing.Size(60, 24);
            this.idlabel2.TabIndex = 3;
            this.idlabel2.Text = "label1";
            // 
            // FIrstname
            // 
            this.FIrstname.AutoSize = true;
            this.FIrstname.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FIrstname.Location = new System.Drawing.Point(19, 150);
            this.FIrstname.Name = "FIrstname";
            this.FIrstname.Size = new System.Drawing.Size(106, 25);
            this.FIrstname.TabIndex = 4;
            this.FIrstname.Text = "First Name";
            this.FIrstname.Click += new System.EventHandler(this.label2_Click);
            // 
            // Phone
            // 
            this.Phone.AutoSize = true;
            this.Phone.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Phone.Location = new System.Drawing.Point(19, 278);
            this.Phone.Name = "Phone";
            this.Phone.Size = new System.Drawing.Size(69, 25);
            this.Phone.TabIndex = 5;
            this.Phone.Text = "Phone";
            // 
            // Email
            // 
            this.Email.AutoSize = true;
            this.Email.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Email.Location = new System.Drawing.Point(19, 233);
            this.Email.Name = "Email";
            this.Email.Size = new System.Drawing.Size(60, 25);
            this.Email.TabIndex = 6;
            this.Email.Text = "Email";
            // 
            // Lastname
            // 
            this.Lastname.AutoSize = true;
            this.Lastname.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lastname.Location = new System.Drawing.Point(19, 188);
            this.Lastname.Name = "Lastname";
            this.Lastname.Size = new System.Drawing.Size(106, 25);
            this.Lastname.TabIndex = 7;
            this.Lastname.Text = "Last Name";
            // 
            // DAteofbirth
            // 
            this.DAteofbirth.AutoSize = true;
            this.DAteofbirth.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DAteofbirth.Location = new System.Drawing.Point(19, 327);
            this.DAteofbirth.Name = "DAteofbirth";
            this.DAteofbirth.Size = new System.Drawing.Size(123, 25);
            this.DAteofbirth.TabIndex = 8;
            this.DAteofbirth.Text = "Date Of Birth";
            // 
            // Adress
            // 
            this.Adress.AutoSize = true;
            this.Adress.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Adress.Location = new System.Drawing.Point(19, 412);
            this.Adress.Name = "Adress";
            this.Adress.Size = new System.Drawing.Size(74, 25);
            this.Adress.TabIndex = 9;
            this.Adress.Text = "Adress";
            // 
            // Country
            // 
            this.Country.AutoSize = true;
            this.Country.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Country.Location = new System.Drawing.Point(19, 375);
            this.Country.Name = "Country";
            this.Country.Size = new System.Drawing.Size(81, 25);
            this.Country.TabIndex = 10;
            this.Country.Text = "Country";
            // 
            // Firstnamebox
            // 
            this.Firstnamebox.Location = new System.Drawing.Point(139, 156);
            this.Firstnamebox.Name = "Firstnamebox";
            this.Firstnamebox.Size = new System.Drawing.Size(135, 20);
            this.Firstnamebox.TabIndex = 11;
            // 
            // LastNameBox
            // 
            this.LastNameBox.Location = new System.Drawing.Point(139, 193);
            this.LastNameBox.Name = "LastNameBox";
            this.LastNameBox.Size = new System.Drawing.Size(135, 20);
            this.LastNameBox.TabIndex = 12;
            // 
            // Emailbox
            // 
            this.Emailbox.Location = new System.Drawing.Point(139, 238);
            this.Emailbox.Name = "Emailbox";
            this.Emailbox.Size = new System.Drawing.Size(135, 20);
            this.Emailbox.TabIndex = 13;
            // 
            // Phonebox
            // 
            this.Phonebox.Location = new System.Drawing.Point(139, 278);
            this.Phonebox.Name = "Phonebox";
            this.Phonebox.Size = new System.Drawing.Size(135, 20);
            this.Phonebox.TabIndex = 14;
            // 
            // Dataofbirthpicker
            // 
            this.Dataofbirthpicker.Location = new System.Drawing.Point(139, 330);
            this.Dataofbirthpicker.Name = "Dataofbirthpicker";
            this.Dataofbirthpicker.Size = new System.Drawing.Size(200, 20);
            this.Dataofbirthpicker.TabIndex = 15;
            // 
            // Addressbox
            // 
            this.Addressbox.Location = new System.Drawing.Point(99, 417);
            this.Addressbox.Name = "Addressbox";
            this.Addressbox.Size = new System.Drawing.Size(205, 20);
            this.Addressbox.TabIndex = 17;
            // 
            // CbCountry
            // 
            this.CbCountry.FormattingEnabled = true;
            this.CbCountry.Location = new System.Drawing.Point(118, 375);
            this.CbCountry.Name = "CbCountry";
            this.CbCountry.Size = new System.Drawing.Size(195, 21);
            this.CbCountry.TabIndex = 19;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(84, 473);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(141, 68);
            this.btnClose.TabIndex = 20;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(277, 473);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(141, 68);
            this.btnSave.TabIndex = 21;
            this.btnSave.Text = "save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // EidtContactsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(534, 573);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.CbCountry);
            this.Controls.Add(this.Addressbox);
            this.Controls.Add(this.Dataofbirthpicker);
            this.Controls.Add(this.Phonebox);
            this.Controls.Add(this.Emailbox);
            this.Controls.Add(this.LastNameBox);
            this.Controls.Add(this.Firstnamebox);
            this.Controls.Add(this.Country);
            this.Controls.Add(this.Adress);
            this.Controls.Add(this.DAteofbirth);
            this.Controls.Add(this.Lastname);
            this.Controls.Add(this.Email);
            this.Controls.Add(this.Phone);
            this.Controls.Add(this.FIrstname);
            this.Controls.Add(this.idlabel2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Idlabel);
            this.Controls.Add(this.Editlabel);
            this.Name = "EidtContactsForm";
            this.Text = "EidtContactsForm";
            this.Load += new System.EventHandler(this.EidtContactsForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Editlabel;
        private System.Windows.Forms.Label Idlabel;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label idlabel2;
        private System.Windows.Forms.Label FIrstname;
        private System.Windows.Forms.Label Phone;
        private System.Windows.Forms.Label Email;
        private System.Windows.Forms.Label Lastname;
        private System.Windows.Forms.Label DAteofbirth;
        private System.Windows.Forms.Label Adress;
        private System.Windows.Forms.Label Country;
        private System.Windows.Forms.TextBox Firstnamebox;
        private System.Windows.Forms.TextBox LastNameBox;
        private System.Windows.Forms.TextBox Emailbox;
        private System.Windows.Forms.TextBox Phonebox;
        private System.Windows.Forms.DateTimePicker Dataofbirthpicker;
        private System.Windows.Forms.TextBox Addressbox;
        private System.Windows.Forms.ComboBox CbCountry;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnSave;
    }
}