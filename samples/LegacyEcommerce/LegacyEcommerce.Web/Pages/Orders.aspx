<%@ Page Title="Orders" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true" CodeBehind="Orders.aspx.cs" Inherits="LegacyEcommerce.Web.Pages.Orders" %>
<asp:Content ID="OrdersTitleContent" ContentPlaceHolderID="TitleContent" runat="server">
    Orders - Legacy E-Commerce
</asp:Content>
<asp:Content ID="OrdersMainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="row">
        <div class="col-md-12">
            <h1>Your Orders</h1>
            <asp:Label ID="lblOrdersMessage" runat="server" CssClass="alert alert-info" Visible="false"></asp:Label>
            <asp:GridView ID="gvOrders" runat="server" CssClass="table table-striped table-bordered" AutoGenerateColumns="false">
                <Columns>
                    <asp:BoundField DataField="OrderId" HeaderText="Order ID" />
                    <asp:BoundField DataField="OrderDate" HeaderText="Date" DataFormatString="{0:g}" HtmlEncode="false" />
                    <asp:BoundField DataField="TotalAmount" HeaderText="Total" DataFormatString="{0:C}" HtmlEncode="false" />
                    <asp:BoundField DataField="Status" HeaderText="Status" />
                    <asp:BoundField DataField="ItemCount" HeaderText="Item Count" />
                </Columns>
                <EmptyDataTemplate>
                    <div class="alert alert-warning">You have not placed any orders yet.</div>
                </EmptyDataTemplate>
            </asp:GridView>
        </div>
    </div>
</asp:Content>
