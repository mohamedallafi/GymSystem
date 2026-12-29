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
    public partial class UpdatePlan : System.Web.UI.Page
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
                LoadPlan();
            }
        }

        private void LoadPlan()
        {
            SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnStr"].ConnectionString);
            SqlDataAdapter DaList = new SqlDataAdapter("Select PlanID, PlanName, Price, DurationMonths from MembershipPlans where Status = 'A' ", conn);

            DataTable dtPlan = new DataTable();
            DaList.Fill(dtPlan);

            GvList.DataSource = dtPlan;
            GvList.DataBind();
        }

        protected void GvList_SelectedIndexChanged(object sender, EventArgs e)
        {
            TbPlanName.Text = GvList.SelectedDataKey["PLANNAME"].ToString();
            TbPrice.Text = GvList.SelectedDataKey["PRICE"].ToString();
            TbDuration.Text = GvList.SelectedDataKey["DURATIONMONTHS"].ToString();
        }

        protected void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (TbPlanName.Text.Trim() == "" || TbPrice.Text.Trim() == "" || TbDuration.Text.Trim() == "")
            {
                LblMsg.Text = "Please fill in all the fields.";
                return;
            }

            try
            {
                SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnStr"].ConnectionString);

                SqlCommand CmdUpdate = new SqlCommand("UPDATE MembershipPlans SET PLANNAME = @PLANNAME, PRICE = @PRICE, DURATIONMONTHS = @DURATIONMONTHS WHERE PLANID = @PLANID", conn);

                CmdUpdate.Parameters.AddWithValue("@PLANID", int.Parse(GvList.SelectedDataKey["PLANID"].ToString()));
                CmdUpdate.Parameters.AddWithValue("@PLANNAME", TbPlanName.Text.Trim());
                CmdUpdate.Parameters.AddWithValue("@PRICE", decimal.Parse(TbPrice.Text.Trim()));
                CmdUpdate.Parameters.AddWithValue("@DURATIONMONTHS", int.Parse(TbDuration.Text.Trim()));

                conn.Open();
                CmdUpdate.ExecuteNonQuery();
                conn.Close();

                LoadPlan();
                LblMsg.Text = "Plan updated successfully.";
            }
            catch (Exception ex)
            {
                LblMsg.Text = ex.Message;
            }
        }
    }
}
