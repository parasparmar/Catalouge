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
            TreeNode treeNode1 = new TreeNode("Dashboard");
            TreeNode treeNode2 = new TreeNode("Project Planning");
            TreeNode treeNode3 = new TreeNode("Purchases");
            TreeNode treeNode4 = new TreeNode("Home", new TreeNode[] { treeNode1, treeNode2, treeNode3 });
            TreeNode treeNode5 = new TreeNode("Add / Edit Users");
            TreeNode treeNode6 = new TreeNode("Users", new TreeNode[] { treeNode5 });
            spc = new SplitContainer();
            tv = new TreeView();
            lblTitle = new Label();
            ((System.ComponentModel.ISupportInitialize)spc).BeginInit();
            spc.Panel1.SuspendLayout();
            spc.Panel2.SuspendLayout();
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
            // 
            // spc.Panel2
            // 
            spc.Panel2.Controls.Add(lblTitle);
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
            treeNode1.Name = "dashboard";
            treeNode1.Text = "Dashboard";
            treeNode2.Name = "project";
            treeNode2.Text = "Project Planning";
            treeNode3.Name = "purchases";
            treeNode3.Text = "Purchases";
            treeNode4.Name = "home";
            treeNode4.Text = "Home";
            treeNode5.Name = "manage_users";
            treeNode5.Text = "Add / Edit Users";
            treeNode6.Name = "users";
            treeNode6.Text = "Users";
            tv.Nodes.AddRange(new TreeNode[] { treeNode4, treeNode6 });
            tv.Size = new Size(284, 750);
            tv.TabIndex = 0;
            tv.AfterSelect += tv_AfterSelect;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(34, 32);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(63, 25);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "label1";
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
            spc.Panel2.ResumeLayout(false);
            spc.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)spc).EndInit();
            spc.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer spc;
        private TreeView tv;
        private Label lblTitle;
    }
}
