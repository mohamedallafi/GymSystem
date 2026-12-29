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
    public partial class AddMember : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["USERID"] == null)
            {
                Response.Redirect("Login.aspx", false);
                return;
            }

            LoadMember();
        }

        protected void BtnAdd_Click(object sender, EventArgs e)
        {
            if (TbMemberNo.Text.Trim() == "" || TbName.Text.Trim() == "" || TbSurname.Text.Trim() == "")
            {
                LblMsg.Text = "Please fill in all the required fields.";
                return;
            }

            try
            {
                SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnStr"].ConnectionString);

                SqlCommand CmdInsert = new SqlCommand("INSERT INTO Members (MEMBERNO, NAME, SURNAME, PHONE, EMAIL, STATUS) VALUES(@MEMBERNO, @NAME, @SURNAME, @PHONE, @EMAIL, @STATUS)", conn);

                CmdInsert.Parameters.AddWithValue("@MEMBERNO", TbMemberNo.Text.Trim());
                CmdInsert.Parameters.AddWithValue("@NAME", TbName.Text.Trim());
                CmdInsert.Parameters.AddWithValue("@SURNAME", TbSurname.Text.Trim());
                CmdInsert.Parameters.AddWithValue("@PHONE", TbPhone.Text.Trim());
                CmdInsert.Parameters.AddWithValue("@EMAIL", TbEmail.Text.Trim());
                CmdInsert.Parameters.AddWithValue("@STATUS", "R");

                conn.Open();
                CmdInsert.ExecuteNonQuery();
                conn.Close();

                LoadMember();
                LblMsg.Text = "Member added successfully.";
            }
            catch (Exception ex)
            {
                LblMsg.Text = ex.Message;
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
    }
}
