namespace MIDTERM_INTER
{
    partial class LOGIN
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
            txtUSERNAME = new TextBox();
            txtPASSWORD = new TextBox();
            btnLOGIN = new Button();
            lblUSER = new Label();
            lblPASS = new Label();
            SuspendLayout();
            // 
            // txtUSERNAME
            // 
            txtUSERNAME.Location = new Point(320, 113);
            txtUSERNAME.Margin = new Padding(5, 6, 5, 6);
            txtUSERNAME.Name = "txtUSERNAME";
            txtUSERNAME.Size = new Size(388, 35);
            txtUSERNAME.TabIndex = 0;
            txtUSERNAME.UseWaitCursor = true;
            txtUSERNAME.TextChanged += textBox1_TextChanged;
            // 
            // txtPASSWORD
            // 
            txtPASSWORD.Location = new Point(320, 185);
            txtPASSWORD.Name = "txtPASSWORD";
            txtPASSWORD.Size = new Size(388, 35);
            txtPASSWORD.TabIndex = 1;
            txtPASSWORD.UseSystemPasswordChar = true;
            txtPASSWORD.UseWaitCursor = true;
            // 
            // btnLOGIN
            // 
            btnLOGIN.Location = new Point(320, 254);
            btnLOGIN.Name = "btnLOGIN";
            btnLOGIN.Size = new Size(388, 45);
            btnLOGIN.TabIndex = 2;
            btnLOGIN.Text = "LOGIN";
            btnLOGIN.UseVisualStyleBackColor = true;
            btnLOGIN.UseWaitCursor = true;
            btnLOGIN.Click += btnLOGIN_Click;
            // 
            // lblUSER
            // 
            lblUSER.AutoSize = true;
            lblUSER.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUSER.Location = new Point(169, 116);
            lblUSER.Name = "lblUSER";
            lblUSER.Size = new Size(116, 30);
            lblUSER.TabIndex = 3;
            lblUSER.Text = "Username:";
            lblUSER.UseWaitCursor = true;
            // 
            // lblPASS
            // 
            lblPASS.AutoSize = true;
            lblPASS.Location = new Point(178, 186);
            lblPASS.Name = "lblPASS";
            lblPASS.Size = new Size(111, 30);
            lblPASS.TabIndex = 4;
            lblPASS.Text = "Password:";
            lblPASS.UseWaitCursor = true;
            // 
            // LOGIN
            // 
            AutoScaleDimensions = new SizeF(13F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1485, 881);
            Controls.Add(lblPASS);
            Controls.Add(lblUSER);
            Controls.Add(btnLOGIN);
            Controls.Add(txtPASSWORD);
            Controls.Add(txtUSERNAME);
            Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(5, 6, 5, 6);
            Name = "LOGIN";
            Text = "LOGIN";
            UseWaitCursor = true;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtUSERNAME;
        private TextBox txtPASSWORD;
        private Button btnLOGIN;
        private Label lblUSER;
        private Label lblPASS;
    }
}