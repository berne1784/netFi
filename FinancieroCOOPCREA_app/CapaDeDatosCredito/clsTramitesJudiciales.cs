using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Oracle.DataAccess.Client;
using CapaDatosObjetos;
using CapaDeDatos;
using Oracle.DataAccess.Types;

namespace CapaDeDatosCredito
{
    public class clsTramitesJudiciales : clsConectar
    {
        public clsTramitesJudiciales(objGeneral obj)
            : base(obj)
        { }

        public DataSet CargaP_COSTOSJUDICIALES(string sCodigo, string sNombre, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_credito.LSTCOSTOSJUDICIALES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO", OracleDbType.NVarchar2, 200)).Value = sCodigo;
            myCMD.Parameters.Add(new OracleParameter("PN_NOMBRE", OracleDbType.NVarchar2, 200)).Value = sNombre;
            myCMD.Parameters.Add("C_COSTOSJUDICIALES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public Boolean GrabarP_COSTOSJUDICIALES(string sCodigoUsuario, string sCodigo, string sNombre, string sAccion, out string sCodigoDev,
                                           out string sMensaje, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_credito.INGMODELICOSTOSJUDICIALES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
            OracleParameter paramter1 = myCMD.Parameters.Add("PN_CODIGO", OracleDbType.NVarchar2, 2000);
            paramter1.Direction = ParameterDirection.InputOutput;
            paramter1.Value = sCodigo;
            myCMD.Parameters.Add(new OracleParameter("PN_NOMBRE", OracleDbType.NVarchar2, 200)).Value = sNombre;
            myCMD.Parameters.Add(new OracleParameter("ACCION", OracleDbType.NVarchar2, 200)).Value = sAccion;
            OracleParameter paramter2 = myCMD.Parameters.Add("MENSAJE", OracleDbType.NVarchar2, 2000);
            paramter2.Direction = ParameterDirection.Output;
            Boolean b = GrabarActualizarEliminar(myCMD, out sError);
            sCodigoDev = paramter1.Value.ToString();
            sMensaje = paramter2.Value.ToString();
            return b;
        }

        //--29/07/2022
        //--Credito/CredAdministracionCredInsolvencias.aspx
        public DataSet buscaCreditosInsolvencia(string tipoBusqueda, string paramNumeric, string fechaInicial, string fechaFinal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_BUSCA_CREDITOS_INSOLVENCIA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = tipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pn_param_numeric", OracleDbType.Decimal)).Value = paramNumeric;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaFinal).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add("C_CREDITOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter5 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter5.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramter5.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter5.Value);

            return dt;
        }

        //--01/08/2022
        //--Credito/CredAdministracionCredInsolvencias.aspx
        public DataSet listaTiposProcesos(string codigoEmpresa, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_LISTA_TIPOS_PROCESOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
           
            myCMD.Parameters.Add("C_TIPO_PROCESOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter5 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter5.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramter5.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter5.Value);

            return dt;
        }
    }
}
