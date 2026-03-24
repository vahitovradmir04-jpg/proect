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
    public partial class PaymentsForm : Form
    {
        SqlConnection conn = new SqlConnection(DB.connectionString);
        public PaymentsForm()
        {
            InitializeComponent();
        }
        void LoadCharges()
        {
            SqlDataAdapter adapter =
                new SqlDataAdapter("SELECT * FROM Charges", conn);

            DataTable table = new DataTable();
            adapter.Fill(table);

            comboCharges.DataSource = table;
            comboCharges.DisplayMember = "Id";
            comboCharges.ValueMember = "Id";
        }
        void LoadPayments()
        {
            SqlDataAdapter adapter =
                new SqlDataAdapter("SELECT * FROM Payments", conn);

            DataTable table = new DataTable();
            adapter.Fill(table);

            dataGridView1.DataSource = table;
        }
        private void PaymentsForm_Load(object sender, EventArgs e)
        {
            LoadCharges();
            LoadPayments();
        }
        bool ValidateInput()
        {
            if (comboCharges.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите начисление");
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
            "INSERT INTO Payments(ChargeId, PaymentDate, Amount) VALUES (@c,@d,@a)", conn);

            cmd.Parameters.AddWithValue("@c", comboCharges.SelectedValue);
            cmd.Parameters.AddWithValue("@d", dateTimePicker1.Value);
            cmd.Parameters.AddWithValue("@a", textBoxAmount.Text);

            cmd.ExecuteNonQuery();

            conn.Close();

            LoadPayments();
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            conn.Open();

            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Id"].Value);

            SqlCommand cmd = new SqlCommand(
            "DELETE FROM Payments WHERE Id=@id", conn);

            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();

            conn.Close();

            LoadPayments();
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
