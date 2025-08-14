using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CapaDatosObjetos;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
using CapaDeDatos;
using System.Data;
using System.Diagnostics;
//17/11/2015
namespace CapaDeDatosMantenimiento
{
    public class clsMantenimiento : clsConectar
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public clsMantenimiento(objGeneral obj)
           : base(obj)
        { }

        //17/11/2015
        //Mantenimiento/SolicitudServicios.aspx
        public DataSet CargarListaServicios(out string sError, out string sPvError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_CONTRATADOS.P_LISTA_SERVICIOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_LISTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //17/11/2015
        //Mantenimiento/SolicitudServicios.aspx
        public DataSet CargarServiciosContratados(string sCodUsuario, out string sNombreSocio, out string sError, out string sPvError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_CONTRATADOS.P_LISTA_SERV_CONTRATADOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodUsuario;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Nombre_Socio", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_LISTA_CONTRATA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter2.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sNombreSocio = Convert.ToString(paramter1.Value);
            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        //Mantenimiento/SolicitudServicios.aspx
        public DataSet CargarSerContratadosDetalle(string sCodUsuario, string sCodServicio, out string sError, out string sPvError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_CONTRATADOS. P_LISTA_DET_SERV_CONT", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SERVICIO", OracleDbType.Decimal)).Value = sCodServicio;

            myCMD.Parameters.Add("C_LISTA_DET_SERV", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }


        //Mantenimiento/SolicitudServicios.aspx
        //18/11/2015
        public Boolean GuardarServicioContratado(string sAccion, string sCodServicio, string sCodSocio, string sFechaIni,
                                                 string sFechaFin, string sCupoMax, string sEstado, string sCodUsuario, string sCodAgencia,
                                                 string sCodSucursal, string sCodEmpresa, string identificacion, string montoAnterior, string nuevoConf,
                                                 out string sMensaje, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_CONTRATADOS.P_GRABA_SERV_CONTRATADO", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2, 200)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SERVICIO", OracleDbType.Decimal)).Value = sCodServicio;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("Pd_FECHAINI", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIni).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_FECHAFIN", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFin).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pn_CUPO_MAXIMO", OracleDbType.Decimal)).Value = sCupoMax;
            myCMD.Parameters.Add(new OracleParameter("Pv_ESTADO", OracleDbType.NVarchar2, 200)).Value = sEstado;
            myCMD.Parameters.Add(new OracleParameter("Pn_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_CODIGO_AGENCIA", OracleDbType.Decimal)).Value = sCodAgencia;
            myCMD.Parameters.Add(new OracleParameter("Pn_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = sCodSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_Mensaje", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sMensaje = Convert.ToString(paramter1.Value);
            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }

            #region Registrar auditoria
            sError = String.Empty;
            Boolean insertAuditoria = this.insertAudiSociosServiciosContratados(
                sCodSocio,
                identificacion,
                sCodSucursal,
                sCodUsuario,
                sCodServicio,
                sCodUsuario,
                montoAnterior,
                sCupoMax,
                sAccion,
                nuevoConf,
                "CABECERA",
                out sError
                );

            if (!String.IsNullOrEmpty(sError))
            {
                myTrans1.Rollback();
                cn.Close();
                r = false;
                return r;
            }

            if (insertAuditoria)
                log.Info("CONFIGURACIÓN SERVICIOS CABECERA: Registro de auditoria con éxito. \n");
            #endregion


            myTrans1.Commit();
            cn.Close();

            return r;
        }

        //Mantenimiento/SolicitudServicios.aspx
        public Boolean GuardarServicioDetalle(string sAccion, string sCodServicio, string sCodSocio, string sCodProducto, string sCodMoneda,
                                              string sNumCuenta, string sCupoMax, string sFecActualiza, string sCodUsuario, string sCodEmpresa,
                                              string sCodActiFinan, string identificacion, string sCodAgencia, string montoAnterior, string nuevoConf,
                                              out string sMensajes, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_CONTRATADOS.P_GRABA_DET_SERV_CONT", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2, 200)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SERVICIO", OracleDbType.Decimal)).Value = sCodServicio;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PRODUCTO", OracleDbType.Decimal)).Value = sCodProducto;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_MONEDA", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("PN_CUEN_NUMERO_CUENTA", OracleDbType.Decimal)).Value = sNumCuenta;
            myCMD.Parameters.Add(new OracleParameter("PN_CUPO_MAXIMO", OracleDbType.Decimal)).Value = sCupoMax;
            myCMD.Parameters.Add(new OracleParameter("Pd_FECHA_ACTUALIZA", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecActualiza).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pn_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_ACT_FINANCIERA", OracleDbType.Decimal)).Value = sCodActiFinan;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_Mensaje", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sMensajes = Convert.ToString(paramter1.Value);
            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }

            #region Registrar auditoria
            sError = String.Empty;
            Boolean insertAuditoria = this.insertAudiSociosServiciosContratados(
                sCodSocio,
                identificacion,
                sCodAgencia,
                sCodUsuario,
                sCodServicio,
                sCodUsuario,
                montoAnterior,
                sCupoMax,
                sAccion,
                nuevoConf,
                "DETALLE",
                out sError
                );

            if (!String.IsNullOrEmpty(sError))
            {
                myTrans1.Rollback();
                cn.Close();
                r = false;
                return r;
            }

            if (insertAuditoria)
                log.Info("CONFIGURACIÓN SERVICIOS DETALLE: Registro de auditoria con éxito. \n");
            #endregion


            myTrans1.Commit();
            cn.Close();
            return r;
        }

        public DataSet CargarProducto(string sCodigoUsuario, string sCodigoMoneda, string sTipoCliente,
                                       string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.p_productos", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_cliente", OracleDbType.Decimal)).Value = sTipoCliente;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("C_PRODUCTOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        //16/12/2015
        //**********************Mantenimiento/SociosNoAceptados.aspx
        public Boolean GuardarSocioNodeseados(string sCodId, string sApellidos, string sNombres, string sObservaciones, string sCodSucursal,
                                              string sCodUsuario, string sFecha, string sTelefono,
                                              byte[] foto, string sNombEmpresa, string sAccion, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_INFORMACION_SOCIOS.P_INGRESO_SOCIOS_NO_ACEPTADOS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pv_NumID", OracleDbType.NVarchar2, 200)).Value = sCodId;
            myCMD.Parameters.Add(new OracleParameter("Pv_Apellidos", OracleDbType.NVarchar2, 200)).Value = sApellidos;
            myCMD.Parameters.Add(new OracleParameter("Pv_Nombres", OracleDbType.NVarchar2, 200)).Value = sNombres;
            myCMD.Parameters.Add(new OracleParameter("pv_Observaciones", OracleDbType.NVarchar2, 200)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSucursal", OracleDbType.Decimal)).Value = sCodSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoUsuario", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pd_Fecha", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecha).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pv_telefono", OracleDbType.NVarchar2, 200)).Value = sTelefono;
            myCMD.Parameters.Add(new OracleParameter("pb_foto", OracleDbType.Blob)).Value = foto;
            myCMD.Parameters.Add(new OracleParameter("pv_nomb_empresa", OracleDbType.NVarchar2, 200)).Value = sNombEmpresa;

            myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2, 20)).Value = sAccion;



            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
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

        public DataSet ListarTransaccGestiones(string sTipoBusqueda, string sFiltro, string sFechaIncial, string sFechaFinal,
                                              out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INFORMACION_SOCIOS.P_LISTA_TRANSACC_GESTIONES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2, 200)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pv_filtro", OracleDbType.NVarchar2, 200)).Value = sFiltro;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIncial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_TRANSACC_GESTION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //16/12/2015
        //**********************Mantenimiento/SociosNoAceptados.aspx
        public DataSet ListarSociosNoDeseados(string sTipoBusqueda, string sFiltro, string sFechaIncial, string sFechaFinal,
                                              out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INFORMACION_SOCIOS.P_LISTA_SOCIOS_NO_ACEPTADOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2, 200)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pv_filtro", OracleDbType.NVarchar2, 200)).Value = sFiltro;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIncial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_SOCIOS_NO_ACEPTADOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //16/12/2015
        //**********************Mantenimiento/SociosNoAceptados.aspx
        public Boolean ValidaRUC_ID(string sNumID, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_VALIDACIONES.P_VALIDA_IDENTIFICACION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pv_numero_identificacion", OracleDbType.NVarchar2, 200)).Value = sNumID;
            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminar(myCMD, out sError);
            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            return r;
        }

        //21/04/2016
        //*******************Mantenimiento/AprobacionSocicios.aspx
        public DataSet ListAprobacionSocios(string sFechaIni, string sFechaFin, string sOpcion, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INFORMACION_SOCIOS.P_CONSUL_SOCIOS_APROB_CONSEJO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pd_Fecha_Ini", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIni).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_Fecha_Fin", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFin).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pv_opcion", OracleDbType.NVarchar2, 200)).Value = sOpcion;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }
        //21/04/2016
        //***********************Mantenimiento/AprobacionSocios.aspx
        public Boolean GuardarAprobacioSocios(string sCodSocios, string sFechaAprob, string sNumActa, string sCodUsuario, string sCodEmpresa,
                                              string sOpcion, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_INFORMACION_SOCIOS.P_GRABA_APROB_CONSEJO", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodSocios;
            myCMD.Parameters.Add(new OracleParameter("Pd_Fecha_Aprob", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaAprob).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pv_Num_Acta", OracleDbType.NVarchar2, 200)).Value = sNumActa;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodUsuario", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pv_opcion", OracleDbType.NVarchar2, 200)).Value = sOpcion;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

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
            }
            return r;
        }

        public Boolean AnularCertificadoPoliza(string sCodigoPlazo, string sCodigoUsuario, string sClasePoliza, out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("P_ELIMINA_CERTIFICADO_POLIZA", cn);
            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PLAZO", OracleDbType.Decimal)).Value = sCodigoPlazo;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("PV_CLASE_POLIZA", OracleDbType.NVarchar2)).Value = sClasePoliza;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_CODIGO_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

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
                return r;
            }
        }

        public Boolean GuardarConceptosPreCancelCred(string sCodigo, string sCodigoUsuario, string sConcepto, string sEstado, string sAccion,
                                                    out string sCodigoOut, out string sMensaje, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_PAGOS_CREDITO.INGMODELI_CONCEPTOS_PRECAN", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramterCodigo = myCMD.Parameters.Add("pn_codigo", OracleDbType.NVarchar2, 200);
            paramterCodigo.Direction = ParameterDirection.InputOutput;
            paramterCodigo.Value = sCodigo;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_concepto", OracleDbType.NVarchar2, 200)).Value = sConcepto;
            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2, 200)).Value = sEstado;
            myCMD.Parameters.Add(new OracleParameter("PV_ACCION", OracleDbType.NVarchar2, 200)).Value = sAccion;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sCodigoOut = paramterCodigo.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCodigo.Value.ToString();
            sMensaje = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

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
            }
            return r;
        }

        public DataSet ListaConceptoPrecancelacion(string sCodigo, string sConcepto, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PAGOS_CREDITO.LST_CONCEPTOS_PRECAN", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO", OracleDbType.NVarchar2, 200)).Value = sCodigo;
            myCMD.Parameters.Add(new OracleParameter("PV_CONCEPTO", OracleDbType.NVarchar2, 200)).Value = sConcepto;
            myCMD.Parameters.Add("C_CONCEPTOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }


        public Boolean GuardarGruposOrganizados(string sCodigoUsuario, string sAccion, string sCodigoEmpresa, string sCodigoGrupOrgInput, string sNombreGrupoOrganizado,
                                                string sDireccion, string sTelefono, string sEmail, string sObservaciones,
                                                out string sCodigoGrupOrgOutPut, out string sMensaje, out string sPVError, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_SOCIOS.P_MANT_GRUPOS_ORGANIZADOS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2, 200)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            OracleParameter paramterCodigoGrupOrg = myCMD.Parameters.Add("pn_codigo_empresa_gruporg", OracleDbType.Decimal);
            paramterCodigoGrupOrg.Direction = ParameterDirection.InputOutput;
            paramterCodigoGrupOrg.Value = new OracleDecimal(Decimal.TryParse(sCodigoGrupOrgInput, out sDecimal) ? sDecimal : -1);

            myCMD.Parameters.Add(new OracleParameter("pv_nombre_empresa_gruporg", OracleDbType.NVarchar2, 200)).Value = sNombreGrupoOrganizado;
            myCMD.Parameters.Add(new OracleParameter("pv_direccion", OracleDbType.NVarchar2, 200)).Value = sDireccion;
            myCMD.Parameters.Add(new OracleParameter("pv_telefono", OracleDbType.NVarchar2, 200)).Value = sTelefono;
            myCMD.Parameters.Add(new OracleParameter("pv_e_mail", OracleDbType.NVarchar2, 200)).Value = sEmail;
            myCMD.Parameters.Add(new OracleParameter("pv_observacion", OracleDbType.NVarchar2, 500)).Value = sObservaciones;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sCodigoGrupOrgOutPut = paramterCodigoGrupOrg.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCodigoGrupOrg.Value.ToString();
            sMensaje = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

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


        //27/12/2017
        //*******************Mantenimiento/GruposOrganizados.aspx
        public DataSet ListaGruposOrganizados(string sTipoConsulta, string sFiltro, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_SOCIOS.P_CONSULTA_GRUPOS_ORGANIZADOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_TIPO_CONSULTA", OracleDbType.NVarchar2, 10)).Value = sTipoConsulta;
            myCMD.Parameters.Add(new OracleParameter("PV_FILTRO", OracleDbType.NVarchar2, 200)).Value = sFiltro;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        public DataSet GeneraArchivoConciliacion(string sFechaInicial, string sFechaFinal, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSFERENCIA_WEB.P_GENERA_ARCH_CONCILIACION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pd_tranfechaIni", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_tranfechaFin", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add("C_Cabecera", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_Detalle", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //---18/10/2018--
        //--Default.aspx
        public DataSet MensajesUsuarios(string sCodigoUsuario, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_MENSAJES_OPERATIVOS.P_LISTA_MENSAJES_PENDIENTES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            myCMD.Parameters.Add("C_MENSAJES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //--18/10/2018--
        //--Default.aspx
        public Boolean GuardarEstadosMensajes(string sCodigoUsuario, DataTable dt, out string sPVError, out string sError)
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
                myCMD.CommandText = "PK_MENSAJES_OPERATIVOS.P_ACTUALIZA_ESTADO_MENSAJE";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_mensaje", OracleDbType.Decimal)).Value = dt.Rows[i]["Pn_codigo_mensaje"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["pv_estado"].ToString();

                OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                paramter2.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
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

        //--18/10/2018--
        //--Mantenimiento/MensajesUsuarios.aspx
        public Boolean GuardarMensajesUsuarios(string sCodigoEmpresa, string sCodigoUsuario, string sTerminal, DataTable dt, out string sPVError, out string sError)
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
                myCMD.CommandText = "PK_MENSAJES_OPERATIVOS.P_ENVIA_MENSAJE";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO_ENVIA", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO_DESTINO", OracleDbType.Decimal)).Value = dt.Rows[i]["PN_CODIGO_USUARIO_DESTINO"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PV_MENSAJE", OracleDbType.NVarchar2)).Value = dt.Rows[i]["PV_MENSAJE"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PV_TERMINAL", OracleDbType.NVarchar2)).Value = sTerminal;

                OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                paramter2.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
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

        //---18/10/2018--
        //--Mantenimiento.MensajesUsuarios.aspx
        public DataSet ListaMensajesUsuarios(string sCodigoUsuario, string sEstado, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_MENSAJES_OPERATIVOS.P_LISTA_MENSAJES_USUARIOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2)).Value = sEstado;

            myCMD.Parameters.Add("C_MENSAJES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //---06/11/2018--
        //--Mantenimiento.MensajesUsuarios.aspx
        public DataSet ListaUsuariosDepartamento(string sCodigoEmpresa, string sTipoConsulta, string sCodigoDepartamento, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_MENSAJES_OPERATIVOS.P_LISTA_USUARIOS_DEP", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PV_TIPO_CONSULTA", OracleDbType.NVarchar2)).Value = sTipoConsulta;
            myCMD.Parameters.Add(new OracleParameter("PV_DEP_CODIGO", OracleDbType.NVarchar2)).Value = sCodigoDepartamento;

            myCMD.Parameters.Add("C_USUARIOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //---06/11/2018--
        //--Mantenimiento.MensajesUsuarios.aspx
        public DataSet DatosRepresentante(string sNumeroCedula, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INFORMACION_SOCIOS.P_RECUP_INFO_REPRESENTANTE", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pv_mcli_numero_id", OracleDbType.NVarchar2)).Value = sNumeroCedula;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DATOS_REF_PERS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //--18/10/2018--
        //--Mantenimiento/SolicitudServicios.aspx
        public Boolean DesactivarUsuarios(string sCodigoEmpresa, string sCodigoUsuario, string sCodigoSocio, string sEstado,
                                          string Observaciones, out string sPVError, out string sError)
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

            myCMD = new OracleCommand();
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_SERVICIOS_WEB.P_ACTIVA_DESACTIVA_USUARIO";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Lv_estado", OracleDbType.NVarchar2, 200)).Value = sEstado;
            myCMD.Parameters.Add(new OracleParameter("Pv_observaciones", OracleDbType.NVarchar2)).Value = Observaciones;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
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

        //**19/06/2019
        //****Mantenimiento/Boletos.aspx
        public Boolean GuardarCampania(string sAccion, string sCodigoUsuario, string sInputCodigoCampana, string sReferencia, string sDescripcion,
                                      string sFechaInicio, string sFechaFinal, string sCondiciones, string sPoliticas, string sEstado, string sTerminal,
                                      DataTable dtDetalle, out string sOutCodigoCampana, out string sMensaje, out string sPV_Error, out string sError)
        {
            Decimal sDecimal;

            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_PREMIOS_BOLETOS.P_MANT_CAMPANIA", cn);
            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_ACCION", OracleDbType.NVarchar2, 100)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter paramterCodigoCampana = myCMD.Parameters.Add("PN_CODIGO_CAMPANIA", OracleDbType.Decimal);
            paramterCodigoCampana.Direction = ParameterDirection.InputOutput;
            paramterCodigoCampana.Value = new OracleDecimal(Decimal.TryParse(sInputCodigoCampana, out sDecimal) ? sDecimal : 0);

            myCMD.Parameters.Add(new OracleParameter("PV_REFERENCIA", OracleDbType.NVarchar2, 200)).Value = sReferencia;
            myCMD.Parameters.Add(new OracleParameter("PV_DESCRIPCION", OracleDbType.NVarchar2, 200)).Value = sDescripcion;
            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_INICIO", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicio).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_FIN", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("PV_CONDICIONES", OracleDbType.NVarchar2, 200)).Value = sCondiciones;
            myCMD.Parameters.Add(new OracleParameter("PV_POLITICAS", OracleDbType.NVarchar2, 200)).Value = sPoliticas;
            myCMD.Parameters.Add(new OracleParameter("PV_ESTADO", OracleDbType.NVarchar2, 200)).Value = sEstado;
            myCMD.Parameters.Add(new OracleParameter("PV_TERMINAL", OracleDbType.NVarchar2, 200)).Value = sTerminal;

            OracleParameter paramterMensaje = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
            paramterMensaje.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sOutCodigoCampana = paramterCodigoCampana.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCodigoCampana.Value.ToString();
            sMensaje = paramterMensaje.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterMensaje.Value.ToString();
            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            if (r && sPV_Error.Trim().Length == 0 && sError.Length == 0)
            {
                if (sAccion == "GRABAR")
                {
                    if (dtDetalle != null)
                    {
                        for (int i = 0; i < dtDetalle.Rows.Count; i++)
                        {
                            myCMD = new OracleCommand();
                            myCMD.Connection = cn;
                            myCMD.CommandText = "PK_PREMIOS_BOLETOS.P_MANT_CAMPANIA_PREMIOS";
                            myCMD.CommandType = CommandType.StoredProcedure;

                            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
                            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_CAMPANIA", OracleDbType.Decimal)).Value = sOutCodigoCampana;
                            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_OBSEQUIO", OracleDbType.Decimal)).Value = dtDetalle.Rows[i]["CODIGO_OBSEQUIO"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PN_ORDEN", OracleDbType.Decimal)).Value = dtDetalle.Rows[i]["ORDEN"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_TERMINAL", OracleDbType.NVarchar2)).Value = sTerminal;

                            OracleParameter paramterMensajeDet = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                            paramterMensajeDet.Direction = ParameterDirection.Output;

                            OracleParameter paramterErrorDet = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                            paramterErrorDet.Direction = ParameterDirection.Output;

                            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                            sMensaje = paramterMensajeDet.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterMensajeDet.Value.ToString();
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

        //---20/06/2019--
        //--Mantenimiento.PopupBusquedaCampania.aspx
        public DataSet BusquedaCapania(string sTipo, string sFechaInicial, string sFechaFinal, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PREMIOS_BOLETOS.P_LISTA_CAMPANIAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_TIPO", OracleDbType.NVarchar2)).Value = sTipo;//--F=FECHAS, G=GENERAL
            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_INICIAL", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_FINAL", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //---20/06/2019--
        //--Mantenimiento.Boletos.aspx
        public DataSet BusquedaCapaniaCabDet(string sCodigoCampania, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PREMIOS_BOLETOS.P_MUESTRA_CAMPANIA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_CAMPANIA", OracleDbType.Decimal)).Value = sCodigoCampania;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CAMPANIA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_PREMIOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //---20/06/2019--
        //--Transacciones.aspx
        public DataSet VerificaCampania(out string sCodigoCampania, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PREMIOS_BOLETOS.P_VERIFICA_CAMPANIAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramterCodigoCampania = myCMD.Parameters.Add("PN_CODIGO_CAMPANIA", OracleDbType.Decimal);
            paramterCodigoCampania.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sCodigoCampania = paramterCodigoCampania.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCodigoCampania.Value.ToString();
            sPvError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //---20/06/2019--
        //--Transacciones.aspx
        public DataSet VerificaCampaniaCodiciones(string sCodigoCampania, string sCodigoMovimiento, string sValidaCondiciones, out string sExisteBoletos, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PREMIOS_BOLETOS.P_VERIFICA_CONDICIONES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_CAMPANIA", OracleDbType.Decimal)).Value = sCodigoCampania;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_MOVIMIENTO", OracleDbType.Decimal)).Value = sCodigoMovimiento;
            myCMD.Parameters.Add(new OracleParameter("PV_VALIDA", OracleDbType.NVarchar2)).Value = sValidaCondiciones;

            OracleParameter paramterBoletos = myCMD.Parameters.Add("PV_EXISTEN_BOLETOS", OracleDbType.NVarchar2, 200);
            paramterBoletos.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_BOLETOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_PREMIOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sExisteBoletos = paramterBoletos.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterBoletos.Value.ToString();
            sPvError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //06/09/2019
        //**********************Mantenimiento/SociosNoAceptados.aspx
        public bool VerificarExistenciaPosibleSocio(string sNumId, out string sMensaje, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INFORMACION_SOCIOS.P_VERIFICA_POSIBLE_SOC", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_num_identificacion", OracleDbType.NVarchar2, 200)).Value = sNumId;

            OracleParameter paramterExiste = myCMD.Parameters.Add("PV_EXISTE", OracleDbType.NVarchar2, 1);
            paramterExiste.Direction = ParameterDirection.Output;

            OracleParameter paramterMensaje = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 200);
            paramterMensaje.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DevolverDataSet(myCMD, out sError);

            string existe = paramterExiste.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterExiste.Value.ToString();
            sMensaje = paramterMensaje.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterMensaje.Value.ToString();
            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            if (existe.ToUpper() == "S" || sPVError.Trim().Length > 0)
                return true;

            return false;
        }

        //05/09/2019
        //**********************Mantenimiento/SociosNoAceptados.aspx
        public DataSet ListarGestionesPersona(string sNumId, out string sNumGestion, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INFORMACION_SOCIOS.P_LST_GESTIONES_POS_SOC", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_num_identificacion", OracleDbType.NVarchar2, 200)).Value = sNumId;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter = myCMD.Parameters.Add("PN_NUM_GESTION", OracleDbType.Decimal);
            paramter.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sNumGestion = paramter.Value.ToString();
            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //05/09/2019
        //**********************Mantenimiento/SociosNoAceptados.aspx
        public Boolean GrabarGestionPersona(string sNumGestion, string sNumId, string sFechaGestion, string sTipoGestion,
                                            string sTipoOperacion, string sObservacion, string sCodigoSucursal, string sCodigoUsuario,
                                            string sEstado, string sFechaTentativa, string sCapital, string sTasa, string sPlazo,
                                            out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_INFORMACION_SOCIOS.P_GRABA_GESTIONES_POS_SOC", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_num_gestion", OracleDbType.Decimal)).Value = sNumGestion;
            myCMD.Parameters.Add(new OracleParameter("pv_num_identificacion", OracleDbType.NVarchar2, 13)).Value = sNumId;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_gestion", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaGestion).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_gestion", OracleDbType.NVarchar2, 20)).Value = sTipoGestion;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_operacion", OracleDbType.NVarchar2, 20)).Value = sTipoOperacion;
            myCMD.Parameters.Add(new OracleParameter("pv_observacion", OracleDbType.NVarchar2, 500)).Value = sObservacion;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2, 1)).Value = sEstado;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_tentativa", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaTentativa).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pn_capital", OracleDbType.Decimal)).Value = sCapital;
            myCMD.Parameters.Add(new OracleParameter("pn_tasa", OracleDbType.Decimal)).Value = sTasa;
            myCMD.Parameters.Add(new OracleParameter("pn_plazo", OracleDbType.Decimal)).Value = sPlazo;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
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

        //**06/12/2019
        //**********************informaciosocio.aspx
        public DataSet DatosConyuge(string sNumeroIdentificacion, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INFORMACION_SOCIOS.P_DATOS_CONYUGE", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_num_identificacion", OracleDbType.NVarchar2, 200)).Value = sNumeroIdentificacion;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_DIRECCIONES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //07/07/2020  transacciones gestiones
        public Boolean AutorizarTransaccGestion(DataTable dt, out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            Boolean r = true;
            sError = "";
            sPV_Error = "";

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_INFORMACION_SOCIOS.P_GRABA_TRANSAC_GESTIONES";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("pn_num_gestion", OracleDbType.Decimal)).Value = dt.Rows[i]["pn_num_gestion"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_num_identificacion", OracleDbType.NVarchar2)).Value = dt.Rows[i]["pv_num_identificacion"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pd_fecha_gestion", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(dt.Rows[i]["pd_fecha_gestion"].ToString()).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("pv_tipo_operacion", OracleDbType.NVarchar2)).Value = dt.Rows[i]["pv_tipo_operacion"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = dt.Rows[i]["pn_codigo_usuario"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usr_reemplaza", OracleDbType.Decimal)).Value = dt.Rows[i]["pn_codigo_usr_reemplaza"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2)).Value = dt.Rows[i]["pv_estado"].ToString();

                /* myCMD.Parameters.Add("c_autoriza_vacaciones", OracleDbType.RefCursor).Direction = ParameterDirection.Output;*/

                OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

                if (sError.Trim().Length != 0 || sPV_Error.Trim().Length != 0)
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

        public DataSet CargarTipoCompaniaCelular(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INFORMACION_SOCIOS.P_TIPOS_TELEFONIA_CELULAR", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("C_TIPOS_TELEFONIA_CELULAR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        //--30/08/2021
        //--informacioSocio.aspx
        public Boolean GuardarInfoActualiza(string sAccion, string sCodigoSocio, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia,
                                            string sCodigoUsuario, string sNombreMaquina, string sSecuencia, string sImprime, DataTable dt,
                                            out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            Boolean r = true;
            sError = "";
            sPV_Error = "";

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_INFORMACION_SOCIOS.P_GUARDA_AUDI_ACT_INFO";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2)).Value = sAccion;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2)).Value = sNombreMaquina;
                myCMD.Parameters.Add(new OracleParameter("pv_campo_modificado", OracleDbType.NVarchar2)).Value = dt.Rows[i]["pv_campo_modificado"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_datos_campo_ant", OracleDbType.NVarchar2, 500)).Value = dt.Rows[i]["pv_datos_campo_ant"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_secuencia", OracleDbType.Decimal)).Value = sSecuencia;
                myCMD.Parameters.Add(new OracleParameter("pv_imprime", OracleDbType.NVarchar2)).Value = sImprime;

                OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

                if (sError.Trim().Length != 0 || sPV_Error.Trim().Length != 0)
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


        //06/10/2021
        //Mantenimiento/SolicitudPensionJubilacion.aspx
        public DataSet CargarInsitutciones(out string sError, out string sPvError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_CONTRATADOS.P_LISTA_INSTITUCIONES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_LISTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }


        //Mantenimiento/SolicitudPensionJubilacion.aspx
        //07/10/2021
        public Boolean GuardarInstiJubilacion(string sAccion, string sCodInstitucion, string sNombreInst, string sCargoPersona,
                                              string sRucCiInstitucion, string sPerosonaEncargada,
                                              out string sMensaje, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_CONTRATADOS.P_GRABA_INSTITUCIONES", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2, 200)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_INSTITUCION", OracleDbType.Decimal)).Value = sCodInstitucion;
            myCMD.Parameters.Add(new OracleParameter("Pv_NOMBRE", OracleDbType.NVarchar2, 200)).Value = sNombreInst;
            myCMD.Parameters.Add(new OracleParameter("Pv_CARGO", OracleDbType.NVarchar2, 200)).Value = sCargoPersona;
            myCMD.Parameters.Add(new OracleParameter("Pv_RUC_INSTITUCION", OracleDbType.NVarchar2, 200)).Value = sRucCiInstitucion;
            myCMD.Parameters.Add(new OracleParameter("Pv_PERSONA_ENCARGADA", OracleDbType.NVarchar2, 200)).Value = sPerosonaEncargada;
            OracleParameter paramter1 = myCMD.Parameters.Add("PV_Mensaje", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sMensaje = Convert.ToString(paramter1.Value);
            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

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
            }
            return r;
        }

        public Boolean GuardarSolictudes(string sAccion, string sCodInstitucion, string sCodSocio, string sCodEstado, string sCodUsuario,
                                              string sSucursal, string sCodEmpresa, string sPeriodicidad, string sTipoEmpleado,
                                              string sTipoPago, out string sMensajes, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_CONTRATADOS.P_GRABA_SOLI_JUBILACION", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2, 20)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_INSTITUCION", OracleDbType.Decimal)).Value = sCodInstitucion;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("Pv_ESTADO", OracleDbType.NVarchar2, 2)).Value = sCodEstado;
            myCMD.Parameters.Add(new OracleParameter("Pn_CODIGO_USUARIO", OracleDbType.NVarchar2, 20)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = sSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pv_PERIODICIDAD", OracleDbType.NVarchar2, 2)).Value = sPeriodicidad;
            myCMD.Parameters.Add(new OracleParameter("Pv_TIPO_EMPLEADO", OracleDbType.NVarchar2, 2)).Value = sTipoEmpleado;
            myCMD.Parameters.Add(new OracleParameter("PV_TIPO_PAGO", OracleDbType.NVarchar2, 2)).Value = sTipoPago;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_Mensaje", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sMensajes = Convert.ToString(paramter1.Value);
            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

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
            }
            return r;
        }

        //12/10/2021
        //Mantenimiento/SolicitudPensionJubilacion.aspx
        public DataSet ListaSolicitudes(string sCodigoSocio, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INFORMACION_SOCIOS.P_LISTA_SOLIJUB_REGISTRADAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodigoSocio;

            myCMD.Parameters.Add("C_LISTA_SOLICITUDES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //11/10/2021
        //Mantenimiento/SolicitudServicios.aspx
        public DataSet CargarSolitudes(string sCodUsuario, out string sError, out string sPvError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_CONTRATADOS.P_LISTA_SOLIJUB_REGISTRADAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodUsuario;

            myCMD.Parameters.Add("C_LISTA_SOLICITUDES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter2.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        //**13/08/2021
        //**********************estadoEconomico.aspx
        public DataSet devuelveEstadoEconomicoSiniestro(string sCodEmp, string sCodSocio, string sFechaFallecimiento, out string sCodSucPer, out string sNomSucPer,
                                                    out string sCodAgenPer, out string sNomAgenPer, out string sNumID, out string sCambioSucursal,
                                                    out string sMensajeCambio, out string sNombreSocio, out string sCodigoSocioConyuge, out string sMensajeria, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_estado_economico_socio.P_ESTADO_ECON_SINIESTRO_SOCIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_FALLECIMIENTO", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFallecimiento).ToString("dd/MM/yyyy")));

            OracleParameter paramter1 = myCMD.Parameters.Add("PN_COD_SUC_PERTENECE", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_NOM_SUC_PERTENECE", OracleDbType.NVarchar2, 200);
            paramter2.Direction = ParameterDirection.Output;

            OracleParameter paramter3 = myCMD.Parameters.Add("PN_COD_AGE_PERTENECE", OracleDbType.Decimal);
            paramter3.Direction = ParameterDirection.Output;

            OracleParameter paramter4 = myCMD.Parameters.Add("PV_NOM_AGE_PERTENECE", OracleDbType.NVarchar2, 200);
            paramter4.Direction = ParameterDirection.Output;

            OracleParameter paramter5 = myCMD.Parameters.Add("PV_NUMERO_ID", OracleDbType.NVarchar2, 200);
            paramter5.Direction = ParameterDirection.Output;

            OracleParameter paramter6 = myCMD.Parameters.Add("pv_cambia_sucursal", OracleDbType.NVarchar2, 200);
            paramter6.Direction = ParameterDirection.Output;

            OracleParameter paramter7 = myCMD.Parameters.Add("pv_mensaje_cambio_suc", OracleDbType.NVarchar2, 200);
            paramter7.Direction = ParameterDirection.Output;

            OracleParameter paramter9 = myCMD.Parameters.Add("pv_nombre_socio", OracleDbType.NVarchar2, 200);
            paramter9.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("c_cuentas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_creditos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_inversiones", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_garantias", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_AHORRO_MOVIL", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterCodigoConyuge = myCMD.Parameters.Add("Pn_CodigoSocioConyuge", OracleDbType.NVarchar2, 200);
            paramterCodigoConyuge.Direction = ParameterDirection.Output;

            OracleParameter paramter8 = myCMD.Parameters.Add("Pv_Mensajeria", OracleDbType.NVarchar2, 2000);
            paramter8.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sCodSucPer = Convert.ToString(paramter1.Value);
            sNomSucPer = Convert.ToString(paramter2.Value);
            sCodAgenPer = Convert.ToString(paramter3.Value);
            sNomAgenPer = Convert.ToString(paramter4.Value);
            sNumID = Convert.ToString(paramter5.Value);
            sCambioSucursal = Convert.ToString(paramter6.Value);
            sMensajeCambio = Convert.ToString(paramter7.Value);
            sNombreSocio = Convert.ToString(paramter9.Value);

            sCodigoSocioConyuge = paramterCodigoConyuge.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCodigoConyuge.Value.ToString();

            sMensajeria = paramter8.Value.ToString();

            return dt;

        }

        //---23/09/2022--
        //--Mantenimiento/SociosNoAceptados.aspx
        public DataSet busquedaPosibleSocios(string tipoBusqueda, string filtro, string fechaInicial, string fechaFinal, string codigoRol,
                                             string codigoUsuario, string codigoSucursal, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INFORMACION_SOCIOS.P_CONSULTA_POSIBLE_SOCIOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = tipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pv_filtro", OracleDbType.NVarchar2)).Value = filtro;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_rol", OracleDbType.NVarchar2)).Value = codigoRol;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_POSIBLES_SOCIOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //---07/11/2022--
        //--Mantenimiento/ListadoSociosMayorDeEdad.aspx
        public DataSet busquedaSocMayMenEdad(string tipoBusqueda, string sTodasSuc, string codigoSucursal, string fechaInicial, string fechaFinal, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INFORMACION_SOCIOS.P_CONSULTA_SOCIO_MAYOR_MENOR", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = tipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pv_todas_suc", OracleDbType.NVarchar2)).Value = sTodasSuc;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaFinal).ToString("dd/MM/yyyy")));


            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_LISTA_SOCIOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //--informaciosocio.aspx
        //10/01/2023
        public Boolean guardaDocumentoActSocio(string accion, string codigoSocio, string codigoDocumento, string codigoOpcion,
                                              string documento, string codigoFirma, string codigoEmpresa, string codigoAgencia, string codigoSucursal,
                                              string codigoUsuario, string codigoMaquina, string nombreFirma, string pass, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_INFORMACION_SOCIOS.P_GUARDAR_DOCU_ACT_INFO_SOCIOS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2, 200)).Value = accion;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_documento", OracleDbType.Decimal)).Value = codigoDocumento;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_opcion", OracleDbType.NVarchar2, 200)).Value = codigoOpcion;
            myCMD.Parameters.Add(new OracleParameter("pc_documento", OracleDbType.Clob)).Value = documento;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_firma", OracleDbType.Decimal)).Value = codigoFirma;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = codigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_maquina", OracleDbType.NVarchar2, 200)).Value = codigoMaquina;
            myCMD.Parameters.Add(new OracleParameter("pv_nomfirma", OracleDbType.NVarchar2, 200)).Value = nombreFirma;
            myCMD.Parameters.Add(new OracleParameter("pv_pass", OracleDbType.NVarchar2, 200)).Value = pass;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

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

        //--informaciosocio.aspx
        //10/01/2023
        public DataSet DatosSociosFirmaDigital(string sCodigoSocio, string sCodigoProducto, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_DATOS_SOCIOS_FIRMA_DIGITAL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PRODUCTO", OracleDbType.Decimal)).Value = sCodigoProducto;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //--MantMetasColocaciones.aspx
        //--13/02/2023
        public DataSet listaSucursalesMetas(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRA_PERMISOS.P_LISTA_SUCURSALES_META", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_SUCURSALES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //--MantMetasColocaciones.aspx
        //--13/02/2023
        public Boolean guardarMetas(DataTable valoresMetas, string codigoSucursal, string codigoEmpresa, string observaciones, string codigoSucAct,
                                    string codigoAgenAct, string codigoUsuairo, string nombreMaquina, string fechaCreacion, string fechaFin, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            sPVError = "";
            sError = "";

            string updateAudi = "update SIFV_AUDI_METAS_SUCURSALES " +
                                "set estado = 'I' " +
                                "where codigo_empresa = :CodigoEmpresa " +
                                "and codigo_sucursal = :CodigoSucursal " +
                                "and estado = 'A'";
            OracleCommand myCMD = new OracleCommand(updateAudi, cn);
            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.Text;
            myCMD.Parameters.Add(new OracleParameter("CodigoEmpresa", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("CodigoSucursal", OracleDbType.Decimal)).Value = codigoSucursal;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }

            foreach (DataRow valorMeta in valoresMetas.Rows)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans1;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_ADMINISTRA_PERMISOS.P_GUARDA_METAS";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_codigo_meta", OracleDbType.Decimal)).Value = valorMeta["codigo_meta"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_valor_meta", OracleDbType.Decimal)).Value = valorMeta["valor_meta"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 500)).Value = observaciones;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_suc_act", OracleDbType.Decimal)).Value = codigoSucAct;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_age_act", OracleDbType.Decimal)).Value = codigoAgenAct;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuairo;
                myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2, 200)).Value = nombreMaquina;
                myCMD.Parameters.Add(new OracleParameter("pv_fecha_creacion", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaCreacion).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("pv_fecha_fin", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaFin).ToString("dd/MM/yyyy")));

                OracleParameter paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramter2.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

                if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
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

        //--
        //--14/06/2023
        public DataSet busquedaCuentasApertura(string tipoBusqueda, string fechaInicial, string fechaFinal, string codigoEstado, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ASIGNACION_CUENTAS.P_BUSQUEDA_CUENTAS_APERTURA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = tipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_estado", OracleDbType.Decimal)).Value = codigoEstado;

            myCMD.Parameters.Add("C_CUENTAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //--14/06/2023
        //--
        public Boolean guardaVerificacionAperturaCuenta(string accion, string codigoEmpresa, string codigoAgencia, string codigoSucursal, string codigoUsuario,
                                                        string nombreMaquina, DataTable dt, out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            Boolean r = true;
            sError = "";
            sPV_Error = "";

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_ASIGNACION_CUENTAS.P_GUARDA_VERIFICACION_CUENTAS";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2)).Value = accion;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = dt.Rows[i]["CODIGO_SOCIO"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = dt.Rows[i]["CODIGO_PRODUCTO"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_cuen_numero_cuenta", OracleDbType.Decimal)).Value = dt.Rows[i]["CUEN_NUMERO_CUENTA"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2)).Value = dt.Rows[i]["OBSERVACIONES"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2)).Value = dt.Rows[i]["ESTADO"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = codigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2, 1000)).Value = nombreMaquina;

                OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

                if (sError.Trim().Length != 0 || sPV_Error.Trim().Length != 0)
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

        //--
        //--14/06/2023
        public DataSet busquedaCuentasVerificadas(string tipoBusqueda, string fechaInicial, string fechaFinal, string codigoEstado, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ASIGNACION_CUENTAS.P_BUSQUEDA_CUENTAS_VERIFICADAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = tipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_estado", OracleDbType.Decimal)).Value = codigoEstado;

            myCMD.Parameters.Add("C_CUENTAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //--
        //--26/06/2023
        public DataSet observacionesVerificaCuentas(string codigoSocio, string codigoProducto, string cuenNumeroCuenta, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ASIGNACION_CUENTAS.P_OBSERVACIONES_CUEN_VERIFICADAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = codigoProducto;
            myCMD.Parameters.Add(new OracleParameter("pn_cuen_numero_cuenta", OracleDbType.Decimal)).Value = cuenNumeroCuenta;

            myCMD.Parameters.Add("C_OBSERVACIONES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        public Boolean insertAudiSociosServiciosContratados(string codigoSocio, string identificacion, string agenciaSolicitud, string usuarioSolicitud,
                                                            string codigoServicio, string usuarioAprobacion, string montoAnterior, string montoSolicitado,
                                                            string accion, string nuevo, string cabeceraDetalle, out string sError)
        {
            Boolean saveAudit = false;
            sError = "";
            log.Info($"DATA INSERT AUDI: >>>{codigoSocio}, >>>{identificacion}, >>>{agenciaSolicitud}, >>>{usuarioSolicitud}, >>>{codigoServicio}, >>>{usuarioAprobacion}, >>>{montoAnterior}, >>>{montoSolicitado}, >>>{accion}, >>>{cabeceraDetalle} \n");

            string accionAux = "S";
            if (!String.IsNullOrEmpty(nuevo))
            {
                if (nuevo.Trim().Equals("NUEVO"))
                    accionAux = "C";
            }
            else if (accion.Trim().Equals("GRABAR"))
            {
                accionAux = "U";
            }
            else if (accion.Trim().Equals("ELIMINAR"))
            {
                accionAux = "D";
            }

            try
            {
                string sql = @"INSERT INTO coopcrea.audi_socios_servicios_contratados (
                                    fecha_solicitud,
                                    codigo_socio,
                                    identificacion,
                                    agencia_solicitud,
                                    usuario_solicitud,
                                    codigo_servicio,
                                    usuario_aprobacion,
                                    monto_anterior,
                                    monto_solicitado,
                                    accion,
                                    cabecera_detalle
                                ) VALUES (
                                    systimestamp,
                                    :codigo_socio,
                                    :identificacion,
                                    :agencia_solicitud,
                                    :usuario_solicitud,
                                    :codigo_servicio,
                                    :usuario_aprobacion,
                                    :monto_anterior,
                                    :monto_solicitado,
                                    :accion,
                                    :cabecera_detalle
                                )";

                //--Se guarda la consulta a coopcrea.audi_socios_servicios_contratados
                OracleCommand myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = sql,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":codigo_socio", OracleDbType.Decimal, codigoSocio, ParameterDirection.Input);
                myCMD.Parameters.Add(":identificacion", OracleDbType.NVarchar2, identificacion, ParameterDirection.Input);
                myCMD.Parameters.Add(":agencia_solicitud", OracleDbType.Decimal, agenciaSolicitud, ParameterDirection.Input);
                myCMD.Parameters.Add(":usuario_solicitud", OracleDbType.NVarchar2, usuarioSolicitud, ParameterDirection.Input);
                myCMD.Parameters.Add(":codigo_servicio", OracleDbType.Decimal, codigoServicio, ParameterDirection.Input);
                myCMD.Parameters.Add(":usuario_aprobacion", OracleDbType.NVarchar2, usuarioAprobacion, ParameterDirection.Input);
                myCMD.Parameters.Add(":monto_anterior", OracleDbType.Decimal, String.IsNullOrEmpty(montoAnterior) ? "0" : montoAnterior, ParameterDirection.Input);
                myCMD.Parameters.Add(":monto_solicitado", OracleDbType.Decimal, montoSolicitado, ParameterDirection.Input);
                myCMD.Parameters.Add(":accion", OracleDbType.NVarchar2, accionAux, ParameterDirection.Input);
                myCMD.Parameters.Add(":cabecera_detalle", OracleDbType.NVarchar2, cabeceraDetalle, ParameterDirection.Input);

                saveAudit = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                if (!saveAudit || sError.Trim().Length != 0)
                {
                    sError = "INSERT coopcrea.audi_socios_servicios_contratados: " + sError;
                    saveAudit = false;
                    return saveAudit;
                }

                return saveAudit;
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                saveAudit = false;
                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError;
            }

            return saveAudit;
        }


        public DataSet obtenerTasasPolizas(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CERTIFICADO_DEPOSITO_GEN.P_OBTENER_INFORMACION_TASA_POLIZAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_PARAMETROS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);
            return dt;
        }

        public Boolean actualizacionParametosTasasPolizas(string rangoInicial, 
                                                          string rangoFinal, 
                                                          string tasaInteres, 
                                                          string diasInicio,
                                                          string diasFin,
                                                          string rangoInicialAnterior, 
                                                          string rangoFinalAnterior,
                                                          string tasaInteresAnterior,  
                                                          string diasInicioAnterior,
                                                          string diasFinAnterior, 
                                                          string tipoPersona,
                                                          string usuario,
                                                          out string sPV_Error, 
                                                          out string sError)
        {
            cn.Open();
            OracleTransaction myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            Boolean r = true;
            sError = "";
            sPV_Error = "";

            OracleCommand myCMD = new OracleCommand();
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_CERTIFICADO_DEPOSITO_GEN.P_ACTUALIZACION_TASA_POLIZAS";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_rango_incial", OracleDbType.Decimal)).Value = rangoInicial;
            myCMD.Parameters.Add(new OracleParameter("pn_rango_final", OracleDbType.Decimal)).Value = rangoFinal;
            myCMD.Parameters.Add(new OracleParameter("pn_tasa", OracleDbType.Decimal)).Value = tasaInteres;
            myCMD.Parameters.Add(new OracleParameter("pn_dias_inicio", OracleDbType.Decimal)).Value = diasInicio;
            myCMD.Parameters.Add(new OracleParameter("pn_dias_fin", OracleDbType.Decimal)).Value = diasFin;
            myCMD.Parameters.Add(new OracleParameter("pn_rango_incial_ant", OracleDbType.Decimal)).Value = rangoInicialAnterior;
            myCMD.Parameters.Add(new OracleParameter("pn_rango_final_ant", OracleDbType.Decimal)).Value = rangoFinalAnterior;
            myCMD.Parameters.Add(new OracleParameter("pn_tasa_ant", OracleDbType.Decimal)).Value = tasaInteresAnterior;
            myCMD.Parameters.Add(new OracleParameter("pn_dias_inicio_anterior", OracleDbType.Decimal)).Value = diasInicioAnterior;
            myCMD.Parameters.Add(new OracleParameter("pn_dias_fin_anterior", OracleDbType.Decimal)).Value = diasFinAnterior;
            myCMD.Parameters.Add(new OracleParameter("pn_tipo_persona", OracleDbType.Decimal)).Value = tipoPersona;
            myCMD.Parameters.Add(new OracleParameter("pn_usuario", OracleDbType.Decimal)).Value = usuario;
            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            if (sError.Trim().Length != 0 || sPV_Error.Trim().Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }



        //--Actualizacion de datos y generacion de formulario
        //--14/02/2025
        public DataSet busquedaBanjDatosXVerificar(string tipoBusqueda, string fechaInicial, string fechaFinal, string codigoEstado, string sCanal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ASIGNACION_CUENTAS.P_BUSQ_BANJ_INFO_PORVERIFICAR", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = tipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_estado", OracleDbType.Decimal)).Value = codigoEstado;
            myCMD.Parameters.Add(new OracleParameter("pv_canal", OracleDbType.NVarchar2)).Value = sCanal;

            myCMD.Parameters.Add("C_CUENTAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //--
        //--14/02/2025
        public DataSet busquedaBanjDatosVerificados(string tipoBusqueda, string fechaInicial, string fechaFinal, string sCanal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ASIGNACION_CUENTAS.P_BUSQ_ACTDATOS_VERIFICADOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = tipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pv_canal", OracleDbType.NVarchar2)).Value = sCanal;
            myCMD.Parameters.Add("C_CUENTAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //--18/02/2025
        //--
        public Boolean guardaVerificacionActFormulario(string accion, DataTable dt, out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            Boolean r = true;
            sError = "";
            sPV_Error = "";

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_ASIGNACION_CUENTAS.P_GUARDA_VERIF_ACTDATOS";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2)).Value = accion;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = dt.Rows[i]["CODIGO_SOCIO"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2)).Value = dt.Rows[i]["OBSERVACIONES"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2)).Value = dt.Rows[i]["ESTADO"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_canal", OracleDbType.NVarchar2)).Value = dt.Rows[i]["CANAL"].ToString();

                OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

                if (sError.Trim().Length != 0 || sPV_Error.Trim().Length != 0)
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

        //--
        //--18/02/2025
        public DataSet observacionesVerifiActDatos(string codigoSocio, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ASIGNACION_CUENTAS.P_OBS_ACTDATOS_VERIFICADOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add("C_OBSERVACIONES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        public Boolean insertMetaAgencia(DataTable dt, DateTime fechaUltima, string codigoUsuario, out string sPVError, out string sError)
        {
            Boolean r = true;
            sPVError = "";
            sError = "";
            cn.Open();
            OracleTransaction myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);

            try
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {

                    OracleCommand insertCMD = new OracleCommand();
                    insertCMD.Transaction = myTrans;
                    insertCMD.Connection = cn;

                    // Comando INSERT
                    insertCMD.CommandText = @"
                    insert into coopcrea.sifv_metas_sucursales(CODIGO_EMPRESA, CODIGO_SUCURSAL, CODIGO_META, VALOR_META, FECHA_FIN, ESTADO, USUARIO_MODIFICA, FECHA_CREACION, ID_SECUENCIAL) 
                    values(:codEmp, :codAgen, :codMeta, :valorMeta,:fechaFin, :estado, :usrMod, sysdate, (select count(*)+1 from coopcrea.sifv_metas_sucursales)) ";
                    insertCMD.CommandType = CommandType.Text;
                    insertCMD.Parameters.Add(new OracleParameter("codEmp", OracleDbType.Decimal)).Value = decimal.Parse(dt.Rows[i]["codigo_empresa"].ToString());
                    insertCMD.Parameters.Add(new OracleParameter("codAgen", OracleDbType.Decimal)).Value = decimal.Parse(dt.Rows[i]["codigo_sucursal"].ToString());
                    insertCMD.Parameters.Add(new OracleParameter("codMeta", OracleDbType.Decimal)).Value = decimal.Parse(dt.Rows[i]["codigo_meta"].ToString());
                    insertCMD.Parameters.Add(new OracleParameter("valorMeta", OracleDbType.Decimal)).Value = decimal.Parse(dt.Rows[i]["valor_meta"].ToString());
                    insertCMD.Parameters.Add(new OracleParameter("fechaFin", OracleDbType.Date)).Value = fechaUltima;//new OracleDate(Convert.ToDateTime(Convert.ToDateTime(DateTime.Now).ToString("dd/MM/yyyy HH24:MI:SS")));
                    insertCMD.Parameters.Add(new OracleParameter("estado", OracleDbType.Varchar2, 200)).Value = "ACT";
                    insertCMD.Parameters.Add(new OracleParameter("usrMod", OracleDbType.Decimal)).Value = decimal.Parse(codigoUsuario);

                    // Ejecutar INSERT
                    insertCMD.ExecuteNonQuery();
                }

                // Commit de la transacción si todo va bien
                myTrans.Commit();
                return true;
            }
            catch (Exception ex)
            {
                // Rollback en caso de error
                myTrans.Rollback();
                sError = ex.Message;
                return false;
            }
            finally
            {
                cn.Close();
            }
        }

        public DataSet CargarDatosSql(string sQsl, out string sError)
        {
            OracleCommand myCMD = new OracleCommand(sQsl, cn);
            myCMD.CommandType = CommandType.Text;
            return DevolverDatasetFunciones(myCMD, out sError);
        }

        public Boolean insertAudiMetaAgencia(DataTable dt, DateTime fechaUltima, string codigoUsuario, string observaciones, out string sPVError, out string sError)
        {
            Boolean r = true;
            sPVError = "";
            sError = "";
            cn.Open();
            OracleTransaction myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);

            try
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {

                    OracleCommand insertCMD = new OracleCommand();
                    insertCMD.Transaction = myTrans;
                    insertCMD.Connection = cn;

                    // Comando INSERT
                    insertCMD.CommandText = @"
                    Insert into COOPCREA.SIFV_AUDI_METAS_SUCURSALES (CODIGO_AUDI_MET_SUC,CODIGO_EMPRESA,CODIGO_SUCURSAL,VALOR_META,OBSERVACIONES,CODIGO_SUC_ACT,CODIGO_AGE_ACT,CODIGO_USUARIO,NOMBRE_MAQUINA,FECHA_SISTEMA,ESTADO,CODIGO_META,FECHA_CREACION,FECHA_FIN) 
                    values ((select count(*)+1 from COOPCREA.SIFV_AUDI_METAS_SUCURSALES),:codEmp, :codAgen, :valorMeta, :obser, 0, 1, :codUsr, :nomMaq, sysdate, :estado, :codMeta, sysdate, :fechafin ) ";
                    insertCMD.CommandType = CommandType.Text;
                    insertCMD.Parameters.Add(new OracleParameter("codEmp", OracleDbType.Decimal)).Value = decimal.Parse(dt.Rows[i]["codigo_empresa"].ToString());
                    insertCMD.Parameters.Add(new OracleParameter("codAgen", OracleDbType.Decimal)).Value = decimal.Parse(dt.Rows[i]["codigo_sucursal"].ToString());
                    insertCMD.Parameters.Add(new OracleParameter("valorMeta", OracleDbType.Decimal)).Value = decimal.Parse(dt.Rows[i]["valor_meta"].ToString());
                    insertCMD.Parameters.Add(new OracleParameter("obser", OracleDbType.Varchar2, 200)).Value = observaciones.ToUpper();
                    insertCMD.Parameters.Add(new OracleParameter("codUsr", OracleDbType.Decimal)).Value = decimal.Parse(codigoUsuario);
                    insertCMD.Parameters.Add(new OracleParameter("nomMaq", OracleDbType.Varchar2, 200)).Value = "USUARIOWEB-" + codigoUsuario;
                    insertCMD.Parameters.Add(new OracleParameter("estado", OracleDbType.Varchar2, 200)).Value = "A";
                    insertCMD.Parameters.Add(new OracleParameter("codMeta", OracleDbType.Decimal)).Value = decimal.Parse(dt.Rows[i]["codigo_meta"].ToString());
                    insertCMD.Parameters.Add(new OracleParameter("fechafin", OracleDbType.Date)).Value = fechaUltima;

                    // Ejecutar INSERT
                    insertCMD.ExecuteNonQuery();
                }

                // Commit de la transacción si todo va bien
                myTrans.Commit();
                return true;
            }
            catch (Exception ex)
            {
                // Rollback en caso de error
                myTrans.Rollback();
                sError = ex.Message;
                return false;
            }
            finally
            {
                cn.Close();
            }
        }
    }
}
