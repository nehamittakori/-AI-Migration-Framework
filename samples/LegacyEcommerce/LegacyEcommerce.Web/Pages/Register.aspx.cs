using System;
using System.Web.UI;
using LegacyEcommerce.Business;
using LegacyEcommerce.Web.Infrastructure;

namespace LegacyEcommerce.Web.Pages
{
    public partial class Register : Page
    {
        private readonly IUserService _userService;

        public Register()
        {
            _userService = ServiceLocator.Resolve<IUserService>();
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            lblErrorMessage.Visible = false;

            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                string.IsNullOrWhiteSpace(txtConfirmPassword.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                ShowError("All fields are required.");
                return;
            }

            if (!string.Equals(txtPassword.Text, txtConfirmPassword.Text, StringComparison.Ordinal))
            {
                ShowError("Passwords do not match.");
                return;
            }

            var userId = _userService.Register(
                txtUsername.Text.Trim(),
                txtPassword.Text,
                txtEmail.Text.Trim(),
                txtFirstName.Text.Trim(),
                txtLastName.Text.Trim());

            if (userId <= 0)
            {
                ShowError("Registration failed. Please try a different username.");
                return;
            }

            // LEGACY PATTERN: Response.Redirect used for workflow transitions.
            Response.Redirect(ResolveUrl("~/Pages/Login.aspx?message=") + Server.UrlEncode("Registration successful. Please sign in."));
        }

        private void ShowError(string message)
        {
            lblErrorMessage.Text = message;
            lblErrorMessage.Visible = true;
        }
    }
}
