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

namespace CapaDeDatosObligacionesFinancieras
{
    public class clsObligacionesFinancieras : clsConectar
    {
        public clsObligacionesFinancieras(objGeneral obj)
            : base(obj)
        { }

        //**********************ObligacionesFinancieras/MantInstitucionesFinancieras.aspx 
        // 19/09/2019
        public DataSet ListarTiposEntidadesFin(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_OBLIGACIONES_FINANCIERAS.P_TIPOS_ENTIDADES_FINANCIERAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_TIPINSFIN", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        //**********************ObligacionesFinancieras/MantInstitucionesFinancieras.aspx 
        // 19/09/2019
        public Boolean MantInstitucionesFin(string sAccion, string sCodEmpresa, string sInCodInst, out string sCodInst, string sNomInst, string sTipoIdInst,
                                            string sIdInst, string sDireccionInst, string sCiudadInst, string sTelefonoInst, string sContactoInst,
                                            string sRepresentanteInst, string sIdRepresentanteInst, string sTipoInst, string sProcContOtorga,
                                            string sProcContProvision, string sProcContMaduracion, string sProcContPagCred,
                                            out string sMensaje, out string sPVError, out string sError)
        {
            sCodInst = "";
            sMensaje = "";
            sPVError = "";
            sError = "";

            cn.Open();
            OracleTransaction myTrans1;
            OracleCommand myCMD = new OracleCommand();
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans1;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_OBLIGACIONES_FINANCIERAS.P_MANT_INSTITUCIONES";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_ACCION", OracleDbType.NVarchar2)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;

            OracleParameter paramterCodigoInst = myCMD.Parameters.Add("PN_INS_CODIGO", OracleDbType.Decimal);
            paramterCodigoInst.Direction = ParameterDirection.InputOutput;
            paramterCodigoInst.Value = Convert.ToDecimal(sInCodInst);

            myCMD.Parameters.Add(new OracleParameter("PV_INS_NOMBRE", OracleDbType.NVarchar2)).Value = sNomInst;
            myCMD.Parameters.Add(new OracleParameter("PV_INS_TIPOID", OracleDbType.NVarchar2)).Value = sTipoIdInst;
            myCMD.Parameters.Add(new OracleParameter("PV_INS_RUC", OracleDbType.NVarchar2)).Value = sIdInst;
            myCMD.Parameters.Add(new OracleParameter("PV_INS_DIRECCION", OracleDbType.NVarchar2)).Value = sDireccionInst;
            myCMD.Parameters.Add(new OracleParameter("PV_INS_CIUDAD", OracleDbType.NVarchar2)).Value = sCiudadInst;
            myCMD.Parameters.Add(new OracleParameter("PV_INS_TELEFONO", OracleDbType.NVarchar2)).Value = sTelefonoInst;
            myCMD.Parameters.Add(new OracleParameter("PV_INS_CONTACTO", OracleDbType.NVarchar2)).Value = sContactoInst;
            myCMD.Parameters.Add(new OracleParameter("PV_INS_REPRESENTE", OracleDbType.NVarchar2)).Value = sRepresentanteInst;
            myCMD.Parameters.Add(new OracleParameter("PV_INS_CIREPRESENTANTE", OracleDbType.NVarchar2)).Value = sIdRepresentanteInst;
            myCMD.Parameters.Add(new OracleParameter("PN_INS_TIPO_INSTITUCION", OracleDbType.Decimal)).Value = sTipoInst.Length == 0 ? "0" : sTipoInst;
            myCMD.Parameters.Add(new OracleParameter("PN_PROCCONT_OTORGA", OracleDbType.Decimal)).Value = sProcContOtorga;
            myCMD.Parameters.Add(new OracleParameter("PN_PROCCONT_PROVISION", OracleDbType.Decimal)).Value = sProcContProvision;
            myCMD.Parameters.Add(new OracleParameter("PN_PROCCONT_MADURACION", OracleDbType.Decimal)).Value = sProcContMaduracion;
            myCMD.Parameters.Add(new OracleParameter("PN_PROCCONT_PAGCRE", OracleDbType.Decimal)).Value = sProcContPagCred;

            OracleParameter parameterMensaje = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
            parameterMensaje.Direction = ParameterDirection.Output;

            OracleParameter parameterPV_Error = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            parameterPV_Error.Direction = ParameterDirection.Output;

            bool r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sCodInst = paramterCodigoInst.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCodigoInst.Value.ToString();
            sMensaje = parameterMensaje.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterMensaje.Value.ToString();
            sPVError = parameterPV_Error.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterPV_Error.Value.ToString();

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

        //**********************ObligacionesFinancieras/MantInstitucionesFinancieras.aspx 
        // 19/09/2019
        public DataSet CargarInstFinancieras(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_OBLIGACIONES_FINANCIERAS.P_INSTITUCIONES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_INSTITUCIONES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        //**********************ObligacionesFinancieras/SolicitudCredito.aspx 
        // 20/09/2019
        public DataSet CargarTablaAmortizacion(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoUsuario, string sTasaInteres,
                                               string sNumCuotas, string sDiasPlazo, string sPlazoMeses, string sCantidadSolicitada,
                                               string sMismoDia, string sNumDias, string sTipoTablaAmortizacion, string sFecha, string sCargaTablas, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_OBLIGACIONES_FINANCIERAS.P_TABLAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tasa_Interes", OracleDbType.Decimal)).Value = sTasaInteres;
            myCMD.Parameters.Add(new OracleParameter("Pn_Num_Cuotas", OracleDbType.Decimal)).Value = sNumCuotas;
            myCMD.Parameters.Add(new OracleParameter("Pn_Dias_Plazo", OracleDbType.Decimal)).Value = sDiasPlazo;
            myCMD.Parameters.Add(new OracleParameter("Pn_Plazo_Meses", OracleDbType.Decimal)).Value = sPlazoMeses;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cantidad_Sol", OracleDbType.Decimal)).Value = sCantidadSolicitada;
            myCMD.Parameters.Add(new OracleParameter("Pv_MismoDia", OracleDbType.NVarchar2)).Value = sMismoDia;
            myCMD.Parameters.Add(new OracleParameter("Pn_NumDias", OracleDbType.Decimal)).Value = sNumDias;
            myCMD.Parameters.Add(new OracleParameter("Pv_Tipo_Tabla_Amortiza", OracleDbType.NVarchar2)).Value = sTipoTablaAmortizacion;
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecha).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add("C_TABLA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            myCMD.Parameters.Add(new OracleParameter("carga_tablas", OracleDbType.Decimal)).Value = sCargaTablas;

            return DevolverDataSet(myCMD, out sError);
        }

        //**********************ObligacionesFinancieras/SolicitudCredito.aspx 
        // 20/09/2019
        public Boolean GrabarSolicitud(string sCodigoEmpresa, string sCodigoUsuario, string sCodigoMoneda, string sNumCredIn, out string sNumCredOut,
                                       string sCodigoInstitucion, string sPeriodicidad, string sCantidadSolicita, string sNumCuotas, string sPlazoMeses, string sTasa,
                                       string sTipoTabla, string sNumDias, string sInteresFijo, string sMismoDia, string sObservaciones, string sEstadoCred,
                                       string sNumPagare, string sNumOperacion, string sFechaIniCred, string sCuentaBancos,
                                       DataSet ds, // DataSet de tabla de amortizacion
                                       out string sPVError, out string sError)
        {
            sPVError = "";
            sError = "";

            cn.Open();
            OracleTransaction myTrans1;
            OracleCommand myCMD = new OracleCommand();
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans1;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_OBLIGACIONES_FINANCIERAS.P_GRABAR_SOLICITUD";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_MONEDA", OracleDbType.Decimal)).Value = sCodigoMoneda;

            OracleParameter paramterNumCred = myCMD.Parameters.Add("PN_NUMERO_CREDITO", OracleDbType.NVarchar2);
            paramterNumCred.Direction = ParameterDirection.InputOutput;
            paramterNumCred.Value = sNumCredIn;

            myCMD.Parameters.Add(new OracleParameter("PN_INS_CODIGO", OracleDbType.Decimal)).Value = sCodigoInstitucion;
            myCMD.Parameters.Add(new OracleParameter("PV_PERIODICIDAD", OracleDbType.NVarchar2)).Value = sPeriodicidad;
            myCMD.Parameters.Add(new OracleParameter("PN_CANTIDAD_SOLICITA", OracleDbType.Decimal)).Value = sCantidadSolicita;
            myCMD.Parameters.Add(new OracleParameter("PN_NUMCUO", OracleDbType.Decimal)).Value = sNumCuotas;
            myCMD.Parameters.Add(new OracleParameter("PN_PLAZO_MESES", OracleDbType.Decimal)).Value = sPlazoMeses;
            myCMD.Parameters.Add(new OracleParameter("PN_TASA", OracleDbType.Decimal)).Value = sTasa;
            myCMD.Parameters.Add(new OracleParameter("PV_TIPO_TABLA", OracleDbType.NVarchar2)).Value = sTipoTabla;
            myCMD.Parameters.Add(new OracleParameter("PN_NUMDIAS", OracleDbType.Decimal)).Value = sNumDias;
            myCMD.Parameters.Add(new OracleParameter("PV_INTERES_FIJO", OracleDbType.NVarchar2)).Value = sInteresFijo;
            myCMD.Parameters.Add(new OracleParameter("PV_MISMODIA", OracleDbType.NVarchar2)).Value = sMismoDia;
            myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES", OracleDbType.NVarchar2)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("PV_ESTADO_CRED", OracleDbType.NVarchar2)).Value = sEstadoCred;
            myCMD.Parameters.Add(new OracleParameter("PV_NUM_PAGARE", OracleDbType.NVarchar2)).Value = sNumPagare;
            myCMD.Parameters.Add(new OracleParameter("PV_NUM_OPERACION", OracleDbType.NVarchar2)).Value = sNumOperacion;
            myCMD.Parameters.Add(new OracleParameter("PD_FECINICRED", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIniCred).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add(new OracleParameter("PV_CUE_CODIGO_BANCO", OracleDbType.NVarchar2)).Value = sCuentaBancos;


            OracleParameter parameterPV_Error = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            parameterPV_Error.Direction = ParameterDirection.Output;

            bool r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sNumCredOut = paramterNumCred.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterNumCred.Value.ToString();
            sPVError = parameterPV_Error.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterPV_Error.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }

            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans1;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_OBLIGACIONES_FINANCIERAS.P_GRABA_TABLAS";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumCredOut;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("Pn_orden_cuota", OracleDbType.Decimal)).Value = ds.Tables[0].Rows[i]["ORDEN_CUOTA"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_interes", OracleDbType.Decimal)).Value = ds.Tables[0].Rows[i]["INTERES"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_Rubros", OracleDbType.Decimal)).Value = ds.Tables[0].Rows[i]["RUBROS"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pd_fecha_vence", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(ds.Tables[0].Rows[i]["FECHA_VENCE"].ToString()).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("Pn_saldo", OracleDbType.Decimal)).Value = ds.Tables[0].Rows[i]["SALDO"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_capital", OracleDbType.Decimal)).Value = ds.Tables[0].Rows[i]["CAPITAL"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_estado", OracleDbType.NVarchar2)).Value = ds.Tables[0].Rows[i]["ESTADO"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2)).Value = sNumCredIn;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                if (!r || sError.Length != 0)
                {
                    myTrans1.Rollback();
                    cn.Close();
                    return r;
                }
            }


            myTrans1.Commit();
            cn.Close();
            return r;
        }

        //**********************ObligacionesFinancieras/solicitudcredito.aspx 
        // 23/09/2019
        public DataSet BuscarInstitucion(string sCodigoInst, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_OBLIGACIONES_FINANCIERAS.P_BUSCA_INSTITUCION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO", OracleDbType.Decimal)).Value = sCodigoInst;

            myCMD.Parameters.Add("C_INSTITUCIONES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        //**********************ObligacionesFinancieras/solicitudcredito.aspx 
        // 25/09/2019
        public DataSet ListarSolicitudCred(string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_OBLIGACIONES_FINANCIERAS.P_LISTA_CREDITOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            myCMD.Parameters.Add("C_LISTA_CRED", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        //**********************ObligacionesFinancieras/solicitudcredito.aspx 
        // 25/09/2019
        public DataSet ObtenerSolicitudCred(string sCodigoEmpresa, string sNumCred, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_OBLIGACIONES_FINANCIERAS.P_RECUPERA_CREDITO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_NumeroCRedito", OracleDbType.Decimal)).Value = sNumCred;

            myCMD.Parameters.Add("C_CABCRED", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_TABAMORT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        //**********************ObligacionesFinancieras/solicitudcredito.aspx 
        // 26/09/2019
        public Boolean EliminarSolicitudCredito(string sCodigoEmpresa, string sNumCredito, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            OracleCommand myCMD = new OracleCommand();
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans1;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_OBLIGACIONES_FINANCIERAS.P_ELIMINA_SOLICITUD";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_NumeroCRedito", OracleDbType.Decimal)).Value = sNumCredito;

            bool r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            if (!r || sError.Trim().Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }

            myTrans1.Commit();
            cn.Close();
            return r;
        }

        //**********************ObligacionesFinancieras/solicitudcredito.aspx 
        // 27/09/2019
        public Boolean LiquidarOperacion(string sCodigoEmpresa,string sCodigoUsuario, string sCodigoInstitucion, string sNumCredito,out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            OracleCommand myCMD = new OracleCommand();
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans1;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_OBLIGACIONES_FINANCIERAS.P_LIQUIDACION";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoUsuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Ins_Codigo", OracleDbType.Decimal)).Value = sCodigoInstitucion;
            myCMD.Parameters.Add(new OracleParameter("Pn_NumeroCredito", OracleDbType.Decimal)).Value = sNumCredito;

            OracleParameter parameterPV_Error = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            parameterPV_Error.Direction = ParameterDirection.Output;

            bool r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = parameterPV_Error.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterPV_Error.Value.ToString();
            if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }

            myTrans1.Commit();
            cn.Close();
            return r;
        }

        //**********************ObligacionesFinancieras/MantInstitucionesFinancieras.aspx 
        // 16/12/2019
        public DataSet ListarProcesosContables(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_OBLIGACIONES_FINANCIERAS.P_PROCCONTABLES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_PROCESOSCONT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        //**********************ObligacionesFinancieras/SolicitudCredito.aspx 
        // 17/12/2019
        public DataSet LisCuentasBancos(string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_OBLIGACIONES_FINANCIERAS.P_CUENTAS_BANCOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            myCMD.Parameters.Add("C_CUENTAS_BANCOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        //--02/01/2020
        //---ObligacionesFinancieras/OblPagosCreditos.aspx
        public DataSet ListaCreditosInst(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoInstitucion, string sMuestraCancelados, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_OBLIGACIONES_FINANCIERAS.P_VERCREDITOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Ins_Codigo", OracleDbType.Decimal)).Value = sCodigoInstitucion;
            myCMD.Parameters.Add(new OracleParameter("Pv_Muestra_Cancelados", OracleDbType.NVarchar2, 200)).Value = sMuestraCancelados;

            myCMD.Parameters.Add("C_CREDITOS_SOCIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //--02/01/2020
        //---ObligacionesFinancieras/OblPagosCreditos.aspx
        public DataSet CuotasCreditoInst(string sCodigoEmpresa, string sNumeroCredito,
                                         out string sCuotaPendiente, out string sCuotaTotalPendiente, out string sFechaCuotaPendiente,
                                         out string sCapitalPendiente, out string sTotalPendiente,
                                         out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_OBLIGACIONES_FINANCIERAS.P_CUOTAS_CREDITO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_credito", OracleDbType.Decimal)).Value = sNumeroCredito;

            OracleParameter paramterCuotaPendiente = myCMD.Parameters.Add("Pv_Cuota_Pendiente", OracleDbType.NVarchar2, 5000);
            paramterCuotaPendiente.Direction = ParameterDirection.Output;

            OracleParameter paramterCuotaTotPendiente = myCMD.Parameters.Add("Pv_Cuotas_Total_Pendientes", OracleDbType.NVarchar2, 5000);
            paramterCuotaTotPendiente.Direction = ParameterDirection.Output;

            OracleParameter paramterFechaCuotaPendiente = myCMD.Parameters.Add("Pv_Fecha_Cuota_Pendiente", OracleDbType.NVarchar2, 5000);
            paramterFechaCuotaPendiente.Direction = ParameterDirection.Output;

            OracleParameter paramterCapitalPendiente = myCMD.Parameters.Add("Pn_Capital_Pendiente", OracleDbType.NVarchar2, 5000);
            paramterCapitalPendiente.Direction = ParameterDirection.Output;

            OracleParameter paramterTotalPendiente = myCMD.Parameters.Add("Pn_total_pendiente", OracleDbType.Decimal);
            paramterTotalPendiente.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CUOTAS_TABLA_VARIABLE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CUOTAS_PAGADAS_CABECERA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_TOTAL_CUOTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sCuotaPendiente = paramterCuotaPendiente.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCuotaPendiente.Value.ToString();
            sCuotaTotalPendiente = paramterCuotaTotPendiente.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCuotaTotPendiente.Value.ToString();
            sFechaCuotaPendiente = paramterFechaCuotaPendiente.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterFechaCuotaPendiente.Value.ToString();
            sCapitalPendiente = paramterCapitalPendiente.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCapitalPendiente.Value.ToString();
            sTotalPendiente = paramterTotalPendiente.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterTotalPendiente.Value.ToString();

            return dt;
        }

        //--02/01/2020
        //---ObligacionesFinancieras/OblPagosCreditos.aspx
        public Boolean GuardarPagoCuota(string sCodigoEmpresa, string sValorPago, string sCodigoInstitucion,string sNumeroCredito, 
                                        string sNumeroCuota,string sCodigoSucursal, string sCodigoUsuario, string sObservaciones, string sCueCodigoBanco,
                                        out string sSecuenciaPago, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            OracleCommand myCMD = new OracleCommand();
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans1;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_OBLIGACIONES_FINANCIERAS.P_GRABA_PAGO";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_ValorPago", OracleDbType.Decimal)).Value = sValorPago;
            myCMD.Parameters.Add(new OracleParameter("Pn_Ins_Codigo", OracleDbType.Decimal)).Value = sCodigoInstitucion;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_credito", OracleDbType.Decimal)).Value = sNumeroCredito;
            myCMD.Parameters.Add(new OracleParameter("Pn_NumCuotasPaga", OracleDbType.Decimal)).Value = sNumeroCuota;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 500)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("pv_cue_codigo_Banco", OracleDbType.NVarchar2)).Value = sCueCodigoBanco;

            OracleParameter parameterSecuencia = myCMD.Parameters.Add("Pn_SecuenciaPago", OracleDbType.NVarchar2, 5000);
            parameterSecuencia.Direction = ParameterDirection.Output;

            OracleParameter parameterPV_Error = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            parameterPV_Error.Direction = ParameterDirection.Output;

            bool r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sSecuenciaPago = parameterSecuencia.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterSecuencia.Value.ToString();
            sPVError = parameterPV_Error.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterPV_Error.Value.ToString();
            if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }

            myTrans1.Commit();
            cn.Close();
            return r;
        }

        //--02/01/2020
        //---ObligacionesFinancieras/OblPagosCreditos.aspx
        public Boolean GuardarPagoTotal(string sCodigoEmpresa, string sValorPagoTotal, string sCodigoInstitucion, string sNumeroCredito,
                                        string sCodigoSucursal, string sCodigoUsuario, string sObservaciones, string sCueCodigoBanco,
                                        out string sSecuenciaPago, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            OracleCommand myCMD = new OracleCommand();
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans1;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_OBLIGACIONES_FINANCIERAS.P_GRABA_PAGO_TOTAL";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_ValorPagoTotal", OracleDbType.Decimal)).Value = sValorPagoTotal;
            myCMD.Parameters.Add(new OracleParameter("Pn_Ins_Codigo", OracleDbType.Decimal)).Value = sCodigoInstitucion;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_credito", OracleDbType.Decimal)).Value = sNumeroCredito;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 500)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("pv_cue_codigo_Banco", OracleDbType.NVarchar2)).Value = sCueCodigoBanco;

            OracleParameter parameterSecuencia = myCMD.Parameters.Add("Pn_SecuenciaPago", OracleDbType.NVarchar2, 5000);
            parameterSecuencia.Direction = ParameterDirection.Output;

            OracleParameter parameterPV_Error = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            parameterPV_Error.Direction = ParameterDirection.Output;

            bool r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sSecuenciaPago = parameterSecuencia.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterSecuencia.Value.ToString();
            sPVError = parameterPV_Error.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterPV_Error.Value.ToString();
            if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }

            myTrans1.Commit();
            cn.Close();
            return r;
        }
    }
}
