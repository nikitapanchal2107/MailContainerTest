using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MailContainerTest.Logging
{
    public class Logger : ILogger
    {

        public void Information(string message)
        {
            Console.WriteLine($"[INFO] {message}");
        }

        public void Warning(string message)
        {
            Console.WriteLine($"[WARN] {message}");
        }

        public void Error(string message, Exception ex = null)
        {
            if (ex != null)
                Console.WriteLine($"[ERROR] {ex.ToString()}");
        }
    }
}
