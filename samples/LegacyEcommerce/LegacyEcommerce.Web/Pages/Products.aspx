<%@ Page Title="Products" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true" CodeBehind="Products.aspx.cs" Inherits="LegacyEcommerce.Web.Pages.Products" %>
<asp:Content ID="ProductsTitleContent" ContentPlaceHolderID="TitleContent" runat="server">
    Products - Legacy E-Commerce
</asp:Content>
<asp:Content ID="ProductsMainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="row">
        <div class="col-md-12">
            <h1>Products</h1>
        </div>
    </div>
    <div class="row">
        <div class="col-md-4">
            <div class="form-group">
                <label for="ddlCategory">Category</label>
                <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlCategory_SelectedIndexChanged"></asp:DropDownList>
            </div>
        </div>
        <div class="col-md-6">
            <div class="form-group">
                <label for="txtSearch">Search</label>
                <div class="input-group">
                    <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" />
                    <span class="input-group-btn">
                        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn btn-primary" OnClick="btnSearch_Click" />
                    </span>
                </div>
            </div>
        </div>
    </div>
    <div class="row">
        <div class="col-md-12">
            <asp:Label ID="lblResultsMessage" runat="server" CssClass="text-muted"></asp:Label>
            <asp:GridView ID="gvProducts" runat="server" CssClass="table table-striped table-bordered" AutoGenerateColumns="false" OnRowCommand="gvProducts_RowCommand">
                <Columns>
                    <asp:BoundField DataField="Name" HeaderText="Name" />
                    <asp:BoundField DataField="Price" HeaderText="Price" DataFormatString="{0:C}" HtmlEncode="false" />
                    <asp:BoundField DataField="CategoryName" HeaderText="Category" />
                    <asp:TemplateField HeaderText="Actions">
                        <ItemTemplate>
                            <asp:LinkButton ID="btnAddToCart" runat="server" Text="Add to Cart" CssClass="btn btn-success btn-xs" CommandName="AddToCart" CommandArgument='<%# Eval("ProductId") %>' CausesValidation="false"></asp:LinkButton>
                            <asp:HyperLink ID="lnkViewDetails" runat="server" Text="View Details" CssClass="btn btn-default btn-xs" NavigateUrl='<%# ResolveUrl("~/Pages/ProductDetails.aspx?ProductId=" + Eval("ProductId")) %>'></asp:HyperLink>
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
                <EmptyDataTemplate>
                    <div class="alert alert-info">No products match the current filters.</div>
                </EmptyDataTemplate>
            </asp:GridView>
        </div>
    </div>
</asp:Content>
