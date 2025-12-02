using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

using System.Configuration;

namespace LinqSql
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        LinqSqlDataClassesDataContext dataContext;
        public MainWindow()
        {
            InitializeComponent();

            string connectionString = ConfigurationManager.ConnectionStrings["LinqSql.Properties.Settings.VisualDhilnaConnectionString"].ConnectionString;
            dataContext = new LinqSqlDataClassesDataContext(connectionString);

            // InsertUniversities();
            //InsertStudent();
            //InsertLectures();
            //InsertStudentLectureAssociations();
            //GetUniversityOfTony();
            //GetLecturesFromTony();
            //GetAllStudentsFromYale();
            //GetAllUniversitiesWithTransgender();
            //GetAllLecturesFromBejingTech();
            //UpdateTony();
            DeleteJane();
        }

        public void InsertUniversities()
        {
            dataContext.ExecuteCommand("object from university");
            University yale = new University();
            yale.Name = "Yale";
            dataContext.Universities.InsertOnSubmit(yale);
            University bejingtech = new University();
            bejingtech.Name = "Bejing Tech";
            dataContext.Universities.InsertOnSubmit(bejingtech);

            dataContext.SubmitChanges();

            MainDataGrid.ItemsSource = dataContext.Universities;

        }
        public void InsertStudent()
        {
            University yale = dataContext.Universities.First(un => un.Name.Equals("Yale"));
            University bejingTech = dataContext.Universities.First(un => un.Name.Equals("Bejing Tech"));

            List<Student> students = new List<Student>();

            students.Add(new Student { Name = "Carla", Gender = "female", UniversityId = yale.Id });

            students.Add(new Student { Name = "Tony", Gender = "Male", University = yale });
            students.Add(new Student { Name = "Tony", Gender = "Male", University = yale });
            students.Add(new Student { Name = "Dhilna", Gender = "Female", University = bejingTech });
            students.Add(new Student { Name = "James", Gender = "trans-gender", University = bejingTech });

            dataContext.Students.InsertAllOnSubmit(students);

            MainDataGrid.ItemsSource = dataContext.Students;


        }

        public void InsertLectures()
        {
            dataContext.Lectures.InsertOnSubmit(new Lecture { Name = "Math" });
            dataContext.Lectures.InsertOnSubmit(new Lecture { Name = "History" });

            dataContext.SubmitChanges();

            MainDataGrid.ItemsSource = dataContext.Lectures;
        }

        public void InsertStudentLectureAssociations()
        {
            Student Carla = dataContext.Students.First(st => st.Name.Equals("Carla"));
            Student Tony = dataContext.Students.First(st => st.Name.Equals("Tony"));
            Student Dhilna = dataContext.Students.First(st => st.Name.Equals("Dhilna"));
            Student James = dataContext.Students.First(st => st.Name.Equals("James"));

            Lecture Math = dataContext.Lectures.First(lc => lc.Name.Equals("Math"));
            Lecture History = dataContext.Lectures.First(lc => lc.Name.Equals("History"));

            dataContext.StudentLectures.InsertOnSubmit(new StudentLecture { Student = Carla, Lecture = Math });
            dataContext.StudentLectures.InsertOnSubmit(new StudentLecture { Student = Tony, Lecture = Math });

            StudentLecture slTony = new StudentLecture();
            slTony.Student = Tony;
            slTony.LectureId = History.Id;
            dataContext.StudentLectures.InsertOnSubmit(slTony);

            dataContext.StudentLectures.InsertOnSubmit(new StudentLecture { Student = Dhilna, Lecture = History });

            dataContext.SubmitChanges();

            MainDataGrid.ItemsSource = dataContext.StudentLectures;

        }

        public void GetUniversityOfTony()
        {
            Student Tony = dataContext.Students.First(st => st.Name.Equals("Tony"));

            University TonyUniversity = Tony.University;

            List<University> universities = new List<University>();
            universities.Add(TonyUniversity);

            MainDataGrid.ItemsSource = universities;
        }

        public void GetLecturesFromTony()
        {
            Student Tony = dataContext.Students.First(st => st.Name.Equals("Tony"));

            var tonyLectures = from st in Tony.StudentLectures select st.Lecture;

            MainDataGrid.ItemsSource = tonyLectures;
        }

        public void GetAllStudentsFromYale()
        {
            var StudentsFromYale = from student in dataContext.Students
                                   where student.University.Name == "Yale"
                                   select student;

            MainDataGrid.ItemsSource = StudentsFromYale;

        }

        public void GetAllUniversitiesWithTransgender()
        {
            var transgenderUniverisities = from student in dataContext.Students
                                           join University in dataContext.Universities
                                           on student.University equals University
                                           where student.Gender == "trans-gender"
                                           select University;
            MainDataGrid.ItemsSource = transgenderUniverisities;

        }

        public void GetAllLecturesFromBejingTech()
        {
            var lecturesFromBejingTech = from sl in dataContext.StudentLectures
                                         join student in dataContext.Students on sl.StudentId equals student.Id
                                         where student.University.Name == "Bejing Tech"
                                         select sl.Lecture;

            MainDataGrid.ItemsSource = lecturesFromBejingTech;
        }

        public void UpdateTony()
        {
            Student Tony = dataContext.Students.FirstOrDefault(st => st.Name == "Tony");

            Tony.Name = "Antonio";

            dataContext.SubmitChanges();
            MainDataGrid.ItemsSource = dataContext.Students;
        }

        public void DeleteJane()
        {
            Student Jane = dataContext.Students.FirstOrDefault(st => st.Name == "James");

            dataContext.Students.DeleteOnSubmit(Jane);
            dataContext.SubmitChanges();
            MainDataGrid.ItemsSource = dataContext.Students;
        }
    }
}
