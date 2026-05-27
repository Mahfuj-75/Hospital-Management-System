using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HospitalManagement
{
    public partial class dashboradForm : Form
    {
        int roleID;
        public dashboradForm(int rID)
        {
            InitializeComponent();
            roleID = rID;
        }

        private void dashboradForm_Load(object sender, EventArgs e)
        {
            if (roleID == 1)
            {

            }
            else if (roleID == 2)
            {


            }
            else if (roleID == 3)
            {

            }
            else if (roleID == 4)
            {

            }

        }
    }
}
