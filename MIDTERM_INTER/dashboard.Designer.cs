namespace MIDTERM_INTER
{
    partial class dashboard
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
            btnREGISTER = new Button();
            btnLIST = new Button();
            SuspendLayout();
            // 
            // btnREGISTER
            // 
            btnREGISTER.Location = new Point(92, 166);
            btnREGISTER.Name = "btnREGISTER";
            btnREGISTER.Size = new Size(353, 104);
            btnREGISTER.TabIndex = 0;
            btnREGISTER.Text = "REGISTER STUDENT";
            btnREGISTER.UseVisualStyleBackColor = true;
            btnREGISTER.Click += btnREGISTER_Click;
            // 
            // btnLIST
            // 
            btnLIST.Location = new Point(512, 166);
            btnLIST.Name = "btnLIST";
            btnLIST.RightToLeft = RightToLeft.No;
            btnLIST.Size = new Size(353, 104);
            btnLIST.TabIndex = 1;
            btnLIST.Text = "STUDENT LIST";
            btnLIST.UseVisualStyleBackColor = true;
            btnLIST.Click += button2_Click;
            // 
            // dashboard
            // 
            AutoScaleDimensions = new SizeF(10F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1143, 630);
            Controls.Add(btnLIST);
            Controls.Add(btnREGISTER);
            Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(4);
            Name = "dashboard";
            Text = " ";
            Load += dashboard_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button btnREGISTER;
        private Button btnLIST;
    }
}