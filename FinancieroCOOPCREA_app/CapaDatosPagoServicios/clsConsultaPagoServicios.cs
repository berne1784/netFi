using CapaDatosObjetos;
using CapaDeDatos;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatosPagoServicios
{
    public class clsConsultaPagoServicios : clsConectar
    {
        public clsConsultaPagoServicios(objGeneral obj)
            : base(obj)
        { }

        public DataSet CargarDatosSql(string sQsl, out string sError)
        {
            OracleCommand myCMD = new OracleCommand(sQsl, cn);
            myCMD.CommandType = CommandType.Text;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet DatosConsulta(string sNumeroIdentificacion, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_SERVICIOS.P_DATOS_CONSULTA_SOCIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_mcli_numero_id", OracleDbType.NVarchar2)).Value = sNumeroIdentificacion;

            myCMD.Parameters.Add("c_sdtdatos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public DataSet DatosIVA(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_SERVICIOS.P_DATOS_IVA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }
        public DataSet Cuentas(string sCanal, string sCodigoIP, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_SERVICIOS.P_INFO_CUENTAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_canal", OracleDbType.Decimal)).Value = sCanal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_ip", OracleDbType.Decimal)).Value = sCodigoIP;

            myCMD.Parameters.Add("C_DATOS_CUENTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public DataSet Contable(string sCodigoIP, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_SERVICIOS.P_INFO_CONTA_VEN", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_ip", OracleDbType.Decimal)).Value = sCodigoIP;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public DataSet ContabilidadWeb(string sCodigoIP, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_SERVICIOS.P_INFO_CONTA_WEB", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_ip", OracleDbType.Decimal)).Value = sCodigoIP;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public DataSet LisTransacciones(string sCodigoEmpresa, string sCodigoUsuario, string sCodigoIP, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_SERVICIOS.P_CONSULTA_PAGOS_REGISTRADOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_ip", OracleDbType.Decimal)).Value = sCodigoIP;

            myCMD.Parameters.Add("C_TRANSACCIONES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_TOTAL", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public DataSet DatosImpresion(string sSecuenciaPago, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_SERVICIOS.P_CONSULTA_PAGOS_IMPRESION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_secuencia_pago", OracleDbType.NVarchar2)).Value = sSecuenciaPago;

            myCMD.Parameters.Add("C_CABECERA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DETALLE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public DataSet Secuencia(string sEntidad, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_SERVICIOS.P_SECUENCIA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_entidad", OracleDbType.NVarchar2)).Value = sEntidad;

            myCMD.Parameters.Add("C_SECUENCIA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public DataSet Entidades(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_SERVICIOS.P_INFO_ENTIDADES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_DATOS_ENT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public DataSet ListaUsuarios(string sCodigoAgencia, string sCodigioSucursal, string sCodigoEmpresa, string sCodigoRol, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_SERVICIOS.P_USUARIOS_AGENCIA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigioSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_rol", OracleDbType.NVarchar2)).Value = sCodigoRol;

            myCMD.Parameters.Add("C_USUARIOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //public DataSet _listaTransacciones(string sCodigoRol, string sCodigoUsuario, string sCodigoEmpresa, string sCodigoSucursal, string sTipoBusqueda, out string sPVError, out string sError)
        //{
        //    OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_SERVICIOS.P_LISTA_TRANSA_USUARIOS", cn);
        //    myCMD.CommandType = CommandType.StoredProcedure;

        //    myCMD.Parameters.Add(new OracleParameter("pv_codigo_rol", OracleDbType.NVarchar2)).Value = sCodigoRol;
        //    myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
        //    myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
        //    myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
        //    myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = sTipoBusqueda;

        //    myCMD.Parameters.Add("C_TRANSACCIONES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

        //    OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
        //    paramterError.Direction = ParameterDirection.Output;

        //    DataSet dt = DevolverDataSet(myCMD, out sError);

        //    sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

        //    return dt;
        //}
        public DataSet listaTransacciones(string sCodigoRol, string sCodigoUsuario, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoEntidad, string sTipoBusqueda, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_SERVICIOS.P_LISTA_TRANSA_USUARIOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_codigo_rol", OracleDbType.NVarchar2)).Value = sCodigoRol;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_entidad", OracleDbType.Decimal)).Value = sCodigoEntidad;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = sTipoBusqueda;

            myCMD.Parameters.Add("C_TRANSACCIONES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public DataSet getSecuencialTransaRecaudacion(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_SERVICIOS.P_SEQ_PAGO_TRANSA_RECAUDACION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_SECUENCIA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }
        public DataSet ProductosEntidad(string sEntidad, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_SERVICIOS.P_LISTA_PRODUCTOS_ENTIDAD", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_entidad", OracleDbType.Decimal)).Value = sEntidad;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("c_datos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
            return dt;
        }
        public DataSet CodigosMediator(string sEntidad, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_SERVICIOS.P_LISTAS_CODIGOS_MEDIATOR", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_entidad", OracleDbType.Decimal)).Value = sEntidad;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("c_datos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
            return dt;
        }
        public DataSet CargarTipoBusqueda(out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_SERVICIOS.P_TIPO_BUSQUEDA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }
        public DataSet tramaCisnergia(string sCodigoIP, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_SERVICIOS.P_INFO_CISNERGIA_OFICINA_CAJA_EXTERNA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_ip", OracleDbType.Decimal)).Value = sCodigoIP;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }
        public DataSet obtenerFecha(string codigo, string fechaReal, out string sfechaSistema, out string sError, out string sPVError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_SERVICIOS.P_CAMBIO_FECHA_PAGO_CONTABLE", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_ip", OracleDbType.NVarchar2, 10)).Value = codigo;
            myCMD.Parameters.Add(new OracleParameter("pn_fecha", OracleDbType.NVarchar2, 10)).Value = fechaReal;

            OracleParameter sFechaSistema = myCMD.Parameters.Add("pv_fechaSistema", OracleDbType.NVarchar2, 200);
            sFechaSistema.Direction = ParameterDirection.Output;

            OracleParameter parameter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            parameter2.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sfechaSistema = sFechaSistema.Value.ToString().ToUpper().Equals("NULL") ? "" : sFechaSistema.Value.ToString();
            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            return dt;
        }
        public DataSet rubrosAnulacion(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_SERVICIOS.P_INFO_ENTIDADES_NORMATIVA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_DATOS_NOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public DataSet DatosRegistroCivil(string cedulaSocio, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_SERVICIOS.P_CARGAR_DATOS_SOLI", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_NUMERO_CEDULA", OracleDbType.NVarchar2, 10)).Value = cedulaSocio;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public DataSet InfoEntidad(string sEntidad, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_SERVICIOS.P_INFO_ENTIDADES_ID", cn);

            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_entidad", OracleDbType.NVarchar2)).Value = sEntidad;

            myCMD.Parameters.Add("C_DATOS_ENT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public DataSet CargarCategoriaEmpresas(string grupo, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_PAGO_AGIL.P_CONSULTA_SERVICIOS_PAGOS_UNIFICADO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_grupo", OracleDbType.Decimal)).Value = grupo;
            myCMD.Parameters.Add(new OracleParameter("c_datos", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;

            OracleParameter parameter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameter2.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            return ds;
        }

        public DataSet p_cargarServicioEmpresa(string grupo, string id_servicio, string tipo_servicio, string codigoRef2, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("mdt_pagoservicios.PK_MDT_PAGO_AGIL.P_OBTENER_SERVICIOS_EMPRESA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            //myCMD.Parameters.Add(new OracleParameter("pv_codigo_producto", OracleDbType.NVarchar2, 100)).Value = sCodigoProducto;

            myCMD.Parameters.Add(new OracleParameter("pv_grupo", OracleDbType.NVarchar2, 100)).Value = grupo;
            myCMD.Parameters.Add(new OracleParameter("pv_servicio_empresa", OracleDbType.NVarchar2, 100)).Value = id_servicio;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_pago", OracleDbType.NVarchar2, 100)).Value = tipo_servicio;
            myCMD.Parameters.Add(new OracleParameter("pv_codige_ref2", OracleDbType.NVarchar2, 100)).Value = codigoRef2;

            myCMD.Parameters.Add(new OracleParameter("c_datos", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;

            OracleParameter parameter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameter2.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            return ds;
        }

        //IMPRESIONES DE COMPROBANTES PAGA PAGO AGIL
        public DataSet P_CONSULTA_PAGOS_IMPRESION_ING_EFECTIVO(string sSecuenciaPago, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_PAGO_AGIL.P_CONSULTA_PAGOS_IMPRESION_ING_EFECTIVO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_secuencia_pago", OracleDbType.NVarchar2)).Value = sSecuenciaPago;

            myCMD.Parameters.Add("C_CABECERA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DETALLE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }
        public DataSet CargarUsuarioAgencia(string codigoSucursal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_PAGO_AGIL.P_USUARIO_ROL_CAJERO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_codigo_sucursal", OracleDbType.NVarchar2)).Value = codigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("C_USUARIO", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return ds;
        }

        public DataSet CargarRegistrosPagados(string usuario, string referencia, string busqueda, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_PAGO_AGIL.P_OBTIENE_PAGOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_usuario", OracleDbType.NVarchar2)).Value = usuario;
            myCMD.Parameters.Add(new OracleParameter("pv_referencia", OracleDbType.NVarchar2)).Value = referencia;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = busqueda;

            myCMD.Parameters.Add(new OracleParameter("C_DATOS", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return ds;
        }

        public DataSet CargarTipoBusqueda(string codigoSucursal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("MDT_PAGOSERVICIOS.PK_MDT_PAGO_AGIL.P_TIPO_BUSQUEDA_ENTIDAD", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_entidad", OracleDbType.NVarchar2)).Value = codigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("C_DATOS", OracleDbType.RefCursor)).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return ds;
        }
    }
}
