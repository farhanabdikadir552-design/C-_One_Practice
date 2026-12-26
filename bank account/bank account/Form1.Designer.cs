namespace bank_account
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
            this.lblid = new System.Windows.Forms.Label();
            this.lbldeposit = new System.Windows.Forms.Label();
            this.lblname = new System.Windows.Forms.Label();
            this.lbldatecreated = new System.Windows.Forms.Label();
            this.txtaccountid = new System.Windows.Forms.TextBox();
            this.txtname = new System.Windows.Forms.TextBox();
            this.txtdeposit = new System.Windows.Forms.TextBox();
            this.txtdatecreated = new System.Windows.Forms.TextBox();
            this.btnsave = new System.Windows.Forms.Button();
            this.btnupdate = new System.Windows.Forms.Button();
            this.btndelete = new System.Windows.Forms.Button();
            this.btnclear = new System.Windows.Forms.Button();
            this.lbltotalcount = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.lbltotal = new System.Windows.Forms.Label();
            this.btnread = new System.Windows.Forms.Button();
            this.btntotalcount = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblid
            // 
            this.lblid.AutoSize = true;
            this.lblid.Location = new System.Drawing.Point(62, 36);
            this.lblid.Name = "lblid";
            this.lblid.Size = new System.Drawing.Size(82, 20);
            this.lblid.TabIndex = 0;
            this.lblid.Text = "account id";
            // 
            // lbldeposit
            // 
            this.lbldeposit.AutoSize = true;
            this.lbldeposit.Location = new System.Drawing.Point(62, 135);
            this.lbldeposit.Name = "lbldeposit";
            this.lbldeposit.Size = new System.Drawing.Size(61, 20);
            this.lbldeposit.TabIndex = 1;
            this.lbldeposit.Text = "deposit";
            // 
            // lblname
            // 
            this.lblname.AutoSize = true;
            this.lblname.Location = new System.Drawing.Point(484, 36);
            this.lblname.Name = "lblname";
            this.lblname.Size = new System.Drawing.Size(110, 20);
            this.lblname.TabIndex = 2;
            this.lblname.Text = "account name";
            // 
            // lbldatecreated
            // 
            this.lbldatecreated.AutoSize = true;
            this.lbldatecreated.Location = new System.Drawing.Point(495, 126);
            this.lbldatecreated.Name = "lbldatecreated";
            this.lbldatecreated.Size = new System.Drawing.Size(99, 20);
            this.lbldatecreated.TabIndex = 3;
            this.lbldatecreated.Text = "date created";
            // 
            // txtaccountid
            // 
            this.txtaccountid.Location = new System.Drawing.Point(198, 29);
            this.txtaccountid.Name = "txtaccountid";
            this.txtaccountid.Size = new System.Drawing.Size(243, 26);
            this.txtaccountid.TabIndex = 4;
            // 
            // txtname
            // 
            this.txtname.Location = new System.Drawing.Point(631, 30);
            this.txtname.Name = "txtname";
            this.txtname.Size = new System.Drawing.Size(243, 26);
            this.txtname.TabIndex = 5;
            // 
            // txtdeposit
            // 
            this.txtdeposit.Location = new System.Drawing.Point(198, 132);
            this.txtdeposit.Name = "txtdeposit";
            this.txtdeposit.Size = new System.Drawing.Size(243, 26);
            this.txtdeposit.TabIndex = 6;
            // 
            // txtdatecreated
            // 
            this.txtdatecreated.Location = new System.Drawing.Point(631, 120);
            this.txtdatecreated.Name = "txtdatecreated";
            this.txtdatecreated.Size = new System.Drawing.Size(243, 26);
            this.txtdatecreated.TabIndex = 7;
            // 
            // btnsave
            // 
            this.btnsave.Location = new System.Drawing.Point(33, 213);
            this.btnsave.Name = "btnsave";
            this.btnsave.Size = new System.Drawing.Size(111, 53);
            this.btnsave.TabIndex = 8;
            this.btnsave.Text = "save";
            this.btnsave.UseVisualStyleBackColor = true;
            this.btnsave.Click += new System.EventHandler(this.btnsave_Click);
            // 
            // btnupdate
            // 
            this.btnupdate.Location = new System.Drawing.Point(174, 213);
            this.btnupdate.Name = "btnupdate";
            this.btnupdate.Size = new System.Drawing.Size(111, 53);
            this.btnupdate.TabIndex = 9;
            this.btnupdate.Text = "update";
            this.btnupdate.UseVisualStyleBackColor = true;
            this.btnupdate.Click += new System.EventHandler(this.btnupdate_Click);
            // 
            // btndelete
            // 
            this.btndelete.Location = new System.Drawing.Point(346, 213);
            this.btndelete.Name = "btndelete";
            this.btndelete.Size = new System.Drawing.Size(111, 53);
            this.btndelete.TabIndex = 10;
            this.btndelete.Text = "delete";
            this.btndelete.UseVisualStyleBackColor = true;
            this.btndelete.Click += new System.EventHandler(this.btndelete_Click);
            // 
            // btnclear
            // 
            this.btnclear.Location = new System.Drawing.Point(512, 213);
            this.btnclear.Name = "btnclear";
            this.btnclear.Size = new System.Drawing.Size(111, 53);
            this.btnclear.TabIndex = 11;
            this.btnclear.Text = "clear";
            this.btnclear.UseVisualStyleBackColor = true;
            this.btnclear.Click += new System.EventHandler(this.btnclear_Click);
            // 
            // lbltotalcount
            // 
            this.lbltotalcount.AutoSize = true;
            this.lbltotalcount.Location = new System.Drawing.Point(834, 229);
            this.lbltotalcount.Name = "lbltotalcount";
            this.lbltotalcount.Size = new System.Drawing.Size(0, 20);
            this.lbltotalcount.TabIndex = 13;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(33, 303);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 62;
            this.dataGridView1.RowTemplate.Height = 28;
            this.dataGridView1.Size = new System.Drawing.Size(970, 306);
            this.dataGridView1.TabIndex = 14;
            // 
            // lbltotal
            // 
            this.lbltotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbltotal.Location = new System.Drawing.Point(799, 213);
            this.lbltotal.Name = "lbltotal";
            this.lbltotal.Size = new System.Drawing.Size(204, 57);
            this.lbltotal.TabIndex = 15;
            // 
            // btnread
            // 
            this.btnread.Location = new System.Drawing.Point(896, 71);
            this.btnread.Name = "btnread";
            this.btnread.Size = new System.Drawing.Size(136, 48);
            this.btnread.TabIndex = 16;
            this.btnread.Text = "Read";
            this.btnread.UseVisualStyleBackColor = true;
            this.btnread.Click += new System.EventHandler(this.btnread_Click_1);
            // 
            // btntotalcount
            // 
            this.btntotalcount.Location = new System.Drawing.Point(665, 213);
            this.btntotalcount.Name = "btntotalcount";
            this.btntotalcount.Size = new System.Drawing.Size(111, 53);
            this.btntotalcount.TabIndex = 12;
            this.btntotalcount.Text = "total count";
            this.btntotalcount.UseVisualStyleBackColor = true;
            this.btntotalcount.Click += new System.EventHandler(this.btntotalcount_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1044, 621);
            this.Controls.Add(this.btnread);
            this.Controls.Add(this.lbltotal);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.lbltotalcount);
            this.Controls.Add(this.btntotalcount);
            this.Controls.Add(this.btnclear);
            this.Controls.Add(this.btndelete);
            this.Controls.Add(this.btnupdate);
            this.Controls.Add(this.btnsave);
            this.Controls.Add(this.txtdatecreated);
            this.Controls.Add(this.txtdeposit);
            this.Controls.Add(this.txtname);
            this.Controls.Add(this.txtaccountid);
            this.Controls.Add(this.lbldatecreated);
            this.Controls.Add(this.lblname);
            this.Controls.Add(this.lbldeposit);
            this.Controls.Add(this.lblid);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblid;
        private System.Windows.Forms.Label lbldeposit;
        private System.Windows.Forms.Label lblname;
        private System.Windows.Forms.Label lbldatecreated;
        private System.Windows.Forms.TextBox txtaccountid;
        private System.Windows.Forms.TextBox txtname;
        private System.Windows.Forms.TextBox txtdeposit;
        private System.Windows.Forms.TextBox txtdatecreated;
        private System.Windows.Forms.Button btnsave;
        private System.Windows.Forms.Button btnupdate;
        private System.Windows.Forms.Button btndelete;
        private System.Windows.Forms.Button btnclear;
        private System.Windows.Forms.Label lbltotalcount;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label lbltotal;
        private System.Windows.Forms.Button btnread;
        private System.Windows.Forms.Button btntotalcount;
    }
}

