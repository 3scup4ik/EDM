namespace СЭД
{
    partial class Menu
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.openToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.connectionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.zxcToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.disconnectedToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.documentBindingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.complexBindingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dataViewToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.classToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.classTest2ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.openToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // openToolStripMenuItem
            // 
            this.openToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.connectionToolStripMenuItem,
            this.zxcToolStripMenuItem,
            this.disconnectedToolStripMenuItem,
            this.documentBindingToolStripMenuItem,
            this.complexBindingToolStripMenuItem,
            this.dataViewToolStripMenuItem,
            this.classToolStripMenuItem,
            this.classTest2ToolStripMenuItem});
            this.openToolStripMenuItem.Name = "openToolStripMenuItem";
            this.openToolStripMenuItem.Size = new System.Drawing.Size(48, 20);
            this.openToolStripMenuItem.Text = "Open";
            // 
            // connectionToolStripMenuItem
            // 
            this.connectionToolStripMenuItem.Name = "connectionToolStripMenuItem";
            this.connectionToolStripMenuItem.Size = new System.Drawing.Size(194, 22);
            this.connectionToolStripMenuItem.Text = "Connection";
            this.connectionToolStripMenuItem.Click += new System.EventHandler(this.connectionToolStripMenuItem_Click);
            // 
            // zxcToolStripMenuItem
            // 
            this.zxcToolStripMenuItem.Name = "zxcToolStripMenuItem";
            this.zxcToolStripMenuItem.Size = new System.Drawing.Size(194, 22);
            this.zxcToolStripMenuItem.Text = "CRUD";
            this.zxcToolStripMenuItem.Click += new System.EventHandler(this.zxcToolStripMenuItem_Click);
            // 
            // disconnectedToolStripMenuItem
            // 
            this.disconnectedToolStripMenuItem.Name = "disconnectedToolStripMenuItem";
            this.disconnectedToolStripMenuItem.Size = new System.Drawing.Size(194, 22);
            this.disconnectedToolStripMenuItem.Text = "Disconnected";
            this.disconnectedToolStripMenuItem.Click += new System.EventHandler(this.disconnectedToolStripMenuItem_Click);
            // 
            // documentBindingToolStripMenuItem
            // 
            this.documentBindingToolStripMenuItem.Name = "documentBindingToolStripMenuItem";
            this.documentBindingToolStripMenuItem.Size = new System.Drawing.Size(194, 22);
            this.documentBindingToolStripMenuItem.Text = "UserBinding";
            this.documentBindingToolStripMenuItem.Click += new System.EventHandler(this.documentBindingToolStripMenuItem_Click);
            // 
            // complexBindingToolStripMenuItem
            // 
            this.complexBindingToolStripMenuItem.Name = "complexBindingToolStripMenuItem";
            this.complexBindingToolStripMenuItem.Size = new System.Drawing.Size(194, 22);
            this.complexBindingToolStripMenuItem.Text = "UserDocumentBinding";
            this.complexBindingToolStripMenuItem.Click += new System.EventHandler(this.complexBindingToolStripMenuItem_Click);
            // 
            // dataViewToolStripMenuItem
            // 
            this.dataViewToolStripMenuItem.Name = "dataViewToolStripMenuItem";
            this.dataViewToolStripMenuItem.Size = new System.Drawing.Size(194, 22);
            this.dataViewToolStripMenuItem.Text = "DataView";
            this.dataViewToolStripMenuItem.Click += new System.EventHandler(this.dataViewToolStripMenuItem_Click);
            // 
            // classToolStripMenuItem
            // 
            this.classToolStripMenuItem.Name = "classToolStripMenuItem";
            this.classToolStripMenuItem.Size = new System.Drawing.Size(194, 22);
            this.classToolStripMenuItem.Text = "Class";
            this.classToolStripMenuItem.Click += new System.EventHandler(this.classToolStripMenuItem_Click);
            // 
            // classTest2ToolStripMenuItem
            // 
            this.classTest2ToolStripMenuItem.Name = "classTest2ToolStripMenuItem";
            this.classTest2ToolStripMenuItem.Size = new System.Drawing.Size(194, 22);
            this.classTest2ToolStripMenuItem.Text = "ClassTest2";
            this.classTest2ToolStripMenuItem.Click += new System.EventHandler(this.classTest2ToolStripMenuItem_Click);
            // 
            // Menu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Menu";
            this.Text = "Menu";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem openToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem connectionToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem zxcToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem disconnectedToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem documentBindingToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem complexBindingToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem dataViewToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem classToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem classTest2ToolStripMenuItem;
    }
}