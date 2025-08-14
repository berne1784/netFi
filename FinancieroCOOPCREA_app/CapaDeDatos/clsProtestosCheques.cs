using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
using CapaDatosObjetos;


namespace CapaDeDatos
{
    public class clsProtestosCheques : clsConectar
    {
        public clsProtestosCheques(objGeneral obj)
            : base(obj)
        { }

        public DataSet CargarDatosBancos(string sCodEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PROTESTO_CHEQUE.P_BANCOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add("C_BANCOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarDatosChequeProtestado(string sCodEmpresa, string sCodigoMoneda, string sCodigoBanco, string sNumCtaBanco, string sNumCheque,
                                                   string sValorCheque,out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PROTESTO_CHEQUE.P_SELECCIONA_CHEQUES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_banco", OracleDbType.Decimal)).Value = sCodigoBanco;
            myCMD.Parameters.Add(new OracleParameter("Pv_Num_Cta_banco", OracleDbType.NVarchar2,200)).Value = sNumCtaBanco;
            myCMD.Parameters.Add(new OracleParameter("Pv_Num_cheque", OracleDbType.NVarchar2, 200)).Value = sNumCheque;
            myCMD.Parameters.Add(new OracleParameter("Pn_Valor_Cheque", OracleDbType.Decimal)).Value = new OracleDecimal(Convert.ToDecimal(sValorCheque));
            myCMD.Parameters.Add("C_CHEQUES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarDatosChequePendientes(string sCodEmpresa, string sCodigoMoneda, string sCodigoActividadFinanciera, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PROTESTO_CHEQUE.P_PROTESTOS_PENDIENTES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Act_Financiera", OracleDbType.Decimal)).Value = sCodigoActividadFinanciera;
            myCMD.Parameters.Add("C_PROTESTOS_PENDIENTES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public Boolean GrabarTransaccionDebitoTotal(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoActFinanciera, string sCodigoProducto, string sCodigoSucursal,
                                                    string sCodigoAgencia, string sCodigoUsuario, string sFechaGuiaDep, string sValorCheque, string sValorProtestoBanco,
                                                    string sValorProtestoCoop, string sCodigoSocio, string sCuenNumeroCuenta, string sCodigoBanco, string sCuentaCheque,
                                                    string sNumeroCheque, string sPechCodigo, string sCodigotransaccion, string sCodigoConcepto, string sDebitarProtesto,
                                                    string sContabiliza, string sCodigoBancoDeposito, string sObservaciones, string sHost, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_PROTESTO_CHEQUE.P_GRABAR_DEBITO_TOTAL";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Act_Financiera", OracleDbType.Decimal)).Value = sCodigoActFinanciera;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_GuiaDep", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaGuiaDep).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pn_Valor_Cheque", OracleDbType.Decimal)).Value = new OracleDecimal(Convert.ToDecimal(sValorCheque));
            myCMD.Parameters.Add(new OracleParameter("Pn_Valor_Protesto_Banco", OracleDbType.Decimal)).Value = new OracleDecimal(Convert.ToDecimal(sValorProtestoBanco));
            myCMD.Parameters.Add(new OracleParameter("Pn_Valor_Protesto_Coop", OracleDbType.Decimal)).Value = new OracleDecimal(Convert.ToDecimal(sValorProtestoCoop));
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_Numero_Cuenta", OracleDbType.Decimal)).Value = sCuenNumeroCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Banco", OracleDbType.Decimal)).Value = sCodigoBanco;
            myCMD.Parameters.Add(new OracleParameter("Pv_Cuenta_Cheque", OracleDbType.NVarchar2)).Value = sCuentaCheque;
            myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Cheque", OracleDbType.NVarchar2)).Value = sNumeroCheque;
            myCMD.Parameters.Add(new OracleParameter("Pn_Pech_Codigo", OracleDbType.Decimal)).Value = sPechCodigo;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_transaccion", OracleDbType.Decimal)).Value = sCodigotransaccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodigoConcepto;
            myCMD.Parameters.Add(new OracleParameter("Pv_Debitar_Protesto", OracleDbType.NVarchar2)).Value = sDebitarProtesto;
            myCMD.Parameters.Add(new OracleParameter("Pv_Contabiliza", OracleDbType.NVarchar2)).Value = sContabiliza;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Banco_Deposito", OracleDbType.Decimal)).Value = sCodigoBancoDeposito;
            myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("Pv_Host", OracleDbType.NVarchar2)).Value = sHost;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            //sPVError = Convert.ToString(paramter1.Value);
            sPVError = Convert.ToString(paramter1.Value).ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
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

        public Boolean GrabarTransaccionDebitoParcial(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoActFinanciera, string sCodigoProducto, string sCodigoSucursal,
                                            string sCodigoAgencia, string sCodigoUsuario, string sValorCheque, string sValorProtestoBanco, string sValorProtestoCoop, 
                                            string sCodigoSocio, string sCuenNumeroCuenta, string sCodigoBanco, string sCuentaCheque, string sNumeroCheque, 
                                            string sPechCodigo, string sCodigotransaccion, string sCodigoConcepto,string sCodigoMovimiento, string sDebitarProtesto,
                                            string sContabiliza, string sCodigoBancoDeposito, string sObservaciones, string sHost, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_PROTESTO_CHEQUE.P_GRABAR_DEBITO_PARCIAL";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Act_Financiera", OracleDbType.Decimal)).Value = sCodigoActFinanciera;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Valor_Cheque", OracleDbType.Decimal)).Value = new OracleDecimal(Convert.ToDecimal(sValorCheque));
            myCMD.Parameters.Add(new OracleParameter("Pn_Valor_Protesto_Banco", OracleDbType.Decimal)).Value = new OracleDecimal(Convert.ToDecimal(sValorProtestoBanco));
            myCMD.Parameters.Add(new OracleParameter("Pn_Valor_Protesto_Coop", OracleDbType.Decimal)).Value = new OracleDecimal(Convert.ToDecimal(sValorProtestoCoop));
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_Numero_Cuenta", OracleDbType.Decimal)).Value = sCuenNumeroCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Banco", OracleDbType.Decimal)).Value = sCodigoBanco;
            myCMD.Parameters.Add(new OracleParameter("Pv_Cuenta_Cheque", OracleDbType.NVarchar2)).Value = sCuentaCheque;
            myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Cheque", OracleDbType.NVarchar2)).Value = sNumeroCheque;
            myCMD.Parameters.Add(new OracleParameter("Pn_Pech_Codigo", OracleDbType.Decimal)).Value = sPechCodigo;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_transaccion", OracleDbType.Decimal)).Value = sCodigotransaccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodigoConcepto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Movimiento", OracleDbType.Decimal)).Value = sCodigoMovimiento;
            myCMD.Parameters.Add(new OracleParameter("Pv_Debitar_Protesto", OracleDbType.NVarchar2)).Value = sDebitarProtesto;
            myCMD.Parameters.Add(new OracleParameter("Pv_Contabiliza", OracleDbType.NVarchar2)).Value = sContabiliza;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Banco_Deposito", OracleDbType.Decimal)).Value = sCodigoBancoDeposito;
            myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("Pv_Host", OracleDbType.NVarchar2)).Value = sHost;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            //sPVError = Convert.ToString(paramter1.Value);
            sPVError = Convert.ToString(paramter1.Value).ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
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
    }
}
