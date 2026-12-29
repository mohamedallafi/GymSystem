<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UpdatePlan.aspx.cs" Inherits="GymSystem.UpdatePlan" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Update Plan - Gym Membership System</title>
    <style type="text/css">
        .auto-style1 {
            width: 100%;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h2>Update Membership Plan</h2>
            <a href="MainMenu.aspx">Back to Main Menu</a>
            <br /><br />
            <asp:GridView ID="GvList" runat="server" AutoGenerateSelectButton="True" DataKeyNames="PLANID,PLANNAME,PRICE,DURATIONMONTHS" OnSelectedIndexChanged="GvList_SelectedIndexChanged">
            </asp:GridView>
            <br />
            <table class="auto-style1">
                <tr>
                    <td>
                        <asp:Label ID="Label1" runat="server" Text="Plan Name"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="TbPlanName" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label2" runat="server" Text="Price"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="TbPrice" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label3" runat="server" Text="Duration (Months)"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="TbDuration" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <asp:Button ID="BtnUpdate" runat="server" Text="Update Plan" OnClick="BtnUpdate_Click" />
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
