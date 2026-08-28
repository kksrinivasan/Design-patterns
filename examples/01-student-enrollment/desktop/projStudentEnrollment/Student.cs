using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace projStudentEnrollment
{
    public class StudentMaster
    {
        public int StudentId;
        public String StudentName;
        public int StudentAge;
        public string Gender;
        public string DateOfBirth;
        public string CourseEnrolled;
        public List<EnrollmentMaster> objStudentEnrollment;
    }

    public class EnrollmentMaster
    {
        public int StudentId;
        public string StudentName;
        public int EnrollmentId;
        public DateTime EnrolledDate;
        public string Semester;
        public List<SubjectCodeMaster> objSubCode;
    }

    public class SubjectCodeMaster
    {
        public int SubjectCode;
        public string SubjectName;
        public string SubjectDescription;
        public int MaxMarks;
        public int SecuredMarks;

        public List<SubjectFacultyMaster> objSubjectFaculty;
    }
    public class SubjectFacultyMaster
    {
        public int FacultyId;
        public string FacultyName;
        public string Designation;
        public string Department;
        public Boolean IsDeleted;
    }
    public class Student
    {
        public int StudentId;
        public String StudentName;
        public int StudentAge;
        public string Gender;
        public DateTime DateOfBirth;
        public string CourseEnrolled;
        public List<Enrollment> objStudentEnrollment;
        public class Enrollment
        {
            public int StudentId;
            public string StudentName;
            public int EnrollmentId;
            public DateTime EnrolledDate;
            public List<SubjectCodeMaster> objSubCode;
            public class SubjectCodeMaster
            {
                public int SubjectCode;
                public string SubjectName;
                public string SubjectDescription;
                public int MaxMarks;
                public int SecuredMarks;

                public List<SubjectFacultyMaster> objSubjectFaculty;

                public class SubjectFacultyMaster
                {
                    public int FacultyId;
                    public string FacultyName;
                    public string Designation;
                    public string Department;
                    public Boolean IsDeleted;
                }

            }

        }
    }

    
}
