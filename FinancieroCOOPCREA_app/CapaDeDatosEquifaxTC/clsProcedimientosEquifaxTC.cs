using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Oracle.DataAccess.Types;
using Oracle.DataAccess.Client;
using CapaDatosObjetos;
using CapaDeDatos;
using System.Diagnostics;

namespace CapaDeDatosEquifaxTC
{
    public class clsProcedimientosEquifaxTC : clsConectar
    {
        public clsProcedimientosEquifaxTC(objGeneral obj)
            : base(obj)
        { }

        //***08/07/2022
        //****Equifax/EquiConsultaEquifax.aspx
        public DataSet DatosUsuarioContrasenaEquifax(string sCodigoClave, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_EQUIFAX.P_DATOS_EQUIFAX_COOP", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_clave", OracleDbType.Decimal)).Value = sCodigoClave;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //---08/03/2022
        //--Equifax/EquiConsultaEquifax.aspx
        public DataSet DatosSocio(string sCodigoSocio, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_EQUIFAX_360.P_DATOS_SOCIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;

            myCMD.Parameters.Add("C_DATOS_SOCIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError1.Value.ToString();

            return dt;
        }

        //---08/03/2022
        //--Equifax/EquiConsultaEquifax.aspx
        public DataSet DatosConsultaEquifax(string sCodigoSocio, string sCedulaConsulta, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_EQUIFAX_360.P_DATOS_SOCIO_CONSULTA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pv_cedula_consulta", OracleDbType.NVarchar2)).Value = sCedulaConsulta;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_RESULT_SEG_S", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_RESULT_SEG_C", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CALI_DET_TARJ_S", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CALI_DET_TARJ_C", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_RESULT_POLI_S", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_RESULT_POLI_C", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError1.Value.ToString();

            return dt;
        }

        //--16/06/2021
        //--Equifax360/EquifaxReporte.aspx
        public Boolean GuardarConsultaEquifax360(string sIdCodigoConsulta, string sNumeroIDConsultada, string sTipoIDConsultada, string sEsSocio, string sCodigoSocio,
                                                 string sCodigoEmpresa, string sCodigoAgencia, string sCodigoSucursal, string sCodigoUsuario, string sNombreMaquina,
                                                 DataSet ds, out string sPVError, out string sError)
        {
            int aux = 1;

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            Boolean r = true;
            sError = "";
            sPVError = "";
            Decimal sDecimal;

            try
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_CAB_CONSULTAS_EQ360";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                myCMD.Parameters.Add(new OracleParameter("pv_tipo_identificacion", OracleDbType.NVarchar2)).Value = sTipoIDConsultada;
                myCMD.Parameters.Add(new OracleParameter("pv_es_socio", OracleDbType.NVarchar2)).Value = sEsSocio;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2)).Value = sNombreMaquina;

                OracleParameter paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramter2.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

