using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Oracle.DataAccess.Client;
using CapaDatosObjetos;
using Oracle.DataAccess.Types;
namespace CapaDeDatos
{
    public class clsCargar : clsConectar
    {
        public clsCargar(objGeneral obj)
            : base(obj)
        { }

        public Boolean CargarDeArchivos(DataTable dt,string sCodigoUsuairo, out string sMensaje,out string sPV_Error, out string sError)
        {
            string sQl = "select max(num_rep) from CAPTA_DATOS_ACRED_GRUPORG";
            OracleCommand myCMD1 = new OracleCommand(sQl, cn);
            myCMD1.CommandType = CommandType.Text;
            DataSet dt1 = DevolverDatasetFunciones(myCMD1, out sError);
            string sNumArc = "";
            if (dt1.Tables[0].Rows.Count > 0)
                if (dt1.Tables[0].Rows[0][0].ToString().Trim().Length != 0)
                    sNumArc = (Convert.ToDecimal(dt1.Tables[0].Rows[0][0].ToString()) + 1).ToString();
                else
                    sNumArc = "1";
            else
                sNumArc = "1";

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            Boolean r = true;
            sMensaje = "";
            sPV_Error = "";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_CARGA_AUTOMATICA";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("pn_numero_archivo", OracleDbType.Decimal)).Value = sNumArc;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuairo;
                
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N1"].ToString());
                myCMD.Parameters.Add(new OracleParameter("pn_mcli_numero_id", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["N2"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_cuen_numero_cuenta", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N3"].ToString());
                myCMD.Parameters.Add(new OracleParameter("pn_valor", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N4"].ToString());
                myCMD.Parameters.Add(new OracleParameter("pn_concepto", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["N5"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_fecha_pago", OracleDbType.Date)).Value = Convert.ToDateTime(dt.Rows[i]["N6"].ToString());
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N7"].ToString());
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_transaccion", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N8"].ToString());
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_concepto", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N9"].ToString());
                myCMD.Parameters.Add(new OracleParameter("pn_check_permanente", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["N10"].ToString();
                
                OracleParameter paramter1 = myCMD.Parameters.Add("pn_mensaje", OracleDbType.NVarchar2, 200);
                paramter1.Direction = ParameterDirection.Output;

                OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sMensaje = Convert.ToString(paramter1.Value);
                sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

                if (sMensaje.Trim().Length != 0 || sPV_Error.Trim().Length != 0)
                {
                    sMensaje += " en la Fila: " + (i + 1).ToString();
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
            }
            myTrans.Commit();
            cn.Close();
            return r;
        }

        public Boolean DatosEliminarCarga(string sCodigo, string sCodigoUsuario, out string sPV_Error, out string sMensaje, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_SOLICITUD_CREDITO.P_ELIMINARCARGADAPROCESOS", cn);
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.Add(new OracleParameter("pn_numero_archivo", OracleDbType.Decimal)).Value = sCodigo;
            comando.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter paramterError = comando.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            OracleParameter paramter = comando.Parameters.Add("pn_mensaje", OracleDbType.NVarchar2, 200);
            paramter.Direction = ParameterDirection.Output;

            Boolean bb = GrabarActualizarEliminar(comando, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
            sMensaje = paramter.Value.ToString();

            return bb;
        }

        public DataSet CargarP_Archivos(string sCodigo, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_CARGADAPROCESOSDETALLE", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_archivo", OracleDbType.Decimal)).Value = sCodigo;
            myCMD.Parameters.Add("C_CARGADATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }
        public DataSet CargarP_Archivos(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_CARGADAPROCESOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("C_CARGADATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public Boolean GeneraTransacciones(string sCodigoUsuario, string sFechaSistema, string sCodigoEmpresa, string sCodigoSucursal, out string sMensaje, out string sError)
        {
            OracleCommand comando = new OracleCommand("P_GENERA_TRANSACCIONES_AUTO", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("Pn_CodigoUsuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            comando.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = 0;
            comando.Parameters.Add(new OracleParameter("Pn_FechaGenera", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaSistema).ToString("dd/MM/yyyy")));
            comando.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            comando.Parameters.Add(new OracleParameter("Pn_CodSucursalElabora", OracleDbType.Decimal)).Value = sCodigoSucursal;
            OracleParameter paramter = comando.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter.Direction = ParameterDirection.Output;
            Boolean bb = GrabarActualizarEliminar(comando, out sError);
            sMensaje = paramter.Value.ToString();
            return bb;
        }


        //***********10/12/2015
        //**********Credito/CargaCreditoPorConsumo.aspx
        public Boolean CargarDeArchivosCredito(string sCodigoUsuario, DataTable dt,out string sMensaje, out string sError)
        {
            string sQl = "select max(num_rep) from CRED_CREDITOS_AUTOMATICOS";
            OracleCommand myCMD1 = new OracleCommand(sQl, cn);
            myCMD1.CommandType = CommandType.Text;
            DataSet dt1 = DevolverDatasetFunciones(myCMD1, out sError);
            string sNumArc = "";
            if (dt1.Tables[0].Rows.Count > 0)
                if (dt1.Tables[0].Rows[0][0].ToString().Trim().Length != 0)
                    sNumArc = (Convert.ToDecimal(dt1.Tables[0].Rows[0][0].ToString()) + 1).ToString();
                else
                    sNumArc = "1";
            else
                sNumArc = "1";

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            Boolean r = true;
            sMensaje = "";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                if (dt.Rows[i]["N1"] != null)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_CARGA_AUTO_CREDITOS";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("pn_numero_archivo", OracleDbType.Decimal)).Value = sNumArc;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                    
                    myCMD.Parameters.Add(new OracleParameter("pn_Secuencia", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N1"].ToString());
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N2"].ToString());
                    myCMD.Parameters.Add(new OracleParameter("pv_nombres", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["N3"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pv_mcli_numero_id", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["N4"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pn_cuen_numero_cuenta", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N5"].ToString());
                    myCMD.Parameters.Add(new OracleParameter("pn_valor", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N6"].ToString());//ToString("###,###.00")
                    myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["N7"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pv_concepto", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["N8"].ToString();//PROVEEDOR
                    myCMD.Parameters.Add(new OracleParameter("pv_tipo", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["N9"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pd_fecha_pago", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(dt.Rows[i]["N10"].ToString()).ToString("dd/MM/yyyy")));//Convert.ToDateTime(dt.Rows[i]["N10"].ToString());                

                    OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
                    paramter1.Direction = ParameterDirection.Output;
                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    //sMensaje = Convert.ToString(paramter1.Value);
                    sMensaje = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
                    if (sMensaje.Trim().Length != 0)
                    {
                        sMensaje += " en la Fila: " + (i + 1).ToString();
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }
                else
                {
                    sMensaje = "No hay Datos en la Fila : " + i + "";
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

            }
            myTrans.Commit();
            cn.Close();
            return r;
        }

        //***********10/12/2015
        //**********Credito/CargaCreditoPorConsumo.aspx
        public DataSet CargarDatosArchivo(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_CONSULTA_CRED_AUTO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("C_CARGADATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }


        //***********10/12/2015
        //**********Credito/CargaCreditoPorConsumo.aspx
        public Boolean GeneraCreditos(string sCodUsuario,string sFecha,string sCodProducto,string sCodEmpresa, out string sPvError,out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("P_GENERA_CREDITOS_AUTO_PROVE", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoUsuario", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_FechaGenera", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecha).ToString("dd/MM/yyyy"))); 
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoProducto", OracleDbType.Decimal)).Value = sCodProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            
            
            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);

            paramter1.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPvError.Trim().Length!=0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Commit();
            }

            return r;
        }


        //***********10/12/2015
        //**********Credito/CargaCreditoPorConsumo.aspx
        public DataSet CargarDatosArchivoDetalle(string sNumArchivo,out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_CONSULTA_DET_CRE_AUTO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_numero_archivo", OracleDbType.Decimal)).Value = sNumArchivo;

            myCMD.Parameters.Add("C_CARGADETALLE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }


        //***********10/12/2015
        //**********Credito/CargaCreditoPorConsumo.aspx
        public Boolean EliminarArchivo(string sNumArchivo, string sCodigoUsuario, out string sPvError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_ELIM_CARGA_CRED_AUTO", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_numero_archivo", OracleDbType.Decimal)).Value = sNumArchivo;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
           
            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);

            paramter1.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPvError.Trim().Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Commit();
            }

            return r;
        }

    }
}


