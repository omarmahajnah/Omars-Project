using System.Data.OleDb;

namespace Omars_Project.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public string Photos { get; set; }

        public bool isSmoking { get; set; }


        public static int GetTotalStudents()
        {
            Connector cn = new Connector(Configs.DBloc);
            int total = cn.RunScalar("SELECT COUNT(*) FROM StudentsDB");
            return total;

        }

        public static List<Student> GetStudentsFromDB()
        {
            List<Student> students = new List<Student>();
            Connector cn = new Connector(Configs.DBloc);
            string sql = "SELECT * FROM StudentsDB";
                OleDbDataReader result = cn.RunSelect(sql);
            if (result == null) return null;
            while (result.Read())
            {
                Student st = new Student
                {
                    Id = int.Parse(result["student_id"].ToString()),
                    Name = result["student_name"].ToString(),
                    isSmoking = bool.Parse(result["student_isSmoking"].ToString()),
                    Photos = result["student_photo"].ToString(),

                };
                students.Add(st);

            }
            cn.CloseConnection();
            return students;

        }
    }
}
