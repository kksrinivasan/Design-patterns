using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ShakthiWindowsApp
{
    class clsConnectionPooling
    {
        public static SqlConnection ActiveConnection = new SqlConnection();
        public static string StaffNo = "";
        public static string StaffName = "";
        public static string BookCallCode = "";
        public static string VisitorId = "";

        public SqlConnection OpenConnection()
        {
            if (ActiveConnection.State == ConnectionState.Closed)
            {
                ActiveConnection.ConnectionString = CompanionConfiguration.GetRequiredConnectionString("ShakthiJothidam");
                ActiveConnection.Open();
            }

            return ActiveConnection;
        }

        public string GetStaffName()
        {
            return StaffName.ToString();

        }

        public void SetStaffName(string PassedStaffName)
        {
            StaffName = PassedStaffName;

        }

        public string GetStaffNo()
        {
            return StaffNo.ToString();

        }
        public string GetBookCallCode()
        {
            return BookCallCode.ToString();

        }
        public void SetStaffNo(string PassedStaffNo)
        {
            StaffNo = PassedStaffNo;

        }
    }
}
