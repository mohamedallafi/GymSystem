<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ViewMemberships.aspx.cs" Inherits="GymSystem.ViewMemberships" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>View Memberships - Gym Membership System</title>
    <style type="text/css">
        .auto-style1 {
            width: 100%;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h2>View Memberships</h2>
            <a href="MainMenu.aspx">Back to Main Menu</a>
            <br /><br />
            <asp:GridView ID="GvList" runat="server">
            </asp:GridView>
        </div>
    </form>
</body>
</html>
