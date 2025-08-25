using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        int result;
        string operation = "";

        private object buttonLink;

        public Form1()
        {
            
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            CalField.Text += 1;
            recordField.Text += 1;
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            CalField.Text += 2;
            recordField.Text += 2;
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            CalField.Text += 3;
            recordField.Text += 3;
        }
        private void btn4_Click(object sender, EventArgs e)
        {
            CalField.Text += 4;
            recordField.Text += 4;
        }
        private void btn5_Click(object sender, EventArgs e)
        {
            CalField.Text += 5;
            recordField.Text += 5;
        }
        private void btn6_Click(object sender, EventArgs e)
        {
            CalField.Text += 6;
            recordField.Text += 6;
        }
        private void btn7_Click(object sender, EventArgs e)
        {
            CalField.Text += 7;
            recordField.Text += 7;
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            CalField.Text += 8;
            recordField.Text += 8;
        }
        private void btn9_Click(object sender, EventArgs e)
        {
            CalField.Text += 9;
            recordField.Text += 9;
        }
        private void btn0_Click(object sender, EventArgs e)
        {
            if (CalField.Text != "")
            {
                CalField.Text += "0";
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            CalField.Text = null;
            recordField.Text = null;
        }
        private void btnDiv_Click(object sender, EventArgs e)
        {
            recordField.Text += "/";

            int num = int.Parse(CalField.Text);
            operation = "divide";
            if (result == 0)
            {
                result = num;
            }
            else
            {
                result /= num;
            }
            CalField.Text = "";
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            recordField.Text += "+";

            int num = int.Parse(CalField.Text);
            operation = "add";
            if (result == 0)
            {
                result = num;
            }
            else
            {
                result += num;
            }
            CalField.Text = "";
        }

        private void btnMinus_Click(object sender, EventArgs e)
        {
            recordField.Text += "-";

            int num = int.Parse(CalField.Text);
            operation = "subtract";
            if (result == 0)
            {
                result = num;
            }
            else
            {
                result -= num;
            }
            CalField.Text = "";
        }

        private void btnMulti_Click(object sender, EventArgs e)
        {
            recordField.Text += "*";

            int num = int.Parse(CalField.Text);
            operation = "multiply";
            if (result == 0)
            {
                result = num;
            }
            else
            {
                result *= num;
            }
            CalField.Text = "";
        }
        private void recordField_Click(object sender, EventArgs e)
        {

        }
        private void btnEqual_Click(object sender, EventArgs e)
        {
            switch (operation)
            {
                case "add":
                    result += int.Parse(CalField.Text);
                    break;
                case "subtract":
                    result -= int.Parse(CalField.Text);
                    break;
                case "multiply":
                    result *= int.Parse(CalField.Text);
                    break;
                case "divide":
                    result /= int.Parse(CalField.Text);
                    break;
                default:
                    break;
            }
            CalField.Text = result.ToString();
            result = 0;
        }

        private void CalField_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
