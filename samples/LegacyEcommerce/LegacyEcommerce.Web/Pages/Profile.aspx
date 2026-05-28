<%@ Page Title="Profile" Language="C#" MasterPageFile="~/MasterPages/Site.Master" AutoEventWireup="true" CodeBehind="Profile.aspx.cs" Inherits="LegacyEcommerce.Web.Pages.Profile" %>
<asp:Content ID="ProfileTitleContent" ContentPlaceHolderID="TitleContent" runat="server">
    Profile - Legacy E-Commerce
</asp:Content>
<asp:Content ID="ProfileMainContent" ContentPlaceHolderID="MainContent" runat="server">
    <div class="row">
        <div class="col-md-8 col-md-offset-2">
            <h1>Your Profile</h1>
            <asp:Label ID="lblErrorMessage" runat="server" CssClass="alert alert-danger" Visible="false"></asp:Label>
            <div class="panel panel-default">
                <div class="panel-body">
                    <p><strong>Username:</strong> <asp:Label ID="lblUsername" runat="server" /></p>
                    <p><strong>Email:</strong> <asp:Label ID="lblEmail" runat="server" /></p>
                    <p><strong>Full Name:</strong> <asp:Label ID="lblFullName" runat="server" /></p>
                    <p><strong>Role:</strong> <asp:Label ID="lblRole" runat="server" /></p>
                    <p><strong>Member Since:</strong> <asp:Label ID="lblMemberSince" runat="server" /></p>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
