namespace WinFormsDemo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            lblName.Text = "Name: ";
            lblProfession.Text = "Profession: ";
            lblAge.Text = "Age: ";
        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            string name = "Salar";
            string prof = "Teacher";
            int age = 40;

            lblName.Text = "Name: " + name;
            lblProfession.Text = "Profession: " + prof;
            lblAge.Text = "Age: " + age;

            lblError.Visible = true;
        }
    }
}
