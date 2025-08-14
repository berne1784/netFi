using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosLDAP
{
    public class clsJSON
    {
        public string error { get; set; }
        public string mensaje { get; set; }
        public Data data { get; set; }
    }

    public class Data
    {
        public string _id { get; set; }
        public string descripcion { get; set; }
    }

    public class Root
    {
        public string user { get; set; }
        public string password { get; set; }
    }
}
