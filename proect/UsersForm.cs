using System.Data;
using System.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace proect
{
    public partial class UsersForm : Form
    {
        SqlConnection conn = new SqlConnection(DB.connectionString);
        public UsersForm()
        {
            InitializeComponent();

            textBoxPhone.MaxLength = 11;
        }
        void LoadUsers()
        {
            conn.Open();

            SqlDataAdapter adapter =
                new SqlDataAdapter("SELECT * FROM Users", conn);

            DataTable table = new DataTable();
            adapter.Fill(table);

            dataGridView1.DataSource = table;

            conn.Close();
        }

        private void UsersForm_Load(object sender, EventArgs e)
        {
            LoadUsers();
        }
        bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                MessageBox.Show("Введите ФИО");
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBoxAddress.Text))
            {
                MessageBox.Show("Введите адрес");
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBoxPhone.Text))
            {
                MessageBox.Show("Введите телефон");
                return false;
            }

            if (!System.Text.RegularExpressions.Regex.IsMatch(textBoxPhone.Text, @"^\d+$"))
            {
                MessageBox.Show("Телефон должен содержать только цифры");
                return false;
            }

            return true;
        }
        void ClearFields()
        {
            textBoxName.Clear();
            textBoxAddress.Clear();
            textBoxPhone.Clear();
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;
            conn.Open();

            SqlCommand cmd = new SqlCommand(
            "INSERT INTO Users (FullName, Address, Phone) VALUES (@n, @a, @p)", conn);

            cmd.Parameters.AddWithValue("@n", textBoxName.Text);
            cmd.Parameters.AddWithValue("@a", textBoxAddress.Text);
            cmd.Parameters.AddWithValue("@p", textBoxPhone.Text);

            cmd.ExecuteNonQuery();

            conn.Close();

            LoadUsers();

            ClearFields();
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            conn.Open();

            int id = Convert.ToInt32(dataGridView1.CurrentRow.Cells["Id"].Value);

            SqlCommand cmd = new SqlCommand(
            "DELETE FROM Users WHERE Id=@id", conn);

            cmd.Parameters.AddWithValue("@id", id);

            cmd.ExecuteNonQuery();

            conn.Close();

            LoadUsers();
        }

   
        private void textBoxPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
    }

