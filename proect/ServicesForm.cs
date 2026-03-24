using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace proect
{
    public partial class ServicesForm : Form
    {
        SqlConnection conn = new SqlConnection(DB.connectionString);
        public ServicesForm()
        {
            InitializeComponent();
        }
        void LoadServices()
        {
            conn.Open();

            SqlDataAdapter adapter =
                new SqlDataAdapter("SELECT * FROM Services", conn);

            DataTable table = new DataTable();
            adapter.Fill(table);

            dataGridView1.DataSource = table;

            conn.Close();
        }
        private void ServicesForm_Load(object sender, EventArgs e)
        {
            LoadServices();
        }

        bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(textBoxService.Text))
            {
                MessageBox.Show("Введите название услуги");
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBoxTariff.Text))
            {
                MessageBox.Show("Введите тариф");
                return false;
            }

            if (!decimal.TryParse(textBoxTariff.Text, out _))
            {
                MessageBox.Show("Тариф должен быть числом");
                return false;
            }

            return true;
        }
        void ClearFields()
        {
            textBoxService.Clear();
            textBoxTariff.Clear();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            conn.Open();

            SqlCommand cmd = new SqlCommand(
            "INSERT INTO Services(ServiceName, Tariff) VALUES (@n,@t)", conn);

            cmd.Parameters.AddWithValue("@n", textBoxService.Text);
            cmd.Parameters.AddWithValue("@t", textBoxTariff.Text);

            cmd.ExecuteNonQuery();

            conn.Close();

            LoadServices();
            ClearFields();
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            conn.Open();

            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Id"].Value);

            SqlCommand cmd = new SqlCommand(
            "DELETE FROM Services WHERE Id=@id", conn);

            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();

            conn.Close();

            LoadServices();
        }
    }
}
