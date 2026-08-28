using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Optimization;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace projASPWebRailways
{
    public partial class SiteMaster : MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Get the current page file name
            string currentPage = Request.Url.AbsolutePath.ToLower();

            // Highlight if the user is on the Home page
            if (currentPage.Contains("/default"))
            {
                TrainPlying.Attributes["class"] = "navbar-brand active-brand";

                TrainPlying.Attributes["style"] = "color: green;";

                TrainBooking.Attributes["class"] = "navbar-brand";

                TrainSchedule.Attributes["class"] = "navbar-brand";

                TrainStation.Attributes["class"] = "navbar-brand";

                TrainSeat.Attributes["class"] = "navbar-brand";

                TrainPassenger.Attributes["class"] = "navbar-brand";
            }
            else if (currentPage.Contains("/trainbookingreport"))
            {
                TrainPlying.Attributes["class"] = "navbar-brand";

                TrainBooking.Attributes["class"] = "navbar-brand active-brand";

                TrainBooking.Attributes["style"] = "color: green;";

                TrainSchedule.Attributes["class"] = "navbar-brand";

                TrainStation.Attributes["class"] = "navbar-brand";

                TrainSeat.Attributes["class"] = "navbar-brand";

                TrainPassenger.Attributes["class"] = "navbar-brand";
            }
            else if (currentPage.Contains("/trainschedulereport"))
            {
                TrainPlying.Attributes["class"] = "navbar-brand";

                TrainBooking.Attributes["class"] = "navbar-brand";

                TrainSchedule.Attributes["style"] = "color: green;";

                TrainSchedule.Attributes["class"] = "navbar-brand active-brand";

                TrainStation.Attributes["class"] = "navbar-brand";

                TrainSeat.Attributes["class"] = "navbar-brand";

                TrainPassenger.Attributes["class"] = "navbar-brand";
            }
            else if (currentPage.Contains("/trainstationreport"))
            {
                TrainPlying.Attributes["class"] = "navbar-brand";

                TrainBooking.Attributes["class"] = "navbar-brand";

                TrainStation.Attributes["class"] = "navbar-brand";

                TrainStation.Attributes["style"] = "color: green;";

                TrainSchedule.Attributes["class"] = "navbar-brand";

                TrainSeat.Attributes["class"] = "navbar-brand";

                TrainPassenger.Attributes["class"] = "navbar-brand";
            }
            else if (currentPage.Contains("/trainseatreport"))
            {
                TrainPlying.Attributes["class"] = "navbar-brand";

                TrainBooking.Attributes["class"] = "navbar-brand";

                TrainStation.Attributes["class"] = "navbar-brand";

                TrainSeat.Attributes["style"] = "color: green;";

                TrainSchedule.Attributes["class"] = "navbar-brand";

                TrainSeat.Attributes["class"] = "navbar-brand active-brand";

                TrainPassenger.Attributes["class"] = "navbar-brand";
            }
            else if (currentPage.Contains("/trainpassengerreport"))
            {
                TrainPlying.Attributes["class"] = "navbar-brand";

                TrainBooking.Attributes["class"] = "navbar-brand";

                TrainStation.Attributes["class"] = "navbar-brand";

                TrainPassenger.Attributes["style"] = "color: green;";

                TrainSchedule.Attributes["class"] = "navbar-brand";

                TrainSeat.Attributes["class"] = "navbar-brand";

                TrainPassenger.Attributes["class"] = "navbar-brand active-brand";
            }
        }

    }
}