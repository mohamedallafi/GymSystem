<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="DeletePlan.aspx.cs" Inherits="GymSystem.DeletePlan" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Delete Plan - Gym Membership System</title>
    <style type="text/css">
        .auto-style1 {
            width: 100%;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h2>Delete Membership Plan</h2>
            <a href="MainMenu.aspx">Back to Main Menu</a>
            <br /><br />
            <asp:GridView ID="GvList" runat="server" AutoGenerateSelectButton="True" DataKeyNames="PLANID,PLANNAME" OnSelectedIndexChanged="GvList_SelectedIndexChanged">
            </asp:GridView>
            <br />
            <table class="auto-style1">
                <tr>
                    <td>
                        <asp:Label ID="Label1" runat="server" Text="Selected Plan"></asp:Label>
                    </td>
                    <td>
                        <asp:Label ID="LblSelectedPlan" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <asp:Button ID="BtnDelete" runat="server" Text="Delete Plan" OnClick="BtnDelete_Click" />
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <asp:Label ID="LblMsg" runat="server"></asp:Label>
                    </td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
