namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ISendingMessage sms = new SendingEmail();
            ISendingMessage sms1 = new SendingSms();
            ISendingMessage sms2 = new SendingPush();

            sms.ISendingMessage("Это тест емаил");
            sms1.ISendingMessage("Это тест смс");
            sms2.ISendingMessage("Это тест пуш");
        }
    }
}
