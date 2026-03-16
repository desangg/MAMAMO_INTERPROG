namespace MIDTERM_INTER
{
    partial class StudentList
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
            lblFIRSTNAME = new Label();
            lblCOURSE = new Label();
            lblSECTION = new Label();
            lblAGE = new Label();
            txtSEARCH = new TextBox();
            btnSEARCH = new Button();
            btnREFRESH = new Button();
            txtID = new TextBox();
            txtFIRSTNAME = new TextBox();
            txtLASTNAME = new TextBox();
            txtAGE = new TextBox();
            cbCOURSE = new ComboBox();
            cbSECTION = new ComboBox();
            btnDELETERECORD = new Button();
            dataGridView1 = new DataGridView();
            btnSAVERECORD = new Button();
            lblID = new Label();
            label1 = new Label();
            lblLASTNAME = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // lblFIRSTNAME
            // 
            lblFIRSTNAME.AutoSize = true;
            lblFIRSTNAME.Location = new Point(725, 133);
            lblFIRSTNAME.Name = "lblFIRSTNAME";
            lblFIRSTNAME.Size = new Size(125, 30);
            lblFIRSTNAME.TabIndex = 3;
            lblFIRSTNAME.Text = "First Name:";
            // 
            // lblCOURSE
            // 
            lblCOURSE.AutoSize = true;
            lblCOURSE.Location = new Point(725, 234);
            lblCOURSE.Name = "lblCOURSE";
            lblCOURSE.Size = new Size(86, 30);
            lblCOURSE.TabIndex = 5;
            lblCOURSE.Text = "Course:";
            // 
            // lblSECTION
            // 
            lblSECTION.AutoSize = true;
            lblSECTION.Location = new Point(725, 282);
            lblSECTION.Name = "lblSECTION";
            lblSECTION.Size = new Size(92, 30);
            lblSECTION.TabIndex = 6;
            lblSECTION.Text = "Section:";
            // 
            // lblAGE
            // 
            lblAGE.AutoSize = true;
            lblAGE.Location = new Point(725, 331);
            lblAGE.Name = "lblAGE";
            lblAGE.Size = new Size(58, 30);
            lblAGE.TabIndex = 7;
            lblAGE.Text = "Age:";
            // 
            // txtSEARCH
            // 
            txtSEARCH.Location = new Point(31, 99);
            txtSEARCH.Name = "txtSEARCH";
            txtSEARCH.Size = new Size(328, 35);
            txtSEARCH.TabIndex = 9;
            // 
            // btnSEARCH
            // 
            btnSEARCH.Location = new Point(379, 99);
            btnSEARCH.Name = "btnSEARCH";
            btnSEARCH.Size = new Size(147, 35);
            btnSEARCH.TabIndex = 10;
            btnSEARCH.Text = "SEARCH";
            btnSEARCH.UseVisualStyleBackColor = true;
            btnSEARCH.Click += btnSEARCH_Click;
            // 
            // btnREFRESH
            // 
            btnREFRESH.Location = new Point(415, 30);
            btnREFRESH.Name = "btnREFRESH";
            btnREFRESH.Size = new Size(149, 40);
            btnREFRESH.TabIndex = 11;
            btnREFRESH.Text = "REFRESH";
            btnREFRESH.UseVisualStyleBackColor = true;
            // 
            // txtID
            // 
            txtID.Location = new Point(856, 82);
            txtID.Name = "txtID";
            txtID.Size = new Size(222, 35);
            txtID.TabIndex = 12;
            // 
            // txtFIRSTNAME
            // 
            txtFIRSTNAME.Location = new Point(856, 130);
            txtFIRSTNAME.Name = "txtFIRSTNAME";
            txtFIRSTNAME.Size = new Size(222, 35);
            txtFIRSTNAME.TabIndex = 13;
            // 
            // txtLASTNAME
            // 
            txtLASTNAME.Location = new Point(856, 187);
            txtLASTNAME.Name = "txtLASTNAME";
            txtLASTNAME.Size = new Size(222, 35);
            txtLASTNAME.TabIndex = 14;
            // 
            // txtAGE
            // 
            txtAGE.Location = new Point(856, 331);
            txtAGE.Name = "txtAGE";
            txtAGE.Size = new Size(222, 35);
            txtAGE.TabIndex = 15;
            // 
            // cbCOURSE
            // 
            cbCOURSE.FormattingEnabled = true;
            cbCOURSE.Location = new Point(856, 234);
            cbCOURSE.Name = "cbCOURSE";
            cbCOURSE.Size = new Size(222, 38);
            cbCOURSE.TabIndex = 16;
            // 
            // cbSECTION
            // 
            cbSECTION.FormattingEnabled = true;
            cbSECTION.Location = new Point(856, 282);
            cbSECTION.Name = "cbSECTION";
            cbSECTION.Size = new Size(222, 38);
            cbSECTION.TabIndex = 17;
            // 
            // btnDELETERECORD
            // 
            btnDELETERECORD.Location = new Point(856, 454);
            btnDELETERECORD.Name = "btnDELETERECORD";
            btnDELETERECORD.Size = new Size(225, 48);
            btnDELETERECORD.TabIndex = 19;
            btnDELETERECORD.Text = "DELETE RECORD";
            btnDELETERECORD.UseVisualStyleBackColor = true;
            btnDELETERECORD.Click += btnDELETERECORD_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(31, 163);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(543, 339);
            dataGridView1.TabIndex = 20;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // btnSAVERECORD
            // 
            btnSAVERECORD.Location = new Point(856, 386);
            btnSAVERECORD.Name = "btnSAVERECORD";
            btnSAVERECORD.Size = new Size(222, 48);
            btnSAVERECORD.TabIndex = 21;
            btnSAVERECORD.Text = "SAVE RECORD";
            btnSAVERECORD.UseVisualStyleBackColor = true;
            // 
            // lblID
            // 
            lblID.AutoSize = true;
            lblID.Location = new Point(742, 85);
            lblID.Name = "lblID";
            lblID.Size = new Size(41, 30);
            lblID.TabIndex = 22;
            lblID.Text = "ID:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(49, 40);
            label1.Name = "label1";
            label1.Size = new Size(245, 30);
            label1.TabIndex = 23;
            label1.Text = "STUDENT MASTER LIST";
            // 
            // lblLASTNAME
            // 
            lblLASTNAME.AutoSize = true;
            lblLASTNAME.Location = new Point(725, 187);
            lblLASTNAME.Name = "lblLASTNAME";
            lblLASTNAME.Size = new Size(122, 30);
            lblLASTNAME.TabIndex = 24;
            lblLASTNAME.Text = "Last Name:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(725, 40);
            label2.Name = "label2";
            label2.Size = new Size(314, 25);
            label2.TabIndex = 26;
            label2.Text = "UPDATE STUDENT INFORMATION";
            // 
            // StudentList
            // 
            AutoScaleDimensions = new SizeF(13F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1126, 545);
            Controls.Add(label2);
            Controls.Add(lblLASTNAME);
            Controls.Add(label1);
            Controls.Add(lblID);
            Controls.Add(btnSAVERECORD);
            Controls.Add(dataGridView1);
            Controls.Add(btnDELETERECORD);
            Controls.Add(cbSECTION);
            Controls.Add(cbCOURSE);
            Controls.Add(txtAGE);
            Controls.Add(txtLASTNAME);
            Controls.Add(txtFIRSTNAME);
            Controls.Add(txtID);
            Controls.Add(btnREFRESH);
            Controls.Add(btnSEARCH);
            Controls.Add(txtSEARCH);
            Controls.Add(lblAGE);
            Controls.Add(lblSECTION);
            Controls.Add(lblCOURSE);
            Controls.Add(lblFIRSTNAME);
            Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Margin = new Padding(6);
            Name = "StudentList";
            Text = "StudentList";
            Load += StudentList_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblFIRSTNAME;
        private Label lblCOURSE;
        private Label lblSECTION;
        private Label lblAGE;
        private TextBox txtSEARCH;
        private Button btnSEARCH;
        private Button btnREFRESH;
        private TextBox txtID;
        private TextBox txtFIRSTNAME;
        private TextBox txtLASTNAME;
        private TextBox txtAGE;
        private ComboBox cbCOURSE;
        private ComboBox cbSECTION;
        private Button btnDELETERECORD;
        private DataGridView dataGridView1;
        private Button btnSAVERECORD;
        private Label lblID;
        private Label label1;
        private Label lblLASTNAME;
        private Label label2;
    }
}