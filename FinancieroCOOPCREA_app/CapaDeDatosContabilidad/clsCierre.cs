using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Oracle.DataAccess.Client;
using CapaDatosObjetos;
using CapaDeDatos;
using Oracle.DataAccess.Types;

namespace CapaDeDatosContabilidad
{
    public class clsCierre : clsConectar
    {
        public clsCierre(objGeneral obj)
            : base(obj)
        { }
        public clsCierre(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        { }

        public Boolean GrabarDatosCierreMensual(string sCodigoUsuario, string sCodigoPeriodo, string sCodigoEmpresa, string sCodigoSucursal, 
                                                string sFecha,out string sPV_Error ,out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONTABILIDAD.P_CIERRE_MENSUAL", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("Pv_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            comando.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            
            comando.Parameters.Add(new OracleParameter("Pv_codsucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            comando.Parameters.Add(new OracleParameter("Pv_periodo", OracleDbType.Decimal)).Value = sCodigoPeriodo;
            comando.Parameters.Add(new OracleParameter("Pv_fecha_cierre", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecha).ToString("dd/MM/yyyy")));

            OracleParameter paramter = comando.Parameters.Add("Pv_Codigo_Error", OracleDbType.NVarchar2, 5000);
            paramter.Direction = ParameterDirection.Output;

            Boolean bb = GrabarActualizarEliminar(comando, out sError);

            sPV_Error = paramter.Value.ToString().ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter.Value);

            return bb;
        }

        public Boolean GrabarDatosCierreAnual(string sCodigoPeriodo, string sMoneda, string sTipoDocumento, string sNuevoPer_Tip_Doc_Codigo, 
                                               string sCodigoEmpresa, string sCodigoSucursal,string sAgencia,string sUsuario,string sMaquina,
                                               string sCuentaPerdida, string sCuentaUtilidad, out string sCodigo_Error, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONTABILIDAD.P_CIERRE_ANUAL", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("Ln_PerCodigo", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            comando.Parameters.Add(new OracleParameter("Ln_Mon_codigo", OracleDbType.Decimal)).Value = sCodigoSucursal;
            comando.Parameters.Add(new OracleParameter("Ln_Tip_Doc_codigo", OracleDbType.Decimal)).Value = sCodigoPeriodo;
            comando.Parameters.Add(new OracleParameter("Ln_NuevoPer_Tip_Doc_Codigo", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            comando.Parameters.Add(new OracleParameter("Ln_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoSucursal;
            comando.Parameters.Add(new OracleParameter("Ln_CodigoSucursal", OracleDbType.Decimal)).Value = sCodigoPeriodo;
            comando.Parameters.Add(new OracleParameter("Ln_CodigoAgencia", OracleDbType.Decimal)).Value = sCodigoSucursal;
            comando.Parameters.Add(new OracleParameter("Ln_CodigoUsuario", OracleDbType.Decimal)).Value = sCodigoPeriodo;
            comando.Parameters.Add(new OracleParameter("Lv_CodigoMaquina", OracleDbType.NVarchar2)).Value = sCodigoPeriodo;
            comando.Parameters.Add(new OracleParameter("Ln_CuentaPerdida", OracleDbType.NVarchar2)).Value = sCodigoSucursal;
            comando.Parameters.Add(new OracleParameter("Ln_CuentaUtilidad", OracleDbType.NVarchar2)).Value = sCodigoPeriodo;
            OracleParameter paramter = comando.Parameters.Add("Pv_Codigo_Error", OracleDbType.NVarchar2, 5000);
            paramter.Direction = ParameterDirection.Output;
            Boolean bb = GrabarActualizarEliminar(comando, out sError);
            sCodigo_Error = paramter.Value.ToString().ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter.Value);
            return bb;
        }


        //***10/01/2017
        //*******************Contabilidad/cierreanual.aspx
        public Boolean GuardarCierreAnual(string sCodigoEmpresa, string sPeriodoCierre, string sTipoDocCodigo, string sCodigoUsuario,
                                          string sCodigoMaquina, string sCuentaPerdida, string sCuentaUtilidad,
                                          out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CIERRE_CONTABLE.P_GENERA", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_PerCodigoCierre", OracleDbType.Decimal)).Value = sPeriodoCierre;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tip_Doc_codigo", OracleDbType.Decimal)).Value = sTipoDocCodigo;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoUsuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pv_CodigoMaquina", OracleDbType.NVarchar2, 200)).Value = sCodigoMaquina;
            myCMD.Parameters.Add(new OracleParameter("Pv_CuentaPerdida", OracleDbType.NVarchar2, 200)).Value = sCuentaPerdida;
            myCMD.Parameters.Add(new OracleParameter("Pv_CuentaUtilidad", OracleDbType.NVarchar2, 200)).Value = sCuentaUtilidad;
           
            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Commit();
                cn.Close();
                return r;
            }
        }
    }
}
