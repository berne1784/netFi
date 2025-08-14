using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Oracle.DataAccess.Client;
using CapaDatosObjetos;
using CapaDeDatos;
using Oracle.DataAccess.Types;

namespace CapaDeDatosContabilidad
{
    public class clsRML : clsConectar
    {
        public clsRML(objGeneral obj)
            : base(obj)
        { }

        public DataSet ListaCatalogoCuentas(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RML.P_RML_TABLA1_CATALOGO_CTAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_CATCTAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet ListaRUCInsFinanciera(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RML.P_RML_TABLA2_RUC_INSTFIN", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_RUC_INSTFIN", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet ListaCalificaciones(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RML.P_RML_TABLA3_CALIFICACIONES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_CALIFICACIONES_CRED", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet ListaCalificacionesCred(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RML.P_RML_TABLA4_CALIFICADORA_CRED", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_CALIFICADORA_CRED", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet ListaTipoIDInstrumento(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RML.P_RML_TAB_TIPO_ID_INSTRUMENTO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_TIPO_ID_INST", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet ListaInstrumento(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RML.P_RML_TABLA6_INSTRUMENTO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_INSTRUMENTO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet ListaPaises(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RML.P_RML_TABLA7_PAISES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_PAISES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet ListaMonedas(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RML.P_RML_TABLA8_MONEDAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_MONEDAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet ListaEstIntrumento(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RML.P_RML_TABLA9_EST_INSTRUMENTO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_EST_INSTRUMENTO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet ListaTipoEmision(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RML.P_RML_TABLA10_TIPO_EMISION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_TIPO_EMISION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet ListaNuevoEmisor(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RML.P_RML_TABLA11_NUEVO_EMISOR", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_TIPO_EMISION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet ListaRML(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RML.P_LISTA_RML", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_LISTA_RML", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet RecuperaRML(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RML.P_RECUPERA_REGISTRO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_RECUPERA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //***26/10/2020
        //***Contabilidad/ContaRML.aspx
        public Boolean GuardarRML(string sAccion, string sCodigoUsuario, string sCodoigoEmpresa, string sSecuencia, string sCueCodigo, string sDescripcion, string sIdentificacion_emisor,
                                  string sCalificacion_cred_emisor, string sCalificadora_cred_emisor, string sIdentificacion_custodio, string sCalificacion_cred_custodio, string sCalificadora_cred_custodio,
                                  string sIdentificacion_instrumento, string sTipo_identif_instrumento, string sInstrumento, string sFecha_emision, string sFecha_vencimiento, string sCalificacion_cred_emision,
                                  string sCalificadora_cred_emision, string sPais_emision_depositario, string sMoneda, string sCotizacion, string sTasa_interes_cupon, string sPeriodo_pago, string sPrecio_compra,
                                  string sPrecio_mercado, string sSaldo_valor_nominal, string sValor_mercado, string sValor_contable, string sEstado_instrumento, string sTipo_emision, string sPrim_emision_nuevo_emisor,
                                  string sEstado, out string sMensaje,out string sPVError, out string sError)
        {
            sPVError = "";
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            Boolean r = true;
            sError = "";

            myCMD = new OracleCommand();
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_RML.P_MANT_RML";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_ACCION", OracleDbType.NVarchar2)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodoigoEmpresa;
            
            OracleParameter paramter = myCMD.Parameters.Add("Pn_Secuencia", OracleDbType.Decimal);
            paramter.Direction = ParameterDirection.InputOutput;
            paramter.Value = sSecuencia.Length == 0 ? "-1" : sSecuencia;

            myCMD.Parameters.Add(new OracleParameter("Pv_cue_codigo", OracleDbType.NVarchar2)).Value = sCueCodigo;
            myCMD.Parameters.Add(new OracleParameter("Pv_descripcion", OracleDbType.NVarchar2)).Value = sDescripcion;
            myCMD.Parameters.Add(new OracleParameter("Pv_identificacion_emisor", OracleDbType.NVarchar2)).Value = sIdentificacion_emisor;
            myCMD.Parameters.Add(new OracleParameter("Pv_calificacion_cred_emisor", OracleDbType.NVarchar2)).Value = sCalificacion_cred_emisor;
            myCMD.Parameters.Add(new OracleParameter("Pv_calificadora_cred_emisor", OracleDbType.NVarchar2)).Value = sCalificadora_cred_emisor;
            myCMD.Parameters.Add(new OracleParameter("Pv_identificacion_custodio", OracleDbType.NVarchar2)).Value = sIdentificacion_custodio;
            myCMD.Parameters.Add(new OracleParameter("Pv_calificacion_cred_custodio", OracleDbType.NVarchar2)).Value = sCalificacion_cred_custodio;
            myCMD.Parameters.Add(new OracleParameter("Pv_calificadora_cred_custodio", OracleDbType.NVarchar2)).Value = sCalificadora_cred_custodio;
            myCMD.Parameters.Add(new OracleParameter("Pv_identificacion_instrumento", OracleDbType.NVarchar2)).Value = sIdentificacion_instrumento;
            myCMD.Parameters.Add(new OracleParameter("Pv_tipo_identif_instrumento", OracleDbType.NVarchar2)).Value = sTipo_identif_instrumento;
            myCMD.Parameters.Add(new OracleParameter("Pv_instrumento", OracleDbType.NVarchar2)).Value = sInstrumento;
            myCMD.Parameters.Add(new OracleParameter("Pv_fecha_emision", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecha_emision).ToString("dd/MM/yyyy"))); ;
            myCMD.Parameters.Add(new OracleParameter("Pv_fecha_vencimiento", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecha_vencimiento).ToString("dd/MM/yyyy"))); ;
            myCMD.Parameters.Add(new OracleParameter("Pv_calificacion_cred_emision", OracleDbType.NVarchar2)).Value = sCalificacion_cred_emision;
            myCMD.Parameters.Add(new OracleParameter("Pv_calificadora_cred_emision", OracleDbType.NVarchar2)).Value = sCalificadora_cred_emision;
            myCMD.Parameters.Add(new OracleParameter("Pv_pais_emision_depositario", OracleDbType.NVarchar2)).Value = sPais_emision_depositario;
            myCMD.Parameters.Add(new OracleParameter("Pv_moneda", OracleDbType.NVarchar2)).Value = sMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pv_cotizacion", OracleDbType.NVarchar2)).Value = sCotizacion;
            myCMD.Parameters.Add(new OracleParameter("Pv_tasa_interes_cupon", OracleDbType.NVarchar2)).Value = sTasa_interes_cupon;
            myCMD.Parameters.Add(new OracleParameter("Pv_periodo_pago", OracleDbType.NVarchar2)).Value = sPeriodo_pago;
            myCMD.Parameters.Add(new OracleParameter("Pv_precio_compra", OracleDbType.NVarchar2)).Value = sPrecio_compra;
            myCMD.Parameters.Add(new OracleParameter("Pv_precio_mercado", OracleDbType.NVarchar2)).Value = sPrecio_mercado;
            myCMD.Parameters.Add(new OracleParameter("Pv_saldo_valor_nominal", OracleDbType.NVarchar2)).Value = sSaldo_valor_nominal;
            myCMD.Parameters.Add(new OracleParameter("Pv_valor_mercado", OracleDbType.NVarchar2)).Value = sValor_mercado;
            myCMD.Parameters.Add(new OracleParameter("Pv_valor_contable", OracleDbType.NVarchar2)).Value = sValor_contable;
            myCMD.Parameters.Add(new OracleParameter("Pv_estado_instrumento", OracleDbType.NVarchar2)).Value = sEstado_instrumento;
            myCMD.Parameters.Add(new OracleParameter("Pv_tipo_emision", OracleDbType.NVarchar2)).Value = sTipo_emision;
            myCMD.Parameters.Add(new OracleParameter("Pv_prim_emision_nuevo_emisor", OracleDbType.NVarchar2)).Value = sPrim_emision_nuevo_emisor;
            myCMD.Parameters.Add(new OracleParameter("Pv_estado", OracleDbType.NVarchar2)).Value = sEstado;

            OracleParameter paramterMensaje = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
            paramterMensaje.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sMensaje = paramterMensaje.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterMensaje.Value.ToString();
            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            if (!r || sError.ToString().Trim().Length != 0 || sPVError.Trim().Length != 0)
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

        //***26/10/2020
        //***Contabilidad/ContaRML.aspx
        public Boolean EliminarRML(string sSecuencia, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            Boolean r = true;
            sError = "";

            myCMD = new OracleCommand();
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_RML.P_ELIMINA_REGISTRO";

            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Secuencia", OracleDbType.Decimal)).Value = sSecuencia;
            
            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            if (!r || sError.ToString().Trim().Length != 0)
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
