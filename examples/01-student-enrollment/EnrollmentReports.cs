using System.Data;
using System.Data.SqlClient;

// The desktop and web reports read the same XML. Keep the XML paths fixed and
// pass the selected names and enrollment number as data, including apostrophes.
// A null enrollment number means the reader selected all enrollments.
internal static class EnrollmentReports
{
    internal static DataSet ByStudent(SqlConnection connection, int studentId, string enrollmentId)
    {
        // Two students can share both their name and an enrollment number.
        var id = new SqlParameter("@StudentId", SqlDbType.Int) { Value = studentId };
        return Load(connection, "StudentId = @StudentId", id, enrollmentId);
    }

    internal static DataSet BySubject(SqlConnection connection, string name, string enrollmentId)
    {
        const string filter = "EnrollmentIdDet.value('(/Student/objStudentEnrollment/Enrollment/objSubCode/SubjectCodeMaster/SubjectName)[1]', 'varchar(max)') = @Name";
        return Load(connection, filter, new SqlParameter("@Name", SqlDbType.VarChar, -1) { Value = name }, enrollmentId);
    }

    internal static DataSet ByFaculty(SqlConnection connection, string name, string enrollmentId)
    {
        const string filter = "EnrollmentIdDet.value('(/Student/objStudentEnrollment/Enrollment/objSubCode/SubjectCodeMaster/objSubjectFaculty/SubjectFacultyMaster/FacultyName)[1]', 'varchar(max)') = @Name";
        return Load(connection, filter, new SqlParameter("@Name", SqlDbType.VarChar, -1) { Value = name }, enrollmentId);
    }

    private static DataSet Load(SqlConnection connection, string filter, SqlParameter selection, string enrollmentId)
    {
        string sql = "SELECT EnrollmentIdDet FROM dbo.EnrollmentMaster WHERE " + filter;
        if (enrollmentId != null)
            sql += " AND EnrollmentIdDet.value('(/Student/objStudentEnrollment/Enrollment/EnrollmentId)[1]', 'varchar(max)') = @EnrollmentId";

        var results = new DataSet();
        using (var adapter = new SqlDataAdapter(sql, connection))
        {
            adapter.SelectCommand.Parameters.Add(selection);
            if (enrollmentId != null)
                adapter.SelectCommand.Parameters.Add("@EnrollmentId", SqlDbType.VarChar, 12).Value = enrollmentId;
            adapter.Fill(results, "EnrollmentDetails");
        }
        return results;
    }
}
