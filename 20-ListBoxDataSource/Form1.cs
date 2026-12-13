namespace WinFormsDemo
{
    public partial class Form1 : Form
    {
        List<string> nameList = new List<string>();

        public Form1()
        {
            InitializeComponent();
            lbxName.DataSource = nameList;
        }

        private void btnAddName_Click(object sender, EventArgs e)
        {
            string name = tbxName.Text;

            if (!string.IsNullOrEmpty(name))
            {
                nameList.Add(name);

                // Refresh
                RefreshGUI();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            nameList.Clear();

            // Refresh
            RefreshGUI();
        }

        private void btnShowSelection_Click(object sender, EventArgs e)
        {
            int index = lbxName.SelectedIndex; // -1

            if (index != -1)
            {
                MessageBox.Show("You selected a name: " + nameList[index] +
                    ", which is at index: " + index);
            }
        }

        private void lbxName_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = lbxName.SelectedIndex; // -1

            if (index != -1)
            {
                lblShowSelection.Text = "Items index is: " + index + "\n" +
                    "Selected item's name: " + nameList[index];
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // RemoveAt(index)
            int index = lbxName.SelectedIndex; // -1

            if (index != -1)
            {
                nameList.RemoveAt(index);

                // Refresh
                RefreshGUI();
            }
        }

        void RefreshGUI()
        {
            lbxName.DataSource = null;
            lbxName.DataSource = nameList;
        }
    }
}
