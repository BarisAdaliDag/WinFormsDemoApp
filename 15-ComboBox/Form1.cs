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
    }
}
