namespace student_Result_calculator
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
            this.lblname = new System.Windows.Forms.Label();
            this.lbldatabase = new System.Windows.Forms.Label();
            this.lblprogramming = new System.Windows.Forms.Label();
            this.lblnetworking = new System.Windows.Forms.Label();
            this.txtnetwoking = new System.Windows.Forms.TextBox();
            this.txtdatabase = new System.Windows.Forms.TextBox();
            this.txtname = new System.Windows.Forms.TextBox();
            this.txtprogramming = new System.Windows.Forms.TextBox();
            this.btncalculate = new System.Windows.Forms.Button();
            this.lblstcs = new System.Windows.Forms.Label();
            this.lblmarks = new System.Windows.Forms.Label();
            this.lblgrd = new System.Windows.Forms.Label();
            this.lbltotal = new System.Windows.Forms.Label();
            this.lblaverage = new System.Windows.Forms.Label();
            this.lblavr = new System.Windows.Forms.Label();
            this.lblrstatus = new System.Windows.Forms.Label();
            this.lblgrade = new System.Windows.Forms.Label();
            this.lblstatus = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblname
            // 
            this.lblname.AutoSize = true;
            this.lblname.Location = new System.Drawing.Point(61, 30);
            this.lblname.Name = "lblname";
            this.lblname.Size = new System.Drawing.Size(134, 25);
            this.lblname.TabIndex = 0;
            this.lblname.Text = "studentName:";
            // 
            // lbldatabase
            // 
            this.lbldatabase.AutoSize = true;
            this.lbldatabase.Location = new System.Drawing.Point(40, 142);
            this.lbldatabase.Name = "lbldatabase";
            this.lbldatabase.Size = new System.Drawing.Size(160, 25);
            this.lbldatabase.TabIndex = 1;
            this.lbldatabase.Text = "Database marks:";
            // 
            // lblprogramming
            // 
            this.lblprogramming.AutoSize = true;
            this.lblprogramming.Location = new System.Drawing.Point(22, 84);
            this.lblprogramming.Name = "lblprogramming";
            this.lblprogramming.Size = new System.Drawing.Size(190, 25);
            this.lblprogramming.TabIndex = 2;
            this.lblprogramming.Text = "programming marks:";
            // 
            // lblnetworking
            // 
            this.lblnetworking.AutoSize = true;
            this.lblnetworking.Location = new System.Drawing.Point(27, 203);
            this.lblnetworking.Name = "lblnetworking";
            this.lblnetworking.Size = new System.Drawing.Size(173, 25);
            this.lblnetworking.TabIndex = 3;
            this.lblnetworking.Text = "Networking marks:";
            // 
            // txtnetwoking
            // 
            this.txtnetwoking.Location = new System.Drawing.Point(326, 194);
            this.txtnetwoking.Multiline = true;
            this.txtnetwoking.Name = "txtnetwoking";
            this.txtnetwoking.Size = new System.Drawing.Size(184, 34);
            this.txtnetwoking.TabIndex = 4;
            // 
            // txtdatabase
            // 
            this.txtdatabase.Location = new System.Drawing.Point(316, 139);
            this.txtdatabase.Multiline = true;
            this.txtdatabase.Name = "txtdatabase";
            this.txtdatabase.Size = new System.Drawing.Size(183, 25);
            this.txtdatabase.TabIndex = 5;
            // 
            // txtname
            // 
            this.txtname.Location = new System.Drawing.Point(314, 27);
            this.txtname.Multiline = true;
            this.txtname.Name = "txtname";
            this.txtname.Size = new System.Drawing.Size(181, 28);
            this.txtname.TabIndex = 6;
            // 
            // txtprogramming
            // 
            this.txtprogramming.Location = new System.Drawing.Point(316, 81);
            this.txtprogramming.Multiline = true;
            this.txtprogramming.Name = "txtprogramming";
            this.txtprogramming.Size = new System.Drawing.Size(181, 28);
            this.txtprogramming.TabIndex = 7;
            // 
            // btncalculate
            // 
            this.btncalculate.Location = new System.Drawing.Point(307, 250);
            this.btncalculate.Name = "btncalculate";
            this.btncalculate.Size = new System.Drawing.Size(198, 57);
            this.btncalculate.TabIndex = 8;
            this.btncalculate.Text = "calculate Result";
            this.btncalculate.UseVisualStyleBackColor = true;
            this.btncalculate.Click += new System.EventHandler(this.btncalculate_Click);
            // 
            // lblstcs
            // 
            this.lblstcs.AutoSize = true;
            this.lblstcs.Location = new System.Drawing.Point(19, 172);
            this.lblstcs.Name = "lblstcs";
            this.lblstcs.Size = new System.Drawing.Size(129, 25);
            this.lblstcs.TabIndex = 9;
            this.lblstcs.Text = "Result status:";
            // 
            // lblmarks
            // 
            this.lblmarks.AutoSize = true;
            this.lblmarks.Location = new System.Drawing.Point(21, 14);
            this.lblmarks.Name = "lblmarks";
            this.lblmarks.Size = new System.Drawing.Size(120, 25);
            this.lblmarks.TabIndex = 10;
            this.lblmarks.Text = "Total marks:";
            // 
            // lblgrd
            // 
            this.lblgrd.AutoSize = true;
            this.lblgrd.Location = new System.Drawing.Point(37, 112);
            this.lblgrd.Name = "lblgrd";
            this.lblgrd.Size = new System.Drawing.Size(72, 25);
            this.lblgrd.TabIndex = 11;
            this.lblgrd.Text = "Grade:";
            // 
            // lbltotal
            // 
            this.lbltotal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbltotal.Location = new System.Drawing.Point(263, 54);
            this.lbltotal.Name = "lbltotal";
            this.lbltotal.Size = new System.Drawing.Size(190, 34);
            this.lbltotal.TabIndex = 12;
            // 
            // lblaverage
            // 
            this.lblaverage.AutoEllipsis = true;
            this.lblaverage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblaverage.Location = new System.Drawing.Point(265, 0);
            this.lblaverage.Name = "lblaverage";
            this.lblaverage.Size = new System.Drawing.Size(188, 38);
            this.lblaverage.TabIndex = 13;
            this.lblaverage.Click += new System.EventHandler(this.lblaverage_Click);
            // 
            // lblavr
            // 
            this.lblavr.AutoSize = true;
            this.lblavr.Location = new System.Drawing.Point(37, 63);
            this.lblavr.Name = "lblavr";
            this.lblavr.Size = new System.Drawing.Size(92, 25);
            this.lblavr.TabIndex = 14;
            this.lblavr.Text = "Average:";
            // 
            // lblrstatus
            // 
            this.lblrstatus.Location = new System.Drawing.Point(217, 513);
            this.lblrstatus.Name = "lblrstatus";
            this.lblrstatus.Size = new System.Drawing.Size(192, 34);
            this.lblrstatus.TabIndex = 15;
            // 
            // lblgrade
            // 
            this.lblgrade.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblgrade.Location = new System.Drawing.Point(265, 111);
            this.lblgrade.Name = "lblgrade";
            this.lblgrade.Size = new System.Drawing.Size(190, 26);
            this.lblgrade.TabIndex = 16;
            // 
            // lblstatus
            // 
            this.lblstatus.AutoEllipsis = true;
            this.lblstatus.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblstatus.Location = new System.Drawing.Point(267, 159);
            this.lblstatus.Name = "lblstatus";
            this.lblstatus.Size = new System.Drawing.Size(188, 38);
            this.lblstatus.TabIndex = 17;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.panel1.Controls.Add(this.lblmarks);
            this.panel1.Controls.Add(this.lblgrade);
            this.panel1.Controls.Add(this.lbltotal);
            this.panel1.Controls.Add(this.lblaverage);
            this.panel1.Controls.Add(this.lblstatus);
            this.panel1.Controls.Add(this.lblavr);
            this.panel1.Controls.Add(this.lblgrd);
            this.panel1.Controls.Add(this.lblstcs);
            this.panel1.Location = new System.Drawing.Point(42, 341);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(633, 206);
            this.panel1.TabIndex = 18;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(942, 559);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.lblrstatus);
            this.Controls.Add(this.btncalculate);
            this.Controls.Add(this.txtprogramming);
            this.Controls.Add(this.txtname);
            this.Controls.Add(this.txtdatabase);
            this.Controls.Add(this.txtnetwoking);
            this.Controls.Add(this.lblnetworking);
            this.Controls.Add(this.lblprogramming);
            this.Controls.Add(this.lbldatabase);
            this.Controls.Add(this.lblname);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblname;
        private System.Windows.Forms.Label lbldatabase;
        private System.Windows.Forms.Label lblprogramming;
        private System.Windows.Forms.Label lblnetworking;
        private System.Windows.Forms.TextBox txtnetwoking;
        private System.Windows.Forms.TextBox txtdatabase;
        private System.Windows.Forms.TextBox txtname;
        private System.Windows.Forms.TextBox txtprogramming;
        private System.Windows.Forms.Button btncalculate;
        private System.Windows.Forms.Label lblstcs;
        private System.Windows.Forms.Label lblmarks;
        private System.Windows.Forms.Label lblgrd;
        private System.Windows.Forms.Label lbltotal;
        private System.Windows.Forms.Label lblaverage;
        private System.Windows.Forms.Label lblavr;
        private System.Windows.Forms.Label lblrstatus;
        private System.Windows.Forms.Label lblgrade;
        private System.Windows.Forms.Label lblstatus;
        private System.Windows.Forms.Panel panel1;
    }
}

