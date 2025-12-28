using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DelegateDemo
{
    class DelegateExamples
    {
        public  delegate  void Nofify(string message);

        public void SendMessage(string message)
        {
            Console.WriteLine("Send message : "  + message);
        }

        public void SentOtp(string Otp)
        {
            Console.WriteLine("Sent Otp : " + Otp);
        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            DelegateExamples delegatobj = new DelegateExamples();
            DelegateExamples.Nofify notify1 = new DelegateExamples.Nofify(delegatobj.SendMessage);
            notify1("Hello User, Your order has been placed successfully.");
            notify1 += delegatobj.SentOtp;
            notify1("1234");
            Console.ReadLine();

        }
    }
}
