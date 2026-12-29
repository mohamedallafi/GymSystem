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
    public partial class AssignMembership : System.Web.UI.Page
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
                LoadMember();
                LoadPlan();
            }
        }

        private void LoadMember()
        {
            SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnStr"].ConnectionString);
            SqlDataAdapter DaList = new SqlDataAdapter("Select MemberNo, Name, Surname from Members where Status = 'R' ", conn);

            DataTable dtMember = new DataTable();
            DaList.Fill(dtMember);

            DdlMember.DataSource = dtMember;
            DdlMember.DataTextField = "Name";
            DdlMember.DataValueField = "MemberNo";
            DdlMember.DataBind();
        }

        private void LoadPlan()
        {
            SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnStr"].ConnectionString);
            SqlDataAdapter DaList = new SqlDataAdapter("Select PlanID, PlanName from MembershipPlans where Status = 'A' ", conn);

            DataTable dtPlan = new DataTable();
            DaList.Fill(dtPlan);

            DdlPlan.DataSource = dtPlan;
            DdlPlan.DataTextField = "PlanName";
            DdlPlan.DataValueField = "PlanID";
            DdlPlan.DataBind();
        }

        protected void BtnAssign_Click(object sender, EventArgs e)
        {
            if (DdlMember.SelectedValue == "" || DdlPlan.SelectedValue == "" || TbStartDate.Text.Trim() == "" || TbEndDate.Text.Trim() == "")
            {
                LblMsg.Text = "Please fill in all the fields.";
                return;
            }

            try
            {
                SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnStr"].ConnectionString);

                SqlCommand CmdInsert = new SqlCommand("INSERT INTO MemberMemberships (MEMBERNO, PLANID, STARTDATE, ENDDATE, STATUS) VALUES(@MEMBERNO, @PLANID, @STARTDATE, @ENDDATE, @STATUS)", conn);

                CmdInsert.Parameters.AddWithValue("@MEMBERNO", DdlMember.SelectedValue);
                CmdInsert.Parameters.AddWithValue("@PLANID", int.Parse(DdlPlan.SelectedValue));
                CmdInsert.Parameters.AddWithValue("@STARTDATE", DateTime.Parse(TbStartDate.Text.Trim()));
                CmdInsert.Parameters.AddWithValue("@ENDDATE", DateTime.Parse(TbEndDate.Text.Trim()));
                CmdInsert.Parameters.AddWithValue("@STATUS", "A");

                conn.Open();
                CmdInsert.ExecuteNonQuery();
                conn.Close();

                LblMsg.Text = "Membership assigned successfully.";
            }
            catch (Exception ex)
            {
                LblMsg.Text = ex.Message;
            }
        }
    }
}
