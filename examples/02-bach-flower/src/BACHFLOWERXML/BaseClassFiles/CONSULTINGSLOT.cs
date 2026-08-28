using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BACHFLOWERXML.BaseClassFiles
{
    public class CONSULTINGSLOT
    {
        [XmlElement(ElementName = "DoctorsId")]
        public long DoctorsId { get; set; }

        [XmlElement(ElementName = "DoctorsName")]
        public string DoctorsName { get; set; }

        [XmlElement(ElementName = "ConsultedDate")]
        public string ConsultedDate { get; set; }

        [XmlElement(ElementName = "DoctorConsultingSlots")]
        public List<DoctorConsultingSlot> objDoctorConsultingSlots { get; set; }
    }
}
