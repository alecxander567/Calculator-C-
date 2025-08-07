namespace Calculator_App
{
    public partial class frmWindow : Form
    {

        string input = string.Empty;
        string operand1 = string.Empty;
        string operand2 = string.Empty;
        char operation;
        double result = 0.0;

        public frmWindow()
        {
            InitializeComponent();
        }
        private void frmWindow_Load(object sender, EventArgs e)
        {

        }
        private void btn1_Click(object sender, EventArgs e)
        {
            input += "1";
            txtDisplay.Text = input;
        }
        private void btn2_Click(object sender, EventArgs e)
        {
            input += "2";
            txtDisplay.Text = input;
        }
        private void btn3_Click(object sender, EventArgs e)
        {
            input += "3";
            txtDisplay.Text = input;
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            input += "4";
            txtDisplay.Text = input;
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            input += "5";
            txtDisplay.Text = input;
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            input += "6";
            txtDisplay.Text = input;
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            input += "7";
            txtDisplay.Text = input;
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            input += "8";
            txtDisplay.Text = input;
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            input += "9";
            txtDisplay.Text = input;
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            input += "0";
            txtDisplay.Text = input;
        }

        private void btnDot_Click(object sender, EventArgs e)
        {
            if (!input.Contains("."))
            {
                input += ".";
                txtDisplay.Text = input;
            }
        }

        private void btnPlus_Click(object sender, EventArgs e)
        {
            operand1 = input;
            operation = '+';
            input = string.Empty;
        }

        private void btnMinus_Click(object sender, EventArgs e)
        {
            operand1 = input;
            operation = '-';
            input = string.Empty;
        }

        private void btnTimes_Click(object sender, EventArgs e)
        {
            operand1 = input;
            operation = '*';
            input = string.Empty;
        }

        private void btnDivide_Click(object sender, EventArgs e)
        {
            operand1 = input;
            operation = '/';
            input = string.Empty;
        }

        private void btnResult_Click(object sender, EventArgs e)
        {
            operand2 = input;
            double num1, num2;
            double.TryParse(operand1, out num1);
            double.TryParse(operand2, out num2);

            switch (operation)
            {
                case '+':
                    result = num1 + num2;
                    break;
                case '-':
                    result = num1 - num2;
                    break;
                case '*':
                    result = num1 * num2;
                    break;
                case '/':
                    if (num2 != 0)
                        result = num1 / num2;
                    else
                    {
                        txtDisplay.Text = "Cannot divide by 0";
                        return;
                    }
                    break;
            }

            txtDisplay.Text = result.ToString();
            input = result.ToString();
        }

        private void Clear_Click(object sender, EventArgs e)
        {
            input = string.Empty;
            operand1 = string.Empty;
            operand2 = string.Empty;
            txtDisplay.Text = "";
        }
    }
}
