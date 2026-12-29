<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MainMenu.aspx.cs" Inherits="GymSystem.MainMenu" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Main Menu - Gym Membership System</title>
    <style type="text/css">
        .auto-style1 {
            width: 100%;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h2>Main Menu - Gym Membership System</h2>
            <asp:Label ID="LblWelcome" runat="server"></asp:Label>
            <br /><br />
            <table class="auto-style1">
                <tr>
                    <td>
                        <asp:HyperLink ID="HlAddMember" runat="server" NavigateUrl="~/AddMember.aspx">Add Member</asp:HyperLink>
                    </td>
                    <td>
                        <asp:HyperLink ID="HlUpdateMember" runat="server" NavigateUrl="~/UpdateMember.aspx">Update Member</asp:HyperLink>
                    </td>
                    <td>
                        <asp:HyperLink ID="HlDeleteMember" runat="server" NavigateUrl="~/DeleteMember.aspx">Delete Member</asp:HyperLink>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:HyperLink ID="HlAddPlan" runat="server" NavigateUrl="~/AddPlan.aspx">Add Plan</asp:HyperLink>
                    </td>
                    <td>
                        <asp:HyperLink ID="HlUpdatePlan" runat="server" NavigateUrl="~/UpdatePlan.aspx">Update Plan</asp:HyperLink>
                    </td>
                    <td>
                        <asp:HyperLink ID="HlDeletePlan" runat="server" NavigateUrl="~/DeletePlan.aspx">Delete Plan</asp:HyperLink>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:HyperLink ID="HlAssignMembership" runat="server" NavigateUrl="~/AssignMembership.aspx">Assign Membership</asp:HyperLink>
                    </td>
                    <td>
                        <asp:HyperLink ID="HlViewMemberships" runat="server" NavigateUrl="~/ViewMemberships.aspx">View Memberships</asp:HyperLink>
                    </td>
                    <td>
                        <asp:HyperLink ID="HlRecordPayment" runat="server" NavigateUrl="~/RecordPayment.aspx">Record Payment</asp:HyperLink>
                    </td>
                </tr>
                <tr>
                    <td colspan="3">
                        <asp:GridView ID="GvList" runat="server">
                        </asp:GridView>
                    </td>
                </tr>
                <tr>
                    <td colspan="3">
                        <asp:Button ID="LbtnLogout" runat="server" Text="Logout" OnClick="LbtnLogout_Click" />
                    </td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
