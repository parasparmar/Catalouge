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
            spc = new SplitContainer();
            ((System.ComponentModel.ISupportInitialize)spc).BeginInit();
            spc.SuspendLayout();
            SuspendLayout();
            // 
            // spc
            // 
            spc.Dock = DockStyle.Fill;
            spc.Location = new Point(0, 0);
            spc.MinimumSize = new Size(200, 0);
            spc.Name = "spc";
            spc.Panel1MinSize = 200;
            spc.Panel2MinSize = 200;
            spc.Size = new Size(800, 450);
            spc.SplitterDistance = 200;
            spc.TabIndex = 0;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(spc);
            Name = "frmMain";
            Text = "Main";
            ((System.ComponentModel.ISupportInitialize)spc).EndInit();
            spc.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer spc;
    }
}
