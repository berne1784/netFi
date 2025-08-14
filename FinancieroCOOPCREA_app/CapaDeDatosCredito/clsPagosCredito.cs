using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Oracle.DataAccess.Client;
using CapaDatosObjetos;
using System.Collections;
using Oracle.DataAccess.Types;
using CapaDeDatos;

namespace CapaDeDatosCredito
{
    //--29/04/2022
    public class clsPagosCredito : clsConectar
    {
        public clsPagosCredito(objGeneral obj)
               : base(obj)
        { }

        //--29/04/2022
        //--PAGOSCREDITO.aspx
        public DataSet listaCuotasPendientes(string sCodigoSocio, string sCodigoEmpresa, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PAGOS_CREDITO.P_LISTA_NUM_CUOTAS_VENCIDAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            myCMD.Parameters.Add("C_CUOTAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter0 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter0.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sPvError = paramter0.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter0.Value.ToString();

            return ds;
        }

       
        //--10/05/2022
        //--PAGOSCREDITO.aspx
        public DataSet listaSubConceptos(string sCodigo, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PAGOS_CREDITO.P_LISTA_SUBCONCEP_PRECANCELA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo", OracleDbType.Decimal)).Value = sCodigo;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter0 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter0.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sPvError = paramter0.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter0.Value.ToString();

            return ds;
        }

        //10/05/2022
        //******../PagosCredito.aspx
        public Boolean guardarSolicitudPrecancela(string sAccion, string sNumeroCredito, string sCodigoConceptoPrecancela,string sCodigoSubConceptoPre, string sObservaciones,string sEstado,
                                                  string sCodigoEmpresa,string sCodigoSucursal,string sCodigoAgencia,string sCodigoUsuario,string sCodigoMaquina, 
                                                  string sInputCodigSolicitud, string sProceso, DataTable dt, out string sOutPutCodigoSolicitud, out string sPVError, out string sError)
        {
            int aux = 1;
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_PAGOS_CREDITO.P_GUARDA_SOLI_PRECANCELACIONES", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;
            
            myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = sNumeroCredito;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_concep_precancela", OracleDbType.Decimal)).Value = sCodigoConceptoPrecancela;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_subconce_pre", OracleDbType.Decimal)).Value = sCodigoSubConceptoPre;
            myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2,500)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2, 200)).Value = sEstado;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_maquina", OracleDbType.NVarchar2, 200)).Value = sCodigoMaquina;

            OracleParameter paramtersCodigoSoli = myCMD.Parameters.Add("pn_codigo_soli_precancela", OracleDbType.Decimal);
            paramtersCodigoSoli.Direction = ParameterDirection.InputOutput;
            paramtersCodigoSoli.Value = sInputCodigSolicitud.Length == 0 ? "-1" : sInputCodigSolicitud;

            OracleParameter paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sOutPutCodigoSolicitud = paramtersCodigoSoli.Value.ToString().ToUpper().Equals("NULL") ? "" : paramtersCodigoSoli.Value.ToString();

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (r && sError.Trim().Length == 0 && sPVError.Length == 0)
            {
                if (dt != null)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_GRABA_INS_PRENCANCELA";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = sNumeroCredito;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo", OracleDbType.Decimal)).Value = dt.Rows[i]["codigo"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_cta_corriente", OracleDbType.NVarchar2)).Value = dt.Rows[i]["cta_corriente"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_monto_cancelar", OracleDbType.Decimal)).Value = dt.Rows[i]["monto_cancelar"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        myCMD.Parameters.Add(new OracleParameter("pv_proceso", OracleDbType.NVarchar2)).Value = sProceso;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans1.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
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

        //--10/05/2022
        //--PAGOSCREDITO.aspx
        public DataSet datosSolicitudPrecancela(string sNumeroCredito, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PAGOS_CREDITO.P_DATOS_SOLITUD_PRECANCELA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = sNumeroCredito;

            myCMD.Parameters.Add("C_DATOS_SOLI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_INS_PRECANCELA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter0 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter0.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sPvError = paramter0.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter0.Value.ToString();

            return ds;
        }

        //--11/05/2022
        //--PAGOSCREDITO.aspx
        public DataSet solicitudesPrecancelaciones(out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PAGOS_CREDITO.P_LISTA_SOLICITUDES_PRECAN", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_SOLICITUDES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter0 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter0.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sPvError = paramter0.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter0.Value.ToString();

            return ds;
        }

        //--11/05/2022
        //--PAGOSCREDITO.aspx
        public DataSet estadoPrecancela(string sCodigoTabla, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PAGOS_CREDITO.P_ESTADOS_PRECANCELA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_tabla", OracleDbType.Decimal)).Value = sCodigoTabla;

            myCMD.Parameters.Add("C_ESTADOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter0 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter0.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sPvError = paramter0.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter0.Value.ToString();

            return ds;
        }

        //--12/05/2022
        //--PAGOSCREDITO.aspx
        public Boolean actualizaConfirmacionSolicitud(string sCodigoEmpresa, string sCodigoSoliPrecancela, string sNumeroCredito, string sEstado, string sCodigoSucursal, 
                                                      string sCodigoAgencia, string sCodigoUsuario, string sObservaciones, string sCodigoMaquina, out string sPVError, out string sError)
        {
            int aux = 1;
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_PAGOS_CREDITO.P_ACTUALIZA_SOLI_PRECAN_CRED", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_soli_precancela", OracleDbType.Decimal)).Value = sCodigoSoliPrecancela;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = sNumeroCredito;
            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2)).Value = sEstado;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_maquina", OracleDbType.NVarchar2)).Value = sCodigoMaquina;
            myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 500)).Value = sObservaciones;

            OracleParameter paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (r && sError.Trim().Length == 0 && sPVError.Length == 0)
            {
                myTrans1.Commit();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
        }
    }
}
