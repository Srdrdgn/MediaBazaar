using LogicLayer.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.Container
{
    public class EmailHandler : IEmailHandler
    {
        private IEmailHandler _emailHandler;
        public EmailHandler(IEmailHandler emailHandler)
        {
            _emailHandler = emailHandler;
        }


        public bool SendMail(string emailTo, string subject, string body)
        {
            MailMessage message = new MailMessage();
            SmtpClient smtp = new SmtpClient();
            message.From = new MailAddress("ist.mediabazaar2023@gmail.com");
            message.To.Add(new MailAddress(emailTo));
            message.Subject = subject;
            message.IsBodyHtml = false;
            message.Body = body;
            smtp.Port = 587;
            smtp.Host = "smtp.gmail.com";
            smtp.EnableSsl = true;
            smtp.UseDefaultCredentials = false;
            smtp.Credentials = new NetworkCredential("ist.mediabazaar2023@gmail.com", "OurChosenPassForEmail");
            smtp.DeliveryMethod = SmtpDeliveryMethod.Network;

            try
            {
                smtp.Send(message);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
