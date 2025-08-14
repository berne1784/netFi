using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace CapaWebServicesREGCIVIL
{
    public class clsRegistroCivil
    {
        public void BusquedaPorNUIIndividual(string sCodigoInstitucion, string sCodigoAgencia,
                                             string sCodigoUsuario, string sContrasena, string sNUI,
                                             string sIndividualDatilar,

                                             out string sCalle, out string sCodigoError, out string sCondicionCedulado, out string sConyuge,
                                             out string sDomicilio, out string sError, out string sEstadoCivil, out string sFechaCedulacion,
                                             out string sFechaFallecimiento, out string sFechaMatrimonio, out string sFechaNacimiento,
                                             out byte[] sFirma, out byte[] sFotografia, out string sInstruccion, out string sLugarNacimiento,
                                             out string sNUI_Out, out string sNacionalidad, out string sNombre, out string sNombreMadre,
                                             out string sNombrePadre, out string sNumeroCasa, out string Profesion, out string sSexo, out string sErrorCapa)
        {
            sCalle = ""; sCodigoError = ""; sCondicionCedulado = ""; sConyuge = "";
            sDomicilio = ""; sError = ""; sEstadoCivil = ""; sFechaCedulacion = "";
            sFechaFallecimiento = ""; sFechaMatrimonio = ""; sFechaNacimiento = "";
            sInstruccion = ""; sLugarNacimiento = "";
            sNUI_Out = ""; sNacionalidad = ""; sNombre = ""; sNombreMadre = "";
            sNombrePadre = ""; sNumeroCasa = ""; Profesion = ""; sSexo = ""; sErrorCapa = "";

            sFirma = null;
            sFotografia = null;

            try
            {
                ServicePointManager.ServerCertificateValidationCallback = delegate (object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
                {
                    return true;
                };

                WS_REGISTRO_CIVIL.ConsultaCiudadano WS = new WS_REGISTRO_CIVIL.ConsultaCiudadano();

                WS_REGISTRO_CIVIL.ciudadano C2 = new WS_REGISTRO_CIVIL.ciudadano();

                C2 = WS.BusquedaPorNuiIndividual(sCodigoInstitucion, sCodigoAgencia, sCodigoUsuario, sContrasena, sNUI, sIndividualDatilar);

                sCalle = C2.Calle;
                sCodigoError = C2.CodigoError;
                sCondicionCedulado = C2.CondicionCedulado;
                sConyuge = C2.Conyuge;
                sDomicilio = C2.Domicilio;
                sError = C2.Error;
                sEstadoCivil = C2.EstadoCivil;
                sFechaCedulacion = C2.FechaCedulacion;
                sFechaFallecimiento = C2.FechaFallecimiento;
                sFechaMatrimonio = C2.FechaMatrimonio;
                sFechaNacimiento = C2.FechaNacimiento;
                sFirma = C2.Firma;
                sFotografia = C2.Fotografia;
                sInstruccion = C2.Instruccion;
                sLugarNacimiento = C2.LugarNacimiento;
                sNUI_Out = C2.NUI;
                sNacionalidad = C2.Nacionalidad;
                sNombre = C2.Nombre;
                sNombreMadre = C2.NombreMadre;
                sNombrePadre = C2.NombrePadre;
                sNumeroCasa = C2.NumeroCasa;
                Profesion = C2.Profesion;
                sSexo = C2.Sexo;
            }
            catch (Exception ex)
            {
                sErrorCapa = "" + ex;
            }
        }

        public void BusquedaPorCedula(string sCodigoInstitucion, string sCodigoAgencia,
                                            string sCodigoUsuario, string sContrasena, string sNUI,

                                            out string sCalle, out string sCodigoError, out string sCondicionCedulado, out string sConyuge,
                                            out string sDomicilio, out string sError, out string sEstadoCivil, out string sFechaCedulacion,
                                            out string sFechaFallecimiento, out string sFechaMatrimonio, out string sFechaNacimiento,
                                            out byte[] sFirma, out byte[] sFotografia, out string sInstruccion, out string sLugarNacimiento,
                                            out string sNUI_Out, out string sNacionalidad, out string sNombre, out string sNombreMadre,
                                            out string sNombrePadre, out string sNumeroCasa, out string Profesion, out string sSexo, out string sErrorCapa)
        {
            sCalle = ""; sCodigoError = ""; sCondicionCedulado = ""; sConyuge = "";
            sDomicilio = ""; sError = ""; sEstadoCivil = ""; sFechaCedulacion = "";
            sFechaFallecimiento = ""; sFechaMatrimonio = ""; sFechaNacimiento = "";
            sInstruccion = ""; sLugarNacimiento = "";
            sNUI_Out = ""; sNacionalidad = ""; sNombre = ""; sNombreMadre = "";
            sNombrePadre = ""; sNumeroCasa = ""; Profesion = ""; sSexo = ""; sErrorCapa = "";

            sFirma = null;
            sFotografia = null;

            try
            {
                WS_REGISTRO_CIVIL.ConsultaCiudadano WS = new WS_REGISTRO_CIVIL.ConsultaCiudadano();

                WS_REGISTRO_CIVIL.ciudadano C2 = new WS_REGISTRO_CIVIL.ciudadano();

                C2 = WS.BusquedaPorNui(sCodigoInstitucion, sCodigoAgencia, sCodigoUsuario, sContrasena, sNUI);

                sCalle = C2.Calle;
                sCodigoError = C2.CodigoError;
                sCondicionCedulado = C2.CondicionCedulado;
                sConyuge = C2.Conyuge;
                sDomicilio = C2.Domicilio;
                sError = C2.Error;
                sEstadoCivil = C2.EstadoCivil;
                sFechaCedulacion = C2.FechaCedulacion;
                sFechaFallecimiento = C2.FechaFallecimiento;
                sFechaMatrimonio = C2.FechaMatrimonio;
                sFechaNacimiento = C2.FechaNacimiento;
                sFirma = C2.Firma;
                sFotografia = C2.Fotografia;
                sInstruccion = C2.Instruccion;
                sLugarNacimiento = C2.LugarNacimiento;
                sNUI_Out = C2.NUI;
                sNacionalidad = C2.Nacionalidad;
                sNombre = C2.Nombre;
                sNombreMadre = C2.NombreMadre;
                sNombrePadre = C2.NombrePadre;
                sNumeroCasa = C2.NumeroCasa;
                Profesion = C2.Profesion;
                sSexo = C2.Sexo;
            }
            catch (Exception ex)
            {
                sErrorCapa = ex.Message;
            }
        }
    }
}