                if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }



                if (ds.Tables["Score V4_V10"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["Score V4_V10"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_SCORE_V4_V10";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pn_score", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Score V4_V10"].Rows[i]["score"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_totalacum", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Score V4_V10"].Rows[i]["totalacum"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_tasademalosacum", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Score V4_V10"].Rows[i]["tasademalosacum"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_scoremin", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Score V4_V10"].Rows[i]["scoremin"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_scoremax", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Score V4_V10"].Rows[i]["scoremax"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_fechainicial", OracleDbType.NVarchar2)).Value = ds.Tables["Score V4_V10"].Rows[i]["fechainicial"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_fechafinal", OracleDbType.NVarchar2)).Value = ds.Tables["Score V4_V10"].Rows[i]["fechafinal"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["IdentificacionConsultada"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["IdentificacionConsultada"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_IDEN_CONSULTADA";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_nombresujeto", OracleDbType.NVarchar2)).Value = ds.Tables["IdentificacionConsultada"].Rows[i]["nombresujeto"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_tipodocumentodobleinfo", OracleDbType.NVarchar2)).Value = ds.Tables["IdentificacionConsultada"].Rows[i]["TipoDocumento"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_numerodocumentodobleinfo", OracleDbType.NVarchar2)).Value = ds.Tables["IdentificacionConsultada"].Rows[i]["NumeroDocumento"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["ResultadoSegmentacion"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["ResultadoSegmentacion"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_RESULT_SEGMENTACION";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_resultadoevaluacion", OracleDbType.NVarchar2)).Value = ds.Tables["ResultadoSegmentacion"].Rows[i]["ResultadoEvaluacion"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_modelo", OracleDbType.NVarchar2)).Value = ds.Tables["ResultadoSegmentacion"].Rows[i]["Modelo"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_segmentacion", OracleDbType.NVarchar2)).Value = ds.Tables["ResultadoSegmentacion"].Rows[i]["Segmentacion"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_ingresos", OracleDbType.NVarchar2)).Value = ds.Tables["ResultadoSegmentacion"].Rows[i]["Ingresos"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_restagastofinanciero", OracleDbType.NVarchar2)).Value = ds.Tables["ResultadoSegmentacion"].Rows[i]["RestaGastoFinanciero"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_scoredeudor", OracleDbType.NVarchar2)).Value = ds.Tables["ResultadoSegmentacion"].Rows[i]["ScoreDeudor"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_scoresobreendeudamiento", OracleDbType.NVarchar2)).Value = ds.Tables["ResultadoSegmentacion"].Rows[i]["ScoreSobreendeudamiento"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_incomepredictor", OracleDbType.NVarchar2)).Value = ds.Tables["ResultadoSegmentacion"].Rows[i]["IncomePredictor"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_niveldeingreso", OracleDbType.NVarchar2)).Value = ds.Tables["ResultadoSegmentacion"].Rows[i]["NiveldeIngreso"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_ingresovalidado", OracleDbType.NVarchar2)).Value = ds.Tables["ResultadoSegmentacion"].Rows[i]["IngresoValidado"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_capacidaddepago", OracleDbType.NVarchar2)).Value = ds.Tables["ResultadoSegmentacion"].Rows[i]["CapacidaddePago"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_tipodeproducto", OracleDbType.NVarchar2)).Value = ds.Tables["ResultadoSegmentacion"].Rows[i]["TipodeProducto"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_cupoaprobado", OracleDbType.NVarchar2)).Value = ds.Tables["ResultadoSegmentacion"].Rows[i]["CupoAprobado"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_gastofinanciero", OracleDbType.NVarchar2)).Value = ds.Tables["ResultadoSegmentacion"].Rows[i]["GastoFinanciero"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["ResultadoPoliticas"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["ResultadoPoliticas"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_RESULT_POLITICAS";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_politica", OracleDbType.NVarchar2)).Value = ds.Tables["ResultadoPoliticas"].Rows[i]["Politica"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_valor", OracleDbType.NVarchar2)).Value = ds.Tables["ResultadoPoliticas"].Rows[i]["Valor"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_decision", OracleDbType.NVarchar2)).Value = ds.Tables["ResultadoPoliticas"].Rows[i]["Decision"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Califica Detalle de tarjetas"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Califica Detalle de tarjetas"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_CALI_DET_TARJ";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_institucion", OracleDbType.NVarchar2)).Value = ds.Tables["Califica Detalle de tarjetas"].Rows[i]["Institucion"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_emisor", OracleDbType.NVarchar2)).Value = ds.Tables["Califica Detalle de tarjetas"].Rows[i]["Emisor"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_antiguedad", OracleDbType.Decimal)).Value = ds.Tables["Califica Detalle de tarjetas"].Rows[i]["Antiguedad"].ToString().Trim().Length == 0 ? "0" : ds.Tables["Califica Detalle de tarjetas"].Rows[i]["Antiguedad"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_cupo", OracleDbType.Decimal)).Value = ds.Tables["Califica Detalle de tarjetas"].Rows[i]["Cupo"].ToString().Trim().Length == 0 ? "0" : ds.Tables["Califica Detalle de tarjetas"].Rows[i]["Cupo"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_saldoactual", OracleDbType.Decimal)).Value = ds.Tables["Califica Detalle de tarjetas"].Rows[i]["SaldoActual"].ToString().Trim().Length == 0 ? "0" : ds.Tables["Califica Detalle de tarjetas"].Rows[i]["SaldoActual"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_saldopromedioultimos6meses", OracleDbType.Decimal)).Value = ds.Tables["Califica Detalle de tarjetas"].Rows[i]["SaldoPromedioUltimos6Meses"].ToString().Trim().Length == 0 ? "0" : ds.Tables["Califica Detalle de tarjetas"].Rows[i]["SaldoPromedioUltimos6Meses"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_porcentajeusotarjeta", OracleDbType.Decimal)).Value = ds.Tables["Califica Detalle de tarjetas"].Rows[i]["PorcentajeUsoTarjeta"].ToString().Trim().Length == 0 ? "0" : ds.Tables["Califica Detalle de tarjetas"].Rows[i]["PorcentajeUsoTarjeta"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_porcerelaciondeudatcdeudatotal", OracleDbType.Decimal)).Value = ds.Tables["Califica Detalle de tarjetas"].Rows[i]["PorcentajeRelacionDeudaTCDeudaTotal"].ToString().Trim().Length == 0 ? "0" : ds.Tables["Califica Detalle de tarjetas"].Rows[i]["PorcentajeRelacionDeudaTCDeudaTotal"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_numerotarjetainv", OracleDbType.NVarchar2)).Value = ds.Tables["Califica Detalle de tarjetas"].Rows[i]["NumeroTarjetaInv"].ToString().Trim().Length == 0 ? "0" : ds.Tables["Califica Detalle de tarjetas"].Rows[i]["NumeroTarjetaInv"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["PersonasInhabilitadas"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["PersonasInhabilitadas"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_MANEJO_CTA_CTE";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_numerodocumentoinv", OracleDbType.NVarchar2)).Value = ds.Tables["PersonasInhabilitadas"].Rows[i]["NumeroDocumentoInv"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_nombresujetoinv", OracleDbType.NVarchar2)).Value = ds.Tables["PersonasInhabilitadas"].Rows[i]["NombreSujetoInv"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_fechainhabilitacion", OracleDbType.NVarchar2)).Value = ds.Tables["PersonasInhabilitadas"].Rows[i]["FechaInhabilitacion"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_tiempoinhabilitacion", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["PersonasInhabilitadas"].Rows[i]["TiempoInhabilitacion"].ToString().Trim(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2)).Value = ds.Tables["PersonasInhabilitadas"].Rows[i]["Accion"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_motivoinv", OracleDbType.NVarchar2)).Value = ds.Tables["PersonasInhabilitadas"].Rows[i]["MotivoInv"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_codigoinhabilitado", OracleDbType.NVarchar2)).Value = ds.Tables["PersonasInhabilitadas"].Rows[i]["CodigoInhabilitado"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_numeroprotestos", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["PersonasInhabilitadas"].Rows[i]["NumeroProtestos"].ToString().Trim(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_DEU_REP_INFOCOM";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_institucion", OracleDbType.NVarchar2)).Value = ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Rows[i]["Institucion"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_fechacorte", OracleDbType.NVarchar2)).Value = ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Rows[i]["FechaCorte"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_tipodeudor", OracleDbType.NVarchar2)).Value = ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Rows[i]["TipoDeudor"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pn_total", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Rows[i]["Total"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_porvencer", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Rows[i]["PorVencer"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_nodevengaint", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Rows[i]["NoDevengaInt"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_vencido", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Rows[i]["Vencido"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_demandajudicial", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Rows[i]["DemandaJudicial"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_carteracastigada", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Rows[i]["CarteraCastigada"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_diasvencido", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Rows[i]["DiasVencido"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_codigoinstitucioninv", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Rows[i]["CodigoInstitucionInv"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_codtipodeudorinv", OracleDbType.NVarchar2)).Value = ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Rows[i]["CodTipoDeudorInv"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_numerodocumentoinv", OracleDbType.NVarchar2)).Value = ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Rows[i]["NumeroDocumentoInv"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_nombresujetoinv", OracleDbType.NVarchar2)).Value = ds.Tables["Deuda reportada por INFOCOM (excluyendo IESS)"].Rows[i]["NombreSujetoInv"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Deuda reportada por Seguridad Social"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Deuda reportada por Seguridad Social"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_DEUDA_REP_SEG_SOCIAL";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_fechacorte", OracleDbType.NVarchar2)).Value = ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["FechaCorte"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_codigoinstitucioninv", OracleDbType.Decimal)).Value = ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["CodigoInstitucionInv"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_institucion", OracleDbType.NVarchar2)).Value = ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["Institucion"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pn_codigotipodeudorinv", OracleDbType.Decimal)).Value = ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["CodigoTipoDeudorInv"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_tipodeudor", OracleDbType.NVarchar2)).Value = ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["TipoDeudor"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_codigotipocreditoinv", OracleDbType.NVarchar2)).Value = ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["CodigoTipoCreditoInv"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_tipocredito", OracleDbType.NVarchar2)).Value = ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["TipoCredito"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_codigocausalvinculacioninv", OracleDbType.NVarchar2)).Value = ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["CodigoCausalVinculacionInv"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_causalvinculacion", OracleDbType.NVarchar2)).Value = ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["CausalVinculacion"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_calificacion", OracleDbType.NVarchar2)).Value = ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["Calificacion"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_calificacionhomologada", OracleDbType.NVarchar2)).Value = ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["CalificacionHomologada"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_totalvencer", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["TotalVencer"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_nodevengaint", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["NoDevengaInt"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_totalvencido", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["TotalVencido"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_demandajudicial", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["DemandaJudicial"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_carteracastigada", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["CarteraCastigada"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_saldodeuda", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["SaldoDeuda"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_acuerdoconcordato", OracleDbType.NVarchar2)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Deuda reportada por Seguridad Social"].Rows[i]["AcuerdoConcordato"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Analisis saldos por vencer sistema financiero"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Analisis saldos por vencer sistema financiero"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_ANALI_SALDOS_VEN_SF";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_fechacorte", OracleDbType.NVarchar2)).Value = ds.Tables["Analisis saldos por vencer sistema financiero"].Rows[i]["FechaCorte"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_institucion", OracleDbType.NVarchar2)).Value = ds.Tables["Analisis saldos por vencer sistema financiero"].Rows[i]["Institucion"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_codigoinstitucioninv", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis saldos por vencer sistema financiero"].Rows[i]["CodigoInstitucionInv"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_totalporvencer", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis saldos por vencer sistema financiero"].Rows[i]["TotalPorVencer"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_porvencer0a1", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis saldos por vencer sistema financiero"].Rows[i]["PorVencer0a1"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_porvencer1a3", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis saldos por vencer sistema financiero"].Rows[i]["PorVencer1a3"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_porvencer3a6", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis saldos por vencer sistema financiero"].Rows[i]["PorVencer3a6"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_porvencer6a12", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis saldos por vencer sistema financiero"].Rows[i]["PorVencer6a12"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_porvencer12", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis saldos por vencer sistema financiero"].Rows[i]["PorVencer12"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Valor deuda total en los 3 segmentos SIN IESS"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Valor deuda total en los 3 segmentos SIN IESS"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_VAL_DEUDA_TOT_3_SEG";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_titulo", OracleDbType.NVarchar2)).Value = ds.Tables["Valor deuda total en los 3 segmentos SIN IESS"].Rows[i]["Titulo"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_titulowsinv", OracleDbType.NVarchar2)).Value = ds.Tables["Valor deuda total en los 3 segmentos SIN IESS"].Rows[i]["TituloWSInv"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_porvencer", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Valor deuda total en los 3 segmentos SIN IESS"].Rows[i]["PorVencer"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_nodevengaint", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Valor deuda total en los 3 segmentos SIN IESS"].Rows[i]["NoDevengaInt"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_vencido", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Valor deuda total en los 3 segmentos SIN IESS"].Rows[i]["Vencido"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_total", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Valor deuda total en los 3 segmentos SIN IESS"].Rows[i]["Total"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_demandajudicial", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Valor deuda total en los 3 segmentos SIN IESS"].Rows[i]["DemandaJudicial"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_carteracastigada", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Valor deuda total en los 3 segmentos SIN IESS"].Rows[i]["CarteraCastigada"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Cuota estimada Mensual Web"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Cuota estimada Mensual Web"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_CUOTA_EST_MEN_WEB";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pn_pago", OracleDbType.Decimal)).Value = ds.Tables["Cuota estimada Mensual Web"].Rows[i]["Pago"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_numerocreditoscomercial", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Cuota estimada Mensual Web"].Rows[i]["NumeroCreditosComercial"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_totalvencido", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Cuota estimada Mensual Web"].Rows[i]["TotalVencido"].ToString().Trim(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_totaldemanda", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Cuota estimada Mensual Web"].Rows[i]["TotalDemanda"].ToString().Trim(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_totalcartera", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Cuota estimada Mensual Web"].Rows[i]["TotalCartera"].ToString().Trim(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_numerocreditosiece", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Cuota estimada Mensual Web"].Rows[i]["NumeroCreditosIece"].ToString().Trim(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_numerooperacionesexcluidas", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Cuota estimada Mensual Web"].Rows[i]["NumeroOperacionesExcluidas"].ToString().Trim(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Mantiene historial crediticio desde"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Mantiene historial crediticio desde"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_MANT_HISTO_CRED";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_titulo", OracleDbType.NVarchar2)).Value = ds.Tables["Mantiene historial crediticio desde"].Rows[i]["Titulo"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_primerafecha", OracleDbType.NVarchar2)).Value = ds.Tables["Mantiene historial crediticio desde"].Rows[i]["PrimeraFecha"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Identificador perfil riesgo directo desde 20051"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Identificador perfil riesgo directo desde 20051"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_IDEN_PER_RIESGO_DIR";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_indicador", OracleDbType.NVarchar2)).Value = ds.Tables["Identificador perfil riesgo directo desde 20051"].Rows[i]["Indicador"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_valor", OracleDbType.NVarchar2)).Value = ds.Tables["Identificador perfil riesgo directo desde 20051"].Rows[i]["Valor"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_fecha", OracleDbType.NVarchar2)).Value = ds.Tables["Identificador perfil riesgo directo desde 20051"].Rows[i]["Fecha"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Identificador perfil riesgo directo 6 meses2"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Identificador perfil riesgo directo 6 meses2"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_IDEN_PER_RIES_DIR_6M";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_indicador", OracleDbType.NVarchar2)).Value = ds.Tables["Identificador perfil riesgo directo 6 meses2"].Rows[i]["Indicador"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_valor", OracleDbType.NVarchar2)).Value = ds.Tables["Identificador perfil riesgo directo 6 meses2"].Rows[i]["Valor"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_fecha", OracleDbType.NVarchar2)).Value = ds.Tables["Identificador perfil riesgo directo 6 meses2"].Rows[i]["Fecha"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Recursivo deuda historica1"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Recursivo deuda historica1"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_DEUDA_HISTORICA";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_fechacorte", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo deuda historica1"].Rows[i]["FechaCorte"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_fechacorteparam", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo deuda historica1"].Rows[i]["FechaCorteParam"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_porvencer", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo deuda historica1"].Rows[i]["PorVencer"].ToString().Trim(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_nodevengaint", OracleDbType.Decimal)).Value = ds.Tables["Recursivo deuda historica1"].Rows[i]["NoDevengaInt"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_vencido0a1", OracleDbType.Decimal)).Value = ds.Tables["Recursivo deuda historica1"].Rows[i]["Vencido0a1"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_vencido1a2", OracleDbType.Decimal)).Value = ds.Tables["Recursivo deuda historica1"].Rows[i]["Vencido1a2"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_vencido2a3", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo deuda historica1"].Rows[i]["Vencido2a3"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_vencido3a6", OracleDbType.Decimal)).Value = ds.Tables["Recursivo deuda historica1"].Rows[i]["Vencido3a6"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_vencido6a9", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo deuda historica1"].Rows[i]["Vencido6a9"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_vencido9a12", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo deuda historica1"].Rows[i]["Vencido9a12"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_vencido12a24", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo deuda historica1"].Rows[i]["Vencido12a24"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_vencido24", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo deuda historica1"].Rows[i]["Vencido24"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_vencido36", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo deuda historica1"].Rows[i]["Vencido36"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_demandajudicial", OracleDbType.Decimal)).Value = ds.Tables["Recursivo deuda historica1"].Rows[i]["DemandaJudicial"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_carteracastigada", OracleDbType.Decimal)).Value = ds.Tables["Recursivo deuda historica1"].Rows[i]["CarteraCastigada"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_saldodeuda", OracleDbType.Decimal)).Value = ds.Tables["Recursivo deuda historica1"].Rows[i]["SaldoDeuda"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_tipodeudaparam", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo deuda historica1"].Rows[i]["tipoDeudaParam"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_GAR_PER_CODEU_OP_VI";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_tipodeudor", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows[i]["TipoDeudor"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_nombretitular", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows[i]["NombreTitular"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_identificaciontitular", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows[i]["IdentificacionTitular"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_numerooperacion", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows[i]["NumeroOperacion"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_institucion", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows[i]["Institucion"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_deudatotal", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows[i]["DeudaTotal"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_codigoinstitucionparam", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows[i]["CodigoInstitucionParam"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_operacionparam", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows[i]["OperacionParam"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_codigotipodeudorparam", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows[i]["CodigoTipoDeudorParam"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_tipodocumentotitularparam", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows[i]["TipoDocumentoTitularParam"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_numerodocumentotitularparam", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows[i]["NumeroDocumentoTitularParam"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_fechacorteparam", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Garantias personales codeudores operaciones vigentes"].Rows[i]["FechaCorteParam"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Garantias personales codeudores operaciones no vigentes"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Garantias personales codeudores operaciones no vigentes"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_GAR_PER_OPE_NO_VIG";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_tipodeudor", OracleDbType.NVarchar2)).Value = ds.Tables["Garantias personales codeudores operaciones no vigentes"].Rows[i]["TipoDeudor"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_fechaconcesion", OracleDbType.NVarchar2)).Value = ds.Tables["Garantias personales codeudores operaciones no vigentes"].Rows[i]["fechaconcesion"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_fechaeliminacin", OracleDbType.NVarchar2)).Value = ds.Tables["Garantias personales codeudores operaciones no vigentes"].Rows[i]["fechaeliminacin"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_numerodocumento", OracleDbType.NVarchar2)).Value = ds.Tables["Garantias personales codeudores operaciones no vigentes"].Rows[i]["numerodocumento"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_nombresujeto", OracleDbType.NVarchar2)).Value = ds.Tables["Garantias personales codeudores operaciones no vigentes"].Rows[i]["nombresujeto"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_institucion", OracleDbType.NVarchar2)).Value = ds.Tables["Garantias personales codeudores operaciones no vigentes"].Rows[i]["institucion"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_numerooperacion", OracleDbType.NVarchar2)).Value = ds.Tables["Garantias personales codeudores operaciones no vigentes"].Rows[i]["numerooperacion"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_valoroperacion", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Garantias personales codeudores operaciones no vigentes"].Rows[i]["valoroperacion"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_fechacancelacin", OracleDbType.NVarchar2)).Value = ds.Tables["Garantias personales codeudores operaciones no vigentes"].Rows[i]["fechacancelacin"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_fechacorteinv", OracleDbType.NVarchar2)).Value = ds.Tables["Garantias personales codeudores operaciones no vigentes"].Rows[i]["fechacorteinv"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Vinculaciones a Instituciones Financieras"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Vinculaciones a Instituciones Financieras"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_VIN_INS_FINAN";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigoinstitucioninv", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Vinculaciones a Instituciones Financieras"].Rows[i]["codigoinstitucioninv"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_institucion", OracleDbType.NVarchar2)).Value = ds.Tables["Vinculaciones a Instituciones Financieras"].Rows[i]["institucion"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_vinculacion", OracleDbType.NVarchar2)).Value = ds.Tables["Vinculaciones a Instituciones Financieras"].Rows[i]["vinculacion"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_causal", OracleDbType.NVarchar2)).Value = ds.Tables["Vinculaciones a Instituciones Financieras"].Rows[i]["causal"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Entidades que han consultado"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Entidades que han consultado"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_ENTIDADES_CONSULTA";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_nombrecliente", OracleDbType.NVarchar2)).Value = ds.Tables["Entidades que han consultado"].Rows[i]["NombreCliente"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_mes1", OracleDbType.NVarchar2)).Value = ds.Tables["Entidades que han consultado"].Rows[i]["Mes1"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_mes2", OracleDbType.NVarchar2)).Value = ds.Tables["Entidades que han consultado"].Rows[i]["Mes2"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_mes3", OracleDbType.NVarchar2)).Value = ds.Tables["Entidades que han consultado"].Rows[i]["Mes3"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_mes4", OracleDbType.NVarchar2)).Value = ds.Tables["Entidades que han consultado"].Rows[i]["Mes4"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_mes5", OracleDbType.NVarchar2)).Value = ds.Tables["Entidades que han consultado"].Rows[i]["Mes5"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_mes6", OracleDbType.NVarchar2)).Value = ds.Tables["Entidades que han consultado"].Rows[i]["Mes6"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_mes7", OracleDbType.NVarchar2)).Value = ds.Tables["Entidades que han consultado"].Rows[i]["Mes7"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_mes8", OracleDbType.NVarchar2)).Value = ds.Tables["Entidades que han consultado"].Rows[i]["Mes8"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_mes9", OracleDbType.NVarchar2)).Value = ds.Tables["Entidades que han consultado"].Rows[i]["Mes9"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_mes10", OracleDbType.NVarchar2)).Value = ds.Tables["Entidades que han consultado"].Rows[i]["Mes10"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_mes11", OracleDbType.NVarchar2)).Value = ds.Tables["Entidades que han consultado"].Rows[i]["Mes11"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_mes12", OracleDbType.NVarchar2)).Value = ds.Tables["Entidades que han consultado"].Rows[i]["Mes12"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_resaltadainv", OracleDbType.NVarchar2)).Value = ds.Tables["Entidades que han consultado"].Rows[i]["ResaltadaInv"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                /*
                if (ds.Tables["Factores que influyen ScoreV4"] != null)
                {
                    aux = 1;

                    if (ds.Tables["Factores que influyen ScoreV4"].Columns.Count == 7)
                    {
                        for (int i = 0; i < ds.Tables["Factores que influyen ScoreV4"].Rows.Count; i++)
                        {
                            myCMD = new OracleCommand();
                            myCMD.Connection = cn;
                            myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_FACT_INFL_SCOREV41";
                            myCMD.CommandType = CommandType.StoredProcedure;

                            myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                            myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                            myCMD.Parameters.Add(new OracleParameter("pv_segmento", OracleDbType.NVarchar2)).Value = ds.Tables["Factores que influyen ScoreV4"].Rows[i]["Segmento"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("pn_tiempodesdeprimercredito", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["TiempoDesdePrimerCredito"].ToString(), out sDecimal) ? sDecimal : 0);
                            myCMD.Parameters.Add(new OracleParameter("pn_diadeatraso", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["DiadeAtraso"].ToString(), out sDecimal) ? sDecimal : 0);
                            myCMD.Parameters.Add(new OracleParameter("pn_ratiodeudareciente", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["RatioDeudaReciente"].ToString(), out sDecimal) ? sDecimal : 0);
                            myCMD.Parameters.Add(new OracleParameter("pn_ratiodeudavencida", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["RatioDeudaVencida"].ToString(), out sDecimal) ? sDecimal : 0);
                            myCMD.Parameters.Add(new OracleParameter("pn_presenciaconsultas", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["PresenciaConsultas"].ToString(), out sDecimal) ? sDecimal : 0);
                            myCMD.Parameters.Add(new OracleParameter("pn_presenciamora", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["PresenciaMora"].ToString(), out sDecimal) ? sDecimal : 0);
                            myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                            OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                            paramter3.Direction = ParameterDirection.Output;

                            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                            sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                            if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                            {
                                myTrans.Rollback();
                                cn.Close();
                                return r;
                            }

                            aux++;
                        }
                    }

                    if (ds.Tables["Factores que influyen ScoreV4"].Columns.Count == 12)
                    {
                        for (int i = 0; i < ds.Tables["Factores que influyen ScoreV4"].Rows.Count; i++)
                        {
                            myCMD = new OracleCommand();
                            myCMD.Connection = cn;
                            myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_FACT_INFL_SCOREV42";
                            myCMD.CommandType = CommandType.StoredProcedure;

                            myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                            myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                            myCMD.Parameters.Add(new OracleParameter("pv_segmento", OracleDbType.NVarchar2)).Value = ds.Tables["Factores que influyen ScoreV4"].Rows[i]["Segmento"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("pn_cupotarjetacredito", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["CupoTarjetaCredito"].ToString(), out sDecimal) ? sDecimal : 0);
                            myCMD.Parameters.Add(new OracleParameter("pn_tiempodesdeprimercredito", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["TiempoDesdePrimerCredito"].ToString(), out sDecimal) ? sDecimal : 0);
                            myCMD.Parameters.Add(new OracleParameter("pn_utilizaciontc", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["UtilizacionTC"].ToString(), out sDecimal) ? sDecimal : 0);
                            myCMD.Parameters.Add(new OracleParameter("pn_deudatotal", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["DeudaTotal"].ToString(), out sDecimal) ? sDecimal : 0);
                            myCMD.Parameters.Add(new OracleParameter("pn_maximomontootrogado", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["MaximoMontoOtrogado"].ToString(), out sDecimal) ? sDecimal : 0);
                            myCMD.Parameters.Add(new OracleParameter("pn_diadeatraso", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["DiadeAtraso"].ToString(), out sDecimal) ? sDecimal : 0);
                            myCMD.Parameters.Add(new OracleParameter("pn_ratiodeudareciente", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["RatioDeudaReciente"].ToString(), out sDecimal) ? sDecimal : 0);
                            myCMD.Parameters.Add(new OracleParameter("pn_tiemposinoperaciones", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["TiempoSinOperaciones"].ToString(), out sDecimal) ? sDecimal : 0);
                            myCMD.Parameters.Add(new OracleParameter("pn_ratiodeudavencida", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["RatioDeudaVencida"].ToString(), out sDecimal) ? sDecimal : 0);
                            myCMD.Parameters.Add(new OracleParameter("pn_presenciaconsultas", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["PresenciaConsultas"].ToString(), out sDecimal) ? sDecimal : 0);
                            myCMD.Parameters.Add(new OracleParameter("pn_presenciamora", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["PresenciaMora"].ToString(), out sDecimal) ? sDecimal : 0);
                            myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                            OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                            paramter3.Direction = ParameterDirection.Output;

                            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                            sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                            if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                            {
                                myTrans.Rollback();
                                cn.Close();
                                return r;
                            }

                            aux++;
                        }
                    }

                    if (ds.Tables["Factores que influyen ScoreV4"].Columns.Count == 11)
                    {
                        for (int i = 0; i < ds.Tables["Factores que influyen ScoreV4"].Rows.Count; i++)
                        {
                            myCMD = new OracleCommand();
                            myCMD.Connection = cn;
                            myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_FACT_INFL_SCOREV43";
                            myCMD.CommandType = CommandType.StoredProcedure;

                            myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                            myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                            myCMD.Parameters.Add(new OracleParameter("pv_segmento", OracleDbType.NVarchar2)).Value = ds.Tables["Factores que influyen ScoreV4"].Rows[i]["Segmento"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("pn_tiempodesdeprimercredito", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["TiempoDesdePrimerCredito"].ToString(), out sDecimal) ? sDecimal : 0);
                            myCMD.Parameters.Add(new OracleParameter("pn_cantidadoperacionessinmora", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["CantidadOperacionessinMora"].ToString(), out sDecimal) ? sDecimal : 0);
                            myCMD.Parameters.Add(new OracleParameter("pn_presenciacreditoshipoteca", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["PresenciaCreditosHipotecarios"].ToString(), out sDecimal) ? sDecimal : 0);
                            myCMD.Parameters.Add(new OracleParameter("pv_nivelriesgo", OracleDbType.NVarchar2)).Value = ds.Tables["Factores que influyen ScoreV4"].Rows[i]["NivelRiesgo"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("pn_ratiodeudareciente", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["RatioDeudaReciente"].ToString(), out sDecimal) ? sDecimal : 0);
                            myCMD.Parameters.Add(new OracleParameter("pn_valordeudasvencidas", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["Valordeudasvencidas"].ToString(), out sDecimal) ? sDecimal : 0);
                            myCMD.Parameters.Add(new OracleParameter("pn_diasatraso", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["Diasatraso"].ToString(), out sDecimal) ? sDecimal : 0);
                            myCMD.Parameters.Add(new OracleParameter("pn_presenciaconsultas", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["Presenciaconsultas"].ToString(), out sDecimal) ? sDecimal : 0);
                            myCMD.Parameters.Add(new OracleParameter("pn_presenciamora", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["PresenciaMora"].ToString(), out sDecimal) ? sDecimal : 0);
                            myCMD.Parameters.Add(new OracleParameter("pn_presenciadeudacastodemanda", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["PresenciaDeudaCastigadaoDemanda"].ToString(), out sDecimal) ? sDecimal : 0);
                            myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                            OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                            paramter3.Direction = ParameterDirection.Output;

                            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                            sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                            if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                            {
                                myTrans.Rollback();
                                cn.Close();
                                return r;
                            }

                            aux++;
                        }
                    }

                    if (ds.Tables["Factores que influyen ScoreV4"].Columns.Count == 8)
                    {
                        for (int i = 0; i < ds.Tables["Factores que influyen ScoreV4"].Rows.Count; i++)
                        {
                            myCMD = new OracleCommand();
                            myCMD.Connection = cn;
                            myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_FACT_INFL_SCOREV44";
                            myCMD.CommandType = CommandType.StoredProcedure;

                            myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                            myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                            myCMD.Parameters.Add(new OracleParameter("pv_segmento", OracleDbType.NVarchar2)).Value = ds.Tables["Factores que influyen ScoreV4"].Rows[i]["Segmento"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("pn_tiempodesdeprimercredito", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["TiempoDesdePrimerCredito"].ToString(), out sDecimal) ? sDecimal : 0);
                            myCMD.Parameters.Add(new OracleParameter("pn_cantidadoperacionessinmora", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["CantidadOperacionessinMora"].ToString(), out sDecimal) ? sDecimal : 0);
                            myCMD.Parameters.Add(new OracleParameter("pn_diasatraso", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["Diasatraso"].ToString(), out sDecimal) ? sDecimal : 0);
                            myCMD.Parameters.Add(new OracleParameter("pn_cantidadoperacionesconmora", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["CantidadOperacionesconMora"].ToString(), out sDecimal) ? sDecimal : 0);
                            myCMD.Parameters.Add(new OracleParameter("pn_valordeudasvencidas", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["Valordeudasvencidas"].ToString(), out sDecimal) ? sDecimal : 0);
                            myCMD.Parameters.Add(new OracleParameter("pn_valordeudascastdasdemajudi", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["Valordeudascastigadasdemandajudicial"].ToString(), out sDecimal) ? sDecimal : 0);
                            myCMD.Parameters.Add(new OracleParameter("pn_presenciamora", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Factores que influyen ScoreV4"].Rows[i]["PresenciaMora"].ToString(), out sDecimal) ? sDecimal : 0);
                            myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                            OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                            paramter3.Direction = ParameterDirection.Output;

                            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                            sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                            if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                            {
                                myTrans.Rollback();
                                cn.Close();
                                return r;
                            }

                            aux++;
                        }
                    }
                }


                if (ds.Tables["Informacion SRI 360"] != null)
                {
                    aux = 1;

                    for (int i = 0; i < ds.Tables["Informacion SRI 360"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_INFO_EMPRESA_360";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_nombre", OracleDbType.NVarchar2)).Value = ds.Tables["Informacion SRI 360"].Rows[i]["Nombre"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_actividad", OracleDbType.NVarchar2)).Value = ds.Tables["Informacion SRI 360"].Rows[i]["Actividad"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_ruc", OracleDbType.NVarchar2)).Value = ds.Tables["Informacion SRI 360"].Rows[i]["RUC"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_direccion", OracleDbType.NVarchar2)).Value = ds.Tables["Informacion SRI 360"].Rows[i]["Direccion"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_estadocontribuyente", OracleDbType.NVarchar2)).Value = ds.Tables["Informacion SRI 360"].Rows[i]["estadoContribuyente"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_clasecontribuyente", OracleDbType.NVarchar2)).Value = ds.Tables["Informacion SRI 360"].Rows[i]["claseContribuyente"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_codigociiu", OracleDbType.NVarchar2)).Value = ds.Tables["Informacion SRI 360"].Rows[i]["codigoCiiu"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_fechainicioactividades", OracleDbType.NVarchar2)).Value = ds.Tables["Informacion SRI 360"].Rows[i]["fechaInicioActividades"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_fechasuspensiondefinitiva", OracleDbType.NVarchar2)).Value = ds.Tables["Informacion SRI 360"].Rows[i]["fechaSuspensionDefinitiva"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_numeroestablecimiento", OracleDbType.NVarchar2)).Value = ds.Tables["Informacion SRI 360"].Rows[i]["numeroEstablecimiento"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_obligado", OracleDbType.NVarchar2)).Value = ds.Tables["Informacion SRI 360"].Rows[i]["obligado"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_nombrefantasiacomercial", OracleDbType.NVarchar2)).Value = ds.Tables["Informacion SRI 360"].Rows[i]["nombreFantasiaComercial"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.NVarchar2)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }


                if (ds.Tables["Datos Resumen Informe 360"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Datos Resumen Informe 360"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_RESUMEN_INFO_360";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pn_montototalopeimpagos", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Datos Resumen Informe 360"].Rows[i]["montototalopeimpagos"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_numtotalopeimpagos", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Datos Resumen Informe 360"].Rows[i]["numtotalopeimpagos"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_tipo", OracleDbType.NVarchar2)).Value = ds.Tables["Datos Resumen Informe 360"].Rows[i]["tipo"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Indicador COVID0"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Indicador COVID0"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_INDICADOR_COVID0";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_fecha", OracleDbType.NVarchar2)).Value = ds.Tables["Indicador COVID0"].Rows[i]["Fecha"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_escenario1", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Indicador COVID0"].Rows[i]["Escenario1"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_income_predictor", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Indicador COVID0"].Rows[i]["Income Predictor"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_cuota_financiera", OracleDbType.NVarchar2)).Value = ds.Tables["Indicador COVID0"].Rows[i]["Cuota Financiera"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_indicador_covid", OracleDbType.NVarchar2)).Value = ds.Tables["Indicador COVID0"].Rows[i]["Indicador Covid"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Historico Score 360"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Historico Score 360"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_HISTORICO_SCORE_360";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_retroactivo", OracleDbType.NVarchar2)).Value = ds.Tables["Historico Score 360"].Rows[i]["Retroactivo"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_score", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Historico Score 360"].Rows[i]["Score"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_gmin", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Historico Score 360"].Rows[i]["Gmin"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_gmax", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Historico Score 360"].Rows[i]["Gmax"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_ymin", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Historico Score 360"].Rows[i]["Ymin"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_ymax", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Historico Score 360"].Rows[i]["Ymax"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_rmin", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Historico Score 360"].Rows[i]["Rmin"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_rmax", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Historico Score 360"].Rows[i]["Rmax"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Historico Endeudamiento Financiero 360"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Historico Endeudamiento Financiero 360"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_HISTO_ENDE_FINAN";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_retroactivo", OracleDbType.NVarchar2)).Value = ds.Tables["Historico Endeudamiento Financiero 360"].Rows[i]["Retroactivo"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_saldototal", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Historico Endeudamiento Financiero 360"].Rows[i]["SaldoTotal"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Historico Vencidos Financiero 360"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Historico Vencidos Financiero 360"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_HISTO_VENCIDOS_FINAN";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_retroactivo", OracleDbType.NVarchar2)).Value = ds.Tables["Historico Vencidos Financiero 360"].Rows[i]["Retroactivo"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_saldovencido", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Historico Vencidos Financiero 360"].Rows[i]["SaldoVencido"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Historico Acreedores 360"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Historico Acreedores 360"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_HISTO_ACREEDORES";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_retroactivo", OracleDbType.NVarchar2)).Value = ds.Tables["Historico Acreedores 360"].Rows[i]["Retroactivo"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_acredores", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Historico Acreedores 360"].Rows[i]["Acredores"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Historico Endeudamiento Comercial 360"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Historico Endeudamiento Comercial 360"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_HISTO_ENDE_COMERCIAL";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_retroactivo", OracleDbType.NVarchar2)).Value = ds.Tables["Historico Endeudamiento Comercial 360"].Rows[i]["Retroactivo"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_saldototal", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Historico Endeudamiento Comercial 360"].Rows[i]["SaldoTotal"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Historico Vencidos Comercial 360"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Historico Vencidos Comercial 360"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_HISTO_VEN_COMERCIAL";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_retroactivo", OracleDbType.NVarchar2)).Value = ds.Tables["Historico Vencidos Comercial 360"].Rows[i]["Retroactivo"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_saldovencido", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Historico Vencidos Comercial 360"].Rows[i]["SaldoVencido"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Historico Cuota Estimada 360"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Historico Cuota Estimada 360"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_HISTO_CUOTA_ESTIMADA";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pn_orden", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Historico Cuota Estimada 360"].Rows[i]["Orden"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_retroactivo", OracleDbType.NVarchar2)).Value = ds.Tables["Historico Cuota Estimada 360"].Rows[i]["Retroactivo"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_cuotamensual", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Historico Cuota Estimada 360"].Rows[i]["CuotaMensual"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                

                if (ds.Tables["Resumen Protestos y Morosidades 360"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Resumen Protestos y Morosidades 360"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_RESU_PRO_MOROSIDAD";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pn_morosidades", OracleDbType.NVarchar2)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Resumen Protestos y Morosidades 360"].Rows[i]["Morosidades"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_protestos", OracleDbType.NVarchar2)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Resumen Protestos y Morosidades 360"].Rows[i]["Protestos"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_montototalmorosidades", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Resumen Protestos y Morosidades 360"].Rows[i]["MontoTotalMorosidades"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_totalnumerooperaciones", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Resumen Protestos y Morosidades 360"].Rows[i]["TotalNumeroOperaciones"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Grafico evolucion total y vencida2"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Grafico evolucion total y vencida2"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_GRAFICO_EVO_TOT_VEN";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pn_mesesatrasparam", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Grafico evolucion total y vencida2"].Rows[i]["MesesAtrasParam"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_tipodeudaparam", OracleDbType.NVarchar2)).Value = ds.Tables["Grafico evolucion total y vencida2"].Rows[i]["TipoDeudaParam"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_tienedatos", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Grafico evolucion total y vencida2"].Rows[i]["TieneDatos"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_nombrereporte", OracleDbType.NVarchar2)).Value = ds.Tables["Grafico evolucion total y vencida2"].Rows[i]["NombreReporte"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_nombretipodeudorinv", OracleDbType.NVarchar2)).Value = ds.Tables["Grafico evolucion total y vencida2"].Rows[i]["nombreTipoDeudorInv"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["WSO Graficar Evolucion Deuda"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["WSO Graficar Evolucion Deuda"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_WSO_GRAFICAR_EVO_DEU";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_fechacorte", OracleDbType.NVarchar2)).Value = ds.Tables["WSO Graficar Evolucion Deuda"].Rows[i]["FechaCorte"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_total", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["WSO Graficar Evolucion Deuda"].Rows[i]["Total"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_vencidos", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["WSO Graficar Evolucion Deuda"].Rows[i]["Vencidos"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["DetalleDeudaActualReportadaSBS360"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["DetalleDeudaActualReportadaSBS360"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_DET_DEU_ACT_REP_SBS";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_institucion", OracleDbType.NVarchar2)).Value = ds.Tables["DetalleDeudaActualReportadaSBS360"].Rows[i]["Institucion"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_fecha_de_corte", OracleDbType.NVarchar2)).Value = ds.Tables["DetalleDeudaActualReportadaSBS360"].Rows[i]["Fecha de Corte"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_tipo_riesgo", OracleDbType.NVarchar2)).Value = ds.Tables["DetalleDeudaActualReportadaSBS360"].Rows[i]["Tipo Riesgo"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_tipo_credito", OracleDbType.NVarchar2)).Value = ds.Tables["DetalleDeudaActualReportadaSBS360"].Rows[i]["Tipo Credito"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_cupo_monto_original", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaSBS360"].Rows[i]["Cupo / Monto Original"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_fecha_apertura", OracleDbType.NVarchar2)).Value = ds.Tables["DetalleDeudaActualReportadaSBS360"].Rows[i]["Fecha de Apertura"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_fecha_vencimiento", OracleDbType.NVarchar2)).Value = ds.Tables["DetalleDeudaActualReportadaSBS360"].Rows[i]["Fecha de Vencimiento"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_calif_propia", OracleDbType.NVarchar2)).Value = ds.Tables["DetalleDeudaActualReportadaSBS360"].Rows[i]["Calif. Propia"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_total_vencer", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaSBS360"].Rows[i]["Total Vencer"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_ndi", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaSBS360"].Rows[i]["NDI"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_total_vencido", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaSBS360"].Rows[i]["Total Vencido"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_dem_jud", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaSBS360"].Rows[i]["Dem. Jud."].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_cart_cast", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaSBS360"].Rows[i]["Cart. Cast."].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_saldo_deuda", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaSBS360"].Rows[i]["Saldo Deuda"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_cuota_mensual", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaSBS360"].Rows[i]["Cuota Mensual"].ToString(), out sDecimal) ? sDecimal : 0);

                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["DetalleDeudaActualReportadaRFR360"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["DetalleDeudaActualReportadaRFR360"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_DET_DEU_ACT_REP_RFR";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_institucion", OracleDbType.NVarchar2)).Value = ds.Tables["DetalleDeudaActualReportadaRFR360"].Rows[i]["Institución"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_fecha_de_corte", OracleDbType.NVarchar2)).Value = ds.Tables["DetalleDeudaActualReportadaRFR360"].Rows[i]["Fecha de Corte"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_tipo_riesgo", OracleDbType.NVarchar2)).Value = ds.Tables["DetalleDeudaActualReportadaRFR360"].Rows[i]["Tipo Riesgo"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_tipo_credito", OracleDbType.NVarchar2)).Value = ds.Tables["DetalleDeudaActualReportadaRFR360"].Rows[i]["Tipo Crédito"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_cupo_monto_original", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaRFR360"].Rows[i]["Cupo / Monto Original"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_fecha_apertura", OracleDbType.NVarchar2)).Value = ds.Tables["DetalleDeudaActualReportadaRFR360"].Rows[i]["Fecha de Apertura"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_fecha_vencimiento", OracleDbType.NVarchar2)).Value = ds.Tables["DetalleDeudaActualReportadaRFR360"].Rows[i]["Fecha de Vencimiento"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_calif_propia", OracleDbType.NVarchar2)).Value = ds.Tables["DetalleDeudaActualReportadaRFR360"].Rows[i]["Calif. Propia"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_total_vencer", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaRFR360"].Rows[i]["Total Vencer"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_ndi", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaRFR360"].Rows[i]["NDI"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_total_vencido", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaRFR360"].Rows[i]["Total Vencido"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_dem_jud", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaRFR360"].Rows[i]["Dem. Jud."].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_cart_cast", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaRFR360"].Rows[i]["Cart. Cast"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_saldo_deuda", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaRFR360"].Rows[i]["Saldo Deuda"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_cuota_mensual", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["DetalleDeudaActualReportadaRFR360"].Rows[i]["Cuota Mensual"].ToString(), out sDecimal) ? sDecimal : 0);

                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_DET_DISTRIB_ENDE";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_fechacorte", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["FechaCorte"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_fechacorteparam", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["FechaCorteParam"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_codigoinstitucionparam", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["CodigoInstitucionParam"].ToString().Trim(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_institucion", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["Institucion"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_tipocreditoparam", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["TipoCreditoParam"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_tipocredito", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["TipoCredito"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_saldodeuda", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["SaldoDeuda"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_demandajudicial", OracleDbType.Decimal)).Value = ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["DemandaJudicial"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_carteracastigada", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["CarteraCastigada"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_titular", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["Titular"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_garante", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["Garante"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_codeudor", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["Codeudor"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_tarjetacredito", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["TarjetaCredito"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_acuerdoconcordatorio", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["AcuerdoConcordatorio"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_detalle", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["Detalle"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_resaltadainv", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["ResaltadaInv"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_opcion", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["Opcion"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_opcionparam", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Detalle distribucion endeudamiento Educativo 3600"].Rows[i]["OpcionParam"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Recursivo Composicion estructura de vencimiento"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Recursivo Composicion estructura de vencimiento"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_COMP_RESTUC_VEN";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_fechacorte", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Composicion estructura de vencimiento"].Rows[i]["fechacorte"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_institucion", OracleDbType.NVarchar2)).Value = ds.Tables["Recursivo Composicion estructura de vencimiento"].Rows[i]["Institucion"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_porvencer", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Composicion estructura de vencimiento"].Rows[i]["porvencer"].ToString().Trim(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_vencido", OracleDbType.Decimal)).Value = ds.Tables["Recursivo Composicion estructura de vencimiento"].Rows[i]["vencido"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_nodevengaint", OracleDbType.Decimal)).Value = ds.Tables["Recursivo Composicion estructura de vencimiento"].Rows[i]["nodevengaint"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_saldodeuda", OracleDbType.Decimal)).Value = ds.Tables["Recursivo Composicion estructura de vencimiento"].Rows[i]["saldodeuda"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_demandajudicial", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Composicion estructura de vencimiento"].Rows[i]["demandajudicial"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_carteracastigada", OracleDbType.Decimal)).Value = ds.Tables["Recursivo Composicion estructura de vencimiento"].Rows[i]["carteracastigada"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_codigoinstitucionparam", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Composicion estructura de vencimiento"].Rows[i]["codigoinstitucionparam"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_acuerdoconcordatorio", OracleDbType.NVarchar2)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Composicion estructura de vencimiento"].Rows[i]["acuerdoconcordatorio"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_institucionparam", OracleDbType.NVarchar2)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Recursivo Composicion estructura de vencimiento"].Rows[i]["institucionparam"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Creditos otorgados 12 ultimos meses"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Creditos otorgados 12 ultimos meses"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_CRED_OT_ULT_12_MESES";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_codigoinstitucioninv", OracleDbType.NVarchar2)).Value = ds.Tables["Creditos otorgados 12 ultimos meses"].Rows[i]["codigoinstitucioninv"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_institucion", OracleDbType.NVarchar2)).Value = ds.Tables["Creditos otorgados 12 ultimos meses"].Rows[i]["institucion"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_estadooperacion", OracleDbType.NVarchar2)).Value = ds.Tables["Creditos otorgados 12 ultimos meses"].Rows[i]["estadooperacion"].ToString().Trim();
                        myCMD.Parameters.Add(new OracleParameter("pv_tipocredito", OracleDbType.NVarchar2)).Value = ds.Tables["Creditos otorgados 12 ultimos meses"].Rows[i]["tipocredito"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_valoroperacion", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Creditos otorgados 12 ultimos meses"].Rows[i]["valoroperacion"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_titular", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Creditos otorgados 12 ultimos meses"].Rows[i]["titular"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_codeudor", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Creditos otorgados 12 ultimos meses"].Rows[i]["codeudor"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_garante", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Creditos otorgados 12 ultimos meses"].Rows[i]["garante"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_fechaconcesion", OracleDbType.NVarchar2)).Value = ds.Tables["Creditos otorgados 12 ultimos meses"].Rows[i]["fechaconcesion"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_fechavencimiento", OracleDbType.NVarchar2)).Value = ds.Tables["Creditos otorgados 12 ultimos meses"].Rows[i]["fechavencimiento"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_codestadoopinv", OracleDbType.NVarchar2)).Value = ds.Tables["Creditos otorgados 12 ultimos meses"].Rows[i]["codestadoopinv"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_codtipocreditoinv", OracleDbType.NVarchar2)).Value = ds.Tables["Creditos otorgados 12 ultimos meses"].Rows[i]["codtipocreditoinv"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_codtipodeudorinv", OracleDbType.NVarchar2)).Value = ds.Tables["Creditos otorgados 12 ultimos meses"].Rows[i]["codtipodeudorinv"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_codcalificacioninv", OracleDbType.NVarchar2)).Value = ds.Tables["Creditos otorgados 12 ultimos meses"].Rows[i]["codcalificacioninv"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Analisis de Saldos por Vencer 360"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Analisis de Saldos por Vencer 360"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_ANALISIS_SALDOS_VEN";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_periodooperacion", OracleDbType.NVarchar2)).Value = ds.Tables["Analisis de Saldos por Vencer 360"].Rows[i]["PeriodoOperacion"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_cantidadoperaciones", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis de Saldos por Vencer 360"].Rows[i]["CantidadOperaciones"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_saldosxvencer", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis de Saldos por Vencer 360"].Rows[i]["SaldosXVencer"].ToString().Trim(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                //--GOLD
                if (ds.Tables["Evolucion Historica y Dist Endeudamiento SICOM"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Evolucion Historica y Dist Endeudamiento SICOM"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_G_CENTRAL_SICOM";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_fechacorte", OracleDbType.NVarchar2)).Value = ds.Tables["Evolucion Historica y Dist Endeudamiento SICOM"].Rows[i]["FechaCorte"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_nom_institucion", OracleDbType.NVarchar2)).Value = ds.Tables["Evolucion Historica y Dist Endeudamiento SICOM"].Rows[i]["NOM_INSTITUCION"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_tipo_deudor", OracleDbType.NVarchar2)).Value = ds.Tables["Evolucion Historica y Dist Endeudamiento SICOM"].Rows[i]["TIPO_DEUDOR"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_val_x_vencer", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Evolucion Historica y Dist Endeudamiento SICOM"].Rows[i]["VAL_X_VENCER"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_val_vencido", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Evolucion Historica y Dist Endeudamiento SICOM"].Rows[i]["VAL_VENCIDO"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_val_ndi", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Evolucion Historica y Dist Endeudamiento SICOM"].Rows[i]["VAL_NDI"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_val_dem_judicial", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Evolucion Historica y Dist Endeudamiento SICOM"].Rows[i]["VAL_DEM_JUDICIAL"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_val_cart_castigada", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Evolucion Historica y Dist Endeudamiento SICOM"].Rows[i]["VAL_CART_CASTIGADA"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_num_dias_ven_act", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Evolucion Historica y Dist Endeudamiento SICOM"].Rows[i]["NUM_DIAS_VENCIDO_ACTUALIZADO"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Evolucion Historica y Dist Endeudamiento RFR"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Evolucion Historica y Dist Endeudamiento RFR"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_EVO_HISTO_DIS_RFR";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_fechacorte", OracleDbType.NVarchar2)).Value = ds.Tables["Evolucion Historica y Dist Endeudamiento RFR"].Rows[i]["FechaCorte"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_nom_institucion", OracleDbType.NVarchar2)).Value = ds.Tables["Evolucion Historica y Dist Endeudamiento RFR"].Rows[i]["NOM_INSTITUCION"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_nom_tipo_cred", OracleDbType.NVarchar2)).Value = ds.Tables["Evolucion Historica y Dist Endeudamiento RFR"].Rows[i]["NOM_TIPO_CRED"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_tipo_deudor", OracleDbType.NVarchar2)).Value = ds.Tables["Evolucion Historica y Dist Endeudamiento RFR"].Rows[i]["TIPO_DEUDOR"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_cod_calificacion_origen", OracleDbType.NVarchar2)).Value = ds.Tables["Evolucion Historica y Dist Endeudamiento RFR"].Rows[i]["COD_CALIFICACION_ORIGEN"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_val_x_vencer", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Evolucion Historica y Dist Endeudamiento RFR"].Rows[i]["VAL_X_VENCER"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_val_vencido", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Evolucion Historica y Dist Endeudamiento RFR"].Rows[i]["VAL_VENCIDO"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_val_ndi", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Evolucion Historica y Dist Endeudamiento RFR"].Rows[i]["VAL_NDI"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_val_dem_judicial", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Evolucion Historica y Dist Endeudamiento RFR"].Rows[i]["VAL_DEM_JUDICIAL"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_val_cart_castigada", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Evolucion Historica y Dist Endeudamiento RFR"].Rows[i]["VAL_CART_CASTIGADA"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_num_dias_ven_act", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Evolucion Historica y Dist Endeudamiento RFR"].Rows[i]["NUM_DIAS_VENCIDO_ACTUALIZADO"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Analisis detalle del vencido"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Analisis detalle del vencido"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_ANALISIS_DET_VEN";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_fechacorte", OracleDbType.NVarchar2)).Value = ds.Tables["Analisis detalle del vencido"].Rows[i]["fechacorte"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_codigoinstitucioninv", OracleDbType.NVarchar2)).Value = ds.Tables["Analisis detalle del vencido"].Rows[i]["codigoinstitucioninv"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_institucion", OracleDbType.NVarchar2)).Value = ds.Tables["Analisis detalle del vencido"].Rows[i]["institucion"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_vencido0a1", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis detalle del vencido"].Rows[i]["vencido0a1"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_vencido1a2", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis detalle del vencido"].Rows[i]["vencido1a2"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_vencido2a3", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis detalle del vencido"].Rows[i]["vencido2a3"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_vencido3a6", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis detalle del vencido"].Rows[i]["vencido3a6"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_vencido6a9", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis detalle del vencido"].Rows[i]["vencido6a9"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_vencido9a12", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis detalle del vencido"].Rows[i]["vencido9a12"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_vencido12a24", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis detalle del vencido"].Rows[i]["vencido12a24"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_vencido24a36", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis detalle del vencido"].Rows[i]["vencido24a36"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_vencido36", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis detalle del vencido"].Rows[i]["vencido36"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_demandajudicial", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis detalle del vencido"].Rows[i]["demandajudicial"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_carteracastigada", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis detalle del vencido"].Rows[i]["carteracastigada"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_nodevengainteresesinv", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis detalle del vencido"].Rows[i]["nodevengainteresesinv"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_totalvencidoinv", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Analisis detalle del vencido"].Rows[i]["totalvencidoinv"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_acuerdoconcordato", OracleDbType.NVarchar2)).Value = ds.Tables["Analisis detalle del vencido"].Rows[i]["acuerdoconcordato"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Tarjetas de credito anuladas por mal manejo"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Tarjetas de credito anuladas por mal manejo"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_T_ANU_MAL_MANEJO";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pv_institucion", OracleDbType.NVarchar2)).Value = ds.Tables["Tarjetas de credito anuladas por mal manejo"].Rows[i]["Institucion"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_fechacorte", OracleDbType.NVarchar2)).Value = ds.Tables["Tarjetas de credito anuladas por mal manejo"].Rows[i]["fechacorte"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }

                if (ds.Tables["Ultimas 10 operaciones canceladas"] != null)
                {
                    aux = 1;
                    for (int i = 0; i < ds.Tables["Ultimas 10 operaciones canceladas"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX_360.P_GUARDAR_ULT_OP_CANCELADAS";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIdCodigoConsulta;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_id_consultada", OracleDbType.NVarchar2)).Value = sNumeroIDConsultada;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigoinstitucioninv", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Ultimas 10 operaciones canceladas"].Rows[i]["codigoinstitucioninv"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_institucion", OracleDbType.NVarchar2)).Value = ds.Tables["Ultimas 10 operaciones canceladas"].Rows[i]["institucion"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_numerooperaciones", OracleDbType.NVarchar2)).Value = ds.Tables["Ultimas 10 operaciones canceladas"].Rows[i]["numerooperaciones"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_valororiginal", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(ds.Tables["Ultimas 10 operaciones canceladas"].Rows[i]["valororiginal"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_codformacancelinv", OracleDbType.NVarchar2)).Value = ds.Tables["Ultimas 10 operaciones canceladas"].Rows[i]["codformacancelacioninv"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_formacancelacion", OracleDbType.NVarchar2)).Value = ds.Tables["Ultimas 10 operaciones canceladas"].Rows[i]["formacancelacion"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_fechacancelacion", OracleDbType.NVarchar2)).Value = ds.Tables["Ultimas 10 operaciones canceladas"].Rows[i]["fechacancelacion"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }
                */
                myTrans.Commit();
                cn.Close();
                return r;
            }
            catch (Exception ex)
            {
                r = false;
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                sError = "Exception : " + ex.Message + " linea: " + linea;

                myTrans.Rollback();
                cn.Close();
                return r;
            }
        }

        //---29/03/2022
        //--Equifax/EquiConsultaEquifax.aspx
        public DataSet reporteEquifaxTC(string sIDCodigoConsuta, string sCedulaConsulta, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_EQUIFAX_360.P_REPORTE_EQUIFAX360", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_id_codigo_consulta", OracleDbType.Decimal)).Value = sIDCodigoConsuta;
            myCMD.Parameters.Add(new OracleParameter("pv_cedula_consulta", OracleDbType.NVarchar2)).Value = sCedulaConsulta;

            myCMD.Parameters.Add("C_ID_CONSULTADA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_SCORE_V4", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_RESU_SEG", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_RESU_POLITICAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DET_TARJ", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError1.Value.ToString();

            return dt;
        }

        //---Obtiena la trama consulta a EQUIFAX
        public DataSet ObtieneTramaEquifax (string sCedula, string sCodigoSocio, out string sError)
        {
            OracleCommand myCMD = new OracleCommand();
            myCMD.Connection = cn;
            myCMD.CommandText = @"SELECT
                                    *
                                FROM
                                    coopcrea.eq360_tramas_consultas
                                WHERE
                                        numero_id_consultada = :CEDULA
                                    AND codigo_socio = :CODIGO_SOCIO
                                    AND estado = 1";

            myCMD.CommandType = CommandType.Text;
            myCMD.Parameters.Add("CEDULA", sCedula);
            myCMD.Parameters.Add("CODIGO_SOCIO", sCodigoSocio);

            return DevolverDataSet(myCMD, out sError);
        }

    }
}
