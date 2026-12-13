namespace WinFormsDemo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            MessageBox.Show("You have error in your code!", "Error Message",
                MessageBoxButtons.YesNoCancel, MessageBoxIcon.Error,
                MessageBoxDefaultButton.Button3);
        }
    }
}
