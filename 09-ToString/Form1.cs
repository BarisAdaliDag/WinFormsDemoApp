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
            btnPlayAgain.Text = (2 + 2).ToString();
            btnNewRound.Text = (3 + 3).ToString();
            btnClose.Text = (4 + 4).ToString();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
