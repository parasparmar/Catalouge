namespace Catalouge
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void tv_AfterSelect(object sender, TreeViewEventArgs e)
        {
            lblTitle.Text = tv.SelectedNode.Text;
        }
    }
}
