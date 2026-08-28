using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BACHFLOWERXML.BaseClassFiles
{
    public class FileReader
    {
        public string ReadConnectionString()
        {

            return CompanionConfiguration.GetRequiredConnectionString("BachFlower");
        }
    }

}



    

