namespace WinFormsDemo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAddName_Click(object sender, EventArgs e)
        {
            string name = tbxName.Text;

            if (!string.IsNullOrEmpty(name))
            {
                lbxName.Items.Add(name);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            lbxName.Items.Clear();
        }

        private void btnShowSelection_Click(object sender, EventArgs e)
        {
            int index = lbxName.SelectedIndex; // -1

            if (index != -1)
            {
                lblShowSelection.Text = "Items index is: " + index + "\n" +
                    "Selected item's name: " + lbxName.SelectedItem.ToString();
            }
        }

        private void lbxName_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = lbxName.SelectedIndex; // -1

            if (index != -1)
            {
                lblShowSelection.Text = "Items index is: " + index + "\n" +
                    "Selected item's name: " + lbxName.SelectedItem.ToString();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // RemoveAt
            int index = lbxName.SelectedIndex;

            if (index != -1)
            {
                lbxName.Items.RemoveAt(index);
            }
        }
    }
}
