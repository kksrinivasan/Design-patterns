using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;


[Serializable]
[XmlRoot(ElementName = "APPOINTMENTMASTER")]
[System.Xml.Serialization.XmlType(TypeName = "APPOINTMENTMASTER")]
public class APPOINTMENTMASTER
{
    [XmlElement(ElementName = "PatientId")]
    public int PatientId { get; set; }

    [XmlElement(ElementName = "PatientName")]
    public string PatientName { get; set; }

    [XmlElement(ElementName = "AppointmentId")]
    public int AppointmentId { get; set; }

    [XmlElement(ElementName = "DoctorsName")]
    public string DoctorsName { get; set; }

    [XmlElement(ElementName = "AppointmentSlot")]
    public string AppointmentSlot { get; set; }

    [XmlElement(ElementName = "AppointmentDate")]
    public string AppointmentDate { get; set; }

    [XmlElement(ElementName = "DoctorsFees")]
    public double DoctorsFees { get; set; }

    public bool IsDeleted;
}
