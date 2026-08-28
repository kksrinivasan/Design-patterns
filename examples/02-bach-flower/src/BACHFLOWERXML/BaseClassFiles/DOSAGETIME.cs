using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BACHFLOWERXML.BaseClassFiles
{
    public class DOSAGETIME
    {
        public DOSAGETIME() { }

        public string ConsultedDate;

        public List<MedicineDosage> DosageList;
    }

    public struct MedicineDosage
    {
        public string MedicineName;

        public string DosageTimeAssigned;
    }
}
