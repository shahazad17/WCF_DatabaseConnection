using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;

namespace StudentWCFService_Database
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the interface name "IService1" in both code and config file together.
    [ServiceContract]
    public interface IStudentService
    {

        [OperationContract]
        List<Student> GetStudentByRollNo(int rollNo);
    }

   


    // Use a data contract as illustrated in the sample below to add composite types to service operations.
    [DataContract]
    public class Student
    {
        [DataMember]
        public int ROLLNO { get; set; }

        [DataMember]
        public string NAME { get; set; }

        [DataMember]
        public string COURSE { get; set; }
    }
}
