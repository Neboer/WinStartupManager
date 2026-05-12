namespace WinStartupManager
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
            listBox1 = new ListBox();
            label1 = new Label();
            ProcessNameText = new TextBox();
            ProcessStartBtn = new Button();
            ProcessStopBtn = new Button();
            label2 = new Label();
            label3 = new Label();
            ExecOnStartupCheck = new CheckBox();
            ExecPeriodicTimeCheck = new CheckBox();
            PeriodicMinutesText = new TextBox();
            label4 = new Label();
            ViewLogBtn = new Button();
            checkBox1 = new CheckBox();
            SaveBtn = new Button();
            DiscardChangeBtn = new Button();
            label5 = new Label();
            ClearLogBtn = new Button();
            AddProcessBtn = new Button();
            DelProcessBtn = new Button();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            label6 = new Label();
            ChooseProgFileLocDiag = new OpenFileDialog();
            ChooseProgExecdirDiag = new FolderBrowserDialog();
            textBox1 = new TextBox();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            button1 = new Button();
            button2 = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(12, 12);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(120, 412);
            listBox1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(144, 22);
            label1.Name = "label1";
            label1.Size = new Size(44, 17);
            label1.TabIndex = 1;
            label1.Text = "进程名";
            // 
            // ProcessNameText
            // 
            ProcessNameText.Location = new Point(206, 19);
            ProcessNameText.Name = "ProcessNameText";
            ProcessNameText.Size = new Size(232, 23);
            ProcessNameText.TabIndex = 3;
            // 
            // ProcessStartBtn
            // 
            ProcessStartBtn.Location = new Point(155, 21);
            ProcessStartBtn.Name = "ProcessStartBtn";
            ProcessStartBtn.Size = new Size(57, 23);
            ProcessStartBtn.TabIndex = 5;
            ProcessStartBtn.Text = "启动";
            ProcessStartBtn.UseVisualStyleBackColor = true;
            // 
            // ProcessStopBtn
            // 
            ProcessStopBtn.Location = new Point(231, 21);
            ProcessStopBtn.Name = "ProcessStopBtn";
            ProcessStopBtn.Size = new Size(54, 23);
            ProcessStopBtn.TabIndex = 6;
            ProcessStopBtn.Text = "停止";
            ProcessStopBtn.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(7, 24);
            label2.Name = "label2";
            label2.Size = new Size(56, 17);
            label2.TabIndex = 7;
            label2.Text = "状态控制";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(7, 62);
            label3.Name = "label3";
            label3.Size = new Size(56, 17);
            label3.TabIndex = 8;
            label3.Text = "执行时机";
            // 
            // ExecOnStartupCheck
            // 
            ExecOnStartupCheck.AutoSize = true;
            ExecOnStartupCheck.Location = new Point(69, 60);
            ExecOnStartupCheck.Name = "ExecOnStartupCheck";
            ExecOnStartupCheck.Size = new Size(63, 21);
            ExecOnStartupCheck.TabIndex = 9;
            ExecOnStartupCheck.Text = "启动时";
            ExecOnStartupCheck.UseVisualStyleBackColor = true;
            // 
            // ExecPeriodicTimeCheck
            // 
            ExecPeriodicTimeCheck.AutoSize = true;
            ExecPeriodicTimeCheck.Location = new Point(144, 60);
            ExecPeriodicTimeCheck.Name = "ExecPeriodicTimeCheck";
            ExecPeriodicTimeCheck.Size = new Size(51, 21);
            ExecPeriodicTimeCheck.TabIndex = 10;
            ExecPeriodicTimeCheck.Text = "间隔";
            ExecPeriodicTimeCheck.UseVisualStyleBackColor = true;
            // 
            // PeriodicMinutesText
            // 
            PeriodicMinutesText.Location = new Point(192, 59);
            PeriodicMinutesText.Name = "PeriodicMinutesText";
            PeriodicMinutesText.Size = new Size(55, 23);
            PeriodicMinutesText.TabIndex = 11;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(253, 62);
            label4.Name = "label4";
            label4.Size = new Size(32, 17);
            label4.TabIndex = 12;
            label4.Text = "分钟";
            // 
            // ViewLogBtn
            // 
            ViewLogBtn.Location = new Point(69, 97);
            ViewLogBtn.Name = "ViewLogBtn";
            ViewLogBtn.Size = new Size(76, 23);
            ViewLogBtn.TabIndex = 13;
            ViewLogBtn.Text = "查看日志";
            ViewLogBtn.UseVisualStyleBackColor = true;
            // 
            // checkBox1
            // 
            checkBox1.AutoCheck = false;
            checkBox1.AutoSize = true;
            checkBox1.ForeColor = SystemColors.GrayText;
            checkBox1.Location = new Point(69, 22);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(63, 21);
            checkBox1.TabIndex = 14;
            checkBox1.Text = "运行中";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // SaveBtn
            // 
            SaveBtn.Location = new Point(369, 401);
            SaveBtn.Name = "SaveBtn";
            SaveBtn.Size = new Size(69, 23);
            SaveBtn.TabIndex = 15;
            SaveBtn.Text = "保存修改";
            SaveBtn.UseVisualStyleBackColor = true;
            // 
            // DiscardChangeBtn
            // 
            DiscardChangeBtn.Location = new Point(294, 401);
            DiscardChangeBtn.Name = "DiscardChangeBtn";
            DiscardChangeBtn.Size = new Size(69, 23);
            DiscardChangeBtn.TabIndex = 16;
            DiscardChangeBtn.Text = "丢弃修改";
            DiscardChangeBtn.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(7, 100);
            label5.Name = "label5";
            label5.Size = new Size(56, 17);
            label5.TabIndex = 17;
            label5.Text = "日志管理";
            // 
            // ClearLogBtn
            // 
            ClearLogBtn.Location = new Point(151, 97);
            ClearLogBtn.Name = "ClearLogBtn";
            ClearLogBtn.Size = new Size(75, 23);
            ClearLogBtn.TabIndex = 18;
            ClearLogBtn.Text = "清空日志";
            ClearLogBtn.UseVisualStyleBackColor = true;
            // 
            // AddProcessBtn
            // 
            AddProcessBtn.Location = new Point(144, 401);
            AddProcessBtn.Name = "AddProcessBtn";
            AddProcessBtn.Size = new Size(69, 23);
            AddProcessBtn.TabIndex = 19;
            AddProcessBtn.Text = "添加新项";
            AddProcessBtn.UseVisualStyleBackColor = true;
            // 
            // DelProcessBtn
            // 
            DelProcessBtn.Location = new Point(219, 401);
            DelProcessBtn.Name = "DelProcessBtn";
            DelProcessBtn.Size = new Size(69, 23);
            DelProcessBtn.TabIndex = 20;
            DelProcessBtn.Text = "删除此项";
            DelProcessBtn.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(button2);
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(textBox4);
            groupBox1.Controls.Add(textBox3);
            groupBox1.Controls.Add(textBox2);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(textBox1);
            groupBox1.Controls.Add(label6);
            groupBox1.Location = new Point(143, 57);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(295, 166);
            groupBox1.TabIndex = 21;
            groupBox1.TabStop = false;
            groupBox1.Text = "执行参数";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(checkBox1);
            groupBox2.Controls.Add(ProcessStartBtn);
            groupBox2.Controls.Add(ProcessStopBtn);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(ClearLogBtn);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(ExecOnStartupCheck);
            groupBox2.Controls.Add(ExecPeriodicTimeCheck);
            groupBox2.Controls.Add(PeriodicMinutesText);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(ViewLogBtn);
            groupBox2.Location = new Point(143, 233);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(295, 157);
            groupBox2.TabIndex = 22;
            groupBox2.TabStop = false;
            groupBox2.Text = "控制面板";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(7, 68);
            label6.Name = "label6";
            label6.Size = new Size(56, 17);
            label6.TabIndex = 0;
            label6.Text = "额外参数";
            // 
            // ChooseProgFileLocDiag
            // 
            ChooseProgFileLocDiag.FileName = "ChooseProgFileLocDiag";
            ChooseProgFileLocDiag.Title = "选择程序路径";
            // 
            // ChooseProgExecdirDiag
            // 
            ChooseProgExecdirDiag.Description = "选择工作路径";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(75, 62);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(210, 23);
            textBox1.TabIndex = 1;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(7, 32);
            label7.Name = "label7";
            label7.Size = new Size(56, 17);
            label7.TabIndex = 2;
            label7.Text = "目标程序";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(7, 104);
            label8.Name = "label8";
            label8.Size = new Size(56, 17);
            label8.TabIndex = 3;
            label8.Text = "工作路径";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(7, 137);
            label9.Name = "label9";
            label9.Size = new Size(56, 17);
            label9.TabIndex = 4;
            label9.Text = "环境变量";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(75, 134);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(210, 23);
            textBox2.TabIndex = 5;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(75, 101);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(137, 23);
            textBox3.TabIndex = 6;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(75, 29);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(137, 23);
            textBox4.TabIndex = 7;
            // 
            // button1
            // 
            button1.Location = new Point(214, 29);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 8;
            button1.Text = "选择文件";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(214, 101);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 9;
            button2.Text = "选择路径";
            button2.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(459, 431);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(DelProcessBtn);
            Controls.Add(AddProcessBtn);
            Controls.Add(DiscardChangeBtn);
            Controls.Add(SaveBtn);
            Controls.Add(ProcessNameText);
            Controls.Add(label1);
            Controls.Add(listBox1);
            Name = "Form1";
            Text = "启动管理器";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox listBox1;
        private Label label1;
        private TextBox ProcessNameText;
        private Button ProcessStartBtn;
        private Button ProcessStopBtn;
        private Label label2;
        private Label label3;
        private CheckBox ExecOnStartupCheck;
        private CheckBox ExecPeriodicTimeCheck;
        private CheckBox ExecTimeStartup;
        private CheckBox ExecTimePeriodic;
        private TextBox PeriodicMinutesText;
        private Label label4;
        private Button ViewLogBtn;
        private CheckBox checkBox1;
        private Button SaveBtn;
        private Button DiscardChangeBtn;
        private Label label5;
        private Button ClearLogBtn;
        private Button AddProcessBtn;
        private Button DelProcessBtn;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Label label6;
        private OpenFileDialog ChooseProgFileLocDiag;
        private FolderBrowserDialog ChooseProgExecdirDiag;
        private Button button2;
        private Button button1;
        private TextBox textBox4;
        private TextBox textBox3;
        private TextBox textBox2;
        private Label label9;
        private Label label8;
        private Label label7;
        private TextBox textBox1;
    }
}
