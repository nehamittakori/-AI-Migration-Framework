using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using LegacyEcommerce.Business;
using LegacyEcommerce.Models;
using LegacyEcommerce.Web.Infrastructure;

namespace LegacyEcommerce.Web.Pages
{
    public partial class Products : Page
    {
        private readonly IProductService _productService;
        private readonly ICartService _cartService;

        public Products()
        {
            _productService = ServiceLocator.Resolve<IProductService>();
            _cartService = ServiceLocator.Resolve<ICartService>();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadCategories();
                LoadProducts();
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            // LEGACY PATTERN: ViewState used to keep UI filters in sync.
            ViewState["SearchText"] = txtSearch.Text.Trim();
            LoadProducts();
        }

        protected void ddlCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            // LEGACY PATTERN: ViewState mirrors selected values instead of a proper view model.
            ViewState["SelectedCategoryId"] = ddlCategory.SelectedValue;
            LoadProducts();
        }

        protected void gvProducts_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (string.Equals(e.CommandName, "AddToCart", StringComparison.OrdinalIgnoreCase))
            {
                var productId = Convert.ToInt32(e.CommandArgument);
                var product = _productService.GetProductById(productId);
                if (product == null)
                {
                    ScriptManager.RegisterStartupScript(this, GetType(), "productMissing", "alert('The selected product could not be found.');", true);
                    return;
                }

                // LEGACY PATTERN: Session stores the cart for every cart mutation.
                var cart = Session["Cart"] as List<CartItem>;
                cart = _cartService.AddToCart(cart, product, 1);
                Session["Cart"] = cart;
                UpdateMasterCartCount();
                ScriptManager.RegisterStartupScript(this, GetType(), "cartAdded", "alert('Product added to cart.');", true);
            }
        }

        private void LoadCategories()
        {
            var categories = _productService.GetCategories();
            ddlCategory.DataSource = categories;
            ddlCategory.DataTextField = "Name";
            ddlCategory.DataValueField = "CategoryId";
            ddlCategory.DataBind();
            ddlCategory.Items.Insert(0, new ListItem("All Categories", "0"));
        }

        private void LoadProducts()
        {
            var searchText = txtSearch.Text.Trim();
            var categoryId = Convert.ToInt32(ddlCategory.SelectedValue);
            List<Product> products;

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                products = _productService.SearchProducts(searchText);
            }
            else if (categoryId > 0)
            {
                products = _productService.GetProductsByCategory(categoryId);
            }
            else
            {
                products = _productService.GetAllProducts();
            }

            if (categoryId > 0 && !string.IsNullOrWhiteSpace(searchText))
            {
                // LEGACY PATTERN: Manual filtering in the UI layer instead of a richer query API.
                var filteredProducts = new List<Product>();
                foreach (var product in products)
                {
                    if (product.CategoryId == categoryId)
                    {
                        filteredProducts.Add(product);
                    }
                }

                products = filteredProducts;
            }

            gvProducts.DataSource = products;
            gvProducts.DataBind();
            lblResultsMessage.Text = products.Count + " product(s) found.";
        }

        private void UpdateMasterCartCount()
        {
            // LEGACY PATTERN: The content page reaches into the master page control tree.
            var cartCountLabel = Master == null ? null : Master.FindControl("lblCartCount") as Label;
            if (cartCountLabel != null)
            {
                var cart = Session["Cart"] as List<CartItem>;
                cartCountLabel.Text = _cartService.GetCartItemCount(cart).ToString();
            }
        }
    }
}
