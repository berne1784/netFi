using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Oracle.DataAccess.Client;
using System.Data;
using CapaDatosObjetos;
using CapaDeDatos;
using Oracle.DataAccess.Types;
using System.Xml;
using System.Net;
using System.IO;

namespace CapaDeDatosLiquidacionCuentas
{
    public class clsLiquidarCuentas : clsConectar
    {
        public clsLiquidarCuentas(objGeneral obj)
           : base(obj)
        { }

        //**12/08/2020
        //*******************LiquidacionCuentas/LiqCueCargaMasivaCuentas.aspx
        public Boolean GuardarCuentasRF(string sCodigoEmpresa, string sCodigoUsuario, DataTable dt, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            Boolean r = true;
            sError = "";
            sPVError = "";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_LIQUIDACION_CUENTAS.P_CARGA_MASIVA_CUENTAS";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pd_FechaAprobacion", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(dt.Rows[i]["C1"].ToString()).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("Pv_NroActa", OracleDbType.NVarchar2)).Value = dt.Rows[i]["C2"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = dt.Rows[i]["C3"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_CodigoMotivo", OracleDbType.NVarchar2)).Value = dt.Rows[i]["C4"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Observacion", OracleDbType.NVarchar2)).Value = dt.Rows[i]["C5"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_codigoUsuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pn_bandera", OracleDbType.Decimal)).Value = i;

                OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

                if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
            }

