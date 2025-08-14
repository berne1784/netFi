using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaCorreos.Model
{
    public class Notificaciones
    {
        public MAIL mail { get; set; }
        public Sms sms { get; set; }
        public class MAIL
        {
            public string ToEmail { get; set; }
            public string Subject { get; set; }
            public string Title { get; set; }
            public bool Voucher { get; set; }
            public string Body { get; set; }
            public string PartnerName { get; set; }
        }

        public class Sms
        {
            public string CodigoSocio { get; set; }
            public string CellPhone { get; set; }
            public string TextMessage { get; set; }
        }
    }

    public class NotificacionesMail
    {
        public string ToEmail { get; set; }
        public string Subject { get; set; }
        public string Title { get; set; }
        public bool Voucher { get; set; }
        public string Body { get; set; }
        public string PartnerName { get; set; }
    }
}
