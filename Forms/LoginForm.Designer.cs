namespace ATM
{
    partial class LoginForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtCustomerNumber = new TextBox();
            lblCustomerNumber = new Label();
            txtPin = new TextBox();
            lblPin = new Label();
            btnLogin = new Button();
            SuspendLayout();
            // 
            // txtCustomerNumber
            // 
            txtCustomerNumber.Location = new Point(184, 42);
            txtCustomerNumber.Name = "txtCustomerNumber";
            txtCustomerNumber.Size = new Size(210, 23);
            txtCustomerNumber.TabIndex = 0;
            // 
            // lblCustomerNumber
            // 
            lblCustomerNumber.AutoSize = true;
            lblCustomerNumber.Location = new Point(72, 45);
            lblCustomerNumber.Name = "lblCustomerNumber";
            lblCustomerNumber.Size = new Size(106, 15);
            lblCustomerNumber.TabIndex = 1;
            lblCustomerNumber.Text = "Customer Number";
            // 
            // txtPin
            // 
            txtPin.Location = new Point(184, 81);
            txtPin.Name = "txtPin";
            txtPin.Size = new Size(210, 23);
            txtPin.TabIndex = 2;
            txtPin.TextChanged += txtPin_TextChanged;
            // 
            // lblPin
            // 
            lblPin.AutoSize = true;
            lblPin.Location = new Point(152, 84);
            lblPin.Name = "lblPin";
            lblPin.Size = new Size(26, 15);
            lblPin.TabIndex = 3;
            lblPin.Text = "PIN";
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(241, 133);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(75, 23);
            btnLogin.TabIndex = 4;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(503, 189);
            Controls.Add(btnLogin);
            Controls.Add(lblPin);
            Controls.Add(txtPin);
            Controls.Add(lblCustomerNumber);
            Controls.Add(txtCustomerNumber);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtCustomerNumber;
        private Label lblCustomerNumber;
        private TextBox txtPin;
        private Label lblPin;
        private Button btnLogin;
    }
}
