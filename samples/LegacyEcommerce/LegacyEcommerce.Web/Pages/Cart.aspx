<%@ Page Title="Shopping Cart" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true" CodeBehind="Cart.aspx.cs" Inherits="LegacyEcommerce.Web.Pages.Cart" %>
<asp:Content ID="CartTitleContent" ContentPlaceHolderID="TitleContent" runat="server">
    Shopping Cart - Legacy E-Commerce
</asp:Content>
<asp:Content ID="CartMainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="row">
        <div class="col-md-12">
            <h1>Your Shopping Cart</h1>
            <asp:Label ID="lblCartMessage" runat="server" CssClass="alert alert-info" Visible="false"></asp:Label>
            <asp:GridView ID="gvCart" runat="server" CssClass="table table-striped table-bordered" AutoGenerateColumns="false" OnRowCommand="gvCart_RowCommand">
                <Columns>
                    <asp:BoundField DataField="ProductName" HeaderText="Product" />
                    <asp:BoundField DataField="UnitPrice" HeaderText="Unit Price" DataFormatString="{0:C}" HtmlEncode="false" />
                    <asp:TemplateField HeaderText="Quantity">
                        <ItemTemplate>
                            <asp:HiddenField ID="hfProductId" runat="server" Value='<%# Eval("ProductId") %>' />
                            <asp:TextBox ID="txtQuantity" runat="server" CssClass="form-control" Text='<%# Eval("Quantity") %>' Width="80px"></asp:TextBox>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="TotalPrice" HeaderText="Total" DataFormatString="{0:C}" HtmlEncode="false" />
                    <asp:TemplateField HeaderText="Actions">
                        <ItemTemplate>
                            <asp:LinkButton ID="btnRemove" runat="server" Text="Remove" CssClass="btn btn-danger btn-xs" CommandName="RemoveItem" CommandArgument='<%# Eval("ProductId") %>' CausesValidation="false"></asp:LinkButton>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <EmptyDataTemplate>
                    <div class="alert alert-warning">Your cart is empty.</div>
                </EmptyDataTemplate>
            </asp:GridView>
            <div class="well">
                <strong>Cart Total:</strong>
                <asp:Label ID="lblCartTotal" runat="server" Text="$0.00"></asp:Label>
            </div>
            <div class="form-group">
                <asp:Button ID="btnUpdateCart" runat="server" Text="Update Quantities" CssClass="btn btn-primary" OnClick="btnUpdateCart_Click" />
                <asp:Button ID="btnContinueShopping" runat="server" Text="Continue Shopping" CssClass="btn btn-default" OnClick="btnContinueShopping_Click" CausesValidation="false" />
                <asp:Button ID="btnCheckout" runat="server" Text="Checkout" CssClass="btn btn-success" OnClick="btnCheckout_Click" CausesValidation="false" />
            </div>
        </div>
    </div>
</asp:Content>
