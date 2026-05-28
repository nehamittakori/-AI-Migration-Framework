<%@ Page Title="Checkout" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true" CodeBehind="Checkout.aspx.cs" Inherits="LegacyEcommerce.Web.Pages.Checkout" %>
<asp:Content ID="CheckoutTitleContent" ContentPlaceHolderID="TitleContent" runat="server">
    Checkout - Legacy E-Commerce
</asp:Content>
<asp:Content ID="CheckoutMainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="row">
        <div class="col-md-8">
            <h1>Checkout</h1>
            <asp:Label ID="lblErrorMessage" runat="server" CssClass="alert alert-danger" Visible="false"></asp:Label>
            <asp:GridView ID="gvOrderSummary" runat="server" CssClass="table table-striped table-bordered" AutoGenerateColumns="false">
                <Columns>
                    <asp:BoundField DataField="ProductName" HeaderText="Product" />
                    <asp:BoundField DataField="UnitPrice" HeaderText="Unit Price" DataFormatString="{0:C}" HtmlEncode="false" />
                    <asp:BoundField DataField="Quantity" HeaderText="Quantity" />
                    <asp:BoundField DataField="TotalPrice" HeaderText="Line Total" DataFormatString="{0:C}" HtmlEncode="false" />
                </Columns>
            </asp:GridView>
            <div class="well">
                <strong>Order Total:</strong>
                <asp:Label ID="lblOrderTotal" runat="server" Text="$0.00"></asp:Label>
            </div>
            <div class="form-group">
                <label for="txtShippingAddress">Shipping Address</label>
                <asp:TextBox ID="txtShippingAddress" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4"></asp:TextBox>
            </div>
            <asp:Button ID="btnPlaceOrder" runat="server" Text="Place Order" CssClass="btn btn-success" OnClick="btnPlaceOrder_Click" />
        </div>
    </div>
</asp:Content>
