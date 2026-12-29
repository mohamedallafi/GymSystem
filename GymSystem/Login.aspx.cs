using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;
using System.Configuration;

namespace GymSystem
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void BtnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["ConnStr"].ConnectionString);
                SqlCommand CmdLogin = new SqlCommand("select count(*) from Users where USERNAME = @USERNAME and PASSWORD = @PASS and ACTIVE = 1 ", conn);
                CmdLogin.Parameters.AddWithValue("@USERNAME", TbUsername.Text);
                CmdLogin.Parameters.AddWithValue("@PASS", TbPassword.Text);

                conn.Open();

                int cntUser = (int)CmdLogin.ExecuteScalar();

                if (cntUser > 0)
                {
                    SqlCommand CmdStaff = new SqlCommand("select USERID, FULLNAME from Users where USERNAME = @USERNAME and PASSWORD = @PASS and ACTIVE = 1 ", conn);
                    CmdStaff.Parameters.AddWithValue("@USERNAME", TbUsername.Text);
                    CmdStaff.Parameters.AddWithValue("@PASS", TbPassword.Text);

                    SqlDataReader DrStaff = CmdStaff.ExecuteReader();
                    if (DrStaff.Read())
                    {
                        Session["USERID"] = DrStaff["USERID"].ToString();
                        Session["FULLNAME"] = DrStaff["FULLNAME"].ToString();
                    }
                    DrStaff.Close();

                    conn.Close();
                    Response.Redirect("MainMenu.aspx", false);
                }
                else
                {
                    conn.Close();
                    LblMsg.Text = "Wrong Username or Password.";
                }
            }
            catch (Exception ex)
            {
                LblMsg.Text = ex.Message;
            }
        }
    }
}
