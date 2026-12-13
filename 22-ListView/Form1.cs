namespace WinFormsDemo
{
    public partial class Form1 : Form
    {
        string[] grades = { "A", "B", "C", "D", "E", "F" };

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboGrade.Items.AddRange(grades);
            comboGrade.SelectedIndex = 0;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string code = tbxCode.Text;
            string name = tbxName.Text;
            string grade = comboGrade.SelectedItem.ToString();

            if (!string.IsNullOrEmpty(code) &&
                !string.IsNullOrEmpty(name) &&
                !string.IsNullOrEmpty(grade))
            {
                // create and insert row
                // Get ready a row
                ListViewItem singleRow = new ListViewItem(code);
                singleRow.SubItems.Add(name);
                singleRow.SubItems.Add(grade);

                lvStudentInformation.Items.Add(singleRow);
            }
        }

        private void lvStudentInformation_DoubleClick(object sender, EventArgs e)
        {
            ListViewItem selectedRow = lvStudentInformation.SelectedItems[0];

            string id = selectedRow.Text;
            string name = selectedRow.SubItems[1].Text;
            string grade = selectedRow.SubItems[2].Text;

            MessageBox.Show("You selected the following student!" +
                "\nStudent Id: " + id +
                "\nStudent Name: " + name +
                "\nStudent Grade: " + grade);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lvStudentInformation.SelectedItems.Count > 0)
            {
                ListViewItem selectedRowToDelete = lvStudentInformation.SelectedItems[0];
                lvStudentInformation.Items.Remove(selectedRowToDelete);
            }
        }
    }
}
