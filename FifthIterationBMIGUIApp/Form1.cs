using System;
using System.Windows.Forms;

namespace FourthIterationBMIGUIApp
{
    public partial class frmBMI : Form
    {
        public frmBMI()
        {
            InitializeComponent();
        }

        private void frmBMI_Load(object sender, EventArgs e)
        {
            //  "Load" up the startup screen textBox
            lblBMIText.Text =
                "703 * weight / (height * height) is the imperial formula for calculating body mass index (BMI). A high BMI can indicate high body fatness. Most of this taken from the cdc.gov website.";

            //  "Load up the startup screen pictureBox
            pbBMIImage.ImageLocation =
                "C:\\Users\\jpscott\\Desktop\\C#Programs\\FourthIterationBMIGUIApp\\images\\bmi.jpg";
        }

        private void btmShowBMI_Click(object sender, EventArgs e)
        {
            //  Hide starter (splash) screen
            this.Hide();

            //  Create a new frmBMIStats (main) form
            frmBMIStats frmMainform = new frmBMIStats();

            //  Show the frmBMIStats (main) form
            frmMainform.Show();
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
    }
}
