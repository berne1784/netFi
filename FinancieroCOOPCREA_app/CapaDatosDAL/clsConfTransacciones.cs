using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
using CapaDatosObjetos;
using CapaDeDatos;

namespace CapaDatosDAL
{
    public class clsConfTransacciones : clsConectar
    {
        public clsConfTransacciones(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        { }

        public clsConfTransacciones(objGeneral obj)
            : base(obj)
        { }

        public DataSet CargarDatosMoneda(string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_SELECCIONA_MONEDA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("C_MONEDA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }
        public DataSet CargarDatosTransa(string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_SELECCIONA_TRANSA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("C_TRANSA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }
        public DataSet CargarP_SELECCIONA_PRODUCTOS_TIPOCLI(string sCodigoEmpresa, string sCodigoMoneda, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_SELECCIONA_PRODUCTOS_TIPOCLI", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add("C_PRODUCTOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }
        public DataSet CargarDatosP_SELECCIONA_TRANSACCIONES(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoProdcuto, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_SELECCIONA_TRANSACCIONES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProdcuto;
            myCMD.Parameters.Add("C_TRANSACCIONES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }
        public DataSet CargarDatosP_SELECCIONA_CONCEPTOSTRANSAC(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoProdcuto,
                                                                string sCodigoTransaccion, string sCodigoConcepto, string sContabiliza,
                                                                out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_SELECCIONA_CONCEPTOSTRANSAC", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProdcuto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.NVarchar2)).Value = sCodigoConcepto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Contabiliza", OracleDbType.Decimal)).Value = sContabiliza;
            myCMD.Parameters.Add("C_CONCEPTOSTRANS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }
        public DataSet CargarDatosP_SELECCIONA_PRODUCTOS(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoProdcuto, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_SELECCIONA_PRODUCTOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.NVarchar2)).Value = sCodigoProdcuto;
            myCMD.Parameters.Add("C_PRODUCTOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }


        //27/11/2015
        //***********************Configuraciones/ConfiguracionTransacciones.aspx
        public Boolean GrabarDatosP_INSERT_PRODUCTOS(string sAccion,string sCodigoUsuario, string sCodigoEmpresa, string sCodigoMoneda, string sCodigoProdcuto, string sDescripcion,
                                                     string sEstado, string sCodigoTransaccion, string sCodigoProcesoContable, out string sMensaje, out string sPVError, out string sError)
        {

            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_INSERT_PRODUCTOS", cn);
            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2, 200)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProdcuto;
            myCMD.Parameters.Add(new OracleParameter("Pv_Descripcion", OracleDbType.NVarchar2, 200)).Value = sDescripcion;
            myCMD.Parameters.Add(new OracleParameter("Pv_Estado", OracleDbType.NVarchar2, 200)).Value = sEstado;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_proceso_contable", OracleDbType.Decimal)).Value = sCodigoProcesoContable;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Mensaje", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sMensaje = Convert.ToString(paramter1.Value);

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sPVError.Trim().Length != 0 || sError.Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Commit();
                cn.Close();
            }
            return r;
        }


        public Boolean GrabarDatosP_INSERT_PRODUCTO_TIPOCLI(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoProdcuto, string sAsigna,
                                                            out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_INSERT_PRODUCTO_TIPOCLI", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProdcuto;
            myCMD.Parameters.Add(new OracleParameter("Pv_Asigna", OracleDbType.NVarchar2)).Value = sAsigna;
            OracleParameter paramter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminar(myCMD, out sError);
            sPVError = paramter.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter.Value.ToString();
            return r;
        }

        //23/01/2018
        //****************************Configuraciones/ConfiguracionTransacciones.aspx
        public Boolean GrabarDatosP_INSERT_CONCEPTOSTRANSAC(string sAccion, string sCodigoUsuario, string sCodigoEmpresa, string sCodigoMoneda, string sCodigoProdcuto, string sCodigoTransaccion,
                                                            string sCodigoConcepto, string sDescripcion, string sVisualiza, string sAbreviado, string sAfectaCaja,
                                                            string sContabiliza, string sIdTransaccion, string sValTransaccion, out string sMensaje, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_INSERT_CONCEPTOSTRANSAC", cn);
            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2, 200)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProdcuto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodigoConcepto;
            myCMD.Parameters.Add(new OracleParameter("Pv_Descripcion", OracleDbType.NVarchar2, 200)).Value = sDescripcion;
            myCMD.Parameters.Add(new OracleParameter("Pv_Visualiza", OracleDbType.NVarchar2, 200)).Value = sVisualiza;
            myCMD.Parameters.Add(new OracleParameter("Pv_Abreviado", OracleDbType.NVarchar2, 200)).Value = sAbreviado;
            myCMD.Parameters.Add(new OracleParameter("Pv_Afecta_Caja", OracleDbType.NVarchar2, 200)).Value = sAfectaCaja;
            myCMD.Parameters.Add(new OracleParameter("Pv_Contabiliza", OracleDbType.NVarchar2, 200)).Value = sContabiliza;
            myCMD.Parameters.Add(new OracleParameter("Pn_Id_Transa", OracleDbType.Decimal)).Value = sIdTransaccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_Valor_Transa", OracleDbType.Decimal)).Value = sValTransaccion;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Mensaje", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sMensaje = Convert.ToString(paramter1.Value);

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sPVError.Trim().Length != 0 || sError.Length != 0)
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

        public DataSet CargarDatosP_SELECCIONA_PARAM_CAPTA(string sCodigoEmpresa, string sCodigoProducto, string sCodigoMoneda, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_SELECCIONA_PARAM_CAPTA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add("C_PARAMETROS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarDatosP_SELECCIONA_TIPOS_INTERES(string sCodigoEmpresa, string sCodigoProducto, string sCodigoMoneda, string sCodigoCap, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_SELECCIONA_TIPOS_INTERES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_producto", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_capta_vista", OracleDbType.Decimal)).Value = sCodigoCap;
            myCMD.Parameters.Add("C_TIPOS_INT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarDatosP_SELECCIONA_CONF_CAPITALIZA(string sCodigoEmpresa, string sCodigoProducto, string sCodigoMoneda, string sCodigoCap, string sCodigoCapitalizacion, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_SELECCIONA_CONF_CAPITALIZA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_producto", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_capta_vista", OracleDbType.Decimal)).Value = sCodigoCap;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_capitalizacion", OracleDbType.NVarchar2)).Value = sCodigoCapitalizacion;
            myCMD.Parameters.Add("C_CONF_CAPITALIZA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarDatosP_SELECCIONA_CONF_INTERES(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoProducto, string sCodigoCap, string sCodigoCapVist, string sCodigoRango, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_SELECCIONA_CONF_INTERES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_capta_vista", OracleDbType.Decimal)).Value = sCodigoCap;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_tip_int_capta_vista", OracleDbType.Decimal)).Value = sCodigoCapVist;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Rango", OracleDbType.NVarchar2)).Value = sCodigoRango;
            myCMD.Parameters.Add("C_CONF_INT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public Boolean GrabarDatosP_INGRESO_CONF_INTERES_CAPTA(string sCodigoRango, string sRangoInicio, string sRangoFinal, string sTipo,
                                                            string sPeriocidad, string sFechaVigencia, string sBaseCal1, string sBaseCal2, string sCodigoEmpresa,
                                                            string sCodigoProdcuto, string sCodigoCapVista, string sCodigoTipoIntCapVista, string sTasa,
                                                            string sCodigoMoneda, string sFechaVigFinal, string sRangoInicioT, string sRangoFinalT,
                                                            out string sCodDev, out string sMensaje, out string sError)
        {
            Decimal sDecimal;
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_INGRESO_CONF_INTERES_CAPTA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            OracleParameter paramter = myCMD.Parameters.Add("Pn_Codigo_Rango", OracleDbType.NVarchar2, 200);
            paramter.Direction = ParameterDirection.InputOutput;
            paramter.Value = sCodigoRango;
            myCMD.Parameters.Add(new OracleParameter("Pn_Rango_Inicial", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sRangoInicio, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("Pn_Rango_Final", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sRangoFinal, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("Pv_Tipo", OracleDbType.NVarchar2)).Value = sTipo;
            myCMD.Parameters.Add(new OracleParameter("Pv_Periodicidad", OracleDbType.NVarchar2)).Value = sPeriocidad;
            myCMD.Parameters.Add(new OracleParameter("Pd_Fecha_Vigencia_Inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(sFechaVigencia));
            myCMD.Parameters.Add(new OracleParameter("Pn_Base_Calculo1", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sBaseCal1, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("Pn_Base_Calculo2", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sBaseCal2, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProdcuto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Capta_Vista", OracleDbType.Decimal)).Value = sCodigoCapVista;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Tip_Int_Capta_Vista", OracleDbType.Decimal)).Value = sCodigoTipoIntCapVista;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tasa", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sTasa, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pd_Fecha_Vigencia_Final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(sFechaVigFinal));
            myCMD.Parameters.Add(new OracleParameter("Pn_Rango_Inicial_Tiempo", OracleDbType.Decimal)).Value = sRangoInicioT;
            myCMD.Parameters.Add(new OracleParameter("Pn_Rango_Final_Tiempo", OracleDbType.Decimal)).Value = sRangoFinalT;
            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Mensaje", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminar(myCMD, out sError);
            sCodDev = paramter.Value.ToString();
            sMensaje = paramter1.Value.ToString();
            return r;
        }

        //26/11/2015
        //**********************Configuracion/ConfiguracionTransacciones.aspx
        public Boolean GrabarDatosP_INGRESO_CONF_CAPITA_CAPTA(string sAccion, string sCodigoUsuario, string sCodigoCapitalizacion, string sCodigoProdcuto, string sCodigoCapVista, string sCodigoEmpresa,
                                                        string sCodigoMoneda, string sTipo, string sValor, string sPeriocidad, string sFormaProceso,
                                                        out string sCodDev, out string sMensaje, out string sPV_Error, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_INGRESO_CONF_CAPITA_CAPTA", cn);
            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2, 200)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            
            OracleParameter paramter = myCMD.Parameters.Add("Pn_CODIGO_PARA_CAPITALIZA", OracleDbType.NVarchar2, 200);
            paramter.Direction = ParameterDirection.InputOutput;
            paramter.Value = sCodigoCapitalizacion;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProdcuto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Capta_Vista", OracleDbType.Decimal)).Value = sCodigoCapVista;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pv_Tipo_Proceso", OracleDbType.NVarchar2)).Value = sTipo;
            myCMD.Parameters.Add(new OracleParameter("Pn_Valor", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sValor, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("Pv_Periocidad", OracleDbType.NVarchar2)).Value = sPeriocidad;
            myCMD.Parameters.Add(new OracleParameter("Pv_Forma_Proceso", OracleDbType.NVarchar2)).Value = sFormaProceso;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Mensaje", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;


            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sMensaje = Convert.ToString(paramter1.Value);
            sCodDev = paramter.Value.ToString();

            sPV_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sPV_Error.Trim().Length != 0 || sError.Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Commit();
                cn.Close();
            }
            return r;
        }

        public Boolean GrabarDatosP_ACTUALIZA_TIPOS_INTERES(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoProdcuto, string sCodigoCapVista,
                                                    string sCodigoTipoIntCapVista, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_ACTUALIZA_TIPOS_INTERES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_producto", OracleDbType.Decimal)).Value = sCodigoProdcuto;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_capta_vista", OracleDbType.Decimal)).Value = sCodigoCapVista;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cod_Tip_int_capta_vista", OracleDbType.Decimal)).Value = sCodigoTipoIntCapVista;
            Boolean r = GrabarActualizarEliminar(myCMD, out sError);
            return r;
        }

        public Boolean GrabarDatosP_ASIGNA_PARAMETROS_CONF(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoProdcuto,
                                                           out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_ASIGNA_PARAMETROS_CONF", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_producto", OracleDbType.Decimal)).Value = sCodigoProdcuto;
            OracleParameter paramter = myCMD.Parameters.Add("lv_error", OracleDbType.NVarchar2, 200);
            paramter.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminar(myCMD, out sError);
            sPVError = paramter.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter.Value.ToString();
            return r;
        }

