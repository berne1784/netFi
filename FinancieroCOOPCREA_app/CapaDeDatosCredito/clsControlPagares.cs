using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
using CapaDatosObjetos;
using CapaDeDatos;

namespace CapaDeDatosCredito
{
    public class clsControlPagares : clsConectar
    {
        public clsControlPagares(objGeneral obj)
            : base(obj)
        { }

        public DataSet CargaP_LISTA_PAGARES(string sCodigoEmpresa, string sCodigoSucursal, string sFechaIncial, string sFechaFinal, string sCodigoSocioInicial, string sCodigoSocioFinal,
                                             out string sPvError, out string sMensaje, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONTROL_PAGARE.P_LISTA_PAGARES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_ini", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIncial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_fin", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pn_socio_inicial", OracleDbType.Decimal)).Value = sCodigoSocioInicial;
            myCMD.Parameters.Add(new OracleParameter("pn_socio_final", OracleDbType.Decimal)).Value = sCodigoSocioFinal;
            OracleParameter paramter0 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter0.Direction = ParameterDirection.Output;
            OracleParameter paramter1 = myCMD.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_LISTADO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            DataSet ds = DevolverDataSet(myCMD, out sError);
            sPvError = paramter0.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter0.Value.ToString();
            sMensaje = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            return ds;
        }

