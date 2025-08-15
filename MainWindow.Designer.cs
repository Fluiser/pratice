namespace Practice
{
    partial class MainWindow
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
            tableLayoutPanel1 = new TableLayoutPanel();
            menuStrip1 = new MenuStrip();
            FileToolStripMenuItem = new ToolStripMenuItem();
            OpenFileToolStripMenuItem = new ToolStripMenuItem();
            SaveToolStripMenuItem = new ToolStripMenuItem();
            SaveAsToolStripMenuItem1 = new ToolStripMenuItem();
            AboutToolStripMenuItem1 = new ToolStripMenuItem();
            dataGridView = new DataGridView();
            Fullname = new DataGridViewTextBoxColumn();
            Gender = new DataGridViewTextBoxColumn();
            Birthday = new DataGridViewTextBoxColumn();
            DateEmployment = new DataGridViewTextBoxColumn();
            Education = new DataGridViewTextBoxColumn();
            StreetService = new DataGridViewTextBoxColumn();
            ServiceHouse = new DataGridViewTextBoxColumn();
            Addbutton = new Button();
            deleteButton = new Button();
            generalTaskButton = new Button();
            tableLayoutPanel1.SuspendLayout();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 101F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 104F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 84.8728256F));
            tableLayoutPanel1.Controls.Add(menuStrip1, 0, 0);
            tableLayoutPanel1.Controls.Add(dataGridView, 0, 1);
            tableLayoutPanel1.Controls.Add(Addbutton, 0, 2);
            tableLayoutPanel1.Controls.Add(deleteButton, 1, 2);
            tableLayoutPanel1.Controls.Add(generalTaskButton, 2, 2);
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPanel1.Size = new Size(747, 453);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = SystemColors.ControlLightLight;
            tableLayoutPanel1.SetColumnSpan(menuStrip1, 3);
            menuStrip1.Items.AddRange(new ToolStripItem[] { FileToolStripMenuItem, AboutToolStripMenuItem1 });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(747, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // FileToolStripMenuItem
            // 
            FileToolStripMenuItem.BackColor = SystemColors.InactiveCaption;
            FileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { OpenFileToolStripMenuItem, SaveToolStripMenuItem, SaveAsToolStripMenuItem1 });
            FileToolStripMenuItem.Name = "FileToolStripMenuItem";
            FileToolStripMenuItem.Size = new Size(48, 20);
            FileToolStripMenuItem.Text = "Файл";
            // 
            // OpenFileToolStripMenuItem
            // 
            OpenFileToolStripMenuItem.Name = "OpenFileToolStripMenuItem";
            OpenFileToolStripMenuItem.Size = new Size(225, 22);
            OpenFileToolStripMenuItem.Text = "Открыть (Ctrl+O)";
            OpenFileToolStripMenuItem.Click += OpenFileToolStripMenuItem_Click;
            // 
            // SaveToolStripMenuItem
            // 
            SaveToolStripMenuItem.Name = "SaveToolStripMenuItem";
            SaveToolStripMenuItem.Size = new Size(225, 22);
            SaveToolStripMenuItem.Text = "Сохранить (ctrl+s)";
            SaveToolStripMenuItem.Click += SaveToolStripMenuItem_Click;
            // 
            // SaveAsToolStripMenuItem1
            // 
            SaveAsToolStripMenuItem1.Name = "SaveAsToolStripMenuItem1";
            SaveAsToolStripMenuItem1.Size = new Size(225, 22);
            SaveAsToolStripMenuItem1.Text = "Сохранить как (ctrl+shift+s)";
            SaveAsToolStripMenuItem1.Click += SaveAsToolStripMenuItem1_Click;
            // 
            // AboutToolStripMenuItem1
            // 
            AboutToolStripMenuItem1.BackColor = SystemColors.InactiveCaption;
            AboutToolStripMenuItem1.Name = "AboutToolStripMenuItem1";
            AboutToolStripMenuItem1.Size = new Size(94, 20);
            AboutToolStripMenuItem1.Text = "О программе";
            AboutToolStripMenuItem1.Click += AboutToolStripMenuItem1_Click;
            // 
            // dataGridView
            // 
            dataGridView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView.BackgroundColor = SystemColors.ActiveBorder;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Columns.AddRange(new DataGridViewColumn[] { Fullname, Gender, Birthday, DateEmployment, Education, StreetService, ServiceHouse });
            tableLayoutPanel1.SetColumnSpan(dataGridView, 3);
            dataGridView.Location = new Point(3, 27);
            dataGridView.Name = "dataGridView";
            dataGridView.Size = new Size(741, 393);
            dataGridView.TabIndex = 1;
            dataGridView.DoubleClick += dataGridView_DoubleClick;
            dataGridView.KeyDown += dataGridView_KeyDown;
            // 
            // Fullname
            // 
            Fullname.Frozen = true;
            Fullname.HeaderText = "ФИО";
            Fullname.Name = "Fullname";
            Fullname.ReadOnly = true;
            // 
            // Gender
            // 
            Gender.Frozen = true;
            Gender.HeaderText = "Пол";
            Gender.Name = "Gender";
            Gender.ReadOnly = true;
            // 
            // Birthday
            // 
            Birthday.Frozen = true;
            Birthday.HeaderText = "День рождения";
            Birthday.Name = "Birthday";
            Birthday.ReadOnly = true;
            // 
            // DateEmployment
            // 
            DateEmployment.Frozen = true;
            DateEmployment.HeaderText = "Дата приёма на работу";
            DateEmployment.Name = "DateEmployment";
            DateEmployment.ReadOnly = true;
            // 
            // Education
            // 
            Education.Frozen = true;
            Education.HeaderText = "Образование";
            Education.Name = "Education";
            Education.ReadOnly = true;
            // 
            // StreetService
            // 
            StreetService.Frozen = true;
            StreetService.HeaderText = "Ул. обслуживания";
            StreetService.Name = "StreetService";
            StreetService.ReadOnly = true;
            // 
            // ServiceHouse
            // 
            ServiceHouse.Frozen = true;
            ServiceHouse.HeaderText = "Дома обслуживания";
            ServiceHouse.Name = "ServiceHouse";
            ServiceHouse.ReadOnly = true;
            // 
            // Addbutton
            // 
            Addbutton.Location = new Point(3, 426);
            Addbutton.Name = "Addbutton";
            Addbutton.Size = new Size(95, 24);
            Addbutton.TabIndex = 2;
            Addbutton.Text = "[ + ] Добавить";
            Addbutton.UseVisualStyleBackColor = true;
            Addbutton.Click += Addbutton_Click;
            // 
            // deleteButton
            // 
            deleteButton.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            deleteButton.Location = new Point(104, 426);
            deleteButton.Name = "deleteButton";
            deleteButton.Size = new Size(98, 24);
            deleteButton.TabIndex = 3;
            deleteButton.Text = "[ X ] Удалить";
            deleteButton.UseVisualStyleBackColor = true;
            deleteButton.Click += deleteButton_Click;
            // 
            // generalTaskButton
            // 
            generalTaskButton.Location = new Point(208, 426);
            generalTaskButton.Name = "generalTaskButton";
            generalTaskButton.Size = new Size(134, 23);
            generalTaskButton.TabIndex = 4;
            generalTaskButton.Text = "Основное задание";
            generalTaskButton.UseVisualStyleBackColor = true;
            generalTaskButton.Click += generalTaskButton_Click;
            // 
            // MainWindow
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(747, 455);
            Controls.Add(tableLayoutPanel1);
            Name = "MainWindow";
            Text = "Practice";
            KeyDown += MainWindow_KeyDown;
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem FileToolStripMenuItem;
        private ToolStripMenuItem SaveToolStripMenuItem;
        private ToolStripMenuItem SaveAsToolStripMenuItem1;
        private ToolStripMenuItem AboutToolStripMenuItem1;
        private DataGridView dataGridView;
        private Button Addbutton;
        private ToolStripMenuItem OpenFileToolStripMenuItem;
        private DataGridViewTextBoxColumn Fullname;
        private DataGridViewTextBoxColumn Gender;
        private DataGridViewTextBoxColumn Birthday;
        private DataGridViewTextBoxColumn DateEmployment;
        private DataGridViewTextBoxColumn Education;
        private DataGridViewTextBoxColumn StreetService;
        private DataGridViewTextBoxColumn ServiceHouse;
        private Button deleteButton;
        private Button generalTaskButton;
    }
}
