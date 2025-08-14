using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosFirmaElectronica
{
    public class clsJsonParametrosFE
    {
        public string cedula { get; set; }
        public string nombre { get; set; }
        public string ap1 { get; set; }
        public string ap2 { get; set; }
        public string direccion { get; set; }
        public string telefono { get; set; }
        public string ciudad { get; set; }
        public string provincia { get; set; }
        public string pais { get; set; }
        public string email { get; set; }
        public string usuario { get; set; }
        public string password { get; set; }
        public string nom { get; set; }
        public string generaFirma { get; set; }
        public string nomFirma { get; set; }
        public string pass { get; set; }
        public string emailEmpresa { get; set; }
        public string emailEmpresaCopia { get; set; }
        public string idFirmanteEmpresa { get; set; }
        public string identificador { get; set; }
        public string envio { get; set; }
        public string firmante { get; set; }
        public clsPosiciones posiciones { get; set; }
        public string comprobante { get; set; }
    }

    public class clsPosiciones
    {
        public string numPag { get; set; }
        public string posx { get; set; }
        public string posy { get; set; }
        public string posxEmp { get; set; }
        public string posyEmp { get; set; }
        public string numPagEmp { get; set; }
        public string nomEtiquetaEmp { get; set; }
        public string nomEtiqueta { get; set; }
        public string nomEtiqueta2 { get; set; }
    }

    public class clsRespuestaFE
    {
        public string resp {get;set;}
        public string nomFirma { get; set; }
        public string pass { get; set; }
    }
}
