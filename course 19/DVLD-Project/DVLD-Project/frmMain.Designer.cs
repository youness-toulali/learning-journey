namespace DVLD_Project
{
    partial class frmMain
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
            this.lblLoginUsername = new System.Windows.Forms.Label();
            this.menuStripMain = new System.Windows.Forms.MenuStrip();
            this.peopleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.listPeopleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.usersToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuListUsers = new System.Windows.Forms.ToolStripMenuItem();
            this.option2ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStripMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblLoginUsername
            // 
            this.lblLoginUsername.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.lblLoginUsername.AutoSize = true;
            this.lblLoginUsername.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.lblLoginUsername.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.lblLoginUsername.Location = new System.Drawing.Point(342, 355);
            this.lblLoginUsername.Name = "lblLoginUsername";
            this.lblLoginUsername.Size = new System.Drawing.Size(114, 20);
            this.lblLoginUsername.TabIndex = 0;
            this.lblLoginUsername.Text = "user Logged in";
            this.lblLoginUsername.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            this.lblLoginUsername.Click += new System.EventHandler(this.lblLoginUsername_Click);
            // 
            // menuStripMain
            // 
            this.menuStripMain.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStripMain.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStripMain.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.peopleToolStripMenuItem,
            this.usersToolStripMenuItem});
            this.menuStripMain.Location = new System.Drawing.Point(0, 0);
            this.menuStripMain.Name = "menuStripMain";
            this.menuStripMain.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional;
            this.menuStripMain.Size = new System.Drawing.Size(817, 33);
            this.menuStripMain.TabIndex = 3;
            this.menuStripMain.Text = "menuStripMain";
            // 
            // peopleToolStripMenuItem
            // 
            this.peopleToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.listPeopleToolStripMenuItem});
            this.peopleToolStripMenuItem.Image = global::DVLD_Project.Properties.Resources.human_resources;
            this.peopleToolStripMenuItem.Name = "peopleToolStripMenuItem";
            this.peopleToolStripMenuItem.Size = new System.Drawing.Size(105, 29);
            this.peopleToolStripMenuItem.Text = "People";
            // 
            // listPeopleToolStripMenuItem
            // 
            this.listPeopleToolStripMenuItem.Image = global::DVLD_Project.Properties.Resources.list;
            this.listPeopleToolStripMenuItem.Name = "listPeopleToolStripMenuItem";
            this.listPeopleToolStripMenuItem.Size = new System.Drawing.Size(198, 34);
            this.listPeopleToolStripMenuItem.Text = "List People";
            this.listPeopleToolStripMenuItem.Click += new System.EventHandler(this.listPeopleToolStripMenuItem_Click);
            // 
            // usersToolStripMenuItem
            // 
            this.usersToolStripMenuItem.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.usersToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuListUsers,
            this.option2ToolStripMenuItem});
            this.usersToolStripMenuItem.Image = global::DVLD_Project.Properties.Resources.group1;
            this.usersToolStripMenuItem.Name = "usersToolStripMenuItem";
            this.usersToolStripMenuItem.Size = new System.Drawing.Size(95, 29);
            this.usersToolStripMenuItem.Text = "Users";
            // 
            // menuListUsers
            // 
            this.menuListUsers.BackColor = System.Drawing.SystemColors.Control;
            this.menuListUsers.Image = global::DVLD_Project.Properties.Resources.list;
            this.menuListUsers.Name = "menuListUsers";
            this.menuListUsers.Size = new System.Drawing.Size(188, 34);
            this.menuListUsers.Text = "List Users";
            this.menuListUsers.Click += new System.EventHandler(this.menuListUsers_Click);
            // 
            // option2ToolStripMenuItem
            // 
            this.option2ToolStripMenuItem.Name = "option2ToolStripMenuItem";
            this.option2ToolStripMenuItem.Size = new System.Drawing.Size(188, 34);
            this.option2ToolStripMenuItem.Text = "option2";
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(817, 419);
            this.Controls.Add(this.menuStripMain);
            this.Controls.Add(this.lblLoginUsername);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStripMain;
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Main";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.menuStripMain.ResumeLayout(false);
            this.menuStripMain.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblLoginUsername;
        private System.Windows.Forms.MenuStrip menuStripMain;
        private System.Windows.Forms.ToolStripMenuItem usersToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem menuListUsers;
        private System.Windows.Forms.ToolStripMenuItem option2ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem peopleToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem listPeopleToolStripMenuItem;
    }
}