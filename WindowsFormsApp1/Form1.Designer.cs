namespace WindowsFormsApp1
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            this.DGVAllContacs = new System.Windows.Forms.DataGridView();
            this.CMEditDelete = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.Edit = new System.Windows.Forms.ToolStripMenuItem();
            this.Delete = new System.Windows.Forms.ToolStripMenuItem();
            this.AddContactbtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.DGVAllContacs)).BeginInit();
            this.CMEditDelete.SuspendLayout();
            this.SuspendLayout();
            // 
            // DGVAllContacs
            // 
            this.DGVAllContacs.AllowUserToAddRows = false;
            this.DGVAllContacs.AllowUserToDeleteRows = false;
            this.DGVAllContacs.AllowUserToOrderColumns = true;
            this.DGVAllContacs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGVAllContacs.ContextMenuStrip = this.CMEditDelete;
            this.DGVAllContacs.Location = new System.Drawing.Point(12, 136);
            this.DGVAllContacs.Name = "DGVAllContacs";
            this.DGVAllContacs.ReadOnly = true;
            this.DGVAllContacs.Size = new System.Drawing.Size(979, 408);
            this.DGVAllContacs.TabIndex = 0;
            this.DGVAllContacs.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // CMEditDelete
            // 
            this.CMEditDelete.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Edit,
            this.Delete});
            this.CMEditDelete.Name = "CMEditDelete";
            this.CMEditDelete.Size = new System.Drawing.Size(108, 48);
            // 
            // Edit
            // 
            this.Edit.Name = "Edit";
            this.Edit.Size = new System.Drawing.Size(107, 22);
            this.Edit.Text = "Edit";
            this.Edit.Click += new System.EventHandler(this.Edit_Click);
            // 
            // Delete
            // 
            this.Delete.Name = "Delete";
            this.Delete.Size = new System.Drawing.Size(107, 22);
            this.Delete.Text = "Delete";
            this.Delete.Click += new System.EventHandler(this.Delete_Click);
            // 
            // AddContactbtn
            // 
            this.AddContactbtn.Location = new System.Drawing.Point(765, 31);
            this.AddContactbtn.Name = "AddContactbtn";
            this.AddContactbtn.Size = new System.Drawing.Size(194, 66);
            this.AddContactbtn.TabIndex = 1;
            this.AddContactbtn.Text = "Add new Contact";
            this.AddContactbtn.UseVisualStyleBackColor = true;
            this.AddContactbtn.Click += new System.EventHandler(this.AddContactbtn_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1003, 578);
            this.Controls.Add(this.AddContactbtn);
            this.Controls.Add(this.DGVAllContacs);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DGVAllContacs)).EndInit();
            this.CMEditDelete.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView DGVAllContacs;
        private System.Windows.Forms.Button AddContactbtn;
        private System.Windows.Forms.ContextMenuStrip CMEditDelete;
        private System.Windows.Forms.ToolStripMenuItem Edit;
        private System.Windows.Forms.ToolStripMenuItem Delete;
    }
}

