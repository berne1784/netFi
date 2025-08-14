using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CapaDatosObjetos
{
    public class objGeneral
    {
        string sUser, sPassword, sServidor;

        public objGeneral(string pUser, string pPassword, string pServidor)
        {
            sUser = pUser;
            sPassword = pPassword;
            sServidor = pServidor;
        }
        public objGeneral()
        { }

        public string SServidor
        {
            get { return sServidor; }
            set { sServidor = value; }
        }

        public string SPassword
        {
            get { return sPassword; }
            set { sPassword = value; }
        }

        public string SUser
        {
            get { return sUser; }
            set { sUser = value; }
        }

    }

    public class objUsario
    {
        string sCodigoEmp, sNomEmp, sCodSuc, sNomSuc, sCodAge, sNomAge, sNombreMaquina, sIP, sImpresora, sCodigoPer, sNombrePeriodo, sTipoImpresora;
        string authTokenMicros, ipMaquina, horaInicioSesion, fechaInicioSesion;

        public string SNombrePeriodo
        {
            get { return sNombrePeriodo; }
            set { sNombrePeriodo = value; }
        }

        public string SCodigoPer
        {
            get { return sCodigoPer; }
            set { sCodigoPer = value; }
        }

        public string SImpresora
        {
            get { return sImpresora; }
            set { sImpresora = value; }
        }

        public string SIP
        {
            get { return sIP; }
            set { sIP = value; }
        }

        public string SNombreMaquina
        {
            get { return sNombreMaquina; }
            set { sNombreMaquina = value; }
        }

        public string SNomAge
        {
            get { return sNomAge; }
            set { sNomAge = value; }
        }

        public string SCodAge
        {
            get { return sCodAge; }
            set { sCodAge = value; }
        }

        public string SNomSuc
        {
            get { return sNomSuc; }
            set { sNomSuc = value; }
        }

        public string SCodSuc
        {
            get { return sCodSuc; }
            set { sCodSuc = value; }
        }

        public string SNomEmp
        {
            get { return sNomEmp; }
            set { sNomEmp = value; }
        }

        public string SCodigoEmp
        {
            get { return sCodigoEmp; }
            set { sCodigoEmp = value; }
        }

        string sCodigoUser, sUser, sNomApe, sCodigoRol;

        public string SCodigoRol
        {
            get { return sCodigoRol; }
            set { sCodigoRol = value; }
        }

        public string SNomApe
        {
            get { return sNomApe; }
            set { sNomApe = value; }
        }

        public string SUser
        {
            get { return sUser; }
            set { sUser = value; }
        }

        public string SCodigoUser
        {
            get { return sCodigoUser; }
            set { sCodigoUser = value; }
        }

        public string STipoImpresora
        {
            get { return sTipoImpresora; }
            set { sTipoImpresora = value; }
        }

        public string AuthTokenMicros
        {
            get { return authTokenMicros; }
            set { authTokenMicros = value; }
        }

        public string IpMaquina
        {
            get { return ipMaquina; }
            set { ipMaquina = value; }
        }

        public string HoraInicioSesion
        {
            get { return horaInicioSesion; }
            set { horaInicioSesion = value; }
        }

        public string FechaInicioSesion
        {
            get { return fechaInicioSesion; }
            set { fechaInicioSesion = value; }
        }
    }
}
