using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.Interface
{
    public interface IEmailHandler
    {
        public bool SendMail(string emailTo, string subject, string body);
    }
}
