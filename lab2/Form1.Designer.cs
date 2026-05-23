namespace lab2
{
	partial class Form1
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
            btnCalculateFactorial = new Button();
            lblResult = new Label();
            txtInput = new TextBox();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            btnCalculateSum = new Button();
            txtArrayInput = new TextBox();
            lblSumResult = new Label();
            groupBox3 = new GroupBox();
            btnFibonacci = new Button();
            txtFibonacci = new TextBox();
            lblFibonacciResult = new Label();
            groupBox4 = new GroupBox();
            btnPower = new Button();
            lblPowerResult = new Label();
            txtBase = new TextBox();
            txtExponent = new TextBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // btnCalculateFactorial
            // 
            btnCalculateFactorial.Location = new Point(6, 33);
            btnCalculateFactorial.Name = "btnCalculateFactorial";
            btnCalculateFactorial.Size = new Size(146, 47);
            btnCalculateFactorial.TabIndex = 0;
            btnCalculateFactorial.Text = "CALCULATE";
            btnCalculateFactorial.UseVisualStyleBackColor = true;
            btnCalculateFactorial.Click += btnCalculateFactorial_Click;
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(614, 47);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(129, 25);
            lblResult.TabIndex = 1;
            lblResult.Text = "Factorial Result";
            // 
            // txtInput
            // 
            txtInput.Location = new Point(158, 41);
            txtInput.Name = "txtInput";
            txtInput.Size = new Size(450, 31);
            txtInput.TabIndex = 2;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnCalculateFactorial);
            groupBox1.Controls.Add(txtInput);
            groupBox1.Controls.Add(lblResult);
            groupBox1.Location = new Point(12, 10);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(754, 96);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Recursive Factorial Implementation";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnCalculateSum);
            groupBox2.Controls.Add(txtArrayInput);
            groupBox2.Controls.Add(lblSumResult);
            groupBox2.Location = new Point(12, 112);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(754, 96);
            groupBox2.TabIndex = 4;
            groupBox2.TabStop = false;
            groupBox2.Text = "Sum of Array Elements Using Recursion";
            // 
            // btnCalculateSum
            // 
            btnCalculateSum.Location = new Point(6, 33);
            btnCalculateSum.Name = "btnCalculateSum";
            btnCalculateSum.Size = new Size(146, 47);
            btnCalculateSum.TabIndex = 0;
            btnCalculateSum.Text = "CALCULATE";
            btnCalculateSum.UseVisualStyleBackColor = true;
            btnCalculateSum.Click += btnCalculateSum_Click;
            // 
            // txtArrayInput
            // 
            txtArrayInput.Location = new Point(158, 41);
            txtArrayInput.Name = "txtArrayInput";
            txtArrayInput.Size = new Size(450, 31);
            txtArrayInput.TabIndex = 2;
            // 
            // lblSumResult
            // 
            lblSumResult.AutoSize = true;
            lblSumResult.Location = new Point(614, 47);
            lblSumResult.Name = "lblSumResult";
            lblSumResult.Size = new Size(100, 25);
            lblSumResult.TabIndex = 1;
            lblSumResult.Text = "Sum Result";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(btnFibonacci);
            groupBox3.Controls.Add(txtFibonacci);
            groupBox3.Controls.Add(lblFibonacciResult);
            groupBox3.Location = new Point(12, 215);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(754, 96);
            groupBox3.TabIndex = 4;
            groupBox3.TabStop = false;
            groupBox3.Text = "Recursive Fibonacci Sequence";
            // 
            // btnFibonacci
            // 
            btnFibonacci.Location = new Point(6, 33);
            btnFibonacci.Name = "btnFibonacci";
            btnFibonacci.Size = new Size(146, 47);
            btnFibonacci.TabIndex = 0;
            btnFibonacci.Text = "CALCULATE";
            btnFibonacci.UseVisualStyleBackColor = true;
            btnFibonacci.Click += btnFibonacci_Click;
            // 
            // txtFibonacci
            // 
            txtFibonacci.Location = new Point(158, 41);
            txtFibonacci.Name = "txtFibonacci";
            txtFibonacci.Size = new Size(450, 31);
            txtFibonacci.TabIndex = 2;
            // 
            // lblFibonacciResult
            // 
            lblFibonacciResult.AutoSize = true;
            lblFibonacciResult.Location = new Point(614, 47);
            lblFibonacciResult.Name = "lblFibonacciResult";
            lblFibonacciResult.Size = new Size(137, 25);
            lblFibonacciResult.TabIndex = 1;
            lblFibonacciResult.Text = "Recursive Result";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(txtExponent);
            groupBox4.Controls.Add(txtBase);
            groupBox4.Controls.Add(btnPower);
            groupBox4.Controls.Add(lblPowerResult);
            groupBox4.Location = new Point(12, 317);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(754, 96);
            groupBox4.TabIndex = 4;
            groupBox4.TabStop = false;
            groupBox4.Text = "Recursive Power Calculation";
            // 
            // btnPower
            // 
            btnPower.Location = new Point(6, 33);
            btnPower.Name = "btnPower";
            btnPower.Size = new Size(146, 47);
            btnPower.TabIndex = 0;
            btnPower.Text = "CALCULATE";
            btnPower.UseVisualStyleBackColor = true;
            btnPower.Click += btnPower_Click;
            // 
            // lblPowerResult
            // 
            lblPowerResult.AutoSize = true;
            lblPowerResult.Location = new Point(614, 47);
            lblPowerResult.Name = "lblPowerResult";
            lblPowerResult.Size = new Size(123, 25);
            lblPowerResult.TabIndex = 1;
            lblPowerResult.Text = "RPower Result";
            // 
            // txtBase
            // 
            txtBase.Location = new Point(158, 44);
            txtBase.Name = "txtBase";
            txtBase.Size = new Size(221, 31);
            txtBase.TabIndex = 3;
            // 
            // txtExponent
            // 
            txtExponent.Location = new Point(387, 44);
            txtExponent.Name = "txtExponent";
            txtExponent.Size = new Size(221, 31);
            txtExponent.TabIndex = 4;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(778, 544);
            Controls.Add(groupBox3);
            Controls.Add(groupBox4);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button btnCalculateFactorial;
        private Label lblResult;
        private TextBox txtInput;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Button btnCalculateSum;
        private TextBox txtArrayInput;
        private Label lblSumResult;
        private GroupBox groupBox3;
        private Button btnFibonacci;
        private TextBox txtFibonacci;
        private Label lblFibonacciResult;
        private GroupBox groupBox4;
        private Button btnPower;
        private Label lblPowerResult;
        private TextBox txtExponent;
        private TextBox txtBase;
    }
}
