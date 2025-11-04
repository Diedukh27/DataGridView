using Bogus;

namespace MyDataGrid
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }


        private void btnAdd_Click_1(object sender, EventArgs e)
        {

            {

                if (!int.TryParse(txtkilkist.Text, out int count) || count <= 0)
                {
                    MessageBox.Show("¬каж≥ть коректну к≥льк≥сть!");
                    return;
                }

                var faker = new Faker("uk");

                for (int i = 0; i < count; i++)
                {
                    object[] items =
                    {
                        (i + 1).ToString(),
                        faker.Name.FullName(),
                        faker.Phone.PhoneNumber("+38(0##) ### ## ##"),
                        faker.Internet.Email()
                    };
                    dgvUsers.Rows.Add(items);
                }
                           ;
            }


        }
    }
}


