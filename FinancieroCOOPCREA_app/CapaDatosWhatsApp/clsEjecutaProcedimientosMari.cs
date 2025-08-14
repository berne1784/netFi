using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CapaDatosObjetos;
using System.Diagnostics;

namespace CapaDatosWhatsApp
{
    public class clsEjecutaProcedimientosMari
    {
        public DataSet getDataSociosMari(string stipoBusqueda, string codSocio, out string sEtiqueta, out string sMensajeError, objGeneral objGen)
        {
            sEtiqueta = "";
            sMensajeError = "";
            string sPVError, sError;
            DataSet dtInfoSocio = null;
            try  
            {
                dtInfoSocio = (new clsProcedimientosMari(objGen)).ObtieneDatosSocioMari(stipoBusqueda, codSocio, out sPVError, out sError);
                //dtInfoSocio = ((new clsDatosSQL((objGeneral)Session["servidor"])).CargaDatosSQL(string.Format(clsQuerySQL.info_socio, txtSocio.Text.ToString()), out sError));

                if (sError.Length != 0)
                {
                    sEtiqueta = "ERROR : CARGAR DATOS DEL SOCIO";
                    sMensajeError = sError;
                } 
                return dtInfoSocio;
            }
            
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                //OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de buscar los datos de los socios..." + "<br>"
                sEtiqueta = "Exception: OBTENER DATOS DEL SOCIO";
                sMensajeError = "Mensaje de Error: " + ex.Message + "<br>" +
                                "Número Línea: " + linea + "<br>" +
                                "Nombre del Archivo: " + fileName; 
                return dtInfoSocio;
                }
            }

        public Boolean InsertAuditMari(string opcion, int codCanal, int codSocio, string sNumeroCedular, string sSolicitud,
                                    string sRespuesta, string sPlantilla, string sOrigen, string sEstado,
                                    out string sEtiqueta, out string sMensajeError,objGeneral objGen)
        {
            sEtiqueta = "";
            sMensajeError = "";
            string sPVError, sError;
            Boolean insert = false;
            try
            {
                if ((new clsProcedimientosMari(objGen)).MantenimientoMariAudit(opcion, codCanal, codSocio, sNumeroCedular, sSolicitud,
                                    sRespuesta, sPlantilla, sOrigen, sEstado,
                                    out sPVError, out sError))
                {
                    if (sPVError.Length == 0)
                    {
                        sEtiqueta = "MENSAJE";
                        sMensajeError = "La información se ha guardado exitosamente...";
                        insert = true;
                    }
                    else
                    {
                        sEtiqueta = "MENSAJE BD : GUARDAR AUDITORIA MARI";
                        sMensajeError = sPVError;
                    }
                }
                else
                {
                    sEtiqueta = "ERROR : GUARDAR AUDITORIA MARI";
                    sMensajeError = sError;
                }
                return insert;
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                sEtiqueta = "Exception :  GUARDAR DATOS AUDITORIA MARI";
                sMensajeError = "Ha ocurrido un error al momento de guardar la auditoria de MARI." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea + "<br>" +
                                          "Nombre del Archivo: " + fileName;
                return insert;
            }
        }
    }
}
