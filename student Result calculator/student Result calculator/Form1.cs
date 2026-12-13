using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace student_Result_calculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void lblaverage_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btncalculate_Click(object sender, EventArgs e)
        {
            // creat variable 
            string name;
            double programming, Database, Networking;
            //reading Names
            name = txtname.Text;
            //checking variable names is empty
            if (name == "")
            {
                MessageBox.Show("magca soo gali");
                return;
            }

            if (!char.IsUpper(name[0]) ||
                !name.All(c => char.IsLetter(c) || c == ' '))
            {
                MessageBox.Show("magac waa inu ka bilwada capital letter iyo xarafa bas inla sogaliya");
                return;
            }
            try
            {
                //reading other input ==data conversition prase
                programming = double.Parse(txtprogramming.Text);
                Database = double.Parse(txtdatabase.Text);
                Networking = double.Parse(txtnetwoking.Text);

                //checking validation marks
                if (!validation(programming, Database, Networking))
                {

             

                    double sums = sum(programming, Database, Networking);
                    lbltotal.Text = sums.ToString();
                    //double averages=averagee(programming,database,networking);
                    double avg = Average(sums);
                    lblaverage.Text = avg.ToString("f2");
                    //calculate grade string grade=grades(avg);
                    string grade = grades(avg);
                    lblgrade.Text = grade;
                    lblstcs.Text = lblstatus.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                MessageBox.Show("marks waxa la ogala yahay double");
            }
        }
        // creat metho
        // validation method == checking(marks>0<100)

        public bool validation(double p, double d, double n)
        {
            //making Decision 
            if (p > 0 || p <= 100 && d > 0 || d <= 100 && n > 0 || n <= 100) ;
            {
                return false;
            }
            return true;
        }

        //creat function using sum of marks
        public double sum(double p, double d, double n)
        {
            // creat local variable to store the sum values
            double sum = p + d + n;
            return sum;
        }
        //creat function to calculate the average
        public double Average(double total)
        {
            double Average = total / 3.0;
            return Average;
        }
        //calculate the grade
        public string grades(double grades)
        {

            if (grades >= 90)
            {
                return "A";
            }
            else if (grades >= 50)
            {
                return "pass";
            }
            else
            {
                return "fail";
            }

        }
        public string Resultstatus(double avg)
        {
            if (avg >= 50)
                return "pass";
            else
                return "fail";

        }
    }
}

    
