using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosConsumoWSActivos
{
    public class clsJSON
    {
        public class Device
        {
            public string name { get; set; }
            public string uid { get; set; }
            public string connection { get; set; }
            public string deviceType { get; set; }
            public int version { get; set; }
            public string provider { get; set; }
            public string manufacturer { get; set; }
        }

        public class Root
        {
            public Device device { get; set; }
            public string data { get; set; }
        }
    }
}
