using MyLibrary;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Forms
{
    public partial class LoginForm : Form
    {
        public static string UserRole { get; private set; } = "Гость";
        public static string UserFullName { get; private set; } = "Гость";

        public LoginForm()
        {
            InitializeComponent();
            btnLogin.Click += BtnLogin_Click;
            btnGuest.Click += BtnGuest_Click;
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string pass = txtPassword.Text.Trim();
            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Введите логин и пароль");
                return;
            }

            string sql = $"SELECT role, full_name FROM users WHERE login='{login}' AND password='{pass}'";
            DataTable dt = DB.Query(sql);
            if (dt.Rows.Count == 1)
            {
                UserRole = dt.Rows[0]["role"].ToString();
                UserFullName = dt.Rows[0]["full_name"].ToString();
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль");
            }
        }

        private void BtnGuest_Click(object sender, EventArgs e)
        {
            UserRole = "Гость";
            UserFullName = "Гость";
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
