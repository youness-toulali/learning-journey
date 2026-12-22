namespace DVLD_Project
{
    partial class frmLoginScreen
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
            this.ctrlLoginScreen1 = new DVLD_Project.UserControls.ctrlLoginScreen();
            this.SuspendLayout();
            // 
            // ctrlLoginScreen1
            // 
            this.ctrlLoginScreen1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.ctrlLoginScreen1.AutoSize = true;
            this.ctrlLoginScreen1.BackColor = System.Drawing.SystemColors.Control;
            this.ctrlLoginScreen1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.ctrlLoginScreen1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ctrlLoginScreen1.Location = new System.Drawing.Point(83, 12);
            this.ctrlLoginScreen1.Name = "ctrlLoginScreen1";
            this.ctrlLoginScreen1.Password = "";
            this.ctrlLoginScreen1.Size = new System.Drawing.Size(922, 430);
            this.ctrlLoginScreen1.TabIndex = 0;
            this.ctrlLoginScreen1.Username = "";
            this.ctrlLoginScreen1.OnLogin += new System.Action<string, string>(this.ctrlLoginScreen1_OnLogin);
            // 
            // frmLoginScreen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ClientSize = new System.Drawing.Size(1082, 522);
            this.Controls.Add(this.ctrlLoginScreen1);
            this.Cursor = System.Windows.Forms.Cursors.Default;
            this.Name = "frmLoginScreen";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.frmLoginScreen_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private UserControls.ctrlLoginScreen ctrlLoginScreen1;
    }
}

