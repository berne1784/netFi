using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDeDatos;
using CapaDatosObjetos;
using System.Data;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;

namespace CapaDeDatosRecaudacionesIns
{
    public class clsRecaudacionesInstituciones : clsConectar
    {
        public clsRecaudacionesInstituciones(objGeneral obj)
            : base(obj)
        { }

        //***27/07/2018
        //**********************RecaudacionesInstituciones/Recaudacion.aspx
        public DataSet ListaInstituciones(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_INSTITUCIONES.P_LISTA_INSTITUCIONES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            parameterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameterError.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterError.Value.ToString();

            return dt;
        }

        //***27/07/2018
        //**********************RecaudacionesInstituciones/Recaudacion.aspx
        public DataSet BusquedaNominas(string sFiltro, string sDato, string sCodigoInstitucion, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_INSTITUCIONES.P_CONSULTA_NOMINA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;


            myCMD.Parameters.Add(new OracleParameter("PV_FILTRO", OracleDbType.NVarchar2, 100)).Value = sFiltro;
            myCMD.Parameters.Add(new OracleParameter("PV_DATO", OracleDbType.NVarchar2, 100)).Value = sDato;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_INSTITUCION", OracleDbType.Decimal)).Value = sCodigoInstitucion;

            OracleParameter parameterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            parameterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameterError.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterError.Value.ToString();

            return dt;
        }

        //***30/07/2018
        //**********************RecaudacionesInstituciones/Recaudacion.aspx
        public DataSet CargarNominas(string sCodigoInstitucion, string sCodigoPersona, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_INSTITUCIONES.P_CARGAR_NOMINA_RECAUDA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_INSTITUCION", OracleDbType.Decimal)).Value = sCodigoInstitucion;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_PERSONA", OracleDbType.NVarchar2, 100)).Value = sCodigoPersona;

            OracleParameter parameterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            parameterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameterError.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterError.Value.ToString();

