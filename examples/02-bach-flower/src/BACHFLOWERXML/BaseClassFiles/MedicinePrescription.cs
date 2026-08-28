using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BACHFLOWERXML.BaseClassFiles
{
    public class MedicinePrescription
    {
        public string MedicineNamePublic { get; set; }
        public string DosageTimePublic{ get; set; }
        public DateTime ConsultedDatePublic { get; set; }
        
        public int _instanceCount { get; set; }
        public MedicinePrescription(string MedicineName, string DosageTime, DateTime ConsultedDate)
        {
            MedicineNamePublic = MedicineName;

            DosageTimePublic = DosageTime;

            ConsultedDatePublic = ConsultedDate;

            _instanceCount++;
        }

        public int GetInstanceCount()
        {
            return _instanceCount;
        }
    }

}

