namespace Linq1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            UniversityManager um = new UniversityManager();

            um.MaleStudents();
            um.FemaleStudents();
            um.SortStudentByAge();
            um.AllStudentsFromBejingTech();
            um.StudentAndUniversityNameCollection();
            //int[] someInts = { 30, 12, 4, 3, 12 };
            //IEnumerable<int> sortedInts = from i in someInts orderby i select 1;
            //IEnumerable<int> reversedInts = sortedInts.Reverse();

            //foreach(int i in reversedInts)
            //{
            //    Console.WriteLine(i);
            //}

            //IEnumerable<int> reversedSortedInts = from i in someInts orderby i descending select i;
            //foreach(int i in reversedSortedInts)
            //{
            //    Console.WriteLine(i);
            //}

            //string input = Console.ReadLine();
            //try
            //{
            //    int inputAsInt = Convert.ToInt32(input);
            //    um.AllStudentaFromThatUni(inputAsInt);
            //}
            //catch(Exception)
            //{
            //    Console.WriteLine("Wrong Value");
            //}


            Console.ReadKey();
  
    }
    }
    class UniversityManager
    {
        public List<University> universities;
        public List<Student> students;

        public UniversityManager()
        {
            universities = new List<University>();
            students=new List<Student>();

            universities.Add(new University { Id = 1, Name = "bejiTech" });
            universities.Add(new University { Id = 2, Name = "Uni" });


            students.Add(new Student { Id = 1, Name = "Dilsha", Gender = "Female", Age = 29, UniversityId = 1 });
            students.Add(new Student { Id = 2, Name = "Dila", Gender = "Female", Age = 33, UniversityId = 1 });
            students.Add(new Student { Id = 3, Name = "Riya", Gender = "Female", Age = 64, UniversityId = 2 });
            students.Add(new Student { Id = 4, Name = "Paul", Gender = "Male", Age = 39, UniversityId = 1 });
            students.Add(new Student { Id = 5, Name = "Leo", Gender = "Male", Age = 32, UniversityId = 2 });
            students.Add(new Student { Id = 6, Name = "Naiara", Gender = "Female", Age = 12, UniversityId = 2 });

        }
        public void MaleStudents()
        {
            IEnumerable<Student> maleStudents=from student in students where student.Gender=="Male" select student;
            Console.WriteLine("Male = Students: ");
            foreach (Student student in maleStudents)
            {
                student.Print();
            }
        }
        public void FemaleStudents()
        {
            IEnumerable<Student> femaleStudents = from student in students where student.Gender == "Female" select student;
            Console.WriteLine("female=Students: ");
            foreach(Student student in femaleStudents)
            {
                student.Print();
            }

        }
        public void SortStudentByAge()
        {
            var sortedStudents = from student in students orderby student.Age select student;
            Console.WriteLine("students soreted by their age:");
            foreach(Student student in sortedStudents)
            {
                student.Print();
            }
        }

        public void AllStudentsFromBejingTech()
        {
            IEnumerable<Student> bjtStudents = from student in students
                                              join University in universities on student.UniversityId equals University.Id
                                               where University.Name == "Bejing Tech"
                                               select student;

            Console.WriteLine("students from bejing tech");
            foreach(Student student in bjtStudents)
            {
                student.Print();
            }
        }

        public void AllStudentaFromThatUni(int Id)
        {
            IEnumerable<Student> myStudents = from student in students
                                               join University in universities on student.UniversityId equals University.Id
                                               where University.Id == Id
                                               select student;

            Console.WriteLine("students from that uni {0}",Id);
            foreach (Student student in myStudents)
            {
                student.Print();
            }
        }

        public void StudentAndUniversityNameCollection()
        {
            var newCollection = from student in students
                                join university in universities on student.UniversityId equals university.Id
                                orderby student.Name
                                select new { StudentName = student.Name, UniversityName = university.Name };

            Console.WriteLine("new collection: ");
            foreach(var col in newCollection)
            {
                Console.WriteLine("student {0} from university {1}",col.StudentName,col.UniversityName);
            }


        }
    }

   

    class University
    {
        public int Id { get;set; }
        public string   Name { get;set; }

        public void Print()
        {
            Console.WriteLine("university zzero with id (1)",Name,Id);
        }


    }
    class Student
    {
        public int Id { get; set; }

        public string Name { get;set; }

        public string Gender { get; set; }

        public int Age { get; set; }

        //goreign key
        public int UniversityId { get; set; }

        public void Print()
        {
            Console.WriteLine("student{0} with id {1},Gender {2} " +
                "and Age {3} from University with the id {4}", Name, Id, Gender, Age, UniversityId);

        }
    }
}
