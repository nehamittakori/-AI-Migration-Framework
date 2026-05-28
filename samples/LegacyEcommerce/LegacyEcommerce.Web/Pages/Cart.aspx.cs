using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using LegacyEcommerce.Business;
using LegacyEcommerce.Models;
using LegacyEcommerce.Web.Infrastructure;

namespace LegacyEcommerce.Web.Pages
{
    public partial class Cart : Page
    {
        private readonly ICartService _cartService;

        public Cart()
        {
            _cartService = ServiceLocator.Resolve<ICartService>();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCart();
            }
        }

        protected void btnUpdateCart_Click(object sender, EventArgs e)
        {
            // LEGACY PATTERN: Session-backed cart is updated directly from GridView rows.
            var cart = Session["Cart"] as List<CartItem> ?? new List<CartItem>();

            foreach (GridViewRow row in gvCart.Rows)
            {
                var productIdField = row.FindControl("hfProductId") as HiddenField;
                var quantityTextBox = row.FindControl("txtQuantity") as TextBox;
                if (productIdField != null && quantityTextBox != null)
                {
                    var productId = Convert.ToInt32(productIdField.Value);
                    var quantity = Convert.ToInt32(quantityTextBox.Text);
                    cart = _cartService.UpdateQuantity(cart, productId, quantity);
                }
            }

            Session["Cart"] = cart;
            LoadCart();
            UpdateMasterCartCount();
            ScriptManager.RegisterStartupScript(this, GetType(), "cartUpdated", "alert('Cart quantities updated.');", true);
        }

        protected void gvCart_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (string.Equals(e.CommandName, "RemoveItem", StringComparison.OrdinalIgnoreCase))
            {
                var productId = Convert.ToInt32(e.CommandArgument);
                var cart = Session["Cart"] as List<CartItem>;
                cart = _cartService.RemoveFromCart(cart, productId);
                Session["Cart"] = cart;
                LoadCart();
                UpdateMasterCartCount();
            }
        }

        protected void btnContinueShopping_Click(object sender, EventArgs e)
        {
            // LEGACY PATTERN: Response.Redirect controls page navigation.
            Response.Redirect(ResolveUrl("~/Pages/Products.aspx"));
        }

        protected void btnCheckout_Click(object sender, EventArgs e)
        {
            var cart = Session["Cart"] as List<CartItem>;
            if (cart == null || cart.Count == 0)
            {
                lblCartMessage.Text = "Your cart is empty.";
                lblCartMessage.CssClass = "alert alert-warning";
                lblCartMessage.Visible = true;
                return;
            }

            if (Session["UserId"] == null)
            {
                // LEGACY PATTERN: Session-based auth check in the page layer.
                Response.Redirect(ResolveUrl("~/Pages/Login.aspx?ReturnUrl=") + Server.UrlEncode(ResolveUrl("~/Pages/Checkout.aspx")));
                return;
            }

            Response.Redirect(ResolveUrl("~/Pages/Checkout.aspx"));
        }

        private void LoadCart()
        {
            var cart = Session["Cart"] as List<CartItem> ?? new List<CartItem>();
            gvCart.DataSource = cart;
            gvCart.DataBind();
            lblCartTotal.Text = _cartService.GetCartTotal(cart).ToString("C");
            // Empty message is handled by GridView's EmptyDataTemplate
            lblCartMessage.Visible = false;
        }

        private void UpdateMasterCartCount()
        {
            // LEGACY PATTERN: Master.FindControl used for cross-control updates.
            var cartCountLabel = Master == null ? null : Master.FindControl("lblCartCount") as Label;
            if (cartCountLabel != null)
            {
                var cart = Session["Cart"] as List<CartItem>;
                cartCountLabel.Text = _cartService.GetCartItemCount(cart).ToString();
            }
        }
    }
}
