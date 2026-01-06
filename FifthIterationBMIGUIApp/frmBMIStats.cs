using System;
using System.Windows.Forms;
using ValidationLib;

namespace FourthIterationBMIGUIApp
{
    public partial class frmBMIStats : Form
    {
        public frmBMIStats()
        {
            InitializeComponent();
        }

        //  Program constants
        const int MINHEIGHT     =  12;       //  Minimum height allowed
        const int MAXHEIGHT     =  96;       //  Maximum height allowed
        const int MINWEIGHT     =   1;       //  Minimum weight allowed
        const int MAXWEIGHT     = 777;       //  Maximum eight allowed

        const double MINOPT     =  18.5;    //  Minimum optimal BMI
        const double MINOVER    =  25.0;    //  Minimum overweight BMI
        const double MINOBESE   =  30.0;    //  Minimum obese BMI

        const string UNDER      = "UNDERWEIGHT";
        const string OPTIMAL    = "OPTIMAL WEIGHT";
        const string OVER       = "OVERWEIGHT";
        const string OBESE      = "OBESE";

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            inputAndCalculateAndOutput();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            clearAllFields();
        }

        private void btmReturn_Click(object sender, EventArgs e)
        {
            returnToStarterScreen();
        }

        private string calculateBMIStatus(double bmi)
        {
            string bmiStatus = "";

            //  Calculate BMI Status
            if (bmi < MINOPT)
            {   //  BMI < 18.5
                bmiStatus = UNDER;
            }
            else if (bmi < MINOVER)
            {   //  BMI >= 18.5 && < 25.0
                bmiStatus = OPTIMAL;
            }
            else if (bmi < MINOBESE)
            {   //  BMI >= 25.0 && < 30.0
                bmiStatus = OVER;
            }
            else
            {   //  BMI >= 30.0
                bmiStatus = OBESE;
            }

            //  Return BMI Status
            return bmiStatus;
        }

        private void outputAllStatistics(double bmi,
                                         string bmiStatus)
        {
            //  Output the bmi to lblBMI
            //  Output the bmiStatus to lblBMIStatus
            lblBMI.Text = bmi.ToString("f2");
            lblBMIStatus.Text = bmiStatus;
        }

        private void clearAllFields()
        {
            txtHeight.Text = "";
            txtWeight.Text = "";
            lblBMI.Text = "";
            lblBMIStatus.Text = "";
            txtHeight.Focus();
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

        private void inputAndCalculateAndOutput()
        {
            //  heightStr holds value of height textbox
            string heightStr = txtHeight.Text;
            //  weightStr holds value of weight textbox
            string weightStr = txtWeight.Text;

            //  Attempt to validated the values in
            //  both heightStr and weightStr.
            //
            //  These values must be:
            //
            //  For height, an int between 12 and 96
            //  For weight, an int between 1 and 777
            if (isTheDataValid(heightStr,
                               weightStr))
            {
                int height = int.Parse(heightStr);
                int weight = int.Parse(weightStr);

                //  Call function to calculate BMI
                double bmi = calculateBMI(height, weight);

                //  Call function to calculate BMI Status
                string bmiStatus = calculateBMIStatus(bmi);

                //  Ouput bmi, bmiStatus
                outputAllStatistics(bmi, bmiStatus);
            }
        }

        private double calculateBMI(int height,
                           int weight)
        {
            //  Calculate BMI using formula
            return 703 * weight / (height * height);
        }

        public bool isTheDataValid(string heightStr,
                                   string weightStr)
        {
            //  Success flag
            //  Returns true  if all is OK
            //  Returns false if all not OK
            bool isSuccess = true;

            //  Error message to show any/all
            //  errors that may occur with data
            string errMsg = "";

            //  Validate height
            //  Was there any input for height
            var (inputMsgHeight, isInputHeightValid) =
                ValidationBoth.isThereInput(heightStr, "Height ");

            //  Was height input a valid integer
            var (inputMsgHInt, isInputValidHInteger) =
                ValidationBoth.isInt32(heightStr, "Height ");

            //  Was height input within range (12 - 96)
            var (inputMsgHRange, isInputHeightRangeValid) =
                ValidationBoth.isWithinRange(heightStr, "Height ",
                                             MINHEIGHT, MAXHEIGHT);

            //  Validate weight
            //  Was there any input for weight
            var (inputMsgWeight, isInputWeightValid) =
                ValidationBoth.isThereInput(weightStr, "Weight ");

            //  Was weight input a valid integer
            var (inputMsgWInt, isInputValidWInteger) =
                ValidationBoth.isInt32(weightStr, "Weight ");

            //  Was weight input within range (1 - 777)
            var (inputMsgWRange, isInputWeightRangeValid) =
                ValidationBoth.isWithinRange(weightStr, "Weight ",
                                             MINWEIGHT, MAXWEIGHT);

            //  Concatenate all error messages
            errMsg += inputMsgHeight;
            errMsg += inputMsgHInt;
            errMsg += inputMsgHRange;

            errMsg += inputMsgWeight;
            errMsg += inputMsgWInt;
            errMsg += inputMsgWRange;

            //  If errMsg NOT empty, there was/were
            //  one or more errors in the program.
            //  So, show the errors in a MessageBox.
            if (!string.IsNullOrEmpty(errMsg))
            {
                isSuccess = false;
                MessageBox.Show("The following error(s) occurred.\n" +
                                errMsg,
                                "ERRORS IN PROGRAM",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);

                //  Clear BOTH height and weight textboxes
                //  And set focus to height textbox
                txtHeight.Text = "";
                txtWeight.Text = "";
                txtHeight.Focus();
            }

            //  isSuccess returns true if no errors
            //  isSuccess returns false if 1 or > errors
            return isSuccess;
        }

        private void mnuCalculate_Click(object sender, EventArgs e)
        {
            inputAndCalculateAndOutput();
        }

        private void mnuClear_Click(object sender, EventArgs e)
        {
            clearAllFields();
        }



        private void mnuExit_Click(object sender, EventArgs e)
        {
            exitProgramOrNot();
        }

        private void returnToStarterScreen()
        {
            //  Hide the BMIStats (main) form
            this.Hide();

            //  Create a new instance of the
            //  starter (splash screen) form
            frmBMI frmBMIForm = new frmBMI();

            //  Show the starter (splash
            //  screen form)
            frmBMIForm.Show();
        }

        private void mnuReturn_Click(object sender, EventArgs e)
        {
            returnToStarterScreen();
        }
    }
}
