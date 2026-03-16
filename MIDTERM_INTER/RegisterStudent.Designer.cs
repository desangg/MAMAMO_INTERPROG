namespace MIDTERM_INTER
{
    partial class RegisterStudent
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
            lblTIT = new Label();
            lblFN = new Label();
            lblLN = new Label();
            lblCOURSE = new Label();
            lblSECTION = new Label();
            lblAGE = new Label();
            txtFIRSTNAME = new TextBox();
            txtLASTNAME = new TextBox();
            txtAGE = new TextBox();
            cbCOURSE = new ComboBox();
            cbSECTION = new ComboBox();
            btnSAVERECORD = new Button();
            SuspendLayout();
            // 
            // lblTIT
            // 
            lblTIT.AutoSize = true;
            lblTIT.Location = new Point(275, 45);
            lblTIT.Name = "lblTIT";
            lblTIT.Size = new Size(366, 30);
            lblTIT.TabIndex = 0;
            lblTIT.Text = "REGISTER STUDENT INFORMATION";
            // 
            // lblFN
            // 
            lblFN.AutoSize = true;
            lblFN.Location = new Point(133, 109);
            lblFN.Name = "lblFN";
            lblFN.Size = new Size(125, 30);
            lblFN.TabIndex = 1;
            lblFN.Text = "First Name:";
            // 
            // lblLN
            // 
            lblLN.AutoSize = true;
            lblLN.Location = new Point(133, 170);
            lblLN.Name = "lblLN";
            lblLN.Size = new Size(122, 30);
            lblLN.TabIndex = 2;
            lblLN.Text = "Last Name:";
            // 
            // lblCOURSE
            // 
            lblCOURSE.AutoSize = true;
            lblCOURSE.Location = new Point(133, 227);
            lblCOURSE.Name = "lblCOURSE";
            lblCOURSE.Size = new Size(86, 30);
            lblCOURSE.TabIndex = 3;
            lblCOURSE.Text = "Course:";
            // 
            // lblSECTION
            // 
            lblSECTION.AutoSize = true;
            lblSECTION.Location = new Point(133, 283);
            lblSECTION.Name = "lblSECTION";
            lblSECTION.Size = new Size(92, 30);
            lblSECTION.TabIndex = 4;
            lblSECTION.Text = "Section:";
            // 
            // lblAGE
            // 
            lblAGE.AutoSize = true;
            lblAGE.Location = new Point(133, 336);
            lblAGE.Name = "lblAGE";
            lblAGE.Size = new Size(58, 30);
            lblAGE.TabIndex = 5;
            lblAGE.Text = "Age:";
            // 
            // txtFIRSTNAME
            // 
            txtFIRSTNAME.Location = new Point(275, 109);
            txtFIRSTNAME.Name = "txtFIRSTNAME";
            txtFIRSTNAME.Size = new Size(366, 35);
            txtFIRSTNAME.TabIndex = 6;
            // 
            // txtLASTNAME
            // 
            txtLASTNAME.Location = new Point(275, 180);
            txtLASTNAME.Name = "txtLASTNAME";
            txtLASTNAME.Size = new Size(366, 35);
            txtLASTNAME.TabIndex = 7;
            // 
            // txtAGE
            // 
            txtAGE.Location = new Point(275, 350);
            txtAGE.Name = "txtAGE";
            txtAGE.Size = new Size(366, 35);
            txtAGE.TabIndex = 8;
            // 
            // cbCOURSE
            // 
            cbCOURSE.FormattingEnabled = true;
            cbCOURSE.Items.AddRange(new object[] { "ACT", "BSOA", "HM" });
            cbCOURSE.Location = new Point(275, 236);
            cbCOURSE.Name = "cbCOURSE";
            cbCOURSE.Size = new Size(366, 38);
            cbCOURSE.TabIndex = 9;
            // 
            // cbSECTION
            // 
            cbSECTION.FormattingEnabled = true;
            cbSECTION.Items.AddRange(new object[] { "1A", "1B", "1C", "1D" });
            cbSECTION.Location = new Point(275, 294);
            cbSECTION.Name = "cbSECTION";
            cbSECTION.Size = new Size(366, 38);
            cbSECTION.TabIndex = 10;
            // 
            // btnSAVERECORD
            // 
            btnSAVERECORD.Location = new Point(298, 401);
            btnSAVERECORD.Name = "btnSAVERECORD";
            btnSAVERECORD.Size = new Size(323, 50);
            btnSAVERECORD.TabIndex = 11;
            btnSAVERECORD.Text = "SAVE RECORD";
            btnSAVERECORD.UseVisualStyleBackColor = true;
            btnSAVERECORD.Click += btnSAVERECORD_Click;
            // 
            // RegisterStudent
            // 
            AutoScaleDimensions = new SizeF(13F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1604, 881);
            Controls.Add(btnSAVERECORD);
            Controls.Add(cbSECTION);
            Controls.Add(cbCOURSE);
            Controls.Add(txtAGE);
            Controls.Add(txtLASTNAME);
            Controls.Add(txtFIRSTNAME);
            Controls.Add(lblAGE);
            Controls.Add(lblSECTION);
            Controls.Add(lblCOURSE);
            Controls.Add(lblLN);
            Controls.Add(lblFN);
            Controls.Add(lblTIT);
            Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(6);
            Name = "RegisterStudent";
            Text = "RegisterStudent";
            Load += RegisterStudent_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTIT;
        private Label lblFN;
        private Label lblLN;
        private Label lblCOURSE;
        private Label lblSECTION;
        private Label lblAGE;
        private TextBox txtFIRSTNAME;
        private TextBox txtLASTNAME;
        private TextBox txtAGE;
        private ComboBox cbCOURSE;
        private ComboBox cbSECTION;
        private Button btnSAVERECORD;
    }
}