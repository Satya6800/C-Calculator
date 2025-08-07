using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SuperCalculator
{
    public partial class Form1 : Form
    {
        double num1,num2;
        string opertion;

        public Form1()
        {
            

            InitializeComponent();
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            if(lbldisplay.Text == "0")
            {
                lbldisplay.Text = "1";
            }
            else
            {
                lbldisplay.Text += "1";
            }
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            if (lbldisplay.Text == "0")
            {
                lbldisplay.Text = "2";
            }
            else
            {
                lbldisplay.Text += "2";
            }
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            if (lbldisplay.Text == "0")
            {
                lbldisplay.Text = "3";
            }
            else
            {
                lbldisplay.Text += "3";
            }
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            if (lbldisplay.Text == "0")
            {
                lbldisplay.Text = "4";
            }
            else
            {
                lbldisplay.Text += "4";
            }
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            if (lbldisplay.Text == "0")
            {
                lbldisplay.Text = "5";
            }
            else
            {
                lbldisplay.Text += "5";
            }
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            if (lbldisplay.Text == "0")
            {
                lbldisplay.Text = "6";
            }
            else
            {
                lbldisplay.Text += "6";
            }
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            if (lbldisplay.Text == "0")
            {
                lbldisplay.Text = "7";
            }
            else
            {
                lbldisplay.Text += "7";
            }
        }

        private void btn8_Click(object sender, EventArgs e)
        {

            if (lbldisplay.Text == "0")
            {
                lbldisplay.Text = "8";
            }
            else
            {
                lbldisplay.Text += "8";
            }
        }

        private void btn9_Click(object sender, EventArgs e)
        {

            if (lbldisplay.Text == "0")
            {
                lbldisplay.Text = "9";
            }
            else
            {
                lbldisplay.Text += "9";
            }
        }

        private void btn0_Click(object sender, EventArgs e)
        {

            if (lbldisplay.Text == "0")
            {
                lbldisplay.Text = "0";
            }
            else
            {
                lbldisplay.Text += "0";
            }
        }

        private void button18_Click(object sender, EventArgs e)
        {
            lbldisplay.Text = "0";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (lbldisplay.Text.Contains(".") == false)
            {
                lbldisplay.Text += ".";
            }
        }

        private void button19_Click(object sender, EventArgs e)
        {
            string display = lbldisplay.Text;
            if(display.Length == 1)
            {
                lbldisplay.Text = "0";
            }
            else
            {
                lbldisplay.Text = display.Remove(display.Length - 1, 1);
            }
            
        }

        private void button31_Click(object sender, EventArgs e)
        {
            double num = double.Parse(lbldisplay.Text);
            lbldisplay.Text = Math.Pow(num, 2).ToString();
        }

        private void button30_Click(object sender, EventArgs e)
        {
            double num = double.Parse(lbldisplay.Text);
            lbldisplay.Text = Math.Pow(num, 3).ToString();
        }

        private void button17_Click(object sender, EventArgs e)
        {
            num1 = double.Parse(lbldisplay.Text);
            lbldisplay.Text = "0";
            opertion = "+";
        }

        private void button16_Click(object sender, EventArgs e)
        {
            num1 = double.Parse(lbldisplay.Text);
            lbldisplay.Text = "0";
            opertion = "-";
        }

        private void button12_Click(object sender, EventArgs e)
        {
            num1 = double.Parse(lbldisplay.Text);
            lbldisplay.Text = "0";
            opertion = "x";
        }

        private void button8_Click(object sender, EventArgs e)
        {
            num1 = double.Parse(lbldisplay.Text);
            lbldisplay.Text = "0";
            opertion = "/";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            num1 = double.Parse(lbldisplay.Text);
            lbldisplay.Text = "0";
            opertion = "MOD";
        }

        private void button29_Click(object sender, EventArgs e)
        {
            num1 = double.Parse(lbldisplay.Text);
            lbldisplay.Text = "0";
            opertion = "xn";
        }

       

        private void button28_Click(object sender, EventArgs e)
        {
            num1 = double.Parse(lbldisplay.Text);
            lbldisplay.Text = "0";
            opertion = "nroot";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            num1 = double.Parse(lbldisplay.Text);
            lbldisplay.Text = "0";
            opertion = "1/x";
        }

        private void sinbtn_Click(object sender, EventArgs e)
        {
            double num = double.Parse(lbldisplay.Text);
            double rad = (num * Math.PI) / 180;
            lbldisplay.Text = Math.Sin(rad).ToString();
        }

        private void button25_Click(object sender, EventArgs e)
        {
            double num = double.Parse(lbldisplay.Text);
            double rad = (num * Math.PI) / 180;
            lbldisplay.Text = Math.Tan(rad).ToString();
        }

        private void button24_Click(object sender, EventArgs e)
        {
            double num = double.Parse(lbldisplay.Text);
            double rad = (num * Math.PI) / 180;
            lbldisplay.Text = (1 / Math.Tan(rad)).ToString();
        }

        private void cosbtn_Click(object sender, EventArgs e)
        {
            double num = double.Parse(lbldisplay.Text);
            double rad = (num * Math.PI) / 180;
            lbldisplay.Text = Math.Cos(rad).ToString();
        }

        private void btn3rersx_Click(object sender, EventArgs e)
        {
            num1 = double.Parse(lbldisplay.Text);
            lbldisplay.Text = "0";
            opertion = "3rootx";
        }

        private void btnrersx_Click(object sender, EventArgs e)
        {
            num1 = double.Parse(lbldisplay.Text);
            lbldisplay.Text = "0";
            opertion = "rootx";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            num2 = double.Parse(lbldisplay.Text);

            lbldisplay.Text = (num1 + num2).ToString();
            if(opertion == "+")
            {
                lbldisplay.Text = (num1 + num2).ToString();
            }
            else if (opertion == "-")
            {
               lbldisplay.Text = (num1 - num2).ToString();
            }
            else if(opertion == "x")
            {
                lbldisplay.Text = (num1 * num2).ToString();
            }
            else if (opertion == "/")
            {
                lbldisplay.Text = (num1 / num2).ToString();
            }
            else if (opertion == "MOD")
            {
                lbldisplay.Text = (num1 % num2).ToString();
            }
            else if(opertion == "nroot")
            {
                lbldisplay.Text = Math.Pow(num1, 1 / num2).ToString();
            }
            else if(opertion == "xn")
            {
               lbldisplay.Text = Math.Pow(num1,num2).ToString();
            }
            else if(opertion== "1/x")
            {
                lbldisplay.Text = Math.Pow(1, num1).ToString();
            }
            else if(opertion == "3rootx")
            {
                lbldisplay.Text = Math.Sqrt(num2).ToString();
            }
            else if (opertion == "rootx")
            {
                lbldisplay.Text = Math.Pow(1,1/num1).ToString();
            }

        }
    }
}
