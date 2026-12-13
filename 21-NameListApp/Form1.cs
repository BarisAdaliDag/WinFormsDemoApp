namespace WinFormsDemo
{
    public partial class Form1 : Form
    {
        List<string> nameList = new List<string>()
        { "Salar:male", "Sarah:female", "Peter:male" };

        string[] gender = { "male", "female" };

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // combobox
            comboGender.Items.AddRange(gender);
            comboGender.SelectedIndex = 0;
            // initialize listbox with the datasource
            lbxShowName.DataSource = nameList;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = tbxName.Text;
            string genderInput = comboGender.SelectedItem.ToString();

            if (!string.IsNullOrEmpty(name))
            {
                nameList.Add(name + ":" + genderInput);
                UpdateGUI();
            }
        }

        void UpdateGUI()
        {
            lbxShowName.DataSource = null;
            lbxShowName.DataSource = nameList;
        }

        private void RadioGender_CheckedChange(object sender, EventArgs e)
        {
            List<string> tempName = new List<string>();

            if (radioMale.Checked)
            {
                if (nameList.Count > 0)
                {
                    for (int i = 0; i < nameList.Count; i++)
                    {
                        string[] splitName = nameList[i].Split(':');
                        if (splitName[1] == "male")
                        {
                            tempName.Add(nameList[i]);
                        }
                    }
                }

                lbxShowName.DataSource = null;
                lbxShowName.DataSource = tempName;
            }
            else if (radioFemale.Checked)
            {
                if (nameList.Count > 0)
                {
                    for (int i = 0; i < nameList.Count; i++)
                    {
                        string[] splitName = nameList[i].Split(':');
                        if (splitName[1] == "female")
                        {
                            tempName.Add(nameList[i]);
                        }
                    }
                }

                lbxShowName.DataSource = null;
                lbxShowName.DataSource = tempName;
            }
            else if (radioAll.Checked)
            {
                UpdateGUI();
            }
        }
    }
}
