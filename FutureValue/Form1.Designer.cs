namespace FutureValue
{
    partial class formFutureValue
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
            label1 = new Label();
            txtMonthlyInvestment = new TextBox();
            label2 = new Label();
            txtYearlyInterest = new TextBox();
            label3 = new Label();
            txtNumberYears = new TextBox();
            label4 = new Label();
            txtFutureValue = new TextBox();
            calculateButton = new Button();
            exitButton = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 23);
            label1.Name = "label1";
            label1.Size = new Size(117, 15);
            label1.TabIndex = 0;
            label1.Text = "Monthly Investment:";
            // 
            // txtMonthlyInvestment
            // 
            txtMonthlyInvestment.Location = new Point(149, 15);
            txtMonthlyInvestment.Name = "txtMonthlyInvestment";
            txtMonthlyInvestment.Size = new Size(100, 23);
            txtMonthlyInvestment.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 57);
            label2.Name = "label2";
            label2.Size = new Size(109, 15);
            label2.TabIndex = 2;
            label2.Text = "Yearly Interest Rate:";
            // 
            // txtYearlyInterest
            // 
            txtYearlyInterest.Location = new Point(149, 49);
            txtYearlyInterest.Name = "txtYearlyInterest";
            txtYearlyInterest.Size = new Size(100, 23);
            txtYearlyInterest.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 91);
            label3.Name = "label3";
            label3.Size = new Size(98, 15);
            label3.TabIndex = 4;
            label3.Text = "Number of Years:";
            // 
            // txtNumberYears
            // 
            txtNumberYears.Location = new Point(149, 83);
            txtNumberYears.Name = "txtNumberYears";
            txtNumberYears.Size = new Size(100, 23);
            txtNumberYears.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 123);
            label4.Name = "label4";
            label4.Size = new Size(75, 15);
            label4.TabIndex = 6;
            label4.Text = "Future Value:";
            // 
            // txtFutureValue
            // 
            txtFutureValue.Location = new Point(149, 115);
            txtFutureValue.Name = "txtFutureValue";
            txtFutureValue.ReadOnly = true;
            txtFutureValue.Size = new Size(100, 23);
            txtFutureValue.TabIndex = 7;
            // 
            // calculateButton
            // 
            calculateButton.Location = new Point(75, 165);
            calculateButton.Name = "calculateButton";
            calculateButton.Size = new Size(75, 23);
            calculateButton.TabIndex = 8;
            calculateButton.Text = "Calculate";
            calculateButton.UseVisualStyleBackColor = true;
            calculateButton.Click += calculateButton_Click;
            // 
            // exitButton
            // 
            exitButton.Location = new Point(174, 165);
            exitButton.Name = "exitButton";
            exitButton.Size = new Size(75, 23);
            exitButton.TabIndex = 9;
            exitButton.Text = "Exit";
            exitButton.UseVisualStyleBackColor = true;
            exitButton.Click += exitButton_Click;
            // 
            // formFutureValue
            // 
            AcceptButton = calculateButton;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = exitButton;
            ClientSize = new Size(280, 200);
            Controls.Add(exitButton);
            Controls.Add(calculateButton);
            Controls.Add(txtFutureValue);
            Controls.Add(label4);
            Controls.Add(txtNumberYears);
            Controls.Add(label3);
            Controls.Add(txtYearlyInterest);
            Controls.Add(label2);
            Controls.Add(txtMonthlyInvestment);
            Controls.Add(label1);
            Name = "formFutureValue";
            Text = "Future Value";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtMonthlyInvestment;
        private Label label2;
        private TextBox txtYearlyInterest;
        private Label label3;
        private TextBox txtNumberYears;
        private Label label4;
        private TextBox txtFutureValue;
        private Button calculateButton;
        private Button exitButton;
    }
}
