using System;
using System.Collections.Generic;
using System.Web.UI;
using LegacyEcommerce.Business;
using LegacyEcommerce.Models;
using LegacyEcommerce.Web.Infrastructure;

namespace LegacyEcommerce.Web
{
    public partial class _Default : Page
    {
        private readonly IProductService _productService;

        public _Default()
        {
            _productService = ServiceLocator.Resolve<IProductService>();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindFeaturedProducts();
            }
        }

        private void BindFeaturedProducts()
        {
            var products = _productService.GetAllProducts();
            var featuredProducts = new List<Product>();

            // LEGACY PATTERN: Manual top-N selection instead of projection in the data layer.
            foreach (var product in products)
            {
                featuredProducts.Add(product);
                if (featuredProducts.Count == 4)
                {
                    break;
                }
            }

            rptFeaturedProducts.DataSource = featuredProducts;
            rptFeaturedProducts.DataBind();
            lblFeaturedMessage.Visible = featuredProducts.Count == 0;
        }
    }
}
