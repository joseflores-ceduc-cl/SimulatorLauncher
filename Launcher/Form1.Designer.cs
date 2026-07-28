namespace SimulatorLauncher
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            title = new Label();
            cancelButton = new Button();
            simulatorPathTextBox = new TextBox();
            examineButton = new Button();
            installButton = new Button();
            installationProgressBar = new ProgressBar();
            progressBarLabel = new Label();
            pictureBox1 = new PictureBox();
            subtitle = new Label();
            panelInsallation = new Panel();
            groupBox1 = new GroupBox();
            panelNavigationButtons = new Panel();
            buttonExecLocalVersion = new Button();
            labelVersionInstallationTab = new Label();
            label2 = new Label();
            panelProgressBar = new Panel();
            errorLabel = new Label();
            panelHeaderTitle = new Panel();
            tabControlLicenseAndInstallation = new TabControlWithoutHeader();
            InstallationTab = new TabPage();
            LicenseTab = new TabPage();
            comboBoxCampus = new ComboBox();
            labelCampus = new Label();
            comboBoxCategory = new ComboBox();
            labelCategory = new Label();
            labelErrorLicense = new Label();
            panelLicenseButtons = new Panel();
            labelVersionLicenseTab = new Label();
            label4 = new Label();
            buttonValidateLicense = new Button();
            button3 = new Button();
            labelHypen1 = new Label();
            labelHypen2 = new Label();
            labelHypen3 = new Label();
            labelHypen4 = new Label();
            labelExplanation = new Label();
            textBoxCodePart1 = new LicenseTextBox();
            textBoxCodePart2 = new LicenseTextBox();
            textBoxCodePart3 = new LicenseTextBox();
            textBoxCodePart4 = new LicenseTextBox();
            textBoxCodePart5 = new LicenseTextBox();
            LicenseValidationTab = new TabPage();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panelInsallation.SuspendLayout();
            groupBox1.SuspendLayout();
            panelNavigationButtons.SuspendLayout();
            panelProgressBar.SuspendLayout();
            panelHeaderTitle.SuspendLayout();
            tabControlLicenseAndInstallation.SuspendLayout();
            InstallationTab.SuspendLayout();
            LicenseTab.SuspendLayout();
            panelLicenseButtons.SuspendLayout();
            LicenseValidationTab.SuspendLayout();
            SuspendLayout();
            // 
            // title
            // 
            title.AutoSize = true;
            title.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            title.Location = new Point(3, 12);
            title.Name = "title";
            title.Size = new Size(39, 15);
            title.TabIndex = 0;
            title.Text = "Título";
            title.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // cancelButton
            // 
            cancelButton.Location = new Point(552, 24);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(75, 23);
            cancelButton.TabIndex = 1;
            cancelButton.Text = "Cancelar";
            cancelButton.UseVisualStyleBackColor = true;
            cancelButton.Click += cancelButton_Click;
            // 
            // simulatorPathTextBox
            // 
            simulatorPathTextBox.Location = new Point(17, 26);
            simulatorPathTextBox.Name = "simulatorPathTextBox";
            simulatorPathTextBox.Size = new Size(492, 23);
            simulatorPathTextBox.TabIndex = 2;
            // 
            // examineButton
            // 
            examineButton.Location = new Point(524, 25);
            examineButton.Name = "examineButton";
            examineButton.Size = new Size(75, 23);
            examineButton.TabIndex = 4;
            examineButton.Text = "Examinar…";
            examineButton.UseVisualStyleBackColor = true;
            examineButton.Click += examineButton_Click;
            // 
            // installButton
            // 
            installButton.Location = new Point(468, 24);
            installButton.Name = "installButton";
            installButton.Size = new Size(75, 23);
            installButton.TabIndex = 5;
            installButton.Text = "Instalar";
            installButton.UseVisualStyleBackColor = true;
            installButton.Click += installButton_Click;
            // 
            // installationProgressBar
            // 
            installationProgressBar.Location = new Point(27, 30);
            installationProgressBar.Name = "installationProgressBar";
            installationProgressBar.Size = new Size(597, 23);
            installationProgressBar.TabIndex = 6;
            // 
            // progressBarLabel
            // 
            progressBarLabel.ImageAlign = ContentAlignment.MiddleLeft;
            progressBarLabel.Location = new Point(25, 7);
            progressBarLabel.Name = "progressBarLabel";
            progressBarLabel.Size = new Size(384, 20);
            progressBarLabel.TabIndex = 7;
            progressBarLabel.Text = "CEXTO BARRA DE PROGRESO";
            progressBarLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(566, 8);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(77, 72);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 8;
            pictureBox1.TabStop = false;
            // 
            // subtitle
            // 
            subtitle.Location = new Point(28, 33);
            subtitle.Name = "subtitle";
            subtitle.Size = new Size(509, 42);
            subtitle.TabIndex = 9;
            subtitle.Text = "Subtítulo";
            // 
            // panelInsallation
            // 
            panelInsallation.Controls.Add(groupBox1);
            panelInsallation.Location = new Point(0, 0);
            panelInsallation.Name = "panelInsallation";
            panelInsallation.Size = new Size(640, 88);
            panelInsallation.TabIndex = 10;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(simulatorPathTextBox);
            groupBox1.Controls.Add(examineButton);
            groupBox1.Location = new Point(25, 7);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(615, 71);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "Carpeta de Instalación";
            // 
            // panelNavigationButtons
            // 
            panelNavigationButtons.Controls.Add(buttonExecLocalVersion);
            panelNavigationButtons.Controls.Add(labelVersionInstallationTab);
            panelNavigationButtons.Controls.Add(label2);
            panelNavigationButtons.Controls.Add(installButton);
            panelNavigationButtons.Controls.Add(cancelButton);
            panelNavigationButtons.Dock = DockStyle.Bottom;
            panelNavigationButtons.Location = new Point(3, 269);
            panelNavigationButtons.Name = "panelNavigationButtons";
            panelNavigationButtons.Size = new Size(644, 59);
            panelNavigationButtons.TabIndex = 11;
            // 
            // buttonExecLocalVersion
            // 
            buttonExecLocalVersion.Enabled = false;
            buttonExecLocalVersion.Location = new Point(315, 24);
            buttonExecLocalVersion.Name = "buttonExecLocalVersion";
            buttonExecLocalVersion.Size = new Size(144, 23);
            buttonExecLocalVersion.TabIndex = 1;
            buttonExecLocalVersion.Text = "Ejecutar versión local";
            buttonExecLocalVersion.UseVisualStyleBackColor = true;
            buttonExecLocalVersion.Click += buttonExecLocalVersion_Click;
            // 
            // labelVersionInstallationTab
            // 
            labelVersionInstallationTab.AutoSize = true;
            labelVersionInstallationTab.BackColor = SystemColors.Control;
            labelVersionInstallationTab.ForeColor = SystemColors.ActiveBorder;
            labelVersionInstallationTab.Location = new Point(8, 5);
            labelVersionInstallationTab.Name = "labelVersionInstallationTab";
            labelVersionInstallationTab.Size = new Size(232, 15);
            labelVersionInstallationTab.TabIndex = 7;
            labelVersionInstallationTab.Text = "Asistente insalación Simulador Ceduc 9.9.9";
            // 
            // label2
            // 
            label2.BorderStyle = BorderStyle.FixedSingle;
            label2.ForeColor = SystemColors.ActiveCaption;
            label2.Location = new Point(240, 12);
            label2.Name = "label2";
            label2.Size = new Size(390, 1);
            label2.TabIndex = 6;
            // 
            // panelProgressBar
            // 
            panelProgressBar.Controls.Add(installationProgressBar);
            panelProgressBar.Controls.Add(progressBarLabel);
            panelProgressBar.Location = new Point(0, 94);
            panelProgressBar.Name = "panelProgressBar";
            panelProgressBar.Size = new Size(640, 71);
            panelProgressBar.TabIndex = 12;
            // 
            // errorLabel
            // 
            errorLabel.Location = new Point(27, 168);
            errorLabel.Name = "errorLabel";
            errorLabel.Size = new Size(615, 76);
            errorLabel.TabIndex = 13;
            errorLabel.Text = "ERROR_MESSAGEXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX";
            // 
            // panelHeaderTitle
            // 
            panelHeaderTitle.BackColor = SystemColors.Window;
            panelHeaderTitle.Controls.Add(pictureBox1);
            panelHeaderTitle.Controls.Add(title);
            panelHeaderTitle.Controls.Add(subtitle);
            panelHeaderTitle.Dock = DockStyle.Top;
            panelHeaderTitle.Location = new Point(0, 0);
            panelHeaderTitle.Name = "panelHeaderTitle";
            panelHeaderTitle.Size = new Size(656, 88);
            panelHeaderTitle.TabIndex = 15;
            // 
            // tabControlLicenseAndInstallation
            // 
            tabControlLicenseAndInstallation.Controls.Add(InstallationTab);
            tabControlLicenseAndInstallation.Controls.Add(LicenseTab);
            tabControlLicenseAndInstallation.Controls.Add(LicenseValidationTab);
            tabControlLicenseAndInstallation.Location = new Point(3, 94);
            tabControlLicenseAndInstallation.Name = "tabControlLicenseAndInstallation";
            tabControlLicenseAndInstallation.SelectedIndex = 0;
            tabControlLicenseAndInstallation.Size = new Size(658, 359);
            tabControlLicenseAndInstallation.TabIndex = 16;
            // 
            // InstallationTab
            // 
            InstallationTab.BackColor = SystemColors.Control;
            InstallationTab.Controls.Add(panelNavigationButtons);
            InstallationTab.Controls.Add(panelInsallation);
            InstallationTab.Controls.Add(errorLabel);
            InstallationTab.Controls.Add(panelProgressBar);
            InstallationTab.Location = new Point(4, 24);
            InstallationTab.Name = "InstallationTab";
            InstallationTab.Padding = new Padding(3);
            InstallationTab.Size = new Size(650, 331);
            InstallationTab.TabIndex = 0;
            InstallationTab.Text = "InstallationTab";
            // 
            // LicenseTab
            // 
            LicenseTab.BackColor = SystemColors.Control;
            LicenseTab.Controls.Add(comboBoxCampus);
            LicenseTab.Controls.Add(labelCampus);
            LicenseTab.Controls.Add(comboBoxCategory);
            LicenseTab.Controls.Add(labelCategory);
            LicenseTab.Controls.Add(labelErrorLicense);
            LicenseTab.Controls.Add(panelLicenseButtons);
            LicenseTab.Controls.Add(labelHypen1);
            LicenseTab.Controls.Add(labelHypen2);
            LicenseTab.Controls.Add(labelHypen3);
            LicenseTab.Controls.Add(labelHypen4);
            LicenseTab.Controls.Add(labelExplanation);
            LicenseTab.Controls.Add(textBoxCodePart1);
            LicenseTab.Controls.Add(textBoxCodePart2);
            LicenseTab.Controls.Add(textBoxCodePart3);
            LicenseTab.Controls.Add(textBoxCodePart4);
            LicenseTab.Controls.Add(textBoxCodePart5);
            LicenseTab.Location = new Point(4, 24);
            LicenseTab.Name = "LicenseTab";
            LicenseTab.Padding = new Padding(3);
            LicenseTab.Size = new Size(650, 331);
            LicenseTab.TabIndex = 1;
            LicenseTab.Text = "LicenseTab";
            // 
            // comboBoxCampus
            // 
            comboBoxCampus.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxCampus.FormattingEnabled = true;
            comboBoxCampus.Location = new Point(71, 94);
            comboBoxCampus.Name = "comboBoxCampus";
            comboBoxCampus.Size = new Size(152, 23);
            comboBoxCampus.TabIndex = 17;
            // 
            // labelCampus
            // 
            labelCampus.AutoSize = true;
            labelCampus.Location = new Point(21, 97);
            labelCampus.Name = "labelCampus";
            labelCampus.Size = new Size(35, 15);
            labelCampus.TabIndex = 16;
            labelCampus.Text = "Sede:";
            // 
            // comboBoxCategory
            // 
            comboBoxCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxCategory.FormattingEnabled = true;
            comboBoxCategory.Location = new Point(340, 94);
            comboBoxCategory.Name = "comboBoxCategory";
            comboBoxCategory.Size = new Size(152, 23);
            comboBoxCategory.TabIndex = 15;
            // 
            // labelCategory
            // 
            labelCategory.AutoSize = true;
            labelCategory.Location = new Point(264, 97);
            labelCategory.Name = "labelCategory";
            labelCategory.Size = new Size(61, 15);
            labelCategory.TabIndex = 14;
            labelCategory.Text = "Categoría:";
            // 
            // labelErrorLicense
            // 
            labelErrorLicense.Location = new Point(21, 140);
            labelErrorLicense.Name = "labelErrorLicense";
            labelErrorLicense.Size = new Size(609, 105);
            labelErrorLicense.TabIndex = 13;
            labelErrorLicense.Text = "ERROR_MSG";
            // 
            // panelLicenseButtons
            // 
            panelLicenseButtons.Controls.Add(labelVersionLicenseTab);
            panelLicenseButtons.Controls.Add(label4);
            panelLicenseButtons.Controls.Add(buttonValidateLicense);
            panelLicenseButtons.Controls.Add(button3);
            panelLicenseButtons.Dock = DockStyle.Bottom;
            panelLicenseButtons.Location = new Point(3, 269);
            panelLicenseButtons.Name = "panelLicenseButtons";
            panelLicenseButtons.Size = new Size(644, 59);
            panelLicenseButtons.TabIndex = 12;
            // 
            // labelVersionLicenseTab
            // 
            labelVersionLicenseTab.AutoSize = true;
            labelVersionLicenseTab.BackColor = SystemColors.Control;
            labelVersionLicenseTab.ForeColor = SystemColors.ActiveBorder;
            labelVersionLicenseTab.Location = new Point(8, 5);
            labelVersionLicenseTab.Name = "labelVersionLicenseTab";
            labelVersionLicenseTab.Size = new Size(232, 15);
            labelVersionLicenseTab.TabIndex = 7;
            labelVersionLicenseTab.Text = "Asistente insalación Simulador Ceduc 9.9.9";
            // 
            // label4
            // 
            label4.BorderStyle = BorderStyle.FixedSingle;
            label4.ForeColor = SystemColors.ActiveCaption;
            label4.Location = new Point(240, 12);
            label4.Name = "label4";
            label4.Size = new Size(390, 1);
            label4.TabIndex = 6;
            // 
            // buttonValidateLicense
            // 
            buttonValidateLicense.Location = new Point(440, 24);
            buttonValidateLicense.Name = "buttonValidateLicense";
            buttonValidateLicense.Size = new Size(103, 23);
            buttonValidateLicense.TabIndex = 5;
            buttonValidateLicense.Text = "Validar licencia";
            buttonValidateLicense.UseVisualStyleBackColor = true;
            buttonValidateLicense.Click += buttonValidateLicense_Click;
            // 
            // button3
            // 
            button3.Location = new Point(552, 24);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 1;
            button3.Text = "Cancelar";
            button3.UseVisualStyleBackColor = true;
            button3.Click += cancelButton_Click;
            // 
            // labelHypen1
            // 
            labelHypen1.AutoSize = true;
            labelHypen1.Location = new Point(202, 53);
            labelHypen1.Name = "labelHypen1";
            labelHypen1.Size = new Size(12, 15);
            labelHypen1.TabIndex = 2;
            labelHypen1.Text = "-";
            // 
            // labelHypen2
            // 
            labelHypen2.AutoSize = true;
            labelHypen2.Location = new Point(276, 53);
            labelHypen2.Name = "labelHypen2";
            labelHypen2.Size = new Size(12, 15);
            labelHypen2.TabIndex = 3;
            labelHypen2.Text = "-";
            // 
            // labelHypen3
            // 
            labelHypen3.AutoSize = true;
            labelHypen3.Location = new Point(350, 53);
            labelHypen3.Name = "labelHypen3";
            labelHypen3.Size = new Size(12, 15);
            labelHypen3.TabIndex = 4;
            labelHypen3.Text = "-";
            // 
            // labelHypen4
            // 
            labelHypen4.AutoSize = true;
            labelHypen4.Location = new Point(424, 53);
            labelHypen4.Name = "labelHypen4";
            labelHypen4.Size = new Size(12, 15);
            labelHypen4.TabIndex = 5;
            labelHypen4.Text = "-";
            // 
            // labelExplanation
            // 
            labelExplanation.AutoSize = true;
            labelExplanation.Location = new Point(21, 15);
            labelExplanation.Name = "labelExplanation";
            labelExplanation.Size = new Size(291, 15);
            labelExplanation.TabIndex = 1;
            labelExplanation.Text = "Ingrese los 25 caracteres o pegue la licencia completa.";
            // 
            // textBoxCodePart1
            // 
            textBoxCodePart1.CharacterCasing = CharacterCasing.Upper;
            textBoxCodePart1.Font = new Font("Consolas", 9F);
            textBoxCodePart1.Location = new Point(146, 50);
            textBoxCodePart1.MaxLength = 5;
            textBoxCodePart1.Name = "textBoxCodePart1";
            textBoxCodePart1.Size = new Size(50, 22);
            textBoxCodePart1.TabIndex = 0;
            textBoxCodePart1.TextAlign = HorizontalAlignment.Center;
            textBoxCodePart1.TextChanged += LicenseTextBox_TextChanged;
            textBoxCodePart1.Enter += LicenseTextBox_Enter;
            // 
            // textBoxCodePart2
            // 
            textBoxCodePart2.CharacterCasing = CharacterCasing.Upper;
            textBoxCodePart2.Font = new Font("Consolas", 9F);
            textBoxCodePart2.Location = new Point(220, 50);
            textBoxCodePart2.MaxLength = 5;
            textBoxCodePart2.Name = "textBoxCodePart2";
            textBoxCodePart2.Size = new Size(50, 22);
            textBoxCodePart2.TabIndex = 0;
            textBoxCodePart2.TextAlign = HorizontalAlignment.Center;
            textBoxCodePart2.TextChanged += LicenseTextBox_TextChanged;
            textBoxCodePart2.Enter += LicenseTextBox_Enter;
            // 
            // textBoxCodePart3
            // 
            textBoxCodePart3.CharacterCasing = CharacterCasing.Upper;
            textBoxCodePart3.Font = new Font("Consolas", 9F);
            textBoxCodePart3.Location = new Point(294, 50);
            textBoxCodePart3.MaxLength = 5;
            textBoxCodePart3.Name = "textBoxCodePart3";
            textBoxCodePart3.Size = new Size(50, 22);
            textBoxCodePart3.TabIndex = 0;
            textBoxCodePart3.TextAlign = HorizontalAlignment.Center;
            textBoxCodePart3.TextChanged += LicenseTextBox_TextChanged;
            textBoxCodePart3.Enter += LicenseTextBox_Enter;
            // 
            // textBoxCodePart4
            // 
            textBoxCodePart4.CharacterCasing = CharacterCasing.Upper;
            textBoxCodePart4.Font = new Font("Consolas", 9F);
            textBoxCodePart4.Location = new Point(368, 50);
            textBoxCodePart4.MaxLength = 5;
            textBoxCodePart4.Name = "textBoxCodePart4";
            textBoxCodePart4.Size = new Size(50, 22);
            textBoxCodePart4.TabIndex = 0;
            textBoxCodePart4.TextAlign = HorizontalAlignment.Center;
            textBoxCodePart4.TextChanged += LicenseTextBox_TextChanged;
            textBoxCodePart4.Enter += LicenseTextBox_Enter;
            // 
            // textBoxCodePart5
            // 
            textBoxCodePart5.CharacterCasing = CharacterCasing.Upper;
            textBoxCodePart5.Font = new Font("Consolas", 9F);
            textBoxCodePart5.Location = new Point(442, 50);
            textBoxCodePart5.MaxLength = 5;
            textBoxCodePart5.Name = "textBoxCodePart5";
            textBoxCodePart5.Size = new Size(50, 22);
            textBoxCodePart5.TabIndex = 0;
            textBoxCodePart5.TextAlign = HorizontalAlignment.Center;
            textBoxCodePart5.TextChanged += LicenseTextBox_TextChanged;
            textBoxCodePart5.Enter += LicenseTextBox_Enter;
            // 
            // LicenseValidationTab
            // 
            LicenseValidationTab.BackColor = SystemColors.Control;
            LicenseValidationTab.Controls.Add(label5);
            LicenseValidationTab.Location = new Point(4, 24);
            LicenseValidationTab.Name = "LicenseValidationTab";
            LicenseValidationTab.Padding = new Padding(3);
            LicenseValidationTab.Size = new Size(650, 331);
            LicenseValidationTab.TabIndex = 2;
            LicenseValidationTab.Text = "LicenseValidation";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(166, 130);
            label5.Name = "label5";
            label5.Size = new Size(291, 15);
            label5.TabIndex = 0;
            label5.Text = "Validando la licencia de este equipo. Por favor, espere.";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(656, 451);
            Controls.Add(tabControlLicenseAndInstallation);
            Controls.Add(panelHeaderTitle);
            Name = "Form1";
            Text = "Simulador Camión Minero Ceduc UCN - Asistente de Instalación";
            Load += Form1_Load;
            Shown += Form1_Shown;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panelInsallation.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            panelNavigationButtons.ResumeLayout(false);
            panelNavigationButtons.PerformLayout();
            panelProgressBar.ResumeLayout(false);
            panelHeaderTitle.ResumeLayout(false);
            panelHeaderTitle.PerformLayout();
            tabControlLicenseAndInstallation.ResumeLayout(false);
            InstallationTab.ResumeLayout(false);
            LicenseTab.ResumeLayout(false);
            LicenseTab.PerformLayout();
            panelLicenseButtons.ResumeLayout(false);
            panelLicenseButtons.PerformLayout();
            LicenseValidationTab.ResumeLayout(false);
            LicenseValidationTab.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label title;
        private Button cancelButton;
        private TextBox simulatorPathTextBox;
        private Button examineButton;
        private Button installButton;
        private ProgressBar installationProgressBar;
        private Label progressBarLabel;
        private PictureBox pictureBox1;
        private Label subtitle;
        private Panel panelInsallation;
        private Panel panelNavigationButtons;
        private Panel panelProgressBar;
        private Label errorLabel;
        private Button buttonExecLocalVersion;
        private Panel panelHeaderTitle;
        private Label label2;
        private Label labelVersionInstallationTab;
        private GroupBox groupBox1;
        private TabPage InstallationTab;
        private TabPage LicenseTab;
        private TabControlWithoutHeader tabControlLicenseAndInstallation;
        private LicenseTextBox textBoxCodePart1;
        private LicenseTextBox textBoxCodePart2;
        private LicenseTextBox textBoxCodePart3;
        private LicenseTextBox textBoxCodePart4;
        private LicenseTextBox textBoxCodePart5;
        private Label labelHypen1;
        private Label labelHypen2;
        private Label labelHypen3;
        private Label labelHypen4;
        private Label labelExplanation;
        private Panel panelLicenseButtons;
        private Label labelVersionLicenseTab;
        private Label label4;
        private Button buttonValidateLicense;
        private Button button3;
        private Label labelErrorLicense;
        private TabPage LicenseValidationTab;
        private Label label5;
        private ComboBox comboBoxCategory;
        private Label labelCategory;
        private ComboBox comboBoxCampus;
        private Label labelCampus;
    }
}
