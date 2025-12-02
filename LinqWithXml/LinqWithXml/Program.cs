using System.Xml.Linq;

namespace LinqWithXml
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string studentsXML =
                 @"<Students>
                    <Students>
                    <Name>Toni</Name>
                    <Age>21</Age>
                    <University>Yale</University>
                    <Semester>6</Semester>
                    </students>
                    <Student>
                    <Name>Carla</Name>
                    <Age>21</Age>
                    <University>New York</University>
                    <Semester>1</Semester>
                    </students>
                    <Student>
                    <Name>Yoni</Name>
                    <Age>23</Age>
                    <University>Bejing Tech</University>
                    <Semester>4</Semester>
                    </students>
                    </Students>";

            XDocument studentsXdoc = new XDocument();
            studentsXdoc = XDocument.Parse(studentsXML);
            var students = from student in studentsXdoc.Descendants("Student")
                           select new
                           {
                               Name = student.Element("Name").Value,
                               Age = student.Element("Age").Value,
                               University = student.Element("University").Value,
                               Semester=student.Element("Semester").Value
                           };
            foreach(var student in students)
            {
                Console.WriteLine("student {0} with age {1} from university {2} is in his/her {3} Semester",student.Name,student.Age,student.University,student.Semester);
            }

            var sortedStudents = from student in students
                                 orderby student.Age
                                 select student;

            //sorting the students
            foreach (var student in sortedStudents)
            {
                Console.WriteLine("student {0} with age {1} from university {2}", student.Name, student.Age, student.University);
            }
            Console.ReadLine();
        }
    }
}
