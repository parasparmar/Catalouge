namespace Catalouge
{
    partial class frmMain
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
            TreeNode treeNode7 = new TreeNode("Dashboard");
            TreeNode treeNode8 = new TreeNode("Project Planning");
            TreeNode treeNode9 = new TreeNode("Purchases");
            TreeNode treeNode10 = new TreeNode("Home", new TreeNode[] { treeNode7, treeNode8, treeNode9 });
            TreeNode treeNode11 = new TreeNode("Add / Edit Users");
            TreeNode treeNode12 = new TreeNode("Users", new TreeNode[] { treeNode11 });
            spc = new SplitContainer();
            tv = new TreeView();
            ((System.ComponentModel.ISupportInitialize)spc).BeginInit();
            spc.Panel1.SuspendLayout();
            spc.SuspendLayout();
            SuspendLayout();
            // 
            // spc
            // 
            spc.Dock = DockStyle.Fill;
            spc.Location = new Point(0, 0);
            spc.Margin = new Padding(4, 5, 4, 5);
            spc.MinimumSize = new Size(286, 0);
            spc.Name = "spc";
            // 
            // spc.Panel1
            // 
            spc.Panel1.Controls.Add(tv);
            spc.Panel1MinSize = 200;
            spc.Panel2MinSize = 200;
            spc.Size = new Size(1142, 750);
            spc.SplitterDistance = 284;
            spc.SplitterWidth = 6;
            spc.TabIndex = 0;
            // 
            // tv
            // 
            tv.Dock = DockStyle.Fill;
            tv.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tv.Location = new Point(0, 0);
            tv.Margin = new Padding(4);
            tv.Name = "tv";
            treeNode7.Name = "dashboard";
            treeNode7.Text = "Dashboard";
            treeNode8.Name = "project";
            treeNode8.Text = "Project Planning";
            treeNode9.Name = "purchases";
            treeNode9.Text = "Purchases";
            treeNode10.Name = "home";
            treeNode10.Text = "Home";
            treeNode11.Name = "manage_users";
            treeNode11.Text = "Add / Edit Users";
            treeNode12.Name = "users";
            treeNode12.Text = "Users";
            tv.Nodes.AddRange(new TreeNode[] { treeNode10, treeNode12 });
            tv.Size = new Size(284, 750);
            tv.TabIndex = 0;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1142, 750);
            Controls.Add(spc);
            Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 5, 4, 5);
            Name = "frmMain";
            Text = "Main";
            spc.Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)spc).EndInit();
            spc.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer spc;
        private TreeView tv;
    }
}
