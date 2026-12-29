using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GymSystem
{
    public partial class RecordPayment : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["USERID"] == null)
            {
                Response.Redirect("Login.aspx", false);
                return;
            }

            if (!IsPostBack)
            {
                LoadMembership();
            }
        }

        private void LoadMembership()
        {
            SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnStr"].ConnectionString);
            SqlDataAdapter DaList = new SqlDataAdapter("Select m.MembershipID, mem.Name + ' ' + mem.Surname + ' - ' + p.PlanName as MembershipDesc from MemberMemberships m inner join Members mem on m.MemberNo = mem.MemberNo inner join MembershipPlans p on m.PlanID = p.PlanID where m.Status = 'A' ", conn);

            DataTable dtMemship = new DataTable();
            DaList.Fill(dtMemship);

            DdlMembership.DataSource = dtMemship;
            DdlMembership.DataTextField = "MembershipDesc";
            DdlMembership.DataValueField = "MembershipID";
            DdlMembership.DataBind();
        }

        protected void BtnRecord_Click(object sender, EventArgs e)
        {
            if (DdlMembership.SelectedValue == "" || TbAmount.Text.Trim() == "")
            {
                LblMsg.Text = "Please fill in all the fields.";
                return;
            }

            try
            {
                SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnStr"].ConnectionString);

                SqlCommand CmdInsert = new SqlCommand("INSERT INTO Payments (MEMBERSHIPID, AMOUNT, PAYMENTDATE, STATUS) VALUES(@MEMBERSHIPID, @AMOUNT, @PAYMENTDATE, @STATUS)", conn);

                CmdInsert.Parameters.AddWithValue("@MEMBERSHIPID", int.Parse(DdlMembership.SelectedValue));
                CmdInsert.Parameters.AddWithValue("@AMOUNT", decimal.Parse(TbAmount.Text.Trim()));
                CmdInsert.Parameters.AddWithValue("@PAYMENTDATE", DateTime.Now);
                CmdInsert.Parameters.AddWithValue("@STATUS", "P");

                conn.Open();
                CmdInsert.ExecuteNonQuery();
                conn.Close();

                LblMsg.Text = "Payment recorded successfully.";
            }
            catch (Exception ex)
            {
                LblMsg.Text = ex.Message;
            }
        }
    }
}
