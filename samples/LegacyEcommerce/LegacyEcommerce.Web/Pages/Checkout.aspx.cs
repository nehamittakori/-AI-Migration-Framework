using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Web.UI;
using System.Web.UI.WebControls;
using LegacyEcommerce.Business;
using LegacyEcommerce.Models;
using LegacyEcommerce.Web.Infrastructure;

namespace LegacyEcommerce.Web.Pages
{
    public partial class Checkout : Page
    {
        private readonly ICartService _cartService;
        private readonly IOrderService _orderService;

        public Checkout()
        {
            _cartService = ServiceLocator.Resolve<ICartService>();
            _orderService = ServiceLocator.Resolve<IOrderService>();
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
                LoadCheckout();
            }
        }

        protected void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            // LEGACY PATTERN: Session is the source of truth for checkout state.
            var cart = Session["Cart"] as List<CartItem>;
            if (cart == null || cart.Count == 0)
            {
                ShowError("Your cart is empty.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtShippingAddress.Text))
            {
                ShowError("A shipping address is required.");
                return;
            }

            try
            {
                var userId = Convert.ToInt32(Session["UserId"]);
                var orderId = _orderService.CreateOrder(userId, cart, txtShippingAddress.Text.Trim());

                // LEGACY PATTERN: Session is cleared directly after order placement.
                Session["Cart"] = null;
                UpdateMasterCartCount();
                Response.Redirect(ResolveUrl("~/Pages/Orders.aspx?orderId=") + orderId);
            }
            catch (Exception exception)
            {
                Debug.WriteLine("Checkout failed: " + exception);
                ShowError("An unexpected error occurred while placing the order.");
            }
        }

        private void LoadCheckout()
        {
            var cart = Session["Cart"] as List<CartItem>;
            if (cart == null || cart.Count == 0)
            {
                ShowError("Your cart is empty.");
                gvOrderSummary.Visible = false;
                btnPlaceOrder.Enabled = false;
                return;
            }

            gvOrderSummary.DataSource = cart;
            gvOrderSummary.DataBind();
            lblOrderTotal.Text = _cartService.GetCartTotal(cart).ToString("C");
            lblErrorMessage.Visible = false;
        }

        private void ShowError(string message)
        {
            lblErrorMessage.Text = message;
            lblErrorMessage.Visible = true;
        }

        private void UpdateMasterCartCount()
        {
            // LEGACY PATTERN: Master.FindControl updates a master page label.
            var cartCountLabel = Master == null ? null : Master.FindControl("lblCartCount") as Label;
            if (cartCountLabel != null)
            {
                var cart = Session["Cart"] as List<CartItem>;
                cartCountLabel.Text = _cartService.GetCartItemCount(cart).ToString();
            }
        }
    }
}
