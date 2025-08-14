using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Oracle.DataAccess.Client;
using CapaDatosObjetos;

namespace CapaDeDatos
{
    public class clsAccesos : clsConectar
    {
        public clsAccesos(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        { }

        public clsAccesos(objGeneral obj)
            : base(obj)
        { }

        public DataSet CargarDatosEmpresa(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_accesos.p_obtener_empresas", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("c_empresas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarDatosSucursal(string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_accesos.P_OBTENER_SUCURSAL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("c_sucursal", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarDatosAgencia(string sCodigoEmpresa,string sCodigosucursal, string sTipoUsuario, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_accesos.P_OBTENER_USUARIO_AGENCIA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Sucursal", OracleDbType.Decimal)).Value = sCodigosucursal;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_usuario", OracleDbType.NVarchar2, 20)).Value = sTipoUsuario;

            myCMD.Parameters.Add("c_agencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_usuario_agencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarDatosValidaDatos(string sCodigoUsuario,string sCodigoEmpresa, string sCodigosucursal, 
                                               string sCodigoAgencia, string sContrasena, string sHostName,string sIpPublica,string sIpPrivada,string sNavegador,
                                               out string sHostNameDB,out string sImpresora, out string sMensajeInforma, out string sMensaje, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_accesos.LOGIN_GENERAL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = sCodigosucursal;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_AGENCIA", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("PN_USUARIO_CONTRASENA", OracleDbType.NVarchar2)).Value = sContrasena;
            myCMD.Parameters.Add(new OracleParameter("PV_HOST_NAME", OracleDbType.NVarchar2)).Value = sHostName;

            myCMD.Parameters.Add(new OracleParameter("PV_IP_PUBLICA", OracleDbType.NVarchar2)).Value = sIpPublica;
            myCMD.Parameters.Add(new OracleParameter("PV_IP_PRIVADA", OracleDbType.NVarchar2)).Value = sIpPrivada;
            myCMD.Parameters.Add(new OracleParameter("PV_NAVEGADOR", OracleDbType.NVarchar2)).Value = sNavegador;

            OracleParameter paramter0 = myCMD.Parameters.Add("PV_HOST", OracleDbType.NVarchar2, 200);
            paramter0.Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_IMPRESORA", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_Datos_Usuario", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            
            OracleParameter paramter3 = myCMD.Parameters.Add("PV_MENSAJE_INFORMA", OracleDbType.NVarchar2, 200);
            paramter3.Direction = ParameterDirection.Output;

            
            OracleParameter paramter2 = myCMD.Parameters.Add("MENSAJE", OracleDbType.NVarchar2, 200);
            paramter2.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);

            sHostNameDB = paramter0.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter0.Value.ToString();//Convert.ToString(paramter0.Value);
            sImpresora = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();//Convert.ToString(paramter1.Value);
            sMensaje = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();//Convert.ToString(paramter2.Value);
            sMensajeInforma = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();//Convert.ToString(paramter3.Value);

            return dt;
        }

        public string CambioContrasena(string sEmpresa,string sCodigoUusario, string sContraAnt,string sContraAct,string sContraConf, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_accesos.P_CAMBIO_CONTRASENA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUusario;
            myCMD.Parameters.Add(new OracleParameter("Pv_Pass_Actual", OracleDbType.NVarchar2)).Value = sContraAnt;
            myCMD.Parameters.Add(new OracleParameter("Pv_Pass_Nueva", OracleDbType.NVarchar2)).Value = sContraAct;
            myCMD.Parameters.Add(new OracleParameter("Pv_Pass_Confirma_Nue", OracleDbType.NVarchar2)).Value = sContraConf;
            OracleParameter paramter0 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter0.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            return Convert.ToString(paramter0.Value);
        }

        //***16/05/2018
        //***Default2.aspx
        public DataSet ObtenerAdministrador(string sCodigoUsuario,out string sAdministrador ,out string sError)
        {
            OracleCommand myCMD = new OracleCommand("P_OBTENER_ADMINISTRADOR", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            
            OracleParameter paramterAdministrador = myCMD.Parameters.Add("pv_es_administrador", OracleDbType.NVarchar2, 200);
            paramterAdministrador.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sAdministrador = paramterAdministrador.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterAdministrador.Value.ToString();

            return dt;
        }
    }
}
