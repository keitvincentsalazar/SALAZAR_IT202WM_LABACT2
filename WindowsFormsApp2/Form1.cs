using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {
            
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            

        }

        private void button2_Click(object sender, EventArgs e)
        {
            double num1, num2, num3, num4, num5;
            double.TryParse(textBox1.Text, out num1);
            double.TryParse(textBox2.Text, out num2);
            double.TryParse(textBox3.Text, out num3);
            double.TryParse(textBox4.Text, out num4);
            double.TryParse(textBox5.Text, out num5);

            double max = Math.Max(Math.Max(Math.Max(Math.Max(num1, num2), num3), num4), num5);
            double min = Math.Min(Math.Min(Math.Min(Math.Min(num1, num2), num3), num4), num5);
            double maxAbs1 = Math.Abs(num1);
            double maxAbs2 = Math.Abs(num2);
            double maxAbs3 = Math.Abs(num3);
            double maxAbs4 = Math.Abs(num4);
            double maxAbs5 = Math.Abs(num5);
            double sqrt = Math.Sqrt(num1);
            double sqrt2 = Math.Sqrt(num2);
            double sqrt3 = Math.Sqrt(num3);
            double sqrt4 = Math.Sqrt(num4);
            double sqrt5 = Math.Sqrt(num5);
            double floor = Math.Floor(num1);
            double floor2 = Math.Floor(num2);
            double floor3 = Math.Floor(num3);
            double floor4 = Math.Floor(num4);
            double floor5 = Math.Floor(num5);


            MessageBox.Show($"\nThe absolute value is {maxAbs1}, {maxAbs2}, {maxAbs3}, {maxAbs4}, {maxAbs5}" +
                            $"\nThe square root value is {sqrt:F2}, {sqrt2:F2},{sqrt3:F2},{sqrt4:F2},{sqrt5:F2}" +
                            $"\nThe floor value is {floor}, {floor2},{floor3},{floor4},{floor5}" +
                            $"The maximum value is {max}" +
                            $"\nThe minimum value is {min}");





            }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox1.Focus();
        }
    }
}
