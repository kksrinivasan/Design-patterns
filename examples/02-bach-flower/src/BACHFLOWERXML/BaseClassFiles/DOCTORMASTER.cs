using BACHFLOWERXML.BaseClassFiles;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace BACHFLOWERXML.BaseClassFiles
{
    [Serializable]
    [XmlRoot(ElementName = "DOCTORMASTER")]
    [System.Xml.Serialization.XmlType(TypeName = "DOCTORMASTER")]
    public class DOCTORMASTER
    {
        [XmlElement(ElementName = "DoctorsId")]
        public long DoctorsId { get; set; }

        [XmlElement(ElementName = "DoctorsName")]
        public string DoctorsName { get; set; }

        [XmlElement(ElementName = "Specialization")]
        public string Specialization { get; set; }

        [XmlElement(ElementName = "ConsultingDate")]
        public string ConsultingDate { get; set; }

        [JsonProperty]
        public List<DoctorConsultingSlot> objConsultingSlot { get; set; }

        [XmlElement(ElementName = "IsDeleted")]

        public bool IsDeleted;
    }

}

