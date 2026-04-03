namespace WindowsFormsApp123
{
    partial class HospitalDashboard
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
            this.components = new System.ComponentModel.Container();
            this.mainMenuStrip = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.newPatientToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.newDoctorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.newBillingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.windowToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cascadeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tileHorizontalToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tileVerticalToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mainToolStrip = new System.Windows.Forms.ToolStrip();
            this.patientToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.doctorToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.billingToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.arrangeToolStripButton = new System.Windows.Forms.ToolStripButton();
            this.actionPanel = new System.Windows.Forms.Panel();
            this.btnArrangeWindows = new System.Windows.Forms.Button();
            this.btnBillingForm = new System.Windows.Forms.Button();
            this.btnDoctorForm = new System.Windows.Forms.Button();
            this.btnPatientForm = new System.Windows.Forms.Button();
            this.mainContextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.openPatientFormToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openDoctorFormToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.closeAllWindowsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.mainMenuStrip.SuspendLayout();
            this.mainToolStrip.SuspendLayout();
            this.actionPanel.SuspendLayout();
            this.mainContextMenuStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // mainMenuStrip
            // 
            this.mainMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.windowToolStripMenuItem});
            this.mainMenuStrip.Location = new System.Drawing.Point(0, 0);
            this.mainMenuStrip.Name = "mainMenuStrip";
            this.mainMenuStrip.Size = new System.Drawing.Size(1184, 24);
            this.mainMenuStrip.TabIndex = 0;
            this.mainMenuStrip.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.newPatientToolStripMenuItem,
            this.newDoctorToolStripMenuItem,
            this.newBillingToolStripMenuItem,
            this.exitToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // newPatientToolStripMenuItem
            // 
            this.newPatientToolStripMenuItem.Name = "newPatientToolStripMenuItem";
            this.newPatientToolStripMenuItem.Size = new System.Drawing.Size(137, 22);
            this.newPatientToolStripMenuItem.Text = "New Patient";
            this.newPatientToolStripMenuItem.Click += new System.EventHandler(this.OpenPatientForm);
            // 
            // newDoctorToolStripMenuItem
            // 
            this.newDoctorToolStripMenuItem.Name = "newDoctorToolStripMenuItem";
            this.newDoctorToolStripMenuItem.Size = new System.Drawing.Size(137, 22);
            this.newDoctorToolStripMenuItem.Text = "New Doctor";
            this.newDoctorToolStripMenuItem.Click += new System.EventHandler(this.OpenDoctorForm);
            // 
            // newBillingToolStripMenuItem
            // 
            this.newBillingToolStripMenuItem.Name = "newBillingToolStripMenuItem";
            this.newBillingToolStripMenuItem.Size = new System.Drawing.Size(137, 22);
            this.newBillingToolStripMenuItem.Text = "New Billing";
            this.newBillingToolStripMenuItem.Click += new System.EventHandler(this.OpenBillingForm);
            // 
            // exitToolStripMenuItem
            // 
            this.exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            this.exitToolStripMenuItem.Size = new System.Drawing.Size(137, 22);
            this.exitToolStripMenuItem.Text = "Exit";
            this.exitToolStripMenuItem.Click += new System.EventHandler(this.ExitApplication);
            // 
            // windowToolStripMenuItem
            // 
            this.windowToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cascadeToolStripMenuItem,
            this.tileHorizontalToolStripMenuItem,
            this.tileVerticalToolStripMenuItem,
            this.toolStripToolStripMenuItem});
            this.windowToolStripMenuItem.Name = "windowToolStripMenuItem";
            this.windowToolStripMenuItem.Size = new System.Drawing.Size(63, 20);
            this.windowToolStripMenuItem.Text = "Window";
            // 
            // cascadeToolStripMenuItem
            // 
            this.cascadeToolStripMenuItem.Name = "cascadeToolStripMenuItem";
            this.cascadeToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.cascadeToolStripMenuItem.Text = "Cascade";
            this.cascadeToolStripMenuItem.Click += new System.EventHandler(this.ArrangeCascade);
            // 
            // tileHorizontalToolStripMenuItem
            // 
            this.tileHorizontalToolStripMenuItem.Name = "tileHorizontalToolStripMenuItem";
            this.tileHorizontalToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.tileHorizontalToolStripMenuItem.Text = "Tile Horizontal";
            this.tileHorizontalToolStripMenuItem.Click += new System.EventHandler(this.ArrangeTileHorizontal);
            // 
            // tileVerticalToolStripMenuItem
            // 
            this.tileVerticalToolStripMenuItem.Name = "tileVerticalToolStripMenuItem";
            this.tileVerticalToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.tileVerticalToolStripMenuItem.Text = "Tile Vertical";
            this.tileVerticalToolStripMenuItem.Click += new System.EventHandler(this.ArrangeTileVertical);
            // 
            // toolStripToolStripMenuItem
            // 
            this.toolStripToolStripMenuItem.Name = "toolStripToolStripMenuItem";
            this.toolStripToolStripMenuItem.Size = new System.Drawing.Size(152, 22);
            this.toolStripToolStripMenuItem.Text = "ToolStrip";
            this.toolStripToolStripMenuItem.Click += new System.EventHandler(this.ToggleToolStrip);
            // 
            // mainToolStrip
            // 
            this.mainToolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.patientToolStripButton,
            this.doctorToolStripButton,
            this.billingToolStripButton,
            this.arrangeToolStripButton});
            this.mainToolStrip.Location = new System.Drawing.Point(0, 24);
            this.mainToolStrip.Name = "mainToolStrip";
            this.mainToolStrip.Size = new System.Drawing.Size(1184, 25);
            this.mainToolStrip.TabIndex = 1;
            this.mainToolStrip.Text = "toolStrip1";
            // 
            // patientToolStripButton
            // 
            this.patientToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.patientToolStripButton.Name = "patientToolStripButton";
            this.patientToolStripButton.Size = new System.Drawing.Size(47, 22);
            this.patientToolStripButton.Text = "Patient";
            this.patientToolStripButton.Click += new System.EventHandler(this.OpenPatientForm);
            // 
            // doctorToolStripButton
            // 
            this.doctorToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.doctorToolStripButton.Name = "doctorToolStripButton";
            this.doctorToolStripButton.Size = new System.Drawing.Size(44, 22);
            this.doctorToolStripButton.Text = "Doctor";
            this.doctorToolStripButton.Click += new System.EventHandler(this.OpenDoctorForm);
            // 
            // billingToolStripButton
            // 
            this.billingToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.billingToolStripButton.Name = "billingToolStripButton";
            this.billingToolStripButton.Size = new System.Drawing.Size(40, 22);
            this.billingToolStripButton.Text = "Billing";
            this.billingToolStripButton.Click += new System.EventHandler(this.OpenBillingForm);
            // 
            // arrangeToolStripButton
            // 
            this.arrangeToolStripButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.arrangeToolStripButton.Name = "arrangeToolStripButton";
            this.arrangeToolStripButton.Size = new System.Drawing.Size(51, 22);
            this.arrangeToolStripButton.Text = "Arrange";
            this.arrangeToolStripButton.Click += new System.EventHandler(this.ArrangeCascade);
            // 
            // actionPanel
            // 
            this.actionPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.actionPanel.Controls.Add(this.btnArrangeWindows);
            this.actionPanel.Controls.Add(this.btnBillingForm);
            this.actionPanel.Controls.Add(this.btnDoctorForm);
            this.actionPanel.Controls.Add(this.btnPatientForm);
            this.actionPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.actionPanel.Location = new System.Drawing.Point(0, 49);
            this.actionPanel.Name = "actionPanel";
            this.actionPanel.Size = new System.Drawing.Size(160, 631);
            this.actionPanel.TabIndex = 2;
            // 
            // btnArrangeWindows
            // 
            this.btnArrangeWindows.Location = new System.Drawing.Point(19, 149);
            this.btnArrangeWindows.Name = "btnArrangeWindows";
            this.btnArrangeWindows.Size = new System.Drawing.Size(120, 35);
            this.btnArrangeWindows.TabIndex = 3;
            this.btnArrangeWindows.Text = "Arrange Windows";
            this.btnArrangeWindows.UseVisualStyleBackColor = true;
            this.btnArrangeWindows.Click += new System.EventHandler(this.ArrangeCascade);
            // 
            // btnBillingForm
            // 
            this.btnBillingForm.Location = new System.Drawing.Point(19, 108);
            this.btnBillingForm.Name = "btnBillingForm";
            this.btnBillingForm.Size = new System.Drawing.Size(120, 35);
            this.btnBillingForm.TabIndex = 2;
            this.btnBillingForm.Text = "Billing Form";
            this.btnBillingForm.UseVisualStyleBackColor = true;
            this.btnBillingForm.Click += new System.EventHandler(this.OpenBillingForm);
            // 
            // btnDoctorForm
            // 
            this.btnDoctorForm.Location = new System.Drawing.Point(19, 67);
            this.btnDoctorForm.Name = "btnDoctorForm";
            this.btnDoctorForm.Size = new System.Drawing.Size(120, 35);
            this.btnDoctorForm.TabIndex = 1;
            this.btnDoctorForm.Text = "Doctor Form";
            this.btnDoctorForm.UseVisualStyleBackColor = true;
            this.btnDoctorForm.Click += new System.EventHandler(this.OpenDoctorForm);
            // 
            // btnPatientForm
            // 
            this.btnPatientForm.Location = new System.Drawing.Point(19, 26);
            this.btnPatientForm.Name = "btnPatientForm";
            this.btnPatientForm.Size = new System.Drawing.Size(120, 35);
            this.btnPatientForm.TabIndex = 0;
            this.btnPatientForm.Text = "Patient Form";
            this.btnPatientForm.UseVisualStyleBackColor = true;
            this.btnPatientForm.Click += new System.EventHandler(this.OpenPatientForm);
            // 
            // mainContextMenuStrip
            // 
            this.mainContextMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.openPatientFormToolStripMenuItem,
            this.openDoctorFormToolStripMenuItem,
            this.closeAllWindowsToolStripMenuItem});
            this.mainContextMenuStrip.Name = "mainContextMenuStrip";
            this.mainContextMenuStrip.Size = new System.Drawing.Size(171, 70);
            // 
            // openPatientFormToolStripMenuItem
            // 
            this.openPatientFormToolStripMenuItem.Name = "openPatientFormToolStripMenuItem";
            this.openPatientFormToolStripMenuItem.Size = new System.Drawing.Size(170, 22);
            this.openPatientFormToolStripMenuItem.Text = "Open Patient Form";
            this.openPatientFormToolStripMenuItem.Click += new System.EventHandler(this.OpenPatientForm);
            // 
            // openDoctorFormToolStripMenuItem
            // 
            this.openDoctorFormToolStripMenuItem.Name = "openDoctorFormToolStripMenuItem";
            this.openDoctorFormToolStripMenuItem.Size = new System.Drawing.Size(170, 22);
            this.openDoctorFormToolStripMenuItem.Text = "Open Doctor Form";
            this.openDoctorFormToolStripMenuItem.Click += new System.EventHandler(this.OpenDoctorForm);
            // 
            // closeAllWindowsToolStripMenuItem
            // 
            this.closeAllWindowsToolStripMenuItem.Name = "closeAllWindowsToolStripMenuItem";
            this.closeAllWindowsToolStripMenuItem.Size = new System.Drawing.Size(170, 22);
            this.closeAllWindowsToolStripMenuItem.Text = "Close All Windows";
            this.closeAllWindowsToolStripMenuItem.Click += new System.EventHandler(this.CloseAllWindows);
            // 
            // HospitalDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1184, 680);
            this.ContextMenuStrip = this.mainContextMenuStrip;
            this.Controls.Add(this.actionPanel);
            this.Controls.Add(this.mainToolStrip);
            this.Controls.Add(this.mainMenuStrip);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.mainMenuStrip;
            this.Name = "HospitalDashboard";
            this.Text = "Hospital Dashboard";
            this.mainMenuStrip.ResumeLayout(false);
            this.mainMenuStrip.PerformLayout();
            this.mainToolStrip.ResumeLayout(false);
            this.mainToolStrip.PerformLayout();
            this.actionPanel.ResumeLayout(false);
            this.mainContextMenuStrip.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip mainMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem newPatientToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem newDoctorToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem newBillingToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem exitToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem windowToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cascadeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tileHorizontalToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tileVerticalToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem toolStripToolStripMenuItem;
        private System.Windows.Forms.ToolStrip mainToolStrip;
        private System.Windows.Forms.ToolStripButton patientToolStripButton;
        private System.Windows.Forms.ToolStripButton doctorToolStripButton;
        private System.Windows.Forms.ToolStripButton billingToolStripButton;
        private System.Windows.Forms.ToolStripButton arrangeToolStripButton;
        private System.Windows.Forms.Panel actionPanel;
        private System.Windows.Forms.Button btnArrangeWindows;
        private System.Windows.Forms.Button btnBillingForm;
        private System.Windows.Forms.Button btnDoctorForm;
        private System.Windows.Forms.Button btnPatientForm;
        private System.Windows.Forms.ContextMenuStrip mainContextMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem openPatientFormToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openDoctorFormToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem closeAllWindowsToolStripMenuItem;
    }
}

