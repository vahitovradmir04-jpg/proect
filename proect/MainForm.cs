namespace proect
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        void OpenForm(Form form)
        {
            panelMain.Controls.Clear(); // очищаем

            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;

            panelMain.Controls.Add(form);
            form.Show();
        }

        private void buttonUsers_Click(object sender, EventArgs e)
        {
            OpenForm(new UsersForm());
        }

        private void buttonServices_Click(object sender, EventArgs e)
        {
            OpenForm(new ServicesForm());
        }

        private void buttonCharges_Click(object sender, EventArgs e)
        {
            OpenForm(new ChargesForm());
        }

        private void buttonPayments_Click(object sender, EventArgs e)
        {
            OpenForm(new PaymentsForm());
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Hide();

            LoginForm login = new LoginForm();
            login.Show();
        }
    }
}