        public DataSet CargarDatosP_SELECCCIONA_CONTA(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoProducto, string sCodigoTransaccion, string sCodigoConcepto, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_SELECCCIONA_CONTA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodigoConcepto;
            myCMD.Parameters.Add("C_CABECERA_CONTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DETALLE_CONTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_PROCESOS_CONTABLES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarDatosP_SELECCCIONA_PROCCONT(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoProcCont, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_SELECCCIONA_PROCCONT", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_ProcCont", OracleDbType.Decimal)).Value = sCodigoProcCont;
            myCMD.Parameters.Add("C_CAB_PROC_CONTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DET_PROC_CONTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarDatos(string sCodigoPeriodo, string sCodigoEmpresa, string sCodigoSucursal,
                            string sCodigoAgencia, string sCodigoMoneda, string sCodigoDocumento,
                            string sDescripcionDocumento, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONTABILIDAD.lsttipodocumentos", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("codigoperiodo", OracleDbType.Decimal)).Value = sCodigoPeriodo;
            comando.Parameters.Add(new OracleParameter("codigoempresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            comando.Parameters.Add(new OracleParameter("codigosucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            comando.Parameters.Add(new OracleParameter("codigoagencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            comando.Parameters.Add(new OracleParameter("codigomoneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            comando.Parameters.Add(new OracleParameter("codigotipodocumento", OracleDbType.NVarchar2)).Value = sCodigoDocumento;
            comando.Parameters.Add(new OracleParameter("descripciontipodocumento", OracleDbType.NVarchar2)).Value = sDescripcionDocumento;
            comando.Parameters.Add("C_DOCUMENTOS1", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            comando.Parameters.Add("C_DOCUMENTOS2", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(comando, out sError);
        }

        public DataSet CargarDatosTipoCuentas(string sCodigoPer, string sCodigoEmp, string sCodigoSuc, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONTABILIDAD.lsttipocuentas", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("periodop", OracleDbType.NVarchar2)).Value = sCodigoPer;
            comando.Parameters.Add(new OracleParameter("empresap", OracleDbType.NVarchar2)).Value = sCodigoEmp;
            comando.Parameters.Add(new OracleParameter("sucursalp", OracleDbType.NVarchar2)).Value = sCodigoSuc;
            comando.Parameters.Add("C_TIPOCUENTAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(comando, out sError);
        }

        public DataSet CargarDatosP_LISTA_TIPO_CUENTAS_CONT(string sCodigoEmp, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_LISTA_TIPO_CUENTAS_CONT", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmp;
            comando.Parameters.Add("C_TIPO_CUENTAS_CONT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(comando, out sError);
        }

        public DataSet CargarDatosP_LISTA_PROCCONT(string sCodigoEmp, string sCodigoMoneda, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_LISTA_PROCCONT", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmp;
            comando.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            comando.Parameters.Add("C_PROC_CONTABLES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(comando, out sError);
        }

        public Boolean GrabarDatosP_INSERT_PROC_CONTA_TN(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoProcContable, string sCodigoProducto,
                                                            string sCodigoTrasaccion, string sCodigoConcepto, string sTipo, string sForzaContabilizacion,
                                                            out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_INSERT_PROC_CONTA_TN", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_proc_contable", OracleDbType.Decimal)).Value = sCodigoProcContable;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTrasaccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodigoConcepto;
            myCMD.Parameters.Add(new OracleParameter("Pv_tipo", OracleDbType.NVarchar2)).Value = sTipo;
            myCMD.Parameters.Add(new OracleParameter("Pv_forzar_contabilizacion", OracleDbType.NVarchar2)).Value = sForzaContabilizacion;
            OracleParameter paramter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminar(myCMD, out sError);
            sPVError = paramter.Value.ToString().Equals("NULL") ? "" : paramter.Value.ToString();
            return r;
        }

        public Boolean GrabarDatosP_INSERT_TRANSACCIONES_TN(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoProducto, string sCodigoTrasaccion,
                                                        string sCodigoConcepto, string sRubroTransaccion, string sComConcepto, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_INSERT_TRANSACCIONES_TN", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTrasaccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_concepto", OracleDbType.Decimal)).Value = sCodigoConcepto;
            myCMD.Parameters.Add(new OracleParameter("Pv_rubro_o_transaccion", OracleDbType.NVarchar2)).Value = sRubroTransaccion;
            myCMD.Parameters.Add(new OracleParameter("Pv_com_concepto", OracleDbType.NVarchar2)).Value = sComConcepto;
            OracleParameter paramter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminar(myCMD, out sError);
            sPVError = paramter.Value.ToString().Equals("NULL") ? "" : paramter.Value.ToString();
            return r;
        }

        public Boolean GrabarDatosP_INSERT_CONCEPTOS_TN(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoProducto, string sCodigoTrasaccion,
                                                        string sCodigoConcepto, string sComReingreso, string sCodigoTipoCuenta, string sCutaAnt, string sCuentaCodigo,
                                                        string sComConcepto, string sComCredDeb, string sComCompromiso, string sComDevenGa, string sComDevenIn,
                                                        string sCodigoCampo, string sCampoReg, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_INSERT_CONCEPTOS_TN", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTrasaccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_concepto", OracleDbType.Decimal)).Value = sCodigoConcepto;
            myCMD.Parameters.Add(new OracleParameter("Pn_com_reingreso", OracleDbType.Decimal)).Value = sComReingreso;
            myCMD.Parameters.Add(new OracleParameter("Pn_tip_cue_codigo", OracleDbType.Decimal)).Value = sCodigoTipoCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pv_cue_codigo_anterior", OracleDbType.NVarchar2)).Value = sCutaAnt;
            myCMD.Parameters.Add(new OracleParameter("Pv_cue_codigo", OracleDbType.NVarchar2)).Value = sCuentaCodigo;
            myCMD.Parameters.Add(new OracleParameter("Pv_com_concepto", OracleDbType.NVarchar2)).Value = sComConcepto;
            myCMD.Parameters.Add(new OracleParameter("Pv_com_cre_deb", OracleDbType.NVarchar2)).Value = sComCredDeb;
            myCMD.Parameters.Add(new OracleParameter("Pn_com_compromiso", OracleDbType.Decimal)).Value = sComCompromiso;
            myCMD.Parameters.Add(new OracleParameter("Pn_com_deven_ga", OracleDbType.Decimal)).Value = sComDevenGa;
            myCMD.Parameters.Add(new OracleParameter("Pn_com_deven_in", OracleDbType.Decimal)).Value = sComDevenIn;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_campo", OracleDbType.NVarchar2)).Value = sCodigoCampo;
            myCMD.Parameters.Add(new OracleParameter("Pv_Estado_Registro", OracleDbType.NVarchar2)).Value = sCampoReg;
            OracleParameter paramter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminar(myCMD, out sError);
            sPVError = paramter.Value.ToString().Equals("NULL") ? "" : paramter.Value.ToString();
            return r;
        }

        public DataSet CargarDatosP_SELECCIONA_OT_TRANSACCIONES(string sCodigoEmp, string sCodigoMoneda, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_SELECCIONA_OT_TRANSACCIONES", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmp;
            comando.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            comando.Parameters.Add("C_OTRAS_TRANSACCIONES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(comando, out sError);
        }

        public DataSet CargarDatosP_SELECCIONA_OT_CONCEPTOS(string sCodigoEmp, string sCodigoMoneda, string sCodigoTransaccion, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_SELECCIONA_OT_CONCEPTOS", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmp;
            comando.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            comando.Parameters.Add(new OracleParameter("Pn_codigo_ot_transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccion;
            comando.Parameters.Add("C_OT_CONCEPTOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(comando, out sError);
        }

        public DataSet CargarDatosP_SELECCIONA_FORMAS_CONTAB_OT(string sCodigoEmp, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_SELECCIONA_FORMAS_CONTAB_OT", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmp;
            comando.Parameters.Add("C_FORMAS_CONTABILIZA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(comando, out sError);
        }

        public DataSet CargarDatosP_SELECCIONA_PROCCONT_OT(string sCodigoEmp, string sCodigoMoneda, string sCodigoContabiliza,
                                                           string sCodigoTransaccion, string sCodigoConcepto, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_SELECCIONA_PROCCONT_OT", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmp;
            comando.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            comando.Parameters.Add(new OracleParameter("Pn_codigo_formaContab_ot", OracleDbType.Decimal)).Value = sCodigoContabiliza;
            comando.Parameters.Add(new OracleParameter("Pn_codigo_ot_transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccion;
            comando.Parameters.Add(new OracleParameter("Pn_codigo_concepto_ot", OracleDbType.Decimal)).Value = sCodigoConcepto;
            comando.Parameters.Add("C_PROCCONT_OT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(comando, out sError);
        }

        public DataSet CargarDatosP_SELECCCIONA_CONTA_OT(string sCodigoEmp, string sCodigoMoneda, string sCodigoTransaccion,
                                                           string sCodigoConcepto, string sCodigoContabiliza, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_SELECCCIONA_CONTA_OT", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmp;
            comando.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            comando.Parameters.Add(new OracleParameter("Pn_Codigo_ot_Transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccion;
            comando.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto_ot", OracleDbType.Decimal)).Value = sCodigoConcepto;
            comando.Parameters.Add(new OracleParameter("Pn_codigo_formaContab_ot", OracleDbType.Decimal)).Value = sCodigoContabiliza;
            comando.Parameters.Add("C_CABECERA_CONTA_OT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            comando.Parameters.Add("C_DETALLE_CONTA_OT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            comando.Parameters.Add("C_PROCESOS_CONTABLES_OT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(comando, out sError);
        }

        public Boolean GrabarDatosP_INSERT_PROC_CONTA_OT(string sAccion, string sCodigoUsuario, string sCodigoEmpresa, string sCodigoMoneda, string sCodigoProcContable, string sCodigoTrasaccion,
                                                        string sCodigoConcepto, string sTipo, string sCodigoContabilizacion, out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_INSERT_PROC_CONTA_OT", cn);
            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_ACCION", OracleDbType.NVarchar2, 200)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_proc_contable", OracleDbType.Decimal)).Value = sCodigoProcContable;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_ot_transaccion", OracleDbType.Decimal)).Value = sCodigoTrasaccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_concepto_ot", OracleDbType.Decimal)).Value = sCodigoConcepto;
            myCMD.Parameters.Add(new OracleParameter("Pv_tipo", OracleDbType.NVarchar2)).Value = sTipo;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_formaContab_ot", OracleDbType.Decimal)).Value = sCodigoContabilizacion;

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
                cn.Close();
            }
            return r;

        }

        public Boolean GrabarDatosP_INSERT_CABCONTA_OT(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoTrasaccion, string sCodigoConcepto,
                                                        string sRubroTransaccion, string sComConcepto, string sCodigoFormaConta, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_INSERT_CABCONTA_OT", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_ot_Transaccion", OracleDbType.Decimal)).Value = sCodigoTrasaccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_concepto_ot", OracleDbType.Decimal)).Value = sCodigoConcepto;
            myCMD.Parameters.Add(new OracleParameter("Pv_rubro_o_transaccion", OracleDbType.NVarchar2)).Value = sRubroTransaccion;
            myCMD.Parameters.Add(new OracleParameter("Pv_com_concepto", OracleDbType.NVarchar2)).Value = sComConcepto;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_formaContab_ot", OracleDbType.Decimal)).Value = sCodigoFormaConta;
            OracleParameter paramter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminar(myCMD, out sError);
            sPVError = paramter.Value.ToString().Equals("NULL") ? "" : paramter.Value.ToString();
            return r;
        }

        public Boolean GrabarDatosP_INSERT_DETCONTA_OT(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoTrasaccion, string sCodigoConcepto, string sComReingreso,
                                                        string sCodigoTipoCuenta, string sCutaAnt, string sCuentaCodigo, string sComConcepto, string sComCredDeb,
                                                        string sComCompromiso, string sComDevenGa, string sComDevenIn, string sCodigoContabiliza,
                                                        string sCodigoCampo, string sCampoReg, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_INSERT_DETCONTA_OT", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Ot_Transaccion", OracleDbType.Decimal)).Value = sCodigoTrasaccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_concepto_ot", OracleDbType.Decimal)).Value = sCodigoConcepto;
            myCMD.Parameters.Add(new OracleParameter("Pn_com_reingreso", OracleDbType.Decimal)).Value = sComReingreso;
            myCMD.Parameters.Add(new OracleParameter("Pn_tip_cue_codigo", OracleDbType.Decimal)).Value = sCodigoTipoCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pv_cue_codigo_anterior", OracleDbType.NVarchar2)).Value = sCutaAnt;
            myCMD.Parameters.Add(new OracleParameter("Pv_cue_codigo", OracleDbType.NVarchar2)).Value = sCuentaCodigo;
            myCMD.Parameters.Add(new OracleParameter("Pv_com_concepto", OracleDbType.NVarchar2)).Value = sComConcepto;
            myCMD.Parameters.Add(new OracleParameter("Pv_com_cre_deb", OracleDbType.NVarchar2)).Value = sComCredDeb;
            myCMD.Parameters.Add(new OracleParameter("Pn_com_compromiso", OracleDbType.Decimal)).Value = sComCompromiso;
            myCMD.Parameters.Add(new OracleParameter("Pn_com_deven_ga", OracleDbType.Decimal)).Value = sComDevenGa;
            myCMD.Parameters.Add(new OracleParameter("Pn_com_deven_in", OracleDbType.Decimal)).Value = sComDevenIn;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_formaContab_ot", OracleDbType.Decimal)).Value = sCodigoContabiliza;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_campo", OracleDbType.NVarchar2)).Value = sCodigoCampo;
            myCMD.Parameters.Add(new OracleParameter("Pv_Estado_Registro", OracleDbType.NVarchar2)).Value = sCampoReg;
            OracleParameter paramter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminar(myCMD, out sError);
            sPVError = paramter.Value.ToString().Equals("NULL") ? "" : paramter.Value.ToString();
            return r;
        }

        public DataSet CargarDatosP_SELECCIONA_OTRAS_TRANSAC(string sCodigoEmp, string sCodigoMoneda, string sCodigoTransaccion, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_SELECCIONA_OTRAS_TRANSAC", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmp;
            comando.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            comando.Parameters.Add(new OracleParameter("Pn_codigo_ot_transaccion", OracleDbType.NVarchar2)).Value = sCodigoTransaccion;
            comando.Parameters.Add("C_OTRAS_TRANSACCIONES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(comando, out sError);
        }

        public DataSet CargarDatosP_SELECCIONA_CONCEPTRANSA_OT(string sCodigoEmp, string sCodigoMoneda, string sCodigoTransaccion, string sCodigoConcepto,
                                                           out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_SELECCIONA_CONCEPTRANSA_OT", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmp;
            comando.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            comando.Parameters.Add(new OracleParameter("Pn_codigo_ot_transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccion;
            comando.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto_ot", OracleDbType.NVarchar2)).Value = sCodigoConcepto;
            comando.Parameters.Add("C_CONCEPTOSTRANSA_OT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(comando, out sError);
        }

        public Boolean GrabarDatosP_INSERT_TRANSACCIONES_OT(string sAccion,string sCodigoUsuario, string sCodigoEmpresa, string sCodigoMoneda, string sCodigoTrasaccion, string sDescripcion,
                                                           string sDebCre, out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_INSERT_TRANSACCIONES_OT", cn);
            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2, 200)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_ot_Transaccion", OracleDbType.Decimal)).Value = sCodigoTrasaccion;
            myCMD.Parameters.Add(new OracleParameter("Pv_Descripcion", OracleDbType.NVarchar2, 200)).Value = sDescripcion;
            myCMD.Parameters.Add(new OracleParameter("Pv_DebCre", OracleDbType.NVarchar2, 200)).Value = sDebCre;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPV_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sPV_Error.Trim().Length != 0 || sError.Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Commit();
                cn.Close();
            }
            return r;
        }

        public Boolean GrabarDatosP_INSERT_CONCEPTOSTRANSAC_OT(string sAccion, string sCodigoUsuario, string sCodigoEmpresa, string sCodigoMoneda, string sCodigoTrasaccion, string sCodigoConcepto,
                                                               string sDescripcion, string sAbreviado, string sVisualiza, string sAfectaCaja, string sContabiliza,
                                                               string sIdTransaccion, out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_INSERT_CONCEPTOSTRANSAC_OT", cn);
            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2, 200)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_ot_Transaccion", OracleDbType.Decimal)).Value = sCodigoTrasaccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto_ot", OracleDbType.Decimal)).Value = sCodigoConcepto;
            myCMD.Parameters.Add(new OracleParameter("Pv_Descripcion", OracleDbType.Varchar2)).Value = sDescripcion;
            myCMD.Parameters.Add(new OracleParameter("Pv_Visualiza", OracleDbType.Varchar2)).Value = sVisualiza;
            myCMD.Parameters.Add(new OracleParameter("Pv_Abreviado", OracleDbType.Varchar2)).Value = sAbreviado;
            myCMD.Parameters.Add(new OracleParameter("Pv_Afecta_Caja", OracleDbType.Varchar2)).Value = sAfectaCaja;
            myCMD.Parameters.Add(new OracleParameter("Pv_Contabiliza", OracleDbType.Varchar2)).Value = sContabiliza;
            myCMD.Parameters.Add(new OracleParameter("Pn_Id_Transa", OracleDbType.Decimal)).Value = sIdTransaccion;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPV_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sPV_Error.Trim().Length != 0 || sError.Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Commit();
                cn.Close();
            }
            return r;
        }

        //26/11/2015
        //***********************Configuraciones/ConfiguracioTransacciones.aspx
        public Boolean GrabarInteres(string sAccion, string sCodigoUsuario, string sCodrango, string sRangoIni, string sRanFin, string sTipo, string sPeriodicidad, string sFecVigIni,
                                    string sBaseCal1, string sBaseCal2, string sCodEmpresa, string sCodPro, string sCodCapVista,
                                    string sCodTipIntCapVista, string sTasa, string sCodMoneda, string sFecVigFinal, string sRanIniTiem,
                                    string sRanFinTiem, string canal, out string sMensaje, out string sPV_Error, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("pk_conf_productos_captaciones.P_INGRESO_CONF_INTERES_CAPTA", cn);
            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2, 200)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            
            OracleParameter paramter0 = myCMD.Parameters.Add("pn_codigo_rango", OracleDbType.NVarchar2, 200);
            paramter0.Direction = ParameterDirection.InputOutput;
            paramter0.Value = sCodrango;

            myCMD.Parameters.Add(new OracleParameter("pn_rango_inicial", OracleDbType.Decimal)).Value = sRangoIni;
            myCMD.Parameters.Add(new OracleParameter("pn_rango_final", OracleDbType.Decimal)).Value = sRanFin;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo", OracleDbType.NVarchar2, 200)).Value = sTipo;
            myCMD.Parameters.Add(new OracleParameter("pv_periodicidad", OracleDbType.NVarchar2, 200)).Value = sPeriodicidad;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_vigencia_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecVigIni).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pn_base_calculo1", OracleDbType.Decimal)).Value = sBaseCal1;
            myCMD.Parameters.Add(new OracleParameter("pn_base_calculo2", OracleDbType.Decimal)).Value = sBaseCal2;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = sCodPro;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_capta_vista", OracleDbType.Decimal)).Value = sCodCapVista;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_tip_int_capta_vista", OracleDbType.Decimal)).Value = sCodTipIntCapVista;
            myCMD.Parameters.Add(new OracleParameter("pn_tasa", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sTasa, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_vigencia_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecVigFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pn_rango_inicial_tiempo", OracleDbType.Decimal)).Value = sRanIniTiem;
            myCMD.Parameters.Add(new OracleParameter("pn_rango_final_tiempo", OracleDbType.Decimal)).Value = sRanFinTiem;
            myCMD.Parameters.Add(new OracleParameter("Pv_canal", OracleDbType.NVarchar2, 200)).Value = canal;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sMensaje = Convert.ToString(paramter1.Value);

            sPV_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sPV_Error.Trim().Length != 0 || sError.Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Commit();
                cn.Close();
            }
            return r;
        }

        //01/12/2015
        //***********************ConfiguracionContableTransacciones.aspx
        public DataSet CargarSeleccionaConta(string sCodigoEmp, string sCodigoMoneda, string sCodProducto, string sCodTransa, string sCodConcepto, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_SELECCCIONA_CONTA", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmp;
            comando.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            comando.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodProducto;
            comando.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodTransa;
            comando.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodConcepto;

            comando.Parameters.Add("C_CABECERA_CONTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            comando.Parameters.Add("C_DETALLE_CONTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            comando.Parameters.Add("C_PROCESOS_CONTABLES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(comando, out sError);
        }

        //02/12/2015
        //***********************ConfiguracionContableTransacciones.aspx
        public DataSet CargarCodigoCampo(out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_CARGA_CAMPOS_CONTABILIZA", cn);
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.Add("C_CONTABILIZA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(comando, out sError);
        }

        //03/12/2015
        //***********************ConfiguracionContableTransacciones.aspx
        public DataSet CargarProcesoContables(string sCodEmpresa, string sCodMoneda, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_LISTA_PROCCONT", cn);
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            comando.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodMoneda;

            comando.Parameters.Add("C_PROC_CONTABLES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(comando, out sError);
        }

        //03/12/2015
        //***********************ConfiguracionContableTransacciones.aspx
        public DataSet CargarContabilizaProContables(string sCodEmpresa, string sCodMoneda, string sCodProCont, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_SELECCCIONA_PROCCONT", cn);
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            comando.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodMoneda;
            comando.Parameters.Add(new OracleParameter("Pn_Codigo_ProcCont", OracleDbType.Decimal)).Value = sCodProCont;

            comando.Parameters.Add("C_CAB_PROC_CONTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            comando.Parameters.Add("C_DET_PROC_CONTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(comando, out sError);
        }

        //03/12/2015
        //***********************ConfiguracionContableTransacciones.aspx
        public DataSet ListarTiposCuenta(string sCodEmpresa, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_LISTA_TIPO_CUENTAS_CONT", cn);
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;

            comando.Parameters.Add("C_TIPO_CUENTAS_CONT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(comando, out sError);
        }


        //04/12/2015
        //***********************ConfiguracionContableTransacciones.aspx
        public DataSet ListarCuentas(string sCodEmpresa, string sCodMoneda, string sCodTipCuenta, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_LISTA_PLAN_CTAS_CONT", cn);
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            comando.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodMoneda;
            comando.Parameters.Add(new OracleParameter("Pn_tip_cue_codigo", OracleDbType.Decimal)).Value = sCodTipCuenta;

            comando.Parameters.Add("C_CUENTAS_CONTABLES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(comando, out sError);
        }

        //07/12/2015
        //***********************ConfiguracionContableTransacciones.aspx
        public DataSet ListarTipoDocumento(string sCodEmpresa, string sCodMoneda, out string sPvError, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_SELEC_TIPO_DOC", cn);
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            comando.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodMoneda;

            comando.Parameters.Add("C_TIPO_DOCUMENTOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = comando.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(comando, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }


        //09/12/2015
        //***********************Configuraciones/ConfiguracionContableTransacciones.aspx
        public DataSet CargarCuentasNombre(string sCodigoPer, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoMoneda, string sCodigoTipoCuenta,
                                                    string sNumeroCuenta, string sNombreCuenta, string sMovimiento, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONTABILIDAD.lstplancuentasnormal", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("periodop", OracleDbType.NVarchar2)).Value = sCodigoPer;
            comando.Parameters.Add(new OracleParameter("empresap", OracleDbType.NVarchar2)).Value = sCodigoEmpresa;
            comando.Parameters.Add(new OracleParameter("sucursalp", OracleDbType.NVarchar2)).Value = sCodigoSucursal;
            comando.Parameters.Add(new OracleParameter("codigomoneda", OracleDbType.NVarchar2)).Value = sCodigoMoneda;
            comando.Parameters.Add(new OracleParameter("codigotipocuenta", OracleDbType.NVarchar2)).Value = sCodigoTipoCuenta;
            comando.Parameters.Add(new OracleParameter("cuentanumero", OracleDbType.NVarchar2)).Value = sNumeroCuenta;
            comando.Parameters.Add(new OracleParameter("cuentanombre", OracleDbType.NVarchar2)).Value = sNombreCuenta;
            comando.Parameters.Add(new OracleParameter("movimiento", OracleDbType.NVarchar2)).Value = sMovimiento;
            comando.Parameters.Add("C_PLANCUENTAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(comando, out sError);
        }

        //******11/12/2015
        //***********************Configuraciones/ConfiguracionContableTransacciones.aspx
        public Boolean GrabarCabContaTransa(string sCodEmpresa,string sCodigoUsuario, string sCodMoneda, string sCodProducto, string sCodTransa, string sCodConcepto,
                                            string sCodTipDoc, string sComConcepto, string sComEstado, string sAccion, DataSet dtDetalle, out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("pk_conf_productos_captaciones.P_GRABA_CAB_CONTA_TRANSA_TN", cn);
            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodTransa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_concepto", OracleDbType.Decimal, 200)).Value = sCodConcepto;
            myCMD.Parameters.Add(new OracleParameter("Pn_tip_doc_codigo", OracleDbType.Decimal)).Value = sCodTipDoc;
            myCMD.Parameters.Add(new OracleParameter("Pv_com_concepto", OracleDbType.NVarchar2, 200)).Value = sComConcepto;
            myCMD.Parameters.Add(new OracleParameter("Pv_com_estado", OracleDbType.NVarchar2, 200)).Value = sComEstado;
            myCMD.Parameters.Add(new OracleParameter("Pv_accion", OracleDbType.NVarchar2, 200)).Value = sAccion;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPV_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (r && sPV_Error.Trim().Length == 0 && sError.Length == 0)
            {
                if (sAccion == "GRABAR")
                {
                    for (int i = 0; i < dtDetalle.Tables["ConfigConta"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "pk_conf_productos_captaciones.P_GRABA_DET_CONTA_TRANSA_TN";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodMoneda;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodProducto;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodTransa;
                        myCMD.Parameters.Add(new OracleParameter("Pn_codigo_concepto", OracleDbType.Decimal)).Value = sCodConcepto;
                        myCMD.Parameters.Add(new OracleParameter("Pn_com_reingreso", OracleDbType.Decimal)).Value = dtDetalle.Tables["ConfigConta"].Rows[i]["Pn_com_reingreso"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_tip_cue_codigo", OracleDbType.Decimal)).Value = dtDetalle.Tables["ConfigConta"].Rows[i]["Pn_tip_cue_codigo"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pv_cue_codigo ", OracleDbType.NVarchar2, 200)).Value = dtDetalle.Tables["ConfigConta"].Rows[i]["Pv_cue_codigo"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pv_com_concepto", OracleDbType.NVarchar2, 200)).Value = dtDetalle.Tables["ConfigConta"].Rows[i]["Pv_com_concepto"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pv_com_cre_deb", OracleDbType.NVarchar2, 200)).Value = dtDetalle.Tables["ConfigConta"].Rows[i]["Pv_com_cre_deb"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_com_compromiso", OracleDbType.Decimal)).Value = dtDetalle.Tables["ConfigConta"].Rows[i]["Pn_com_compromiso"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_com_deven_ga", OracleDbType.Decimal)).Value = dtDetalle.Tables["ConfigConta"].Rows[i]["Pn_com_deven_ga"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_com_deven_in", OracleDbType.Decimal)).Value = dtDetalle.Tables["ConfigConta"].Rows[i]["Pn_com_deven_in"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_codigo_campo  ", OracleDbType.Decimal)).Value = dtDetalle.Tables["ConfigConta"].Rows[i]["Pn_codigo_campo"].ToString();

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPV_Error = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();
                        if (!r || sPV_Error.Length != 0 || sError.Length != 0)
                        {
                            if (sPV_Error.Length != 0)
                            {
                                sPV_Error = "GUARDAR DETALLE : P_GRABA_DET_CONTA_TRANSA_TN : " + sPV_Error;
                            }
                            if (sError.Length != 0)
                            {
                                sError = "ERROR GUARDAR DETALLE : P_GRABA_DET_CONTA_TRANSA_TN : " + sError;
                            }
                            myTrans1.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                }
            }
            else
            {
                if (sPV_Error.Length != 0)
                {
                    sPV_Error = "GUARDAR DATOS CABECERA : P_GRABA_CAB_CONTA_TRANSA_TN : " + sPV_Error;
                }
                if (sError.Length != 0)
                {
                    sError = "ERROR GUARDAR CABECERA : P_GRABA_CAB_CONTA_TRANSA_TN : " + sError;
                }
                myTrans1.Rollback();
                cn.Close();
                return r;
            }


            myTrans1.Commit();
            cn.Close();

            return r;
        }


        //******14/12/2015
        //***********************Configuraciones/ConfiguracionContableTransacciones.aspx
        public Boolean GrabarProcesosContables(string sCodEmpresa, string sCodigoUsuario, string sCodMoneda, string sCodProConta, string sCodProducto, string sCodTransa,
                                               string sCodConcepto, string sTipo, string sForzarConta, string sAccion, out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("pk_conf_productos_captaciones.P_INSERT_PROC_CONTA_TN", cn);
            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_proc_contable", OracleDbType.Decimal)).Value = sCodProConta;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodTransa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodConcepto;
            myCMD.Parameters.Add(new OracleParameter("Pn_tipo", OracleDbType.Decimal)).Value = sTipo;
            myCMD.Parameters.Add(new OracleParameter("Pv_forzar_contabilizacion", OracleDbType.NVarchar2, 200)).Value = sForzarConta;

            myCMD.Parameters.Add(new OracleParameter("PV_accion", OracleDbType.NVarchar2, 200)).Value = sAccion;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPV_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sPV_Error.Trim().Length != 0 || sError.Trim().Length != 0)
            {
                if (sPV_Error.Length != 0)
                {
                    sPV_Error = "GUARDAR PRO. CONTA. : P_INSERT_PROC_CONTA_TN : " + sPV_Error;
                }
                if (sError.Length != 0)
                {
                    sError = "ERROR PRO. CONTA. : P_INSERT_PROC_CONTA_TN : " + sError;
                }
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Commit();
                cn.Close();
            }
            return r;
        }

        //11/10/2016
        //***********************Configuraciones/RubrosTransacciones.aspx
        public DataSet ListaRubTransa(string sCodEmpresa, string sCodMoneda, string sCodProd, string sCodTransa, string sCodConcepto, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_RUBROS_TRANSACCIONES_CAPTA", cn);
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            comando.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodMoneda;
            comando.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodProd;
            comando.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodTransa;
            comando.Parameters.Add(new OracleParameter("Pn_codigo_concepto", OracleDbType.Decimal)).Value = sCodConcepto;

            comando.Parameters.Add("C_RUBROS_TRANSA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(comando, out sError);

            return dt;
        }

        public DataSet CARGAR_CODIGO_CAMPO(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PROCESOS_CONTABLES.P_LISTA_CODIGO_CAMPO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("C_COD_CAMPO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarEstadoCartera(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PROCESOS_CONTABLES.P_CARGAR_ESTADO_CARTERA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("C_ESTADO_CARTERA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CARGAR_ESTADO_COMPROBANTE(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PROCESOS_CONTABLES.P_CARGAR_ESTADO_COMPROBANTE", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("C_ESTADO_COMPROBANTE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet ListarProcesosContables(string sCodigoEmpresa, string sCodigoMoneda, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PROCESOS_CONTABLES.P_LISTA_PROCCONT", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add("C_PROC_CONTABLES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet ListarDetalleProcesosContables(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoProceso, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PROCESOS_CONTABLES.P_LISTA_DET_PROCCONT", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cod_Proceso", OracleDbType.Decimal)).Value = sCodigoProceso;
            myCMD.Parameters.Add("C_DET_PROC_CONTABLES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public Boolean GrabarCabeceraProcesosConta(string sCodEmpresa, string sTipoDocCodigo, string sComConcepto, string sComEstado, string sCodProcContable, string sCodMoneda, string sCodUsuario, string sCodContabiliza,
                                                    string sEstadoCartera, string sCodGrupo, string sAccion, DataSet dtDetalles, out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CONF_PROCESOS_CONTABLES.P_GRABA_CAB_PROCESO_CONTA", cn);
            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_tip_doc_codigo", OracleDbType.Decimal)).Value = sTipoDocCodigo;
            myCMD.Parameters.Add(new OracleParameter("Pv_com_concepto", OracleDbType.Varchar2, 200)).Value = sComConcepto;
            myCMD.Parameters.Add(new OracleParameter("Pv_com_estado", OracleDbType.Varchar2, 200)).Value = sComEstado;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_proc_contable", OracleDbType.Decimal)).Value = sCodProcContable;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_contabiliza", OracleDbType.Decimal)).Value = sCodContabiliza;
            myCMD.Parameters.Add(new OracleParameter("Pv_estado_cartera", OracleDbType.NVarchar2, 200)).Value = sEstadoCartera;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Grupo", OracleDbType.Decimal)).Value = sCodGrupo;

            myCMD.Parameters.Add(new OracleParameter("Pv_accion", OracleDbType.NVarchar2, 200)).Value = sAccion;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPV_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (r && sPV_Error.Trim().Length == 0 && sError.Trim().Length == 0)
            {
                if (sAccion == "GRABAR")
                {
                    for (int i = 0; i < dtDetalles.Tables["CABECERA_DETALLES"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_CONF_PROCESOS_CONTABLES.P_GRABA_DET_PROCESO_CONTA";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodMoneda;
                        myCMD.Parameters.Add(new OracleParameter("Pn_codigo_proc_contable", OracleDbType.Decimal)).Value = sCodProcContable;
                        myCMD.Parameters.Add(new OracleParameter("Pn_com_reingreso", OracleDbType.Decimal)).Value = dtDetalles.Tables["CABECERA_DETALLES"].Rows[i]["Pn_com_reingreso"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_tip_cue_codigo", OracleDbType.Decimal)).Value = dtDetalles.Tables["CABECERA_DETALLES"].Rows[i]["Pn_tip_cue_codigo"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pv_cue_codigo", OracleDbType.Varchar2, 200)).Value = dtDetalles.Tables["CABECERA_DETALLES"].Rows[i]["Pv_cue_codigo"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pv_com_concepto", OracleDbType.Varchar2, 200)).Value = dtDetalles.Tables["CABECERA_DETALLES"].Rows[i]["Pv_com_concepto"].ToString();
                        //myCMD.Parameters.Add(new OracleParameter("Pv_com_concepto", OracleDbType.Varchar2, 200)).Value = sComConcepto;
                        myCMD.Parameters.Add(new OracleParameter("Pv_com_cre_deb", OracleDbType.Varchar2, 200)).Value = dtDetalles.Tables["CABECERA_DETALLES"].Rows[i]["Pv_com_cre_deb"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_com_compromiso", OracleDbType.Decimal)).Value = dtDetalles.Tables["CABECERA_DETALLES"].Rows[i]["Pn_com_compromiso"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_com_deven_ga", OracleDbType.Decimal)).Value = dtDetalles.Tables["CABECERA_DETALLES"].Rows[i]["Pn_com_deven_ga"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_com_deven_in", OracleDbType.Decimal)).Value = dtDetalles.Tables["CABECERA_DETALLES"].Rows[i]["Pn_com_deven_in"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_numero_linea", OracleDbType.Decimal)).Value = dtDetalles.Tables["CABECERA_DETALLES"].Rows[i]["Pn_numero_linea"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_rango_dias_ini", OracleDbType.Decimal)).Value = dtDetalles.Tables["CABECERA_DETALLES"].Rows[i]["Pn_rango_dias_ini"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_rango_dias_fin", OracleDbType.Decimal)).Value = dtDetalles.Tables["CABECERA_DETALLES"].Rows[i]["Pn_rango_dias_fin"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_codigo_campo", OracleDbType.Decimal)).Value = dtDetalles.Tables["CABECERA_DETALLES"].Rows[i]["Pn_codigo_campo"].ToString();

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPV_Error = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sPV_Error.Length != 0 || sError.Length != 0)
                        {
                            if (sPV_Error.Length != 0)
                            {
                                sPV_Error = "GUARDAR DETALLE : P_GRABA_DET_PROCESO_CONTA : " + sPV_Error;
                            }
                            if (sError.Length != 0)
                            {
                                sError = "ERROR GUARDAR DETALLE : P_GRABA_DET_PROCESO_CONTA : " + sError;
                            }
                            myTrans1.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                }

                //else
                //    {
                if (sPV_Error.Length != 0)
                {
                    sPV_Error = "ERROR AL GRABAR: " + sPV_Error;
                    myTrans1.Rollback();
                    cn.Close();
                    return r;
                }
                if (sError.Length != 0)
                {
                    sError = "ERROR AL GRABAR: " + sError;
                    myTrans1.Rollback();
                    cn.Close();
                    return r;
                }
                //}

            }
            //else
            //{
            myTrans1.Commit();
            cn.Close();
            //}
            return r;
        }

        public DataSet BuscarParamCartera(decimal sCodGrupo, string sCodEmp, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PROCESOS_CONTABLES.P_BUSCA_CARTERA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Grupo", OracleDbType.Decimal)).Value = sCodGrupo;

            myCMD.Parameters.Add("C_BUSCA_CARTERA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public Boolean GrabarEliminarCartera(string sCodEmpresa, string sCodigoUsuario, string sCodGrupo, string sCalificacion, string sDiaMin, string sDiaMax, string sPorcMin, string sPorcMax, string sAccion, out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CONF_PROCESOS_CONTABLES.P_GRABA_ELIMINA_CARTERA", cn);
            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Grupo", OracleDbType.Decimal)).Value = sCodGrupo;
            myCMD.Parameters.Add(new OracleParameter("Pv_Calificacion", OracleDbType.Char, 200)).Value = sCalificacion;
            myCMD.Parameters.Add(new OracleParameter("Pn_Dia_min", OracleDbType.Varchar2, 200)).Value = sDiaMin;
            myCMD.Parameters.Add(new OracleParameter("Pn_Dia_Max", OracleDbType.Decimal)).Value = sDiaMax;
            myCMD.Parameters.Add(new OracleParameter("Pn_Porcentaje_Min", OracleDbType.Decimal)).Value = sPorcMin;
            myCMD.Parameters.Add(new OracleParameter("Pn_Porcentaje_Max", OracleDbType.Decimal)).Value = sPorcMax;

            myCMD.Parameters.Add(new OracleParameter("Pv_accion", OracleDbType.NVarchar2, 200)).Value = sAccion;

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
                cn.Close();
            }
            return r;
        }

        public DataSet ListarParamCartera(string sCodEmp, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PROCESOS_CONTABLES.P_LISTA_Parametro_Cartera", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmp;

            myCMD.Parameters.Add("C_Listar_Cartera", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet ListarGrupos(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_COLOCACIONES.P_CONSULTA_SEGMENTOS_CRED", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;


            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        public DataSet CARGAR_CREDITO_DEBITO(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PROCESOS_CONTABLES.P_LISTA_CREDITO_DEBITO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("C_CRED_DEB", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        //******17/10/2016
        //***********************Configuraciones/ConfigPantallasTransaOT.aspx
        public Boolean GrabarConfigPantTransa(string sAccion, string sCodigoUsuario, string sCodEmpresa, string sCodTransa, string sCodProd, string sCodCampo, string sNomCampo, string sDesglose,
                                              string sCodMoneda, string sTipCli, string sCodConcepto, out string sMensaje, out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_CONFIG_PANT_TRANSACCIONES", cn);
            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_ACCION", OracleDbType.NVarchar2, 200)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_TRANSA", OracleDbType.Decimal)).Value = sCodTransa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PRODUCTO", OracleDbType.Decimal)).Value = sCodProd;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_CAMPO", OracleDbType.Decimal)).Value = sCodCampo;
            myCMD.Parameters.Add(new OracleParameter("PV_NOM_CAMPO", OracleDbType.NVarchar2, 200)).Value = sNomCampo;
            myCMD.Parameters.Add(new OracleParameter("PV_DESGLOSE", OracleDbType.NVarchar2, 200)).Value = sDesglose;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_MONEDA", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("PN_COD_TIPO_CLI", OracleDbType.Decimal)).Value = sTipCli;
            myCMD.Parameters.Add(new OracleParameter("PN_COD_CONCEPTO", OracleDbType.Decimal)).Value = sCodConcepto;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sMensaje = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            sPV_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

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
            }
            return r;
        }


        //******17/10/2016
        //***********************Configuraciones/ConfigPantallasTransaOT.aspx
        public Boolean GrabarConfigPantTransa_OT(string sAccion, string sCodigoUsuario, string sCodEmpresa, string sCodMoneda, string sCodTransaOT, string sCodConceptoOT,
                                                 string sCodCampo, string sNomCampo, string sDesglose, out string sMensaje, out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_CONFIG_PANT_TRANSAC_OT", cn);
            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_ACCION", OracleDbType.NVarchar2, 200)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_MONEDA", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("PN_COD_OT_TRANSAC", OracleDbType.Decimal)).Value = sCodTransaOT;
            myCMD.Parameters.Add(new OracleParameter("PN_COD_CONCEPTO_OT", OracleDbType.Decimal)).Value = sCodConceptoOT;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_CAMPO", OracleDbType.Decimal)).Value = sCodCampo;
            myCMD.Parameters.Add(new OracleParameter("PV_NOM_CAMPO", OracleDbType.NVarchar2, 200)).Value = sNomCampo;
            myCMD.Parameters.Add(new OracleParameter("PV_DESGLOSE", OracleDbType.NVarchar2, 200)).Value = sDesglose;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sMensaje = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            sPV_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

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
            }
            return r;
        }

        //******19/10/2016
        //***********************Configuraciones/DefiConfigOTTransa.aspx
        public Boolean GrabarCabContaTransaOT(string sAccion, string sCodigoUsuario, string sCodEmpresa, string sCodMoneda, string sCodOtTransa, string sCodOtConcenpto, string sCodRubroTransa,
                                            string sComConcepto, string sCodForConta, DataSet dtDetalle, out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("pk_conf_productos_captaciones.P_INSERT_CABCONTA_OT", cn);
            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2, 200)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_ot_Transaccion", OracleDbType.Decimal)).Value = sCodOtTransa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_concepto_ot", OracleDbType.Decimal)).Value = sCodOtConcenpto;
            myCMD.Parameters.Add(new OracleParameter("Pv_rubro_o_transaccion", OracleDbType.NVarchar2)).Value = sCodRubroTransa;
            myCMD.Parameters.Add(new OracleParameter("Pv_com_concepto", OracleDbType.NVarchar2)).Value = sComConcepto;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_formaContab_ot", OracleDbType.Decimal)).Value = sCodForConta;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPV_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (r && sPV_Error.Trim().Length == 0 && sError.Length == 0)
            {
                if (sAccion == "GRABAR")
                {
                    for (int i = 0; i < dtDetalle.Tables["ConfigConta"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "pk_conf_productos_captaciones.P_INSERT_DETCONTA_OT";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodMoneda;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Ot_Transaccion", OracleDbType.Decimal)).Value = sCodOtTransa;
                        myCMD.Parameters.Add(new OracleParameter("Pn_codigo_concepto_ot", OracleDbType.Decimal)).Value = sCodOtConcenpto;
                        myCMD.Parameters.Add(new OracleParameter("Pn_com_reingreso", OracleDbType.Decimal)).Value = dtDetalle.Tables["ConfigConta"].Rows[i]["Pn_com_reingreso"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_tip_cue_codigo", OracleDbType.Decimal)).Value = dtDetalle.Tables["ConfigConta"].Rows[i]["Pn_tip_cue_codigo"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pv_cue_codigo", OracleDbType.NVarchar2, 200)).Value = dtDetalle.Tables["ConfigConta"].Rows[i]["Pv_cue_codigo"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pv_com_concepto", OracleDbType.NVarchar2, 200)).Value = dtDetalle.Tables["ConfigConta"].Rows[i]["Pv_com_concepto"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pv_com_cre_deb", OracleDbType.NVarchar2, 200)).Value = dtDetalle.Tables["ConfigConta"].Rows[i]["Pv_com_cre_deb"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_com_compromiso", OracleDbType.Decimal)).Value = dtDetalle.Tables["ConfigConta"].Rows[i]["Pn_com_compromiso"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_com_deven_ga", OracleDbType.Decimal)).Value = dtDetalle.Tables["ConfigConta"].Rows[i]["Pn_com_deven_ga"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_com_deven_in", OracleDbType.Decimal)).Value = dtDetalle.Tables["ConfigConta"].Rows[i]["Pn_com_deven_in"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_codigo_formaContab_ot", OracleDbType.Decimal)).Value = sCodForConta;
                        myCMD.Parameters.Add(new OracleParameter("Pn_codigo_campo", OracleDbType.Decimal)).Value = dtDetalle.Tables["ConfigConta"].Rows[i]["Pn_codigo_campo"].ToString();

                        OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPV_Error = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();
                        if (!r || sPV_Error.Length != 0 || sError.Length != 0)
                        {
                            if (sPV_Error.Length != 0)
                            {
                                sPV_Error = "GUARDAR DETALLE : P_INSERT_DETCONTA_OT : " + sPV_Error;
                            }
                            if (sError.Length != 0)
                            {
                                sError = "ERROR GUARDAR DETALLE : P_INSERT_DETCONTA_OT : " + sError;
                            }
                            myTrans1.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                }
            }
            else
            {
                if (sPV_Error.Length != 0)
                {
                    sPV_Error = "GUARDAR DATOS CABECERA : P_INSERT_CABCONTA_OT : " + sPV_Error;
                }
                if (sError.Length != 0)
                {
                    sError = "ERROR GUARDAR CABECERA : P_INSERT_CABCONTA_OT : " + sError;
                }
                myTrans1.Rollback();
                cn.Close();
                return r;
            }


            myTrans1.Commit();
            cn.Close();

            return r;
        }

        //17/10/2016
        //*******~/configuraciones/ConfigPantallasTransaOT.aspx
        public DataSet ListaCampoTransa_OT(string sCodTransa_OT, string sCodConcepto_OT, out string sError, out string sPvError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_CONSULTA_CAMPOS_TRANSA_OT", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_TRANSA_OT", OracleDbType.Decimal)).Value = sCodTransa_OT;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_CONCEPTO_OT", OracleDbType.Decimal)).Value = sCodConcepto_OT;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //17/10/2016
        //*******~/configuraciones/ConfigPantallasTransaOT.aspx
        public DataSet ListaCampoTransa(string sCodTransa, string sCodProdcuto, string sCodConcepto, out string sError, out string sPvError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_CONSULTA_CAMPOS_TRANSA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_TRANSA", OracleDbType.Decimal)).Value = sCodTransa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PRODUCTO", OracleDbType.Decimal)).Value = sCodProdcuto;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_CONCEPTO", OracleDbType.Decimal)).Value = sCodConcepto;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //17/10/2016
        //*******~/configuraciones/ConfigPantallasTransaOT.aspx
        public DataSet ListPantallaTransa(string sCodEmpresa, string sCodTransa, string sCodProducto, string sCodConcepto, out string sError, out string sPvError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_CONSULTA_PANT_TRANSA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_COD_TRANSA", OracleDbType.Decimal)).Value = sCodTransa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PRODUCTO", OracleDbType.Decimal)).Value = sCodProducto;
            myCMD.Parameters.Add(new OracleParameter("PN_COD_CONCEPTO", OracleDbType.Decimal)).Value = sCodConcepto;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //17/10/2016
        //*******~/configuraciones/ConfigPantallasTransaOT.aspx
        public DataSet ListPantallaTransa_OT(string sCodEmpresa, string sCodMoneda, string sCodTransa_OT, string sCodConcepto_OT, out string sError, out string sPvError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_CONSULTA_PANT_TRANSA_OT", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_MONEDA", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("PN_COD_OT_TRANSA", OracleDbType.Decimal)).Value = sCodTransa_OT;
            myCMD.Parameters.Add(new OracleParameter("PN_COD_CONCEPTO_OT", OracleDbType.Decimal)).Value = sCodConcepto_OT;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        public Boolean GrabarEliminarRelCartera(string sCodRelPadre,string sCodigoUsuario, string sCodRel, string sDescRel, string sDescProceso, string sCodProcCont,
                                                 string sCodMoneda, string sCodGrupo, string sCodTranza, string sAccion, out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CONF_PROCESOS_CONTABLES.P_GRABA_ELIMINA_REL_CARTERA", cn);
            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_rel_padre", OracleDbType.Decimal)).Value = sCodRelPadre;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_rel", OracleDbType.Decimal)).Value = sCodRel;
            myCMD.Parameters.Add(new OracleParameter("Pv_desc_rel", OracleDbType.Varchar2, 200)).Value = sDescRel;
            myCMD.Parameters.Add(new OracleParameter("Pv_desc_proceso", OracleDbType.Varchar2, 200)).Value = sDescProceso;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_proc_contable", OracleDbType.Decimal)).Value = sCodProcCont;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Grupo", OracleDbType.Decimal)).Value = sCodGrupo;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.NVarchar2, 200)).Value = sCodTranza;

            myCMD.Parameters.Add(new OracleParameter("Pv_accion", OracleDbType.NVarchar2, 200)).Value = sAccion;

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
                cn.Close();
            }
            return r;
        }

        //******11/10/2016
        //***********************Configuraciones/RubrosTransacciones.aspx
        public Boolean GrabarRubrosTransa(string sCodEmpresa, string sCodigoUsuario, string sCodMoneda, string sCodProd, string sCodTransa, string sCodConcepto, string sCodRubro,
                                          string sDesRubro, string sValRubro, string sValPorcRubro, string sTipIngreRubro, string sCliContaRubro, string sModValRubro, string sCodProdRubro,
                                          string sCodTransaRubro, string sCodConcepRubro, string sSolicitud, out string sCodRubroOut, out string sPV_Error, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_GRABA_RUBROS_TRANSACCIONES", cn);
            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodProd;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodTransa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_concepto", OracleDbType.Decimal)).Value = sCodConcepto;

            OracleParameter paramter0 = myCMD.Parameters.Add("Pn_codigo_rubro", OracleDbType.Decimal);
            paramter0.Direction = ParameterDirection.InputOutput;
            paramter0.Value = new OracleDecimal(Decimal.TryParse(sCodRubro, out sDecimal) ? sDecimal : 0);

            myCMD.Parameters.Add(new OracleParameter("Pv_Des_Rubro", OracleDbType.NVarchar2, 200)).Value = sDesRubro;
            myCMD.Parameters.Add(new OracleParameter("Pn_valor_rubro", OracleDbType.Decimal)).Value = sValRubro;
            myCMD.Parameters.Add(new OracleParameter("Pv_val_porc_rubro", OracleDbType.NVarchar2, 200)).Value = sValPorcRubro;
            myCMD.Parameters.Add(new OracleParameter("Pv_tipo_ingegr_rubro", OracleDbType.NVarchar2, 200)).Value = sTipIngreRubro;
            myCMD.Parameters.Add(new OracleParameter("Pv_cli_cont_rubro", OracleDbType.NVarchar2, 200)).Value = sCliContaRubro;
            myCMD.Parameters.Add(new OracleParameter("Pv_mod_valor_rubro", OracleDbType.NVarchar2, 200)).Value = sModValRubro;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_producto_rubro", OracleDbType.Decimal)).Value = sCodProdRubro;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_transaccion_rubro", OracleDbType.Decimal)).Value = sCodTransaRubro;
            myCMD.Parameters.Add(new OracleParameter("Pn_cod_concep_transa_rubro", OracleDbType.Decimal)).Value = sCodConcepRubro;
            myCMD.Parameters.Add(new OracleParameter("Pv_Solicitud", OracleDbType.NVarchar2, 200)).Value = sSolicitud;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPV_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            sCodRubroOut = paramter0.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter0.Value.ToString();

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
            }
            return r;
        }

        public DataSet BuscarRelCartera(string sCodMoneda, decimal sCodRelPadre, decimal sCodRel, decimal sCodGrupo, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PROCESOS_CONTABLES.P_BUSCA_REL_PROC_CARTERA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Rel_Padre", OracleDbType.Decimal)).Value = sCodRelPadre;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Rel", OracleDbType.Decimal)).Value = sCodRel;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Grupo", OracleDbType.Decimal)).Value = sCodGrupo;

            myCMD.Parameters.Add("C_BUSCAR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet ListarProcesosCartera(string sCodMoneda, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PROCESOS_CONTABLES.P_LISTA_REL_PROC_CARTERA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add("C_REL_PROC_CARTERA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }


        //******27/12/2017
        //***********************Configuraciones/CaptacionGruposOrganizados.aspx
        public Boolean GrabarCabDetCaptaGrupOrg(string sAccion,string sCodigoUsuario, string sCodigoGrupOrgInput, string sDescripcion, string sDireccion, string sTelefono,
                                                 string sObservaciones, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sTipoGrupo,
                                                 string sCodigoSocioPresi, string sCodigoSocioTeso, string sCodigoSocioSecre, string sCodigoSocioVocal,
                                                 string sFechaInicial, string sFechaFinal, string sEstado, string sMontoMaximo, string sNombreRepresentante, string sCedulaRepresentante,
                                                 DataSet dtDetalle, out string sCodigoGrupoOutput, out string sMensaje, out string sPV_Error, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_GUARDA_CAB_CAPTA_GRUPOS_ORG", cn);
            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2, 200)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter paramterCodigoGrupOrg = myCMD.Parameters.Add("pn_codigo_empresa_gruporg", OracleDbType.Decimal);
            paramterCodigoGrupOrg.Direction = ParameterDirection.InputOutput;
            paramterCodigoGrupOrg.Value = new OracleDecimal(Decimal.TryParse(sCodigoGrupOrgInput, out sDecimal) ? sDecimal : -1);

            myCMD.Parameters.Add(new OracleParameter("pv_descripcion", OracleDbType.NVarchar2, 200)).Value = sDescripcion;
            myCMD.Parameters.Add(new OracleParameter("pv_direccion", OracleDbType.NVarchar2, 200)).Value = sDireccion;
            myCMD.Parameters.Add(new OracleParameter("pv_telefonos", OracleDbType.NVarchar2, 200)).Value = sTelefono;
            myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 500)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_tipo_grupo", OracleDbType.Decimal)).Value = sTipoGrupo;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio_presi", OracleDbType.Decimal)).Value = sCodigoSocioPresi;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio_teso", OracleDbType.Decimal)).Value = sCodigoSocioTeso;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio_secre", OracleDbType.Decimal)).Value = sCodigoSocioSecre;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio_vocal", OracleDbType.Decimal)).Value = sCodigoSocioVocal;

            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2, 5)).Value = sEstado;
            myCMD.Parameters.Add(new OracleParameter("pn_monto_maximo", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sMontoMaximo, out sDecimal) ? sDecimal : 0); ;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_representante", OracleDbType.NVarchar2, 200)).Value = sNombreRepresentante;
            myCMD.Parameters.Add(new OracleParameter("pv_cedula_ruc_representante", OracleDbType.NVarchar2, 200)).Value = sCedulaRepresentante;

            OracleParameter paramterMensaje = myCMD.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 5000);
            paramterMensaje.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sCodigoGrupoOutput = paramterCodigoGrupOrg.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCodigoGrupOrg.Value.ToString();
            sMensaje = paramterMensaje.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterMensaje.Value.ToString();
            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            if (r && sPV_Error.Trim().Length == 0 && sError.Length == 0)
            {
                if (sAccion == "GRABAR")
                {
                    for (int i = 0; i < dtDetalle.Tables["DetGrupoOrg"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_CONF_PRODUCTOS_CAPTACIONES.P_GUARDA_DET_CAPTA_GRUPOS_ORG";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa_gruporg", OracleDbType.Decimal)).Value = sCodigoGrupoOutput;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = dtDetalle.Tables["DetGrupoOrg"].Rows[i]["codigo_socio"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                        myCMD.Parameters.Add(new OracleParameter("pn_tipo_grupo", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dtDetalle.Tables["DetGrupoOrg"].Rows[i]["tipo_grupo"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_valor", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dtDetalle.Tables["DetGrupoOrg"].Rows[i]["valor"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_tipo_valor", OracleDbType.NVarchar2, 10)).Value = dtDetalle.Tables["DetGrupoOrg"].Rows[i]["tipo_valor"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_tipo_descuento", OracleDbType.NVarchar2, 10)).Value = dtDetalle.Tables["DetGrupoOrg"].Rows[i]["tipo_descuento"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_saldo", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dtDetalle.Tables["DetGrupoOrg"].Rows[i]["saldo"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_vencido", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dtDetalle.Tables["DetGrupoOrg"].Rows[i]["vencido"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2, 100)).Value = dtDetalle.Tables["DetGrupoOrg"].Rows[i]["estado"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 200)).Value = dtDetalle.Tables["DetGrupoOrg"].Rows[i]["observaciones"].ToString();

                        OracleParameter paramterErrorDet = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                        paramterErrorDet.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPV_Error = paramterErrorDet.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorDet.Value.ToString();

                        if (!r || sPV_Error.Length != 0 || sError.Length != 0)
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

        //******27/12/2017
        //***********************Configuraciones/CaptacionGruposOrganizados.aspx
        public DataSet ListaGrupos(out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_CONSULTA_TIPOS_GRUPOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            
            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //******28/12/2017
        //***********************Configuraciones/CaptacionGruposOrganizados.aspx
        public DataSet ListaGruposOrg(string sTipoConsulta,string sFiltro, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONF_PRODUCTOS_CAPTACIONES.P_LISTA_CAPTA_GRUPO_ORG", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_TIPO_CONSULTA", OracleDbType.NVarchar2, 200)).Value = sTipoConsulta;
            myCMD.Parameters.Add(new OracleParameter("PV_FILTRO", OracleDbType.NVarchar2, 200)).Value = sFiltro;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CABECERA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DETALLE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }
    }
}
