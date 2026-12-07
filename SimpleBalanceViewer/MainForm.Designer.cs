namespace SimpleBalanceView
{
    partial class MainForm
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
            RefreshButton = new Button();
            TotalBalanceLabel = new Label();
            BalanceListBox = new ListBox();
            SettingButton = new Button();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            TotalBalanceUsageLabel = new Label();
            TodayBalanceUsageLabel = new Label();
            tabPage2 = new TabPage();
            label3 = new Label();
            TimeToDateTimePicker = new DateTimePicker();
            label2 = new Label();
            label1 = new Label();
            TimeRangeComboBox = new ComboBox();
            ProviderUsageRadioButton = new RadioButton();
            TotalUsageRadioButton = new RadioButton();
            ProviderUsageComboBox = new ComboBox();
            TimeFromDateTimePicker = new DateTimePicker();
            LastUpdateTimeLabel = new Label();
            UsagePlotPanel = new Panel();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            SuspendLayout();
            // 
            // RefreshButton
            // 
            RefreshButton.Location = new Point(676, 409);
            RefreshButton.Name = "RefreshButton";
            RefreshButton.Size = new Size(112, 34);
            RefreshButton.TabIndex = 0;
            RefreshButton.Text = "刷新";
            RefreshButton.UseVisualStyleBackColor = true;
            RefreshButton.Click += RefreshButton_Click;
            // 
            // TotalBalanceLabel
            // 
            TotalBalanceLabel.AutoSize = true;
            TotalBalanceLabel.Location = new Point(15, 15);
            TotalBalanceLabel.Name = "TotalBalanceLabel";
            TotalBalanceLabel.Size = new Size(202, 24);
            TotalBalanceLabel.TabIndex = 1;
            TotalBalanceLabel.Text = "总计余额：300.00 CNY";
            // 
            // BalanceListBox
            // 
            BalanceListBox.FormattingEnabled = true;
            BalanceListBox.Items.AddRange(new object[] { "Deepseek: 0.71 CNY (-0.21 CNY)", "Aliyun: 289.05 CNY (-1.98 CNY)" });
            BalanceListBox.Location = new Point(280, 15);
            BalanceListBox.Name = "BalanceListBox";
            BalanceListBox.Size = new Size(474, 316);
            BalanceListBox.TabIndex = 2;
            // 
            // SettingButton
            // 
            SettingButton.Location = new Point(558, 409);
            SettingButton.Name = "SettingButton";
            SettingButton.Size = new Size(112, 34);
            SettingButton.TabIndex = 5;
            SettingButton.Text = "设置";
            SettingButton.UseVisualStyleBackColor = true;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Location = new Point(12, 12);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(776, 391);
            tabControl1.TabIndex = 6;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(TotalBalanceUsageLabel);
            tabPage1.Controls.Add(TodayBalanceUsageLabel);
            tabPage1.Controls.Add(TotalBalanceLabel);
            tabPage1.Controls.Add(BalanceListBox);
            tabPage1.Location = new Point(4, 33);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(768, 354);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "主页";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // TotalBalanceUsageLabel
            // 
            TotalBalanceUsageLabel.AutoSize = true;
            TotalBalanceUsageLabel.Location = new Point(15, 63);
            TotalBalanceUsageLabel.Name = "TotalBalanceUsageLabel";
            TotalBalanceUsageLabel.Size = new Size(202, 24);
            TotalBalanceUsageLabel.TabIndex = 4;
            TotalBalanceUsageLabel.Text = "总计用量：310.31 CNY";
            // 
            // TodayBalanceUsageLabel
            // 
            TodayBalanceUsageLabel.AutoSize = true;
            TodayBalanceUsageLabel.Location = new Point(15, 39);
            TodayBalanceUsageLabel.Name = "TodayBalanceUsageLabel";
            TodayBalanceUsageLabel.Size = new Size(191, 24);
            TodayBalanceUsageLabel.TabIndex = 3;
            TodayBalanceUsageLabel.Text = "今日用量：51.40 CNY";
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(UsagePlotPanel);
            tabPage2.Controls.Add(label3);
            tabPage2.Controls.Add(TimeToDateTimePicker);
            tabPage2.Controls.Add(label2);
            tabPage2.Controls.Add(label1);
            tabPage2.Controls.Add(TimeRangeComboBox);
            tabPage2.Controls.Add(ProviderUsageRadioButton);
            tabPage2.Controls.Add(TotalUsageRadioButton);
            tabPage2.Controls.Add(ProviderUsageComboBox);
            tabPage2.Controls.Add(TimeFromDateTimePicker);
            tabPage2.Location = new Point(4, 33);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(768, 354);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "用量";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(219, 93);
            label3.Name = "label3";
            label3.Size = new Size(28, 24);
            label3.TabIndex = 9;
            label3.Text = "到";
            // 
            // TimeToDateTimePicker
            // 
            TimeToDateTimePicker.Location = new Point(253, 88);
            TimeToDateTimePicker.Name = "TimeToDateTimePicker";
            TimeToDateTimePicker.Size = new Size(509, 30);
            TimeToDateTimePicker.TabIndex = 8;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(219, 55);
            label2.Name = "label2";
            label2.Size = new Size(28, 24);
            label2.TabIndex = 7;
            label2.Text = "从";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 55);
            label1.Name = "label1";
            label1.Size = new Size(82, 24);
            label1.TabIndex = 6;
            label1.Text = "时间维度";
            // 
            // TimeRangeComboBox
            // 
            TimeRangeComboBox.FormattingEnabled = true;
            TimeRangeComboBox.Items.AddRange(new object[] { "今天", "昨天", "近7天", "近30天", "本月", "上月", "自定义" });
            TimeRangeComboBox.Location = new Point(90, 52);
            TimeRangeComboBox.Name = "TimeRangeComboBox";
            TimeRangeComboBox.Size = new Size(123, 32);
            TimeRangeComboBox.TabIndex = 5;
            // 
            // ProviderUsageRadioButton
            // 
            ProviderUsageRadioButton.AutoSize = true;
            ProviderUsageRadioButton.Location = new Point(124, 13);
            ProviderUsageRadioButton.Name = "ProviderUsageRadioButton";
            ProviderUsageRadioButton.Size = new Size(89, 28);
            ProviderUsageRadioButton.TabIndex = 4;
            ProviderUsageRadioButton.Text = "提供方";
            ProviderUsageRadioButton.UseVisualStyleBackColor = true;
            // 
            // TotalUsageRadioButton
            // 
            TotalUsageRadioButton.AutoSize = true;
            TotalUsageRadioButton.Checked = true;
            TotalUsageRadioButton.Location = new Point(11, 13);
            TotalUsageRadioButton.Name = "TotalUsageRadioButton";
            TotalUsageRadioButton.Size = new Size(107, 28);
            TotalUsageRadioButton.TabIndex = 3;
            TotalUsageRadioButton.TabStop = true;
            TotalUsageRadioButton.Text = "总计用量";
            TotalUsageRadioButton.UseVisualStyleBackColor = true;
            // 
            // ProviderUsageComboBox
            // 
            ProviderUsageComboBox.FormattingEnabled = true;
            ProviderUsageComboBox.Location = new Point(219, 12);
            ProviderUsageComboBox.Name = "ProviderUsageComboBox";
            ProviderUsageComboBox.Size = new Size(543, 32);
            ProviderUsageComboBox.TabIndex = 2;
            // 
            // TimeFromDateTimePicker
            // 
            TimeFromDateTimePicker.Location = new Point(253, 52);
            TimeFromDateTimePicker.Name = "TimeFromDateTimePicker";
            TimeFromDateTimePicker.Size = new Size(509, 30);
            TimeFromDateTimePicker.TabIndex = 1;
            // 
            // LastUpdateTimeLabel
            // 
            LastUpdateTimeLabel.AutoSize = true;
            LastUpdateTimeLabel.Location = new Point(16, 414);
            LastUpdateTimeLabel.Name = "LastUpdateTimeLabel";
            LastUpdateTimeLabel.Size = new Size(407, 24);
            LastUpdateTimeLabel.TabIndex = 5;
            LastUpdateTimeLabel.Text = "上一次更新：2026-12-07 21:52:54 （1小时前）";
            // 
            // UsagePlotPanel
            // 
            UsagePlotPanel.Location = new Point(11, 124);
            UsagePlotPanel.Name = "UsagePlotPanel";
            UsagePlotPanel.Size = new Size(751, 224);
            UsagePlotPanel.TabIndex = 10;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(LastUpdateTimeLabel);
            Controls.Add(tabControl1);
            Controls.Add(SettingButton);
            Controls.Add(RefreshButton);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MaximumSize = new Size(822, 506);
            MinimumSize = new Size(822, 506);
            Name = "MainForm";
            Text = "Simple Balance Viewer";
            Load += MainForm_Load;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button RefreshButton;
        private Label TotalBalanceLabel;
        private ListBox BalanceListBox;
        private Button SettingButton;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private Label TodayBalanceUsageLabel;
        private Label TotalBalanceUsageLabel;
        private Label LastUpdateTimeLabel;
        private ListBox listBox1;
        private DateTimePicker TimeFromDateTimePicker;
        private ComboBox ProviderUsageComboBox;
        private RadioButton ProviderUsageRadioButton;
        private RadioButton TotalUsageRadioButton;
        private ComboBox TimeRangeComboBox;
        private Label label1;
        private Label label2;
        private Label label3;
        private DateTimePicker TimeToDateTimePicker;
        private Panel UsagePlotPanel;
    }
}
