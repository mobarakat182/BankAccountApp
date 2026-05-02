namespace BankAccountApp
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
            label1 = new Label();
            label2 = new Label();
            OwnerTxt = new TextBox();
            AmountNum = new NumericUpDown();
            BankAccountsGrid = new DataGridView();
            Deposit = new Button();
            WithdrawBtn = new Button();
            CreatAccountBtn = new Button();
            label3 = new Label();
            label4 = new Label();
            InterestRateNum = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)AmountNum).BeginInit();
            ((System.ComponentModel.ISupportInitialize)BankAccountsGrid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)InterestRateNum).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(43, 37);
            label1.Name = "label1";
            label1.Size = new Size(129, 41);
            label1.TabIndex = 0;
            label1.Text = "Owner : ";
            label1.Click += label1_Click_1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(54, 395);
            label2.Name = "label2";
            label2.Size = new Size(148, 41);
            label2.TabIndex = 1;
            label2.Text = "Amount : ";
            label2.Click += label2_Click;
            // 
            // OwnerTxt
            // 
            OwnerTxt.Location = new Point(173, 46);
            OwnerTxt.Multiline = true;
            OwnerTxt.Name = "OwnerTxt";
            OwnerTxt.Size = new Size(248, 32);
            OwnerTxt.TabIndex = 2;
            // 
            // AmountNum
            // 
            AmountNum.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            AmountNum.Location = new Point(195, 396);
            AmountNum.Margin = new Padding(6);
            AmountNum.Maximum = new decimal(new int[] { 99999999, 0, 0, 0 });
            AmountNum.Minimum = new decimal(new int[] { 99999999, 0, 0, int.MinValue });
            AmountNum.Name = "AmountNum";
            AmountNum.Size = new Size(231, 47);
            AmountNum.TabIndex = 3;
            AmountNum.ValueChanged += numericUpDown1_ValueChanged;
            // 
            // BankAccountsGrid
            // 
            BankAccountsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            BankAccountsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            BankAccountsGrid.Location = new Point(483, 37);
            BankAccountsGrid.Name = "BankAccountsGrid";
            BankAccountsGrid.RowHeadersWidth = 51;
            BankAccountsGrid.Size = new Size(625, 339);
            BankAccountsGrid.TabIndex = 4;
            // 
            // Deposit
            // 
            Deposit.Location = new Point(499, 396);
            Deposit.Name = "Deposit";
            Deposit.Size = new Size(243, 73);
            Deposit.TabIndex = 5;
            Deposit.Text = "Deposit";
            Deposit.UseVisualStyleBackColor = true;
            Deposit.Click += Deposit_Click;
            // 
            // WithdrawBtn
            // 
            WithdrawBtn.Location = new Point(794, 395);
            WithdrawBtn.Name = "WithdrawBtn";
            WithdrawBtn.Size = new Size(253, 74);
            WithdrawBtn.TabIndex = 6;
            WithdrawBtn.Text = "Withdraw";
            WithdrawBtn.UseVisualStyleBackColor = true;
            WithdrawBtn.Click += WithdrawBtn_Click;
            // 
            // CreatAccountBtn
            // 
            CreatAccountBtn.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CreatAccountBtn.Location = new Point(173, 209);
            CreatAccountBtn.Name = "CreatAccountBtn";
            CreatAccountBtn.Size = new Size(243, 73);
            CreatAccountBtn.TabIndex = 7;
            CreatAccountBtn.Text = "Creat Account";
            CreatAccountBtn.UseVisualStyleBackColor = true;
            CreatAccountBtn.Click += CreatAccountBtn_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(0, 0);
            label3.Name = "label3";
            label3.Size = new Size(50, 20);
            label3.TabIndex = 8;
            label3.Text = "label3";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(12, 120);
            label4.Name = "label4";
            label4.Size = new Size(194, 31);
            label4.TabIndex = 9;
            label4.Text = "InterestRate ( % ) ";
            label4.Click += label4_Click;
            // 
            // InterestRateNum
            // 
            InterestRateNum.Location = new Point(231, 120);
            InterestRateNum.Name = "InterestRateNum";
            InterestRateNum.Size = new Size(185, 27);
            InterestRateNum.TabIndex = 10;
            InterestRateNum.ValueChanged += numericUpDown1_ValueChanged_3;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1135, 481);
            Controls.Add(InterestRateNum);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(CreatAccountBtn);
            Controls.Add(WithdrawBtn);
            Controls.Add(Deposit);
            Controls.Add(BankAccountsGrid);
            Controls.Add(AmountNum);
            Controls.Add(OwnerTxt);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)AmountNum).EndInit();
            ((System.ComponentModel.ISupportInitialize)BankAccountsGrid).EndInit();
            ((System.ComponentModel.ISupportInitialize)InterestRateNum).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox OwnerTxt;
        private NumericUpDown AmountNum;
        private DataGridView BankAccountsGrid;
        private Button Deposit;
        private Button WithdrawBtn;
        private Button CreatAccountBtn;
        private Label label3;
        private Label label4;
        private NumericUpDown InterestRateNum;
    }
}
