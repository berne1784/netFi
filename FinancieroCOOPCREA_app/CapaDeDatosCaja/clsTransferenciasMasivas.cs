using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatosObjetos;
using CapaDeDatos;
using System.Data;
using Oracle.DataAccess.Types;
using Oracle.DataAccess.Client;

namespace CapaDeDatosCaja
{
    public class clsTransferenciasMasivas : clsConectar
    {
        public clsTransferenciasMasivas(objGeneral obj)
            : base(obj)
        { }

        //**18/01/2019
        //****Caja/TransferenciasMasivas.aspx
       
        public DataSet CargarNumCuenta(string sCodigoSocio, string sTipo, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSF_MASIVAS_WEB.P_CUENTAS_TRANSA_WEB", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pv_tipo", OracleDbType.NVarchar2, 10)).Value = sTipo;

            myCMD.Parameters.Add(new OracleParameter("Datos_Prod_cursor", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        //**21/01/2019
        //****Caja/TransferenciasMasivas.aspx
        public DataSet ParametrosTransferMasivas(string sCodigoProductoOrigen, out string sCodigoTransaccion, out string sCodigoConcepto,out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSF_MASIVAS_WEB.P_OBT_PARAM_TRANSFER_MASIVAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Cod_Prod_Origen", OracleDbType.Decimal)).Value = sCodigoProductoOrigen;


            OracleParameter paramterCodigoTransa = myCMD.Parameters.Add("Pn_Codigo_Transaccion", OracleDbType.Decimal);
            paramterCodigoTransa.Direction = ParameterDirection.Output;

            OracleParameter paramterCodigoConcepto = myCMD.Parameters.Add("Pn_Codigo_Concepto", OracleDbType.Decimal);
            paramterCodigoConcepto.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sCodigoTransaccion = paramterCodigoTransa.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCodigoTransa.Value.ToString();
            sCodigoConcepto = paramterCodigoConcepto.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCodigoConcepto.Value.ToString();

            return dt;
        }

        //**18/01/2019
        //****Caja/TransferenciasMasivas.aspx
        public DataSet DatosCabeceraTranMasiva(string sCodigoSocio, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSF_MASIVAS_WEB.P_BUSCAR_CAB_TRANSF_MASIVAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;

            myCMD.Parameters.Add("C_CAB_MASIVAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }


        //**18/01/2019
        //****Caja/TransferenciasMasivas.aspx
        public DataSet DatosDetalleTranMasiva(string sNumeroCarga, string sCodigoSocio, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSF_MASIVAS_WEB.P_BUSCAR_DET_TRANSF_MASIVAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Carga", OracleDbType.Decimal)).Value = sNumeroCarga;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;

            myCMD.Parameters.Add("C_CAB_MASIVAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //**18/01/2019
        //****Caja/TransferenciasMasivas.aspx
        public Boolean GuardarCabDetTranMasivas(DataTable dt, string sCodigoSocio, string sCodigoProductoOrigen, string sCuentaOrigen,
                                                string sTotalCarga, string sEstado, string sTipo, string sCodigoTransaccion, string sCodigoConcepto, 
                                                out string sNumeroCarga, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_TRANSF_MASIVAS_WEB.P_INGRESO_CAB_TRANSF_MASIVAS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cod_Prod_Origen", OracleDbType.Decimal)).Value = sCodigoProductoOrigen;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cuenta_Origen", OracleDbType.Decimal)).Value = sCuentaOrigen;
            myCMD.Parameters.Add(new OracleParameter("Pn_Total_Carga", OracleDbType.Decimal)).Value = sTotalCarga;
            myCMD.Parameters.Add(new OracleParameter("Pv_Estado", OracleDbType.NVarchar2, 200)).Value = sEstado;

            OracleParameter paramterNumeroCarga = myCMD.Parameters.Add("Pn_Numero_Carga", OracleDbType.Decimal);
            paramterNumeroCarga.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sNumeroCarga = paramterNumeroCarga.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterNumeroCarga.Value.ToString();

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
            if (r && sError.Trim().Length == 0 && sPVError.Length == 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if (dt.Rows[i]["C1"].ToString().Length != 0 && dt.Rows[i]["C2"].ToString().Length != 0 &&
                        dt.Rows[i]["C3"].ToString().Length != 0 && dt.Rows[i]["C1"].ToString().Length != 0)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_TRANSF_MASIVAS_WEB.P_INGRESO_DET_TRANSF_MASIVAS";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Carga", OracleDbType.Decimal)).Value = sNumeroCarga;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio_Origen", OracleDbType.Decimal)).Value = sCodigoSocio;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_Nro_Cta_Origen", OracleDbType.Decimal)).Value = sCuentaOrigen;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio_Destino", OracleDbType.Decimal)).Value = dt.Rows[i]["C1"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_Nro_Cta_Destino", OracleDbType.Decimal)).Value = dt.Rows[i]["C2"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_Valor", OracleDbType.Decimal)).Value = dt.Rows[i]["C3"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pv_Estado", OracleDbType.NVarchar2, 200)).Value = sEstado;
                        myCMD.Parameters.Add(new OracleParameter("Pv_Concepto", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["C4"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pv_Tipo", OracleDbType.NVarchar2, 200)).Value = sTipo;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccion;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodigoConcepto;

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();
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

        //**18/01/2019
        //****Caja/TransferenciasMasivas.aspx
        public Boolean GeneraTransferenciasmasivas(string sNumeroCarga, string sCodigoSocio, string sCodigoEmpresa, string sCodigoUsuario,
                                                   out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_TRANSF_MASIVAS_WEB.P_GENERA_TRANSF_MASIVAS";

            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_NumeroCarga", OracleDbType.Decimal)).Value = sNumeroCarga;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoUsuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
            if (r && sError.Trim().Length == 0 && sPV_Error.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }
        
        //**18/01/2019
        //****Caja/TransferenciasMasivas.aspx
        public Boolean EliminarCabDetTranMasivas(string sNumeroCarga, string sCodigoSocio, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_TRANSF_MASIVAS_WEB.P_ELIMINAR_TRANSF_MASIVAS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Carga", OracleDbType.Decimal)).Value = sNumeroCarga;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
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


        //**18/01/2019
        //****Caja/TransferenciasMasivas.aspx
        public Boolean EliminarRegistro(string sNumeroCarga, string sCodigoSocioOrigen, string sNroCuentaOrigen, string sCodigoSocioDestino, 
                                        string sNroCuentaDestino, string sCodigoEmpresa, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_TRANSF_MASIVAS_WEB.P_ELIMINAR_DET_TRANSF_UNA", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Carga", OracleDbType.Decimal)).Value = sNumeroCarga;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio_Origen", OracleDbType.Decimal)).Value = sCodigoSocioOrigen;
            myCMD.Parameters.Add(new OracleParameter("Pn_nro_cta_origen", OracleDbType.Decimal)).Value = sNroCuentaOrigen;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio_Destino", OracleDbType.Decimal)).Value = sCodigoSocioDestino;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_Nro_Cta_Destino", OracleDbType.Decimal)).Value = sNroCuentaDestino;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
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
