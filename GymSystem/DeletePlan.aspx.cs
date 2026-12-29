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
    public partial class DeletePlan : System.Web.UI.Page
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
            SqlDataAdapter DaList = new SqlDataAdapter("Select PlanID, PlanName from MembershipPlans where Status = 'A' ", conn);

            DataTable dtPlan = new DataTable();
            DaList.Fill(dtPlan);

            GvList.DataSource = dtPlan;
            GvList.DataBind();
        }

        protected void GvList_SelectedIndexChanged(object sender, EventArgs e)
        {
            LblSelectedPlan.Text = GvList.SelectedDataKey["PLANID"].ToString() + " - " + GvList.SelectedDataKey["PLANNAME"].ToString();
        }

        protected void BtnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnStr"].ConnectionString);
                SqlCommand CmdDelete = new SqlCommand("DELETE FROM MembershipPlans WHERE PLANID = @planid", conn);
                CmdDelete.Parameters.AddWithValue("@planid", GvList.SelectedDataKey["PLANID"].ToString());

                conn.Open();
                CmdDelete.ExecuteNonQuery();
                conn.Close();

                LoadPlan();
                LblMsg.Text = "Plan deleted successfully.";
            }
            catch (Exception ex)
            {
                LblMsg.Text = ex.Message;
            }
        }
    }
}
