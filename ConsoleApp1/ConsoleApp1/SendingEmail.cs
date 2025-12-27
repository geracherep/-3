using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class SendingEmail : ISendingMessage
    {
        public void ISendingMessage(string message)
        {
            Console.WriteLine($"EMAIL - {message}");
        }
    }
}
