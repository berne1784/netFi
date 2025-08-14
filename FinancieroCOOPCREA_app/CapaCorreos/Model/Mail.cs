using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaCorreos.Model
{
    public class Mail
    {
        public string ToEmail { get; set; }
        public string Subject { get; set; }
        public string Title { get; set; }
        public bool Voucher { get; set; }
        public object Body { get; set; }
    }
}
