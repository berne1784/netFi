using CapaDatosObjetos;
using CapaDeDatos;
using Oracle.DataAccess.Types;
using Oracle.DataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace CapaDeDatosCaja
{
    public class clsAnticipoCredito : clsConectar
    {
        public clsAnticipoCredito(objGeneral obj)
           : base(obj)
        { }
        public DataSet CargarP_TIPO_PAGOS_CRED(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_credito.P_TIPO_PAGOS_CRED", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("C_TIPO_PAGOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_PARAMETROS_PAGO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);

        }


        public DataSet devuelvePagosCuotasCabAnticipoCapital(string sCodEmp, string sNumCred, string sNumPag, out string sError)
        {//pagoscredito.aspx
            OracleCommand myCMD = new OracleCommand("PK_RENEGOCIACION_CREDITO.P_COUTAS_ANTICIPO_CAPITAL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumCred;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_pago", OracleDbType.Decimal)).Value = sNumPag;

            myCMD.Parameters.Add("C_CUOTAS_PAGADAS_CABECERA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        public Boolean GrabarPagosCreditoANT(string sCodigoEmpresa, string sCodigoMoneda, string sValorPago, string sCodSocio, string sNumCredit, string sNumCuenta,
       string sNumCuotasPaga, string sNumCuotasDism, string sCodSuc, string sUsuario, string sCodigoTipoPago, out string sSecuencia, out string sFechaPago, out string sCuotaCancela, out string sCuotaPend, out string sTotalCuotasPend,
       out string sFechaCuotaPend, out string sCapitalPend, out string sPVError, out string sError)
        {//pagoscredito.aspx
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_RENEGOCIACION_CREDITO.p_graba_pago";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("pn_valorpago", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sValorPago, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = sNumCredit;
            myCMD.Parameters.Add(new OracleParameter("pn_cuen_numero_cuenta", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sNumCuenta, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("pn_numcuotaspaga", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sNumCuotasPaga, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodSuc;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_tipo_pago", OracleDbType.Decimal)).Value = sCodigoTipoPago;
            myCMD.Parameters.Add(new OracleParameter("pn_cuotas_disminuir", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sNumCuotasDism, out sDecimal) ? sDecimal : 0);

            OracleParameter paramter1 = myCMD.Parameters.Add("pn_secuenciapago", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = myCMD.Parameters.Add("pd_fecha_pago", OracleDbType.Date);
            paramter2.Direction = ParameterDirection.Output;
            OracleParameter paramter3 = myCMD.Parameters.Add("pv_cuotas_cancela", OracleDbType.NVarchar2, 200);
            paramter3.Direction = ParameterDirection.Output;
            OracleParameter paramter4 = myCMD.Parameters.Add("pv_cuota_pendiente", OracleDbType.NVarchar2, 200);
            paramter4.Direction = ParameterDirection.Output;
            OracleParameter paramter5 = myCMD.Parameters.Add("pv_cuotas_total_pendientes", OracleDbType.NVarchar2, 200);
            paramter5.Direction = ParameterDirection.Output;
            OracleParameter paramter6 = myCMD.Parameters.Add("pv_fecha_cuota_pendiente", OracleDbType.NVarchar2, 200);
            paramter6.Direction = ParameterDirection.Output;
            OracleParameter paramter7 = myCMD.Parameters.Add("pv_capital_pendiente", OracleDbType.NVarchar2, 200);
            paramter7.Direction = ParameterDirection.Output;
            OracleParameter paramter8 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 2000);
            paramter8.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sSecuencia = Convert.ToString(paramter1.Value);

            sFechaPago = Convert.ToString(paramter2.Value);
            sCuotaCancela = Convert.ToString(paramter3.Value);
            sCuotaPend = Convert.ToString(paramter4.Value);
            sTotalCuotasPend = Convert.ToString(paramter5.Value);
            sFechaCuotaPend = Convert.ToString(paramter6.Value);
            sCapitalPend = Convert.ToString(paramter7.Value);
            sPVError = paramter8.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter8.Value.ToString();
            //sPVError = Convert.ToString(paramter7.Value);



            bool contiene = sPVError.Contains("CHK_PAGOS");

            string resultado = "";
            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
            {
                resultado = sPVError;
                //'if (resultado.ToString().Equals("CHK_PAGOS"))
                if (sPVError.Contains("CHK_PAGOS").Equals("true"))
                {
                    sPVError = "No existe saldo suficiente para realizar el pago en tabla capta_saldos_pagos";
                }
                myTrans.Rollback();
            }
            cn.Close();
            return r;
        }

        public DataSet CargaP_TABLAS_ANTICIPO(string sCodigoEmpresa, string sCodigoUsuario, string sNumeroCredito,
                                      string sValorPago, string sNumCuotasNuevo,
                                       out string sPVError, out string sError)
        {
            sPVError = "";
            OracleCommand myCMD = new OracleCommand("PK_RENEGOCIACION_CREDITO.P_TABLA_PRELIMINAR", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoUsuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_NumeroCredito", OracleDbType.Decimal)).Value = sNumeroCredito;
            myCMD.Parameters.Add(new OracleParameter("Pn_Valor_pago", OracleDbType.Decimal)).Value = sValorPago;
            myCMD.Parameters.Add(new OracleParameter("Pn_cuotas_disminuir", OracleDbType.Decimal)).Value = sNumCuotasNuevo;

            myCMD.Parameters.Add("C_RUBROS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_TABLA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 2000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
            return dt;
        }

        public DataSet devuelvePagosCuotasCreditos(string sCodEmp, string sCodMoneda, string sCodSocio, string sNumCred, out string pCuotaPend, out string pCuotaPendTotal, out string pFecCuotaPend, out string pCapitalPend, out string pTotalPend, out string sError)
        {//pagoscredito.aspx
            OracleCommand myCMD = new OracleCommand("PK_RENEGOCIACION_CREDITO.p_cuotas_credito", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = sNumCred;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_cuota_pendiente", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = myCMD.Parameters.Add("pv_cuotas_total_pendientes", OracleDbType.NVarchar2, 200);
            paramter2.Direction = ParameterDirection.Output;
            OracleParameter paramter3 = myCMD.Parameters.Add("pv_fecha_cuota_pendiente", OracleDbType.NVarchar2, 200);
            paramter3.Direction = ParameterDirection.Output;
            OracleParameter paramter4 = myCMD.Parameters.Add("Pn_Capital_Pendiente", OracleDbType.Decimal);
            paramter4.Direction = ParameterDirection.Output;
            OracleParameter paramter5 = myCMD.Parameters.Add("Pn_total_pendiente", OracleDbType.Decimal);
            paramter5.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("c_cuotas_tabla_original", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_cuotas_tabla_variable", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_cuotas_pagadas_cabecera", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_total_cuota", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_TABLA_ORI_EMERGENCIA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            pCuotaPend = Convert.ToString(paramter1.Value);
            pCuotaPendTotal = Convert.ToString(paramter2.Value);
            pFecCuotaPend = Convert.ToString(paramter3.Value);
            pCapitalPend = Convert.ToString(paramter4.Value);
            pTotalPend = Convert.ToString(paramter5.Value);

            return ds;
        }

        public DataSet devuelvePagosCuotasDetAnticipoCapital(string sCodEmp, string sNumCred, string sNumPag, out string sError)
        {//pagoscredito.aspx
            OracleCommand myCMD = new OracleCommand("PK_RENEGOCIACION_CREDITO.P_TABLAS_ANTICIPO_CAPITAL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumCred;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_pago", OracleDbType.Decimal)).Value = sNumPag;

            myCMD.Parameters.Add("C_TABLA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_PERS_REALIZAPAGO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarTablasHistoricas(string sCodEmpresa, string sNumCred, string sNumPago, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RENEGOCIACION_CREDITO.P_TABLAS_HISTORICAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumCred;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_pago", OracleDbType.Decimal)).Value = sNumPago;

            myCMD.Parameters.Add("C_TABLA_VAR_HIST", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_TABLA_CONT_HIST", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet devuelveDatosCuotasApagar(string sCodEmp, string sCodMoneda, string sNumCred, string sValCancela, out string pVError, out string sError)
        {//pagoscredito.aspx
            OracleCommand myCMD = new OracleCommand("PK_RENEGOCIACION_CREDITO.p_valor_cuotas_a_pagar", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = sNumCred;
            myCMD.Parameters.Add(new OracleParameter("pn_valor_cancela", OracleDbType.Decimal)).Value = Convert.ToDecimal(sValCancela);

            myCMD.Parameters.Add("c_detalle_cuota", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            //pVError = Convert.ToString(paramter1.Value);
            pVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            return ds;
        }

        public Boolean GrabarPersRealizaAntCapital(string sNumCredit, string sCodSuc, string sUsuario, string sCodDeudor, string sCodCoDeudor, string sCodGarante, string sCodConyGarante,
                                                    string sCodApoderado, out string sPVError, out string sError)
        {//pagoscreditoAntcap.aspx
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_RENEGOCIACION_CREDITO.P_GRABA_PERSREALIZA_PAGO";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = sNumCredit;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodSuc;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pv_deudor", OracleDbType.NVarchar2, 2)).Value = sCodDeudor;
            myCMD.Parameters.Add(new OracleParameter("Pv_codeudor", OracleDbType.NVarchar2, 2)).Value = sCodCoDeudor;
            myCMD.Parameters.Add(new OracleParameter("Pv_garante", OracleDbType.NVarchar2, 2)).Value = sCodGarante;
            myCMD.Parameters.Add(new OracleParameter("Pv_cony_garante", OracleDbType.NVarchar2, 2)).Value = sCodConyGarante;
            myCMD.Parameters.Add(new OracleParameter("Pv_apoderado", OracleDbType.NVarchar2, 2)).Value = sCodApoderado;

            OracleParameter paramter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 2000);
            paramter.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sPVError = paramter.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter.Value.ToString();

            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
            {
                myTrans.Rollback();
            }
            cn.Close();
            return r;
        }

    }
}
