using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using LegacyEcommerce.Business;
using LegacyEcommerce.Models;
using LegacyEcommerce.Web.Infrastructure;

namespace LegacyEcommerce.Web.Pages
{
    public partial class ProductDetails : Page
    {
        private readonly IProductService _productService;
        private readonly ICartService _cartService;

        public ProductDetails()
        {
            _productService = ServiceLocator.Resolve<IProductService>();
            _cartService = ServiceLocator.Resolve<ICartService>();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadProduct();
            }
        }

        protected void btnAddToCart_Click(object sender, EventArgs e)
        {
            var productId = Convert.ToInt32(ViewState["ProductId"]);
            var product = _productService.GetProductById(productId);
            if (product == null)
            {
                ShowError("Unable to add this product to the cart.");
                return;
            }

            // LEGACY PATTERN: Session is used directly for cart persistence.
            var cart = Session["Cart"] as List<CartItem>;
            cart = _cartService.AddToCart(cart, product, 1);
            Session["Cart"] = cart;
            UpdateMasterCartCount();
            ScriptManager.RegisterStartupScript(this, GetType(), "detailsCartAdded", "alert('Product added to cart.');", true);
        }

        private void LoadProduct()
        {
            // LEGACY PATTERN: Query string parsing in the page layer.
            var productIdText = Request.QueryString["ProductId"];
            if (string.IsNullOrWhiteSpace(productIdText))
            {
                ShowError("A product id is required.");
                return;
            }

            var productId = Convert.ToInt32(productIdText);
            ViewState["ProductId"] = productId;
            var product = _productService.GetProductById(productId);
            if (product == null)
            {
                ShowError("The requested product could not be found.");
                return;
            }

            lblProductName.Text = product.Name;
            lblDescription.Text = product.Description;
            lblPrice.Text = product.Price.ToString("C");
            lblCategory.Text = product.CategoryName;
            lblStock.Text = product.StockQuantity.ToString();
            lblErrorMessage.Visible = false;
            btnAddToCart.Enabled = product.StockQuantity > 0;
        }

        private void ShowError(string message)
        {
            lblErrorMessage.Text = message;
            lblErrorMessage.Visible = true;
            btnAddToCart.Enabled = false;
        }

        private void UpdateMasterCartCount()
        {
            // LEGACY PATTERN: Master page label lookup from a content page.
            var cartCountLabel = Master == null ? null : Master.FindControl("lblCartCount") as Label;
            if (cartCountLabel != null)
            {
                var cart = Session["Cart"] as List<CartItem>;
                cartCountLabel.Text = _cartService.GetCartItemCount(cart).ToString();
            }
        }
    }
}
