using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;

namespace StudentWCFService_Database
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "Service1" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select Service1.svc or Service1.svc.cs at the Solution Explorer and start debugging.
    public class Service1 : IStudentService
    {
        public List<Student> GetStudentByRollNo(int rollNo)
        {
            List<Student> students = new List<Student>();
            string connStr = System.Configuration.ConfigurationManager
                               .ConnectionStrings["OracleDBConnectionString"].ConnectionString;

            using (OracleConnection conn = new OracleConnection(connStr))
            {
                conn.Open();
                string query = "SELECT ROLLNO, NAME, COURSE FROM STUDENTS WHERE ROLLNO = :rollNo";
                OracleCommand cmd = new OracleCommand(query, conn);
                cmd.Parameters.Add(new OracleParameter("rollNo", rollNo));

                OracleDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    students.Add(new Student
                    {
                        ROLLNO = reader.GetInt32(0),
                        NAME = reader.GetString(1),
                        COURSE = reader.GetString(2)
                    });
                }
            }
            return students;
        }
    }
}
