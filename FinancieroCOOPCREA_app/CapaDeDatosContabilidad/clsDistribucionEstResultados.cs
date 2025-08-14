using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDeDatos;
using CapaDatosObjetos;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
using System.Data;

namespace CapaDeDatosContabilidad
{
    public class clsDistribucionEstResultados : clsConectar
    {
        public clsDistribucionEstResultados(objGeneral obj)
            : base(obj)
        { }

        //***28/05/2018
        //***Contabilidad/DistribucionEstadoResultados.aspx
        public DataSet SusursalesDistribucion(string sNumeroDistribucion,string sCodigoEmpresa, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_DISTRIBUCION_EST_RESULT.P_LISTA_SUCURSALES_DIST", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_numero_distribucion", OracleDbType.Decimal)).Value = sNumeroDistribucion;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            myCMD.Parameters.Add("c_sucursales", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //***28/05/2018
        //***Contabilidad/DistribucionEstadoResultados.aspx
        public Boolean GuardarDistribucionEstResultados(string sOpcion,string sNumeroDistribucion,string sTipoDocumento, string sFechaConta,
                                                        string sCodigoUsuario,string sComConcepto,string sCodigoEmpresa,string sCodigoAgencia,
                                                        string sCodigoSucursal,string sEstado, DataSet ds,out string sNumeroDistribucionOut, 
                                                        out string sContabilizado,out string sPVError, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_DISTRIBUCION_EST_RESULT.P_GUARDAR_CAB_DIST_EST_RESULT", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_opcion", OracleDbType.NVarchar2, 20)).Value = sOpcion;
            myCMD.Parameters.Add(new OracleParameter("pn_tip_doc_codigo", OracleDbType.Decimal)).Value = sTipoDocumento;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_contabiliza", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaConta).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_com_concepto", OracleDbType.NVarchar2, 200)).Value = sComConcepto;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2, 10)).Value = sEstado;

            OracleParameter paramterNumDisIN = myCMD.Parameters.Add("pn_numero_distribucion", OracleDbType.Decimal);
            paramterNumDisIN.Direction = ParameterDirection.InputOutput;
            paramterNumDisIN.Value = new OracleDecimal(Decimal.TryParse(sNumeroDistribucion, out sDecimal) ? sDecimal : -1);

            OracleParameter paramterContablizado = myCMD.Parameters.Add("pv_contabilizado", OracleDbType.NVarchar2, 10);
            paramterContablizado.Direction = ParameterDirection.Output;

            OracleParameter paramterErrorCab = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterErrorCab.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sNumeroDistribucionOut = paramterNumDisIN.Value.ToString();
            sContabilizado = paramterContablizado.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterContablizado.Value.ToString();
            sPVError = paramterErrorCab.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorCab.Value.ToString();

            if (r && sError.Trim().Length == 0 && sPVError.Length == 0)
            {
                if (ds != null)
                {
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans1;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_DISTRIBUCION_EST_RESULT.P_GUARDAR_SUC_DIST_EST_RESULT";
                        myCMD.CommandType = CommandType.StoredProcedure;
                        myCMD.Parameters.Add(new OracleParameter("pn_numero_distribucion", OracleDbType.Decimal)).Value = sNumeroDistribucionOut;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = ds.Tables[0].Rows[i]["pn_codigo_sucursal"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_porc_distribuye", OracleDbType.Decimal)).Value = ds.Tables[0].Rows[i]["pn_porc_distribuye"].ToString();

                        OracleParameter paramterErrorDet = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                        paramterErrorDet.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramterErrorDet.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorDet.Value.ToString();

                        if (!r || sPVError.Length != 0 || sError.Length != 0)
                        {
                            myTrans1.Rollback();
                            cn.Close();
                            return r;
                        }
                    }

                    for (int j = 0; j < ds.Tables[1].Rows.Count; j++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans1;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_DISTRIBUCION_EST_RESULT.P_GUARDAR_DIST_EST_RESULT";
                        myCMD.CommandType = CommandType.StoredProcedure;
                        myCMD.Parameters.Add(new OracleParameter("pn_numero_distribucion", OracleDbType.Decimal)).Value = sNumeroDistribucionOut;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("pv_cue_codigo", OracleDbType.NVarchar2, 200)).Value = ds.Tables[1].Rows[j]["pv_cue_codigo"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_descripcion", OracleDbType.NVarchar2, 200)).Value = ds.Tables[1].Rows[j]["pv_descripcion"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_cue_grup_mov", OracleDbType.NVarchar2, 200)).Value = ds.Tables[1].Rows[j]["pv_cue_grup_mov"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_total", OracleDbType.Decimal)).Value = ds.Tables[1].Rows[j]["pn_total"].ToString();

                        OracleParameter paramterErrorDet = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                        paramterErrorDet.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramterErrorDet.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorDet.Value.ToString();

                        if (!r || sPVError.Length != 0 || sError.Length != 0)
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


        //***28/05/2018
        //***Contabilidad/DistribucionEstadoResultados.aspx
        public DataSet BuscaDistribucionEstResul(string sTipoBusqueda, string sFiltro, string sFechaInicial,string sFechaFinal, 
                                                 string sPerCodigo, string sCodigoSucursal, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_DISTRIBUCION_EST_RESULT.P_BUSCA_DIST_EST_RESULT", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2, 20)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pv_filtro", OracleDbType.NVarchar2, 10)).Value = sFiltro;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pn_per_codigo", OracleDbType.Decimal)).Value = sPerCodigo;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;

            myCMD.Parameters.Add("c_cab_est_result", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_est_result", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //***08/06/2018
        //***Contabilidad/DistribucionEstadoResultados.aspx
        public Boolean ContabilizarDistribEstResultados(string sNumeroDistribucion, out string sNumeroContaAdmin, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_DISTRIBUCION_EST_RESULT.P_CONTABILIZA_DISTRIB_ER", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_DISTRIBUCION", OracleDbType.Decimal)).Value = sNumeroDistribucion;

            OracleParameter paramterNumContaAdmin = myCMD.Parameters.Add("pv_num_conta_admin", OracleDbType.NVarchar2, 100);
            paramterNumContaAdmin.Direction = ParameterDirection.Output;

            OracleParameter paramterErrorCab = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterErrorCab.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sNumeroContaAdmin = paramterNumContaAdmin.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterNumContaAdmin.Value.ToString();
            sPVError = paramterErrorCab.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorCab.Value.ToString();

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
