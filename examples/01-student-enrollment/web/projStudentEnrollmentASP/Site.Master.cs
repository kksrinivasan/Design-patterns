using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace projStudentEnrollmentASP
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Get the current page file name
            string currentPage = Request.Url.AbsolutePath.ToLower();

            // Highlight if the user is on the Home page
            if (currentPage.Contains("/studentenrollmentreport"))
            {
                StudentEnrollment.Attributes["class"] = "navbar-brand active-brand";

                StudentEnrollment.Attributes["style"] = "color: green;";

                SubjectEnrollment.Attributes["class"] = "navbar-brand";

                SubjectEnrollment.Attributes["class"] = "navbar-brand active-brand";

                FacultyEnrollment.Attributes["class"] = "navbar-brand";

                FacultyEnrollment.Attributes["class"] = "navbar-brand active-brand";

            }
            else if (currentPage.Contains("/subjectenrollmentreport"))
            {
                StudentEnrollment.Attributes["class"] = "navbar-brand active-brand";

                SubjectEnrollment.Attributes["class"] = "navbar-brand";
                
                SubjectEnrollment.Attributes["class"] = "navbar-brand active-brand";

                SubjectEnrollment.Attributes["style"] = "color: green;";

                FacultyEnrollment.Attributes["class"] = "navbar-brand";

                FacultyEnrollment.Attributes["class"] = "navbar-brand active-brand";

            }
            else if (currentPage.Contains("/facultyenrollmentreport"))
            {
                StudentEnrollment.Attributes["class"] = "navbar-brand";

                SubjectEnrollment.Attributes["class"] = "navbar-brand";

                SubjectEnrollment.Attributes["class"] = "navbar-brand active-brand";

                FacultyEnrollment.Attributes["class"] = "navbar-brand";

                FacultyEnrollment.Attributes["class"] = "navbar-brand active-brand";

                FacultyEnrollment.Attributes["style"] = "color: green;";

            }

        }
    }
}