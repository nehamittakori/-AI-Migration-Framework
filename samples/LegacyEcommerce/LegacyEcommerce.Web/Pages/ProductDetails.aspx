<%@ Page Title="Product Details" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true" CodeBehind="ProductDetails.aspx.cs" Inherits="LegacyEcommerce.Web.Pages.ProductDetails" %>
<asp:Content ID="ProductDetailsTitleContent" ContentPlaceHolderID="TitleContent" runat="server">
    Product Details - Legacy E-Commerce
</asp:Content>
<asp:Content ID="ProductDetailsMainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="row">
        <div class="col-md-8 col-md-offset-2">
            <h1>Product Details</h1>
            <asp:Label ID="lblErrorMessage" runat="server" CssClass="alert alert-danger" Visible="false"></asp:Label>
            <div class="panel panel-default">
                <div class="panel-heading">
                    <h3 class="panel-title"><asp:Label ID="lblProductName" runat="server" /></h3>
                </div>
                <div class="panel-body">
                    <p><strong>Description:</strong> <asp:Label ID="lblDescription" runat="server" /></p>
                    <p><strong>Price:</strong> <asp:Label ID="lblPrice" runat="server" /></p>
                    <p><strong>Category:</strong> <asp:Label ID="lblCategory" runat="server" /></p>
                    <p><strong>Stock:</strong> <asp:Label ID="lblStock" runat="server" /></p>
                </div>
            </div>
            <div class="form-group">
                <asp:Button ID="btnAddToCart" runat="server" Text="Add to Cart" CssClass="btn btn-success" OnClick="btnAddToCart_Click" />
                <a class="btn btn-default" href="<%= ResolveUrl("~/Pages/Products.aspx") %>">Back to Products</a>
            </div>
        </div>
    </div>
</asp:Content>
