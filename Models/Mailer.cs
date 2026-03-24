//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Web;

//namespace Lost_Find.Models
//{
//    public class Mailer
//    {
//    }
//}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web;

namespace Lost_Find.Models
{
    //public class Mailer
    //{
    internal class Mailer
    {
        string MyEmail = "us3457689@gmail.com";
        string MyEmailAppPassword = "lerr smwb ztra vhzy";

        public bool SendMyEmail(string sendTo, string MailSub, string MailMsg)
        {
            try
            {
                MailMessage msg = new MailMessage();
                MailAddress mailFrom = new MailAddress(MyEmail);
                msg.From = mailFrom;
                msg.Subject = MailSub;
                msg.To.Add(sendTo);
                msg.Body = MailMsg;

                SmtpClient client = new SmtpClient();
                client.Host = "smtp.gmail.com";
                client.Port = 587;
                client.EnableSsl = true;

                NetworkCredential nc = new NetworkCredential(MyEmail, MyEmailAppPassword);
                client.Credentials = nc;
                client.Send(msg);
                return true;
            }
            catch
            {
                return false;
            }

        }

    }

}
//}