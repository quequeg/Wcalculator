using System.Data;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Wcalculator
{
    public partial class Form1 : Form
    {
        decimal nums;
        string fhc;
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (fhc == "%")
            {
                nums = nums - (nums / decimal.Parse(textBox2.Text)) * decimal.Parse(textBox2.Text);
            }
            else if(fhc == "1/x")
            {
                nums = 1/decimal.Parse(textBox2.Text);
            }
            else if( fhc == "x²")
            {
                nums = decimal.Parse(textBox2.Text)*decimal.Parse(textBox2.Text);
            }
            else if(fhc == "/")
            {
                nums = nums / decimal.Parse(textBox2.Text);
            }
            else if (fhc == "*")
            {
                nums = nums * decimal.Parse(textBox2.Text);
            }
            else if (fhc == "+")
            {
                nums = nums + decimal.Parse(textBox2.Text);
            }
            else if (fhc == "-")
            {
                nums = nums - decimal.Parse(textBox2.Text);
            }
            else
            {
                nums = decimal.Parse(textBox2.Text);
            }
            textBox2.Text = null;
            fhc = "%";
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (fhc == "%")
            {
                nums = nums - (nums / decimal.Parse(textBox2.Text)) * decimal.Parse(textBox2.Text);
            }
            else if (fhc == "/")
            {
                nums = nums / decimal.Parse(textBox2.Text);
            }
            else if (fhc == "*")
            {
                nums = nums * decimal.Parse(textBox2.Text);
            }
            else if (fhc == "+")
            {
                nums = nums + decimal.Parse(textBox2.Text);
            }
            else if (fhc == "-")
            {
                nums = nums - decimal.Parse(textBox2.Text);
            }
            else
            {
                nums = decimal.Parse(textBox2.Text);
            }
            textBox2.Text = null;
            fhc = "/";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox2.Clear();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {
            textBox2.Text += button9.Text;
        }

        private void button10_Click(object sender, EventArgs e)
        {
            textBox2.Text += button10.Text;
        }

        private void button11_Click(object sender, EventArgs e)
        {
            textBox2.Text += button11.Text;
        }

        private void button21_Click(object sender, EventArgs e)
        {
            if (fhc == "%")
            {
                nums = nums - (nums / decimal.Parse(textBox2.Text)) * decimal.Parse(textBox2.Text);
            }
            else if (fhc == "1/x")
            {
                nums = 1 / decimal.Parse(textBox2.Text);
            }
            else if (fhc == "x²")
            {
                nums = decimal.Parse(textBox2.Text) * decimal.Parse(textBox2.Text);
            }
            else if (fhc == "/")
            {
                nums = nums / decimal.Parse(textBox2.Text);
            }
            else if (fhc == "*")
            {
                nums = nums * decimal.Parse(textBox2.Text);
            }
            else if (fhc == "+")
            {
                nums = nums + decimal.Parse(textBox2.Text);
            }
            else if (fhc == "-")
            {
                nums = nums - decimal.Parse(textBox2.Text);
            }
            else
            {
                nums = decimal.Parse(textBox2.Text);
            }
            textBox2.Text = null;
            fhc = "*";
        }

        private void button12_Click(object sender, EventArgs e)
        {
            textBox2.Text += button12.Text;
        }

        private void button13_Click(object sender, EventArgs e)
        {
            textBox2.Text += button13.Text;
        }

        private void button14_Click(object sender, EventArgs e)
        {
            textBox2.Text += button14.Text;
        }

        private void button22_Click(object sender, EventArgs e)
        {
            if (fhc == "%")
            {
                nums = nums - (nums / decimal.Parse(textBox2.Text)) * decimal.Parse(textBox2.Text);
            }
            else if (fhc == "1/x")
            {
                nums = 1 / decimal.Parse(textBox2.Text);
            }
            else if (fhc == "x²")
            {
                nums = decimal.Parse(textBox2.Text) * decimal.Parse(textBox2.Text);
            }
            else if (fhc == "/")
            {
                nums = nums / decimal.Parse(textBox2.Text);
            }
            else if (fhc == "*")
            {
                nums = nums * decimal.Parse(textBox2.Text);
            }
            else if (fhc == "+")
            {
                nums = nums + decimal.Parse(textBox2.Text);
            }
            else if (fhc == "-")
            {
                nums = nums - decimal.Parse(textBox2.Text);
            }
            else
            {
                nums = decimal.Parse(textBox2.Text);
            }
            textBox2.Text = null;
            fhc = "+";
        }

        private void button15_Click(object sender, EventArgs e)
        {
            textBox2.Text += button15.Text;
        }

        private void button16_Click(object sender, EventArgs e)
        {
            textBox2.Text += button16.Text;
        }

        private void button17_Click(object sender, EventArgs e)
        {
            textBox2.Text += button17.Text;
        }

        private void button23_Click(object sender, EventArgs e)
        {
            if (fhc == "%")
            {
                nums = nums - (nums / decimal.Parse(textBox2.Text)) * decimal.Parse(textBox2.Text);
            }
            else if (fhc == "1/x")
            {
                nums = 1 / decimal.Parse(textBox2.Text);
            }
            else if (fhc == "x²")
            {
                nums = decimal.Parse(textBox2.Text) * decimal.Parse(textBox2.Text);
            }
            else if (fhc == "/")
            {
                nums = nums / decimal.Parse(textBox2.Text);
            }
            else if (fhc == "*")
            {
                nums = nums * decimal.Parse(textBox2.Text);
            }
            else if (fhc == "+")
            {
                nums = nums + decimal.Parse(textBox2.Text);
            }
            else if (fhc == "-")
            {
                nums = nums - decimal.Parse(textBox2.Text);
            }
            else
            {
                nums = decimal.Parse(textBox2.Text);
            }
            textBox2.Text = null;
            fhc = "-";
        }

        private void button18_Click(object sender, EventArgs e)
        {
            textBox2.Text += button18.Text;
        }

        private void button20_Click(object sender, EventArgs e)
        {
            textBox2.Text += button20.Text;
        }

        private void button24_Click(object sender, EventArgs e)
        {
            if (fhc == "%")
            {
                nums = nums - (nums / decimal.Parse(textBox2.Text)) * decimal.Parse(textBox2.Text);
            }
            else if (fhc == "1/x")
            {
                nums = 1 / decimal.Parse(textBox2.Text);
            }
            else if (fhc == "x²")
            {
                nums = decimal.Parse(textBox2.Text) * decimal.Parse(textBox2.Text);
            }
            else if (fhc == "/")
            {
                nums = nums / decimal.Parse(textBox2.Text);
            }
            else if (fhc == "*")
            {
                nums = nums * decimal.Parse(textBox2.Text);
            }
            else if (fhc == "+")
            {
                nums = nums + decimal.Parse(textBox2.Text);
            }
            else if (fhc == "-")
            {
                nums = nums - decimal.Parse(textBox2.Text);
            }
            else
            {
                nums = decimal.Parse(textBox2.Text);
            }
            textBox2.Text = nums.ToString();
            nums = 0;
            fhc = "";
        }
    }
}
