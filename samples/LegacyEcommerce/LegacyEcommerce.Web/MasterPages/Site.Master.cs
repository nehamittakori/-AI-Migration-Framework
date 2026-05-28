using System;
using System.Collections.Generic;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using LegacyEcommerce.Business;
using LegacyEcommerce.Models;
using LegacyEcommerce.Web.Infrastructure;

namespace LegacyEcommerce.Web.MasterPages
{
    public partial class SiteMaster : MasterPage
    {
        private readonly ICartService _cartService;

        public SiteMaster()
        {
            _cartService = ServiceLocator.Resolve<ICartService>();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            // LEGACY PATTERN: Session is the source of truth for the cart.
            var cart = Session["Cart"] as List<CartItem>;
            lblCartCount.Text = _cartService.GetCartItemCount(cart).ToString();
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            // LEGACY PATTERN: Manual logout orchestration in the master page.
            FormsAuthentication.SignOut();
            Session.Clear();
            Response.Redirect(ResolveUrl("~/Default.aspx"));
        }
    }
}
