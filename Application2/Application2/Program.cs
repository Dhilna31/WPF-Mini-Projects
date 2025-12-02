using System.Reflection;

namespace Application2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Box<int> box = new Box<int>();
            //box.Content = 1;
            //Console.WriteLine(box.Log());

            //Box<string> boxStr = new Box<string>();
            //boxStr.Content = "Helloe world";
            //Console.WriteLine(boxStr.Log());


            //Box<string> boxStr = new Box<string>("Hello world");
            //boxStr.UpdateContent("Teaching C# is fun");
            //Console.WriteLine(boxStr.GetContent());


            //Box<int, string> box = new Box<int, string>(100, "one hundered");
            //box.Display();

            //Logger logger = new Logger();

            //logger.Log<int>(10);
            //logger.Log<string>("Hello world");

            //logger.Log(new { Name = "John", Age = 30 });


            //Box<int> boxInt = new Box<int>();
            //Box<Book> bookBox = new Box<Book>();


            //Repository<Product> repository = new Repository<Product>();
            //var product = new Product();
            //repository.Add(product);


            //var productOne = new Product();
            //var productTwo = new Product();

            //var result=Compare.AreEqual(productOne,productTwo);

            //Console.WriteLine(result);


            // Action action = () =>
            // {
            //     Console.WriteLine("Hello World");

            // };

            //var result = action();


            //Action<int> numPrint = (x) =>
            //{
            //    Console.WriteLine(x);
            //};

            //numPrint(10);

            //Action<float, float, float> sum = (x, y, z) =>
            //{
            //    Console.WriteLine(x + y + z);
            //};

            //sum(1, 2, 3);



            //Func<string> getName = () =>
            //{
            //    return "Janick";
            //};

            //var myName = getName();


            var emailClass = new EmailClass()
            {
                Message = "Hello,this is a test email.",
                Recipient = "example@example.com"
            };

            var reportTask = new ReportClass()
            {
                ReportName = "Annual Report"
            };

            var emailProcessor = new TaskProcessor<EmailClass, string>(emailClass);
            var reportProcessor=new TaskProcessor<ReportClass,string>(reportTask);

           Console.WriteLine(emailProcessor.Execute());
            Console.WriteLine(reportProcessor.Execute());
           
        }
        
    }


    //class Product : IEntity
    //{
    //    public int Id{get; }

    //}

    //public class Product()
    //{

    //}

    //internal interface IEntity
    //{
    //    int Id { get; }
    //}

    //internal interface IRepository<T> where T:IEntity
    //{
    //    void Add(T entity);
    //    void Remove(T entity);
    //}

    //internal class Product:IEntity
    //{
    //    public int Id { get; set; }
    //    public string Name { get; set; }

    //}

    //internal class User:IEntity
    //{
    //    public int Id { get; set; }
    //    public string Name { get; set; }

    //}
    //internal class ProductRepository:IRepository<Product>
    //{
    //    public void Add(Product entity)
    //    {

    //    }
    //    public void Remove(Product entity)
    //    {

    //    }
    //}
    //internal class UserRepository : IRepository<User>
    //{
    //    public void Add(User entity)
    //    {

    //    }
    //    public void Remove(User entity)
    //    {

    //    }
    //}
}
