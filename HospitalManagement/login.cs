using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HospitalManagement
{
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }

        private void login_Load(object sender, EventArgs e)
        {
            GraphicsPath path = new GraphicsPath();

            int radius = 30;

            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(loginpanel.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(loginpanel.Width - radius, loginpanel.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, loginpanel.Height - radius, radius, radius, 90, 90);

            path.CloseAllFigures();

            loginpanel.Region = new Region(path);
        }

        private void txtpassbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            string connectionString =  "Data Source=Mahfuj⠼⠛⠑\\SQLEXPRESS;Initial Catalog=SmartHospitalDB;Integrated Security=True;";

            SqlConnection con = new SqlConnection(connectionString);

            try
            {
                con.Open();
                string query = "SELECT RoleID From Admins WHERE Username=@username AND PasswordHash=@password";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@username", txtusrname.Text);
                cmd.Parameters.AddWithValue("@password", txtpassbox.Text);

                object result = cmd.ExecuteScalar();

                if (result !=null)
                {
                    int roleID = Convert.ToInt32(result);
                    MessageBox.Show("Login Successfully");
                    dashboradForm Dash=new dashboradForm(roleID);

                    Dash.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid username or password");
                }
                con.Close();

            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


        }
    }
}
