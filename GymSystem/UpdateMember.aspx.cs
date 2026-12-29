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
    public partial class UpdateMember : System.Web.UI.Page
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
            SqlDataAdapter DaList = new SqlDataAdapter("Select MemberNo, Name, Surname, Phone, Email from Members where Status = 'R' ", conn);

            DataTable dtMember = new DataTable();
            DaList.Fill(dtMember);

            GvList.DataSource = dtMember;
            GvList.DataBind();
        }

        protected void GvList_SelectedIndexChanged(object sender, EventArgs e)
        {
            TbMemberNo.Text = GvList.SelectedDataKey["MEMBERNO"].ToString();
            TbName.Text = GvList.SelectedDataKey["NAME"].ToString();
            TbSurname.Text = GvList.SelectedDataKey["SURNAME"].ToString();
            TbPhone.Text = GvList.SelectedDataKey["PHONE"].ToString();
            TbEmail.Text = GvList.SelectedDataKey["EMAIL"].ToString();
        }

        protected void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (TbMemberNo.Text.Trim() == "" || TbName.Text.Trim() == "" || TbSurname.Text.Trim() == "")
            {
                LblMsg.Text = "Please fill in all the required fields.";
                return;
            }

            try
            {
                SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnStr"].ConnectionString);

                SqlCommand CmdUpdate = new SqlCommand("UPDATE Members SET NAME = @NAME, SURNAME = @SURNAME, PHONE = @PHONE, EMAIL = @EMAIL WHERE MEMBERNO = @MEMBERNO", conn);

                CmdUpdate.Parameters.AddWithValue("@MEMBERNO", TbMemberNo.Text.Trim());
                CmdUpdate.Parameters.AddWithValue("@NAME", TbName.Text.Trim());
                CmdUpdate.Parameters.AddWithValue("@SURNAME", TbSurname.Text.Trim());
                CmdUpdate.Parameters.AddWithValue("@PHONE", TbPhone.Text.Trim());
                CmdUpdate.Parameters.AddWithValue("@EMAIL", TbEmail.Text.Trim());

                conn.Open();
                CmdUpdate.ExecuteNonQuery();
                conn.Close();

                LoadMember();
                LblMsg.Text = "Member updated successfully.";
            }
            catch (Exception ex)
            {
                LblMsg.Text = ex.Message;
            }
        }
    }
}