            myCMD = new OracleCommand();
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_LIQUIDACION_CUENTAS.P_MENSAJES";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pv_NroActa", OracleDbType.NVarchar2)).Value = dt.Rows[0]["C2"].ToString();

            OracleParameter paramterErrorBD = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramterErrorBD.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramterErrorBD.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterErrorBD.Value);

            if (!r || sPVError.Trim().Length != 0)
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


        //**12/08/2020
        //*******************LiquidacionCuentas/LiqCueCargaMasivaCuentas.aspx
        public Boolean GuardarCuentasRV(string sCodigoEmpresa, string sCodigoUsuario, DataTable dt, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            Boolean r = true;
            sError = "";
            sPVError = "";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_LIQUIDACION_CUENTAS.P_CARGA_MASIVA_CUENTAS_DET";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pd_FechaAprobacion", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(dt.Rows[i]["C1"].ToString()).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("Pv_NroActa", OracleDbType.NVarchar2)).Value = dt.Rows[i]["C2"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = dt.Rows[i]["C3"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_CodigoMotivo", OracleDbType.NVarchar2)).Value = dt.Rows[i]["C4"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Observacion", OracleDbType.NVarchar2)).Value = dt.Rows[i]["C5"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_codigoUsuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

                OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

                if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
            }

            myCMD = new OracleCommand();
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_LIQUIDACION_CUENTAS.P_MENSAJES";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pv_NroActa", OracleDbType.NVarchar2)).Value = dt.Rows[0]["C2"].ToString();

            OracleParameter paramterErrorBD = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramterErrorBD.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramterErrorBD.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterErrorBD.Value);

            if (!r || sPVError.Trim().Length != 0)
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

        //**12/08/2020
        //*******************LiquidacionCuentas/LiqCueCargaMasivaCuentas.aspx
        public DataSet DatosCabeceraLiqCuen(string sCodigoEmpresa, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_LIQUIDACION_CUENTAS.P_LISTA_CARGA_CTAS_PENDIENTES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            myCMD.Parameters.Add("C_LISTA_CARGAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //**12/08/2020
        //*******************LiquidacionCuentas/LiqCueCargaMasivaCuentas.aspx
        public DataSet DatosDetalleLiqCuen(string sCodigoEmpresa, string sNroActa, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_LIQUIDACION_CUENTAS.P_LISTA_CARGA_PENDIENTES_DET", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pv_NroActa", OracleDbType.NVarchar2)).Value = sNroActa;

            myCMD.Parameters.Add("C_LISTA_DETALLE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //**12/08/2020
        //*******************LiquidacionCuentas/LiqCueCargaMasivaCuentas.aspx
        public Boolean EliminarCargas(string sCodigoEmpresa, string sNroActa, string sCodigoUsuario,out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_LIQUIDACION_CUENTAS.P_ELIMINA_CARGA_MASIVA_CUENTAS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pv_NroActa", OracleDbType.NVarchar2)).Value = sNroActa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigoUsuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            
            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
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

        //**12/08/2020
        //*******************LiquidacionCuentas/LiqCueEliminarCuentas.aspx
        public Boolean CargaMasivaLiquidarMasiva(string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia,
                                           string sCodigoUsuario, DataTable dt, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            Boolean r = true;
            sError = "";
            sPVError = "";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_LIQUIDACION_CUENTAS.P_CARGA_MASIVA_A_LIQUIDAR";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pv_NroActa", OracleDbType.NVarchar2)).Value = dt.Rows[i]["Pv_NroActa"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigoUsuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

                OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

                if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }

        //**18/08/2020
        //*******************LiquidacionCuentas/LiqCueEliminarCuentas.aspx
        public Boolean CargaMasivaLiquidar(string sCodigoEmpresa, string sNroAct, string sCodigoSucursal, string sCodigoAgencia,
                                           string sCodigoUsuario, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_LIQUIDACION_CUENTAS.P_CARGA_MASIVA_A_LIQUIDAR";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pv_NroActa", OracleDbType.NVarchar2)).Value = sNroAct;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigoUsuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
            if (r && sError.Trim().Length == 0 && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }

        public Boolean p_GrabarSolicitudLiqCtas(string sCodigoEmpresa, string sCodigoUsuario, string sCodigoSucursal, string sCodigoAgencia, string sCodigoMoneda, string sIdentificacion,
                                               string sCodigoSocio, string sEstado, string sMotivoSalida, string sOtroMotivoSalida, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_LIQUIDACION_CUENTAS.P_GRABAR_SOLI_LIQ_CUENTA";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pv_Numero_id", OracleDbType.NVarchar2)).Value = sIdentificacion;
            myCMD.Parameters.Add(new OracleParameter("Pn_Estado", OracleDbType.NVarchar2, 8)).Value = sEstado;
            myCMD.Parameters.Add(new OracleParameter("Pv_Motivo_salida", OracleDbType.NVarchar2, 150)).Value = sMotivoSalida;
            myCMD.Parameters.Add(new OracleParameter("Pv_Otro_Motivo_salida", OracleDbType.NVarchar2, 150)).Value = sOtroMotivoSalida;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            if (r && sError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }

        public bool verificarTarjeta(string numeroID, out string smensaje) 
        {
            smensaje = "";            
            try {               

                TarjetasTD.Service wsTarjetas = new TarjetasTD.Service();

                string tarjeta = wsTarjetas.ConsultaTarjetaPrincipalxId(numeroID, "c");

                string[] subs = tarjeta.Split(',');
                if (subs[0].Equals("00"))
                {                   
                    smensaje = "Socio cuenta con una tarjeta activa.";
                    return true;
                }
                else 
                { 
                    return false;
                }
            }
            catch (Exception ex)
            {                
                smensaje = "Ocurrio un error al consumir WS de tarjetas.";
                return false;
            }

        }

        public HttpWebRequest CreateSOAPWebRequest()
        {
            //Making Web Request  
            HttpWebRequest Req = (HttpWebRequest)WebRequest.Create(@"http://10.1.198.243/ExtremeWebServices/service.asmx");
            //SOAPAction  
            Req.Headers.Add(@"SOAPAction:http://tempuri.org/Addition");

            Req.Headers.Add("SOAP:Action");
            //Content_type  
            Req.ContentType = "text/xml;charset=\"utf-8\"";
            Req.Accept = "text/xml";
            //HTTP method  
            Req.Method = "POST";
            //return HttpWebRequest  
            return Req;
        }

    }


}
