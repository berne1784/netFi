using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatosObjetos;
using CapaDeDatos;
using Oracle.DataAccess.Types;
using Oracle.DataAccess.Client;
using System.Data;
using CapaDeDatosCaja;

namespace CapaDeDatosCaja
{
    public class clsBloqueoCoactiva : clsConectar
    {



        public clsBloqueoCoactiva(objGeneral obj)
                : base(obj)
        { }
        public Boolean GuardarDatosCoactivaC2(DataTable dt, string sCodigoUsuairo, string sCodigoSucursal, string sTerminal, out string sNumSecuencia, out string sPV_Error, out string sError)
        {
            sNumSecuencia = "";
            string sQl = "SELECT nvl(max(num_sec),0)  FROM CARGA_DETALLE_COACTIVAS ";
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

            Boolean r = true;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            sPV_Error = "";
            sError = "";
            for (int i = 0; i < dt.Rows.Count; i++)
            {


                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                string num_cre = dt.Rows[i]["N1"].ToString();


                if (dt.Rows[i]["N1"].ToString().Length < 1 || dt.Rows[i]["N2"].ToString().Length < 1 || dt.Rows[i]["N3"].ToString().Length < 1 || dt.Rows[i]["N5"].ToString().Length < 1)
                {
                    sPV_Error = "ERROR EN DATOS, EXISTE CAMPO VACIO, FILA =" + i;
                    return r;
                }
                else
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_PROCEDIMIENTO_COACTIVAS.P_INSERTA_DETALLE_COACTIVAS";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pv_identificacion", OracleDbType.NVarchar2, 20)).Value = dt.Rows[i]["N1"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_nombre", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["N2"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_valor_cargado", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N3"].ToString());                    
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuairo;
                    myCMD.Parameters.Add(new OracleParameter("Pv_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                    myCMD.Parameters.Add(new OracleParameter("Pv_terminal", OracleDbType.NVarchar2, 300)).Value = sTerminal;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Secuencia", OracleDbType.Decimal)).Value = sNumArc;
                    myCMD.Parameters.Add(new OracleParameter("Pn_valor_bloqueado", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N5"].ToString());

                    OracleParameter paramter1 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 2000);
                    paramter1.Direction = ParameterDirection.Output;
                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    sPV_Error = Convert.ToString(paramter1.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter1.Value);
                    if (!r && !sPV_Error.Trim().ToUpper().Equals("NULL"))
                    {                        
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }
            }
            sNumSecuencia = sNumArc;

            myTrans.Commit();
            cn.Close();
            return r;

        }

        public Boolean GuardarDatosCoactivaC1(DataTable dt, string sCodigoUsuairo, out string sPV_Error, out string sError)
        {            
            Boolean r = true;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            sPV_Error = "";
            sError = "";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                string num_cre = dt.Rows[i]["N1"].ToString();


                if (dt.Rows[i]["N1"].ToString().Length < 1 || dt.Rows[i]["N2"].ToString().Length < 1 || dt.Rows[i]["N3"].ToString().Length < 1)
                {
                    sPV_Error = "ERROR EN DATOS, EXISTE CAMPO VACIO, FILA =" + i;
                    return r;
                }
                else
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_PROCEDIMIENTO_COACTIVAS.P_INSERTA_DETALLE_COACTIVAS_P1";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pv_identificacion", OracleDbType.NVarchar2, 20)).Value = dt.Rows[i]["N1"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_nombre", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["N2"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_valor", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N3"].ToString());
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuairo;
                    myCMD.Parameters.Add(new OracleParameter("Pn_fila", OracleDbType.Decimal)).Value = i;                  
                    

                    OracleParameter paramter1 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 2000);
                    paramter1.Direction = ParameterDirection.Output;
                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    sPV_Error = Convert.ToString(paramter1.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter1.Value);
                    if (!r && !sPV_Error.Trim().ToUpper().Equals("NULL"))
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }
            }            

            myTrans.Commit();
            cn.Close();
            return r;

        }

        public DataSet cargarDatosArchivo(string sCodEmpresa, string sCodSecuencia, string sCodUsuario, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PROCEDIMIENTO_COACTIVAS.P_VALIDA_SUB_DET_COACTIVAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

           
            myCMD.Parameters.Add(new OracleParameter("Pn_Secuencia", OracleDbType.Decimal)).Value = sCodSecuencia;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigoEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_DETALLE_COACTIVAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        public DataSet BuscarCargaCoactiva(string sCodSecuencia, out string mensaje, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PROCEDIMIENTO_COACTIVAS.P_BUSCA_CARGA_COACTIVA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Secuencia", OracleDbType.Decimal)).Value = sCodSecuencia;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_mensaje", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_DETALLE_COACTIVAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            mensaje = paramter1.Value.ToString();

            return ds;
        }

        public DataSet BuscarListaCoactivaFecha(string sFechaInicial, string sFechaFinal, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PROCEDIMIENTO_COACTIVAS.P_LISTA_CARGA_X_FECHA_COACTIVA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add("C_DETALLE_COACTIVAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            return ds;
        }

        public DataSet cargar_sub_detalle_coactivas(string sSecuencia,string sNumIdentificacion, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PROCEDIMIENTO_COACTIVAS.P_LISTA_SUB_DETALLE_COACTIVA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_secuenca", OracleDbType.Decimal)).Value = sSecuencia;
            myCMD.Parameters.Add(new OracleParameter("Pn_identificacion", OracleDbType.NVarchar2, 20)).Value = sNumIdentificacion;
            myCMD.Parameters.Add("C_SUB_DETALLE_COACTIVAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet cargar_detalle_exp_coactivasC1(string sCodigoUsuario, out string sPV_Error, out string sError)
        {
            

            OracleCommand myCMD = new OracleCommand("PK_PROCEDIMIENTO_COACTIVAS.P_LISTA_DETALLE_COACTIVAS_P1", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigoUsuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_DETALLE_COACTIVAS_P1", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPV_Error = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            return dt;

        }

        public Boolean DatosEliminarCarga(string sCodigo, string sCodigoUsuario, out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_PROCEDIMIENTO_COACTIVAS.P_ELIMINARCARGADAPROCESOS", cn);
            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_secuenca", OracleDbType.Decimal)).Value = sCodigo;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
        

            if (!r || sPV_Error.Trim().Length != 0 || sError.Trim().Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Commit();
                cn.Close();
                return r;
            }
        }

        public Boolean GrabarProcesarCoactiva(string sCodigoEmpresa, string sCodigoSucursal, string sSecuencia, string sCodigoUsuario, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_PROCEDIMIENTO_COACTIVAS.P_PROCESO_BLOQUEA_COACTIVAS";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_Secuencia", OracleDbType.Decimal)).Value = sSecuencia;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigoUsuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter parameter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 2000);
            parameter.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_DETALLE_COACTIVAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
          
            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = parameter.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans.Commit();
                cn.Close();
                return r;
            }
        }

        
    }

}
