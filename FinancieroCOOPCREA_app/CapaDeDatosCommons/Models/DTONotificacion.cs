using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosCommons.Models
{
    public class DTONotificacion
    {
    }

    public class RequestNewNotificacionSendMail
    {
        public bool usar_plantilla { get; set; }
        public int codigo_canal { get; set; }
        public string terminal { get; set; }
        public List<listEmail> email_destino { get; set; }
        public List<Attachments> attachments { get; set; } = new List<Attachments>();
        public string asunto { get; set; }
        public string email_remitente { get; set; }
        public string titulo { get; set; }
        public string html { get; set; }

    }

    public class listEmail
    {
        public string email { get; set; }
    }

    public class Attachments
    { 
    
    }

    public class ResponseNewNotificacionSendMail
    {
        public int data { get; set; }
        public bool success { get; set; }
        public string message { get; set; }

        //{"data":1,"success":true,"message":"Message successfully created"}
    }
}
