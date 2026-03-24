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
    public partial class LoginForm : Form
    {
        SqlConnection conn = new SqlConnection(DB.connectionString);
        public LoginForm()
        {
            InitializeComponent();
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            conn.Open();

            SqlCommand cmd = new SqlCommand(
            "SELECT COUNT(*) FROM UsersLogin WHERE Login=@l AND Password=@p", conn);

            cmd.Parameters.AddWithValue("@l", textBoxLogin.Text);
            cmd.Parameters.AddWithValue("@p", textBoxPassword.Text);

            int count = (int)cmd.ExecuteScalar();

            conn.Close();

            if (count > 0)
            {
                MessageBox.Show("Вход выполнен");

                this.Hide();
                Form1 main = new Form1();
                main.Show();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль");
            }
        }
    }
}
