using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CapaDatosObjetos;
using System.Diagnostics;

namespace CapaWebServicesREGCIVIL
{
    public class clsDatosRegistroCivil
    {
        string sError = "", sPV_Error = "";
        public void DatosRegistroCivil(objGeneral objGen, objUsario objUsuario,string sCedula,string sCodigoDactilar,string sCedulaDactilar,out DataSet dsDatos, out string sMensajeError, out string sEtiqueta)
        {
            string sExiste, sMensajeConsulta;

            dsDatos = null;
            sEtiqueta = "";
            sMensajeError = "";

            try
            {
                string sCalle, sCodigoError, sCondicionCedulado, sConyuge, sDomicilio, sError, sEstadoCivil, sFechaCedulacion, sFechaFallecimiento,
                       sFechaMatrimonio, sFechaNacimiento, sInstruccion, sLugarNacimiento, sNUI_Out, sNacionalidad, sNombre, sNombreMadre,
                       sNombrePadre, sNumeroCasa, sProfesion, sSexo, sErrorCapa;

                byte[] sFirma, sFotografia;

                DataSet dsConsulta = (new clsRegistroCivilProcedimientos(objGen)).VerificaDatos(sCedula, out sExiste, out sMensajeConsulta, out sPV_Error, out sError);
                if (sError.Length == 0)
                {
                    if (sPV_Error.Length != 0)
                    {
                        sMensajeError = sPV_Error;
                        return;
                    }
                }
                else
                {
                    sMensajeError = sError;
                    return;
                }

                if (sExiste == "S")
                {
                    DatosRegistroCivil(objGen, sCedula, out dsDatos, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length != 0)
                    {
                        return;
                    }
                }
                else
                {
                    DataSet ds = (new clsRegistroCivilProcedimientos(objGen)).DatosAccesoWebservices(out sPV_Error, out sError);
                    if (sError.Length == 0)
                    {
                        if (sPV_Error.Length == 0)
                        {
                            if (sCedula.Length == 0)
                            {
                                sEtiqueta = "MENSAJE";
                                sMensajeError = "Tiene que ingresar el Número de Cédula o RUC.";
                                return;
                            }


                            if (ds.Tables[0].Rows[0]["CODIGO_INSTITUCION"].ToString().Length == 0 || ds.Tables[0].Rows[0]["CODIGO_AGENCIA"].ToString().Length == 0 ||
                               ds.Tables[0].Rows[0]["USUARIO"].ToString().Length == 0 || ds.Tables[0].Rows[0]["CONTRASENA"].ToString().Length == 0)
                            {
                                sEtiqueta = "MENSAJE";
                                sMensajeError = "Tiene que configurar los parámetros en la tabla --SIFV_PARAM_REGISTRO_CIVIL--";
                                return;
                            }

                            if (sCedulaDactilar == "S")//---RECUPERA LA INFORMACION POR EL NUMERO DE CEDULA Y CODIGO DACTILAR
                            {
                                if (sCodigoDactilar.Length == 0)
                                {
                                    sEtiqueta = "MENSAJE";
                                    sMensajeError = "Tiene que Ingresar el Codigo Dactilar.";
                                    return;
                                }

                                (new clsRegistroCivil()).BusquedaPorNUIIndividual(ds.Tables[0].Rows[0]["CODIGO_INSTITUCION"].ToString(),
                                                                            ds.Tables[0].Rows[0]["CODIGO_AGENCIA"].ToString(),
                                                                            ds.Tables[0].Rows[0]["USUARIO"].ToString(),
                                                                            ds.Tables[0].Rows[0]["CONTRASENA"].ToString(), sCedula, sCodigoDactilar,

                                                                            out sCalle, out sCodigoError, out sCondicionCedulado, out sConyuge,
                                                                            out sDomicilio, out sError, out sEstadoCivil, out sFechaCedulacion,
                                                                            out sFechaFallecimiento, out sFechaMatrimonio, out sFechaNacimiento,
                                                                            out sFirma, out sFotografia, out sInstruccion, out sLugarNacimiento,
                                                                            out sNUI_Out, out sNacionalidad, out sNombre, out sNombreMadre,
                                                                            out sNombrePadre, out sNumeroCasa, out sProfesion, out sSexo, out sErrorCapa);
                                if (sErrorCapa.Length == 0)
                                {
                                    if (sCodigoError == "000")
                                    {
                                        if ((new clsRegistroCivilProcedimientos(objGen)).GuardarDatosRegistroCivil(objUsuario.SCodigoUser, objUsuario.SCodSuc,
                                                                                                                  sCedula, sCodigoDactilar, sNombre, sLugarNacimiento, sFechaNacimiento, sFechaCedulacion.Trim().Length == 0 ? "01/01/1900" : sFechaCedulacion.Trim(),
                                                                                                                  sFechaFallecimiento, sFechaMatrimonio, sInstruccion, sProfesion, sSexo, sEstadoCivil, sNacionalidad, sDomicilio,
                                                                                                                  sCalle, sNumeroCasa, sCondicionCedulado, sConyuge, sNombreMadre, sNombrePadre, sFirma, sFotografia,
                                                                                                                  out sPV_Error, out sError))
                                        {
                                            if (sPV_Error.Length == 0)
                                            {
                                                //*****CARGA LOS DATOS DEL REGISTRO CIVIL
                                                DatosRegistroCivil(objGen, sCedula, out dsDatos, out sMensajeError, out sEtiqueta);
                                                if (sMensajeError.Length != 0)
                                                {
                                                    return;
                                                }
                                            }
                                            else
                                            {
                                                sEtiqueta = "MENSAJE BD : GUARDAR DATOS REGISTRO CIVIL";
                                                sMensajeError = sPV_Error;
                                            }
                                        }
                                        else
                                        {
                                            sEtiqueta = "ERROR : GUARDAR DATOS REGISTRO CIVIL";
                                            sMensajeError = sError;
                                        }
                                    }
                                    else
                                    {
                                        sEtiqueta = "MENSAJE ERROR: REGISTRO CIVIL";
                                        sMensajeError = sError;
                                    }
                                }
                                else
                                {
                                    sEtiqueta = "Exception : CAPA clsRegistroCivil";
                                    sMensajeError = sErrorCapa;
                                }

                            }
                            else//----RECUPERA LA INFORAMCION POR EL NUMERO DE CEDULA
                            {
                                (new clsRegistroCivil()).BusquedaPorCedula(ds.Tables[0].Rows[0]["CODIGO_INSTITUCION"].ToString(),
                                                                            ds.Tables[0].Rows[0]["CODIGO_AGENCIA"].ToString(),
                                                                            ds.Tables[0].Rows[0]["USUARIO"].ToString(),
                                                                            ds.Tables[0].Rows[0]["CONTRASENA"].ToString(), sCedula,

                                                                            out sCalle, out sCodigoError, out sCondicionCedulado, out sConyuge,
                                                                            out sDomicilio, out sError, out sEstadoCivil, out sFechaCedulacion,
                                                                            out sFechaFallecimiento, out sFechaMatrimonio, out sFechaNacimiento,
                                                                            out sFirma, out sFotografia, out sInstruccion, out sLugarNacimiento,
                                                                            out sNUI_Out, out sNacionalidad, out sNombre, out sNombreMadre,
                                                                            out sNombrePadre, out sNumeroCasa, out sProfesion, out sSexo, out sErrorCapa);
                                if (sErrorCapa.Length == 0)
                                {
                                    if (sCodigoError == "000")
                                    {
                                        if ((new clsRegistroCivilProcedimientos(objGen)).GuardarDatosRegistroCivil(objUsuario.SCodigoUser, objUsuario.SCodSuc,
                                                                                                                  sCedula, sCodigoDactilar, sNombre, sLugarNacimiento, sFechaNacimiento, sFechaCedulacion.Trim().Length == 0 ? "01/01/1900" : sFechaCedulacion.Trim(),
                                                                                                                  sFechaFallecimiento, sFechaMatrimonio, sInstruccion, sProfesion, sSexo, sEstadoCivil, sNacionalidad, sDomicilio,
                                                                                                                  sCalle, sNumeroCasa, sCondicionCedulado, sConyuge, sNombreMadre, sNombrePadre, sFirma, sFotografia,
                                                                                                                  out sPV_Error, out sError))
                                        {
                                            if (sPV_Error.Length == 0)
                                            {
                                                //*****CARGA LOS DATOS DEL REGISTRO CIVIL
                                                DatosRegistroCivil(objGen, sCedula, out dsDatos, out sMensajeError, out sEtiqueta);
                                                if (sMensajeError.Length != 0)
                                                {
                                                    return;
                                                }
                                            }
                                            else
                                            {
                                                sEtiqueta = "MENSAJE BD : GUARDAR DATOS REGISTRO CIVIL";
                                                sMensajeError = sPV_Error;
                                            }
                                        }
                                        else
                                        {
                                            sEtiqueta = "ERROR : GUARDAR DATOS REGISTRO CIVIL";
                                            sMensajeError = sError;
                                        }
                                    }
                                    else
                                    {
                                        sEtiqueta = "MENSAJE ERROR: REGISTRO CIVIL";
                                        sMensajeError = sError;
                                    }
                                }
                                else
                                {
                                    sEtiqueta = "Exception : CAPA clsRegistroCivil";
                                    sMensajeError = sErrorCapa;
                                }
                            }
                        }
                        else
                        {
                            sEtiqueta = "MENSAJE BD : OBTENER DATOS ACCESO";
                            sMensajeError = sPV_Error;
                        }
                    }
                    else
                    {
                        sEtiqueta = "ERROR : OBTENER DATOS ACCESO";
                        sMensajeError = sError;
                    }
                }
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

                sEtiqueta = "Exception : CONSULTA REGISTRO CIVIL";
                sMensajeError = "Ha ocurrido un error al momento de Verificar la Información" + "<br>" +
                                "Mensaje de Error: " + ex.Message + "<br>" +
                                "Número Línea: " + linea;
            }
        }

        private void DatosRegistroCivil(objGeneral objGen, string sNumeroCedula, out DataSet ds,out string sMensajeError, out string sEtiqueta)
        {
            ds = null;
            sEtiqueta = "";
            sMensajeError = "";

            try
            {
                ds = (new clsRegistroCivilProcedimientos(objGen)).datosRegCivil(sNumeroCedula, out sPV_Error, out sError);
                if (sError.Length == 0)
                {
                    if (sPV_Error.Length != 0)
                    {
                        sEtiqueta = "MENSAJE BD : CARGAR DATOS REGISTRO CIVIL";
                        sMensajeError = sPV_Error;
                    }
                }
                else
                {
                    sEtiqueta = "ERROR : CARGAR DATOS REGISTRO CIVIL";
                    sMensajeError = sError;
                }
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

                sEtiqueta = "Exception :CARGAR DATOS REGISTRO CIVIL";
                sMensajeError = "Ha ocurrido un error al momento de cargar los datos del Registro Civil..." + "<br>" +
                                "Mensaje de Error: " + ex.Message + "<br>" +
                                "Número Línea: " + linea + "<br>" +
                                "Nombre del Archivo: " + fileName;
            }
        }
    }
}
