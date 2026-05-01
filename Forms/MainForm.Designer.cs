namespace ATM
{
    partial class MainForm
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
            lblChecking = new Label();
            lblSavings = new Label();
            btnDepositChecking = new Button();
            btnWithdrawChecking = new Button();
            btnDepositToSavings = new Button();
            btnWithdrawSavings = new Button();
            btnTransferToSavings = new Button();
            btnTransferToChecking = new Button();
            SuspendLayout();
            // 
            // lblChecking
            // 
            lblChecking.AutoSize = true;
            lblChecking.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            lblChecking.Location = new Point(37, 48);
            lblChecking.Name = "lblChecking";
            lblChecking.Size = new Size(118, 32);
            lblChecking.TabIndex = 0;
            lblChecking.Text = "Checking";
            // 
            // lblSavings
            // 
            lblSavings.AutoSize = true;
            lblSavings.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            lblSavings.Location = new Point(418, 48);
            lblSavings.Name = "lblSavings";
            lblSavings.Size = new Size(101, 32);
            lblSavings.TabIndex = 1;
            lblSavings.Text = "Savings";
            // 
            // btnDepositChecking
            // 
            btnDepositChecking.Location = new Point(102, 85);
            btnDepositChecking.Margin = new Padding(3, 4, 3, 4);
            btnDepositChecking.Name = "btnDepositChecking";
            btnDepositChecking.Size = new Size(86, 31);
            btnDepositChecking.TabIndex = 2;
            btnDepositChecking.Text = "Deposit";
            btnDepositChecking.UseVisualStyleBackColor = true;
            btnDepositChecking.Click += btnDepositChecking_Click;
            // 
            // btnWithdrawChecking
            // 
            btnWithdrawChecking.Location = new Point(102, 124);
            btnWithdrawChecking.Margin = new Padding(3, 4, 3, 4);
            btnWithdrawChecking.Name = "btnWithdrawChecking";
            btnWithdrawChecking.Size = new Size(86, 31);
            btnWithdrawChecking.TabIndex = 3;
            btnWithdrawChecking.Text = "Withdraw";
            btnWithdrawChecking.UseVisualStyleBackColor = true;
            btnWithdrawChecking.Click += btnWithdrawChecking_Click;
            // 
            // btnDepositToSavings
            // 
            btnDepositToSavings.Location = new Point(484, 85);
            btnDepositToSavings.Margin = new Padding(3, 4, 3, 4);
            btnDepositToSavings.Name = "btnDepositToSavings";
            btnDepositToSavings.Size = new Size(86, 31);
            btnDepositToSavings.TabIndex = 4;
            btnDepositToSavings.Text = "Deposit";
            btnDepositToSavings.UseVisualStyleBackColor = true;
            btnDepositToSavings.Click += btnDepositToSavings_Click;
            // 
            // btnWithdrawSavings
            // 
            btnWithdrawSavings.Location = new Point(484, 124);
            btnWithdrawSavings.Margin = new Padding(3, 4, 3, 4);
            btnWithdrawSavings.Name = "btnWithdrawSavings";
            btnWithdrawSavings.Size = new Size(86, 31);
            btnWithdrawSavings.TabIndex = 5;
            btnWithdrawSavings.Text = "Withdraw";
            btnWithdrawSavings.UseVisualStyleBackColor = true;
            btnWithdrawSavings.Click += btnWithdrawSavings_Click;
            // 
            // btnTransferToSavings
            // 
            btnTransferToSavings.Location = new Point(37, 163);
            btnTransferToSavings.Margin = new Padding(3, 4, 3, 4);
            btnTransferToSavings.Name = "btnTransferToSavings";
            btnTransferToSavings.Size = new Size(217, 31);
            btnTransferToSavings.TabIndex = 6;
            btnTransferToSavings.Text = "|--Transfer to Savings -->";
            btnTransferToSavings.UseVisualStyleBackColor = true;
            btnTransferToSavings.Click += btnTransferToSavings_Click;
            // 
            // btnTransferToChecking
            // 
            btnTransferToChecking.Location = new Point(418, 163);
            btnTransferToChecking.Margin = new Padding(3, 4, 3, 4);
            btnTransferToChecking.Name = "btnTransferToChecking";
            btnTransferToChecking.Size = new Size(217, 31);
            btnTransferToChecking.TabIndex = 7;
            btnTransferToChecking.Text = "<--Transfer to Checking--|";
            btnTransferToChecking.UseVisualStyleBackColor = true;
            btnTransferToChecking.Click += btnTransferToChecking_Click;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(822, 282);
            Controls.Add(btnTransferToChecking);
            Controls.Add(btnTransferToSavings);
            Controls.Add(btnWithdrawSavings);
            Controls.Add(btnDepositToSavings);
            Controls.Add(btnWithdrawChecking);
            Controls.Add(btnDepositChecking);
            Controls.Add(lblSavings);
            Controls.Add(lblChecking);
            Margin = new Padding(3, 4, 3, 4);
            Name = "MainForm";
            Text = "MainForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblChecking;
        private Label lblSavings;
        private Button btnDepositChecking;
        private Button btnWithdrawChecking;
        private Button btnDepositToSavings;
        private Button btnWithdrawSavings;
        private Button btnTransferToSavings;
        private Button btnTransferToChecking;
    }
}