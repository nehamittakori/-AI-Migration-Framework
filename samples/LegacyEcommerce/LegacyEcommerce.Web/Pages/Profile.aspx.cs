using System;
using System.Web.UI;
using LegacyEcommerce.Business;
using LegacyEcommerce.Models;
using LegacyEcommerce.Web.Infrastructure;

namespace LegacyEcommerce.Web.Pages
{
    public partial class Profile : Page
    {
        private readonly IUserService _userService;

        public Profile()
        {
            _userService = ServiceLocator.Resolve<IUserService>();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserId"] == null)
            {
                Response.Redirect(ResolveUrl("~/Pages/Login.aspx"));
                return;
            }

            if (!IsPostBack)
            {
                LoadProfile();
            }
        }

        private void LoadProfile()
        {
            // LEGACY PATTERN: Session is read directly for authenticated user context.
            var userId = Convert.ToInt32(Session["UserId"]);
            var user = _userService.GetUserById(userId);

            if (user == null)
            {
                user = new User
                {
                    UserId = userId,
                    Username = Convert.ToString(Session["Username"]),
                    FirstName = Convert.ToString(Session["UserFullName"]),
                    LastName = string.Empty,
                    Role = Convert.ToString(Session["UserRole"]),
                    Email = string.Empty,
                    CreatedDate = DateTime.MinValue
                };
            }

            lblUsername.Text = user.Username;
            lblEmail.Text = user.Email;
            lblFullName.Text = !string.IsNullOrWhiteSpace(user.FullName) ? user.FullName : Convert.ToString(Session["UserFullName"]);
            lblRole.Text = user.Role;
            lblMemberSince.Text = user.CreatedDate == DateTime.MinValue ? "Unknown" : user.CreatedDate.ToString("d");
            lblErrorMessage.Visible = false;
        }
    }
}
