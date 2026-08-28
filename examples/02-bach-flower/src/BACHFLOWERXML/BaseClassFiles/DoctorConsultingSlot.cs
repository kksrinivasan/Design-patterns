using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BACHFLOWERXML.BaseClassFiles
{
    public class DoctorConsultingSlot
    {
        [XmlElement(ElementName = "DoctorsId")]
        public long DoctorsId { get; set; }

        [XmlElement(ElementName = "DoctorsName")]
        public string DoctorsName { get; set; }

        [XmlElement(ElementName = "ConsultedDate")]
        public string ConsultedDate { get; set; }

        [XmlElement(ElementName = "ConsultingSlot1")]
        public string ConsultingSlot1 { get; set; }

        [XmlElement(ElementName = "ConsultingSlot2")]
        public string ConsultingSlot2 { get; set; }

        [XmlElement(ElementName = "ConsultingSlot3")]
        public string ConsultingSlot3 { get; set; }

        [XmlElement(ElementName = "ConsultingSlot4")]
        public string ConsultingSlot4 { get; set; }

        [XmlElement(ElementName = "ConsultingSlot5")]
        public string ConsultingSlot5 { get; set; }

        [XmlElement(ElementName = "ConsultingSlot6")]
        public string ConsultingSlot6 { get; set; }

        [XmlElement(ElementName = "ConsultingSlot7")]
        public string ConsultingSlot7 { get; set; }

        [XmlElement(ElementName = "ConsultingSlot8")]
        public string ConsultingSlot8 { get; set; }

        [XmlElement(ElementName = "ConsultingSlot9")]
        public string ConsultingSlot9 { get; set; }

        [XmlElement(ElementName = "ConsultingSlot10")]
        public string ConsultingSlot10 { get; set; }

    }
}
