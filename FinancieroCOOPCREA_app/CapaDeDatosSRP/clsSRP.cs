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

namespace CapaDeDatosSRP
{
    public class clsSRP : clsConectar
    {
        public clsSRP(objGeneral obj)
            : base(obj)
        { }

        public DataSet generarSRP1(string sCodEmpresa, DateTime sFechaInicial, DateTime sFechaFinal, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SRP.P_SRP1", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pd_Fecha_Recaudacioni", OracleDbType.Date)).Value = sFechaInicial;
            myCMD.Parameters.Add(new OracleParameter("Pd_Fecha_Recaudacionf", OracleDbType.Date)).Value = sFechaFinal;

            myCMD.Parameters.Add("C_CAB_SRP1", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DET_SRP1", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);
            return dt;
        }

        public DataSet generarSRP2(string sCodEmpresa, DateTime sFechaInicial, DateTime sFechaFinal, decimal sNrefBCE, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SRP.P_SRP2", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pd_Fecha_Recaudacioni", OracleDbType.Date)).Value = sFechaInicial;
            myCMD.Parameters.Add(new OracleParameter("Pd_Fecha_Recaudacionf", OracleDbType.Date)).Value = sFechaFinal;
            myCMD.Parameters.Add(new OracleParameter("Pn_NumReferenciaBCE", OracleDbType.Decimal)).Value = sNrefBCE;
            myCMD.Parameters.Add("C_CAB_SRP2", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DET_SRP2", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);
            return dt;
        }

        public DataSet generarSRP3(string sCodEmpresa, DateTime sFechaInicial, DateTime sFechaFinal, decimal sNrefBCE, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SRP.P_SRP3", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pd_Fecha_Recaudacioni", OracleDbType.Date)).Value = sFechaInicial;
            myCMD.Parameters.Add(new OracleParameter("Pd_Fecha_Recaudacionf", OracleDbType.Date)).Value = sFechaFinal;
            myCMD.Parameters.Add(new OracleParameter("Pn_NumReferenciaBCE", OracleDbType.Decimal)).Value = sNrefBCE;
            myCMD.Parameters.Add("C_CAB_SRP2", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DET_SRP2", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);
            return dt;
        }

        public DataSet generarSRP4(string sCodEmpresa, DateTime sFechaInicial, DateTime sFechaFinal, decimal sNrefBCE, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SRP.P_SRP4", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pd_Fecha_Recaudacioni", OracleDbType.Date)).Value = sFechaInicial;
            myCMD.Parameters.Add(new OracleParameter("Pd_Fecha_Recaudacionf", OracleDbType.Date)).Value = sFechaFinal;
            myCMD.Parameters.Add(new OracleParameter("Pn_NumReferenciaBCE", OracleDbType.Decimal)).Value = sNrefBCE;
            myCMD.Parameters.Add("C_CAB_SRP2", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DET_SRP2", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);
            return dt;
        }

        public DataSet ListarIp(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SRP.P_IP", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_IP", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }


        public Boolean GrabarEliminarIp(string sCodigoUsuario, string sCodIp, string sNomIp, string sAccion, out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SRP.P_MANT_IP", cn);
            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_IP", OracleDbType.Decimal)).Value = sCodIp;
            myCMD.Parameters.Add(new OracleParameter("Pv_nombre_ip", OracleDbType.Varchar2, 200)).Value = sNomIp;

            myCMD.Parameters.Add(new OracleParameter("Pv_Solicitud", OracleDbType.NVarchar2, 200)).Value = sAccion;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPV_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sPV_Error.Trim().Length != 0 || sError.Trim().Length != 0)
            {
                if (sPV_Error.Length != 0 || sError.Length != 0)
                {
                    myTrans1.Rollback();
                    cn.Close();
                    return r;
                }
            }
            else
            {
                myTrans1.Commit();
            }
            return r;

        }

        public DataSet ListarCuentas(string sCodEmp, string sCodIp, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SRP.P_CUENTAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Ip", OracleDbType.Decimal)).Value = sCodIp;

            myCMD.Parameters.Add("C_IP", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet ListarProductos(string sCodMoneda, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRA_PERMISOS.P_CONSULTA_PRODUCTOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_MONEDA", OracleDbType.Decimal)).Value = sCodMoneda;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        public DataSet ListarTransa(string sCodEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_SELECCIONA_TRANSA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;

            myCMD.Parameters.Add("C_TRANSA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet ListarConceptoTransacciones(string sCodEmpresa, string sCodMoneda, string sCodProducto, string sCodTransaccion, string sCodConcepto, string sContabiliza, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_COLOCACIONES.P_LISTA_CONCEPTOSTRANSAC", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodTransaccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.NVarchar2, 200)).Value = sCodConcepto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Contabiliza", OracleDbType.Decimal)).Value = sContabiliza;

            myCMD.Parameters.Add("C_CONCEPTOSTRANS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        //***28/11/2016
        //*******~/EmpresaElectrica/ConsultaPartidasAbiertas.aspx
        public DataSet ListadoTransacciones(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SRP.P_TRANSA_IP", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        //***28/11/2016
        //*******~/EmpresaElectrica/ConsultaPartidasAbiertas.aspx
        public DataSet ConsultaTransa(string ID_TRANSA, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SRP.P_BUSCA_TRANSA_IP", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_ID_TRANSA_IP", OracleDbType.NVarchar2, 200)).Value = ID_TRANSA;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        public Boolean GuardaTransaEMELEC(DataTable dt, out string sMensaje, out string sPV_Error, out string sError)
        {

            sMensaje = "";
            sPV_Error = "";
            sError = "";
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            Boolean r = true;

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_SRP.P_INGRE_TEMP_TRANSA_EMP_ELEC";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("PV_PAGO", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["Column1"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_EMP_ELEC", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["Column2"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_CAJA", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["Column3"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_GRUPO", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["Column4"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_TRANSA_IP", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["Column5"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PN_VALOR", OracleDbType.Decimal)).Value = dt.Rows[i]["Column6"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PV_FECHA", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["Column7"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PV_ITEM_TEXT", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["Column8"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_CONTRATO", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["Column9"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PN_NUM_REG", OracleDbType.Decimal)).Value = i;

                OracleParameter paramter1 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                paramter1.Direction = ParameterDirection.Output;

                OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                paramter2.Direction = ParameterDirection.Output;


                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sMensaje = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
                sPV_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

                if (!r || sPV_Error.Trim().Length != 0 || sError.Trim().Length != 0)
                {
                    if (sPV_Error.Length != 0 || sError.Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

            }

            myTrans.Commit();

            return r;
        }

        //

        //***28/11/2016
        //*******~/EmpresaElectrica/ConsultaPartidasAbiertas.aspx
        public DataSet ListTransaAjustes(string sFecha, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SRP.P_LIST_TRANSA_AJUSTES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_FECHA", OracleDbType.NVarchar2, 200)).Value = sFecha;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA1", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA2", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }


        //***29/11/2016
        //*******~/EmpresaElectrica/ConsultaPartidasAbiertas.aspx
        public DataSet ListaBancos(string sCodIP, string sCodBanIP, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SRP.P_LISTA_BANCOS_SRP", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_IP", OracleDbType.Decimal)).Value = sCodIP;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_BAN_IP", OracleDbType.NVarchar2, 200)).Value = sCodBanIP;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        //*****11/11/2016
        //************~/SRP/AsignacionCuentas.aspx
        public Boolean GrabarEliminarCuentasIP(string sCodEmpresa, string sCodigoUsuario, string sCodIP, string sCuenNumCuenta, string sCtaCteIfi, string sCtaCteIP, string sCodigoConcepIngre,
                                              string sDesCodConcepIngre, string sCodProdIngre, string sCodTransaIngre, string sCodConcepIngre,
                                              string sCodProdEgreso, string sCodTransaEgreso, string sCodConcepEgreso, string sDocAproBce, string sCodPtrodRev,
                                              string sCodTransaRev, string sCodCocepRev, string sCodProdRevComi, string sCodTransaRevComi, string sCodConcepRevComi,
                                              string sCodOTTransaComi, string sCodOTConcepComi, string sSolicitud, string sValPoc, string sValorRubro, out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SRP.P_MANT_CUENTAS", cn);
            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_ip", OracleDbType.Decimal)).Value = sCodIP;
            myCMD.Parameters.Add(new OracleParameter("Pn_cuen_numero_cuenta", OracleDbType.Decimal)).Value = sCuenNumCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pv_cta_cte_ifi", OracleDbType.NVarchar2, 200)).Value = sCtaCteIfi;
            myCMD.Parameters.Add(new OracleParameter("Pv_cta_cte_ip", OracleDbType.NVarchar2, 200)).Value = sCtaCteIP;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_concepto_ingreso", OracleDbType.Decimal)).Value = sCodigoConcepIngre;
            myCMD.Parameters.Add(new OracleParameter("Pv_desc_concepto_ingreso", OracleDbType.NVarchar2, 200)).Value = sDesCodConcepIngre;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_producto_i", OracleDbType.Decimal)).Value = sCodProdIngre;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_transaccion_i", OracleDbType.Decimal)).Value = sCodTransaIngre;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_concepto_i", OracleDbType.Decimal)).Value = sCodConcepIngre;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_producto_e", OracleDbType.Decimal)).Value = sCodProdEgreso;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_transaccion_e", OracleDbType.Decimal)).Value = sCodTransaEgreso;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_concepto_e", OracleDbType.Decimal)).Value = sCodConcepEgreso;
            myCMD.Parameters.Add(new OracleParameter("Pv_documento_aprobacion_bce", OracleDbType.NVarchar2, 200)).Value = sDocAproBce;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_producto_rev", OracleDbType.Decimal)).Value = sCodPtrodRev;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_transaccion_rev", OracleDbType.Decimal)).Value = sCodTransaRev;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_concepto_rev", OracleDbType.Decimal)).Value = sCodCocepRev;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_prod_rev_c", OracleDbType.Decimal)).Value = sCodProdRevComi;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_transa_rev_c", OracleDbType.Decimal)).Value = sCodTransaRevComi;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_con_rev_c", OracleDbType.Decimal)).Value = sCodConcepRevComi;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_OT_Transa_c", OracleDbType.Decimal)).Value = sCodOTTransaComi;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_concepto_OT_c", OracleDbType.Decimal)).Value = sCodOTConcepComi;
            myCMD.Parameters.Add(new OracleParameter("Pv_Solicitud", OracleDbType.NVarchar2, 200)).Value = sSolicitud;

            myCMD.Parameters.Add(new OracleParameter("pv_ValPorcRubro", OracleDbType.NVarchar2, 200)).Value = sValPoc;
            myCMD.Parameters.Add(new OracleParameter("pn_ValorRubro", OracleDbType.Decimal)).Value = sValorRubro;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPV_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sPV_Error.Trim().Length != 0 || sError.Trim().Length != 0)
            {
                if (sPV_Error.Length != 0 || sError.Length != 0)
                {
                    myTrans1.Rollback();
                    cn.Close();
                    return r;
                }
            }
            else
            {
                myTrans1.Commit();
            }
            return r;
        }

        public DataSet ListarRubros(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_MUNICIPIO.P_LISTA_RUBROS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_LISTA_RUBROS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarDatosCabecera(string sCodigoEmpresa, string sCedula, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_MUNICIPIO.P_DATOS_SOCIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pv_id", OracleDbType.NVarchar2, 15)).Value = sCedula;

            myCMD.Parameters.Add("C_DATOS_SOCIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarRecaudacionDiaria(string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_MUNICIPIO.P_RECAUDACION_DIARIA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            myCMD.Parameters.Add("C_RECAUDACION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public Boolean GrabarRecaudacion(//Cabecera
                                                 string sCodigoEmpresa,
                                                 string sCodigoSucursal,
                                                 string sCodigoSocio,
                                                 string sIdentificacion,
                                                 string sNombres,
                                                 string sEsSocio,
                                                 string sClaveCatastral,
                                                 string sValRecaudado,
                                                 string sValComision,
                                                 string sValTotalTransac,
                                                 string sTlf,
                                                 string sEmail,
                                                 string sCodigoUsuario,
                                                 string sCedRealizaTransa,
                                                 string sNomRealizaTransa,
                                                 string sCodTipoId,
                                                 out string sNumPago,
                                                 out string sPVError,
                                                 out string sError,

                                                 //Detalle
                                                 DataTable dtDetalle)
        {

            string sNumTrx = "";
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_RECAUDACION_MUNICIPIO.P_GRABA_CABECERA";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigoSucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pv_identificacion", OracleDbType.NVarchar2, 15)).Value = sIdentificacion;
            myCMD.Parameters.Add(new OracleParameter("Pv_Nombres", OracleDbType.NVarchar2, 100)).Value = sNombres;
            myCMD.Parameters.Add(new OracleParameter("Pv_EsSocio", OracleDbType.NVarchar2, 2)).Value = sEsSocio;
            myCMD.Parameters.Add(new OracleParameter("Pv_ClaveCatastral", OracleDbType.NVarchar2)).Value = sClaveCatastral;
            myCMD.Parameters.Add(new OracleParameter("Pn_ValorRecaudado", OracleDbType.Decimal)).Value = sValRecaudado == "" ? "0" : sValRecaudado;
            myCMD.Parameters.Add(new OracleParameter("Pn_ValorComision", OracleDbType.Decimal)).Value = sValComision == "" ? "0" : sValComision;
            myCMD.Parameters.Add(new OracleParameter("Pn_ValTotalTransac", OracleDbType.Decimal)).Value = sValTotalTransac == "" ? "0" : sValTotalTransac;
            myCMD.Parameters.Add(new OracleParameter("Pv_Telefono", OracleDbType.NVarchar2)).Value = sTlf;
            myCMD.Parameters.Add(new OracleParameter("Pv_eMail", OracleDbType.NVarchar2)).Value = sEmail;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoUsuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pv_ced_realiza_transa", OracleDbType.NVarchar2)).Value = sCedRealizaTransa;
            myCMD.Parameters.Add(new OracleParameter("Pv_nomb_realiza_transa", OracleDbType.NVarchar2)).Value = sNomRealizaTransa;
            myCMD.Parameters.Add(new OracleParameter("PV_TIPO_IDENTIFICACION", OracleDbType.NVarchar2, 2)).Value = sCodTipoId;

            OracleParameter paramter0 = myCMD.Parameters.Add("Pn_NumeroPago", OracleDbType.Decimal);
            paramter0.Direction = ParameterDirection.Output;
            OracleParameter paramter1 = myCMD.Parameters.Add("Pn_NumeroTrx", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 200);
            paramter2.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sNumPago = Convert.ToString(paramter0.Value);
            sNumTrx = Convert.ToString(paramter1.Value);
            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            if (r && sPVError.Trim().Length == 0 && sError.Trim().Length == 0)
            {

                for (int i = 0; i < dtDetalle.Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_RECAUDACION_MUNICIPIO.P_GRABA_DETALLE";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("Pn_codigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigoSucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                    myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("Pv_identificacion", OracleDbType.NVarchar2, 15)).Value = sIdentificacion;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Nombres", OracleDbType.NVarchar2, 100)).Value = sNombres;
                    myCMD.Parameters.Add(new OracleParameter("Pv_EsSocio", OracleDbType.NVarchar2, 2)).Value = sEsSocio;
                    myCMD.Parameters.Add(new OracleParameter("Pv_ClaveCatastral", OracleDbType.NVarchar2)).Value = sClaveCatastral;
                    myCMD.Parameters.Add(new OracleParameter("Pv_CodigoRubroBCE", OracleDbType.NVarchar2)).Value = dtDetalle.Rows[i]["CodRubro"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_DescripRubroBCE", OracleDbType.NVarchar2)).Value = dtDetalle.Rows[i]["DescRubro"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_ValorRubro", OracleDbType.Decimal)).Value = dtDetalle.Rows[i]["ValorRubro"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_NumeroPago", OracleDbType.Decimal)).Value = sNumPago;
                    myCMD.Parameters.Add(new OracleParameter("Pn_NumeroTrx", OracleDbType.Decimal)).Value = sNumTrx;

                    OracleParameter paramter3 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 200);
                    paramter3.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                    if (!r || sPVError.Trim().Length != 0 || sError.Trim().Length != 0)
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

            myTrans.Rollback();
            cn.Close();
            return r;
        }


        public Boolean AnularPagoRecaudado(string sCodigoEmpresa, string sCodUsuario, string sNumPago, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_RECAUDACION_MUNICIPIO.P_ANULACION_RECAUDACION";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_NumeroPago", OracleDbType.Decimal)).Value = sNumPago;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoUsuario", OracleDbType.Decimal)).Value = sCodUsuario;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (r && sPVError.Length == 0 && sError.Length == 0)
            {
                myTrans.Commit();
                cn.Close();
                return r;
            }

            myTrans.Rollback();
            cn.Close();
            return r;
        }

        public DataSet DatosImpresion(string sCodigoEmpresa, string sNumeroPago, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_MUNICIPIO.P_IMPRESION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_NumeroPago", OracleDbType.Decimal)).Value = sNumeroPago;

            myCMD.Parameters.Add("C_CABECERA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DETALLE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet ListarRubrosPucara(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_MUNICIPIO.P_LISTA_RUBROS_PUCARA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_LISTA_RUBROS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarDatosCabeceraPucara(string sCodigoEmpresa, string sCedula, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_MUNICIPIO.P_DATOS_SOCIO_PUCARA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pv_id", OracleDbType.NVarchar2, 15)).Value = sCedula;

            myCMD.Parameters.Add("C_DATOS_SOCIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public Boolean GrabarRecaudacionPucara(//Cabecera
                                                 string sCodigoEmpresa,
                                                 string sCodigoSucursal,
                                                 string sCodigoSocio,
                                                 string sIdentificacion,
                                                 string sNombres,
                                                 string sEsSocio,
                                                 string sClaveCatastral,
                                                 string sValRecaudado,
                                                 string sValComision,
                                                 string sValTotalTransac,
                                                 string sTlf,
                                                 string sEmail,
                                                 string sCodigoUsuario,
                                                 string sCedRealizaTransa,
                                                 string sNomRealizaTransa,
                                                 string sCodTipoId,
                                                 out string sNumPago,
                                                 out string sPVError,
                                                 out string sError,

                                                 //Detalle
                                                 DataTable dtDetalle)
        {

            string sNumTrx = "";
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_RECAUDACION_MUNICIPIO.P_GRABA_CABECERA_PUCARA";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigoSucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pv_identificacion", OracleDbType.NVarchar2, 15)).Value = sIdentificacion;
            myCMD.Parameters.Add(new OracleParameter("Pv_Nombres", OracleDbType.NVarchar2, 100)).Value = sNombres;
            myCMD.Parameters.Add(new OracleParameter("Pv_EsSocio", OracleDbType.NVarchar2, 2)).Value = sEsSocio;
            myCMD.Parameters.Add(new OracleParameter("Pv_ClaveCatastral", OracleDbType.NVarchar2)).Value = sClaveCatastral;
            myCMD.Parameters.Add(new OracleParameter("Pn_ValorRecaudado", OracleDbType.Decimal)).Value = sValRecaudado == "" ? "0" : sValRecaudado;
            myCMD.Parameters.Add(new OracleParameter("Pn_ValorComision", OracleDbType.Decimal)).Value = sValComision == "" ? "0" : sValComision;
            myCMD.Parameters.Add(new OracleParameter("Pn_ValTotalTransac", OracleDbType.Decimal)).Value = sValTotalTransac == "" ? "0" : sValTotalTransac;
            myCMD.Parameters.Add(new OracleParameter("Pv_Telefono", OracleDbType.NVarchar2)).Value = sTlf;
            myCMD.Parameters.Add(new OracleParameter("Pv_eMail", OracleDbType.NVarchar2)).Value = sEmail;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoUsuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pv_ced_realiza_transa", OracleDbType.NVarchar2)).Value = sCedRealizaTransa;
            myCMD.Parameters.Add(new OracleParameter("Pv_nomb_realiza_transa", OracleDbType.NVarchar2)).Value = sNomRealizaTransa;
            myCMD.Parameters.Add(new OracleParameter("PV_TIPO_IDENTIFICACION", OracleDbType.NVarchar2, 2)).Value = sCodTipoId;


            OracleParameter paramter0 = myCMD.Parameters.Add("Pn_NumeroPago", OracleDbType.Decimal);
            paramter0.Direction = ParameterDirection.Output;
            OracleParameter paramter1 = myCMD.Parameters.Add("Pn_NumeroTrx", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sNumPago = Convert.ToString(paramter0.Value);
            sNumTrx = Convert.ToString(paramter1.Value);
            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            if (r && sPVError.Trim().Length == 0 && sError.Trim().Length == 0)
            {

                for (int i = 0; i < dtDetalle.Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_RECAUDACION_MUNICIPIO.P_GRABA_DETALLE_PUCARA";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("Pn_codigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigoSucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                    myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("Pv_identificacion", OracleDbType.NVarchar2, 15)).Value = sIdentificacion;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Nombres", OracleDbType.NVarchar2, 100)).Value = sNombres;
                    myCMD.Parameters.Add(new OracleParameter("Pv_EsSocio", OracleDbType.NVarchar2, 2)).Value = sEsSocio;
                    myCMD.Parameters.Add(new OracleParameter("Pv_ClaveCatastral", OracleDbType.NVarchar2)).Value = sClaveCatastral;
                    myCMD.Parameters.Add(new OracleParameter("Pv_CodigoRubroBCE", OracleDbType.NVarchar2)).Value = dtDetalle.Rows[i]["CodRubro"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_DescripRubroBCE", OracleDbType.NVarchar2)).Value = dtDetalle.Rows[i]["DescRubro"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_ValorRubro", OracleDbType.Decimal)).Value = dtDetalle.Rows[i]["ValorRubro"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_NumeroPago", OracleDbType.Decimal)).Value = sNumPago;
                    myCMD.Parameters.Add(new OracleParameter("Pn_NumeroTrx", OracleDbType.Decimal)).Value = sNumTrx;

                    OracleParameter paramter3 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
                    paramter3.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                    if (!r || sPVError.Trim().Length != 0 || sError.Trim().Length != 0)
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

            myTrans.Rollback();
            cn.Close();
            return r;
        }

        public DataSet CargarRecaudacionDiariaPucara(string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_MUNICIPIO.P_RECAUDACION_DIARIA_PUCARA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            myCMD.Parameters.Add("C_RECAUDACION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public Boolean AnularPagoRecaudadoPucara(string sCodigoEmpresa, string sCodUsuario, string sNumPago, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_RECAUDACION_MUNICIPIO.P_ANULACION_RECAUDACION_PUCARA";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_NumeroPago", OracleDbType.Decimal)).Value = sNumPago;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoUsuario", OracleDbType.Decimal)).Value = sCodUsuario;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (r && sPVError.Length == 0 && sError.Length == 0)
            {
                myTrans.Commit();
                cn.Close();
                return r;
            }

            myTrans.Rollback();
            cn.Close();
            return r;
        }

        public DataSet DatosImpresionPucara(string sCodigoEmpresa, string sNumeroPago, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_MUNICIPIO.P_IMPRESION_PUCARA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_NumeroPago", OracleDbType.Decimal)).Value = sNumeroPago;

            myCMD.Parameters.Add("C_CABECERA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DETALLE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }
    }
}
