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
    public partial class AddPlan : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["USERID"] == null)
            {
                Response.Redirect("Login.aspx", false);
                return;
            }

            LoadPlan();
        }

        protected void BtnAdd_Click(object sender, EventArgs e)
        {
            if (TbPlanName.Text.Trim() == "" || TbPrice.Text.Trim() == "" || TbDuration.Text.Trim() == "")
            {
                LblMsg.Text = "Please fill in all the fields.";
                return;
            }

            try
            {
                SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnStr"].ConnectionString);

                SqlCommand CmdInsert = new SqlCommand("INSERT INTO MembershipPlans (PLANNAME, PRICE, DURATIONMONTHS, STATUS) VALUES(@PLANNAME, @PRICE, @DURATIONMONTHS, @STATUS)", conn);

                CmdInsert.Parameters.AddWithValue("@PLANNAME", TbPlanName.Text.Trim());
                CmdInsert.Parameters.AddWithValue("@PRICE", decimal.Parse(TbPrice.Text.Trim()));
                CmdInsert.Parameters.AddWithValue("@DURATIONMONTHS", int.Parse(TbDuration.Text.Trim()));
                CmdInsert.Parameters.AddWithValue("@STATUS", "A");

                conn.Open();
                CmdInsert.ExecuteNonQuery();
                conn.Close();

                LoadPlan();
                LblMsg.Text = "Plan added successfully.";
            }
            catch (Exception ex)
            {
                LblMsg.Text = ex.Message;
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
    }
}
