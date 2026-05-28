using System;
using System.Web.Security;
using System.Web.UI;
using LegacyEcommerce.Business;
using LegacyEcommerce.Web.Infrastructure;

namespace LegacyEcommerce.Web.Pages
{
    public partial class Login : Page
    {
        private readonly IUserService _userService;

        public Login()
        {
            _userService = ServiceLocator.Resolve<IUserService>();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                var message = Request.QueryString["message"];
                if (!string.IsNullOrWhiteSpace(message))
                {
                    lblMessage.Text = Server.UrlDecode(message);
                    lblMessage.Visible = true;
                }
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            lblErrorMessage.Visible = false;
            lblMessage.Visible = false;

            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                ShowError("Username and password are required.");
                return;
            }

            var user = _userService.Login(txtUsername.Text.Trim(), txtPassword.Text);
            if (user == null)
            {
                ShowError("Invalid username or password.");
                return;
            }

            // LEGACY PATTERN: Forms authentication and Session values are set directly in the page.
            FormsAuthentication.SetAuthCookie(user.Username, chkRememberMe.Checked);
            Session["UserId"] = user.UserId;
            Session["Username"] = user.Username;
            Session["UserRole"] = user.Role;
            Session["UserFullName"] = user.FullName;

            // LEGACY PATTERN: Query string based return URL handling.
            var returnUrl = Request.QueryString["ReturnUrl"];
            if (!string.IsNullOrWhiteSpace(returnUrl))
            {
                Response.Redirect(returnUrl);
                return;
            }

            Response.Redirect(ResolveUrl("~/Default.aspx"));
        }

        private void ShowError(string message)
        {
            lblErrorMessage.Text = message;
            lblErrorMessage.Visible = true;
        }
    }
}
