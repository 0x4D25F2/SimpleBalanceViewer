namespace SimpleBalanceView
{
    partial class SettingForm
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
            SettingTabControl = new TabControl();
            ProviderTabPage = new TabPage();
            DeleteButton = new Button();
            MoveDownButton = new Button();
            MoveUpButton = new Button();
            groupBox1 = new GroupBox();
            CouponIdLabel = new Label();
            CouponIdTextBox = new TextBox();
            KeySecretLabel = new Label();
            KeySecretTextBox = new TextBox();
            KeyIdLabel = new Label();
            KeyIdTextBox = new TextBox();
            ApiKeyLabel = new Label();
            ApiKeyTextBox = new TextBox();
            label3 = new Label();
            NameTextBox = new TextBox();
            ApiUrlLabel = new Label();
            ApiUrlTextBox = new TextBox();
            BalanceApiTypeComboBox = new ComboBox();
            label1 = new Label();
            NewProviderButton = new Button();
            ProviderListBox = new ListBox();
            MiscTabPage = new TabPage();
            VersionLabel = new Label();
            EstimateUsageCheckBox = new CheckBox();
            AutoBootCheckBox = new CheckBox();
            label2 = new Label();
            AutoUpdateLabel2 = new Label();
            AutoUpdateLabel1 = new Label();
            numericUpDown1 = new NumericUpDown();
            AutoUpdateDataCheckBox = new CheckBox();
            ApplyButton = new Button();
            CurrencyLabel = new Label();
            CurrencyComboBox = new ComboBox();
            SettingTabControl.SuspendLayout();
            ProviderTabPage.SuspendLayout();
            groupBox1.SuspendLayout();
            MiscTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            SuspendLayout();
            // 
            // SettingTabControl
            // 
            SettingTabControl.Controls.Add(ProviderTabPage);
            SettingTabControl.Controls.Add(MiscTabPage);
            SettingTabControl.Location = new Point(12, 12);
            SettingTabControl.Name = "SettingTabControl";
            SettingTabControl.SelectedIndex = 0;
            SettingTabControl.Size = new Size(754, 395);
            SettingTabControl.TabIndex = 0;
            // 
            // ProviderTabPage
            // 
            ProviderTabPage.Controls.Add(DeleteButton);
            ProviderTabPage.Controls.Add(MoveDownButton);
            ProviderTabPage.Controls.Add(MoveUpButton);
            ProviderTabPage.Controls.Add(groupBox1);
            ProviderTabPage.Controls.Add(NewProviderButton);
            ProviderTabPage.Controls.Add(ProviderListBox);
            ProviderTabPage.Location = new Point(4, 33);
            ProviderTabPage.Name = "ProviderTabPage";
            ProviderTabPage.Padding = new Padding(3);
            ProviderTabPage.Size = new Size(746, 358);
            ProviderTabPage.TabIndex = 0;
            ProviderTabPage.Text = "模型提供方";
            ProviderTabPage.UseVisualStyleBackColor = true;
            // 
            // DeleteButton
            // 
            DeleteButton.Location = new Point(251, 135);
            DeleteButton.Name = "DeleteButton";
            DeleteButton.Size = new Size(112, 34);
            DeleteButton.TabIndex = 7;
            DeleteButton.Text = "删除";
            DeleteButton.UseVisualStyleBackColor = true;
            // 
            // MoveDownButton
            // 
            MoveDownButton.Location = new Point(251, 95);
            MoveDownButton.Name = "MoveDownButton";
            MoveDownButton.Size = new Size(112, 34);
            MoveDownButton.TabIndex = 6;
            MoveDownButton.Text = "下移";
            MoveDownButton.UseVisualStyleBackColor = true;
            // 
            // MoveUpButton
            // 
            MoveUpButton.Location = new Point(251, 55);
            MoveUpButton.Name = "MoveUpButton";
            MoveUpButton.Size = new Size(112, 34);
            MoveUpButton.TabIndex = 5;
            MoveUpButton.Text = "上移";
            MoveUpButton.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(CurrencyLabel);
            groupBox1.Controls.Add(CurrencyComboBox);
            groupBox1.Controls.Add(CouponIdLabel);
            groupBox1.Controls.Add(CouponIdTextBox);
            groupBox1.Controls.Add(KeySecretLabel);
            groupBox1.Controls.Add(KeySecretTextBox);
            groupBox1.Controls.Add(KeyIdLabel);
            groupBox1.Controls.Add(KeyIdTextBox);
            groupBox1.Controls.Add(ApiKeyLabel);
            groupBox1.Controls.Add(ApiKeyTextBox);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(NameTextBox);
            groupBox1.Controls.Add(ApiUrlLabel);
            groupBox1.Controls.Add(ApiUrlTextBox);
            groupBox1.Controls.Add(BalanceApiTypeComboBox);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(369, 15);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(371, 332);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "提供方配置";
            // 
            // CouponIdLabel
            // 
            CouponIdLabel.AutoSize = true;
            CouponIdLabel.Enabled = false;
            CouponIdLabel.Location = new Point(6, 292);
            CouponIdLabel.Name = "CouponIdLabel";
            CouponIdLabel.Size = new Size(100, 24);
            CouponIdLabel.TabIndex = 15;
            CouponIdLabel.Text = "优惠券编号";
            // 
            // CouponIdTextBox
            // 
            CouponIdTextBox.Enabled = false;
            CouponIdTextBox.Location = new Point(123, 289);
            CouponIdTextBox.Name = "CouponIdTextBox";
            CouponIdTextBox.Size = new Size(242, 30);
            CouponIdTextBox.TabIndex = 14;
            // 
            // KeySecretLabel
            // 
            KeySecretLabel.AutoSize = true;
            KeySecretLabel.Enabled = false;
            KeySecretLabel.Location = new Point(6, 256);
            KeySecretLabel.Name = "KeySecretLabel";
            KeySecretLabel.Size = new Size(111, 24);
            KeySecretLabel.TabIndex = 13;
            KeySecretLabel.Text = "KEY SECRET";
            // 
            // KeySecretTextBox
            // 
            KeySecretTextBox.Enabled = false;
            KeySecretTextBox.Location = new Point(123, 253);
            KeySecretTextBox.Name = "KeySecretTextBox";
            KeySecretTextBox.PasswordChar = '*';
            KeySecretTextBox.Size = new Size(242, 30);
            KeySecretTextBox.TabIndex = 12;
            // 
            // KeyIdLabel
            // 
            KeyIdLabel.AutoSize = true;
            KeyIdLabel.Enabled = false;
            KeyIdLabel.Location = new Point(6, 220);
            KeyIdLabel.Name = "KeyIdLabel";
            KeyIdLabel.Size = new Size(66, 24);
            KeyIdLabel.TabIndex = 11;
            KeyIdLabel.Text = "KEY ID";
            // 
            // KeyIdTextBox
            // 
            KeyIdTextBox.Enabled = false;
            KeyIdTextBox.Location = new Point(92, 217);
            KeyIdTextBox.Name = "KeyIdTextBox";
            KeyIdTextBox.Size = new Size(273, 30);
            KeyIdTextBox.TabIndex = 10;
            // 
            // ApiKeyLabel
            // 
            ApiKeyLabel.AutoSize = true;
            ApiKeyLabel.Location = new Point(6, 184);
            ApiKeyLabel.Name = "ApiKeyLabel";
            ApiKeyLabel.Size = new Size(80, 24);
            ApiKeyLabel.TabIndex = 9;
            ApiKeyLabel.Text = "API 密钥";
            // 
            // ApiKeyTextBox
            // 
            ApiKeyTextBox.Location = new Point(92, 181);
            ApiKeyTextBox.Name = "ApiKeyTextBox";
            ApiKeyTextBox.PasswordChar = '*';
            ApiKeyTextBox.Size = new Size(273, 30);
            ApiKeyTextBox.TabIndex = 8;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 36);
            label3.Name = "label3";
            label3.Size = new Size(46, 24);
            label3.TabIndex = 7;
            label3.Text = "名称";
            // 
            // NameTextBox
            // 
            NameTextBox.Location = new Point(92, 33);
            NameTextBox.Name = "NameTextBox";
            NameTextBox.Size = new Size(273, 30);
            NameTextBox.TabIndex = 6;
            // 
            // ApiUrlLabel
            // 
            ApiUrlLabel.AutoSize = true;
            ApiUrlLabel.Enabled = false;
            ApiUrlLabel.Location = new Point(6, 148);
            ApiUrlLabel.Name = "ApiUrlLabel";
            ApiUrlLabel.Size = new Size(80, 24);
            ApiUrlLabel.TabIndex = 5;
            ApiUrlLabel.Text = "API 地址";
            // 
            // ApiUrlTextBox
            // 
            ApiUrlTextBox.Location = new Point(92, 145);
            ApiUrlTextBox.Name = "ApiUrlTextBox";
            ApiUrlTextBox.Size = new Size(273, 30);
            ApiUrlTextBox.TabIndex = 4;
            // 
            // BalanceApiTypeComboBox
            // 
            BalanceApiTypeComboBox.FormattingEnabled = true;
            BalanceApiTypeComboBox.ImeMode = ImeMode.NoControl;
            BalanceApiTypeComboBox.Items.AddRange(new object[] { "DeepSeek", "阿里云百炼", "阿里云卡券", "New API" });
            BalanceApiTypeComboBox.Location = new Point(92, 69);
            BalanceApiTypeComboBox.Name = "BalanceApiTypeComboBox";
            BalanceApiTypeComboBox.Size = new Size(273, 32);
            BalanceApiTypeComboBox.TabIndex = 2;
            BalanceApiTypeComboBox.SelectedIndexChanged += BalanceApiTypeComboBox_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 72);
            label1.Name = "label1";
            label1.Size = new Size(80, 24);
            label1.TabIndex = 3;
            label1.Text = "API 类型";
            // 
            // NewProviderButton
            // 
            NewProviderButton.Location = new Point(251, 15);
            NewProviderButton.Name = "NewProviderButton";
            NewProviderButton.Size = new Size(112, 34);
            NewProviderButton.TabIndex = 1;
            NewProviderButton.Text = "新建";
            NewProviderButton.UseVisualStyleBackColor = true;
            // 
            // ProviderListBox
            // 
            ProviderListBox.FormattingEnabled = true;
            ProviderListBox.Location = new Point(6, 15);
            ProviderListBox.Name = "ProviderListBox";
            ProviderListBox.Size = new Size(239, 292);
            ProviderListBox.TabIndex = 0;
            // 
            // MiscTabPage
            // 
            MiscTabPage.Controls.Add(VersionLabel);
            MiscTabPage.Controls.Add(EstimateUsageCheckBox);
            MiscTabPage.Controls.Add(AutoBootCheckBox);
            MiscTabPage.Controls.Add(label2);
            MiscTabPage.Controls.Add(AutoUpdateLabel2);
            MiscTabPage.Controls.Add(AutoUpdateLabel1);
            MiscTabPage.Controls.Add(numericUpDown1);
            MiscTabPage.Controls.Add(AutoUpdateDataCheckBox);
            MiscTabPage.Location = new Point(4, 33);
            MiscTabPage.Name = "MiscTabPage";
            MiscTabPage.Padding = new Padding(3);
            MiscTabPage.Size = new Size(746, 358);
            MiscTabPage.TabIndex = 1;
            MiscTabPage.Text = "其他设置";
            MiscTabPage.UseVisualStyleBackColor = true;
            // 
            // VersionLabel
            // 
            VersionLabel.AutoSize = true;
            VersionLabel.Location = new Point(6, 331);
            VersionLabel.Name = "VersionLabel";
            VersionLabel.Size = new Size(60, 24);
            VersionLabel.TabIndex = 7;
            VersionLabel.Text = "v1.0.1";
            // 
            // EstimateUsageCheckBox
            // 
            EstimateUsageCheckBox.AutoSize = true;
            EstimateUsageCheckBox.Location = new Point(6, 74);
            EstimateUsageCheckBox.Name = "EstimateUsageCheckBox";
            EstimateUsageCheckBox.Size = new Size(234, 28);
            EstimateUsageCheckBox.TabIndex = 6;
            EstimateUsageCheckBox.Text = "当数据不足时取平均用量";
            EstimateUsageCheckBox.UseVisualStyleBackColor = true;
            // 
            // AutoBootCheckBox
            // 
            AutoBootCheckBox.AutoSize = true;
            AutoBootCheckBox.Location = new Point(6, 40);
            AutoBootCheckBox.Name = "AutoBootCheckBox";
            AutoBootCheckBox.Size = new Size(144, 28);
            AutoBootCheckBox.TabIndex = 5;
            AutoBootCheckBox.Text = "开机自动启动";
            AutoBootCheckBox.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 307);
            label2.Name = "label2";
            label2.Size = new Size(291, 24);
            label2.TabIndex = 4;
            label2.Text = "Simple Balance Viewer by 0x4D2";
            // 
            // AutoUpdateLabel2
            // 
            AutoUpdateLabel2.AutoSize = true;
            AutoUpdateLabel2.Location = new Point(331, 8);
            AutoUpdateLabel2.Name = "AutoUpdateLabel2";
            AutoUpdateLabel2.Size = new Size(46, 24);
            AutoUpdateLabel2.TabIndex = 3;
            AutoUpdateLabel2.Text = "分钟";
            // 
            // AutoUpdateLabel1
            // 
            AutoUpdateLabel1.AutoSize = true;
            AutoUpdateLabel1.Location = new Point(181, 8);
            AutoUpdateLabel1.Name = "AutoUpdateLabel1";
            AutoUpdateLabel1.Size = new Size(82, 24);
            AutoUpdateLabel1.TabIndex = 2;
            AutoUpdateLabel1.Text = "更新频率";
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(269, 6);
            numericUpDown1.Maximum = new decimal(new int[] { 60, 0, 0, 0 });
            numericUpDown1.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(56, 30);
            numericUpDown1.TabIndex = 1;
            numericUpDown1.Tag = "";
            numericUpDown1.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // AutoUpdateDataCheckBox
            // 
            AutoUpdateDataCheckBox.AutoSize = true;
            AutoUpdateDataCheckBox.Checked = true;
            AutoUpdateDataCheckBox.CheckState = CheckState.Checked;
            AutoUpdateDataCheckBox.Location = new Point(6, 6);
            AutoUpdateDataCheckBox.Name = "AutoUpdateDataCheckBox";
            AutoUpdateDataCheckBox.Size = new Size(144, 28);
            AutoUpdateDataCheckBox.TabIndex = 0;
            AutoUpdateDataCheckBox.Text = "自动更新数据";
            AutoUpdateDataCheckBox.UseVisualStyleBackColor = true;
            // 
            // ApplyButton
            // 
            ApplyButton.Location = new Point(654, 413);
            ApplyButton.Name = "ApplyButton";
            ApplyButton.Size = new Size(112, 34);
            ApplyButton.TabIndex = 8;
            ApplyButton.Text = "应用";
            ApplyButton.UseVisualStyleBackColor = true;
            ApplyButton.Click += ApplyButton_Click;
            // 
            // CurrencyLabel
            // 
            CurrencyLabel.AutoSize = true;
            CurrencyLabel.Location = new Point(6, 110);
            CurrencyLabel.Name = "CurrencyLabel";
            CurrencyLabel.Size = new Size(82, 24);
            CurrencyLabel.TabIndex = 17;
            CurrencyLabel.Text = "货币单位";
            // 
            // CurrencyComboBox
            // 
            CurrencyComboBox.FormattingEnabled = true;
            CurrencyComboBox.Items.AddRange(new object[] { "CNY", "USD" });
            CurrencyComboBox.Location = new Point(92, 107);
            CurrencyComboBox.Name = "CurrencyComboBox";
            CurrencyComboBox.Size = new Size(273, 32);
            CurrencyComboBox.TabIndex = 16;
            // 
            // SettingForm
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(778, 456);
            Controls.Add(ApplyButton);
            Controls.Add(SettingTabControl);
            MaximizeBox = false;
            Name = "SettingForm";
            ShowIcon = false;
            Text = "设置";
            SettingTabControl.ResumeLayout(false);
            ProviderTabPage.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            MiscTabPage.ResumeLayout(false);
            MiscTabPage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl SettingTabControl;
        private TabPage ProviderTabPage;
        private TabPage MiscTabPage;
        private ListBox ProviderListBox;
        private Button NewProviderButton;
        private Label label1;
        private ComboBox BalanceApiTypeComboBox;
        private GroupBox groupBox1;
        private TextBox ApiUrlTextBox;
        private Label ApiUrlLabel;
        private Label label3;
        private TextBox NameTextBox;
        private Label ApiKeyLabel;
        private TextBox ApiKeyTextBox;
        private Label KeyIdLabel;
        private TextBox KeyIdTextBox;
        private Label KeySecretLabel;
        private TextBox KeySecretTextBox;
        private Button MoveUpButton;
        private Button MoveDownButton;
        private Button DeleteButton;
        private Button ApplyButton;
        private Label CouponIdLabel;
        private TextBox CouponIdTextBox;
        private CheckBox AutoUpdateDataCheckBox;
        private Label AutoUpdateLabel1;
        private NumericUpDown numericUpDown1;
        private Label AutoUpdateLabel2;
        private Label label2;
        private CheckBox AutoBootCheckBox;
        private CheckBox EstimateUsageCheckBox;
        private Label VersionLabel;
        private Label CurrencyLabel;
        private ComboBox CurrencyComboBox;
    }
}