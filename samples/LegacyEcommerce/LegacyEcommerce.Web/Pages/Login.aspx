<%@ Page Title="Login" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="LegacyEcommerce.Web.Pages.Login" %>
<asp:Content ID="LoginTitleContent" ContentPlaceHolderID="TitleContent" runat="server">
    Login - Legacy E-Commerce
</asp:Content>
<asp:Content ID="LoginMainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="row">
        <div class="col-md-6 col-md-offset-3">
            <h1>Login</h1>
            <asp:Label ID="lblMessage" runat="server" CssClass="alert alert-success" Visible="false"></asp:Label>
            <asp:Label ID="lblErrorMessage" runat="server" CssClass="alert alert-danger" Visible="false"></asp:Label>
            <div class="form-group">
                <label for="txtUsername">Username</label>
                <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control"></asp:TextBox>
            </div>
            <div class="form-group">
                <label for="txtPassword">Password</label>
                <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
            </div>
            <div class="checkbox">
                <label>
                    <asp:CheckBox ID="chkRememberMe" runat="server" /> Remember me
                </label>
            </div>
            <div class="form-group">
                <asp:Button ID="btnLogin" runat="server" Text="Login" CssClass="btn btn-primary" OnClick="btnLogin_Click" />
                <a class="btn btn-link" href="<%= ResolveUrl("~/Pages/Register.aspx") %>">Register</a>
            </div>
        </div>
    </div>
</asp:Content>
