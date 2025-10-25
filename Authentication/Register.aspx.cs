using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using GadgetHubClient.ServiceReference1;


namespace GadgetHubClient.Authentication
{
    public partial class Register : System.Web.UI.Page
    {
         serviceSoapClient client = new serviceSoapClient();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                ClearErrorMessages();

                // Show success message if redirected from registration
                if (Request.QueryString["msg"] == "registered")
                {
                    lblSuccess.Text = "Registration successful! Please login.";
                    lblSuccess.Visible = true;
                }
            }
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            ClearErrorMessages();

            if (!ValidateInputs())
                return;

            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            string email = txtEmail.Text.Trim();
            string role = ddlRole.SelectedValue;

            try
            {
                // Check username availability
                if (client.CheckUsernameExists(username))
                {
                    ShowUsernameError("Username already exists. Please choose another.");
                    return;
                }

                // Check email availability
                if (client.CheckEmailExists(email))
                {
                    ShowEmailError("Email already registered. Please use another email or login.");
                    return;
                }

                // Register user
                string result = client.RegisterUser(username, password, email, role);

                if (result == "success")
                {
                    lblSuccess.Text = "Registration successful! You can now login.";
                    lblSuccess.Visible = true;

                    // Clear the form
                    txtUsername.Text = string.Empty;
                    txtPassword.Text = string.Empty;
                    txtEmail.Text = string.Empty;
                    ddlRole.SelectedIndex = 0;

                    // OPTIONAL: Add JavaScript to scroll to the success message
                    ScriptManager.RegisterStartupScript(this, GetType(), "scrollToSuccess",
                        "window.scrollTo(0, 0);", true);
                }
                else
                {
                    ShowError(result);
                }
            }
            catch (Exception ex)
            {
                // Log error (in real application)
                System.Diagnostics.Debug.WriteLine($"Registration error: {ex.Message}");
                ShowError("Service unavailable. Please try again later.");
            }
        }

        protected void txtUsername_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                bool exists = client.CheckUsernameExists(txtUsername.Text.Trim());
                if (exists)
                {
                    ShowUsernameError("Username already taken");
                }
            }
        }

        protected void txtEmail_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                bool exists = client.CheckEmailExists(txtEmail.Text.Trim());
                if (exists)
                {
                    ShowEmailError("Email already registered");
                }
            }
        }

        private bool ValidateInputs()
        {
            bool isValid = true;

            // Validate username
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                ShowUsernameError("Username is required");
                isValid = false;
            }
            else if (txtUsername.Text.Length < 4)
            {
                ShowUsernameError("Username must be at least 4 characters");
                isValid = false;
            }

            // Validate email
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                ShowEmailError("Email is required");
                isValid = false;
            }
            else if (!System.Text.RegularExpressions.Regex.IsMatch(txtEmail.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                ShowEmailError("Invalid email format");
                isValid = false;
            }

            // Validate password
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                ShowPasswordError("Password is required");
                isValid = false;
            }
            else if (txtPassword.Text.Length < 6)
            {
                ShowPasswordError("Password must be at least 6 characters");
                isValid = false;
            }

            // Validate role
            if (ddlRole.SelectedValue == "Select")
            {
                ShowError("Please select a role");
                isValid = false;
            }

            return isValid;
        }

        private void ClearErrorMessages()
        {
            lblError.Visible = false;
            lblUsernameError.Visible = false;
            lblEmailError.Visible = false;
            lblPasswordError.Visible = false;
            lblSuccess.Visible = false;
        }

        private void ShowError(string message)
        {
            lblError.Text = message;
            lblError.Visible = true;
        }

        private void ShowUsernameError(string message)
        {
            lblUsernameError.Text = message;
            lblUsernameError.Visible = true;
        }

        private void ShowEmailError(string message)
        {
            lblEmailError.Text = message;
            lblEmailError.Visible = true;
        }

        private void ShowPasswordError(string message)
        {
            lblPasswordError.Text = message;
            lblPasswordError.Visible = true;
        }


    }
}