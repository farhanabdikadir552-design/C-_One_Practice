using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace bmicalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btncalculate_Click(object sender, EventArgs e)
        {
            double weight, height;

            string w = txtWeight.Text.Trim();
            string h = txtHeight.Text.Trim().Replace(',', '.');

            if (!double.TryParse(w,
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out weight) ||
                !double.TryParse(h,
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out height))
            {
                MessageBox.Show("Please enter valid numbers!");
                return;
            }

            if (weight <= 0 || height <= 0)
            {
                MessageBox.Show("Weight and height must be greater than zero!");
                return;
            }

            double bmi = weight / (height * height);

            MessageBox.Show("Your BMI is: " + bmi.ToString("F2"));
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            txtWeight.Clear();
            txtHeight.Clear();

            txtWeight.Focus();
        }

        private void btnexit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
    }
    

