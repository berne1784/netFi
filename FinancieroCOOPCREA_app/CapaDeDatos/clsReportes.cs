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
    public class clsReportes : clsConectar
    {
        public clsReportes(objGeneral obj)
            : base(obj)
        { }

        //********************************************************************************************************************+
        //*************REPORTES TRANSACCIONES**************************************************

        public DataSet p_reporte_transacciones(string sCod_socio_desde, string sCod_socio_hasta, string sCod_clase_persona_desde, string sCod_clase_persona_hasta,
            string sCod_usuario_desde, string sCod_usuario_hasta, string sCod_moneda_desde, string sCod_moneda_hasta, string sCod_sucursal_desde, string sCod_sucursal_hasta,
            string sCod_agencia_desde, string sCod_agencia_hasta, string sCod_tipo_cli_desde, string sCod_tipo_cli_hasta, string sCod_producto_desde, string sCod_producto_hasta,
            string sCod_transccion_desde, string sCod_transaccion_hasta, string sCod_concepto_desde, string sCod_concepto_hasta, string sd_movi_fecha_desde, string sd_movi_fecha_hasta,
            out string sError)
        {//reportesTransa.cs
            OracleCommand myCMD = new OracleCommand("pk_reportes.p_reporte_transacciones", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_socio_desde", OracleDbType.Decimal)).Value = sCod_socio_desde;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_socio_hasta", OracleDbType.Decimal)).Value = sCod_socio_hasta;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_clase_persona_desde", OracleDbType.Decimal)).Value = sCod_clase_persona_desde;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_clase_persona_hasta", OracleDbType.Decimal)).Value = sCod_clase_persona_hasta;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_usuario_desde", OracleDbType.Decimal)).Value = sCod_usuario_desde;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_usuario_hasta", OracleDbType.Decimal)).Value = sCod_usuario_hasta;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_moneda_desde", OracleDbType.Decimal)).Value = sCod_moneda_desde;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_moneda_hasta", OracleDbType.Decimal)).Value = sCod_moneda_hasta;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_sucursal_desde", OracleDbType.Decimal)).Value = sCod_sucursal_desde;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_sucursal_hasta", OracleDbType.Decimal)).Value = sCod_sucursal_hasta;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_agencia_desde", OracleDbType.Decimal)).Value = sCod_agencia_desde;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_agencia_hasta", OracleDbType.Decimal)).Value = sCod_agencia_hasta;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_tipo_cli_desde", OracleDbType.Decimal)).Value = sCod_tipo_cli_desde;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_tipo_cli_hasta", OracleDbType.Decimal)).Value = sCod_tipo_cli_hasta;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_producto_desde", OracleDbType.Decimal)).Value = sCod_producto_desde;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_producto_hasta", OracleDbType.Decimal)).Value = sCod_producto_hasta;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_transaccion_desde", OracleDbType.Decimal)).Value = sCod_transccion_desde;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_transaccion_hasta", OracleDbType.Decimal)).Value = sCod_transaccion_hasta;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_concepto_desde", OracleDbType.Decimal)).Value = sCod_concepto_desde;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_concepto_hasta", OracleDbType.Decimal)).Value = sCod_concepto_hasta;
            myCMD.Parameters.Add(new OracleParameter("pd_movi_fecha_desde", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sd_movi_fecha_desde).ToString("dd/MM/yyyy")));//sd_movi_fecha_desde;
            myCMD.Parameters.Add(new OracleParameter("pd_movi_fecha_hasta", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sd_movi_fecha_hasta).ToString("dd/MM/yyyy")));//sd_movi_fecha_hasta;


            myCMD.Parameters.Add("C_REPORTE_TRANSACCIONES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet p_reporte_ot_transacciones(string sCod_usuario_desde, string sCod_usuario_hasta, string sCod_moneda_desde, string sCod_moneda_hasta, string sCod_sucursal_desde,
            string sCod_sucursal_hasta, string sCod_agencia_desde, string sCod_agencia_hasta, string sCod_transccion_desde, string sCod_transaccion_hasta, string sCod_concepto_desde,
            string sCod_concepto_hasta, string sd_movi_fecha_desde, string sd_movi_fecha_hasta,
           out string sError)
        {//reportesTransa.cs

            OracleCommand myCMD = new OracleCommand("pk_reportes.p_reporte_ot_transacciones", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_usuario_desde", OracleDbType.Decimal)).Value = sCod_usuario_desde;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_usuario_hasta", OracleDbType.Decimal)).Value = sCod_usuario_hasta;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_moneda_desde", OracleDbType.Decimal)).Value = sCod_moneda_desde;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_moneda_hasta", OracleDbType.Decimal)).Value = sCod_moneda_hasta;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_sucursal_desde", OracleDbType.Decimal)).Value = sCod_sucursal_desde;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_sucursal_hasta", OracleDbType.Decimal)).Value = sCod_sucursal_hasta;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_agencia_desde", OracleDbType.Decimal)).Value = sCod_agencia_desde;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_agencia_hasta", OracleDbType.Decimal)).Value = sCod_agencia_hasta;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_ot_transaccion_desde", OracleDbType.Decimal)).Value = sCod_transccion_desde;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_ot_transaccion_hasta", OracleDbType.Decimal)).Value = sCod_transaccion_hasta;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_concepto_ot_desde", OracleDbType.Decimal)).Value = sCod_concepto_desde;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_concepto_ot_hasta", OracleDbType.Decimal)).Value = sCod_concepto_hasta;
            myCMD.Parameters.Add(new OracleParameter("pd_movi_fecha_desde", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sd_movi_fecha_desde).ToString("dd/MM/yyyy")));//sd_movi_fecha_desde;
            myCMD.Parameters.Add(new OracleParameter("pd_movi_fecha_hasta", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sd_movi_fecha_hasta).ToString("dd/MM/yyyy")));//sd_movi_fecha_hasta;

            myCMD.Parameters.Add("c_reporte_ot_transacciones", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet p_datos_iniciales(string sCodEmp, out string sError)
        {//reportesTransa.cs

            OracleCommand myCMD = new OracleCommand("pk_reportes.p_datos_iniciales", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;

            myCMD.Parameters.Add("c_datos_iniciales", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet p_productos(string sTipCliDesde, string sMoneDesde, string sCodEmp, out string sError)
        {//reportesTransa.cs

            OracleCommand myCMD = new OracleCommand("pk_reportes.p_productos", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_tipo_cli_desde", OracleDbType.Decimal)).Value = sTipCliDesde;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_moneda_desde", OracleDbType.Decimal)).Value = sMoneDesde;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_empresa", OracleDbType.Decimal)).Value = sCodEmp;

            myCMD.Parameters.Add("c_productos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet p_trnsacciones_tn(string sProdDesde, string sMoneDesde, string sTipClipDesde, string sCodEmp, out string sError)
        {//reportesTransa.cs

            OracleCommand myCMD = new OracleCommand("pk_reportes.p_trnsacciones_tn", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_producto_desde", OracleDbType.Decimal)).Value = sProdDesde;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_moneda_desde", OracleDbType.Decimal)).Value = sMoneDesde;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_tipo_cli_desde", OracleDbType.Decimal)).Value = sTipClipDesde;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_empresa", OracleDbType.Decimal)).Value = sCodEmp;

            myCMD.Parameters.Add("c_trnsacciones_tn", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet p_conceptos_tran_tn(string sProdDesde, string sTransDesde, string sMoneDesde, string sTipClipDesde, string sCodEmp, out string sError)
        {//reportesTransa.cs

            OracleCommand myCMD = new OracleCommand("pk_reportes.p_conceptos_tran_tn", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_producto_desde", OracleDbType.Decimal)).Value = sProdDesde;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_transa_desde", OracleDbType.Decimal)).Value = sTransDesde;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_moneda_desde", OracleDbType.Decimal)).Value = sMoneDesde;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_tipo_cli_desde", OracleDbType.Decimal)).Value = sTipClipDesde;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_empresa", OracleDbType.Decimal)).Value = sCodEmp;

            myCMD.Parameters.Add("c_conceptos_tran_tn", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet p_trnsacciones_ot(string sMoneDesde, string sCodEmp, out string sError)
        {//reportesTransa.cs

            OracleCommand myCMD = new OracleCommand("pk_reportes.p_trnsacciones_ot", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_moneda_desde", OracleDbType.Decimal)).Value = sMoneDesde;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_empresa", OracleDbType.Decimal)).Value = sCodEmp;

            myCMD.Parameters.Add("c_trnsacciones_ot", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet p_conceptos_tran_ot(string sTransDesde, string sMoneDesde, string sCodEmp, out string sError)
        {//reportesTransa.cs

            OracleCommand myCMD = new OracleCommand("pk_reportes.p_conceptos_tran_ot", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_transa_ot_desde", OracleDbType.Decimal)).Value = sTransDesde;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_moneda_desde", OracleDbType.Decimal)).Value = sMoneDesde;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_empresa", OracleDbType.Decimal)).Value = sCodEmp;

            myCMD.Parameters.Add("c_conceptos_tran_ot", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet p_reporte_transa_totales(string sCod_socio_desde, string sCod_socio_hasta,
           string sCod_usuario_desde, string sCod_usuario_hasta, string sCod_moneda_desde, string sCod_moneda_hasta, string sCod_sucursal_desde, string sCod_sucursal_hasta,
           string sCod_tipo_cli_desde, string sCod_tipo_cli_hasta, string sCod_producto_desde, string sCod_producto_hasta,
           string sCod_transccion_desde, string sCod_transaccion_hasta, string sCod_concepto_desde, string sCod_concepto_hasta, string sd_movi_fecha_desde, string sd_movi_fecha_hasta,
           out string sError)
        {//reportesTransa.cs
            OracleCommand myCMD = new OracleCommand("pk_reportes.p_reporte_transa_totales", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_socio_desde", OracleDbType.Decimal)).Value = sCod_socio_desde;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_socio_hasta", OracleDbType.Decimal)).Value = sCod_socio_hasta;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_usuario_desde", OracleDbType.Decimal)).Value = sCod_usuario_desde;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_usuario_hasta", OracleDbType.Decimal)).Value = sCod_usuario_hasta;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_moneda_desde", OracleDbType.Decimal)).Value = sCod_moneda_desde;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_moneda_hasta", OracleDbType.Decimal)).Value = sCod_moneda_hasta;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_sucursal_desde", OracleDbType.Decimal)).Value = sCod_sucursal_desde;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_sucursal_hasta", OracleDbType.Decimal)).Value = sCod_sucursal_hasta;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_tipo_cli_desde", OracleDbType.Decimal)).Value = sCod_tipo_cli_desde;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_tipo_cli_hasta", OracleDbType.Decimal)).Value = sCod_tipo_cli_hasta;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_producto_desde", OracleDbType.Decimal)).Value = sCod_producto_desde;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_producto_hasta", OracleDbType.Decimal)).Value = sCod_producto_hasta;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_transaccion_desde", OracleDbType.Decimal)).Value = sCod_transccion_desde;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_transaccion_hasta", OracleDbType.Decimal)).Value = sCod_transaccion_hasta;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_concepto_desde", OracleDbType.Decimal)).Value = sCod_concepto_desde;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_concepto_hasta", OracleDbType.Decimal)).Value = sCod_concepto_hasta;
            myCMD.Parameters.Add(new OracleParameter("pd_movi_fecha_desde", OracleDbType.Date)).Value = sd_movi_fecha_desde;
            myCMD.Parameters.Add(new OracleParameter("pd_movi_fecha_hasta", OracleDbType.Date)).Value = sd_movi_fecha_hasta;

            myCMD.Parameters.Add("c_reporte_transa_totales", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        //
        public DataSet p_reporte_ot_transa_totales(string sCod_usuario_desde, string sCod_usuario_hasta, string sCod_moneda_desde, string sCod_moneda_hasta,
            string sCod_sucursal_desde, string sCod_sucursal_hasta, string sCod_transccion_desde, string sCod_transaccion_hasta, string sCod_concepto_desde,
            string sCod_concepto_hasta, string sd_movi_fecha_desde, string sd_movi_fecha_hasta, out string sError)
        {//reportesTransa.cs
            OracleCommand myCMD = new OracleCommand("pk_reportes.p_reporte_ot_transa_totales", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_usuario_desde", OracleDbType.Decimal)).Value = sCod_usuario_desde;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_usuario_hasta", OracleDbType.Decimal)).Value = sCod_usuario_hasta;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_moneda_desde", OracleDbType.Decimal)).Value = sCod_moneda_desde;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_moneda_hasta", OracleDbType.Decimal)).Value = sCod_moneda_hasta;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_sucursal_desde", OracleDbType.Decimal)).Value = sCod_sucursal_desde;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_sucursal_hasta", OracleDbType.Decimal)).Value = sCod_sucursal_hasta;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cod_Ot_transaccion_Desde", OracleDbType.Decimal)).Value = sCod_transccion_desde;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cod_Ot_transaccion_Hasta", OracleDbType.Decimal)).Value = sCod_transaccion_hasta;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cod_Concepto_Ot_Desde", OracleDbType.Decimal)).Value = sCod_concepto_desde;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cod_Concepto_Ot_Hasta", OracleDbType.Decimal)).Value = sCod_concepto_hasta;
            myCMD.Parameters.Add(new OracleParameter("pd_movi_fecha_desde", OracleDbType.Date)).Value = sd_movi_fecha_desde;
            myCMD.Parameters.Add(new OracleParameter("pd_movi_fecha_hasta", OracleDbType.Date)).Value = sd_movi_fecha_hasta;

            myCMD.Parameters.Add("C_REPORTE_OT_TRANSA_TOTALES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        /////////////////////////////////////////////////////////////////////
        //funciones de crédito: NO DEBERÍAN ESTAR AQUÍ, pero que remedio...

        public DataSet p_cargar_tecnico_aprobado(string sCodEmp, string sCodSuc, out string sError)
        {//ImpActaCred.cs
            OracleCommand myCMD = new OracleCommand("pk_solicitud_credito.p_cargar_tecnico_aprobado", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodSuc;

            myCMD.Parameters.Add("c_tecnico_aprobado", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public Boolean p_actualizar_estado_cred(string sCodEmp, string sNumCred, string sCodUsu, string sEstadoCredito,
                                                string sFecCred, string sDescProd, string sDescMon, string sClient,
                                                string sNumCuot, string sCantSoli, string sTasa, string sPeriod,
                                                string sNroCreds, string sTot, string sCodMaq, DataTable dtAC,
                                                out string sPV_Error, out string sError)
        {
            sPV_Error = "";
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_solicitud_credito.p_actualizar_estado_cred";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = sNumCred;
            myCMD.Parameters.Add(new OracleParameter("PV_ESTADO_CRED", OracleDbType.NVarchar2, 20)).Value = sEstadoCredito;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodUsu;

            OracleParameter paramterErrorAct = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterErrorAct.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPV_Error = Convert.ToString(paramterErrorAct.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterErrorAct.Value);

            if (r && sError.Trim().Length == 0 && sPV_Error.Trim().Length == 0)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "pk_solicitud_credito.p_actualiza_detalle_acta";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodUsu;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_maquina", OracleDbType.NVarchar2, 200)).Value = sCodMaq;
                myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = sNumCred;
                myCMD.Parameters.Add(new OracleParameter("pn_fecha_credito", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecCred).ToString("dd/MM/yyyy")));//sd_movi_fecha_desde;
                myCMD.Parameters.Add(new OracleParameter("pn_descrip_producto", OracleDbType.NVarchar2, 200)).Value = sDescProd;
                myCMD.Parameters.Add(new OracleParameter("pn_descrip_moneda", OracleDbType.NVarchar2, 200)).Value = sDescMon;
                myCMD.Parameters.Add(new OracleParameter("pn_cliente", OracleDbType.NVarchar2, 200)).Value = sClient;
                myCMD.Parameters.Add(new OracleParameter("pn_num_cuotas", OracleDbType.Decimal)).Value = sNumCuot;
                myCMD.Parameters.Add(new OracleParameter("pn_cant_soli", OracleDbType.Decimal)).Value = sCantSoli;
                myCMD.Parameters.Add(new OracleParameter("pn_tasa_interes", OracleDbType.Decimal)).Value = sTasa;
                myCMD.Parameters.Add(new OracleParameter("pn_periodicidad", OracleDbType.NVarchar2, 200)).Value = sPeriod;
                myCMD.Parameters.Add(new OracleParameter("pn_nro_creditos", OracleDbType.Decimal)).Value = sNroCreds;
                myCMD.Parameters.Add(new OracleParameter("pn_total", OracleDbType.Decimal)).Value = sTot;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);


                if (!r || sError.Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }


                if (dtAC != null)//************GUARDA LAS OBSERVACIONES EN LA BANDEJA DE CREDITOS
                {
                    for (int j = 0; j < dtAC.Rows.Count; j++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_ACT_BANDEJA_ACTA";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmp;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Numero_credito", OracleDbType.Decimal)).Value = dtAC.Rows[j]["Pn_Numero_credito"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_Usuario_Bandeja", OracleDbType.Decimal)).Value = sCodUsu;
                        myCMD.Parameters.Add(new OracleParameter("Pv_estado_cred", OracleDbType.NVarchar2, 10)).Value = dtAC.Rows[j]["Pv_estado_cred"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pv_estado_nuevo", OracleDbType.NVarchar2, 10)).Value = dtAC.Rows[j]["Pv_estado_nuevo"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pv_observaciones", OracleDbType.NVarchar2, 1000)).Value = dtAC.Rows[j]["Pv_observaciones"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pv_terminal", OracleDbType.NVarchar2, 100)).Value = sCodMaq;

                        OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramterError.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPV_Error = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

                        if (!r || sPV_Error.Trim().Length != 0 || sError.Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                }
            }
            else
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }
            
            myTrans.Commit();
            cn.Close();
            return r;
        }

        public Boolean p_actualiza_detalle_acta(string sCodEmp, string sCodUsu, string sCodMaq, string sNumCred, string sFecCred, string sDescProd, string sDescMon,
            string sClient, string sNumCuot, string sCantSoli, string sTasa, string sPeriod, string sNroCreds, string sTot, out string sError)
        {//ImpActaCred.cs
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_solicitud_credito.p_actualiza_detalle_acta";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodUsu;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_maquina", OracleDbType.NVarchar2, 200)).Value = sCodMaq;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = sNumCred;
            //myCMD.Parameters.Add(new OracleParameter("pn_fecha_credito", OracleDbType.NVarchar2, 200)).Value = sFecCred;
            myCMD.Parameters.Add(new OracleParameter("pn_fecha_credito", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecCred).ToString("dd/MM/yyyy")));//sd_movi_fecha_desde;
            myCMD.Parameters.Add(new OracleParameter("pn_descrip_producto", OracleDbType.NVarchar2, 200)).Value = sDescProd;
            myCMD.Parameters.Add(new OracleParameter("pn_descrip_moneda", OracleDbType.NVarchar2, 200)).Value = sDescMon;
            myCMD.Parameters.Add(new OracleParameter("pn_cliente", OracleDbType.NVarchar2, 200)).Value = sClient;
            myCMD.Parameters.Add(new OracleParameter("pn_num_cuotas", OracleDbType.Decimal)).Value = sNumCuot;
            myCMD.Parameters.Add(new OracleParameter("pn_cant_soli", OracleDbType.Decimal)).Value = sCantSoli;
            myCMD.Parameters.Add(new OracleParameter("pn_tasa_interes", OracleDbType.Decimal)).Value = sTasa;
            myCMD.Parameters.Add(new OracleParameter("pn_periodicidad", OracleDbType.NVarchar2, 200)).Value = sPeriod;
            myCMD.Parameters.Add(new OracleParameter("pn_nro_creditos", OracleDbType.Decimal)).Value = sNroCreds;
            myCMD.Parameters.Add(new OracleParameter("pn_total", OracleDbType.Decimal)).Value = sTot;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            if (r && sError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }


    }
}
