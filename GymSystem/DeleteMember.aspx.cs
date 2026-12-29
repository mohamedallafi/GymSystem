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
    public partial class DeleteMember : System.Web.UI.Page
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
            }
        }

        private void LoadMember()
        {
            SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnStr"].ConnectionString);
            SqlDataAdapter DaList = new SqlDataAdapter("Select MemberNo, Name, Surname from Members where Status = 'R' ", conn);

            DataTable dtMember = new DataTable();
            DaList.Fill(dtMember);

            GvList.DataSource = dtMember;
            GvList.DataBind();
        }

        protected void GvList_SelectedIndexChanged(object sender, EventArgs e)
        {
            LblSelectedMember.Text = GvList.SelectedDataKey["MEMBERNO"].ToString() + " "
                                   + GvList.SelectedDataKey["NAME"].ToString() + " "
                                   + GvList.SelectedDataKey["SURNAME"].ToString();
        }

        protected void BtnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnStr"].ConnectionString);
                SqlCommand CmdDelete = new SqlCommand("DELETE FROM Members WHERE MEMBERNO = @memberno", conn);
                CmdDelete.Parameters.AddWithValue("@memberno", GvList.SelectedDataKey["MEMBERNO"].ToString());

                conn.Open();
                CmdDelete.ExecuteNonQuery();
                conn.Close();

                LoadMember();
                LblMsg.Text = "Member deleted successfully.";
            }
            catch (Exception ex)
            {
                LblMsg.Text = ex.Message;
            }
        }
    }
}
