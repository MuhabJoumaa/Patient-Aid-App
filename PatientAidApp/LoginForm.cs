using System;
using System.Windows.Forms;

namespace PatientAidApp
{
    public partial class LoginForm : Form
    {
        private readonly DatabaseManager databaseManager;
        public LoginForm(DatabaseManager databaseManager)
        {
            InitializeComponent();
            this.databaseManager = databaseManager;
        }

        private void LoginButton_Click(object sender, EventArgs e)
        {
            string username = this.usernameTextBox.Text, password = this.passwordTextBox.Text;
            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("The username field should not be left blank.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("The password field should not be left blank.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (username.Length > 50)
            {
                MessageBox.Show("Username should not exceed 50 characters.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (password.Length < 8 || password.Length > 32)
            {
                MessageBox.Show("Password should be between 8 and 32 characters.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            bool result = this.databaseManager.Login(username, password);
            if (!result)
            {
                MessageBox.Show("Patient account does not exist.\nLogin failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                this.Hide();
                var medicinesForm = new MedicinesForm(this.databaseManager, username);
                medicinesForm.Show();
            }
        }

        private void CreateAccountButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            var createAccountForm = new CreateAccountForm(this.databaseManager);
            createAccountForm.Show();
        }

        private void RecoverPasswordButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            var recoverPasswordForm = new RecoverPasswordForm(this.databaseManager);
            recoverPasswordForm.Show();
        }

        private void ShowPasswordCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (this.showPasswordCheckBox.Checked)
            {
                this.passwordTextBox.PasswordChar = '\0';
            }
            else
            {
                this.passwordTextBox.PasswordChar = '*';
            }
        }

        private void LoginForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            this.databaseManager.CloseConnection();
        }

        private void LoginForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
