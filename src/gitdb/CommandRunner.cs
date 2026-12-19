using System;

namespace GitDB
{
    abstract class CommandRunner
    {
        public Options Options { get; set; }

        public abstract bool Run();

        public static void ReportProgress(string message = "")
        {
            var now = DateTime.Now;
            Console.Write($"[{now:yyyy-MM-dd} {now:HH:mm:ss.fff}]");
            if(!String.IsNullOrEmpty(message)) {
                Console.Write(' ');
                Console.Write(message);
            }
            Console.WriteLine();
        }
    }
}
