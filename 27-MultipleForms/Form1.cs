namespace WinFormsDemo
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void btnShowAboutUs_Click(object sender, EventArgs e)
        {
            frmAboutUs fAbout = new frmAboutUs();

            // Show(), ShowDialog()
            fAbout.ShowDialog();
        }
    }
}
