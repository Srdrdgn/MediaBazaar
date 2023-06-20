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
            message.From = new MailAddress("ist.mediabazaar2023@gmail.com");
            message.To.Add(new MailAddress(emailTo));
            message.Subject = subject;
            message.IsBodyHtml = false;
            message.Body = body;

            SmtpClient smtp = new SmtpClient()
            {
                Host = "smtp.gmail.com",
                Port = 587,
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential()
                {
                    UserName = "ist.mediabazaar2023@gmail.com",
                    Password = "qamuuvoluxdmvbym"
                }
            };

            try
            {
                smtp.Send(message);
                return true;
            }
            catch (Exception ex)
            {
                Console.Write(ex);
                return false;
            }
        }
        public bool SendMailtoHR(Employee[] employees, string subject, string body)
        {
            MailMessage message = new MailMessage();
            message.From = new MailAddress("ist.mediabazaar2023@gmail.com");
            foreach (var employee in employees)
            {
                message.To.Add(new MailAddress(employee.employeeEmail.ToString()));
            }

            message.Subject = subject;
            message.IsBodyHtml = false;
            message.Body = body;

            SmtpClient smtp = new SmtpClient()
            {
                Host = "smtp.gmail.com",
                Port = 587,
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential()
                {
                    UserName = "ist.mediabazaar2023@gmail.com",
                    Password = "qamuuvoluxdmvbym"
                }
            };

            try
            {
                smtp.Send(message);
                return true;
            }
            catch (Exception ex)
            {
                Console.Write(ex);
                return false;
            }
        }
    }
}
