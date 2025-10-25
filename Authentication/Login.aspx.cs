using GadgetHubClient.ServiceReference1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;


namespace GadgetHubClient.Authentication
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["msg"] == "registered")
                {
                    lblSuccess.Text = "Registration successful! Please login with your credentials.";
                    lblSuccess.Visible = true;
                }
                // Check for remember me cookie
                if (Request.Cookies["GadgetHub_Remember"] != null)
                {
                    txtUsername.Text = Request.Cookies["GadgetHub_Remember"]["Username"];
                    chkRemember.Checked = true;
                }
            }
        }

        protected void btnLogin_Click1(object sender, EventArgs e)
        {
            // Validate inputs
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                ShowErrorMessage("Please enter both username and password.");
                return;
            }

            try
            {
                serviceSoapClient client = new serviceSoapClient();
                var user = client.LoginUser(txtUsername.Text, txtPassword.Text);

                if (user != null)
                {
                    // Handle remember me functionality
                    if (chkRemember.Checked)
                    {
                        HttpCookie rememberCookie = new HttpCookie("GadgetHub_Remember");
                        rememberCookie["Username"] = txtUsername.Text;
                        rememberCookie.Expires = DateTime.Now.AddDays(30);
                        Response.Cookies.Add(rememberCookie);
                    }
                    else
                    {
                        if (Request.Cookies["GadgetHub_Remember"] != null)
                        {
                            Response.Cookies["GadgetHub_Remember"].Expires = DateTime.Now.AddDays(-1);
                        }
                    }

                    // Store user in session (with additional role information)
                    Session["User"] = user;
                    Session["UserRole"] = user.Role;
                    Session["Username"] = user.Username;

                    System.Diagnostics.Debug.WriteLine($"User role: {user.Role}");

                    // Redirect to the unified dashboard for all roles
                    Response.Redirect("~/Customer/Dashboard.aspx");
                }
                else
                {
                    ShowErrorMessage("Invalid Username or Password.");
                }
            }
            catch (Exception ex)
            {
                // Log the error (in a real application)
                System.Diagnostics.Debug.WriteLine($"Login error: {ex.Message}");
                ShowErrorMessage("An error occurred during login. Please try again.");
            }
        }
        private void ShowErrorMessage(string message)
        {
            errorMessage.Visible = true;
            errorMessage.Attributes["class"] = "login-message error-message";
            litErrorMessage.Text = message;
        }
    }
}