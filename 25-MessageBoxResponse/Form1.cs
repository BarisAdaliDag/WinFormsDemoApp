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
            DialogResult userSelection = MessageBox.Show("You have error in your code!", "Error Message",
                MessageBoxButtons.YesNoCancel, MessageBoxIcon.Error,
                MessageBoxDefaultButton.Button3);

            if (DialogResult.Yes == userSelection)
            {
                lblUserSelection.Text = "You selected Yes";
            }
            else if (DialogResult.No == userSelection)
            {
                lblUserSelection.Text = "You selected No";
            }
            else if (DialogResult.Cancel == userSelection)
            {
                lblUserSelection.Text = "You selected Cancel";
            }
        }
    }
}
