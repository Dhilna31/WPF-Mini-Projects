using System.Threading;

namespace ThreadClass
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*
            Console.WriteLine("Hello, World!");
            Thread.Sleep(1000);
            Console.WriteLine("Hello, World!");
            Thread.Sleep(1000);
            Console.WriteLine("Hello, World!");
            Thread.Sleep(1000);
            Console.WriteLine("Hello, World!");
            Thread.Sleep(1000);
            Console.WriteLine("Hello, World!");
            */

            /*
            new Thread(() =>
            {
                Thread.Sleep(1000);
                Console.WriteLine("Thread 1");

            }).Start();

            new Thread(() =>
            {
                Thread.Sleep(1000);
                Console.WriteLine("Thread 2");

            }).Start();

            new Thread(() =>
            {
                Thread.Sleep(1000);
                Console.WriteLine("Thread 3");

            }).Start();

            new Thread(() =>
            {
                Thread.Sleep(1000);
                Console.WriteLine("Thread 4");

            }).Start();
            */

            var taskCompletionSource = new TaskCompletionSource<bool> ();

            var thread = new Thread(() =>
            {
                Console.WriteLine($"Thread number:{Thread.CurrentThread.ManagedThreadId} started");
                Thread.Sleep(1000);

                taskCompletionSource.TrySetResult(true);
                Console.WriteLine($"Thread number:{Thread.CurrentThread.ManagedThreadId} ended");
            });
           
            
            thread.Start ();
            var test = taskCompletionSource.Task.Result;
            Console.WriteLine("task was done:{0}",test);
            Console.ReadLine();
        }
    }
}
