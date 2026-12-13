namespace WinFormsDemo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            string outputMessage = "";
            // Read input from the textboxes
            string name = tbxName.Text;
            string prof = tbxProf.Text;
            string userId = tbxUserId.Text;
            string pass = tbxPassword.Text;
            string age = tbxAge.Text;

            // Process

            if (!string.IsNullOrEmpty(name) &&
                !string.IsNullOrEmpty(prof) &&
                !string.IsNullOrEmpty(userId) &&
                !string.IsNullOrEmpty(pass) &&
                !string.IsNullOrEmpty(age))
            {
                outputMessage = $"Information received!\n" +
                    $"{name}\n{prof}\n{userId}\n******\n{age}";

                // output
                lblSubmittedInformation.Text = outputMessage;
                lblSubmittedInformation.Visible = true;
            }
            else
            {
                MessageBox.Show("Provide full information!");
            }
        }
    }
}
