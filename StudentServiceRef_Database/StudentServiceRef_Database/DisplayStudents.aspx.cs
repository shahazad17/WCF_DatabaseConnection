using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace StudentServiceRef_Database
{
    public partial class DisplayStudents : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            int rollNo;
            if (int.TryParse(txtRollNo.Text, out rollNo))
            {
                var client = new ServiceReference1.StudentServiceClient();
                var students = client.GetStudentByRollNo(rollNo);

                if (students != null && students.Length > 0)
                {
                    GridView1.DataSource = students;
                    GridView1.DataBind();
                }
                else
                {
                    lblMessage.Text = "No student found with that RollNo.";
                }
            }
            else
            {
                lblMessage.Text = "Please enter a valid RollNo.";
            }
        }
    }
    }
