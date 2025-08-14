using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Oracle.DataAccess.Client;
using CapaDatosObjetos;
using CapaDeDatos;

namespace CapaDeDatosCredito
{
    public class clsAbogados : clsConectar
    {
        public clsAbogados(objGeneral obj)
            : base(obj)
        { }
        public DataSet CargaP_ABOGADOS(string sCodigo,string sNombre, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ABOGADOS.LSTABOGADOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO", OracleDbType.NVarchar2,200)).Value = sCodigo;
            myCMD.Parameters.Add(new OracleParameter("PN_NOMBRE", OracleDbType.NVarchar2, 200)).Value = sNombre;
            myCMD.Parameters.Add("C_ABOGADOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public Boolean GrabarP_ABOGADOS(string sCodigoUsuario, string sCodigo, string sNombre,string sDireccion,string sTelefono, string sCedulaAbogado, 
                                        string sGeneralAbogado, string sAccion, out string sMensaje, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ABOGADOS.INGMODELIABOGADOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.NVarchar2, 200)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO", OracleDbType.NVarchar2, 200)).Value = sCodigo;
            myCMD.Parameters.Add(new OracleParameter("PN_NOMBRE", OracleDbType.NVarchar2, 200)).Value = sNombre;
            myCMD.Parameters.Add(new OracleParameter("PN_DIRECCION", OracleDbType.NVarchar2, 200)).Value = sDireccion;
            myCMD.Parameters.Add(new OracleParameter("PN_TELEFONO", OracleDbType.NVarchar2, 200)).Value = sTelefono;

            myCMD.Parameters.Add(new OracleParameter("PV_ABO_CEDULA", OracleDbType.NVarchar2, 200)).Value = sCedulaAbogado;
            myCMD.Parameters.Add(new OracleParameter("PV_ABO_GENERAL", OracleDbType.NVarchar2, 200)).Value = sGeneralAbogado;

            myCMD.Parameters.Add(new OracleParameter("ACCION", OracleDbType.NVarchar2, 200)).Value = sAccion;

            OracleParameter paramter1 = myCMD.Parameters.Add("MENSAJE", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean b = GrabarActualizarEliminar(myCMD, out sError);

            sMensaje = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return b;
        }

        public DataSet CargarCreditosJudiciales(string sCodEmpresa, string sCodUsuario, string sNumJuicio, string sCodSocio, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_abogados.p_consulta_cred_judi", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_numero_juicio", OracleDbType.NVarchar2)).Value = sNumJuicio;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodSocio;

            myCMD.Parameters.Add("c_cons_creditos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }
    }
}
