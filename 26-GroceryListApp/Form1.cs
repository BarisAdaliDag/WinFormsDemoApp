namespace WinFormsDemo
{
    public partial class Form1 : Form
    {
        string[] units = { "cm", "ft", "g", "gallon",
                           "inch", "kg", "lb", "lit",
                           "m", "oz", "piece" };

        List<string> shoppingList = new List<string>();

        public Form1()
        {
            InitializeComponent();
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DialogResult userResponse = MessageBox.Show("Do you want to exit the " +
                "application?", "Warning", MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);

            if (userResponse == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            comboUnits.Items.AddRange(units);
            comboUnits.SelectedIndex = 5;

            // bind the datasource
            lbxShoppingList.DataSource = shoppingList;
        }

        private void UpdateGUI()
        {
            lbxShoppingList.DataSource = null;
            lbxShoppingList.DataSource = shoppingList;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string item = tbxItem.Text;
            string unit = comboUnits.SelectedItem.ToString();

            double amount = 0;
            bool amountOk = double.TryParse(tbxAmount.Text, out amount);

            if (!string.IsNullOrEmpty(item) &&
                !string.IsNullOrEmpty(unit) && amountOk)
            {
                string row = $"{item}\t\t {amount} {unit}";
                shoppingList.Add(row);
                UpdateGUI();
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            int index = lbxShoppingList.SelectedIndex;

            if (index != -1)
            {
                // delete operation
                DialogResult deleteConfirmation = MessageBox.Show("Do you really want to " +
                    "remove the item?", "Warning", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);

                if (deleteConfirmation == DialogResult.Yes)
                {
                    shoppingList.RemoveAt(index);
                    UpdateGUI();
                }
            }
            else
            {
                lblError.Text = "You must select an item to delete it!";
                lblError.Visible = true;
            }
        }

        private void lbxShoppingList_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblError.Text = "";
            lblError.Visible = false;
        }
    }
}
