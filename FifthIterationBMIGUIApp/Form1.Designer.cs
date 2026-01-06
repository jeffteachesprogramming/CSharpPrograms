namespace FourthIterationBMIGUIApp
{
    partial class frmBMI
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblBMIText = new System.Windows.Forms.Label();
            this.btmShowBMI = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.pbBMIImage = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pbBMIImage)).BeginInit();
            this.SuspendLayout();
            // 
            // lblBMIText
            // 
            this.lblBMIText.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.lblBMIText.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBMIText.Location = new System.Drawing.Point(429, 44);
            this.lblBMIText.Name = "lblBMIText";
            this.lblBMIText.Size = new System.Drawing.Size(300, 260);
            this.lblBMIText.TabIndex = 23;
            // 
            // btmShowBMI
            // 
            this.btmShowBMI.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btmShowBMI.Location = new System.Drawing.Point(142, 352);
            this.btmShowBMI.Name = "btmShowBMI";
            this.btmShowBMI.Size = new System.Drawing.Size(168, 54);
            this.btmShowBMI.TabIndex = 21;
            this.btmShowBMI.Text = "Show &BMI";
            this.btmShowBMI.UseVisualStyleBackColor = true;
            this.btmShowBMI.Click += new System.EventHandler(this.btmShowBMI_Click);
            // 
            // btnExit
            // 
            this.btnExit.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.Location = new System.Drawing.Point(493, 352);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(168, 54);
            this.btnExit.TabIndex = 20;
            this.btnExit.Text = "E&xit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // pbBMIImage
            // 
            this.pbBMIImage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.pbBMIImage.Location = new System.Drawing.Point(96, 44);
            this.pbBMIImage.Name = "pbBMIImage";
            this.pbBMIImage.Size = new System.Drawing.Size(300, 260);
            this.pbBMIImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbBMIImage.TabIndex = 24;
            this.pbBMIImage.TabStop = false;
            // 
            // frmBMI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pbBMIImage);
            this.Controls.Add(this.lblBMIText);
            this.Controls.Add(this.btmShowBMI);
            this.Controls.Add(this.btnExit);
            this.Name = "frmBMI";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "C# Body Mass Index (BMI)  GUI Program - Iteration 05 Start Screen";
            this.Load += new System.EventHandler(this.frmBMI_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbBMIImage)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblBMIText;
        private System.Windows.Forms.Button btmShowBMI;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.PictureBox pbBMIImage;
    }
}

