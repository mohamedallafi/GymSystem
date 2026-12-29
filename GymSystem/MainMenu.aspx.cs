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
    public partial class MainMenu : System.Web.UI.Page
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
                LblWelcome.Text = "Welcome, " + Session["FULLNAME"].ToString();
                LoadMembers();
            }
        }

        private void LoadMembers()
        {
            SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnStr"].ConnectionString);
            SqlDataAdapter DaList = new SqlDataAdapter("Select MemberNo, Name, Surname, Phone, Email from Members where Status = 'R' ", conn);

            DataTable dtMember = new DataTable();
            DaList.Fill(dtMember);

            GvList.DataSource = dtMember;
            GvList.DataBind();
        }

        protected void LbtnLogout_Click(object sender, EventArgs e)
        {
            Session.Abandon();
            Response.Redirect("Login.aspx", false);
        }
    }
}
