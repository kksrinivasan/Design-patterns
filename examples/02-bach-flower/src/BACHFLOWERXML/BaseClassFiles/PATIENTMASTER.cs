using BACHFLOWERXML.MedicineBaseClassFiles;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BACHFLOWERXML.BaseClassFiles
{
    [Serializable]
    [XmlRoot(ElementName = "PATIENTMASTER")]
    [System.Xml.Serialization.XmlType(TypeName = "PATIENTMASTER")]
    public class PATIENTMASTER
    {
        public PATIENTMASTER() { }

        [XmlElement(ElementName = "PatientId")]
        public long PatientId { get; set; }

        [XmlElement(ElementName = "DoctorId")]
        public long DoctorId { get; set; }

        [XmlElement(ElementName = "PatientName")]
        public string PatientName { get; set; }

        [XmlElement(ElementName = "ConsultedDate")]
        public string ConsultedDate { get; set; }

        [XmlElement(ElementName = "Symptoms")]
        public string Symptoms { get; set; }

        [XmlElement(ElementName = "DoctorsName")]
        public string DoctorsName { get; set; }        

        [XmlElement(ElementName = "Diagnosis")]
        public string Diagnosis { get; set; }

        [XmlElement(ElementName = "SuggestedMedicines")]
        public string SuggestedMedicines { get; set; }

        [XmlElement(ElementName = "IsDeleted")]
        public bool IsDeleted { get; set; }

        //[JsonProperty]

        //private List<MEDICINEMASTER> objMedicineList { get; set; }

        [JsonProperty]
        public List<DOSAGETIME> objDosage { get; set; }

    }
}



