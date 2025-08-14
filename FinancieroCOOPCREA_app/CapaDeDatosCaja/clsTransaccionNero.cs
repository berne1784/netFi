using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatosObjetos;
using CapaDeDatos;
using System.Data;
using Oracle.DataAccess.Client;

namespace CapaDeDatosCaja
{
    public class clsTransaccionNero : clsConectar
    {
        public clsTransaccionNero(objGeneral obj)
         : base(obj)
        { }
        public Boolean GrabarTransaccionNero(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoSucursal, string sCodigoUsuario, decimal dCantidad, decimal dValor, string sConcepto, string sTerminal, string sAccion, string sCodigoTransa, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_TRANSA_NERO.P_GRABA_TRANSANERO";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cantidad_transaccion", OracleDbType.Decimal)).Value = dCantidad;
            myCMD.Parameters.Add(new OracleParameter("Pn_Valor_transaccion", OracleDbType.Decimal)).Value = dValor;
            myCMD.Parameters.Add(new OracleParameter("Pv_Concepto", OracleDbType.NVarchar2, 200)).Value = sConcepto;
            myCMD.Parameters.Add(new OracleParameter("pv_terminal", OracleDbType.NVarchar2, 200)).Value = sTerminal;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_transaccion", OracleDbType.Decimal)).Value = sCodigoTransa;
            myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2, 200)).Value = sAccion;
            OracleParameter parameter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            parameter.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sPVError = parameter.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter.Value.ToString();
            if (r && sPVError.Trim().Length == 0)
            {

                myTrans.Commit();
            }
            else
            {
                myTrans.Rollback();
            }
            cn.Close();
            return r;
        }

        public DataSet seleccionaTransaccioinNero(string sCodEmp, string sCodSuc, string sCodUsu, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSA_NERO.P_SELECCION_TRANSACCION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodSuc;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodUsu;
            myCMD.Parameters.Add("C_TRANSACCION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return base.DevolverDataSet(myCMD, out sError);
        }


    }
}
