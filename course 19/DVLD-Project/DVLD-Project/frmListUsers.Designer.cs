namespace DVLD_Project
{
    partial class frmListUsers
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
            this.dgvUsers = new System.Windows.Forms.DataGridView();
            this.cmsUsersList = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.PersonInfoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.AddUserToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.FromPeopleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.NewPersonToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            this.cmsUsersList.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvUsers
            // 
            this.dgvUsers.AllowUserToAddRows = false;
            this.dgvUsers.AllowUserToDeleteRows = false;
            this.dgvUsers.AllowUserToOrderColumns = true;
            this.dgvUsers.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvUsers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvUsers.ColumnHeadersHeight = 34;
            this.dgvUsers.ContextMenuStrip = this.cmsUsersList;
            this.dgvUsers.Location = new System.Drawing.Point(12, 75);
            this.dgvUsers.Name = "dgvUsers";
            this.dgvUsers.ReadOnly = true;
            this.dgvUsers.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders;
            this.dgvUsers.RowTemplate.Height = 28;
            this.dgvUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgvUsers.Size = new System.Drawing.Size(776, 363);
            this.dgvUsers.TabIndex = 0;
            this.dgvUsers.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUsers_CellContentClick);
            this.dgvUsers.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvUsers_CellDoubleClick);
            this.dgvUsers.CellMouseDoubleClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.dgvUsers_CellDoubleClick);
            // 
            // cmsUsersList
            // 
            this.cmsUsersList.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.cmsUsersList.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.PersonInfoToolStripMenuItem,
            this.AddUserToolStripMenuItem});
            this.cmsUsersList.Name = "contextMenuStrip1";
            this.cmsUsersList.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            this.cmsUsersList.Size = new System.Drawing.Size(249, 101);
            // 
            // PersonInfoToolStripMenuItem
            // 
            //this.PersonInfoToolStripMenuItem.Image = global::DVLD_Project.Properties.Resources.info;
            this.PersonInfoToolStripMenuItem.Name = "PersonInfoToolStripMenuItem";
            this.PersonInfoToolStripMenuItem.Size = new System.Drawing.Size(248, 32);
            this.PersonInfoToolStripMenuItem.Text = "Person Info";
            this.PersonInfoToolStripMenuItem.Click += new System.EventHandler(this.PersonInfoToolStripMenuItem_Click);
            // 
            // AddUserToolStripMenuItem
            // 
            this.AddUserToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.FromPeopleToolStripMenuItem,
            this.NewPersonToolStripMenuItem});
           // this.AddUserToolStripMenuItem.Image = global::DVLD_Project.Properties.Resources.add;
            this.AddUserToolStripMenuItem.Name = "AddUserToolStripMenuItem";
            this.AddUserToolStripMenuItem.Size = new System.Drawing.Size(248, 32);
            this.AddUserToolStripMenuItem.Text = "Add User";
            // 
            // FromPeopleToolStripMenuItem
            // 
           // this.FromPeopleToolStripMenuItem.Image = global::DVLD_Project.Properties.Resources.human_resources;
            this.FromPeopleToolStripMenuItem.Name = "FromPeopleToolStripMenuItem";
            this.FromPeopleToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.FromPeopleToolStripMenuItem.Text = "From People";
            this.FromPeopleToolStripMenuItem.Click += new System.EventHandler(this.FromPeopleToolStripMenuItem_Click);
            // 
            // NewPersonToolStripMenuItem
            // 
            //this.NewPersonToolStripMenuItem.Image = global::DVLD_Project.Properties.Resources.add;
            this.NewPersonToolStripMenuItem.Name = "NewPersonToolStripMenuItem";
            this.NewPersonToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.NewPersonToolStripMenuItem.Text = "New Person";
            // 
            // frmListUsers
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dgvUsers);
            this.Name = "frmListUsers";
            this.Text = "Users List";
            this.Load += new System.EventHandler(this.frmListUsers_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.cmsUsersList.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvUsers;
        private System.Windows.Forms.ContextMenuStrip cmsUsersList;
        private System.Windows.Forms.ToolStripMenuItem PersonInfoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem AddUserToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem FromPeopleToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem NewPersonToolStripMenuItem;
    }
}