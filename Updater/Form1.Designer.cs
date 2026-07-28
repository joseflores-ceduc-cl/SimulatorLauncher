namespace Updater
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
            panelHeaderTitle = new Panel();
            pictureBox1 = new PictureBox();
            title = new Label();
            subtitle = new Label();
            installationProgressBar = new ProgressBar();
            progressBarLabel = new Label();
            errorLabel = new Label();
            labelVersionInstallationTab = new Label();
            label2 = new Label();
            buttonClose = new Button();
            panelHeaderTitle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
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
            panelHeaderTitle.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(566, 8);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(77, 72);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 9;
            pictureBox1.TabStop = false;
            // 
            // title
            // 
            title.AutoSize = true;
            title.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            title.Location = new Point(3, 12);
            title.Name = "title";
            title.Size = new Size(39, 15);
            title.TabIndex = 10;
            title.Text = "Título";
            title.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // subtitle
            // 
            subtitle.Location = new Point(28, 33);
            subtitle.Name = "subtitle";
            subtitle.Size = new Size(509, 42);
            subtitle.TabIndex = 11;
            subtitle.Text = "Subtítulo";
            // 
            // installationProgressBar
            // 
            installationProgressBar.Location = new Point(30, 203);
            installationProgressBar.Name = "installationProgressBar";
            installationProgressBar.Size = new Size(597, 23);
            installationProgressBar.TabIndex = 7;
            // 
            // progressBarLabel
            // 
            progressBarLabel.ImageAlign = ContentAlignment.MiddleLeft;
            progressBarLabel.Location = new Point(30, 180);
            progressBarLabel.Name = "progressBarLabel";
            progressBarLabel.Size = new Size(384, 20);
            progressBarLabel.TabIndex = 8;
            progressBarLabel.Text = "CEXTO BARRA DE PROGRESO";
            progressBarLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // errorLabel
            // 
            errorLabel.Location = new Point(28, 243);
            errorLabel.Name = "errorLabel";
            errorLabel.Size = new Size(615, 76);
            errorLabel.TabIndex = 14;
            errorLabel.Text = "ERROR_MESSAGEXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX";
            // 
            // labelVersionInstallationTab
            // 
            labelVersionInstallationTab.AutoSize = true;
            labelVersionInstallationTab.BackColor = SystemColors.Control;
            labelVersionInstallationTab.ForeColor = SystemColors.ActiveBorder;
            labelVersionInstallationTab.Location = new Point(12, 392);
            labelVersionInstallationTab.Name = "labelVersionInstallationTab";
            labelVersionInstallationTab.Size = new Size(200, 15);
            labelVersionInstallationTab.TabIndex = 15;
            labelVersionInstallationTab.Text = "Asistente de Actualización Ceduc 9.9";
            // 
            // label2
            // 
            label2.BorderStyle = BorderStyle.FixedSingle;
            label2.ForeColor = SystemColors.ActiveCaption;
            label2.Location = new Point(216, 399);
            label2.Name = "label2";
            label2.Size = new Size(430, 1);
            label2.TabIndex = 16;
            // 
            // buttonClose
            // 
            buttonClose.Location = new Point(565, 416);
            buttonClose.Name = "buttonClose";
            buttonClose.Size = new Size(75, 23);
            buttonClose.TabIndex = 17;
            buttonClose.Text = "Cerrar";
            buttonClose.UseVisualStyleBackColor = true;
            buttonClose.Click += buttonClose_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(656, 451);
            Controls.Add(buttonClose);
            Controls.Add(label2);
            Controls.Add(labelVersionInstallationTab);
            Controls.Add(errorLabel);
            Controls.Add(progressBarLabel);
            Controls.Add(installationProgressBar);
            Controls.Add(panelHeaderTitle);
            Name = "Form1";
            Text = "Asistente de Actualización - Ceduc UCN";
            Load += Form1_Load;
            Shown += Form1_Shown;
            panelHeaderTitle.ResumeLayout(false);
            panelHeaderTitle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panelHeaderTitle;
        private Label title;
        private PictureBox pictureBox1;
        private Label subtitle;
        private ProgressBar installationProgressBar;
        private Label progressBarLabel;
        private Label errorLabel;
        private Label labelVersionInstallationTab;
        private Label label2;
        private Button buttonClose;
    }
}
