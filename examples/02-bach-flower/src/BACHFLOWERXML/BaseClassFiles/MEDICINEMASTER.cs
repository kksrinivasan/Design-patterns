using BACHFLOWERXML.BaseClassFiles;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BACHFLOWERXML.MedicineBaseClassFiles
{
    [Serializable]
    [XmlRoot(ElementName = "MEDICINEMASTER")]
    [System.Xml.Serialization.XmlType(TypeName = "MEDICINEMASTER")]
    internal class MEDICINEMASTER
    {
        [XmlElement(ElementName = "PatientId")]
        public int PatientId { get; set; }

        [XmlElement(ElementName = "PatientName")]
        public int PatientName { get; set; }

        [XmlElement(ElementName = "DoctorsName")]
        public int DoctorsName { get; set; }

        [JsonProperty]
        public List<DOSAGETIME> objDosage { get; set; }

        [XmlElement(ElementName = "IsDeleted")]

        public bool IsDeleted;
    }
}



    



