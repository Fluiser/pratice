namespace Practice
{
    partial class GeneralTask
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
            firstComboBox = new ComboBox();
            secondComboBox = new ComboBox();
            secondNum = new NumericUpDown();
            firstNum = new NumericUpDown();
            groupBox1 = new GroupBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            searchButton = new Button();
            tableLayoutPanel1 = new TableLayoutPanel();
            dataGridView1 = new DataGridView();
            Column1 = new DataGridViewTextBoxColumn();
            Column3 = new DataGridViewTextBoxColumn();
            Column2 = new DataGridViewTextBoxColumn();
            Column4 = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)secondNum).BeginInit();
            ((System.ComponentModel.ISupportInitialize)firstNum).BeginInit();
            groupBox1.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // firstComboBox
            // 
            firstComboBox.FormattingEnabled = true;
            firstComboBox.Location = new Point(6, 22);
            firstComboBox.Name = "firstComboBox";
            firstComboBox.Size = new Size(121, 23);
            firstComboBox.TabIndex = 0;
            // 
            // secondComboBox
            // 
            secondComboBox.FormattingEnabled = true;
            secondComboBox.Location = new Point(6, 50);
            secondComboBox.Name = "secondComboBox";
            secondComboBox.Size = new Size(121, 23);
            secondComboBox.TabIndex = 1;
            // 
            // secondNum
            // 
            secondNum.Location = new Point(162, 51);
            secondNum.Name = "secondNum";
            secondNum.Size = new Size(60, 23);
            secondNum.TabIndex = 2;
            secondNum.Value = new decimal(new int[] { 2, 0, 0, 0 });
            secondNum.ValueChanged += numericUpDown1_ValueChanged;
            // 
            // firstNum
            // 
            firstNum.Location = new Point(162, 22);
            firstNum.Name = "firstNum";
            firstNum.Size = new Size(60, 23);
            firstNum.TabIndex = 3;
            firstNum.Value = new decimal(new int[] { 2, 0, 0, 0 });
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(secondNum);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(searchButton);
            groupBox1.Controls.Add(firstNum);
            groupBox1.Controls.Add(secondComboBox);
            groupBox1.Controls.Add(firstComboBox);
            groupBox1.Location = new Point(3, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(261, 118);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Параметры поиска";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(228, 40);
            label3.Name = "label3";
            label3.Size = new Size(16, 15);
            label3.TabIndex = 7;
            label3.Text = "И";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(133, 53);
            label2.Name = "label2";
            label2.Size = new Size(23, 15);
            label2.TabIndex = 6;
            label2.Text = ">=";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(133, 25);
            label1.Name = "label1";
            label1.Size = new Size(23, 15);
            label1.TabIndex = 5;
            label1.Text = ">=";
            // 
            // searchButton
            // 
            searchButton.Location = new Point(82, 89);
            searchButton.Name = "searchButton";
            searchButton.Size = new Size(121, 23);
            searchButton.TabIndex = 4;
            searchButton.Text = "Поиск";
            searchButton.UseVisualStyleBackColor = true;
            searchButton.Click += searchButton_Click;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(groupBox1, 0, 0);
            tableLayoutPanel1.Controls.Add(dataGridView1, 0, 1);
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 125F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 68.8946F));
            tableLayoutPanel1.Size = new Size(849, 466);
            tableLayoutPanel1.TabIndex = 5;
            // 
            // dataGridView1
            // 
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Column1, Column3, Column2, Column4 });
            dataGridView1.Location = new Point(3, 128);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(843, 335);
            dataGridView1.TabIndex = 5;
            // 
            // Column1
            // 
            Column1.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            Column1.HeaderText = "Улица";
            Column1.Name = "Column1";
            // 
            // Column3
            // 
            Column3.HeaderText = "Сколько людей профессии обслуживает";
            Column3.Name = "Column3";
            Column3.Width = 300;
            // 
            // Column2
            // 
            Column2.HeaderText = "Сколько людей в общем обслуживают";
            Column2.Name = "Column2";
            // 
            // Column4
            // 
            Column4.HeaderText = "Дома обслуживания";
            Column4.Name = "Column4";
            Column4.Width = 300;
            // 
            // GeneralTask
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(848, 464);
            Controls.Add(tableLayoutPanel1);
            Name = "GeneralTask";
            Text = "GeneralTask";
            ((System.ComponentModel.ISupportInitialize)secondNum).EndInit();
            ((System.ComponentModel.ISupportInitialize)firstNum).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ComboBox firstComboBox;
        private ComboBox secondComboBox;
        private NumericUpDown secondNum;
        private NumericUpDown firstNum;
        private GroupBox groupBox1;
        private Button searchButton;
        private Label label2;
        private Label label1;
        private Label label3;
        private TableLayoutPanel tableLayoutPanel1;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column3;
        private DataGridViewTextBoxColumn Column2;
        private DataGridViewTextBoxColumn Column4;
    }
}