namespace WinFormsDemo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            btnClose.Enabled = true;
            btnNewRound.Enabled = true;
            btnPlayAgain.Enabled = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            btnClose.Enabled = false;
            btnNewRound.Enabled = false;
            btnPlayAgain.Enabled = false;
        }
    }
}
