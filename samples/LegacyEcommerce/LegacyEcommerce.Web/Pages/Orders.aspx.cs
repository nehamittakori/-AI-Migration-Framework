using System;
using System.Web.UI;
using LegacyEcommerce.Business;
using LegacyEcommerce.Web.Infrastructure;

namespace LegacyEcommerce.Web.Pages
{
    public partial class Orders : Page
    {
        private readonly IOrderService _orderService;

        public Orders()
        {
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
                LoadOrders();
            }
        }

        private void LoadOrders()
        {
            var userId = Convert.ToInt32(Session["UserId"]);
            var orders = _orderService.GetOrdersByUser(userId);
            gvOrders.DataSource = orders;
            gvOrders.DataBind();

            // Empty message is handled by GridView's EmptyDataTemplate
            lblOrdersMessage.Visible = false;
        }
    }
}
