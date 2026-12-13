namespace WinFormsDemo
{
    public partial class Form1 : Form
    {
        string[] vehicle = { "Car", "Mc", "Bus", "Bike", "Tram" };

        public Form1()
        {
            InitializeComponent();
            // Insert
            comboVehicle.Items.AddRange(vehicle);
            comboVehicle.SelectedIndex = 0;

            panelPark.Enabled = false;
            tabControlParkingSystem.SelectedTab = tabPagePay;
        }

        private void btnPark_Click(object sender, EventArgs e)
        {
            string regNumber = tbxRegNum.Text;

            bool regNumberOk = !string.IsNullOrEmpty(regNumber);

            // SelectedItem

            if (comboVehicle.SelectedItem != null && regNumberOk)
            {
                string type = comboVehicle.SelectedItem.ToString();
                lblParkingStatus.Text = regNumber + " (type) " + type;
            }
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            panelPark.Enabled = true;
            tabControlParkingSystem.SelectedTab = tabPagePark;
        }
    }
}
