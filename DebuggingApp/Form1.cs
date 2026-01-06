using System;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace DebuggingApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            findTheQuotient();
        }

        private void findTheQuotient()
        {
            //  Example #1
            //int number1     = int.Parse(txtNumber1.Text);
            //int number2     = int.Parse(txtNumber2.Text);
            //double quotient = (double)number1 / (double)number2;

            //MessageBox.Show("The value of number1 is: " +
            //             number1.ToString() + "\n" +
            //             "The value of number2 is: " +
            //             number2.ToString() + "\n" +
            //             "The quotient is: " +
            //             quotient.ToString("f2"),
            //             "PRINTING PROGRAM VALUES",
            //             MessageBoxButtons.OK,
            //             MessageBoxIcon.Information);

            //lblAnswer.Text = quotient.ToString("f2");

            //  Example #2
            //int a, b, c;
            //a = 1;
            //b = 2;
            //c = 0;

            //for (int i = 0; i <= 10; i++)
            //{
            //    a++;
            //    b *= 2;
            //    c = a + b;
            //}

            //  Example #3
            //string firstName = null;
            //if ((firstName != null) && (firstName.Length > 0))
            //{
            //    MessageBox.Show("Name Was Entered",
            //                    "NAME OK",
            //                    MessageBoxButtons.OK,
            //                    MessageBoxIcon.Information );
            //}
            //else
            //{
            //    MessageBox.Show("No Name Was Entered",
            //                    "NO NAME",
            //                    MessageBoxButtons.OK,
            //                    MessageBoxIcon.Information);
            //}

            //  Example #4
            //int i = 1;
            //while (i <= 5)
            //{
            //    MessageBox.Show("i = " + i.ToString(),
            //                    "CURRENT VALUE OF i",
            //                    MessageBoxButtons.OK,
            //                    MessageBoxIcon.Information);
            //    i++;
            //}

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            clearAllFields();
        }

        private void clearAllFields()
        {
            txtNumber1.Text = "";
            txtNumber2.Text = "";
            lblAnswer.Text = "";
            txtNumber1.Focus();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            exitProgramOrNot();
        }

        private void exitProgramOrNot()
        {
            //  Verify that user wants to end program now
            DialogResult dialog = MessageBox.Show(
                "Are You Sure You Want To Exit The Program!",
                "EXIT PROGRAM???",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information);

            //  End Program
            if (dialog == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            txtNumber1.Select();
        }
    }
}
