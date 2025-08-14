using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Text;

namespace CapaDeDatosEquifaxTC
{
    //--Autor:Walter Acevedo
    //--08/03/2022
    public class clsWSEquifaxTC
    {
        public void consultaEquifax(string sUsuario, string sClave, string tipoDocumento, string numeroDocumento, string ingresos, string restaGastoFinanciero, 
                                    out DataSet Info,out int codigoConsulta, out string mensajeError)
        {
            codigoConsulta = 0;
            mensajeError = "";
            Info = new DataSet();

            try
            {
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                WSEquifaxTC.wsModeloInterconnectCoopCreaTC WS = new WSEquifaxTC.wsModeloInterconnectCoopCreaTC();
                WSEquifaxTC.CabeceraCR wsCabecera = new WSEquifaxTC.CabeceraCR();

                wsCabecera.Usuario = sUsuario;
                wsCabecera.Clave = sClave;
                WS.CabeceraCRValue = wsCabecera;
                Info = WS.ObtenerReporteInterconnectCoopCreaTC(tipoDocumento, numeroDocumento, ingresos, restaGastoFinanciero, out codigoConsulta, out mensajeError);
                if (mensajeError.Length != 0)                
                    return;
            }
            catch (Exception ex)
            {
                mensajeError = "Exception : WS " + ex;
            }
        }
    }
}
