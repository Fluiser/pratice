namespace Practice
{
    partial class EditEmployee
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
            tableLayoutPanel1 = new TableLayoutPanel();
            serviceHouses = new TextBox();
            serviceStreets = new TextBox();
            education = new TextBox();
            dateEmployeement = new DateTimePicker();
            label1 = new Label();
            fullname = new TextBox();
            label2 = new Label();
            gender = new ComboBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            dateBirthday = new DateTimePicker();
            button1 = new Button();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 128F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 79.4117661F));
            tableLayoutPanel1.Controls.Add(serviceHouses, 1, 6);
            tableLayoutPanel1.Controls.Add(serviceStreets, 1, 5);
            tableLayoutPanel1.Controls.Add(education, 1, 4);
            tableLayoutPanel1.Controls.Add(dateEmployeement, 1, 3);
            tableLayoutPanel1.Controls.Add(label1, 0, 0);
            tableLayoutPanel1.Controls.Add(fullname, 1, 0);
            tableLayoutPanel1.Controls.Add(label2, 0, 1);
            tableLayoutPanel1.Controls.Add(gender, 1, 1);
            tableLayoutPanel1.Controls.Add(label3, 0, 2);
            tableLayoutPanel1.Controls.Add(label4, 0, 3);
            tableLayoutPanel1.Controls.Add(label5, 0, 4);
            tableLayoutPanel1.Controls.Add(label6, 0, 5);
            tableLayoutPanel1.Controls.Add(label7, 0, 6);
            tableLayoutPanel1.Controls.Add(dateBirthday, 1, 2);
            tableLayoutPanel1.Controls.Add(button1, 1, 7);
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 8;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 31F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 33F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 33F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 33F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 41F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tableLayoutPanel1.Size = new Size(399, 251);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // serviceHouses
            // 
            serviceHouses.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            serviceHouses.Location = new Point(131, 187);
            serviceHouses.Name = "serviceHouses";
            serviceHouses.Size = new Size(265, 23);
            serviceHouses.TabIndex = 13;
            // 
            // serviceStreets
            // 
            serviceStreets.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            serviceStreets.Location = new Point(131, 154);
            serviceStreets.Name = "serviceStreets";
            serviceStreets.Size = new Size(265, 23);
            serviceStreets.TabIndex = 12;
            // 
            // education
            // 
            education.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            education.Location = new Point(131, 126);
            education.Name = "education";
            education.Size = new Size(265, 23);
            education.TabIndex = 11;
            // 
            // dateEmployeement
            // 
            dateEmployeement.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dateEmployeement.Location = new Point(131, 93);
            dateEmployeement.Name = "dateEmployeement";
            dateEmployeement.Size = new Size(265, 23);
            dateEmployeement.TabIndex = 10;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(3, 0);
            label1.Name = "label1";
            label1.Size = new Size(34, 15);
            label1.TabIndex = 0;
            label1.Text = "ФИО";
            // 
            // fullname
            // 
            fullname.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            fullname.Location = new Point(131, 3);
            fullname.Name = "fullname";
            fullname.Size = new Size(265, 23);
            fullname.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(3, 31);
            label2.Name = "label2";
            label2.Size = new Size(30, 15);
            label2.TabIndex = 2;
            label2.Text = "Пол";
            // 
            // gender
            // 
            gender.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gender.FormattingEnabled = true;
            gender.Location = new Point(131, 34);
            gender.Name = "gender";
            gender.Size = new Size(265, 23);
            gender.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(3, 57);
            label3.Name = "label3";
            label3.Size = new Size(90, 15);
            label3.TabIndex = 4;
            label3.Text = "Дата рождения";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(3, 90);
            label4.Name = "label4";
            label4.Size = new Size(96, 30);
            label4.TabIndex = 5;
            label4.Text = "Дата приёма на работу";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(3, 123);
            label5.Name = "label5";
            label5.Size = new Size(80, 15);
            label5.TabIndex = 6;
            label5.Text = "Образование";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(3, 151);
            label6.Name = "label6";
            label6.Size = new Size(111, 30);
            label6.TabIndex = 7;
            label6.Text = "Ул. обслуживания жильцов";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(3, 184);
            label7.Name = "label7";
            label7.Size = new Size(121, 30);
            label7.TabIndex = 8;
            label7.Text = "Дома обслуживания жильцов";
            // 
            // dateBirthday
            // 
            dateBirthday.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dateBirthday.Location = new Point(131, 60);
            dateBirthday.Name = "dateBirthday";
            dateBirthday.Size = new Size(265, 23);
            dateBirthday.TabIndex = 9;
            // 
            // button1
            // 
            button1.Location = new Point(131, 228);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 14;
            button1.Text = "Сохранить";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // EditEmployee
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(400, 252);
            Controls.Add(tableLayoutPanel1);
            Name = "EditEmployee";
            Text = "EditEmployee";
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Label label1;
        private Label label2;
        private TextBox fullname;
        private TextBox serviceHouses;
        private TextBox serviceStreets;
        private TextBox education;
        private DateTimePicker dateEmployeement;
        private ComboBox gender;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private DateTimePicker dateBirthday;
        private Button button1;
    }
}