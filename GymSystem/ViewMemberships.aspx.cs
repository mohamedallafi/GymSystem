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
    public partial class ViewMemberships : System.Web.UI.Page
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
            SqlDataAdapter DaList = new SqlDataAdapter("Select m.MembershipID, mem.Name + ' ' + mem.Surname as MemberName, p.PlanName, m.StartDate, m.EndDate, m.Status from MemberMemberships m inner join Members mem on m.MemberNo = mem.MemberNo inner join MembershipPlans p on m.PlanID = p.PlanID ", conn);

            DataTable dtMemship = new DataTable();
            DaList.Fill(dtMemship);

            GvList.DataSource = dtMemship;
            GvList.DataBind();
        }
    }
}
