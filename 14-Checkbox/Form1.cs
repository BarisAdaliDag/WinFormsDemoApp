namespace WinFormsDemo
{
    public partial class Form1 : Form
    {
        string toppings = "";

        public Form1()
        {
            InitializeComponent();
            radioPayPal.Checked = true;
            cbCheese.Checked = true;
        }

        private void RadioButtonSelection_CheckedChanged(object sender, EventArgs e)
        {
            if (radioVisa.Checked)
            {
                lblSelection.Text = radioVisa.Text;
            }
            else if (radioCash.Checked)
            {
                lblSelection.Text = radioCash.Text;
            }
            else if (radioPayPal.Checked)
            {
                lblSelection.Text = radioPayPal.Text;
            }
        }

        private void PizzaSelection_CheckedChanged(object sender, EventArgs e)
        {
            toppings = "";

            if (cbCheese.Checked)
            {
                toppings += cbCheese.Text + ", ";
            }
            if (cbMushrooms.Checked)
            {
                toppings += cbMushrooms.Text + ", ";
            }
            if (cbPepperoni.Checked)
            {
                toppings += cbPepperoni.Text + ", ";
            }

            lblPizzaSelection.Text = toppings != ""
                ? toppings
                : "You did not select any topping.";
        }

        private void btnOrder_Click(object sender, EventArgs e)
        {
            if (toppings != "")
            {
                MessageBox.Show("Your order summary!\n" +
                    "You have the following toppings\n" +
                    toppings);
            }
            else
            {
                lblPizzaSelection.Text = "You did not select any topping.";
            }
        }
    }
}