            return dt;
        }

        //***30/07/2018
        //**********************RecaudacionesInstituciones/Recaudacion.aspx
        public DataSet DatosInstitucion(string sCodigoInstitucion, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_INSTITUCIONES.P_DATOS_INSTITUCION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_INSTITUCION", OracleDbType.Decimal)).Value = sCodigoInstitucion;

            OracleParameter parameterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            parameterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameterError.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterError.Value.ToString();

            return dt;
        }


        //***02/08/2018
        //**********************RecaudacionesInstituciones/Recaudacion.aspx
        public Boolean GuardarRecaudacion(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoTipoCliente, string sCodigoSucursal,
                                         string sCodigoAgencia, string sCodigoProducto, string sCodigoTransaccion, string sCodigoConcepto,
                                         string sCuentaBancos, string sNumeroCuenta, string sIdentificacion, string sNumeroComprobante,
                                         string sValorEfectivo, string sValorCheque, string sObservaciones, string sMaquina, string sCodigoUsuario,
                                         DataTable dtDinero, DataTable dtCheques,

                                        string sCodigoInstitucion, string sCodigoPersona, string sFechaRecaudacion, string sObsRecaudacion, DataSet dsRubros,

                                        string sCedulaPersonaRealizaTransa, string sNombrePersonaRealizaTransa, string sValorTransaCodDesglose,
                                        DataTable dtSeries,

                                        out string sDevNumeTransaccion, out string sPVError, out string sDevFecha, out string sDevConcep, out string sError)
        {
            string sCuentaContable = "";
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_TRANSACCIONES.P_GRABA_TRANSACCION_TN";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_cliente", OracleDbType.Decimal)).Value = sCodigoTipoCliente;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodigoConcepto;
            myCMD.Parameters.Add(new OracleParameter("Pv_Cuenta_Bancos", OracleDbType.NVarchar2)).Value = sCuentaBancos;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_Numero_Cuenta", OracleDbType.Decimal)).Value = sNumeroCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pv_Identificacion", OracleDbType.NVarchar2)).Value = sIdentificacion;
            myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Comprobante", OracleDbType.NVarchar2)).Value = sNumeroComprobante;
            myCMD.Parameters.Add(new OracleParameter("Pn_ValorEfectivo", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorEfectivo, out sDecimal) ? sDecimal : 0;
            myCMD.Parameters.Add(new OracleParameter("Pn_ValorCheque", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorCheque, out sDecimal) ? sDecimal : 0; ;
            myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("Pv_Maquina", OracleDbType.NVarchar2)).Value = sMaquina;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            myCMD.Parameters.Add(new OracleParameter("pv_ced_realiza_transa", OracleDbType.NVarchar2, 200)).Value = sCedulaPersonaRealizaTransa;
            myCMD.Parameters.Add(new OracleParameter("pv_nom_realiza_transa", OracleDbType.NVarchar2, 200)).Value = sNombrePersonaRealizaTransa;

            myCMD.Parameters.Add(new OracleParameter("Pv_cuenta_contable", OracleDbType.NVarchar2, 200)).Value = sCuentaContable;

            OracleParameter paramter0 = myCMD.Parameters.Add("Pv_fecha_transaccion", OracleDbType.NVarchar2, 100);
            paramter0.Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Consep", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pn_NumeroTrx", OracleDbType.Decimal);
            paramter2.Direction = ParameterDirection.Output;

            OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter3.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sDevFecha = Convert.ToString(paramter0.Value);
            sDevConcep = Convert.ToString(paramter1.Value);
            sDevNumeTransaccion = Convert.ToString(paramter2.Value);

            sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();
            if (r && sPVError.Trim().Length == 0)
            {
                if (dtDinero != null)
                    for (int i = 0; i < dtDinero.Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_TRANSACCIONES.P_COMPLETA_DESGLOSE_EFECTIVO";
                        myCMD.CommandType = CommandType.StoredProcedure;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                        myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Desglose", OracleDbType.Decimal)).Value = dtDinero.Rows[i]["codigo"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_Cantidad", OracleDbType.Decimal)).Value = dtDinero.Rows[i]["cantidad"].ToString(); ;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_cliente", OracleDbType.Decimal)).Value = sCodigoTipoCliente;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccion;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodigoConcepto;
                        myCMD.Parameters.Add(new OracleParameter("Pn_NumeroTrx", OracleDbType.Decimal)).Value = sDevNumeTransaccion;
                        paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter2.Direction = ParameterDirection.Output;
                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                        if (!r || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }


                //****************GUARDA EN LA TABLA DE RECAUDACIONES**********************

                for (int i = 0; i < dsRubros.Tables["Rubros"].Rows.Count; i++)//
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_RECAUDACION_INSTITUCIONES.P_GUARDA_RECAUDACION";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_institucion", OracleDbType.Decimal)).Value = sCodigoInstitucion;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_movimiento", OracleDbType.Decimal)).Value = sDevNumeTransaccion;
                    myCMD.Parameters.Add(new OracleParameter("Pn_numero_carga", OracleDbType.Decimal)).Value = dsRubros.Tables["Rubros"].Rows[i]["Pn_numero_carga"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_codigo_persona", OracleDbType.NVarchar2, 200)).Value = sCodigoPersona;
                    myCMD.Parameters.Add(new OracleParameter("Pd_fecha_recaudacion", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaRecaudacion).ToString("dd/MM/yyyy")));
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal_recauda", OracleDbType.Decimal)).Value = sCodigoSucursal;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario_recauda", OracleDbType.Decimal)).Value = sCodigoUsuario;
                    myCMD.Parameters.Add(new OracleParameter("Pv_cedula_realiza_transa", OracleDbType.NVarchar2, 20)).Value = sCedulaPersonaRealizaTransa;
                    myCMD.Parameters.Add(new OracleParameter("Pv_persona_realiza_transa", OracleDbType.NVarchar2, 200)).Value = sNombrePersonaRealizaTransa;
                    myCMD.Parameters.Add(new OracleParameter("pn_valor_cancela", OracleDbType.Decimal)).Value = dsRubros.Tables["Rubros"].Rows[i]["pn_valor_cancela"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pv_observaciones_recauda", OracleDbType.NVarchar2, 200)).Value = sObsRecaudacion;
                    myCMD.Parameters.Add(new OracleParameter("pv_terminal", OracleDbType.NVarchar2, 200)).Value = sMaquina;
                    myCMD.Parameters.Add(new OracleParameter("pn_numero_comprobante", OracleDbType.Decimal)).Value = sNumeroComprobante;
                    //
                    paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                    paramter2.Direction = ParameterDirection.Output;
                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                    if (!r || sPVError.Trim().Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                if (dtSeries != null)
                {
                    for (int i = 0; i < dtSeries.Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_TRANSACCIONES.P_GRABA_SERIES_BILLETES";
                        myCMD.CommandType = CommandType.StoredProcedure;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                        myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Desglose", OracleDbType.Decimal)).Value = dtSeries.Rows[i]["Pn_codigo_Desglose"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccion;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodigoConcepto;
                        myCMD.Parameters.Add(new OracleParameter("Pn_NumeroTrx", OracleDbType.Decimal)).Value = sDevNumeTransaccion;
                        myCMD.Parameters.Add(new OracleParameter("pv_serie_billete", OracleDbType.NVarchar2, 200)).Value = dtSeries.Rows[i]["pv_serie_billete"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_val_transa_cod_desg", OracleDbType.Decimal)).Value = sValorTransaCodDesglose;

                        paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
                        paramter2.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                        if (!r || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                }

                /*if (dtCheques != null)
                    for (int i = 0; i < dtCheques.Rows.Count; i++)
                    {
                        if (dtCheques.Rows[i]["Valor"].ToString().Trim().Length != 0)
                        {
                            myCMD = new OracleCommand();
                            myCMD.Transaction = myTrans;
                            myCMD.Connection = cn;
                            myCMD.CommandText = "PK_TRANSACCIONES.P_COMPLETA_DESGLOSE_CHEQUES";
                            myCMD.CommandType = CommandType.StoredProcedure;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccion;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodigoConcepto;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Banco", OracleDbType.Decimal)).Value = dtCheques.Rows[i]["Bancos"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Efectiviza", OracleDbType.Decimal)).Value = dtCheques.Rows[i]["PE"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Cheque", OracleDbType.NVarchar2, 200)).Value = dtCheques.Rows[i]["NumCheque"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Cuenta_Cheque", OracleDbType.NVarchar2, 200)).Value = dtCheques.Rows[i]["NumCuenta"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("Pn_ValorCheque", OracleDbType.Decimal)).Value = Decimal.TryParse(dtCheques.Rows[i]["Valor"].ToString(), out sDecimal) ? sDecimal : 0;
                            myCMD.Parameters.Add(new OracleParameter("Pn_NumeroTrx", OracleDbType.Decimal)).Value = sDevNumeTransaccion;
                            paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
                            paramter2.Direction = ParameterDirection.Output;
                            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                            //sPVError = Convert.ToString(paramter2.Value);
                            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                            if (!r || sPVError.Trim().Length != 0)
                            {
                                myTrans.Rollback();
                                cn.Close();
                                return r;
                            }
                        }
                    }*/
                myTrans.Commit();
            }
            else
            {
                myTrans.Rollback();
            }
            cn.Close();
            return r;
        }


        //***09/08/2018
        //**********************RecaudacionesInstituciones/Recaudacion.aspx
        public DataSet DatosImprime(string sNumeroComprobante, string sNumeroIdentificacion, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_INSTITUCIONES.P_DATOS_IMPRIME_COMPROB", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_COMPROBANTE", OracleDbType.Decimal)).Value = sNumeroComprobante;
            myCMD.Parameters.Add(new OracleParameter("pv_numero_identificacion", OracleDbType.NVarchar2)).Value = sNumeroIdentificacion;

            OracleParameter parameterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            parameterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameterError.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterError.Value.ToString();

            return dt;
        }

        //***09/08/2018
        //**********************RecaudacionesInstituciones/Recaudacion.aspx
        public DataSet DatosRecaudaciones(string sFechaInicial, string sFechaFinal, string sCodigoUsuarioRecauda, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_INSTITUCIONES.P_LISTA_RECAUDACION_INS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario_recauda", OracleDbType.Decimal)).Value = sCodigoUsuarioRecauda;

            OracleParameter parameterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            parameterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameterError.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterError.Value.ToString();

            return dt;
        }

        //***13/08/2018
        //**********************RecaudacionesInstituciones/CargaArchivos.aspx
        public Boolean CargarDeArchivos(string sCodigoSucursalCarga, string sCodigoUsuarioCarga, string sCodigoInstitucion, string sEstado,
                                        string sAccion, string sInputNumeroCarga, string sPrimeraVez, DataTable dt, out string sPVError, out string sError)
        {
            string sOutNumeroCarga = "";
            sPVError = "";
            sError = "";
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            Boolean r = false;

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_RECAUDACION_INSTITUCIONES.P_GUARDA_RECAU_NOMINA";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal_carga", OracleDbType.Decimal)).Value = sCodigoSucursalCarga;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario_carga", OracleDbType.Decimal)).Value = sCodigoUsuarioCarga;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_institucion", OracleDbType.Decimal)).Value = sCodigoInstitucion;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_persona", OracleDbType.NVarchar2, 50)).Value = dt.Rows[i]["N1"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_numero_identificacion", OracleDbType.NVarchar2, 20)).Value = dt.Rows[i]["N2"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_nombres", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["N3"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_valor_total", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N4"].ToString());
                myCMD.Parameters.Add(new OracleParameter("pv_concepto", OracleDbType.NVarchar2, 500)).Value = dt.Rows[i]["N5"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_email", OracleDbType.NVarchar2, 100)).Value = dt.Rows[i]["N6"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pd_fecha_vigencia_ini", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(dt.Rows[i]["N7"].ToString()).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("pd_fecha_vigencia_fin", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(dt.Rows[i]["N8"].ToString()).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2, 5)).Value = sEstado;
                myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2, 10)).Value = sAccion;
                myCMD.Parameters.Add(new OracleParameter("pv_primera_vez", OracleDbType.NVarchar2, 10)).Value = sPrimeraVez;

                OracleParameter paramterNumCarga = myCMD.Parameters.Add("pn_numero_carga", OracleDbType.Decimal);
                paramterNumCarga.Direction = ParameterDirection.InputOutput;
                paramterNumCarga.Value = new OracleDecimal(Decimal.TryParse(sInputNumeroCarga, out sDecimal) ? sDecimal : -1);

                OracleParameter parameterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
                parameterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sOutNumeroCarga = paramterNumCarga.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterNumCarga.Value.ToString();
                sPVError = parameterError.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterError.Value.ToString();

                if (!r || sPVError.Trim().Length != 0 || sError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
                sInputNumeroCarga = sOutNumeroCarga;
                sPrimeraVez = "N";
            }
            myTrans.Commit();
            cn.Close();
            return r;
        }

        //***13/08/2018
        //**********************RecaudacionesInstituciones/CargaArchivos.aspx
        public DataSet ListaCargasRecaudacion(string sCodigoInstitucion, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_INSTITUCIONES.P_LISTA_CARGA_RECAUDACION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_institucion", OracleDbType.Decimal)).Value = sCodigoInstitucion;

            OracleParameter parameterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            parameterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameterError.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterError.Value.ToString();

            return dt;
        }

        //***13/08/2018
        //**********************RecaudacionesInstituciones/CargaArchivos.aspx
        public DataSet ListaDatosRecaudacion(string sNumeroCarga, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_RECAUDACION_INSTITUCIONES.P_LISTA_DATOS_RECAUDACION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_numero_carga", OracleDbType.Decimal)).Value = sNumeroCarga;

            OracleParameter parameterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            parameterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameterError.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterError.Value.ToString();

            return dt;
        }


        //***02/08/2018
        //**********************RecaudacionesInstituciones/Recaudacion.aspx
        public Boolean EliminaIndividual(string sNumeroCarga, string sCodigoInstitucion, string sCodigoPersona, string sNumeroIdentificacion, 
                                         out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;

            myCMD.CommandText = "PK_RECAUDACION_INSTITUCIONES.P_ELIMINAR_RECA_PERSONA";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_carga", OracleDbType.Decimal)).Value = sNumeroCarga;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_institucion", OracleDbType.Decimal)).Value = sCodigoInstitucion;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_persona", OracleDbType.NVarchar2, 200)).Value = sCodigoPersona;
            myCMD.Parameters.Add(new OracleParameter("pv_numero_identificacion", OracleDbType.NVarchar2, 200)).Value = sNumeroIdentificacion;
            
            OracleParameter paramter3 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramter3.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

            if (r && sPVError.Trim().Length == 0 && sError.Trim().Length == 0)
            {
                myTrans.Commit();
                cn.Close();
                return r;
            }
            else
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }   
        }
    }
}