        public DataSet CargaP_CONSULTA_PAGARES(string sCodigoEmpresa, string sCodigoSucursal, string sCodigoEstado, string sCodigoRol, string sFechaIncial, string sFechaFinal, string sCodigoSocioInicial, string sCodigoSocioFinal,
                                      string sNumcredito, string sCredReprog, out string sPvError, out string sMensaje, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONTROL_PAGARE.P_CONSULTA_PAGARES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_rol", OracleDbType.NVarchar2)).Value = sCodigoRol;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_estado", OracleDbType.NVarchar2)).Value = sCodigoEstado;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_ini", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIncial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_fin", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pn_socio_inicial", OracleDbType.Decimal)).Value = sCodigoSocioInicial;
            myCMD.Parameters.Add(new OracleParameter("pn_socio_final", OracleDbType.Decimal)).Value = sCodigoSocioFinal;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = sNumcredito;
            myCMD.Parameters.Add(new OracleParameter("pn_cred_reprogramado", OracleDbType.Decimal)).Value = sCredReprog;
            OracleParameter paramter0 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter0.Direction = ParameterDirection.Output;
            OracleParameter paramter1 = myCMD.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_LISTADO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            DataSet ds = DevolverDataSet(myCMD, out sError);
            sPvError = Convert.ToString(paramter0.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter0.Value);
            sMensaje = Convert.ToString(paramter1.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter1.Value);
            return ds;
        }

        public DataSet CargaP_CONSULTA_PAGARES_COB_ADM(string sCodigoEmpresa, string sCodigoSucursal, string sCodigoEstado, string sCodigoRol, string sFechaIncial, string sFechaFinal, string sCodigoSocioInicial, string sCodigoSocioFinal,
                                     out string sPvError, out string sMensaje, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONTROL_PAGARE.P_CONS_PAGARES_COB_ADM", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_rol", OracleDbType.NVarchar2)).Value = sCodigoRol;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_estado", OracleDbType.NVarchar2)).Value = sCodigoEstado;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_ini", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIncial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_fin", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pn_socio_inicial", OracleDbType.Decimal)).Value = sCodigoSocioInicial;
            myCMD.Parameters.Add(new OracleParameter("pn_socio_final", OracleDbType.Decimal)).Value = sCodigoSocioFinal;
            OracleParameter paramter0 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter0.Direction = ParameterDirection.Output;
            OracleParameter paramter1 = myCMD.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_LISTADO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            DataSet ds = DevolverDataSet(myCMD, out sError);
            sPvError = Convert.ToString(paramter0.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter0.Value);
            sMensaje = Convert.ToString(paramter1.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter1.Value);
            return ds;
        }

        //***Control Pagare
        //--07/12/2020--
        //--Credito/controlpagares.aspx
        public DataSet ConsultaEstadoProcesosPagare(string sTipoConsulta, string sCodigoRol, string sCodigoEstado, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONTROL_PAGARE.P_CONSULTA_ESTADOS_PAGARES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_consulta", OracleDbType.NVarchar2)).Value = sTipoConsulta;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_rol", OracleDbType.NVarchar2)).Value = sCodigoRol;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_estado", OracleDbType.NVarchar2)).Value = sCodigoEstado;

            myCMD.Parameters.Add("C_CONSULTAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //08/12/2020
        //******Credito/controlpagares.aspx
        public Boolean GuardarPagareActas(string sCodigoEstado, string sObservaciones, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia,
                                  string sCodigoUsuario, string sCodigoMaquina, string sCodigoRol, string sInputSecuenciaPagara, string sInputNumeroActa, string sAgenRecibe,
                                  DataTable dt, string senv_jef_recep_custo, int irechazado, out string sOutPutSecuencial, out string sOUTNumeroActa, out string sOUTCodigoActa, out string sMensaje, out string sPVError, out string sError)


        {
            sMensaje = "";

            Decimal sDecimal;
            int aux = 1;
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CONTROL_PAGARE.P_GRABAR_PAGARE_ESTADOS_CAB", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_estado", OracleDbType.Decimal)).Value = sCodigoEstado;
            myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_maquina", OracleDbType.NVarchar2)).Value = sCodigoMaquina;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_rol", OracleDbType.NVarchar2)).Value = sCodigoRol;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_suc_recibe", OracleDbType.Decimal)).Value = sAgenRecibe;

            myCMD.Parameters.Add(new OracleParameter("pn_numrechazado", OracleDbType.Decimal)).Value = irechazado;


            OracleParameter paramtersSecuencial = myCMD.Parameters.Add("pn_secuencia_pagare", OracleDbType.Decimal);
            paramtersSecuencial.Direction = ParameterDirection.InputOutput;
            paramtersSecuencial.Value = sInputSecuenciaPagara.Length == 0 ? "-1" : sInputSecuenciaPagara;

            OracleParameter paramtersNumeroActa = myCMD.Parameters.Add("pv_numero_acta", OracleDbType.NVarchar2, 10);
            paramtersNumeroActa.Direction = ParameterDirection.InputOutput;
            paramtersNumeroActa.Value = sInputNumeroActa.Length == 0 ? "-1" : sInputNumeroActa;

            OracleParameter paramtersCodigoActa = myCMD.Parameters.Add("pv_codigo_acta", OracleDbType.NVarchar2, 10);
            paramtersCodigoActa.Direction = ParameterDirection.InputOutput;
            paramtersCodigoActa.Value = sInputNumeroActa.Length == 0 ? "-1" : sInputNumeroActa;

            OracleParameter paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sOutPutSecuencial = paramtersSecuencial.Value.ToString().ToUpper().Equals("NULL") ? "" : paramtersSecuencial.Value.ToString();
            sOUTNumeroActa = paramtersNumeroActa.Value.ToString().ToUpper().Equals("NULL") ? "" : paramtersNumeroActa.Value.ToString();
            sOUTCodigoActa = paramtersCodigoActa.Value.ToString().ToUpper().Equals("NULL") ? "" : paramtersCodigoActa.Value.ToString();
            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (r && sError.Trim().Length == 0 && sPVError.Length == 0)
            {
                if (dt != null)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_CONTROL_PAGARE.P_GRABAR_PAGARE_ESTADOS_DET";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_secuencia_pagare", OracleDbType.Decimal)).Value = sOutPutSecuencial;
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_acta", OracleDbType.NVarchar2, 50)).Value = sOUTNumeroActa;
                        myCMD.Parameters.Add(new OracleParameter("pv_codigo_acta", OracleDbType.NVarchar2, 50)).Value = sOUTCodigoActa;
                        myCMD.Parameters.Add(new OracleParameter("pv_num_acta_anterior", OracleDbType.NVarchar2, 100)).Value = dt.Rows[i]["pv_num_acta_anterior"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_codigo_rol", OracleDbType.NVarchar2, 20)).Value = sCodigoRol;
                        myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = dt.Rows[i]["pn_numero_credito"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 500)).Value = dt.Rows[i]["pv_observaciones"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_registro", OracleDbType.Decimal)).Value = aux;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_estado_det", OracleDbType.Decimal)).Value = dt.Rows[i]["pv_estado_pagare"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_estado_cab", OracleDbType.Decimal)).Value = sCodigoEstado;
                        myCMD.Parameters.Add(new OracleParameter("pn_cred_reprogramado", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["pn_reprogramado"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_cred_rechazado", OracleDbType.NVarchar2, 10)).Value = dt.Rows[i]["pn_rechazado"].ToString();


                        OracleParameter paramter1 = myCMD.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 200);
                        paramter1.Direction = ParameterDirection.Output;

                        OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);


                        sMensaje = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0 || sMensaje.Trim().Length == 0)
                        {
                            if (sMensaje.Trim().Length == 0)
                            {
                                sPVError = sPVError + "Error:No Almacenamiento en P_GRABAR_PAGARE_ESTADOS_DET";
                            }
                            myTrans1.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }


                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_GRABA_ESTADOS_PAGARE";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = dt.Rows[i]["pn_numero_credito"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_estado", OracleDbType.Decimal)).Value = dt.Rows[i]["pv_estado_pagare"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pd_fecha_estado", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(dt.Rows[i]["pd_fecha_estado"].ToString()));
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_INST", OracleDbType.Decimal)).Value = dt.Rows[i]["PN_CODIGO_INST"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pd_fecha_endoso", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(dt.Rows[i]["pd_fecha_endoso"].ToString()));
                        myCMD.Parameters.Add(new OracleParameter("pn_monto_endoso", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["pn_monto_endoso"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_motivo_endoso", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["pv_motivo_endoso"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_observa_endoso", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["pv_observaciones"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_cred_reprogramado", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["pn_reprogramado"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_cred_env_jef_recep_custo", OracleDbType.NVarchar2, 20)).Value = senv_jef_recep_custo;
                        myCMD.Parameters.Add(new OracleParameter("pn_secuencia_pagare", OracleDbType.NVarchar2, 20)).Value = sOutPutSecuencial;


                        OracleParameter paramter = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                        paramter.Direction = ParameterDirection.Output;

                        OracleParameter paramter1 = myCMD.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 200);
                        paramter1.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = Convert.ToString(paramter.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter.Value);
                        sMensaje = Convert.ToString(paramter1.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter1.Value);

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        //if (!r || sPVError.Trim().Length != 0)
                        {
                            myTrans1.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                }
            }
            else
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }

            myTrans1.Commit();
            cn.Close();
            return r;
        }


        //***Control Pagare
        //--09/12/2020--
        //--Credito/controlpagares.aspx
        public DataSet BuscaPagares(string stipoBusqueda, string tipoActa, string sCodigoSucursal, string sFechaIcial, string sFechFinal, string sNumeroActa, string sCodigoUsr, string sCodigoRol, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONTROL_PAGARE.P_BUSCA_PAGARES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = stipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_acta", OracleDbType.NVarchar2)).Value = tipoActa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_incial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIcial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pv_numero_acta", OracleDbType.NVarchar2)).Value = sNumeroActa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsr;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_rol", OracleDbType.NVarchar2)).Value = sCodigoRol;

            myCMD.Parameters.Add("C_DATOS_CAB", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DATOS_DET", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //***Control Pagare
        //--09/12/2020--
        //--Credito/controlpagares.aspx
        public DataSet SucursalesPagares(string sCodigoRol, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONTROL_PAGARE.P_SUCURSALES_PAGARE", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_rol", OracleDbType.NVarchar2)).Value = sCodigoRol;
            myCMD.Parameters.Add("C_SUCURSALES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //***Control Pagare
        //--09/12/2020--
        //--Credito/controlpagares.aspx
        public DataSet DatosImpresion(string sNumeroActa, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONTROL_PAGARE.P_DATOS_IMPRESION_ACTA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_numero_acta", OracleDbType.NVarchar2)).Value = sNumeroActa;

            myCMD.Parameters.Add("C_CABECERA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DETALLE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }
    }
}
