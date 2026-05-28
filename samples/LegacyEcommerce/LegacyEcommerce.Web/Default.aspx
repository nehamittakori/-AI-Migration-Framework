<%@ Page Title="Home" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="LegacyEcommerce.Web._Default" %>
<asp:Content ID="TitleContentBlock" ContentPlaceHolderID="TitleContent" runat="server">
    Home - Legacy E-Commerce
</asp:Content>
<asp:Content ID="MainContentBlock" ContentPlaceHolderID="MainContent" runat="server">
    <div class="jumbotron">
        <h1>Welcome to Legacy E-Commerce</h1>
        <p>Your classic Web Forms storefront for browsing products and managing orders.</p>
        <p><a class="btn btn-primary btn-lg" href="<%= ResolveUrl("~/Pages/Products.aspx") %>">Browse Products</a></p>
    </div>

    <div class="row">
        <div class="col-md-12">
            <h2>Featured Products</h2>
            <asp:Label ID="lblFeaturedMessage" runat="server" CssClass="text-muted" Visible="false" Text="No featured products are available right now."></asp:Label>
        </div>
    </div>

    <div class="row">
        <asp:Repeater ID="rptFeaturedProducts" runat="server">
            <ItemTemplate>
                <div class="col-sm-6 col-md-3">
                    <div class="panel panel-default">
                        <div class="panel-heading">
                            <strong><%# Eval("Name") %></strong>
                        </div>
                        <div class="panel-body">
                            <p><%# Eval("Description") %></p>
                            <p><strong><%# Eval("Price", "{0:C}") %></strong></p>
                            <p><span class="label label-info"><%# Eval("CategoryName") %></span></p>
                        </div>
                        <div class="panel-footer">
                            <a class="btn btn-default btn-sm" href='<%# ResolveUrl("~/Pages/ProductDetails.aspx?ProductId=" + Eval("ProductId")) %>'>View Details</a>
                        </div>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
</asp:Content>
