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
    public partial class ChargesForm : Form
    {
        SqlConnection conn = new SqlConnection(DB.connectionString);
        public ChargesForm()
        {
            InitializeComponent();
        }
        void LoadUsers()
        {
            SqlDataAdapter adapter =
                new SqlDataAdapter("SELECT * FROM Users", conn);

            DataTable table = new DataTable();
            adapter.Fill(table);

            comboUsers.DataSource = table;
            comboUsers.DisplayMember = "FullName";
            comboUsers.ValueMember = "Id";
        }
        void LoadServices()
        {
            SqlDataAdapter adapter =
                new SqlDataAdapter("SELECT * FROM Services", conn);

            DataTable table = new DataTable();
            adapter.Fill(table);

            comboServices.DataSource = table;
            comboServices.DisplayMember = "ServiceName";
            comboServices.ValueMember = "Id";
        }
        void LoadCharges()
        {
            SqlDataAdapter adapter =
                new SqlDataAdapter("SELECT * FROM Charges", conn);

            DataTable table = new DataTable();
            adapter.Fill(table);

            dataGridView1.DataSource = table;
        }
        private void ChargesForm_Load(object sender, EventArgs e)
        {
            LoadUsers();
            LoadServices();
            LoadCharges();
        }
        bool ValidateInput()
        {
            if (comboUsers.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите пользователя");
                return false;
            }

            if (comboServices.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите услугу");
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBoxAmount.Text))
            {
                MessageBox.Show("Введите сумму");
                return false;
            }

            if (!decimal.TryParse(textBoxAmount.Text, out _))
            {
                MessageBox.Show("Сумма должна быть числом");
                return false;
            }

            return true;
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            conn.Open();

            SqlCommand cmd = new SqlCommand(
            "INSERT INTO Charges(UserId, ServiceId, Amount, Period) VALUES (@u,@s,@a,@p)", conn);

            cmd.Parameters.AddWithValue("@u", comboUsers.SelectedValue);
            cmd.Parameters.AddWithValue("@s", comboServices.SelectedValue);
            cmd.Parameters.AddWithValue("@a", textBoxAmount.Text);
            cmd.Parameters.AddWithValue("@p", textBoxPeriod.Text);

            cmd.ExecuteNonQuery();

            conn.Close();

            LoadCharges();
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            conn.Open();

            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Id"].Value);

            SqlCommand cmd = new SqlCommand(
            "DELETE FROM Charges WHERE Id=@id", conn);

            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();

            conn.Close();

            LoadCharges();
        }
        private void textBoxAmount_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != ',' && e.KeyChar != '.' && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
