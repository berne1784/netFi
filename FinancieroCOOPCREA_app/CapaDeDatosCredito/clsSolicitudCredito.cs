using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosScoringCrediticio.Models;
using CapaDeDatosScoringCrediticio;
using System.Diagnostics;
using System.Security.Policy;

namespace CapaDeDatosCredito
{
    public class clsSolicitudCredito : clsConectar
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        private readonly objGeneral credDB;

        public clsSolicitudCredito(objGeneral obj) : base(obj)
        {
            this.credDB = obj;
        }
        public DataSet CargaP_MONEDA(string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_MONEDA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("C_MONEDA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }
        public DataSet CargaP_TIPO_PERSONA(string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_TIPO_PERSONA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("C_TIPO_PERSONA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }
        public DataSet CargaP_PRODUCTOS(string sCodigoMoneda, string sCodigoTipoCliente, string sCodigoEmpresa, string sTipoCredito,
                                        string sEstadoProductos, string sSingTipoPersona, string sEstadoCredito, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_PRODUCTOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_cliente", OracleDbType.Decimal)).Value = sCodigoTipoCliente;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pv_TipoCredito", OracleDbType.NVarchar2, 200)).Value = sTipoCredito;
            myCMD.Parameters.Add(new OracleParameter("PV_ESTADO_PROD", OracleDbType.NVarchar2, 200)).Value = sEstadoProductos;
            myCMD.Parameters.Add(new OracleParameter("pn_sing_tipopersona", OracleDbType.Decimal)).Value = sSingTipoPersona;
            myCMD.Parameters.Add(new OracleParameter("pv_estado_credito", OracleDbType.NVarchar2)).Value = sEstadoCredito;

            myCMD.Parameters.Add("C_PRODUCTOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }
        public DataSet CargaP_OBTIENE_SOCIO(string sCodigoEmpresa, string sFiltro, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_OBTIENE_SOCIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pv_Filtro", OracleDbType.NVarchar2)).Value = sFiltro;
            myCMD.Parameters.Add("C_OBTIENE_SOCIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }
        public DataSet CargaP_VALIDA_SOCIO(string sCodigoEmpresa, string sCodigoSocio, string sCodigoSucursal, string sCodigoUsuario,
                                            out string sTotalCredito, out string sMensajeria, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_VALIDA_SOCIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pn_TotalCreditosSocio", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Mensajeria", OracleDbType.NVarchar2, 2000);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CUENTAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_DATOS_SOCIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter5 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 2000);
            paramter5.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sTotalCredito = Convert.ToString(paramter1.Value);

            sMensajeria = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            sPVError = Convert.ToString(paramter5.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter5.Value);

            return dt;
        }

        public DataSet CargaP_CALCULA_SALDO_PROMEDIO(string sFechaInicial, string sFechaFinal, string sCodigoMoneda, string sCodigoProducto, string sCodigoCuenta,
                                                       out string sSaldoPromedio, out string sDias, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_CALCULA_SALDO_PROMEDIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pd_Fecha_Inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_Fecha_Final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_Numero_Cuenta", OracleDbType.Decimal)).Value = sCodigoCuenta;
            OracleParameter paramter1 = myCMD.Parameters.Add("Pn_Saldo_Promedio", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = myCMD.Parameters.Add("Pn_DiasCalculo", OracleDbType.Decimal);
            paramter2.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            sSaldoPromedio = Convert.ToString(paramter1.Value);
            sDias = Convert.ToString(paramter2.Value);
            return dt;
        }
        public DataSet CargaP_DESTINO_FINANCIERO(string sCodigoGrupo, string sTipoCredito, string sCodigoProducto, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_DESTINO_FINANCIERO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_GRUPO", OracleDbType.Decimal)).Value = sCodigoGrupo;
            myCMD.Parameters.Add(new OracleParameter("Pv_TipoCredito", OracleDbType.NVarchar2, 200)).Value = sTipoCredito;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add("C_DESTINO_FINANCIERO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargaP_SECTOR_ECONOMICO(string sCodigoEmpresa, string sCodigoGrupo, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_SECTOR_ECONOMICO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_grupo", OracleDbType.Decimal)).Value = sCodigoGrupo;

            myCMD.Parameters.Add("C_SECTOR_ECONOMICO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }
        public DataSet CargaP_SECTOR_ACTIVIDAD(string sCodigoProd, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_SECTOR_ACTIVIDAD", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProd;
            myCMD.Parameters.Add("C_SECTOR_ACTIVIDAD", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }
        public DataSet CargaP_SUBSECTOR_ACTIVIDAD(string sCodigoSector, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_SUBSECTOR_ACTIVIDAD", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pv_Codigo_Sector", OracleDbType.NVarchar2)).Value = sCodigoSector;
            myCMD.Parameters.Add("C_SUBSECTOR_ACTIVIDAD", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }
        public DataSet CargaP_INDUSTRIA_NIVEL_ACTIVIDAD(string Pv_Codigo_SubSector, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_INDUSTRIA_NIVEL_ACTIVIDAD", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pv_Codigo_SubSector", OracleDbType.NVarchar2)).Value = Pv_Codigo_SubSector;
            myCMD.Parameters.Add("C_INDUSTRIA_NIVEL_ACTIVIDAD1", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }
        public DataSet CargaP_INDUSTRIA_NIVEL_ACTIVIDAD2(string sCodigoIndustria1, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_INDUSTRIA_NIVEL_ACTIVIDAD2", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pv_Codigo_Industria1", OracleDbType.NVarchar2)).Value = sCodigoIndustria1;
            myCMD.Parameters.Add("C_INDUSTRIA_NIVEL_ACTIVIDAD2", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }
        public DataSet CargaP_CLASIFICACION_CREDITO(string sCodigoIndustria2, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_CLASIFICACION_CREDITO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pv_Codigo_Industria2", OracleDbType.NVarchar2)).Value = sCodigoIndustria2;
            myCMD.Parameters.Add("C_CLASIFICACION_CREDITO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }
        public DataSet CargaP_ORIGEN_RECURSOS(string sCodigoProducto, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_ORIGEN_RECURSOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoProducto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add("C_ORIGEN_RECURSOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargaP_TIPO_CARTERA(string sCodigoGrupo, string sCantSolicitada, string sTipoCred, string sCodigoProducto, string sValorVentas, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_TIPO_CARTERA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Grupo", OracleDbType.Decimal)).Value = sCodigoGrupo;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cantidad_Solicitada", OracleDbType.Decimal)).Value = sCantSolicitada;
            myCMD.Parameters.Add(new OracleParameter("Pv_TipoCredito", OracleDbType.NVarchar2, 200)).Value = sTipoCred;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoProducto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_valorVentas", OracleDbType.Decimal)).Value = sValorVentas;

            myCMD.Parameters.Add("C_TIPO_CARTERA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }
        public DataSet CargaP_PERIODICIDAD(string sCodigoEmpresa, string sCodigoProducto, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_PERIODICIDAD", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoProducto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add("C_PERIODICIDAD", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargaP_CONFIGURACION_PRODUCTO_CRED(string sNumeroCredito, string sCodigoEmpresa, string sCodigoMoneda, string sCodigoProducto, string sCodigoSocio,
                                                string sCantSolicitada, string sPlazoCredito, string sEstadoCred, out string sTasaInteres, out string sMora,
                                                out string sPVError, out string sError)
        {
            Decimal sDecimal;
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_CONFIGURACION_PRODUCTO_CRED", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_credito", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sNumeroCredito, out sDecimal) ? sDecimal : 0); ;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_cantidad_Solicita", OracleDbType.Decimal)).Value = sCantSolicitada;
            myCMD.Parameters.Add(new OracleParameter("Pn_Plazo_credito", OracleDbType.Decimal)).Value = sPlazoCredito;
            myCMD.Parameters.Add(new OracleParameter("Pv_Estado_Cred", OracleDbType.NVarchar2)).Value = sEstadoCred;
            OracleParameter paramter1 = myCMD.Parameters.Add("Pn_Tasa_Interes", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = myCMD.Parameters.Add("Pn_Mora", OracleDbType.Decimal);
            paramter2.Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_IMPCRED", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 2000);
            paramter3.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            sTasaInteres = Convert.ToString(paramter1.Value);
            sMora = Convert.ToString(paramter2.Value);
            sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();
            return dt;
        }

        public DataSet CargaP_TABLAS(string sCodigoEmpresa, string sCodigoScursal, string sCodigoAgencia, string sCodigoMoneda, string sCodigoUsuario,
                                        string sTasaInteres, string sNumCuotas, string sDiasPlazo, string sMesesPlazo, string sCantSolicitada, string sCodigoProducto,
                                        string sMismoDia, string sNumDias, string sPerGracia, string sTipoTablaAmortizada, string sTotalRubros,
                                        string sTotalRubrossV, string sFecha, string sCargaTablas, string sCodigoSocio, string sTipoOperacion, string sNumCredNovado, string sAportePatrimonial,
                                        string interesVencido, string cuotasDistribuirVencido, string interesDiferido, string cuotasDistribuirDiferido,
                                        out string sPerGraciaDev, out string sPVError, out string sError)
        {
            sPVError = "";
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_TABLAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = sCodigoScursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tasa_Interes", OracleDbType.Decimal)).Value = sTasaInteres;
            myCMD.Parameters.Add(new OracleParameter("Pn_Num_Cuotas", OracleDbType.Decimal)).Value = sNumCuotas;
            myCMD.Parameters.Add(new OracleParameter("Pn_Dias_Plazo", OracleDbType.Decimal)).Value = sDiasPlazo;
            myCMD.Parameters.Add(new OracleParameter("Pn_Plazo_Meses", OracleDbType.Decimal)).Value = sMesesPlazo;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cantidad_Sol", OracleDbType.Decimal)).Value = sCantSolicitada;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pv_MismoDia", OracleDbType.NVarchar2)).Value = sMismoDia;
            myCMD.Parameters.Add(new OracleParameter("Pn_NumDias", OracleDbType.Decimal)).Value = sNumDias;
            myCMD.Parameters.Add(new OracleParameter("Pn_Per_Gracia", OracleDbType.Decimal)).Value = sPerGracia;
            OracleParameter paramter1 = myCMD.Parameters.Add("Pn_Per_Gracia1", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.Output;
            myCMD.Parameters.Add(new OracleParameter("Pv_Tipo_Tabla_Amortiza", OracleDbType.NVarchar2)).Value = sTipoTablaAmortizada;
            myCMD.Parameters.Add(new OracleParameter("Pn_Total_Rubros", OracleDbType.Decimal)).Value = sTotalRubros;
            myCMD.Parameters.Add(new OracleParameter("Pn_TotalRub_SV", OracleDbType.Decimal)).Value = sTotalRubrossV;
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecha).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pv_tipo_operacion", OracleDbType.NVarchar2)).Value = sTipoOperacion;
            myCMD.Parameters.Add(new OracleParameter("Pn_num_cred_novado", OracleDbType.Decimal)).Value = sNumCredNovado;
            myCMD.Parameters.Add(new OracleParameter("Pn_porc_aporte_patri", OracleDbType.Decimal)).Value = sAportePatrimonial;

            myCMD.Parameters.Add(new OracleParameter("Pn_valor_distribuye", OracleDbType.Decimal)).Value = interesVencido;
            myCMD.Parameters.Add(new OracleParameter("Pn_num_cuotas_distrib", OracleDbType.Decimal)).Value = cuotasDistribuirVencido;
            myCMD.Parameters.Add(new OracleParameter("Pn_valor_distribuye_dif", OracleDbType.Decimal)).Value = interesDiferido;
            myCMD.Parameters.Add(new OracleParameter("Pn_num_cuotas_distrib_dif", OracleDbType.Decimal)).Value = cuotasDistribuirDiferido;

            myCMD.Parameters.Add("C_RUBROS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_TABLA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 2000);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add(new OracleParameter("carga_tablas", OracleDbType.Decimal)).Value = sCargaTablas;

            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPerGraciaDev = Convert.ToString(paramter1.Value);
            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
            return dt;
        }
        public DataSet CargaP_PRODUCTOS_CAPTA(string sCodigoMoneda, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_PRODUCTOS_CAPTA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("C_PRODUCTOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }
        public DataSet CargaP_CUENTAS_SOCIO(string sCodigoProductoCapta, string sCodigoSocio, string sCodigoMoneda, string sCodigoTipoCliente, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_CUENTAS_SOCIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_producto_capta", OracleDbType.Decimal)).Value = sCodigoProductoCapta;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_cliente", OracleDbType.Decimal)).Value = sCodigoTipoCliente;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("C_CUENTAS_SOCIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }
        public DataSet CargaP_NEGOCIO(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_NEGOCIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("C_ACTIVIDAD_NEGOCIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_TIPO_NEGOCIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        /*GRABAR SOLICITUD*/
        /*************************************************************************************************************************************************************
         * *********************************************CODIGO MIDIFICADO*********************************************************************************************
         * ***********************************************************************************************************************************************************/
        public Boolean GrabarP_GRABAR_SOLICITUD(string sEstadoCred, string sNumDias, string sPeriocidad, string sCodigoSocio, string sCodigoEmpresa, string sCodigoSucursal,
                                       string sCodigoAgencia, string sCodigoMoneda, string sCodigoUsuario, string sNumCredito, string sTipoTable, string sCodigoGrupo,
                                       string sCantidadSolicitada, string sActividadFinaciera, string sCodigoProducto, string sFuenteRecursos, string sDebitoAuto,
                                       string sTotInv, string sBaseCre, string sNumCuo, string sTasa, string sMora, string sPerGra, string sMismoDia, string sOficre,
                                       string sObseEstInfTec, string sObsInfTec, string sPigPer, string sInteresFijo, string sPorcPig, string sCodigoDestinoFinanciero,
                                       string sCodigoSector, string sCodigoSubsector, string sDesemParc, string sMonReal, string sObsDescre, string sCodigoIndNivel1,
                                       string sReestructurado, string sCodigoIndNivel2, string sCodigoClasificaCredito, string sCodigoSectorEconomica, string sCodigoSubSegmento, DataSet dt,
                                        out string sNumCreditoDev, out string sPnTea, out string sPnTir,

                                     string sCodigoUsuarioOfi, string sCodigoUSuario, string sObservacion, string sObsEstCred, string sEstCred,
                                     string sCalificaA, string sCalificaB, string sCalificaC, string sCalificaD, string sCalificaE,
                                     string sCodigoScore, string sCodDesGeografico, string sNivEstudios, string sNumCredAnt, string sCausalVinculacion,

                                     string sCaliRiegoTitular, string sCaliRiegoConyuge, string sCompromisoCentRiesgo, string sCaliRiesgoGarante,
                                     string sCaliRiesgoGaraCony, string sCompromisoCentRiesgoGara, string sCodigoTerminal, string codigoException,
                                     string sPlazoMeses, string sRiesgoAmbientalTerrotorial, string sLatitud, string sLongitud, out string sCatFinalRiesgo,
                                      string valorInteresVencido, string cuotasInteresVencido, string valorInteresDiferido, string cuotasInteresDiferido,
                                     out string sPVError, out string sError, string identificacionTitular, string tipoPersona)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_GRABAR_SOLICITUD";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PV_ESTADO_CRED", OracleDbType.NVarchar2)).Value = sEstadoCred;
            myCMD.Parameters.Add(new OracleParameter("PN_NUMDIAS", OracleDbType.Decimal)).Value = sNumDias;
            myCMD.Parameters.Add(new OracleParameter("PV_PERIODICIDAD", OracleDbType.NVarchar2)).Value = sPeriocidad;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_AGENCIA", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_MONEDA", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
            OracleParameter paramter1 = myCMD.Parameters.Add("PN_NUMERO_CREDITO", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.InputOutput;
            paramter1.Value = sNumCredito;
            myCMD.Parameters.Add(new OracleParameter("PV_TIPO_TABLA", OracleDbType.NVarchar2)).Value = sTipoTable;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_GRUPO", OracleDbType.Decimal)).Value = sCodigoGrupo;
            myCMD.Parameters.Add(new OracleParameter("PN_CANTIDAD_SOLICITA", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCantidadSolicitada, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("PN_ACT_FINANCIERA", OracleDbType.Decimal)).Value = sActividadFinaciera;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PRODUCTO", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("PV_FUENTE_RECURSOS", OracleDbType.NVarchar2)).Value = sFuenteRecursos;
            myCMD.Parameters.Add(new OracleParameter("PV_DEBITO_AUTO", OracleDbType.NVarchar2)).Value = sDebitoAuto;
            myCMD.Parameters.Add(new OracleParameter("PN_TOTINV", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sTotInv, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("PN_BASECRE", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sBaseCre, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("PN_NUMCUO", OracleDbType.Decimal)).Value = sNumCuo;
            myCMD.Parameters.Add(new OracleParameter("PN_TASA", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sTasa, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("PN_MORA", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sMora, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("PN_PERGRA", OracleDbType.Decimal)).Value = sPerGra;
            myCMD.Parameters.Add(new OracleParameter("PV_MISMODIA", OracleDbType.NVarchar2)).Value = sMismoDia;
            myCMD.Parameters.Add(new OracleParameter("PN_OFICRE", OracleDbType.Decimal)).Value = sOficre;
            myCMD.Parameters.Add(new OracleParameter("PV_OBS_EST_INFTEC", OracleDbType.NVarchar2)).Value = sObseEstInfTec;
            myCMD.Parameters.Add(new OracleParameter("PV_OBS_INFTEC", OracleDbType.NVarchar2)).Value = sObsInfTec;
            myCMD.Parameters.Add(new OracleParameter("PV_PIGPER", OracleDbType.NVarchar2)).Value = sPigPer;
            myCMD.Parameters.Add(new OracleParameter("PV_INTERES_FIJO", OracleDbType.NVarchar2)).Value = sInteresFijo;
            myCMD.Parameters.Add(new OracleParameter("PN_PORC_PIG", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sPorcPig, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_DESTINO_FINANCIERO", OracleDbType.NVarchar2)).Value = sCodigoDestinoFinanciero;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_SECTOR", OracleDbType.NVarchar2)).Value = sCodigoSector;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_SUBSECTOR", OracleDbType.NVarchar2)).Value = sCodigoSubsector;
            myCMD.Parameters.Add(new OracleParameter("PV_DESEM_PARC", OracleDbType.NVarchar2)).Value = sDesemParc;
            myCMD.Parameters.Add(new OracleParameter("PN_MONREAL", OracleDbType.Decimal)).Value = sMonReal;
            myCMD.Parameters.Add(new OracleParameter("PV_OBS_DESCRE", OracleDbType.NVarchar2)).Value = sObsDescre;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_INDUSTRIA_NIVEL1", OracleDbType.NVarchar2)).Value = sCodigoIndNivel1;
            myCMD.Parameters.Add(new OracleParameter("PV_REESTRUCTURADO", OracleDbType.NVarchar2)).Value = sReestructurado;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_INDUSTRIA_NIVEL2", OracleDbType.NVarchar2)).Value = sCodigoIndNivel2;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_CLASIFICA_CREDITO", OracleDbType.NVarchar2)).Value = sCodigoClasificaCredito;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_SECTOR_ECONOMICO", OracleDbType.NVarchar2)).Value = sCodigoSectorEconomica;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUBGRUPO", OracleDbType.Decimal)).Value = sCodigoSubSegmento;

            myCMD.Parameters.Add(new OracleParameter("PV_DESTINO_GEOGRAFICO", OracleDbType.NVarchar2)).Value = sCodDesGeografico;
            myCMD.Parameters.Add(new OracleParameter("PN_NIV_ESTUD_ESPERADO", OracleDbType.Decimal)).Value = sNivEstudios;
            myCMD.Parameters.Add(new OracleParameter("PV_NUM_CRED_ANT", OracleDbType.NVarchar2, 200)).Value = sNumCredAnt;
            myCMD.Parameters.Add(new OracleParameter("PV_CAUSAL_VINCULACION", OracleDbType.NVarchar2, 200)).Value = sCausalVinculacion;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_MAQUINA", OracleDbType.NVarchar2, 200)).Value = sCodigoTerminal;

            myCMD.Parameters.Add(new OracleParameter("PN_PLAZOS_MESES", OracleDbType.Decimal)).Value = sPlazoMeses;
            myCMD.Parameters.Add(new OracleParameter("LV_RIESGO_AMB_TERRITORIAL", OracleDbType.NVarchar2, 200)).Value = sRiesgoAmbientalTerrotorial;
            myCMD.Parameters.Add(new OracleParameter("LV_LATITUD", OracleDbType.NVarchar2, 200)).Value = sLatitud;
            myCMD.Parameters.Add(new OracleParameter("LV_LONGITUD", OracleDbType.NVarchar2, 200)).Value = sLongitud;

            OracleParameter paramter2 = myCMD.Parameters.Add("PN_TEA", OracleDbType.Decimal);
            paramter2.Direction = ParameterDirection.Output;
            OracleParameter paramter3 = myCMD.Parameters.Add("PN_TIR", OracleDbType.Decimal);
            paramter3.Direction = ParameterDirection.Output;
            OracleParameter paramter5 = myCMD.Parameters.Add("PV_CAT_FINAL_RIESGO_AMB", OracleDbType.NVarchar2, 200);
            paramter5.Direction = ParameterDirection.Output;
            OracleParameter paramter4 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter4.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sNumCreditoDev = Convert.ToString(paramter1.Value);
            sPnTea = Convert.ToString(paramter2.Value);
            sPnTir = Convert.ToString(paramter3.Value);
            sCatFinalRiesgo = Convert.ToString(paramter5.Value);
            sPVError = Convert.ToString(paramter4.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter4.Value);
            if (r && sPVError.Trim().Length == 0)
            {

                #region consulta Scoring Creditcio del Socio Titular (Aplica solo cuando se realiza por primera vez registro de Solicitud). Solo para Personas Naturales
                //Se agrega validación, donde se omite la consulta del Scoring para el producto de Creditos Back to Back: 22/10/2024
                //Se inhabilita consulta al Scoring Interno: 13/01/2025
                /*if ("N".Equals(tipoPersona) && sEstadoCred.Trim().Equals("P") && sNumCredito.Trim().Equals("NEW") && int.Parse(sCodigoProducto) != 33)
                {
                    log.Info($"DEBUG>>> SOCIO TITULAR: {sCodigoSocio} >>>NUMERO_IDENTIFICACION: {identificacionTitular} >>>CODIGO_OFICIAL: {sCodigoUsuario}\n");

                    if (credDB == null)
                    {
                        sError = "Error al obtener credenciales de base de datos para realizar analisis de Scoring Crediticio.";
                        r = false;
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }

                    ScoringCrediticioSocio getScoring = new ScoringCrediticioSocio();
                    ResultadoScoringCrediticio result = getScoring.ObtenerScoring(sCodigoSocio, identificacionTitular, sCodigoTerminal, credDB, sNumCreditoDev, "TIT", sCodigoUsuario, sCodigoSocio, sCodigoProducto);

                    if (result.codError == 0)
                    {
                        log.Info($"DEBUG>>> RESULTADO SCORING TITULAR >>>CODIGO: {result.codError} >>>MENSAJE:{result.error}\n");
                    }
                    else
                    {
                        log.Info($"DEBUG>>> RESULTADO SCORING TITULAR >>>CODIGO: {result.codError} >>>ERROR:{result.error}\n");
                        r = false;
                        sError = result.error;
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }
                else
                {
                    log.Info($"DEBUG>>> SOCIO TITULAR: {sCodigoSocio} >>>NUMERO_IDENTIFICACION: {identificacionTitular} >>>TIPO_PERSONA: {tipoPersona} >>>PRODUCTO: {sCodigoProducto}. NO CONSULTA SCORING CREDITICIO");
                }*/
                #endregion

                for (int i = 0; i < dt.Tables["CuentasCredito"].Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_GRABA_CUENTAS_CRED";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumCreditoDev;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = dt.Tables["CuentasCredito"].Rows[i]["Pn_Codigo_Producto"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_CuenNumeroCuenta", OracleDbType.Decimal)).Value = dt.Tables["CuentasCredito"].Rows[i]["Pn_CuenNumeroCuenta"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_SaldoTot", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Tables["CuentasCredito"].Rows[i]["Pn_SaldoTot"].ToString(), out sDecimal) ? sDecimal : 0);
                    myCMD.Parameters.Add(new OracleParameter("Pn_SaldoDisp", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Tables["CuentasCredito"].Rows[i]["Pn_SaldoDisp"].ToString(), out sDecimal) ? sDecimal : 0);

                    myCMD.Parameters.Add(new OracleParameter("Pn_SaldoPro", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Tables["CuentasCredito"].Rows[i]["Pn_SaldoPro"].ToString(), out sDecimal) ? sDecimal : 0);//CODIGO AGREGADO
                    //////myCMD.Parameters.Add(new OracleParameter("Pn_Calcula", OracleDbType.Decimal)).Value = dt.Tables["CuentasCredito"].Rows[i]["Pn_Calcula"].ToString();//CODIGO AGREGADO

                    myCMD.Parameters.Add(new OracleParameter("Pn_Orden", OracleDbType.Decimal)).Value = dt.Tables["CuentasCredito"].Rows[i]["Pn_Orden"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_ValorPign", OracleDbType.Decimal)).Value = dt.Tables["CuentasCredito"].Rows[i]["Pn_ValorPign"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Acredita", OracleDbType.NVarchar2, 200)).Value = dt.Tables["CuentasCredito"].Rows[i]["Pv_Acredita"].ToString();
                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    if (!r)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                for (int i = 0; i < dt.Tables["ImpuestosCredito"].Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_GRABA_IMPUESTOS_CRED";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Tipo_Impuesto", OracleDbType.NVarchar2, 200)).Value = dt.Tables["ImpuestosCredito"].Rows[i]["Pv_Tipo_Impuesto"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_ValorPorc", OracleDbType.NVarchar2, 200)).Value = dt.Tables["ImpuestosCredito"].Rows[i]["Pv_ValorPorc"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Valor", OracleDbType.Decimal)).Value = dt.Tables["ImpuestosCredito"].Rows[i]["Pn_Valor"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_ValorTotal", OracleDbType.Decimal)).Value = dt.Tables["ImpuestosCredito"].Rows[i]["Pn_ValorTotal"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumCreditoDev;
                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    if (!r)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                for (int i = 0; i < dt.Tables["RubrosCredito"].Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_GRABA_RUBROS_CRED";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_CodigoOtRubAd", OracleDbType.Decimal)).Value = dt.Tables["RubrosCredito"].Rows[i]["Pn_CodigoOtRubAd"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_ValorPorc", OracleDbType.NVarchar2, 200)).Value = dt.Tables["RubrosCredito"].Rows[i]["Pv_ValorPorc"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_ValorCodigoOtRub", OracleDbType.Decimal)).Value = dt.Tables["RubrosCredito"].Rows[i]["Pn_ValorCodigoOtRub"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_ValorRubroFlat", OracleDbType.Decimal)).Value = dt.Tables["RubrosCredito"].Rows[i]["Pn_ValorRubroFlat"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_ValorRubro_SV", OracleDbType.Decimal)).Value = dt.Tables["RubrosCredito"].Rows[i]["Pn_ValorRubro_SV"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_ValorRubro_SV_SC", OracleDbType.Decimal)).Value = dt.Tables["RubrosCredito"].Rows[i]["Pn_ValorRubro_SV_SC"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_FormaAplica", OracleDbType.Decimal)).Value = dt.Tables["RubrosCredito"].Rows[i]["Pn_FormaAplica"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_CuenNumeroCuenta", OracleDbType.NVarchar2, 200)).Value = dt.Tables["RubrosCredito"].Rows[i]["Pn_CodigoProdCapta"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_CodigoProdCapta", OracleDbType.NVarchar2, 200)).Value = dt.Tables["RubrosCredito"].Rows[i]["Pn_CuenNumeroCuenta"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("Pn_TipoCuenta", OracleDbType.NVarchar2, 200)).Value = dt.Tables["RubrosCredito"].Rows[i]["Pn_TipoCuenta"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumCreditoDev;
                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    if (!r)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                for (int i = 0; i < dt.Tables["infofinancieraCredito"].Rows.Count - 1; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_GRABA_INF_FINANCIERA";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumCreditoDev;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Monto_Endeudamiento", OracleDbType.Decimal)).Value = dt.Tables["infofinancieraCredito"].Rows[i]["Pn_Monto_Endeudamiento"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Cuota_Paga", OracleDbType.Decimal)).Value = dt.Tables["infofinancieraCredito"].Rows[i]["Pn_Cuota_Paga"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_CodActNegocio", OracleDbType.NVarchar2, 200)).Value = dt.Tables["infofinancieraCredito"].Rows[i]["Pv_CodActNegocio"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Tamano_Negocio", OracleDbType.NVarchar2, 200)).Value = dt.Tables["infofinancieraCredito"].Rows[i]["Pv_Tamano_Negocio"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Tipo_Negocio", OracleDbType.Decimal)).Value = dt.Tables["infofinancieraCredito"].Rows[i]["Pn_Codigo_Tipo_Negocio"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Ingresos_Ventas_Contado", OracleDbType.Decimal)).Value = dt.Tables["infofinancieraCredito"].Rows[i]["Pn_Ingresos_Ventas_Contado"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Recuperacion_Ctas_Cobrar", OracleDbType.NVarchar2, 200)).Value = dt.Tables["infofinancieraCredito"].Rows[i]["Pn_Recuperacion_Ctas_Cobrar"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Compras_Costos_ventas", OracleDbType.Decimal)).Value = dt.Tables["infofinancieraCredito"].Rows[i]["Pn_Recuperacion_Ctas_Cobrar"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Mano_Obra_directa", OracleDbType.Decimal)).Value = dt.Tables["infofinancieraCredito"].Rows[i]["Pn_Mano_Obra_directa"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Gastos_Empresa", OracleDbType.Decimal)).Value = dt.Tables["infofinancieraCredito"].Rows[i]["Pn_Gastos_Empresa"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Deuda_Financiera_Negocio", OracleDbType.Decimal)).Value = dt.Tables["infofinancieraCredito"].Rows[i]["Pn_Deuda_Financiera_Negocio"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Tipo_Nivel", OracleDbType.NVarchar2, 200)).Value = dt.Tables["infofinancieraCredito"].Rows[i]["Pv_Tipo_Nivel"].ToString();

                    OracleParameter paramterErrorInfFinan = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                    paramterErrorInfFinan.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sPVError = Convert.ToString(paramterErrorInfFinan.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterErrorInfFinan.Value);
                    if (!r || sPVError.Trim().Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                for (int i = 0; i < dt.Tables["activosCredito"].Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_GRABA_ACTIVOS_CRED";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumCreditoDev;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cue_Codigo", OracleDbType.NVarchar2, 200)).Value = dt.Tables["activosCredito"].Rows[i]["Pv_Cue_Codigo"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cue_Descripcion", OracleDbType.NVarchar2, 200)).Value = dt.Tables["activosCredito"].Rows[i]["Pv_Cue_Descripcion"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Valor", OracleDbType.NVarchar2, 200)).Value = dt.Tables["activosCredito"].Rows[i]["Pn_Valor"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Observacion", OracleDbType.NVarchar2, 200)).Value = dt.Tables["activosCredito"].Rows[i]["Pv_Observacion"].ToString();
                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    if (!r)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                for (int i = 0; i < dt.Tables["pasivosCredito"].Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_GRABA_PASIVOS_CRED";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumCreditoDev;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cue_Codigo", OracleDbType.NVarchar2, 200)).Value = dt.Tables["pasivosCredito"].Rows[i]["Pv_Cue_Codigo"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cue_Descripcion", OracleDbType.NVarchar2, 200)).Value = dt.Tables["pasivosCredito"].Rows[i]["Pv_Cue_Descripcion"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Valor", OracleDbType.NVarchar2, 200)).Value = dt.Tables["pasivosCredito"].Rows[i]["Pn_Valor"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Observacion", OracleDbType.NVarchar2, 200)).Value = dt.Tables["pasivosCredito"].Rows[i]["Pv_Observacion"].ToString();
                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    if (!r)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                for (int i = 0; i < dt.Tables["ingresosCredito"].Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_GRABA_INGRESOS_CRED";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumCreditoDev;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cue_Codigo", OracleDbType.NVarchar2, 200)).Value = dt.Tables["ingresosCredito"].Rows[i]["Pv_Cue_Codigo"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cue_Descripcion", OracleDbType.NVarchar2, 200)).Value = dt.Tables["ingresosCredito"].Rows[i]["Pv_Cue_Descripcion"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Valor", OracleDbType.Decimal)).Value = dt.Tables["ingresosCredito"].Rows[i]["Pn_Valor"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Observacion", OracleDbType.NVarchar2, 200)).Value = dt.Tables["ingresosCredito"].Rows[i]["Pv_Observacion"].ToString();
                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    if (!r)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                for (int i = 0; i < dt.Tables["egresosCredito"].Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_GRABA_EGRESOS_CRED";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumCreditoDev;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cue_Codigo", OracleDbType.NVarchar2, 200)).Value = dt.Tables["egresosCredito"].Rows[i]["Pv_Cue_Codigo"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cue_Descripcion", OracleDbType.NVarchar2, 200)).Value = dt.Tables["egresosCredito"].Rows[i]["Pv_Cue_Descripcion"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Valor", OracleDbType.Decimal)).Value = dt.Tables["egresosCredito"].Rows[i]["Pn_Valor"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Observacion", OracleDbType.NVarchar2, 200)).Value = dt.Tables["egresosCredito"].Rows[i]["Pv_Observacion"].ToString();
                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    if (!r)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                if (sReestructurado == "V" || sReestructurado == "E" || sReestructurado == "F")
                {
                    for (int i = 0; i < dt.Tables["NOVADO"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_REGISTRA_CRED_NOVADO";
                        myCMD.CommandType = CommandType.StoredProcedure;
                        myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                        myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                        myCMD.Parameters.Add(new OracleParameter("Pn_numero_credito", OracleDbType.Decimal)).Value = dt.Tables["NOVADO"].Rows[i]["Pn_numero_credito"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_codigo_producto", OracleDbType.Decimal)).Value = dt.Tables["NOVADO"].Rows[i]["Pn_codigo_producto"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pd_fecha_credito", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(dt.Tables["NOVADO"].Rows[i]["Pd_fecha_credito"].ToString()).ToString("dd/MM/yyyy")));
                        myCMD.Parameters.Add(new OracleParameter("Pn_monto_solicitado", OracleDbType.Decimal)).Value = dt.Tables["NOVADO"].Rows[i]["Pn_monto_solicitado"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_saldo_capital_pendiente", OracleDbType.Decimal)).Value = dt.Tables["NOVADO"].Rows[i]["Pn_saldo_capital_pendiente"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_Int_Pend_original", OracleDbType.Decimal)).Value = dt.Tables["NOVADO"].Rows[i]["Pn_Int_Pend_original"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_Numero_credito_novado", OracleDbType.Decimal)).Value = sNumCreditoDev;

                        OracleParameter paramter01 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
                        paramter01.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                        sPVError = Convert.ToString(paramter01.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter01.Value);
                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                }

                int aux = 1;
                for (int i = 0; i < dt.Tables["precancelacion"].Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_GRABA_INS_PRENCANCELA";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = sNumCreditoDev;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo", OracleDbType.Decimal)).Value = dt.Tables["precancelacion"].Rows[i]["codigo"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pv_cta_corriente", OracleDbType.NVarchar2)).Value = dt.Tables["precancelacion"].Rows[i]["cta_corriente"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pn_monto_cancelar", OracleDbType.Decimal)).Value = dt.Tables["precancelacion"].Rows[i]["monto_cancelar"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

                    OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                    paramterError.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);
                    if (!r || sPVError.Trim().Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }

                    aux++;
                }

                /******************************************************************************************
                 * *********************CODIGO AGREGADO*****************************************************/
                //if (sCodigoUsuarioOfi.ToString().Length != 0 && sEstadoCred == "T")
                if (sNumCredito != "NEW")//--Validamos que exista el numero de credito
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_GRABA_INFTEC_CAB";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Cod_Usu_Oficre", OracleDbType.Decimal)).Value = sCodigoUsuarioOfi;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUSuario;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumCredito;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2, 200)).Value = sObservacion;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Obs_EstadoCred", OracleDbType.NVarchar2, 200)).Value = sObsEstCred;
                    myCMD.Parameters.Add(new OracleParameter("Pv_EstadoCred", OracleDbType.NVarchar2, 200)).Value = sEstCred;
                    myCMD.Parameters.Add(new OracleParameter("PN_CALIFICA_A", OracleDbType.Decimal)).Value = sCalificaA;
                    myCMD.Parameters.Add(new OracleParameter("PN_CALIFICA_B", OracleDbType.Decimal)).Value = sCalificaB;
                    myCMD.Parameters.Add(new OracleParameter("PN_CALIFICA_C", OracleDbType.Decimal)).Value = sCalificaC;
                    myCMD.Parameters.Add(new OracleParameter("PN_CALIFICA_D", OracleDbType.Decimal)).Value = sCalificaD;
                    myCMD.Parameters.Add(new OracleParameter("PN_CALIFICA_E", OracleDbType.Decimal)).Value = sCalificaE;
                    myCMD.Parameters.Add(new OracleParameter("PN_SCORE_CRED", OracleDbType.Decimal)).Value = sCodigoScore;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_excepcion", OracleDbType.Decimal)).Value = codigoException;

                    OracleParameter paramter01 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                    paramter01.Direction = ParameterDirection.Output;
                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    sPVError = Convert.ToString(paramter01.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter01.Value);



                    // r = GrabarActualizarEliminarTransaccion(myCMD, out sError);


                    if (r && sPVError.Trim().Length == 0)
                    {
                        for (int i = 0; i < dt.Tables["InformeTecnico5C"].Rows.Count; i++)
                        {
                            myCMD = new OracleCommand();
                            myCMD.Transaction = myTrans;
                            myCMD.Connection = cn;
                            myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_GRABA_INFTEC_5C";
                            myCMD.CommandType = CommandType.StoredProcedure;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumCredito;
                            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_5C", OracleDbType.NVarchar2, 200)).Value = dt.Tables["InformeTecnico5C"].Rows[i]["PN_CODIGO_5C"].ToString();//CODIGO MODIFICADO
                            myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES", OracleDbType.NVarchar2, 200)).Value = dt.Tables["InformeTecnico5C"].Rows[i]["PV_OBSERVACIONES"].ToString();

                            OracleParameter paramter02 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                            paramter02.Direction = ParameterDirection.Output;
                            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                            sPVError = Convert.ToString(paramter02.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter02.Value);



                            //r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                            //sPVError = Convert.ToString(paramter2.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter2.Value);

                            if (!r || sPVError.Trim().Length != 0)
                            {
                                myTrans.Rollback();
                                cn.Close();
                                return r;
                            }
                        }

                        for (int i = 0; i < dt.Tables["InformeTecnicoScore"].Rows.Count; i++)
                        {
                            myCMD = new OracleCommand();
                            myCMD.Transaction = myTrans;
                            myCMD.Connection = cn;
                            myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_GRABA_INFTEC_SCRED";
                            myCMD.CommandType = CommandType.StoredProcedure;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumCredito;
                            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_TIPO_ACREEDOR", OracleDbType.Decimal)).Value = dt.Tables["InformeTecnicoScore"].Rows[i]["PN_CODIGO_TIPO_ACREEDOR"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PN_NUM_CREDITOS", OracleDbType.Decimal)).Value = dt.Tables["InformeTecnicoScore"].Rows[i]["PN_NUM_CREDITOS"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PN_SALDO", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Tables["InformeTecnicoScore"].Rows[i]["PN_SALDO"].ToString(), out sDecimal) ? sDecimal : 0);
                            myCMD.Parameters.Add(new OracleParameter("PN_DEUDA", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Tables["InformeTecnicoScore"].Rows[i]["PN_DEUDA"].ToString().ToString(), out sDecimal) ? sDecimal : 0);
                            myCMD.Parameters.Add(new OracleParameter("PN_TIPO_DEUDA", OracleDbType.Decimal)).Value = dt.Tables["InformeTecnicoScore"].Rows[i]["PN_TIPO_DEUDA"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_CALIFICACIN_ACT", OracleDbType.NVarchar2, 200)).Value = dt.Tables["InformeTecnicoScore"].Rows[i]["PV_CALIFICACIN_ACT"].ToString();


                            OracleParameter paramter03 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                            paramter03.Direction = ParameterDirection.Output;
                            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                            sPVError = Convert.ToString(paramter03.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter03.Value);

                            //r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                            //sPVError = Convert.ToString(paramter3.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter3.Value);
                            if (!r || sPVError.Trim().Length != 0)
                            {
                                myTrans.Rollback();
                                cn.Close();
                                return r;
                            }
                        }


                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX.P_GUARDA_CALI_EQUIFAX";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = sNumCredito;
                        myCMD.Parameters.Add(new OracleParameter("pn_cali_riesgo_titular", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCaliRiegoTitular, out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_cali_riesgo_cony_titular", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCaliRiegoConyuge, out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_comp_central_titular", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCompromisoCentRiesgo, out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_cali_riesgo_gara", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCaliRiesgoGarante, out sDecimal) ? sDecimal : 0); ;
                        myCMD.Parameters.Add(new OracleParameter("pn_cali_riesgo_cony_gara", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCaliRiesgoGaraCony, out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_comp_central_garante", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCompromisoCentRiesgoGara, out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUSuario;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                        myCMD.Parameters.Add(new OracleParameter("pv_codigo_terminal", OracleDbType.NVarchar2, 200)).Value = sCodigoTerminal;

                        OracleParameter paramterErrorBD = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                        paramterErrorBD.Direction = ParameterDirection.Output;


                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = Convert.ToString(paramterErrorBD.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterErrorBD.Value);

                        if (!r || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                    else
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }


                ////proceso para registrar redistribucion de interes y cuotas solo creditos refianciados, reestructurados y novados
                if (sNumCredito == "NEW")
                {

                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_REG_VALORES_REDISTRIBUCION";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_numero_credito", OracleDbType.Decimal)).Value = sNumCreditoDev;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Valor_Int_Distrib", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(valorInteresVencido, out sDecimal) ? sDecimal : 0); ;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Cuotas_Distrib", OracleDbType.Decimal)).Value = cuotasInteresVencido;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Valor_Int_Dist_dif", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(valorInteresDiferido, out sDecimal) ? sDecimal : 0);
                    myCMD.Parameters.Add(new OracleParameter("Pn_Cuotas_Dist_dif", OracleDbType.Decimal)).Value = cuotasInteresDiferido;
                    OracleParameter paramter05 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                    paramter05.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sPVError = Convert.ToString(paramter05.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter05.Value);
                    if (!r || sPVError.Trim().Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }
                else
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_REG_VALORES_REDISTRIBUCION";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_numero_credito", OracleDbType.Decimal)).Value = sNumCredito;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Valor_Int_Distrib", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(valorInteresVencido, out sDecimal) ? sDecimal : 0); ;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Cuotas_Distrib", OracleDbType.Decimal)).Value = cuotasInteresVencido;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Valor_Int_Dist_dif", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(valorInteresDiferido, out sDecimal) ? sDecimal : 0);
                    myCMD.Parameters.Add(new OracleParameter("Pn_Cuotas_Dist_dif", OracleDbType.Decimal)).Value = cuotasInteresDiferido;
                    OracleParameter paramter05 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                    paramter05.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sPVError = Convert.ToString(paramter05.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter05.Value);
                    if (!r || sPVError.Trim().Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }
                ////////


                //--VALIDACION
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_GRABA_VALIDA_TASA_EFEC_SEGME";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_Numero_credito", OracleDbType.Decimal)).Value = sNumCreditoDev;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_GRUPO", OracleDbType.Decimal)).Value = sCodigoGrupo;

                OracleParameter paramterTEA = myCMD.Parameters.Add("PN_TEA", OracleDbType.Decimal);
                paramterTEA.Direction = ParameterDirection.Output;

                OracleParameter paramterTIR = myCMD.Parameters.Add("PN_TIR", OracleDbType.Decimal);
                paramterTIR.Direction = ParameterDirection.Output;

                OracleParameter paramterMensaje = myCMD.Parameters.Add("Pv_mensaje", OracleDbType.NVarchar2, 5000);
                paramterMensaje.Direction = ParameterDirection.Output;

                OracleParameter paramterErrorVal = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterErrorVal.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPnTea = Convert.ToString(paramterTEA.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterTEA.Value);
                sPnTir = Convert.ToString(paramterTIR.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterTIR.Value);
                sPVError = Convert.ToString(paramterErrorVal.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterErrorVal.Value);

                if (!r || sPVError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                myTrans.Commit();
            }
            else
            {
                myTrans.Rollback();
            }
            cn.Close();
            return r;
        }

        public DataSet Guardar(object sNumeroCreditoInfo, out object sPv_Error, out string sError)
        {
            throw new NotImplementedException();
        }


        //LIQUIDACION DE CREDITO
        /*********************************************************************************************************************************************************
         * *************************************CODIGO MODIFICADO*************************************************************************************************
         * *******************************************************************************************************************************************************/
        public Boolean GrabarP_GRABAR_LIQUIDACION(string sTotalCapital, string sNumDias, string sPeriocidad, string sCodigoSocio, string sCodigoEmpresa, string sCodigoSucursal,
                               string sCodigoAgencia, string sCodigoMoneda, string sCodigoUsuario, string sNumCredito, string sTipoTable, string sCodigoGrupo,
                               string sCantidadSolicitada, string sActividadFinaciera, string sCodigoProducto, string sFuenteRecursos, string sDebitoAuto,
                               string sTotInv, string sBaseCre, string sNumCuo, string sTasa, string sMora, string sPerGra, string sMismoDia, string sOficre,
                               string sObseEstInfTec, string sObsInfTec, string sPigPer, string sInteresFijo, string sPorcPig, string sCodigoDestinoFinanciero,
                               string sCodigoSector, string sCodigoSubsector, string sDesemParc, string sMonReal, string sObsDescre, string sCodigoIndNivel1,
                               string sReestructurado, string sCodigoIndNivel2, string sCodigoClasificaCredito, string sCodigoSectorEconomica, string sCodigoSubSegmento, DataSet dt,
                               out string sNumCreditoDev, out string sPnTea, out string sPnTir,
                               string sCodigoUsuarioOfi, string sCodigoUSuario, string sObservacion, string sObsEstCred, string sEstCred,
                               string sCalificaA, string sCalificaB, string sCalificaC, string sCalificaD, string sCalificaE, string sCodigoScore,
                               string sCodDesGeografico, string sNivEstudios, string sNumCredAnt, string sCausalVinculacion,

                               string sCaliRiegoTitular, string sCaliRiegoConyuge, string sCompromisoCentRiesgo, string sCaliRiesgoGarante,
                               string sCaliRiesgoGaraCony, string sCompromisoCentRiesgoGara, string sCodigoTerminal, string sCodigoUsuarioCaja,

                               string codigoException,
                               string sPlazoMeses, string sRiesgoAmbientalTerrotorial, string sLatitud, string sLongitud, out string sCatFinalRiesgo,
                               string valorInteresVencido, string cuotasInteresVencido, string valorInteresDiferido, string cuotasInteresDiferido,
                               out string sLicitudFondos, out string sPVError, out string mensaje, out string sError)
        {
            mensaje = "";
            sNumCreditoDev = "";
            sPnTea = "";
            sPnTir = "";
            sLicitudFondos = "";
            sCatFinalRiesgo = "";
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            Boolean r = false;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;

            if (sReestructurado == "V" || sReestructurado == "E" || sReestructurado == "F")
            {
                myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_GENERA_TRANSACCION_PAGO";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("Pn_NumeroCreditoNovado", OracleDbType.Decimal)).Value = sNumCredito;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigoUsuarioCaja", OracleDbType.Decimal)).Value = sCodigoUsuario;

                OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;
                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                if (!r || sPVError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
            }

            myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_GRABA_LIQUIDACION";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_NUMDIAS", OracleDbType.Decimal)).Value = sNumDias;
            myCMD.Parameters.Add(new OracleParameter("PV_PERIODICIDAD", OracleDbType.NVarchar2)).Value = sPeriocidad;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_AGENCIA", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_MONEDA", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
            OracleParameter paramter1 = myCMD.Parameters.Add("PN_NUMERO_CREDITO", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.InputOutput;
            paramter1.Value = sNumCredito;
            myCMD.Parameters.Add(new OracleParameter("PV_TIPO_TABLA", OracleDbType.NVarchar2)).Value = sTipoTable;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_GRUPO", OracleDbType.Decimal)).Value = sCodigoGrupo;
            myCMD.Parameters.Add(new OracleParameter("PN_CANTIDAD_SOLICITA", OracleDbType.Decimal)).Value = sCantidadSolicitada;
            myCMD.Parameters.Add(new OracleParameter("PN_TOTAL_CAPITAL", OracleDbType.Decimal)).Value = sTotalCapital;
            myCMD.Parameters.Add(new OracleParameter("PN_ACT_FINANCIERA", OracleDbType.Decimal)).Value = sActividadFinaciera;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PRODUCTO", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("PV_FUENTE_RECURSOS", OracleDbType.NVarchar2)).Value = sFuenteRecursos;
            myCMD.Parameters.Add(new OracleParameter("PV_DEBITO_AUTO", OracleDbType.NVarchar2)).Value = sDebitoAuto;
            myCMD.Parameters.Add(new OracleParameter("PN_TOTINV", OracleDbType.Decimal)).Value = sTotInv;
            myCMD.Parameters.Add(new OracleParameter("PN_BASECRE", OracleDbType.Decimal)).Value = sBaseCre;
            myCMD.Parameters.Add(new OracleParameter("PN_NUMCUO", OracleDbType.Decimal)).Value = sNumCuo;
            myCMD.Parameters.Add(new OracleParameter("PN_TASA", OracleDbType.Decimal)).Value = sTasa;
            myCMD.Parameters.Add(new OracleParameter("PN_MORA", OracleDbType.Decimal)).Value = sMora;
            myCMD.Parameters.Add(new OracleParameter("PN_PERGRA", OracleDbType.Decimal)).Value = sPerGra;
            myCMD.Parameters.Add(new OracleParameter("PV_MISMODIA", OracleDbType.NVarchar2)).Value = sMismoDia;
            myCMD.Parameters.Add(new OracleParameter("PN_OFICRE", OracleDbType.Decimal)).Value = sCodigoUsuarioOfi;//sOficre;
            myCMD.Parameters.Add(new OracleParameter("PV_OBS_INFTEC", OracleDbType.NVarchar2)).Value = sObsInfTec;
            myCMD.Parameters.Add(new OracleParameter("PV_PIGPER", OracleDbType.NVarchar2)).Value = sPigPer;
            myCMD.Parameters.Add(new OracleParameter("PV_INTERES_FIJO", OracleDbType.NVarchar2)).Value = sInteresFijo;
            myCMD.Parameters.Add(new OracleParameter("PN_PORC_PIG", OracleDbType.Decimal)).Value = sPorcPig;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_DESTINO_FINANCIERO", OracleDbType.NVarchar2)).Value = sCodigoDestinoFinanciero;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_SECTOR", OracleDbType.NVarchar2)).Value = sCodigoSector;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_SUBSECTOR", OracleDbType.NVarchar2)).Value = sCodigoSubsector;
            myCMD.Parameters.Add(new OracleParameter("PV_DESEM_PARC", OracleDbType.NVarchar2)).Value = sDesemParc;
            myCMD.Parameters.Add(new OracleParameter("PN_MONREAL", OracleDbType.Decimal)).Value = sMonReal;
            myCMD.Parameters.Add(new OracleParameter("PV_OBS_DESCRE", OracleDbType.NVarchar2)).Value = sObsDescre;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_INDUSTRIA_NIVEL1", OracleDbType.NVarchar2)).Value = sCodigoIndNivel1;
            myCMD.Parameters.Add(new OracleParameter("PV_REESTRUCTURADO", OracleDbType.NVarchar2)).Value = sReestructurado;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_INDUSTRIA_NIVEL2", OracleDbType.NVarchar2)).Value = sCodigoIndNivel2;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_CLASIFICA_CREDITO", OracleDbType.NVarchar2)).Value = sCodigoClasificaCredito;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_SECTOR_ECONOMICO", OracleDbType.NVarchar2)).Value = sCodigoSectorEconomica;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUBGRUPO", OracleDbType.Decimal)).Value = sCodigoSubSegmento;

            myCMD.Parameters.Add(new OracleParameter("PV_DESTINO_GEOGRAFICO", OracleDbType.NVarchar2)).Value = sCodDesGeografico;
            myCMD.Parameters.Add(new OracleParameter("PN_NIV_ESTUD_ESPERADO", OracleDbType.Decimal)).Value = sNivEstudios;
            myCMD.Parameters.Add(new OracleParameter("PV_NUM_CRED_ANT", OracleDbType.NVarchar2, 200)).Value = sNumCredAnt;
            myCMD.Parameters.Add(new OracleParameter("PV_CAUSAL_VINCULACION", OracleDbType.NVarchar2, 200)).Value = sCausalVinculacion;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_MAQUINA", OracleDbType.NVarchar2, 200)).Value = sCodigoTerminal;

            myCMD.Parameters.Add(new OracleParameter("PN_PLAZOS_MESES", OracleDbType.Decimal)).Value = sPlazoMeses;
            myCMD.Parameters.Add(new OracleParameter("LV_RIESGO_AMB_TERRITORIAL", OracleDbType.NVarchar2, 200)).Value = sRiesgoAmbientalTerrotorial;
            myCMD.Parameters.Add(new OracleParameter("LV_LATITUD", OracleDbType.NVarchar2, 200)).Value = sLatitud;
            myCMD.Parameters.Add(new OracleParameter("LV_LONGITUD", OracleDbType.NVarchar2, 200)).Value = sLongitud;

            OracleParameter paramter2 = myCMD.Parameters.Add("PN_TEA", OracleDbType.Decimal);
            paramter2.Direction = ParameterDirection.Output;
            OracleParameter paramter3 = myCMD.Parameters.Add("PN_TIR", OracleDbType.Decimal);
            paramter3.Direction = ParameterDirection.Output;
            OracleParameter paramter5 = myCMD.Parameters.Add("PV_CAT_FINAL_RIESGO_AMB", OracleDbType.NVarchar2, 200);
            paramter5.Direction = ParameterDirection.Output;
            OracleParameter paramterLicitud = myCMD.Parameters.Add("PV_LICITUD", OracleDbType.NVarchar2, 200);
            paramterLicitud.Direction = ParameterDirection.Output;
            OracleParameter paramter4 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter4.Direction = ParameterDirection.Output;
            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sNumCreditoDev = Convert.ToString(paramter1.Value);
            sPnTea = Convert.ToString(paramter2.Value);
            sPnTir = Convert.ToString(paramter3.Value);
            sCatFinalRiesgo = Convert.ToString(paramter5.Value);
            sLicitudFondos = Convert.ToString(paramterLicitud.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterLicitud.Value);
            sPVError = Convert.ToString(paramter4.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter4.Value);
            if (r && sPVError.Trim().Length == 0)
            {
                for (int i = 0; i < dt.Tables["CuentasCredito"].Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_GRABA_CUENTAS_CRED";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumCreditoDev;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = dt.Tables["CuentasCredito"].Rows[i]["Pn_Codigo_Producto"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_CuenNumeroCuenta", OracleDbType.Decimal)).Value = dt.Tables["CuentasCredito"].Rows[i]["Pn_CuenNumeroCuenta"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_SaldoTot", OracleDbType.Decimal)).Value = dt.Tables["CuentasCredito"].Rows[i]["Pn_SaldoTot"].ToString(); ;
                    myCMD.Parameters.Add(new OracleParameter("Pn_SaldoDisp", OracleDbType.Decimal)).Value = dt.Tables["CuentasCredito"].Rows[i]["Pn_SaldoDisp"].ToString(); ;

                    myCMD.Parameters.Add(new OracleParameter("Pn_SaldoPro", OracleDbType.Decimal)).Value = dt.Tables["CuentasCredito"].Rows[i]["Pn_SaldoPro"].ToString();//CODIGO AGREGADO
                    //myCMD.Parameters.Add(new OracleParameter("Pn_Calcula", OracleDbType.Decimal)).Value = dt.Tables["CuentasCredito"].Rows[i]["Pn_Calcula"].ToString();//CODIGO AGREGADO


                    myCMD.Parameters.Add(new OracleParameter("Pn_Orden", OracleDbType.Decimal)).Value = dt.Tables["CuentasCredito"].Rows[i]["Pn_Orden"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_ValorPign", OracleDbType.Decimal)).Value = dt.Tables["CuentasCredito"].Rows[i]["Pn_ValorPign"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Acredita", OracleDbType.NVarchar2, 200)).Value = dt.Tables["CuentasCredito"].Rows[i]["Pv_Acredita"].ToString();
                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    if (!r)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                for (int i = 0; i < dt.Tables["ImpuestosCredito"].Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_GRABA_IMPUESTOS_CRED";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Tipo_Impuesto", OracleDbType.NVarchar2, 200)).Value = dt.Tables["ImpuestosCredito"].Rows[i]["Pv_Tipo_Impuesto"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_ValorPorc", OracleDbType.NVarchar2, 200)).Value = dt.Tables["ImpuestosCredito"].Rows[i]["Pv_ValorPorc"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Valor", OracleDbType.Decimal)).Value = dt.Tables["ImpuestosCredito"].Rows[i]["Pn_Valor"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_ValorTotal", OracleDbType.Decimal)).Value = dt.Tables["ImpuestosCredito"].Rows[i]["Pn_ValorTotal"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumCreditoDev;
                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    if (!r)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }


                for (int i = 0; i < dt.Tables["RubrosCredito"].Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_GRABA_RUBROS_CRED";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_CodigoOtRubAd", OracleDbType.Decimal)).Value = dt.Tables["RubrosCredito"].Rows[i]["Pn_CodigoOtRubAd"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_ValorPorc", OracleDbType.NVarchar2, 200)).Value = dt.Tables["RubrosCredito"].Rows[i]["Pv_ValorPorc"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_ValorCodigoOtRub", OracleDbType.Decimal)).Value = dt.Tables["RubrosCredito"].Rows[i]["Pn_ValorCodigoOtRub"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_ValorRubroFlat", OracleDbType.Decimal)).Value = dt.Tables["RubrosCredito"].Rows[i]["Pn_ValorRubroFlat"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_ValorRubro_SV", OracleDbType.Decimal)).Value = dt.Tables["RubrosCredito"].Rows[i]["Pn_ValorRubro_SV"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_ValorRubro_SV_SC", OracleDbType.Decimal)).Value = dt.Tables["RubrosCredito"].Rows[i]["Pn_ValorRubro_SV_SC"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_FormaAplica", OracleDbType.Decimal)).Value = dt.Tables["RubrosCredito"].Rows[i]["Pn_FormaAplica"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_CuenNumeroCuenta", OracleDbType.NVarchar2, 200)).Value = dt.Tables["RubrosCredito"].Rows[i]["Pn_CodigoProdCapta"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_CodigoProdCapta", OracleDbType.NVarchar2, 200)).Value = dt.Tables["RubrosCredito"].Rows[i]["Pn_CuenNumeroCuenta"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("Pn_TipoCuenta", OracleDbType.NVarchar2, 200)).Value = dt.Tables["RubrosCredito"].Rows[i]["Pn_TipoCuenta"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumCreditoDev;
                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    if (!r)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                for (int i = 0; i < dt.Tables["infofinancieraCredito"].Rows.Count - 1; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_GRABA_INF_FINANCIERA";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumCreditoDev;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Monto_Endeudamiento", OracleDbType.Decimal)).Value = dt.Tables["infofinancieraCredito"].Rows[i]["Pn_Monto_Endeudamiento"].ToString().Equals("NULL") ? "0" : dt.Tables["infofinancieraCredito"].Rows[i]["Pn_Monto_Endeudamiento"].ToString(); //.ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter01.Value);
                    myCMD.Parameters.Add(new OracleParameter("Pn_Cuota_Paga", OracleDbType.Decimal)).Value = dt.Tables["infofinancieraCredito"].Rows[i]["Pn_Cuota_Paga"].ToString().Equals("NULL") ? "0" : dt.Tables["infofinancieraCredito"].Rows[i]["Pn_Cuota_Paga"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_CodActNegocio", OracleDbType.NVarchar2, 200)).Value = dt.Tables["infofinancieraCredito"].Rows[i]["Pv_CodActNegocio"].ToString().Equals("NULL") ? "" : dt.Tables["infofinancieraCredito"].Rows[i]["Pv_CodActNegocio"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Tamano_Negocio", OracleDbType.NVarchar2, 200)).Value = dt.Tables["infofinancieraCredito"].Rows[i]["Pv_Tamano_Negocio"].ToString().Equals("NULL") ? "" : dt.Tables["infofinancieraCredito"].Rows[i]["Pv_Tamano_Negocio"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Tipo_Negocio", OracleDbType.Decimal)).Value = dt.Tables["infofinancieraCredito"].Rows[i]["Pn_Codigo_Tipo_Negocio"].ToString().Equals("NULL") ? "0" : dt.Tables["infofinancieraCredito"].Rows[i]["Pn_Codigo_Tipo_Negocio"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Ingresos_Ventas_Contado", OracleDbType.Decimal)).Value = dt.Tables["infofinancieraCredito"].Rows[i]["Pn_Ingresos_Ventas_Contado"].ToString().Equals("NULL") ? "0" : dt.Tables["infofinancieraCredito"].Rows[i]["Pn_Ingresos_Ventas_Contado"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Recuperacion_Ctas_Cobrar", OracleDbType.Decimal)).Value = dt.Tables["infofinancieraCredito"].Rows[i]["Pn_Recuperacion_Ctas_Cobrar"].ToString().Equals("NULL") ? "0" : dt.Tables["infofinancieraCredito"].Rows[i]["Pn_Recuperacion_Ctas_Cobrar"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Compras_Costos_ventas", OracleDbType.Decimal)).Value = dt.Tables["infofinancieraCredito"].Rows[i]["Pn_Compras_Costos_ventas"].ToString().Equals("NULL") ? "0" : dt.Tables["infofinancieraCredito"].Rows[i]["Pn_Compras_Costos_ventas"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Mano_Obra_directa", OracleDbType.Decimal)).Value = dt.Tables["infofinancieraCredito"].Rows[i]["Pn_Mano_Obra_directa"].ToString().Equals("NULL") ? "0" : dt.Tables["infofinancieraCredito"].Rows[i]["Pn_Mano_Obra_directa"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Gastos_Empresa", OracleDbType.Decimal)).Value = dt.Tables["infofinancieraCredito"].Rows[i]["Pn_Gastos_Empresa"].ToString().Equals("NULL") ? "0" : dt.Tables["infofinancieraCredito"].Rows[i]["Pn_Gastos_Empresa"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Deuda_Financiera_Negocio", OracleDbType.Decimal)).Value = dt.Tables["infofinancieraCredito"].Rows[i]["Pn_Deuda_Financiera_Negocio"].ToString().Equals("NULL") ? "0" : dt.Tables["infofinancieraCredito"].Rows[i]["Pn_Deuda_Financiera_Negocio"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Tipo_Nivel", OracleDbType.NVarchar2, 200)).Value = dt.Tables["infofinancieraCredito"].Rows[i]["Pv_Tipo_Nivel"].ToString().Equals("NULL") ? "" : dt.Tables["infofinancieraCredito"].Rows[i]["Pv_Tipo_Nivel"].ToString();

                    OracleParameter paramterErrorInfFinan = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                    paramterErrorInfFinan.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sPVError = Convert.ToString(paramterErrorInfFinan.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterErrorInfFinan.Value);
                    if (!r || sPVError.Trim().Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                for (int i = 0; i < dt.Tables["activosCredito"].Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_GRABA_ACTIVOS_CRED";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumCreditoDev;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cue_Codigo", OracleDbType.NVarchar2, 200)).Value = dt.Tables["activosCredito"].Rows[i]["Pv_Cue_Codigo"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cue_Descripcion", OracleDbType.NVarchar2, 200)).Value = dt.Tables["activosCredito"].Rows[i]["Pv_Cue_Descripcion"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Valor", OracleDbType.NVarchar2, 200)).Value = dt.Tables["activosCredito"].Rows[i]["Pn_Valor"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Observacion", OracleDbType.NVarchar2, 200)).Value = dt.Tables["activosCredito"].Rows[i]["Pv_Observacion"].ToString();
                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    if (!r)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                for (int i = 0; i < dt.Tables["pasivosCredito"].Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_GRABA_PASIVOS_CRED";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumCreditoDev;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cue_Codigo", OracleDbType.NVarchar2, 200)).Value = dt.Tables["pasivosCredito"].Rows[i]["Pv_Cue_Codigo"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cue_Descripcion", OracleDbType.NVarchar2, 200)).Value = dt.Tables["pasivosCredito"].Rows[i]["Pv_Cue_Descripcion"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Valor", OracleDbType.NVarchar2, 200)).Value = dt.Tables["pasivosCredito"].Rows[i]["Pn_Valor"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Observacion", OracleDbType.NVarchar2, 200)).Value = dt.Tables["pasivosCredito"].Rows[i]["Pv_Observacion"].ToString();
                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    if (!r)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                for (int i = 0; i < dt.Tables["ingresosCredito"].Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_GRABA_INGRESOS_CRED";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumCreditoDev;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cue_Codigo", OracleDbType.NVarchar2, 200)).Value = dt.Tables["ingresosCredito"].Rows[i]["Pv_Cue_Codigo"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cue_Descripcion", OracleDbType.NVarchar2, 200)).Value = dt.Tables["ingresosCredito"].Rows[i]["Pv_Cue_Descripcion"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Valor", OracleDbType.Decimal)).Value = dt.Tables["ingresosCredito"].Rows[i]["Pn_Valor"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Observacion", OracleDbType.NVarchar2, 200)).Value = dt.Tables["ingresosCredito"].Rows[i]["Pv_Observacion"].ToString();
                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    if (!r)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                for (int i = 0; i < dt.Tables["egresosCredito"].Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_GRABA_EGRESOS_CRED";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumCreditoDev;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cue_Codigo", OracleDbType.NVarchar2, 200)).Value = dt.Tables["egresosCredito"].Rows[i]["Pv_Cue_Codigo"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cue_Descripcion", OracleDbType.NVarchar2, 200)).Value = dt.Tables["egresosCredito"].Rows[i]["Pv_Cue_Descripcion"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Valor", OracleDbType.Decimal)).Value = dt.Tables["egresosCredito"].Rows[i]["Pn_Valor"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Observacion", OracleDbType.NVarchar2, 200)).Value = dt.Tables["egresosCredito"].Rows[i]["Pv_Observacion"].ToString();
                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    if (!r)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }


                /***********************************************************************************************************************************
                 * ***************************************CODIGO AGREGADO***************************************************************************
                 * *********************************************************************************************************************************/
                if (sEstCred.ToString() == "L")//sCodigoUsuarioOfi.ToString().Length != 0 &&
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_GRABA_INFTEC_CAB";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Cod_Usu_Oficre", OracleDbType.Decimal)).Value = sCodigoUsuarioOfi;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUSuario;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumCredito;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2, 200)).Value = sObservacion;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Obs_EstadoCred", OracleDbType.NVarchar2, 200)).Value = sObsEstCred;
                    myCMD.Parameters.Add(new OracleParameter("Pv_EstadoCred", OracleDbType.NVarchar2, 200)).Value = sEstCred;
                    myCMD.Parameters.Add(new OracleParameter("PN_CALIFICA_A", OracleDbType.Decimal)).Value = sCalificaA;
                    myCMD.Parameters.Add(new OracleParameter("PN_CALIFICA_B", OracleDbType.Decimal)).Value = sCalificaB;
                    myCMD.Parameters.Add(new OracleParameter("PN_CALIFICA_C", OracleDbType.Decimal)).Value = sCalificaC;
                    myCMD.Parameters.Add(new OracleParameter("PN_CALIFICA_D", OracleDbType.Decimal)).Value = sCalificaD;
                    myCMD.Parameters.Add(new OracleParameter("PN_CALIFICA_E", OracleDbType.Decimal)).Value = sCalificaE;
                    myCMD.Parameters.Add(new OracleParameter("PN_SCORE_CRED", OracleDbType.Decimal)).Value = sCodigoScore;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_excepcion", OracleDbType.Decimal)).Value = codigoException;

                    OracleParameter paramter01 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                    paramter01.Direction = ParameterDirection.Output;
                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    sPVError = Convert.ToString(paramter01.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter01.Value);



                    // r = GrabarActualizarEliminarTransaccion(myCMD, out sError);


                    if (r && sPVError.Trim().Length == 0)
                    {
                        for (int i = 0; i < dt.Tables["InformeTecnico5C"].Rows.Count; i++)
                        {
                            myCMD = new OracleCommand();
                            myCMD.Transaction = myTrans;
                            myCMD.Connection = cn;
                            myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_GRABA_INFTEC_5C";
                            myCMD.CommandType = CommandType.StoredProcedure;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumCredito;
                            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_5C", OracleDbType.NVarchar2, 200)).Value = dt.Tables["InformeTecnico5C"].Rows[i]["PN_CODIGO_5C"].ToString();//CODIGO MODIFICADO
                            myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES", OracleDbType.NVarchar2, 200)).Value = dt.Tables["InformeTecnico5C"].Rows[i]["PV_OBSERVACIONES"].ToString();

                            OracleParameter paramter02 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                            paramter02.Direction = ParameterDirection.Output;
                            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                            sPVError = Convert.ToString(paramter02.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter02.Value);



                            //r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                            //sPVError = Convert.ToString(paramter2.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter2.Value);

                            if (!r || sPVError.Trim().Length != 0)
                            {
                                myTrans.Rollback();
                                cn.Close();
                                return r;
                            }
                        }

                        for (int i = 0; i < dt.Tables["InformeTecnicoScore"].Rows.Count; i++)
                        {
                            myCMD = new OracleCommand();
                            myCMD.Transaction = myTrans;
                            myCMD.Connection = cn;
                            myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_GRABA_INFTEC_SCRED";
                            myCMD.CommandType = CommandType.StoredProcedure;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumCredito;
                            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_TIPO_ACREEDOR", OracleDbType.Decimal)).Value = dt.Tables["InformeTecnicoScore"].Rows[i]["PN_CODIGO_TIPO_ACREEDOR"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PN_NUM_CREDITOS", OracleDbType.Decimal)).Value = dt.Tables["InformeTecnicoScore"].Rows[i]["PN_NUM_CREDITOS"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PN_SALDO", OracleDbType.Decimal)).Value = dt.Tables["InformeTecnicoScore"].Rows[i]["PN_SALDO"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PN_DEUDA", OracleDbType.Decimal)).Value = dt.Tables["InformeTecnicoScore"].Rows[i]["PN_DEUDA"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PN_TIPO_DEUDA", OracleDbType.Decimal)).Value = dt.Tables["InformeTecnicoScore"].Rows[i]["PN_TIPO_DEUDA"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_CALIFICACIN_ACT", OracleDbType.NVarchar2, 200)).Value = dt.Tables["InformeTecnicoScore"].Rows[i]["PV_CALIFICACIN_ACT"].ToString();


                            OracleParameter paramter03 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                            paramter03.Direction = ParameterDirection.Output;
                            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                            sPVError = Convert.ToString(paramter03.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter03.Value);

                            //r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                            //sPVError = Convert.ToString(paramter3.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter3.Value);
                            if (!r || sPVError.Trim().Length != 0)
                            {
                                myTrans.Rollback();
                                cn.Close();
                                return r;
                            }
                        }


                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_EQUIFAX.P_GUARDA_CALI_EQUIFAX";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = sNumCredito;
                        myCMD.Parameters.Add(new OracleParameter("pn_cali_riesgo_titular", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCaliRiegoTitular, out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_cali_riesgo_cony_titular", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCaliRiegoConyuge, out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_comp_central_titular", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCompromisoCentRiesgo, out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_cali_riesgo_gara", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCaliRiesgoGarante, out sDecimal) ? sDecimal : 0); ;
                        myCMD.Parameters.Add(new OracleParameter("pn_cali_riesgo_cony_gara", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCaliRiesgoGaraCony, out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_comp_central_garante", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCompromisoCentRiesgoGara, out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUSuario;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                        myCMD.Parameters.Add(new OracleParameter("pv_codigo_terminal", OracleDbType.NVarchar2, 200)).Value = sCodigoTerminal;

                        OracleParameter paramterErrorBD = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                        paramterErrorBD.Direction = ParameterDirection.Output;


                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = Convert.ToString(paramterErrorBD.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterErrorBD.Value);

                        if (!r || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        ////proceso para registrar redistribucion de interes y cuotas solo creditos refianciados, reestructurados y novados
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_REG_VALORES_REDISTRIBUCION";
                        myCMD.CommandType = CommandType.StoredProcedure;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("Pn_numero_credito", OracleDbType.Decimal)).Value = sNumCreditoDev;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Valor_Int_Distrib", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(valorInteresVencido, out sDecimal) ? sDecimal : 0); ;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Cuotas_Distrib", OracleDbType.Decimal)).Value = cuotasInteresVencido;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Valor_Int_Dist_dif", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(valorInteresDiferido, out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("Pn_Cuotas_Dist_dif", OracleDbType.Decimal)).Value = cuotasInteresDiferido;
                        OracleParameter paramter05 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter05.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = Convert.ToString(paramter05.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter05.Value);
                        if (!r || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                    else
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_GENERA_TRANSA_RUBROS";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumCredito;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;

                OracleParameter paramter04 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramter04.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = Convert.ToString(paramter04.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter04.Value);
                if (!r || sPVError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_VALIDA_CREDITOS_LIQUIDACION";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_Numero_credito", OracleDbType.Decimal)).Value = sNumCredito;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_GRUPO", OracleDbType.Decimal)).Value = sCodigoGrupo;

                OracleParameter paramterErrorValida = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramterErrorValida.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = Convert.ToString(paramterErrorValida.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterErrorValida.Value);
                if (!r || sPVError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }


                if (sReestructurado == "V" || sReestructurado == "E" || sReestructurado == "F")
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_GENERA_PAGO_TOTAL";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                    myCMD.Parameters.Add(new OracleParameter("Pn_NumeroCreditoNovado", OracleDbType.Decimal)).Value = sNumCredito;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigoUsuarioCaja", OracleDbType.Decimal)).Value = sCodigoUsuario;

                    OracleParameter paramterErrorPagoTot = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                    paramterErrorPagoTot.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sPVError = Convert.ToString(paramterErrorPagoTot.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterErrorPagoTot.Value);
                    if (!r || sPVError.Trim().Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                //--VALIDACION
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_GRABA_VALIDA_TASA_EFEC_SEGME";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_Numero_credito", OracleDbType.Decimal)).Value = sNumCreditoDev;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_GRUPO", OracleDbType.Decimal)).Value = sCodigoGrupo;

                OracleParameter paramterTEA = myCMD.Parameters.Add("PN_TEA", OracleDbType.Decimal);
                paramterTEA.Direction = ParameterDirection.Output;

                OracleParameter paramterTIR = myCMD.Parameters.Add("PN_TIR", OracleDbType.Decimal);
                paramterTIR.Direction = ParameterDirection.Output;


                OracleParameter paramterMensaje = myCMD.Parameters.Add("Pv_mensaje", OracleDbType.NVarchar2, 5000);
                paramterMensaje.Direction = ParameterDirection.Output;

                OracleParameter paramterErrorVal = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterErrorVal.Direction = ParameterDirection.Output;


                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPnTea = Convert.ToString(paramterTEA.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterTEA.Value);
                sPnTir = Convert.ToString(paramterTIR.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterTIR.Value);
                sPVError = Convert.ToString(paramterErrorVal.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterErrorVal.Value);
                mensaje = Convert.ToString(paramterMensaje.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterMensaje.Value);

                if (!r || sPVError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                /*******************************************************************************************************************************************/
                myTrans.Commit();
            }
            else
            {
                myTrans.Rollback();
            }
            cn.Close();
            return r;
        }



        public Boolean GrabarP_GRABA_INGRESOS_PRODUCCION(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoProducto, string sCodigoSocio, string sNumCredito,
                                                        string sCodigoTipoProd, DataTable dt, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_GRABA_INGRESOS_PRODUCCION";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumCredito;
                myCMD.Parameters.Add(new OracleParameter("Pn_Orden_Cuota", OracleDbType.Decimal)).Value = dt.Rows[i]["Pn_Orden_Cuota"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pd_Fecha_pago", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(dt.Rows[i]["Pd_Fecha_pago"].ToString()));
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_TipoProd", OracleDbType.Decimal)).Value = sCodigoTipoProd;
                myCMD.Parameters.Add(new OracleParameter("Pn_cantidad", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["Pn_cantidad"].ToString(), out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("Pv_Unidad_Medida", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["Pv_Unidad_Medida"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_Cant_Per_Mes", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["Pn_Cant_Per_Mes"].ToString(), out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("Pn_Precio", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["Pn_Precio"].ToString(), out sDecimal) ? sDecimal : 0);
                Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                if (!r)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
            }
            myTrans.Commit();
            cn.Close();
            sError = "";
            return true;
        }
        public Boolean GrabarP_GRABA_COSTOS_PRODUCCION(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoProducto, string sCodigoSocio, string sNumCredito,
                                                string sCodigoTipoProd, string sCodigoClafCostos, DataTable dt, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_GRABA_COSTOS_PRODUCCION";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumCredito;
                myCMD.Parameters.Add(new OracleParameter("Pn_Orden_Cuota", OracleDbType.Decimal)).Value = dt.Rows[i]["Pn_Orden_Cuota"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_Cod_Clasif_Costos", OracleDbType.Decimal)).Value = sCodigoClafCostos;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_TipoProd", OracleDbType.Decimal)).Value = sCodigoTipoProd;
                myCMD.Parameters.Add(new OracleParameter("Pn_Costos_Produccion", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["Pn_Costos_Produccion"].ToString(), out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("Pd_Fecha_pago", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(dt.Rows[i]["Pd_Fecha_pago"].ToString()));
                Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                if (!r)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
            }
            myTrans.Commit();
            cn.Close();
            sError = "";
            return true;
        }
        public DataSet CargaP_PLAN_CTAS_ING_EGR(string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_PLAN_CTAS_ING_EGR", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("C_PLAN_CTAS_ING_EGR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }
        public DataSet CargaP_PLAN_CTAS_INF_FINANCIERA(string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_PLAN_CTAS_INF_FINANCIERA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("C_PLAN_CTAS_INF_FINANCIERA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }
        public DataSet CargaP_OFICIALES_CREDITO(string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sEstadoCredito, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_OFICIALES_CREDITO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("Pv_estado_cred", OracleDbType.NVarchar2, 10)).Value = sEstadoCredito;

            myCMD.Parameters.Add("C_OFICIALES_CREDITO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }
        public DataSet CargaP_PLAN_CINCO_C(string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_PLAN_CINCO_C", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("C_PLAN_CINCO_C", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_PLAN_SCORE_CREDITO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }
        public DataSet CargaP_LISTA_BUSQ_CREDITO(string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigoSocio,
                                                  string sNumCredito, string sEstado, string sFechaIncial, string sFechaFinal,
                                                  string sTipoConsulta, string sTodasSucursales, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_LISTA_BUSQ_CREDITO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.NVarchar2, 200)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.NVarchar2, 200)).Value = sNumCredito;
            myCMD.Parameters.Add(new OracleParameter("Pv_EstadoCred", OracleDbType.NVarchar2, 200)).Value = sEstado.Equals("0") ? "" : sEstado;
            myCMD.Parameters.Add(new OracleParameter("Pd_Fecha_Inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIncial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_Fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pv_tipo_consulta", OracleDbType.NVarchar2, 5)).Value = sTipoConsulta;
            myCMD.Parameters.Add(new OracleParameter("pv_todas_sucursales", OracleDbType.NVarchar2, 5)).Value = sTodasSucursales;

            myCMD.Parameters.Add("C_LISTA_CREDITOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }
        public DataSet CargaP_BUSCACREDITO(string sCodigoEmpresa, string sNumCredito, string sCodigoSocio, string sCodigoProducto,
                                                   string sCodigoMoneda, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_BUSCACREDITO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumCredito;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add("C_CABECERA_CRED", OracleDbType.RefCursor).Direction = ParameterDirection.Output;           //0
            myCMD.Parameters.Add("C_DATOS_GENERALES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;         //1
            myCMD.Parameters.Add("C_TABLA_AMORT_CONT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;        //2
            myCMD.Parameters.Add("C_IMPUESTOS_CREDITO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;       //3
            myCMD.Parameters.Add("C_RUBROS_CRED", OracleDbType.RefCursor).Direction = ParameterDirection.Output;             //4
            myCMD.Parameters.Add("C_CINCO_CS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;                //5
            myCMD.Parameters.Add("C_SCORE_CREDITO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;           //6
            myCMD.Parameters.Add("C_DETALLE_INVERSION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;       //7
            myCMD.Parameters.Add("C_RELACION_CTAS_CAPTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;     //8
            myCMD.Parameters.Add("C_INFO_FINAN_CRED", OracleDbType.RefCursor).Direction = ParameterDirection.Output;         //9
            myCMD.Parameters.Add("C_ACT_PAS_CRED", OracleDbType.RefCursor).Direction = ParameterDirection.Output;            //10
            myCMD.Parameters.Add("C_ING_EGR_CRED", OracleDbType.RefCursor).Direction = ParameterDirection.Output;            //11
            myCMD.Parameters.Add("C_TIPOS_PRODUCCION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;        //12
            myCMD.Parameters.Add("C_CLASIFICACION_COSTOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;    //13
            myCMD.Parameters.Add("C_SCORE_DET_CREDITO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;       //14
            myCMD.Parameters.Add("C_CAB_HIST_CREDITOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;       //15
            myCMD.Parameters.Add("C_DATOS_CALI_EQUIFAX", OracleDbType.RefCursor).Direction = ParameterDirection.Output;      //16
            myCMD.Parameters.Add("C_INS_PRECANCELA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;      //17

            return DevolverDataSet(myCMD, out sError);
        }
        public DataSet CargaP_VERCUOTAS(string sCodigoEmpresa, string sNumCredito, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_VERCUOTAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumCredito;
            myCMD.Parameters.Add("C_DETALLE_TABLA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargaP_BUSCA_CREDITOS_X_CEDULA(string sCodigoEmpresa, string sNumCredito, out string sCodigoError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_BUSCA_CREDITOS_X_CEDULA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pv_Identificacion", OracleDbType.NVarchar2)).Value = sNumCredito;
            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_OTROS_CREDITOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            sCodigoError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            return dt;
        }
        public DataSet CargaP_GENERA_INGRESOS_PROD(string sCodigoEmpresa, string sCodigoMoneda, string sNumCredito, string sCodigoIngreso,
                                                    out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_GENERA_INGRESOS_PROD", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumCredito;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Ingreso", OracleDbType.Decimal)).Value = sCodigoIngreso;
            myCMD.Parameters.Add("C_GEN_ING_PROD", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }
        public DataSet CargaP_GENERA_COSTOS_PROD(string sCodigoEmpresa, string sCodigoMoneda, string sNumCredito, string sCodigoIngreso,
                                                    string sCodigoCosto, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_GENERA_COSTOS_PROD", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumCredito;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Ingreso", OracleDbType.Decimal)).Value = sCodigoIngreso;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Costo", OracleDbType.Decimal)).Value = sCodigoCosto;
            myCMD.Parameters.Add("C_GEN_COSTOS_PROD", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        /*OFICIAL CREDITO*/
        public Boolean GrabarP_GRABAR_OFICIAL_CREDITO(string sCodigoEmpresa, string sCodigoUsuarioOfi, string sCodigoUSuario, string sNumCredito, string sObservacion, string sObsEstCred, string sEstCred,
                                                        string sCalificaA, string sCalificaB, string sCalificaC, string sCalificaD, string sCalificaE, string sCodigoScore, DataSet dt,
                                                        string sCaliRiegoTitular, string sCaliRiegoConyuge, string sCompromisoCentRiesgo, string sCaliRiesgoGarante, string sCaliRiesgoGaraCony,
                                                        string sCompromisoCentRiesgoGara, string sCodigoGrupo, string sCodigoSucursal, string sCodigoAgencia, string sCodigoTerminal, string codigoException,
                                                        out string sPVError, out string sError)
        {
            Decimal sDecimal;
            string sPrimeraVez = "S";
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_GRABA_INFTEC_CAB";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cod_Usu_Oficre", OracleDbType.Decimal)).Value = sCodigoUsuarioOfi;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUSuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumCredito;
            myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2, 200)).Value = sObservacion;
            myCMD.Parameters.Add(new OracleParameter("Pv_Obs_EstadoCred", OracleDbType.NVarchar2, 200)).Value = sObsEstCred;
            myCMD.Parameters.Add(new OracleParameter("Pv_EstadoCred", OracleDbType.NVarchar2, 200)).Value = sEstCred;
            myCMD.Parameters.Add(new OracleParameter("PN_CALIFICA_A", OracleDbType.Decimal)).Value = sCalificaA;
            myCMD.Parameters.Add(new OracleParameter("PN_CALIFICA_B", OracleDbType.Decimal)).Value = sCalificaB;
            myCMD.Parameters.Add(new OracleParameter("PN_CALIFICA_C", OracleDbType.Decimal)).Value = sCalificaC;
            myCMD.Parameters.Add(new OracleParameter("PN_CALIFICA_D", OracleDbType.Decimal)).Value = sCalificaD;
            myCMD.Parameters.Add(new OracleParameter("PN_CALIFICA_E", OracleDbType.Decimal)).Value = sCalificaE;
            myCMD.Parameters.Add(new OracleParameter("PN_SCORE_CRED", OracleDbType.Decimal)).Value = sCodigoScore;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_excepcion", OracleDbType.Decimal)).Value = codigoException;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sPVError = Convert.ToString(paramter1.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter1.Value);
            if (r && sPVError.Trim().Length == 0)
            {
                for (int i = 0; i < dt.Tables["InformeTecnico5C"].Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_GRABA_INFTEC_5C";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumCredito;
                    myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_5C", OracleDbType.NVarchar2, 200)).Value = dt.Tables["InformeTecnico5C"].Rows[i]["PN_CODIGO_5C"].ToString();//CODIGO MODIFICADO
                    myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES", OracleDbType.NVarchar2, 200)).Value = dt.Tables["InformeTecnico5C"].Rows[i]["PV_OBSERVACIONES"].ToString();
                    OracleParameter paramter2 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                    paramter2.Direction = ParameterDirection.Output;
                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    sPVError = Convert.ToString(paramter2.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter2.Value);
                    if (!r || sPVError.Trim().Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                for (int i = 0; i < dt.Tables["InformeTecnicoScore"].Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_GRABA_INFTEC_SCRED";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumCredito;
                    myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_TIPO_ACREEDOR", OracleDbType.Decimal)).Value = dt.Tables["InformeTecnicoScore"].Rows[i]["PN_CODIGO_TIPO_ACREEDOR"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("PN_NUM_CREDITOS", OracleDbType.Decimal)).Value = dt.Tables["InformeTecnicoScore"].Rows[i]["PN_NUM_CREDITOS"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("PN_SALDO", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Tables["InformeTecnicoScore"].Rows[i]["PN_SALDO"].ToString(), out sDecimal) ? sDecimal : 0);
                    myCMD.Parameters.Add(new OracleParameter("PN_DEUDA", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Tables["InformeTecnicoScore"].Rows[i]["PN_DEUDA"].ToString().ToString(), out sDecimal) ? sDecimal : 0);
                    myCMD.Parameters.Add(new OracleParameter("PN_TIPO_DEUDA", OracleDbType.Decimal)).Value = dt.Tables["InformeTecnicoScore"].Rows[i]["PN_TIPO_DEUDA"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("PV_CALIFICACIN_ACT", OracleDbType.NVarchar2, 200)).Value = dt.Tables["InformeTecnicoScore"].Rows[i]["PV_CALIFICACIN_ACT"].ToString();
                    OracleParameter paramter3 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                    paramter3.Direction = ParameterDirection.Output;
                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    sPVError = Convert.ToString(paramter3.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter3.Value);
                    if (!r || sPVError.Trim().Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                for (int i = 0; i < dt.Tables["ListaExepciones"].Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_GUARDA_EXCEPCIONES_CREDITO";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUSuario;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_excepcion", OracleDbType.Decimal)).Value = dt.Tables["ListaExepciones"].Rows[i]["pn_codigo_excepcion"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = sNumCredito;
                    myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 500)).Value = dt.Tables["ListaExepciones"].Rows[i]["pv_observaciones"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pv_primera_vez", OracleDbType.NVarchar2, 5)).Value = sPrimeraVez;

                    OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                    paramterError.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

                    if (!r || sPVError.Trim().Length != 0 || sError.Trim().Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }

                    sPrimeraVez = "N";
                }


                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_EQUIFAX.P_GUARDA_CALI_EQUIFAX";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = sNumCredito;
                myCMD.Parameters.Add(new OracleParameter("pn_cali_riesgo_titular", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCaliRiegoTitular, out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("pn_cali_riesgo_cony_titular", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCaliRiegoConyuge, out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("pn_comp_central_titular", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCompromisoCentRiesgo, out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("pn_cali_riesgo_gara", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCaliRiesgoGarante, out sDecimal) ? sDecimal : 0); ;
                myCMD.Parameters.Add(new OracleParameter("pn_cali_riesgo_cony_gara", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCaliRiesgoGaraCony, out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("pn_comp_central_garante", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCompromisoCentRiesgoGara, out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUSuario;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_terminal", OracleDbType.NVarchar2, 200)).Value = sCodigoTerminal;

                OracleParameter paramterErrorBD = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterErrorBD.Direction = ParameterDirection.Output;


                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = Convert.ToString(paramterErrorBD.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterErrorBD.Value);

                if (!r || sPVError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_VALIDA_CREDITOS_LIQUIDACION";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_Numero_credito", OracleDbType.Decimal)).Value = sNumCredito;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_GRUPO", OracleDbType.Decimal)).Value = sCodigoGrupo;

                OracleParameter paramterErrorValida = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramterErrorValida.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = Convert.ToString(paramterErrorValida.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterErrorValida.Value);
                if (!r || sPVError.Trim().Length != 0)
                {
                    sPVError = "FLUJO_CAJA";
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }



                myTrans.Commit();
            }
            else
            {
                myTrans.Rollback();
            }
            cn.Close();
            return r;
        }



        public DataSet CargaP_GENERA_FLUJO_INGRESOS(string sCodigoEmpresa, string sCodigoMoneda, string sNumCredito, string sCodigoSocio, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_GENERA_FLUJO_INGRESOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumCredito;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add("C_GEN_FLUJO_PROD", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_TABLA_AMORT_CONT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }
        public DataSet CargaP_REGENERA_FLUJO_PRODUCCION(string sCodigoEmpresa, string sCodigoMoneda, string sNumCredito, string sCodigoSocio, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_REGENERA_FLUJO_PRODUCCION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumCredito;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add("C_GEN_FLUJO_PROD", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }
        public DataSet CargaP_CARGA_TABLA_ORIGINAL(string sCodigoEmpresa, string sNumCredito, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_CARGA_TABLA_ORIGINAL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumCredito;
            myCMD.Parameters.Add("C_TABLA_AMORT_CONT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }
        public Boolean GrabarP_GRABA_TABAMORT_FLUJOS(string sCodigoEmpresa, string sNumCredito, string sCantidadSolicitada, string sTotalCapital, DataTable dt, out string sPVError, out string sError)
        {
            Decimal sDecimal;
            Boolean r = true;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            sPVError = "";
            sError = "";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_GRABA_TABAMORT_FLUJOS";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_Orden", OracleDbType.Decimal)).Value = dt.Rows[i]["Pn_Orden"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pd_Fecha", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(dt.Rows[i]["Pd_Fecha"].ToString()));
                myCMD.Parameters.Add(new OracleParameter("Pn_Saldo", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["Pn_Saldo"].ToString(), out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("Pn_Capital", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["Pn_Capital"].ToString(), out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("Pn_Interes", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["Pn_Interes"].ToString(), out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("Pn_Rubros", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["Pn_Rubros"].ToString(), out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("Pn_Total", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["Pn_Total"].ToString(), out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumCredito;
                myCMD.Parameters.Add(new OracleParameter("Pn_Cantidad_Solicitada", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCantidadSolicitada, out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("Pn_Total_Capital", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sTotalCapital, out sDecimal) ? sDecimal : 0);
                OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Codigo_Error", OracleDbType.NVarchar2, 200);
                paramter2.Direction = ParameterDirection.Output;
                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                sPVError = Convert.ToString(paramter2.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter2.Value);
                if (!r && sPVError.Trim().Length != 0)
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
        public DataSet CargaP_CARGA_TABLA_MODIFICADA(string sCodigoEmpresa, string sNumCredito, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_CARGA_TABLA_MODIFICADA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumCredito;
            myCMD.Parameters.Add("C_TABLA_AMORT_MOD", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }
        public DataSet CargaP_APROB_CRED(string sCodigoEmpresa, string sCodigoSucursal, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_APROB_CRED", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add("C_CONSULTA_CRED", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }
        public Boolean GrabarP_ACTUALIZA_APROBCRED(string sCodigoEmpresa, string sCodigoSucursal, string sCodigoUsuario,
                                                   string sCodigoTerminal, DataTable dt, DataTable dtAC, 
                                                   string accion, string codigoBandeja, string codigoAgencia, out string sPV_Error, out string sError)
        {
            Boolean r = true;
            sPV_Error = "";
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            sError = "";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_ACTUALIZA_APROBCRED";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("Pn_numero_credito", OracleDbType.Decimal)).Value = dt.Rows[i]["Pn_numero_credito"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_estado_cred", OracleDbType.NVarchar2, 20)).Value = dt.Rows[i]["Pn_estado_cred"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

                OracleParameter paramterError = myCMD.Parameters.Add("pv_error ", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPV_Error = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

                if (!r || sError.Trim().Length != 0 || sPV_Error.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
            }

            if (dtAC != null)
            {
                for (int j = 0; j < dtAC.Rows.Count; j++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_ACTUALIZA_BANDEJA";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Numero_credito", OracleDbType.Decimal)).Value = dtAC.Rows[j]["Pn_Numero_credito"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Usuario_Bandeja", OracleDbType.Decimal)).Value = sCodigoUsuario;
                    myCMD.Parameters.Add(new OracleParameter("Pv_estado_cred", OracleDbType.NVarchar2, 10)).Value = dtAC.Rows[j]["Pv_estado_cred"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_estado_nuevo", OracleDbType.NVarchar2, 10)).Value = dtAC.Rows[j]["Pv_estado_nuevo"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_observaciones", OracleDbType.NVarchar2, 1000)).Value = dtAC.Rows[j]["Pv_observaciones"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_terminal", OracleDbType.NVarchar2, 100)).Value = sCodigoTerminal;

                    OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                    paramterError.Direction = ParameterDirection.Output;

                    myCMD.Parameters.Add(new OracleParameter("pd_fecha_tent_liquidacion", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(dtAC.Rows[j]["pd_fecha_tent_liquidacion"].ToString()).ToString("dd/MM/yyyy")));

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sPV_Error = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

                    if (!r || sPV_Error.Trim().Length != 0 || sError.Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }
            }

            if (dtAC != null)
            {
                for (int j = 0; j < dtAC.Rows.Count; j++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_BANDEJA_CREDITOS.P_GUARDA_CREDITOS_BANDEJA";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2, 200)).Value = accion;
                    myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = dtAC.Rows[j]["Pn_Numero_credito"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pv_codigo_bandeja", OracleDbType.NVarchar2, 200)).Value = codigoBandeja;
                    myCMD.Parameters.Add(new OracleParameter("pv_estado_cred_bandeja", OracleDbType.NVarchar2, 200)).Value = dtAC.Rows[j]["Pv_estado_nuevo"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 1000)).Value = dtAC.Rows[j]["Pv_observaciones"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = codigoAgencia;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                    myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2, 200)).Value = sCodigoTerminal;

                    OracleParameter paramterErrorBand = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                    paramterErrorBand.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sPV_Error = Convert.ToString(paramterErrorBand.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterErrorBand.Value);

                    if (!r || sPV_Error.Trim().Length != 0 || sError.Length != 0)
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

        public DataSet CargaTiposNotificaValor(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_TIPOS_NOTIFICACION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("C_DATOS_SOCIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            return dt;
        }

        public DataSet CargaP_DATOS_SOCIO(string sCodigoEmpresa, string sNumCredito, string sCodigoUsuario,
                                    out string sNotificacion, out string sEstadoNot, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_DATOS_SOCIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CREDITO", OracleDbType.Decimal)).Value = sNumCredito;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
            OracleParameter paramter1 = myCMD.Parameters.Add("PN_NOTIFICACION", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = myCMD.Parameters.Add("PN_ESTADO", OracleDbType.NVarchar2, 200);
            paramter2.Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DATOS_SOCIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_GARANTES_SOCIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_NOTIF_RECIBIDAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            sNotificacion = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            sEstadoNot = paramter2.Value.ToString();
            return dt;
        }
        public DataSet CargaP_NOTIF_PENDIENTES_RECIBIDAS(string sNumCredito, string sEstado, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_NOTIF_PENDIENTES_RECIBIDAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CREDITO", OracleDbType.Decimal)).Value = sNumCredito;
            myCMD.Parameters.Add(new OracleParameter("PN_ESTADO", OracleDbType.NVarchar2, 20)).Value = sEstado;
            myCMD.Parameters.Add("C_NOTIF_PENDIENTES_RECIBIDAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }
        public DataSet CargaP_BUSCA_PENDIENTES(string sCodigoSucursal, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_BUSCA_PENDIENTES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add("C_PENDIENTES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }
        public Boolean GrabarP_ELIMINA_NOTIFICACION(string sNumCredito, string sCodigoUsuario, string sNumNotificacion, string sCodigoEmpresa, string sCodUsuario, out string sPVError, out string sError)
        {
            Boolean r = true;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);

            myCMD = new OracleCommand();
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_ELIMINA_NOTIFICACION";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CREDITO", OracleDbType.Decimal)).Value = sNumCredito;
            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_NOTIFICACION", OracleDbType.Decimal)).Value = sNumNotificacion;
            myCMD.Parameters.Add(new OracleParameter("PN_USUARIO_ELIMINA", OracleDbType.Decimal)).Value = sCodUsuario;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR ", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            //Boolean r = GrabarActualizarEliminar(myCMD, out sError);
            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramter1.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter1.Value);

            if (!r || sPVError.Trim().Length != 0 || sError.Length != 0)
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
            //return r;
        }
        public Boolean GrabarP_GRABAR_NOTIFICACION(string sNumCredito, string sCodigoEmpresa, string sValor, string sObservaciones, string sCodigoUsuario,
                                        string sCapitalMora, string sValorMora, string sDiasMora, string sEstado, string sTipoNot, string sFechaCompPago, out string sNumNotif, out string sPVError, out string sError)
        {
            Decimal sDecimal;

            Boolean r = true;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);

            myCMD = new OracleCommand();
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_GRABAR_NOTIFICACION";
            myCMD.CommandType = CommandType.StoredProcedure;

            //OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_GRABAR_NOTIFICACION", cn);
            //myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CREDITO", OracleDbType.Decimal)).Value = sNumCredito;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_NOTIFICA", OracleDbType.NVarchar2, 200)).Value = sTipoNot;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_VALOR", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sValor, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("PN_OBSERVACIONES_E", OracleDbType.NVarchar2, 500)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("PN_CAPITAL_MORA", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCapitalMora, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("PN_VALOR_MORA", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sValorMora, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("PN_DIAS_MORA", OracleDbType.Decimal)).Value = sDiasMora;
            myCMD.Parameters.Add(new OracleParameter("PN_ESTADO", OracleDbType.NVarchar2, 200)).Value = sEstado;
            myCMD.Parameters.Add(new OracleParameter("PN_FECHACOMP_PAGO", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaCompPago).ToString("dd/MM/yyyy")));

            OracleParameter paramter2 = myCMD.Parameters.Add("PN_NUMERO_NOTIFICACION", OracleDbType.Decimal);
            paramter2.Direction = ParameterDirection.Output;

            OracleParameter paramter3 = myCMD.Parameters.Add("PV_ERROR ", OracleDbType.NVarchar2, 200);
            paramter3.Direction = ParameterDirection.Output;

            //r = GrabarActualizarEliminar(myCMD, out sError);

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sNumNotif = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            sPVError = Convert.ToString(paramter3.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter3.Value);

            if (!r || sPVError.Trim().Length != 0 || sError.Length != 0)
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
            // return r;
        }



        public DataSet CargaP_CONFIRMA_NOTIFICACIONES(string sCodigoEmpresa, string sCodigoSucursal, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_CONFIRMA_NOTIFICACIONES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add("C_CONFIRMA_NOTIF", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }
        public Boolean GrabarP_ACTUALIZA_CONFIRM_NOTIF(DataTable dt, string sCodigoUsuario, out string sPVError, out string sError)
        {
            Boolean r = true;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            sPVError = "";
            sError = "";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_ACTUALIZA_CONFIRM_NOTIF";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CREDITO", OracleDbType.Decimal)).Value = dt.Rows[i]["PN_NUMERO_CREDITO"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_NOTIFICACION", OracleDbType.Decimal)).Value = dt.Rows[i]["PN_NUMERO_NOTIFICACION"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PN_ESTADO", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["PN_ESTADO"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PD_FECHA_COMP_PAGO", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(dt.Rows[i]["PD_FECHA_COMP_PAGO"].ToString()));
                myCMD.Parameters.Add(new OracleParameter("PN_OBSERVACIONES_E", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["PN_OBSERVACIONES_E"].ToString();
                OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
                paramter2.Direction = ParameterDirection.Output;
                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                sPVError = Convert.ToString(paramter2.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter2.Value);
                if (!r && sPVError.Trim().Length != 0)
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
        public DataSet CargaP_INSTRUCCIONES(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_SOCIOS.P_INSTRUCCIONES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("C_INSTRUCCIONES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }
        public DataSet CargaP_PROFESIONES(string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_SOCIOS.P_PROFESIONES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("C_PROFESIONES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }
        public DataSet CargaSocioP_SECTOR_ACTIVIDAD(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_SOCIOS.P_SECTOR_ACTIVIDAD", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("C_SECTOR_ACTIVIDAD", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargaDominiosEmail(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_DOMINIOS_CORREO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("C_DOMINIOS_CORREO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }


        /********************************************************************************************
         * ***************************CODIGO AGREGADO**************************************************/

        /*SEGUNDO NIVEL*/
        public DataSet CargarSocioP_SUBSECTOR_ACTIVIDAD(string sCodSect, out string sError)
        {//ingresosocios.aspx
            OracleCommand myCMD = new OracleCommand("pk_solicitud_socios.p_subsector_actividad", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_codigo_sector", OracleDbType.NVarchar2, 200)).Value = sCodSect;
            myCMD.Parameters.Add("c_subsector_actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet r = DevolverDataSet(myCMD, out sError);
            return r;
        }

        /*TERCER NIVEL*/
        public DataSet CargarSocioP_INDUSTRIA_NIVEL_ACTIVIDAD(string sCodSubSect, out string sError)
        {//ingresosocios.aspx
            OracleCommand myCMD = new OracleCommand("pk_solicitud_socios.p_industria_nivel_actividad", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_codigo_subsector", OracleDbType.NVarchar2, 200)).Value = sCodSubSect;
            myCMD.Parameters.Add("c_industria_nivel_actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet r = DevolverDataSet(myCMD, out sError);
            return r;
        }
        /*********************************************************************************************************************/

        public DataSet CargarDatosBienPrincipal(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_SOCIOS.P_SOCIOS_TIPOS_BIENES_PRIN", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("C_SOCIOS_TIPOS_BIENES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }
        public DataSet CargarDatosBien(string sCodigoBienP, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_SOCIOS.P_SOCIOS_TIPOS_BIENES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_BIEN", OracleDbType.Decimal)).Value = sCodigoBienP;
            myCMD.Parameters.Add("C_SOCIOS_TIPOS_BIENES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }
        public DataSet CargarDatosLugares(string sFiltro, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_SOCIOS.P_LUGARES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pv_Filtro", OracleDbType.NVarchar2, 200)).Value = sFiltro;
            myCMD.Parameters.Add("C_LUGARES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }
        public DataSet CargarDatosLugaresXCodigo(string sFiltro, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_SOCIOS.P_BUSCA_LUG_CODIGO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_lugar", OracleDbType.NVarchar2, 200)).Value = sFiltro;
            myCMD.Parameters.Add("C_LUGARES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }


        //*****ELIMINAR***
        public Boolean GrabarP_ACTUALIZA_GAR_FIDUCIARIAS(DataTable dt, DataTable dH, string sCodigoSocio, string sCodigoEmpresa,
                                                        string sGarantes, string sHipotecas, string sFirmasSol, string sCertificado,
                                                        string sGrupo, string sCerVal, string sCerFecha, string sNumCredito, out string sPVError, out string sError)
        {
            Boolean r = true;
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            sPVError = "";
            sError = "";
            string sCodSecuencia = "";

            myCMD = new OracleCommand();
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_SOLICITUD_SOCIOS.P_ACTUALIZA_CRED_GARANTIAS";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Garantes_Checked", OracleDbType.Decimal)).Value = sGarantes;
            myCMD.Parameters.Add(new OracleParameter("Pn_Hipoteca_Checked", OracleDbType.Decimal)).Value = sHipotecas;
            myCMD.Parameters.Add(new OracleParameter("Pn_FirmasSol_Checked", OracleDbType.Decimal)).Value = sFirmasSol;
            myCMD.Parameters.Add(new OracleParameter("Pn_Certif_Checked", OracleDbType.Decimal)).Value = sCertificado;
            myCMD.Parameters.Add(new OracleParameter("Pn_Grupo_Checked", OracleDbType.Decimal)).Value = sGrupo;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cerval", OracleDbType.Decimal)).Value = sCerVal;
            myCMD.Parameters.Add(new OracleParameter("Pd_Cerfv", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sCerFecha).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Credito", OracleDbType.NVarchar2, 200)).Value = sNumCredito;

            OracleParameter paramter4 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
            paramter4.Direction = ParameterDirection.Output;
            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramter4.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter4.Value);
            if (!r || sPVError.Trim().Length != 0 || sError.Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_SOLICITUD_SOCIOS.P_ACTUALIZA_GAR_FIDUCIARIAS";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Id", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["Numero_Id"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Nombres", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["Nombres"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Apellidos", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["Apellidos"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Codigo_Grupo", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["Codigo_Grupo"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Estado", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["Estado"].ToString();
                OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Num_Formaliza", OracleDbType.NVarchar2, 200);
                paramter1.Direction = ParameterDirection.InputOutput;
                paramter1.Value = sCodSecuencia;
                myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Credito", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["Pv_Numero_Credito"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_Num_registro_garF", OracleDbType.Decimal)).Value = i + 1;
                OracleParameter paramter2 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                paramter2.Direction = ParameterDirection.Output;
                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                sCodSecuencia = paramter1.Value.ToString();
                sPVError = Convert.ToString(paramter2.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter2.Value);
                if (!r || sPVError.Trim().Length != 0 || sError.Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
            }
            sCodSecuencia = "";
            for (int i = 0; i < dH.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_SOLICITUD_SOCIOS.P_ACTUALIZA_GAR_REALES";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pv_Codigo_Principal", OracleDbType.NVarchar2, 200)).Value = dH.Rows[i]["codigo_Principal"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Codigo_Bien", OracleDbType.NVarchar2, 200)).Value = dH.Rows[i]["codigo_Bien"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Gara_Descrip", OracleDbType.NVarchar2, 200)).Value = dH.Rows[i]["descrip"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Gara_Avaluo", OracleDbType.NVarchar2, 200)).Value = dH.Rows[i]["avaluo"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Gara_Fecha_Cons", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(dH.Rows[i]["fecha_cons"].ToString()));
                myCMD.Parameters.Add(new OracleParameter("Pv_Gara_Fecha_Cad", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(dH.Rows[i]["fecha_cad"].ToString()));
                myCMD.Parameters.Add(new OracleParameter("Pv_Num_Documento_Gara", OracleDbType.NVarchar2, 200)).Value = dH.Rows[i]["num_documento"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Credito", OracleDbType.NVarchar2, 200)).Value = dH.Rows[i]["num_credito"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PV_APELLIDOS_DUENIO", OracleDbType.NVarchar2, 200)).Value = dH.Rows[i]["apellidos_duenio"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PV_NOMBRES_DUENIO", OracleDbType.NVarchar2, 200)).Value = dH.Rows[i]["nombres_duenio"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PV_NUM_ID", OracleDbType.NVarchar2, 200)).Value = dH.Rows[i]["num_id"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PV_NUM_ARCH", OracleDbType.NVarchar2, 200)).Value = dH.Rows[i]["num_arch"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PV_FEC_SIS", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(dH.Rows[i]["fecha_actualizacion"].ToString()));
                myCMD.Parameters.Add(new OracleParameter("Pn_Num_registro_garR", OracleDbType.Decimal)).Value = i + 1;
                myCMD.Parameters.Add(new OracleParameter("Pn_GARA_AVALUO_COMERCIAL", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dH.Rows[i]["gara_avaluo_comercial"].ToString(), out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("Pn_GARA_AVALUO_CATASTRAL", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dH.Rows[i]["gara_avaluo_catastral"].ToString(), out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("PV_GARA_LUGAR_DIRECCION", OracleDbType.NVarchar2, 100)).Value = dH.Rows[i]["gara_lugar_direccion"].ToString();

                OracleParameter paramter1 = myCMD.Parameters.Add("PV_NUM_FORMALIZA", OracleDbType.NVarchar2, 200);
                paramter1.Direction = ParameterDirection.InputOutput;
                paramter1.Value = sCodSecuencia;

                OracleParameter paramter2 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                paramter2.Direction = ParameterDirection.Output;
                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                sCodSecuencia = paramter1.Value.ToString();
                sPVError = Convert.ToString(paramter2.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter2.Value);
                if (!r || sPVError.Trim().Length != 0 || sError.Length != 0)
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

        public Boolean GrabarP_GRABA_DATOS_GARANTES(string sCodigoSocio, string sID, string sCodigoEmpresa, string sSexo, string sProfesion, string sOcupacion,
                                                    string sInstruccion, string sLugarNacimiento, string sFechaNacimiento, string sCodigoIdentificacion, string sNumIdentificacion,
                                                    string sNombres, string sApellidos, string sEstadoCivil, string sIngresos, string sNumRegDat,
                                                    string sSexoConyu, string sProfesionConyu, string sOcupacionConyu, string sSubCodOcu, string sCodDesNivInd, string sInstruccionConyu, string sLugarNacimientoConyu,
                                                    string sFechaNacimientoConyu, string sCodigoIdentificacionConyu, string sIDConyu, string sNombresConyu,
                                                    string sApellidosConyu, string sIngresosConyu, string slugarTrabajoConyu,
                                                    DataSet dt, string sCodigoSocioGarante,
                                                    out string sPVError, out string sError)
        {
            Boolean r = true;
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);

            myCMD = new OracleCommand();
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_GARANTES.P_ACTUALIZA_GARANTES_DATOS";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pv_Id", OracleDbType.NVarchar2, 200)).Value = sID;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pv_gara_sexo", OracleDbType.NVarchar2, 200)).Value = sSexo;
            myCMD.Parameters.Add(new OracleParameter("Pv_codigo_profesion", OracleDbType.Decimal)).Value = sProfesion;
            myCMD.Parameters.Add(new OracleParameter("Pv_codigo_ocupacion", OracleDbType.NVarchar2, 200)).Value = sOcupacion;
            myCMD.Parameters.Add(new OracleParameter("Pv_codigo_instruccion", OracleDbType.Decimal)).Value = sInstruccion;
            myCMD.Parameters.Add(new OracleParameter("Pv_gara_lugnaci", OracleDbType.NVarchar2, 200)).Value = sLugarNacimiento;
            myCMD.Parameters.Add(new OracleParameter("Pv_gara_fecnaci", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaNacimiento).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pv_codigo_identificacion", OracleDbType.NVarchar2, 200)).Value = sCodigoIdentificacion;
            myCMD.Parameters.Add(new OracleParameter("Pv_codigoNumero_ID", OracleDbType.NVarchar2, 200)).Value = sNumIdentificacion;
            myCMD.Parameters.Add(new OracleParameter("Pv_gara_nombres", OracleDbType.NVarchar2, 200)).Value = sNombres;
            myCMD.Parameters.Add(new OracleParameter("Pv_gara_apellidos", OracleDbType.NVarchar2, 200)).Value = sApellidos;
            myCMD.Parameters.Add(new OracleParameter("Pv_codigo_estado_civil", OracleDbType.Decimal)).Value = sEstadoCivil;
            myCMD.Parameters.Add(new OracleParameter("Pv_ingresos_garante", OracleDbType.Decimal)).Value = sIngresos;
            myCMD.Parameters.Add(new OracleParameter("Pn_Num_registro_dat", OracleDbType.Decimal)).Value = sNumRegDat;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocioGarante", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCodigoSocioGarante, out sDecimal) ? sDecimal : 0);

            OracleParameter paramter = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
            paramter.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramter.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter.Value);
            if (!r || sPVError.Trim().Length != 0 || sError.Length != 0)
            {
                if (sError.Length != 0)
                {
                    sError = "DATOS GENERALES " + sError;
                }
                if (sPVError.Length != 0)
                {
                    sPVError = "DATOS GENRALES " + sPVError;
                }

                myTrans.Rollback();
                cn.Close();
                return r;
            }

            for (int i = 0; i < dt.Tables["direcciones"].Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_GARANTES.P_ACTUALIZA_GARANTES_DIR";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pv_Id", OracleDbType.NVarchar2, 20)).Value = sID;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pv_gara_lugar_dir", OracleDbType.NVarchar2, 200)).Value = dt.Tables["direcciones"].Rows[i]["Pv_gara_lugar_dir"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_gara_calle_prin", OracleDbType.NVarchar2, 200)).Value = dt.Tables["direcciones"].Rows[i]["Pv_gara_calle_prin"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_gara_calle_secu", OracleDbType.NVarchar2, 200)).Value = dt.Tables["direcciones"].Rows[i]["Pv_gara_calle_secu"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_gara_numerocasa", OracleDbType.NVarchar2, 200)).Value = dt.Tables["direcciones"].Rows[i]["Pv_gara_numerocasa"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_gara_sector", OracleDbType.NVarchar2, 200)).Value = dt.Tables["direcciones"].Rows[i]["Pv_gara_sector"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_gara_telefonos", OracleDbType.NVarchar2, 200)).Value = dt.Tables["direcciones"].Rows[i]["Pv_gara_telefonos"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_codigo_residencia", OracleDbType.NVarchar2, 200)).Value = dt.Tables["direcciones"].Rows[i]["Pv_codigo_residencia"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_fecha_ingreso", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(dt.Tables["direcciones"].Rows[i]["Pv_fecha_ingreso"].ToString()));
                myCMD.Parameters.Add(new OracleParameter("Pn_tiempo_residencia", OracleDbType.Decimal)).Value = dt.Tables["direcciones"].Rows[i]["Pv_tiempo_residencia"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_tipo_tiempo", OracleDbType.NVarchar2, 200)).Value = dt.Tables["direcciones"].Rows[i]["Pv_tipo_tiempo"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_Num_registro_dir", OracleDbType.Decimal)).Value = i + 1;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocioGarante", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCodigoSocioGarante, out sDecimal) ? sDecimal : 0);

                OracleParameter paramter1 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                paramter1.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                sPVError = Convert.ToString(paramter1.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter1.Value);
                if (!r || sPVError.Trim().Length != 0 || sError.Length != 0)
                {
                    if (sError.Length != 0)
                    {
                        sError = "DIRECCIÓN GARANTE " + sError;
                    }
                    if (sPVError.Length != 0)
                    {
                        sPVError = "DIRECCIÓN GARANTE " + sPVError;
                    }

                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
            }

            /*************************************************************************************************************************************************
             * *******************************************CODIGO MODIFICADO*************************************************************************************/
            for (int i = 0; i < dt.Tables["trabajo_prin"].Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_GARANTES.P_ACTUALIZA_GARANTES_TRAB_PRIN";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.NVarchar2, 20)).Value = sCodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pv_TiempoActTrabajo", OracleDbType.Decimal)).Value = dt.Tables["trabajo_prin"].Rows[i]["Pv_TiempoActTrabajo"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Actividad", OracleDbType.NVarchar2, 200)).Value = dt.Tables["trabajo_prin"].Rows[i]["Pv_Actividad"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Direccion", OracleDbType.NVarchar2, 200)).Value = dt.Tables["trabajo_prin"].Rows[i]["Pv_Direccion"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Telefono", OracleDbType.NVarchar2, 200)).Value = dt.Tables["trabajo_prin"].Rows[i]["Pv_Telefono"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Cargo", OracleDbType.NVarchar2, 200)).Value = dt.Tables["trabajo_prin"].Rows[i]["Pv_Cargo"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_FechaIngresoTrab", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(dt.Tables["trabajo_prin"].Rows[i]["Pv_FechaIngresoTrab"].ToString()));
                myCMD.Parameters.Add(new OracleParameter("Pv_RazonSocial", OracleDbType.NVarchar2, 200)).Value = dt.Tables["trabajo_prin"].Rows[i]["Pv_RazonSocial"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_TipoTiempo", OracleDbType.NVarchar2, 200)).Value = dt.Tables["trabajo_prin"].Rows[i]["Pv_TipoTiempo"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2, 200)).Value = dt.Tables["trabajo_prin"].Rows[i]["Pv_Observaciones"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Id", OracleDbType.NVarchar2, 200)).Value = sID;
                myCMD.Parameters.Add(new OracleParameter("Pv_Codigo_Sector", OracleDbType.NVarchar2, 200)).Value = dt.Tables["trabajo_prin"].Rows[i]["Pv_Codigo_Sector"].ToString();//CODIGO AGREGADO
                myCMD.Parameters.Add(new OracleParameter("Pv_Codigo_SubSector", OracleDbType.NVarchar2, 200)).Value = dt.Tables["trabajo_prin"].Rows[i]["Pv_Codigo_SubSector"].ToString();//CODIGO AGREGADO
                myCMD.Parameters.Add(new OracleParameter("Pv_Codigo_industria1", OracleDbType.NVarchar2, 200)).Value = dt.Tables["trabajo_prin"].Rows[i]["Pv_Codigo_industria1"].ToString();//CODIGO AGREGADO
                myCMD.Parameters.Add(new OracleParameter("Pn_Num_registro", OracleDbType.Decimal)).Value = i + 1;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocioGarante", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCodigoSocioGarante, out sDecimal) ? sDecimal : 0);

                OracleParameter paramter1 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                paramter1.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = Convert.ToString(paramter1.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter1.Value);

                if (!r || sPVError.Trim().Length != 0 || sError.Length != 0)
                {
                    if (sError.Length != 0)
                    {
                        sError = "TRABAJO PRINCIPAL GARANTE " + sError;
                    }
                    if (sPVError.Length != 0)
                    {
                        sPVError = "TRABAJO PRINCIPAL GARANTE " + sPVError;
                    }
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
            }
            /**************************************************************************************************************************************************
             * ************************************************************************************************************************************************/

            for (int i = 0; i < dt.Tables["trabajo_secu"].Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_GARANTES.P_ACTUALIZA_GARANTES_TRAB_SECU";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pv_TiempoActTrabajo", OracleDbType.Decimal)).Value = dt.Tables["trabajo_secu"].Rows[i]["Pv_TiempoActTrabajo"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Actividad", OracleDbType.NVarchar2, 200)).Value = dt.Tables["trabajo_secu"].Rows[i]["Pv_Actividad"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Direccion", OracleDbType.NVarchar2, 200)).Value = dt.Tables["trabajo_secu"].Rows[i]["Pv_Direccion"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Telefono", OracleDbType.NVarchar2, 200)).Value = dt.Tables["trabajo_secu"].Rows[i]["Pv_Telefono"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Cargo", OracleDbType.NVarchar2, 200)).Value = dt.Tables["trabajo_secu"].Rows[i]["Pv_Cargo"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_RazonSocial", OracleDbType.NVarchar2, 200)).Value = dt.Tables["trabajo_secu"].Rows[i]["Pv_RazonSocial"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_TipoTiempo", OracleDbType.NVarchar2, 200)).Value = dt.Tables["trabajo_secu"].Rows[i]["Pv_TipoTiempo"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2, 200)).Value = dt.Tables["trabajo_secu"].Rows[i]["Pv_Observaciones"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_FechaIngresoTrab", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(dt.Tables["trabajo_secu"].Rows[i]["Pv_FechaIngresoTrab"].ToString()));
                myCMD.Parameters.Add(new OracleParameter("Pv_Id", OracleDbType.NVarchar2, 200)).Value = sID;
                myCMD.Parameters.Add(new OracleParameter("Pn_Num_registro", OracleDbType.Decimal)).Value = i + 1;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocioGarante", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCodigoSocioGarante, out sDecimal) ? sDecimal : 0);

                OracleParameter paramter1 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                paramter1.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                sPVError = Convert.ToString(paramter1.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter1.Value);
                if (!r || sPVError.Trim().Length != 0 || sError.Length != 0)
                {
                    if (sError.Length != 0)
                    {
                        sError = "TRABAJO SECUNDARIO GARANTE " + sError;
                    }
                    if (sPVError.Length != 0)
                    {
                        sPVError = "TRABAJO SECUNDARIO GARANTE " + sPVError;
                    }
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
            }


            for (int i = 0; i < dt.Tables["bienes_gar"].Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_GARANTES.P_ACTUALIZA_GARANTES_BIENES";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.NVarchar2, 20)).Value = sCodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pv_Id", OracleDbType.NVarchar2, 200)).Value = sID;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pv_Codigo_Principal", OracleDbType.Decimal)).Value = dt.Tables["bienes_gar"].Rows[i]["Pv_Codigo_Principal"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Codigo_Bien", OracleDbType.NVarchar2, 200)).Value = dt.Tables["bienes_gar"].Rows[i]["Pv_Codigo_Bien"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Descripcion", OracleDbType.NVarchar2, 200)).Value = dt.Tables["bienes_gar"].Rows[i]["Pv_Descripcion"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Avaluo", OracleDbType.NVarchar2, 200)).Value = dt.Tables["bienes_gar"].Rows[i]["Pv_Avaluo"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Prohibido", OracleDbType.NVarchar2, 200)).Value = dt.Tables["bienes_gar"].Rows[i]["Pv_Prohibido"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Prendado", OracleDbType.NVarchar2, 200)).Value = dt.Tables["bienes_gar"].Rows[i]["Pv_Prendado"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Hipotecado", OracleDbType.NVarchar2, 200)).Value = dt.Tables["bienes_gar"].Rows[i]["Pv_Hipotecado"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Num_Credito", OracleDbType.NVarchar2, 200)).Value = dt.Tables["bienes_gar"].Rows[i]["Pv_Num_Credito"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2, 200)).Value = dt.Tables["bienes_gar"].Rows[i]["Pv_Observaciones"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_Num_registro_bien", OracleDbType.Decimal)).Value = i + 1;
                OracleParameter paramter1 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                paramter1.Direction = ParameterDirection.Output;
                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                sPVError = Convert.ToString(paramter1.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter1.Value);
                if (!r || sPVError.Trim().Length != 0 || sError.Length != 0)
                {
                    if (sError.Length != 0)
                    {
                        sError = "BIENES  GARANTE " + sError;
                    }
                    if (sPVError.Length != 0)
                    {
                        sPVError = "BIENES GARANTE " + sPVError;
                    }
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
            }
            /*************************************************************************************************************************************************
             * ************************************CODIGO MODIFICADO******************************************************************************************/
            if (sEstadoCivil == "1" || sEstadoCivil == "5") // ESTADO CIVIL=1 CASADO     ESATDO CIVIL=5 UNION LIBRE
            {

                if (sIDConyu.Trim().Length > 0)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_GARANTES.P_ACT_GARANTES_CONY_DATOS";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Id", OracleDbType.NVarchar2, 20)).Value = sID;
                    myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cony_Gara_Sexo", OracleDbType.NVarchar2, 200)).Value = sSexoConyu;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Codigo_Profesion", OracleDbType.NVarchar2, 200)).Value = sProfesionConyu;

                    myCMD.Parameters.Add(new OracleParameter("Pv_codigo_ocupacion_prin", OracleDbType.NVarchar2, 200)).Value = sOcupacionConyu;//CODIGO AGREGADO
                    myCMD.Parameters.Add(new OracleParameter("Pv_codigo_destino_det", OracleDbType.NVarchar2, 200)).Value = sCodDesNivInd; //CODIGO AGREGADO
                    myCMD.Parameters.Add(new OracleParameter("Pv_Codigo_Ocupacion", OracleDbType.NVarchar2, 200)).Value = sSubCodOcu;//CODIGO AGREGADO

                    myCMD.Parameters.Add(new OracleParameter("Pv_Codigo_Instruccion", OracleDbType.NVarchar2, 200)).Value = sInstruccionConyu;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cony_Gara_Lugnaci", OracleDbType.NVarchar2, 200)).Value = sLugarNacimientoConyu;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cony_Gara_Fecnaci", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaNacimientoConyu).ToString("dd/MM/yyyy")));
                    myCMD.Parameters.Add(new OracleParameter("Pv_Codigo_Identificacion", OracleDbType.NVarchar2, 200)).Value = sCodigoIdentificacionConyu;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Codigo_Numero_Id", OracleDbType.NVarchar2, 200)).Value = sIDConyu;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cony_Gara_Nombres", OracleDbType.NVarchar2, 200)).Value = sNombresConyu;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cony_Gara_Apellidos", OracleDbType.NVarchar2, 200)).Value = sApellidosConyu;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Ingresos_Conyuge", OracleDbType.NVarchar2, 200)).Value = sIngresosConyu;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Lugtracon", OracleDbType.NVarchar2, 200)).Value = slugarTrabajoConyu;
                    myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocioGarante", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCodigoSocioGarante, out sDecimal) ? sDecimal : 0);

                    OracleParameter paramter2 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                    paramter2.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sPVError = Convert.ToString(paramter2.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter2.Value);
                    if (!r || sPVError.Trim().Length != 0 || sError.Length != 0)
                    {
                        if (sError.Length != 0)
                        {
                            sError = "GARANTE DATOS GENERALES CONYUGUE " + sError;
                        }
                        if (sPVError.Length != 0)
                        {
                            sPVError = "GARANTE DATOS GENERALES CONYUGUE " + sPVError;
                        }

                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }

                    for (int i = 0; i < dt.Tables["direcciones_conyu"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_GARANTES.P_ACT_GARANTES_CONY_DIR";
                        myCMD.CommandType = CommandType.StoredProcedure;
                        myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;
                        myCMD.Parameters.Add(new OracleParameter("Pv_Id", OracleDbType.NVarchar2, 20)).Value = sID;
                        myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("Pv_Cony_Gara_Lugar_Dir", OracleDbType.NVarchar2, 200)).Value = dt.Tables["direcciones_conyu"].Rows[i]["Pv_Cony_Gara_Lugar_Dir"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_Cony_Gara_Calle_Prin", OracleDbType.NVarchar2, 200)).Value = dt.Tables["direcciones_conyu"].Rows[i]["pv_Cony_Gara_Calle_Prin"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pv_Cony_Gara_Calle_Secu", OracleDbType.NVarchar2, 200)).Value = dt.Tables["direcciones_conyu"].Rows[i]["Pv_Cony_Gara_Calle_Secu"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pv_Cony_Gara_Numerocasa", OracleDbType.NVarchar2, 200)).Value = dt.Tables["direcciones_conyu"].Rows[i]["Pv_Cony_Gara_Numerocasa"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pv_Cony_Gara_Sector", OracleDbType.NVarchar2, 200)).Value = dt.Tables["direcciones_conyu"].Rows[i]["Pv_Cony_Gara_Sector"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pv_Cony_Gara_Telefonos", OracleDbType.NVarchar2, 200)).Value = dt.Tables["direcciones_conyu"].Rows[i]["Pv_Cony_Gara_Telefonos"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pv_Codigo_Residencia", OracleDbType.NVarchar2, 200)).Value = dt.Tables["direcciones_conyu"].Rows[i]["Pv_Codigo_Residencia"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pv_Fecha_Ingreso", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(dt.Tables["direcciones_conyu"].Rows[i]["Pv_Fecha_Ingreso"].ToString()));
                        myCMD.Parameters.Add(new OracleParameter("Pv_Tiempo_Residencia", OracleDbType.NVarchar2, 200)).Value = dt.Tables["direcciones_conyu"].Rows[i]["Pv_Tiempo_Residencia"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pv_Tipo_Tiempo", OracleDbType.NVarchar2, 200)).Value = dt.Tables["direcciones_conyu"].Rows[i]["Pv_Tipo_Tiempo"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_Num_registro_DirCC", OracleDbType.Decimal)).Value = i + 1;
                        myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocioGarante", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCodigoSocioGarante, out sDecimal) ? sDecimal : 0);

                        OracleParameter paramter1 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                        paramter1.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = Convert.ToString(paramter1.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter1.Value);

                        if (!r || sPVError.Trim().Length != 0 || sError.Length != 0)
                        {
                            if (sError.Length != 0)
                            {
                                sError = "GARANTE DIRECCIÓN CONYUGUE " + sError;
                            }
                            if (sPVError.Length != 0)
                            {
                                sPVError = "GARANTE DIRECCIÓN CONYUGUE " + sPVError;
                            }
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                }
            }
            myTrans.Commit();
            cn.Close();
            return r;
        }

        public Boolean P_ELIMINAR_SOLICITUD_CREDITO(string sCodEmpresa, string sCodSucursal, string sCodAgencia, string sCodMoneda, string sCodUsuario, string sCodCredito, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_solicitud_credito.P_ELIMINAR_SOLICITUD_CREDITO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = sCodSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Agencia", OracleDbType.Decimal)).Value = sCodAgencia;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sCodCredito;
            OracleParameter paramter = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
            paramter.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminar(myCMD, out sError);
            sPVError = Convert.ToString(paramter.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter.Value);
            return r;
        }


        //**********************************************************************************************************************
        //**********************************************************************************************************************
        //********************************************CONSULTAS PARA IMPRESIONES************************************************
        //**********************************************************************************************************************
        //***************************************************JCH. 2013**********************************************************
        //**********************************************************************************************************************

        public DataSet p_imp_socio_garante(string sCodEmp, string sCredNo, string sCodCli, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_solicitud_credito.p_imp_socio_garante", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codemp", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_creno", OracleDbType.Decimal)).Value = sCredNo;
            myCMD.Parameters.Add(new OracleParameter("pn_cli", OracleDbType.Decimal)).Value = sCodCli;
            myCMD.Parameters.Add("c_datos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet p_imp_situacion_familiar(string sCodEmp, string sCredNo, string sCodCli, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_solicitud_credito.p_imp_situacion_familiar", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codemp", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_creno", OracleDbType.Decimal)).Value = sCredNo;
            myCMD.Parameters.Add(new OracleParameter("pn_cli", OracleDbType.Decimal)).Value = sCodCli;
            myCMD.Parameters.Add("c_activos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_pasivos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_ingresos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_egresos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_flujo_caja", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_red_relaciones", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_dat_socio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }


        public DataSet p_imp_info_tecnico(string sCodEmp, string sCredNo, string sCodCli, string sActFin, out string sNumCredout,
            out string sRubrsTot, out string sRubFlat, out string sRubDisTab, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_solicitud_credito.p_imp_info_tecnico", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codemp", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_creno", OracleDbType.Decimal)).Value = sCredNo;
            myCMD.Parameters.Add(new OracleParameter("pn_cli", OracleDbType.Decimal)).Value = sCodCli;
            myCMD.Parameters.Add(new OracleParameter("pn_act_finan", OracleDbType.Decimal)).Value = sActFin;
            myCMD.Parameters.Add("c_datos0", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BASE_CRED", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_datos2", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_datos3", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_amortiza", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            OracleParameter paramter0 = myCMD.Parameters.Add("pv_numero", OracleDbType.NVarchar2, 200);
            paramter0.Direction = ParameterDirection.Output;
            OracleParameter paramter1 = myCMD.Parameters.Add("PV_RUBROS", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = myCMD.Parameters.Add("PV_RU_FA", OracleDbType.NVarchar2, 200);
            paramter2.Direction = ParameterDirection.Output;
            OracleParameter paramter3 = myCMD.Parameters.Add("PV_GASTOS", OracleDbType.NVarchar2, 200);
            paramter3.Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_GARAN_FIDU", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_GARAN_REAL", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DATOS1", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DATOS4", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DATOS_OBSERVACIONES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CALIFICACIONES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_ACREEDOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sNumCredout = Convert.ToString(paramter0.Value);
            sRubrsTot = Convert.ToString(paramter1.Value);
            sRubFlat = Convert.ToString(paramter2.Value);
            sRubDisTab = Convert.ToString(paramter3.Value);

            return ds;
        }

        public DataSet p_imp_liquidacion(string sCodEmp, string sCredNo, string sCodCli, out string sNomUsu, out string sNumeroC, out string sPeriod,
            out string sCuenta, out string sCapitali, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_solicitud_credito.p_imp_liquidacion", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codemp", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_creno", OracleDbType.Decimal)).Value = sCredNo;
            myCMD.Parameters.Add(new OracleParameter("pn_cli", OracleDbType.Decimal)).Value = sCodCli;
            OracleParameter paramter0 = myCMD.Parameters.Add("pv_usu", OracleDbType.NVarchar2, 200);
            paramter0.Direction = ParameterDirection.Output;
            OracleParameter paramter1 = myCMD.Parameters.Add("pv_NUMERO", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = myCMD.Parameters.Add("pv_period", OracleDbType.NVarchar2, 200);
            paramter2.Direction = ParameterDirection.Output;
            OracleParameter paramter3 = myCMD.Parameters.Add("PV_CUENTA", OracleDbType.NVarchar2, 200);
            paramter3.Direction = ParameterDirection.Output;
            OracleParameter paramter4 = myCMD.Parameters.Add("PV_SUMA", OracleDbType.NVarchar2, 200);
            paramter4.Direction = ParameterDirection.Output;


            myCMD.Parameters.Add("c_info_cred", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_TELEFONO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_AMORTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sNomUsu = Convert.ToString(paramter0.Value);
            sNumeroC = Convert.ToString(paramter1.Value);
            sPeriod = Convert.ToString(paramter2.Value);
            sCuenta = Convert.ToString(paramter3.Value);
            sCapitali = Convert.ToString(paramter4.Value);

            return ds;
        }

        public DataSet p_imp_ahorro(string sCredNo, out string sAhorro, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_solicitud_credito.p_imp_ahorro", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_creno", OracleDbType.Decimal)).Value = sCredNo;

            OracleParameter paramter0 = myCMD.Parameters.Add("pv_ahorro", OracleDbType.NVarchar2, 200);
            paramter0.Direction = ParameterDirection.Output;
            DataSet ds = DevolverDataSet(myCMD, out sError);

            sAhorro = Convert.ToString(paramter0.Value);

            return ds;
        }

        public DataSet p_imp_acta(string sn_codemp, string sn_cli, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_solicitud_credito.p_imp_acta", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codemp", OracleDbType.Decimal)).Value = sn_codemp;
            myCMD.Parameters.Add(new OracleParameter("pn_cli", OracleDbType.Decimal)).Value = sn_cli;
            myCMD.Parameters.Add("c_detalle", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            return ds;
        }

        public DataSet p_imp_contrato(string sn_codemp, string sn_creno, string sn_cli, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_solicitud_credito.p_imp_contrato", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codemp", OracleDbType.Decimal)).Value = sn_codemp;
            myCMD.Parameters.Add(new OracleParameter("pn_creno", OracleDbType.Decimal)).Value = sn_creno;
            myCMD.Parameters.Add(new OracleParameter("pn_cli", OracleDbType.Decimal)).Value = sn_cli;
            myCMD.Parameters.Add("c_detalle", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_AMORTIZA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_GARAN_REAL", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            return ds;
        }

        public DataSet p_imp_notificaciones(string sn_codemp, string sn_creno, string sn_csoc, string sn_numNot, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_solicitud_credito.p_imp_notificaciones", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sn_codemp;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = sn_creno;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sn_csoc;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_notificacion", OracleDbType.Decimal)).Value = sn_numNot;

            myCMD.Parameters.Add("c_datos_cabecera", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_datos_rubros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_datos_rubros_1", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            return ds;
        }

        public DataSet CargaP_TIPOS_IDENTIFICA(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_SOCIOS.P_TIPOS_IDENTIFICA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("C_TIPOS_IDENTIFICA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargaP_LISTA_PAGARES(string sCodigoEmpresa, string sFechaIncial, string sFechaFinal, string sCodigoSocioInicial, string sCodigoSocioFinal,
                                             out string sPvError, out string sMensaje, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_LISTA_PAGARES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_ini", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIncial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_fin", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pn_socio_inicial", OracleDbType.Decimal)).Value = sCodigoSocioInicial;
            myCMD.Parameters.Add(new OracleParameter("pn_socio_final", OracleDbType.Decimal)).Value = sCodigoSocioFinal;

            OracleParameter paramter0 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter0.Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_LISTADO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sPvError = paramter0.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter0.Value.ToString();
            sMensaje = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            return ds;
        }

        public DataSet CargaP_CONSULTA_PAGARES(string sCodigoEmpresa, string sCodigoEstado, string sFechaIncial, string sFechaFinal, string sCodigoSocioInicial, string sCodigoSocioFinal,
                                     out string sPvError, out string sMensaje, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_CONSULTA_PAGARES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_estado", OracleDbType.Decimal)).Value = sCodigoEstado;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_ini", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIncial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_fin", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pn_socio_inicial", OracleDbType.Decimal)).Value = sCodigoSocioInicial;
            myCMD.Parameters.Add(new OracleParameter("pn_socio_final", OracleDbType.Decimal)).Value = sCodigoSocioFinal;

            OracleParameter paramter0 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter0.Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_LISTADO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sPvError = Convert.ToString(paramter0.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter0.Value);
            sMensaje = Convert.ToString(paramter1.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter1.Value);

            return ds;
        }

        public DataSet CargaP_ESTADOS_PAGARES(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_ESTADOS_PAGARES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("C_CLIENTES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public Boolean GrabarP_GRABA_ESTADOS_PAGARE(DataTable dt, out string sPVError, out string sMensaje, out string sError)
        {
            Decimal sDecimal;
            Boolean r = true;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            sPVError = "";
            sMensaje = "";
            sError = "";

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_GRABA_ESTADOS_PAGARE";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = dt.Rows[i]["pn_codigo_empresa"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = dt.Rows[i]["pn_numero_credito"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_estado", OracleDbType.Decimal)).Value = dt.Rows[i]["pn_codigo_estado"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pd_fecha_estado", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(dt.Rows[i]["pd_fecha_estado"].ToString()));
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = dt.Rows[i]["pn_codigo_usuario"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_INST", OracleDbType.Decimal)).Value = dt.Rows[i]["PN_CODIGO_INST"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pd_fecha_endoso", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(dt.Rows[i]["pd_fecha_endoso"].ToString()));
                myCMD.Parameters.Add(new OracleParameter("pn_monto_endoso", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["pn_monto_endoso"].ToString(), out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("pv_motivo_endoso", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["pv_motivo_endoso"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_observa_endoso", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["pv_observa_endoso"].ToString();
                OracleParameter paramter = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
                paramter.Direction = ParameterDirection.Output;
                OracleParameter paramter1 = myCMD.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 200);
                paramter1.Direction = ParameterDirection.Output;
                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                sPVError = Convert.ToString(paramter.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter.Value);
                sMensaje = Convert.ToString(paramter1.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter1.Value);
                if (!r && !sPVError.Trim().ToUpper().Equals("NULL"))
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


        /*//////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
         ////////////////////////////////////////////////CODIGO AGRREGADO//////////////////////////////////////////////////////////
         /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////*/
        //--06/04/2015 data set para webForm AsignscionOficialCobranza.aspx

        public DataSet Cargar_CONSULTA_CREDITO(string sCodigoEmpresa, string sFechaIncial, string sFechaFinal, string sCodigoSocioInicial, string sCodigoSocioFinal,
                                                out string sPvError, out string sMensaje, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_CONSULTA_CREDITOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_ini", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIncial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_fin", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pn_socio_inicial", OracleDbType.Decimal)).Value = sCodigoSocioInicial;
            myCMD.Parameters.Add(new OracleParameter("pn_socio_final", OracleDbType.Decimal)).Value = sCodigoSocioFinal;
            OracleParameter paramter0 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter0.Direction = ParameterDirection.Output;
            OracleParameter paramter1 = myCMD.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_LISTADO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            DataSet ds = DevolverDataSet(myCMD, out sError);
            sPvError = Convert.ToString(paramter0.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter0.Value);
            sMensaje = Convert.ToString(paramter1.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter1.Value);
            return ds;
        }


        /*//////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
         ////////////////////////////////////////////////CODIGO AGRREGADO//////////////////////////////////////////////////////////
         /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////*/
        //--06/04/2015 para webForm AsignscionOficialCobranza.aspx
        public Boolean Grabar_OFICIAL_COBRANZA(DataTable dt, out string sPVError, out string sMensaje, out string sError)
        {

            Boolean r = true;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            sPVError = "";
            sMensaje = "";
            sError = "";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_GRABA_OFICIAL_COB";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_numero_credito", OracleDbType.Decimal)).Value = dt.Rows[i]["Pn_numero_credito"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = dt.Rows[i]["pn_codigo_usuario"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario_cob", OracleDbType.Decimal)).Value = dt.Rows[i]["pn_codigo_usuario_cob"].ToString();

                OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
                paramter1.Direction = ParameterDirection.Output;

                OracleParameter paramter2 = myCMD.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 200);
                paramter2.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                sPVError = Convert.ToString(paramter1.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter1.Value);
                sMensaje = Convert.ToString(paramter2.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter2.Value);
                if (!r && !sPVError.Trim().ToUpper().Equals("NULL"))
                {
                    //myTrans.Rollback();
                    cn.Close();
                    return r;
                }

            }
            //myTrans.Commit();
            cn.Close();
            return r;
        }


        /////////////   REPORTES PARA MODULO CREDITO  /////////////////
        public DataSet P_REPORTES_CREDITO(string sCodigoEmpresa, string sNumeroCredito, string sCosigoSocio, string sCodigoProducto, string sCodigoMoneda, out string sPatrimonio, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_REPORTES_CREDITO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumeroCredito;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCosigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            OracleParameter paramter1 = myCMD.Parameters.Add("Pn_patrimonio", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_SOCIOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_PROD_ARCH", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DATOS_CREDITO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CARGO_TIEMPO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_SOCIOS_CONYUGES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_SOCIOS_DIRECCIONES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_SOCIOS_GARANTIAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CANTON_PARR_BARRIO_SOCIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_RED_RELACIONES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_SOCIOS_ACTIVOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_SOCIOS_PASIVOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_SOCIOS_INGRESOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_SOCIOS_EGRESOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_GARANTIAS_BIENES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);
            sPatrimonio = Convert.ToString(paramter1.Value);
            return ds;
        }


        public DataSet Crediticio(string sCodigoEmpresa, string sNumCed, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_INFORMA_CREDITICIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pv_Nro_Cedula", OracleDbType.NVarchar2, 200)).Value = sNumCed;
            myCMD.Parameters.Add("C_CREDITICIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }


        public DataSet CargaP_BUSCA_PENDIENTES(string sNombre, string sCedula, string sCodigo, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_BUSCA_PENDIENTES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            //myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = sCodigoSucursal;

            myCMD.Parameters.Add(new OracleParameter("pv_nombres", OracleDbType.NVarchar2, 200)).Value = sNombre;
            myCMD.Parameters.Add(new OracleParameter("pv_cedula", OracleDbType.NVarchar2, 200)).Value = sCedula;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo", OracleDbType.NVarchar2, 200)).Value = sCodigo;

            myCMD.Parameters.Add("C_PENDIENTES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet Cargar_SubSegmento(string sCodigoGrupo, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_solicitud_credito.p_subsegmentos_credito", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pk_solicitud_credito.p_subsegmentos_credito", OracleDbType.Decimal)).Value = sCodigoGrupo;
            myCMD.Parameters.Add("c_subsegmentos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarUsuariosPermisosDesbloqCred(string sCodEmpresa, string sCodigoUsuarioSesion, string sCodUsuario, string sAccion, out string sMensaje, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_PERMISOS_LIQ_PORC_CRED", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_USER_SESION", OracleDbType.Decimal)).Value = sCodigoUsuarioSesion;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodUsuario;

            OracleParameter paramter0 = myCMD.Parameters.Add("PV_ACCION", OracleDbType.NVarchar2, 200);
            paramter0.Direction = ParameterDirection.InputOutput;
            paramter0.Value = sAccion;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            sMensaje = Convert.ToString(paramter1.Value);

            return DevolverDataSet(myCMD, out sError);
        }


        public Boolean GuardarEliPermisosDesbloqCred(string sCodEmpresa, string sCodigoUsuarioSesion, string sCodUsuario, string sAccion, out string sMensaje, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_PERMISOS_LIQ_PORC_CRED", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_USER_SESION", OracleDbType.Decimal)).Value = sCodigoUsuarioSesion;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodUsuario;

            OracleParameter paramter0 = myCMD.Parameters.Add("PV_ACCION", OracleDbType.NVarchar2, 200);
            paramter0.Direction = ParameterDirection.InputOutput;
            paramter0.Value = sAccion;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sMensaje = Convert.ToString(paramter1.Value);
            sError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0)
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

        //23/10/2015

        public DataSet CargarNumTelefonicos(string sCodigoSocio, string sIpMaquina, string sCodigoSucursal, string sCodigoEmpresa, out string sNumExtension, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INFORMACION_SOCIOS.P_RECUPERA_TELEFONOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pv_ip_maquina", OracleDbType.Varchar2, 200)).Value = sIpMaquina;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Num_Extension", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_TELEFONOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sNumExtension = Convert.ToString(paramter1.Value);
            sPV_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        //04/01/2015
        //*************Credito/SolicitudCredito.aspx
        public DataSet ValidarCupoCredito(string sCodProducto, string sCantidadSoli, string sPlazoMeses, string numeroCredito, string estadoDeOperacion, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_VALIDA_CUPO_CREDITO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_producto", OracleDbType.Decimal)).Value = sCodProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_cantidad_solicita", OracleDbType.Decimal)).Value = sCantidadSoli;
            myCMD.Parameters.Add(new OracleParameter("Pn_plazo_meses", OracleDbType.Decimal)).Value = sPlazoMeses;
            myCMD.Parameters.Add(new OracleParameter("Pn_numero_credito", OracleDbType.Decimal)).Value = numeroCredito;
            myCMD.Parameters.Add(new OracleParameter("Pv_estado_operacion", OracleDbType.Varchar2)).Value = estadoDeOperacion;

            OracleParameter paramter0 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter0.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);
            sPvError = Convert.ToString(paramter0.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter0.Value);

            return ds;
        }

        //24/02/2016
        //credito/CastigoCartera.aspx
        public Boolean GuardarCastigos(string sCodEmpresa, string sNumCredito, string sCodSocio, string sCodUsuario, out string sMensaje, out string sError)
        {//ingresosocios.aspx

            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CASTIGO_CARTERA.P_DATOS_CASTIGO", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_NumeroCredito", OracleDbType.Decimal)).Value = sNumCredito;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoUsuario", OracleDbType.Decimal)).Value = sCodUsuario;

            OracleParameter paramter4 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
            paramter4.Direction = ParameterDirection.Output;


            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sMensaje = paramter4.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter4.Value.ToString();

            if (!r || sError.Trim().Length != 0)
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
            /*bool r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sMensaje = Convert.ToString(paramter4.Value);

            //sP_ERR = paramter4.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter4.Value.ToString();
            if (!r || sError.Length != 0)
            {
                return false;
            }
            return r;*/


        }


        //--04/04/2016
        //**********************Credito/SolicitudCredito.aspx
        public DataSet CargarEstadoOperacion(out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_LISTA_ESTADO_OPERACION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        //--04/04/2016
        //**********************Credito/SolicitudCredito.aspx
        public DataSet CargarCreditosLiquidados(string sCodEmpresa, string sCodSocio, string sCodAgencia, string sCodSucursal, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_CONSULTA_CRED_LIQUIDADOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_SOCIO", OracleDbType.NVarchar2, 200)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_AGENCIA", OracleDbType.Decimal)).Value = sCodAgencia;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = sCodSucursal;


            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        //--05/04/2016
        //**********************Credito/SolicitudCredito.aspx
        public DataSet devuelveInstruccionIngresoSocio(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_solicitud_socios.p_instrucciones", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("c_instrucciones", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet r = DevolverDataSet(myCMD, out sError);
            return r;
        }

        public DataSet CargarDatosP_SECTORES(string sFiltro, string sCodProd, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_SECTORES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pv_Filtro", OracleDbType.NVarchar2, 200)).Value = sFiltro;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodProd;
            myCMD.Parameters.Add("C_SECTOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            DataSet ds = DevolverDataSet(myCMD, out sError);
            return ds;
        }

        public DataSet RecuperaGarantiasCertif(string sCodSocio, string sNumCredito, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_SOCIOS.P_RECUPERA_GARANTIAS_CERTIF", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumCredito;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("C_RECUPERA_GARANTIAS_CERTIF", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        //02/02/2016
        //SimuladorCredito.aspx
        public DataSet Cargar_Grupos(string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_SEGMENTOS_CREDITO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            myCMD.Parameters.Add("C_PRODUCTOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        //14/10/2016
        //SimuladorCredito.aspx
        public DataSet CargarDatosTEA(string sMonto, string sFecha, string sCodProd, string sTasaInteres, string sNumCuotas, string sCodUsuario,
                                      out string sTea, out string sTir, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("P_SIMULADOR_TEA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_MONTO", OracleDbType.Decimal)).Value = sMonto;
            myCMD.Parameters.Add(new OracleParameter("PD_FECHA", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecha).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("PN_COD_PRODUCTO", OracleDbType.Decimal)).Value = sCodProd;
            myCMD.Parameters.Add(new OracleParameter("PN_TASA_INTERES", OracleDbType.Decimal)).Value = sTasaInteres;
            myCMD.Parameters.Add(new OracleParameter("PN_NRO_CUOTAS", OracleDbType.Decimal)).Value = sNumCuotas;
            myCMD.Parameters.Add(new OracleParameter("PN_COD_USUARIO", OracleDbType.Decimal)).Value = sCodUsuario;

            OracleParameter paramter1 = myCMD.Parameters.Add("PN_TEA", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("PN_TIR", OracleDbType.Decimal);
            paramter2.Direction = ParameterDirection.Output;

            OracleParameter paramter3 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter3.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sTea = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            sTir = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            sPV_Error = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

            return dt;
        }

        public DataSet CargarDatosSqlCredito(string sQsl, out string sError)
        {
            OracleCommand myCMD = new OracleCommand(sQsl, cn);
            myCMD.CommandType = CommandType.Text;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //02/02/2016
        //SimuladorCredito.aspx

        public DataSet CargaP_PRODUCTOS_Simulador(string sCodigoMoneda, string sCodigoTipoCliente, string sCodGrupo, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_PROD_SIMULADOR", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_cliente", OracleDbType.Decimal)).Value = sCodigoTipoCliente;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Grupo", OracleDbType.Decimal)).Value = sCodGrupo;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("C_PRODUCTOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        //--11/11/2016
        //****************~/credito/SolicitudCredito.aspx
        public DataSet CargarInfFinanFlujoCaja(string sCodEmpresa, string sCodMoneda, string sCodSocio, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_INF_FINAN_FLUJO_CAJA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodSocio;

            myCMD.Parameters.Add("C_ING_EGR_CRED_I", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_ING_EGR_CRED_E", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_ACT_PAS_CRED_A", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_ACT_PAS_CRED_P", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //--11/11/2016
        //****************~/credito/BandejaCredito.aspx
        public DataSet ListaBandejasCredito(string sCodEmpresa, string sCodUsuario, string sEstadoVisualiza, string sFechaInicial, string sFechaFinal, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_BANDEJA_CREDITOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pv_estado_visualiza", OracleDbType.NVarchar2, 10)).Value = sEstadoVisualiza;
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add("C_CONS_CRED_REVISION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CONS_CRED_TECNICO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CONS_CRED_PENDIENTES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CONS_CRED_APROBADOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CONS_CRED_LIQUIDADOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CONS_CRED_CANCELADOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        // 03/08/2021
        // Impresion de Acta de Creditos
        public DataSet ListaBandejaAnalistas(string sCodEmpresa, string sCodUsuario, string sFechaInicial, string sFechaFinal, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BANDEJA_ANALISTAS.P_BANDEJA_ACTAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add("C_CONS_CRED_APROBADOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("PV_ERROR", OracleDbType.Varchar2).Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            return dt;
        }

        // 03/08/2021
        // Impresion de Acta de Creditos

        public bool GrabaActaAnalistas(DataTable dt, string codEmpresa, string codUsuario, string observacion, string nombrePC, out string error)
        {
            DataTable dtAux = dt;
            string sError = string.Empty;
            string sNumActaValue = string.Empty;
            bool trxOk = false;

            if (dt != null && dt.Rows.Count > 0)
            {
                cn.Open();
                OracleTransaction trx = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
                OracleCommand cmd = new OracleCommand("PK_BANDEJA_ANALISTAS.P_GRABA_ACTA", cn);
                cmd.Transaction = trx;
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Int32)).Value = codEmpresa;
                cmd.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Int32)).Value = codUsuario;
                cmd.Parameters.Add(new OracleParameter("pv_primera_vez", OracleDbType.Varchar2)).Value = "S";
                cmd.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.Varchar2)).Value = observacion;
                cmd.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Int32)).Value = "0";
                cmd.Parameters.Add(new OracleParameter("pn_valor_credito", OracleDbType.Decimal)).Value = "0";
                cmd.Parameters.Add(new OracleParameter("pv_estado_cred", OracleDbType.Varchar2)).Value = "0";
                cmd.Parameters.Add(new OracleParameter("pv_codigo_terminal", OracleDbType.Varchar2)).Value = nombrePC;
                OracleParameter numActa = cmd.Parameters.Add("pn_numero_acta", OracleDbType.Int32);
                numActa.Direction = ParameterDirection.InputOutput;
                cmd.Parameters.Add("pv_error", OracleDbType.Varchar2).Direction = ParameterDirection.Output;

                trxOk = GrabarActualizarEliminarTransaccion(cmd, out sError);
                sNumActaValue = numActa.Value.ToString().ToUpper().Equals("NULL") ? "" : numActa.Value.ToString();

                if (!trxOk || sError.Trim().Length != 0 || sNumActaValue.Trim().Length != 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        string numCredito = dtAux.Rows[i]["NUMERO_CREDITO"].ToString();
                        string valorCredito = dtAux.Rows[i]["CANT_SOLI"].ToString();
                        string estadoCredito = dtAux.Rows[i]["ESTADO_CRED"].ToString();

                        trxOk = false;
                        sError = string.Empty;
                        cmd = new OracleCommand("PK_BANDEJA_ANALISTAS.P_GRABA_ACTA", cn);
                        cmd.Transaction = trx;
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Int32)).Value = codEmpresa;
                        cmd.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Int32)).Value = codUsuario;
                        cmd.Parameters.Add(new OracleParameter("pv_primera_vez", OracleDbType.Varchar2)).Value = "N";
                        cmd.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.Varchar2)).Value = observacion;
                        cmd.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Int32)).Value = numCredito;
                        cmd.Parameters.Add(new OracleParameter("pn_valor_credito", OracleDbType.Decimal)).Value = valorCredito;
                        cmd.Parameters.Add(new OracleParameter("pv_estado_cred", OracleDbType.Varchar2)).Value = estadoCredito;
                        cmd.Parameters.Add(new OracleParameter("pv_codigo_terminal", OracleDbType.Varchar2)).Value = nombrePC;
                        cmd.Parameters.Add((new OracleParameter("pn_numero_acta", OracleDbType.Int32, sNumActaValue, ParameterDirection.InputOutput)));
                        cmd.Parameters.Add("pv_error", OracleDbType.Varchar2).Direction = ParameterDirection.Output;

                        trxOk = GrabarActualizarEliminarTransaccion(cmd, out sError);

                        if (!trxOk || sError.Trim().Length != 0)
                        {
                            break;
                        }
                    }
                }

                if (trxOk)
                {
                    trx.Commit();
                }
                else
                {
                    trx.Rollback();
                }
                cn.Close();
                error = sError;
                return trxOk;
            }
            else
            {
                error = "No existe información.";
                return trxOk;
            }
        }

        public DataSet CargarDatosCredito(string sCodEmpresa, string sCodMoneda, string sCodSocio, out string sError, out string sPV_Error)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_DEMANDA_JUDICIAL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodSocio;

            myCMD.Parameters.Add("C_CREDITOS_SOCIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        //--03/06/2016
        //**********************************Credito/LevantarDemanda***********************
        public Boolean GuardarLevantarDemanda(string sCodEmpresa, string sCodigoUsuario, string sNumCred, string sCodSocio, out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_LEVANTAR_DEMANDA", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_credito", OracleDbType.Decimal)).Value = sNumCred;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodSocio;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPV_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0)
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


        public Boolean GuardarAutorizaiconCredito(string sCodEmpresa, string sCodigoUsuarioSession, string sNumCred, string sCodUsuarioAutoriza,
                                                   string sCodUsuarioPermiso, string sEstadoCredito, string sAccion,
                                                   string sObservaciones, out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_AUTORIZA_CREDITOS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cod_User_Sesion", OracleDbType.Decimal)).Value = sCodigoUsuarioSession;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_credito", OracleDbType.Decimal)).Value = sNumCred;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cod_usu_autoriza", OracleDbType.Decimal)).Value = sCodUsuarioAutoriza;
            myCMD.Parameters.Add(new OracleParameter("Pn_permiso_a_usuario", OracleDbType.Decimal)).Value = sCodUsuarioPermiso;
            myCMD.Parameters.Add(new OracleParameter("Pv_estado_credito", OracleDbType.NVarchar2, 200)).Value = sEstadoCredito;
            myCMD.Parameters.Add(new OracleParameter("Pv_accion", OracleDbType.NVarchar2, 10)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 200)).Value = sObservaciones;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPV_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0)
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

        public DataSet CargarCreditosAutorizados(string sCodEmpresa, string sNumCredito, out string sError, out string sPV_Error)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_CONS_CRED_AUTORIZA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_credito", OracleDbType.Decimal)).Value = sNumCredito;

            myCMD.Parameters.Add("C_LISTA_AUTORIZA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        //--25/08/2017
        //**********************************Credito/BandejaCreditos.aspx***********************
        public Boolean GuardarCedTecnicoApro(string sCodEmpresa, string sNumCred, string sCodigoUsuario, string sEstadoCredito, string sEstadoCreditoNuevo,
                                             string sObservaciones, string sCodigoTerminal, out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_ACTUALIZA_BANDEJA", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_credito", OracleDbType.Decimal)).Value = sNumCred;
            myCMD.Parameters.Add(new OracleParameter("Pn_Usuario_Bandeja", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pv_estado_cred", OracleDbType.NVarchar2, 10)).Value = sEstadoCredito;
            myCMD.Parameters.Add(new OracleParameter("Pv_estado_nuevo", OracleDbType.NVarchar2, 10)).Value = sEstadoCreditoNuevo;
            myCMD.Parameters.Add(new OracleParameter("Pv_observaciones", OracleDbType.NVarchar2, 1000)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("Pv_terminal", OracleDbType.NVarchar2, 100)).Value = sCodigoTerminal;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPV_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0)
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

        public string MensajesBandejaCredito(string sCodigoEmpresa, string sNumeroCredito, out string sMensaje, out string sPv_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_MENSAJES_BANDEJA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_credito", OracleDbType.Decimal)).Value = sNumeroCredito;

            OracleParameter paramterMensaje = myCMD.Parameters.Add("Pv_mensaje", OracleDbType.NVarchar2, 5000);
            paramterMensaje.Direction = ParameterDirection.Output;


            OracleParameter paramterPv_Error = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterPv_Error.Direction = ParameterDirection.Output;

            DataSet d = DevolverDataSet(myCMD, out sError);

            sMensaje = paramterMensaje.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterMensaje.Value.ToString();

            return sPv_Error = paramterPv_Error.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterPv_Error.Value.ToString();
        }

        public Boolean GuardaCierreMensajes(string sCodEmpresa, string sNumCred, out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_CIERRE_MENSAJE_BANDEJA", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_credito", OracleDbType.Decimal)).Value = sNumCred;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPV_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPV_Error.Trim().Length != 0)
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

        //****12/09/2017**
        //****Credito/BandejaCredito.aspx
        public DataSet ListaCreditosPendientes(string sCodEmpresa, string sCodUsuario, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_LISTA_CREDITOS_PENDIENTES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodUsuario;

            myCMD.Parameters.Add("C_CONS_CRED_PENDIENTES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //****06/11/2017**
        //****PAGOSCREDITO.aspx
        public string ValidaPagoTotalPagosCred(string sNumeroCredito, string sFechaPago, string sTotalPago, string sCapitalPago, string sNumCuotasPaga,
                                               out string sPrecancelacion, out string sPv_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_pagos_credito.P_VALIDA_PRECANCELACION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = sNumeroCredito;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_pago", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaPago).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pn_total_pago", OracleDbType.Decimal)).Value = sTotalPago;
            myCMD.Parameters.Add(new OracleParameter("pn_capital_pago", OracleDbType.Decimal)).Value = sCapitalPago;
            myCMD.Parameters.Add(new OracleParameter("pn_num_cuotas_paga", OracleDbType.Decimal)).Value = sNumCuotasPaga;

            OracleParameter paramterES_Precancel = myCMD.Parameters.Add("pv_es_precancelacion", OracleDbType.NVarchar2, 100);
            paramterES_Precancel.Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 100);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPrecancelacion = paramterES_Precancel.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterES_Precancel.Value.ToString();
            return sPv_Error = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
        }

        //****06/11/2017**
        //****PAGOSCREDITO.aspx
        public DataSet ListaConceptos(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_pagos_credito.CONSULTA_CONCEP_PRECAN", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_CONCEPTOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //****15/11/2017**
        //****Credito/ControlHipotecas.aspx
        public DataSet EstadoUbicaDoc(string sCodigoDocumento, string sCodigoUsuario, string sTipo, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_ESTADOS_UBICA_DOC", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_DOCUMENTO", OracleDbType.Decimal)).Value = sCodigoDocumento;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("PV_TIPO", OracleDbType.NVarchar2, 100)).Value = sTipo;

            myCMD.Parameters.Add("C_ESTADOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //****15/11/2017**
        //****Credito/ControlHipotecas.aspx
        public DataSet ListaHipotecas(string sCodigoEmpresa, string sCodigoEstado, string sTipoConsulta, string sFechaIcial, string sFechaFinal, string sCodigoSocioIncial,
                                      string sCodigoSocioFinal, string sNumeroCredito, string sApellidosDueno, string sNombresDueno, out string sPV_Error, out string sError)
        {
            Decimal sDecimal;

            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_CONSULTA_HIPOTECAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_estado", OracleDbType.Decimal)).Value = sCodigoEstado;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_consulta", OracleDbType.NVarchar2, 100)).Value = sTipoConsulta;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_ini", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIcial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_fin", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pn_socio_inicial", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCodigoSocioIncial, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("pn_socio_final", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCodigoSocioFinal, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sNumeroCredito, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("pv_apellidos_duenio", OracleDbType.NVarchar2, 200)).Value = sApellidosDueno;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_duenio", OracleDbType.NVarchar2, 200)).Value = sNombresDueno;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_LISTADO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        public Boolean GrabarP_GRABA_ESTADOS_HIPOTECAS(string sCodigoEmpresa, string sCodigoUsuario, DataTable dt, out string sPVError, out string sMensaje, out string sError)
        {
            Boolean r = true;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            sPVError = "";
            sMensaje = "";
            sError = "";

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_GRABA_ESTADOS_HIPOTECA";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = dt.Rows[i]["pn_numero_credito"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_estado", OracleDbType.Decimal)).Value = dt.Rows[i]["pn_codigo_estado"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

                OracleParameter paramter = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
                paramter.Direction = ParameterDirection.Output;
                OracleParameter paramter1 = myCMD.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 200);
                paramter1.Direction = ParameterDirection.Output;
                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                sPVError = Convert.ToString(paramter.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter.Value);
                sMensaje = Convert.ToString(paramter1.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter1.Value);
                if (!r && !sPVError.Trim().ToUpper().Equals("NULL"))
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

        //****23/02-2018
        //****~Credito/SolicitudCredito.aspx
        public DataSet DatosImpresionPagare(string sNumeroCredito, string sCodigoSocios, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_IMPRESION_PAGARE.P_DATOS_CREDITO_IMP_PAG", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = sNumeroCredito;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocios;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("c_datos_credito", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //****06/03/2018
        //****~Credito/SolicitudCredito.aspx
        public DataSet DatosSocioImpPag(string sCodigoSocio, string sNumeroCredito, string sCodigoEmpresa,
                                        out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_IMPRESION_PAGARE.P_DATOS_PERS_NATURAL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CREDITO", OracleDbType.Decimal)).Value = sNumeroCredito;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            myCMD.Parameters.Add("C_BSOLINGRE_NATURAL", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //****06/03/2018
        //****~Credito/SolicitudCredito.aspx
        public DataSet DatosGarantesImpPag(string sCodigoEmpresa, string sNumeroCredito, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_IMPRESION_PAGARE.P_DATOS_GARANTE", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumeroCredito;

            myCMD.Parameters.Add("C_SOCIOS_GARANTIAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //****06/03/2018
        //****~Credito/SolicitudCredito.aspx
        public DataSet ValidaCerificadoAportaciones(string sCodigoSocio, string sMontoCredito, string sNumeroCredito, out string sMensaje, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_VALIDA_CERT_APORTACION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_monto_credito", OracleDbType.Decimal)).Value = sMontoCredito;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = sNumeroCredito;

            OracleParameter paramterMensaje = myCMD.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 5000);
            paramterMensaje.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sMensaje = Convert.ToString(paramterMensaje.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterMensaje.Value);
            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }


        //****20/03/2018
        //****~Credito/SolicitudCredito.aspx
        public DataSet ListaExcepciones(string sCodigoEmpresa, string sNumeroCredito, out string sPVError, out string sError)
        {
            Decimal sDecimal;

            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_LISTA_TIPO_EXCEPCIONES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sNumeroCredito, out sDecimal) ? sDecimal : -1);

            myCMD.Parameters.Add("c_lista_excepciones", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //****22/03/2018
        //****~Credito/CreditosExcepciones.aspx
        public DataSet BandejaExcepciones(string sCodigoEmpresa, string sCodigoUsuario, string sEstadoVisualiza, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_BANDEJA_EXCEPCION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pv_estado_visualiza", OracleDbType.NVarchar2, 200)).Value = sEstadoVisualiza;

            myCMD.Parameters.Add("C_CONS_CRED_EXCEPCION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CRED_EXCEPCION_P", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //****22/03/2018
        //****~Credito/CreditosExcepciones.aspx
        public DataSet ConsultaExcepciones(string sCodigoEmpresa, string sNumeroCredito, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_CONSULTA_EXCEPCION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_numero_credito", OracleDbType.Decimal)).Value = sNumeroCredito;

            myCMD.Parameters.Add("C_CONSULTA_EXCEPCION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        public Boolean GrabarEstadoCreditosExcepcion(string sCodigoEmpresa, string sCodigoUsuario, string sCodigoTerminal, DataTable dtAC, out string sPV_Error, out string sError)
        {
            Boolean r = true;
            sPV_Error = "";
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            sError = "";
            for (int i = 0; i < dtAC.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_ACT_BANDEJA_ACTA";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_Numero_credito", OracleDbType.Decimal)).Value = dtAC.Rows[i]["Pn_Numero_credito"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_Usuario_Bandeja", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("Pv_estado_cred", OracleDbType.NVarchar2, 10)).Value = dtAC.Rows[i]["Pv_estado_cred"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_estado_nuevo", OracleDbType.NVarchar2, 10)).Value = dtAC.Rows[i]["Pv_estado_nuevo"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_observaciones", OracleDbType.NVarchar2, 1000)).Value = dtAC.Rows[i]["Pv_observaciones"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_terminal", OracleDbType.NVarchar2, 100)).Value = sCodigoTerminal;

                OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPV_Error = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

                if (!r || sPV_Error.Trim().Length != 0 || sError.Length != 0)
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

        //****12/04/2018
        //****~Credito/BandejaCreditos.aspx
        public DataSet sMensajeBandeja(string sCodigoUsuario, string sMensaje, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("P_MENSA_CELULAR_USUARIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_numero_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pv_mensaje", OracleDbType.NVarchar2, 500)).Value = sMensaje;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //***25/04/2018
        //*****~/Credito/ModificarTablaAmortizacion.aspx
        public DataSet TablaCreditoCalculada(string sCodigoEmpresa, string sCodigoUsuario, string sNumeroCredito,
                                             out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CREDITO.P_CONSULTA_TABLA_CRED", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_numero_credito", OracleDbType.Decimal)).Value = sNumeroCredito;

            myCMD.Parameters.Add("C_CUOTAS_TABLA_VARIABLE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //***25/04/2018
        //*****~/Credito/ModificarTablaAmortizacion.aspx
        public Boolean ActualizacionTablaCalculada(string sCodigoEmpresa, string sCodigoUsuario, string sNumeroCredito, DataTable dt,
                                                   string sNotificacionesNuevo, string sCostoJudicialNuevo, string sNotificacionesAnt,
                                                   string sCostoJudicialAnt, out string sPV_Error, out string sError)
        {
            Boolean r = true;
            sPV_Error = "";
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            sError = "";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_CREDITO.P_MODIFICA_TABLA";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("Pn_numero_credito", OracleDbType.Decimal)).Value = sNumeroCredito;
                myCMD.Parameters.Add(new OracleParameter("Pn_numero_cuota", OracleDbType.Decimal)).Value = dt.Rows[i]["Pn_numero_cuota"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_capitalcal", OracleDbType.Decimal)).Value = dt.Rows[i]["Pn_capitalcal"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_interescal", OracleDbType.Decimal)).Value = dt.Rows[i]["Pn_interescal"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_moracal", OracleDbType.Decimal)).Value = dt.Rows[i]["Pn_moracal"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_gestion_cobro", OracleDbType.Decimal)).Value = dt.Rows[i]["Pn_gestion_cobro"].ToString();

                myCMD.Parameters.Add(new OracleParameter("Pn_notifica_nuevo", OracleDbType.Decimal)).Value = sNotificacionesNuevo;
                myCMD.Parameters.Add(new OracleParameter("Pn_costo_jud_nuevo", OracleDbType.Decimal)).Value = sCostoJudicialNuevo;
                myCMD.Parameters.Add(new OracleParameter("Pn_notifica_ant", OracleDbType.Decimal)).Value = sNotificacionesAnt;
                myCMD.Parameters.Add(new OracleParameter("Pn_costo_jud_ant", OracleDbType.Decimal)).Value = sCostoJudicialAnt;

                OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPV_Error = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

                if (!r || sPV_Error.Trim().Length != 0 || sError.Length != 0)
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

        //***08/05/2018
        //*****~/Credito/CambioEstadosCredito.aspx
        public Boolean CambioEstadosCreditos(string sNumeroCredito, string sCodigoUsuario, string sEstadoNuevo, string codigoEmpresa,
                                             string codigoAgencia, string codigoSucursal, string nombreMaquina, string observaciones,
                                             out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("P_CAMBIA_ESTADO_CRED", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CREDITO", OracleDbType.Decimal)).Value = sNumeroCredito;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("PV_ESTADO_NUEVO", OracleDbType.NVarchar2, 5)).Value = sEstadoNuevo;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = codigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2, 200)).Value = nombreMaquina;
            myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 500)).Value = observaciones;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPV_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPV_Error.Trim().Length != 0)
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


        //***12/07/2018
        //*****~/Credito/SolicitudCredito.aspx
        public DataSet BuscarActividad(string sFiltro, string sCodProd, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_BUSCA_ACTIVIDAD", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pv_filtro", OracleDbType.NVarchar2, 200)).Value = sFiltro;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodProd;

            myCMD.Parameters.Add("C_ACTIVIDAD", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //***24/07/2018
        //*****~/Credito/BandejaCreditos.aspx
        public DataSet ListaEstadosCredito(string sCodigoEmpresa, string sNumeroCredito, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_CONSULTA_ESTADOS_CRED", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_numero_credito", OracleDbType.Decimal)).Value = sNumeroCredito;

            myCMD.Parameters.Add("C_CONSULTA_ESTADOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //***19/12/2018
        //*****~/Credito/SolicitudCredito.aspx
        public Boolean GuardarDesembolso(string sCodigoUsuario, string sCodigoSocio, string sNumeroCredito, string sValorAutoriza,
                                         string sPlataforma, string sCodigoMaquina, string sObservaciones, string sCodigoSucursal,
                                         out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_AUTORIZA_DESEMB_SISTEMA", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CREDITO", OracleDbType.Decimal)).Value = sNumeroCredito;
            myCMD.Parameters.Add(new OracleParameter("PN_VALOR_AUTORIZA", OracleDbType.Decimal)).Value = sValorAutoriza;
            myCMD.Parameters.Add(new OracleParameter("PV_PLATAFORMA", OracleDbType.NVarchar2, 200)).Value = sPlataforma;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_MAQUINA", OracleDbType.NVarchar2, 200)).Value = sCodigoMaquina;
            myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES", OracleDbType.NVarchar2)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = sCodigoSucursal;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPV_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPV_Error.Trim().Length != 0)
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

        //***20/12/2018
        //*****~/Credito/BandejaCreditos.aspx
        public DataSet ListaObservacionesCreditos(string sCodigoEmpresa, string sNumeroCredito, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_CONSULTA_OBSERVA_BANDEJA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_numero_credito", OracleDbType.Decimal)).Value = sNumeroCredito;

            myCMD.Parameters.Add("C_CONSULTA_OBSERVAC", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //--15/01/2019
        //---Credito/SolicitudCredito.aspx
        public string MensajesBandCredito(string sCodigoEmpresa, string sNumeroCredito, out string sMensaje, out string sPv_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_MENSAJES_BANDEJA_CRED", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_credito", OracleDbType.Decimal)).Value = sNumeroCredito;

            OracleParameter paramterMensaje = myCMD.Parameters.Add("Pv_mensaje", OracleDbType.NVarchar2, 5000);
            paramterMensaje.Direction = ParameterDirection.Output;


            OracleParameter paramterPv_Error = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterPv_Error.Direction = ParameterDirection.Output;

            DataSet d = DevolverDataSet(myCMD, out sError);

            sMensaje = paramterMensaje.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterMensaje.Value.ToString();

            return sPv_Error = paramterPv_Error.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterPv_Error.Value.ToString();
        }

        /// SEMAFORIzACION ACTA TECNICA
        /// 
        public DataSet SemaforizacionActaTecnica(string sCodigoSocio, string sCodigoGarante, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_SEMAFORIZACION_ACTA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_GARANTE", OracleDbType.Decimal)).Value = sCodigoGarante;

            myCMD.Parameters.Add("C_DATOS_CARACTER", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CUOTA_MAYOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_PROMED_TRES_ULT_ANIOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DATOS_CARACTER_GAR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CUOTA_MAYOR_GAR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_PROMED_TRES_ULT_ANIOS_GAR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //***05/08/2019
        //***Credito/SolicitudCredito.aspx
        public DataSet ListaCreditosNovadosVigentes(string sCodigoEmpresa, string sCodigoSocio, string sCodigoGrupo, string sTipoCredito, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_CRED_VIGENTES_SOCIOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigosocio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_grupo", OracleDbType.Decimal)).Value = sCodigoGrupo;
            myCMD.Parameters.Add(new OracleParameter("Pv_TipoCredito", OracleDbType.NVarchar2, 200)).Value = sTipoCredito;

            myCMD.Parameters.Add("C_CREDVIGSOC", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //***05/08/2019
        //***Credito/SolicitudCredito.aspx
        public DataSet ListaCreditosVigentesSocio(string sCodigoEmpresa, string sNumeroCreditoNovado, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_BUSCA_VIGENTES_SOCIOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_credito_novado", OracleDbType.Decimal)).Value = sNumeroCreditoNovado;

            myCMD.Parameters.Add("C_CREDVIGSOC", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //***05/08/2019
        //***Credito/SolicitudCredito.aspx
        public DataSet ListaCajerosSucursal(string sCodigoEmpresa, string sCodigoSucursal, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_LISTA_CAJEROS_SUCURSAL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;

            myCMD.Parameters.Add("C_CAJSUC", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //***25/10/2019
        //***Credito/CastigoCarteMasvo.aspx
        public DataSet ListaCarteraMasivo(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CASTIGO_CARTERA.P_LISTA_CASTIGO_CARTERA_MASIVO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("LISTADO_CREDITOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //***25/04/2018
        //*****~/Credito/ModificarTablaAmortizacion.aspx
        public Boolean GuardarCarteraCastigada(string sCodigoEmpresa, DataTable dt, out string sPV_Error, out string sError)
        {
            Boolean r = true;
            sPV_Error = "";
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            sError = "";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_CASTIGO_CARTERA.P_GRABA_CASTIGO_CARTERA_MASIVO";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_NumeroCredito", OracleDbType.Decimal)).Value = dt.Rows[i]["NUMERO_CREDITO"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = dt.Rows[i]["CODIGO_SOCIO"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoUsuario", OracleDbType.Decimal)).Value = dt.Rows[i]["USUARIO"].ToString();

                OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPV_Error = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

                if (!r || sPV_Error.Trim().Length != 0 || sError.Length != 0)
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

        //***19/12/2018
        //*****~/Credito/SolicitudCredito.aspx
        public Boolean GuardarAudiImpresionPagare(string sCodigoEmpresa, string sNumeroCredito, string sCodigoUsuario, string sCodigoTerminal,
                                         out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_IMPRESION_PAGARE.P_AUDI_IMP_PAGARE", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumeroCredito;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pv_codigo_terminal", OracleDbType.NVarchar2)).Value = sCodigoTerminal;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPV_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPV_Error.Trim().Length != 0)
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

        //****16/12/2019
        //****~Credito/SolicitudCredito.aspx
        public DataSet ValidaImpresionDocumento(string sReferencia, string sCodigoEmpresa, string sCodigoUsuario, string sEstadoCredito,
                                                string sTipoDocumento, string sCodigoOpcion, string sCodigoSucursal, string sCodigoAgencia, string sCodigoTerminal,
                                                out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_GARANTIAS_CREDITOS.P_GUARDA_IMP_DOCUMENTOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_referencia", OracleDbType.NVarchar2)).Value = sReferencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_estado_cred", OracleDbType.NVarchar2)).Value = sEstadoCredito;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_documento", OracleDbType.NVarchar2)).Value = sTipoDocumento;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_opcion", OracleDbType.NVarchar2)).Value = sCodigoOpcion;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_terminal", OracleDbType.NVarchar2)).Value = sCodigoTerminal;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //****24/01/2020
        //****~Credito/SolicitudCredito.aspx
        public DataSet ListaExcepcionesCredito(string sNumeroCredito, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_EXCEPCIONES_CREDITO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = sNumeroCredito;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_EXCEPCIONES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //--30/12/2019--
        //--LineaCreditos/ConsultaDocumentos.aspx
        public DataSet DucumentoCreditosLinea(string sCodigoEmpresa, string sCodigoSocio, string sFechaIncial, string sFechaFInal, string sTipoConsulta, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_CONSULTA_CRED_APP", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pd_FecIni", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIncial).ToString("dd/MM/yyyy"))); ;
            myCMD.Parameters.Add(new OracleParameter("Pd_FecFin", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFInal).ToString("dd/MM/yyyy"))); ;
            myCMD.Parameters.Add(new OracleParameter("Pv_TipoConsulta", OracleDbType.NVarchar2)).Value = sTipoConsulta;

            myCMD.Parameters.Add("C_CREDITOSAPP", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //--30/12/2019--
        //--LineaCreditos/ConsultaDocumentos.aspx
        public DataSet CargarDocumentos(string sNumeroCredito, string sTipoDocumento, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_CONSULTA_DOC_CRED_LINEA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_NumeroCredito", OracleDbType.Decimal)).Value = sNumeroCredito;
            myCMD.Parameters.Add(new OracleParameter("Pn_TipoDocumento", OracleDbType.Decimal)).Value = sTipoDocumento;

            myCMD.Parameters.Add("C_DOCUMENTOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //--30/03/2020--
        //--Credito/SolicitudCredito.aspx
        public DataSet TipoTablasSoliCred(string sTipoTabla, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_TIPO_TABLAS_SOLI_CRED", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_tipo_tabla", OracleDbType.Decimal)).Value = sTipoTabla;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_TIPO_TABLA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }


        //--07/04/2020--
        //--Credito/CredReestructuracionTabla.aspx
        public DataSet ReprogramarTabla(string sNumeroCredito, string sDiasGracia, string sPeriodoGracia, string sCuotaAdicional, string sGenera, string sNumCuotasDist,
                                        string sTipoTabla, string sCodigoUsuario, string sDiferimientoAdi, string sTerminal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_REPROGRAMA_TABLA_OPCION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumeroCredito;
            myCMD.Parameters.Add(new OracleParameter("Pn_dias_gracia", OracleDbType.Decimal)).Value = sDiasGracia;
            myCMD.Parameters.Add(new OracleParameter("Pn_Periodo_gracia", OracleDbType.Decimal)).Value = sPeriodoGracia;
            myCMD.Parameters.Add(new OracleParameter("Pn_cuotas_adicion", OracleDbType.Decimal)).Value = sCuotaAdicional;
            myCMD.Parameters.Add(new OracleParameter("pv_genera", OracleDbType.NVarchar2, 200)).Value = sGenera;
            myCMD.Parameters.Add(new OracleParameter("pn_num_cuota_dist", OracleDbType.Decimal)).Value = sNumCuotasDist;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_tabla", OracleDbType.NVarchar2, 200)).Value = sTipoTabla;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_difer_int_adic", OracleDbType.NVarchar2, 200)).Value = sDiferimientoAdi;
            myCMD.Parameters.Add(new OracleParameter("pv_terminal", OracleDbType.NVarchar2, 200)).Value = sTerminal;

            myCMD.Parameters.Add("C_TABLA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //--07/04/2020--
        //--Credito/CredReestructuracionTabla.aspx
        public Boolean GuardarReprogramarTabla(string sNumeroCredito, string sDiasGracia, string sPerdioGracia, string sCuotaAdicional, string sGenera, string sNumCuotasDist,
                                               string sTipoTabla, string sCodigoUsuario, string sDiferimientoAdi, string sTerminal, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_REPROGRAMA_TABLA_OPCION", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumeroCredito;
            myCMD.Parameters.Add(new OracleParameter("Pn_dias_gracia", OracleDbType.Decimal)).Value = sDiasGracia;
            myCMD.Parameters.Add(new OracleParameter("Pn_Periodo_gracia", OracleDbType.Decimal)).Value = sPerdioGracia;
            myCMD.Parameters.Add(new OracleParameter("Pn_cuotas_adicion", OracleDbType.Decimal)).Value = sCuotaAdicional;
            myCMD.Parameters.Add(new OracleParameter("pv_genera", OracleDbType.NVarchar2, 200)).Value = sGenera;
            myCMD.Parameters.Add(new OracleParameter("pn_num_cuota_dist", OracleDbType.Decimal)).Value = sNumCuotasDist;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_tabla", OracleDbType.NVarchar2, 200)).Value = sTipoTabla;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_difer_int_adic", OracleDbType.NVarchar2, 200)).Value = sDiferimientoAdi;
            myCMD.Parameters.Add(new OracleParameter("pv_terminal", OracleDbType.NVarchar2, 200)).Value = sTerminal;

            myCMD.Parameters.Add("C_TABLA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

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
                return r;
            }
        }

        ///Buscar posible Pre-ingreso de (Credito) Posibles Socios
        ///
        public DataSet ListaCreditoPosibleSocio(string sNumeroIdentificacion, out string OutUsuarioAsesor, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_solicitud_credito.P_POSIBLE_SOCIO_CRED", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pv_numero_identificacion", OracleDbType.Varchar2)).Value = sNumeroIdentificacion;

            OracleParameter paramterUsuarioAsesor = myCMD.Parameters.Add("pn_usuario_asesor", OracleDbType.NVarchar2, 100);
            paramterUsuarioAsesor.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 100);
            paramterError.Direction = ParameterDirection.Output;

            DataSet r = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
            OutUsuarioAsesor = paramterUsuarioAsesor.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterUsuarioAsesor.Value.ToString();

            return r;
        }


        //--09/09/2020--
        //--Credito/CredReestructuracionTabla.aspx
        public Boolean GuardarSolicitud(string sCodigoEmpresa, string sAccion, string sNumeroCredito, string sCodigoSocio,
                                        string sCodigoUsuario, string sObservaciones, string sDiasGracia, string sPeriodoGracia, string sCuotasPendiente,
                                        string sCuotasAdicion, string sValorIntDistrib, string sCuotasDistrib, string sDiferIntAdic, string sIntCalcPrimCuota, string sTotalIntDistribuir, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_SOLI_AUT_REPROGRAMA", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pv_accion", OracleDbType.NVarchar2)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_credito", OracleDbType.Decimal)).Value = sNumeroCredito;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pv_observaciones", OracleDbType.NVarchar2, 1000)).Value = sObservaciones;

            myCMD.Parameters.Add(new OracleParameter("pn_dias_gracia", OracleDbType.Decimal)).Value = sDiasGracia;

            myCMD.Parameters.Add(new OracleParameter("pn_periodo_gracia", OracleDbType.Decimal)).Value = sPeriodoGracia;

            myCMD.Parameters.Add(new OracleParameter("pn_cuotas_pendientes", OracleDbType.Decimal)).Value = sCuotasPendiente;
            myCMD.Parameters.Add(new OracleParameter("pn_cuotas_adicion", OracleDbType.Decimal)).Value = sCuotasAdicion;
            myCMD.Parameters.Add(new OracleParameter("pn_valor_int_distrib", OracleDbType.Decimal)).Value = sValorIntDistrib;
            myCMD.Parameters.Add(new OracleParameter("pn_num_cuotas_distrib", OracleDbType.Decimal)).Value = sCuotasDistrib;
            myCMD.Parameters.Add(new OracleParameter("pn_difer_int_adic", OracleDbType.Decimal)).Value = sDiferIntAdic;

            myCMD.Parameters.Add(new OracleParameter("pn_int_calc_prim_cuota", OracleDbType.Decimal)).Value = sIntCalcPrimCuota;
            myCMD.Parameters.Add(new OracleParameter("pn_total_int_distrib", OracleDbType.Decimal)).Value = sTotalIntDistribuir;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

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
                return r;
            }
        }

        //--09/09/2020--
        //--Credito/CredAutorizacionReprogramacion.aspx
        public Boolean GuardaAutorizacion(string sCodigoEmpresa, string sAccion, string sCodigoUsuario, DataTable dt, out string sPV_Error, out string sError)
        {
            Boolean r = true;
            sPV_Error = "";
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            sError = "";

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_SOLI_AUT_REPROGRAMA";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pv_accion", OracleDbType.NVarchar2)).Value = sAccion;
                myCMD.Parameters.Add(new OracleParameter("Pn_Numero_credito", OracleDbType.Decimal)).Value = dt.Rows[i]["Pn_Numero_credito"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_socio", OracleDbType.Decimal)).Value = dt.Rows[i]["Pn_codigo_socio"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("Pv_observaciones", OracleDbType.NVarchar2, 1000)).Value = dt.Rows[i]["Pv_observaciones"].ToString();

                myCMD.Parameters.Add(new OracleParameter("pn_dias_gracia", OracleDbType.Decimal)).Value = 0;

                myCMD.Parameters.Add(new OracleParameter("pn_periodo_gracia", OracleDbType.Decimal)).Value = 0;

                myCMD.Parameters.Add(new OracleParameter("pn_cuotas_pendientes", OracleDbType.Decimal)).Value = 0;
                myCMD.Parameters.Add(new OracleParameter("pn_cuotas_adicion", OracleDbType.Decimal)).Value = 0;
                myCMD.Parameters.Add(new OracleParameter("pn_valor_int_distrib", OracleDbType.Decimal)).Value = 0;
                myCMD.Parameters.Add(new OracleParameter("pn_num_cuotas_distrib", OracleDbType.Decimal)).Value = 0;
                myCMD.Parameters.Add(new OracleParameter("pn_difer_int_adic", OracleDbType.Decimal)).Value = 0;
                myCMD.Parameters.Add(new OracleParameter("pn_int_calc_prim_cuota", OracleDbType.Decimal)).Value = 0;
                myCMD.Parameters.Add(new OracleParameter("pn_total_int_distrib", OracleDbType.Decimal)).Value = 0;

                OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPV_Error = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

                if (!r || sPV_Error.Trim().Length != 0 || sError.Length != 0)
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

        //--09/09/2020--
        //--Credito/CredReestructuracionTabla.aspx
        public DataSet ConsultaReprogramacion(string sCodigoEmpresa, string sEstado, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_CONSULTA_REPROGRAMA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pv_estado", OracleDbType.NVarchar2)).Value = sEstado;

            myCMD.Parameters.Add("C_CONSULTA_REPROG", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //--18/06/2021--
        //--Credito/CredAdministradorUsuariosBandeja.aspx
        public DataSet _ListaUsuariosBandejas(string sCodigoEmpresa, string sOpcion, string sUsuarioBandejaActual, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_ADMIN_BANDEJA_REVISION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pv_opcion", OracleDbType.NVarchar2)).Value = sOpcion;
            myCMD.Parameters.Add(new OracleParameter("Pn_usuario_band_actual", OracleDbType.Decimal)).Value = sUsuarioBandejaActual;

            myCMD.Parameters.Add("C_USUARIOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //--09/09/2020--
        //--Credito/CredAutorizacionReprogramacion.aspx
        public Boolean ActualizarParametrosCredAgil(DataTable dt, out string sPV_Error, out string sError)
        {
            Boolean r = true;
            sPV_Error = "";
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            sError = "";

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_ACTUALIZA_PARAM_CRED_AGIL";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_valor", OracleDbType.Decimal)).Value = dt.Rows[i]["pn_valor"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_par_modulo", OracleDbType.NVarchar2)).Value = dt.Rows[i]["pv_par_modulo"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_par_codigo", OracleDbType.NVarchar2)).Value = dt.Rows[i]["pv_par_codigo"].ToString();

                OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPV_Error = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

                if (!r || sPV_Error.Trim().Length != 0 || sError.Length != 0)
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

        //--16/07/2021--
        //--Credito/AsignacionOficialCobranza.aspx
        public bool AsignacionMasiva(string sCodigoUsuario, string sCodigoBandeja, string sUsuCobActual, string sUsuCobNuevo, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_BANDEJA_COBRANZAS.P_REASIGNA_USU_COBR_MASIVO", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_bandeja", OracleDbType.Decimal)).Value = sCodigoBandeja;
            myCMD.Parameters.Add(new OracleParameter("pn_usu_cob_actual ", OracleDbType.Decimal)).Value = sUsuCobActual;
            myCMD.Parameters.Add(new OracleParameter("pn_usu_cob_nuevo ", OracleDbType.Decimal)).Value = sUsuCobNuevo;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            bool r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            if (!r || sError.Trim().Length != 0)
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

        //--05/08/2021--
        //--Credito/ImpresionActaCredito.aspx
        public DataSet _listaActas(string sCodigoUsuario, string sCodigoRol, string sNumeroActa, string sFechaInicial, string sFechaFinal, string sCabDetalle,
                                   out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BANDEJA_ANALISTAS.P_CONSULTA_ACTAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pv_rol", OracleDbType.NVarchar2)).Value = sCodigoRol;
            myCMD.Parameters.Add(new OracleParameter("Pn_numero_acta", OracleDbType.Decimal)).Value = sNumeroActa;
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pv_cab_detalle", OracleDbType.NVarchar2)).Value = sCabDetalle;

            myCMD.Parameters.Add("C_CONS_CAB_ACTAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CONS_DET_ACTAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //Metodo para ver la bandeja de los creditos que no han sido precalificados
        //18/0/2023
        public DataSet ListaPrecalificacionCredito(string sFechaInicial, string sFechaFinal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("coopcrea.PK_CREDITO_SMART.p_precalificacion_credito", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")).AddDays(1));

            myCMD.Parameters.Add("c_datos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //--27/04/2023
        //--CredBandejaCreditosVinculados.aspx
        public DataSet listaCreditosVinculados(string codigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_LISTA_CRED_VINCULADOS_GERENCIA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = codigoEmpresa;

            myCMD.Parameters.Add("C_PRE_APROBACION_CREDITOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_PRE_APROBACION_TC", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //--27/04/2023
        //--CredBandejaCreditosVinculados.aspx
        public Boolean guardarProcesosVinculados(string codigoEmpresa, string codigoVinculacion, string codigoAgencia, string codigoSucursal,
                                                 string codigoUsuario, string codigoMaquina, string codigoOpcion, DataTable dt, out string sPV_Error, out string sError)
        {
            int aux = 1;
            Boolean r = true;
            sPV_Error = "";
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            sError = "";

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_INSERTA_OPERACION_VINCULADO";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = codigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_OPERACION", OracleDbType.Decimal)).Value = dt.Rows[i]["numero_operacion"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = dt.Rows[i]["codigo_socio"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PV_TIPO_PROCESO", OracleDbType.NVarchar2)).Value = dt.Rows[i]["tipo_proceso"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PV_OBS_RECOMENDACION", OracleDbType.NVarchar2, 1000)).Value = dt.Rows[i]["obs_recomendaciones"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PV_estado_bandeja", OracleDbType.NVarchar2)).Value = dt.Rows[i]["estadoBandeja"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_cred_cod_vin", OracleDbType.Decimal)).Value = codigoVinculacion;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = codigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_maquina", OracleDbType.NVarchar2, 200)).Value = codigoMaquina;
                myCMD.Parameters.Add(new OracleParameter("pn_num_registro", OracleDbType.Decimal)).Value = aux;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_opcion", OracleDbType.NVarchar2, 200)).Value = codigoOpcion;

                OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPV_Error = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

                if (!r || sPV_Error.Trim().Length != 0 || sError.Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                aux++;
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }

        //--27/04/2023
        //--CredBandejaCreditosVinculados.aspx
        public DataSet listaOpeVinculadosConsejo(string codigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_LISTA_CRED_VINCULADOS_CONCEJO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = codigoEmpresa;

            myCMD.Parameters.Add("C_PRE_APROBACION_CREDITOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_PRE_APROBACION_TC", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //--04/09/2023
        //--Credito/SolicitudCredito.aspx
        public DataSet listaDeudorGarantes(string numeroCredito, string codigoSocio, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_LISTA_TITULAR_GARANTE", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = numeroCredito;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = codigoSocio;

            myCMD.Parameters.Add("C_LISTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //--04/09/2023
        //--Credito/SolicitudCredito.aspx
        public DataSet generaTokenDesem(string codigoEmpresa, string numeroCredito, string codigoSocio, string mcliNumeroId, string codigoSucursal,
                                        string codigoAgencia, string codigoUsuario, string nombreMaquina, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_GENERA_TOKEN_DESEM_CREDITO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = numeroCredito;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pv_mcli_numero_id", OracleDbType.NVarchar2)).Value = mcliNumeroId;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = codigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_cred_tok_nom_maq", OracleDbType.NVarchar2)).Value = nombreMaquina;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //--06/09/2023
        //--credito/SolicitudCredito.aspx
        public Boolean verificaTokenCredDesem(DataTable dt, out string sPV_Error, out string sError)
        {
            string primeraVez = "S";
            Boolean r = true;
            sPV_Error = "";
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            sError = "";

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_VALIDA_TOKEN_DESEM_CREDITO";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_token", OracleDbType.Decimal)).Value = dt.Rows[i]["token"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = dt.Rows[i]["numero_credito"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = dt.Rows[i]["codigo_socio"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_mcli_numero_id", OracleDbType.NVarchar2)).Value = dt.Rows[i]["mcli_numero_id"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_numero_token_gen", OracleDbType.Decimal)).Value = dt.Rows[i]["numero_token_gen"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_primera_vez", OracleDbType.NVarchar2)).Value = primeraVez;

                OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPV_Error = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

                if (!r || sPV_Error.Trim().Length != 0 || sError.Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                primeraVez = "N";
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }


        //--08/03/2024
        //--Datos de socio con codeudor
        public DataSet datos_socios_codeudor(string codigoPersona, string numeroCredito, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("P_DATOS_SOCIOS_COD", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PERSONA", OracleDbType.Decimal)).Value = codigoPersona;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_CREDITO", OracleDbType.Decimal)).Value = numeroCredito;

            myCMD.Parameters.Add("C_LISTADO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter0 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter0.Direction = ParameterDirection.Output;


            DataSet ds = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramter0.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter0.Value);

            return ds; ;
        }

        //--26/09/2023
        //--Credito/CredBandejaCredVinDirector.aspx
        public DataSet listaCredVinculadosDirector(string codigoEmpresa, string codigoSucursal, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_CRED_VINCULADOS_NEGOCIOS_APROB", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;

            myCMD.Parameters.Add("C_CONSULTA_CRED", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CONSULTA_TC", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;

        }

        //--23/10/2023
        //--Credito/CredBandejaCredVinDirector.aspx
        public DataSet secuenciaVinculado(out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_SECUENCIA_CRED_VICULADOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_SEQ_VINCUALDOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //--23/10/2023
        //--Credito/CredBandejaCredVinDirector.aspx
        public DataSet listaCreditosVinculadosImp(string credCodVin, string tipoProceso, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_LISTA_CREDITOS_VINCULADOS_IMP", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_cred_cod_vin", OracleDbType.Decimal)).Value = credCodVin;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_proceso", OracleDbType.NVarchar2, 200)).Value = tipoProceso;

            myCMD.Parameters.Add("C_LST_VINCUALDOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //--27/04/2023
        //--CredBandejaCreditosVinculados.aspx
        public Boolean guardarVinculadosGerente(string codigoEmpresa, DataTable dt, string tipoProceso, out string sPV_Error, out string sError)
        {
            Boolean r = true;
            sPV_Error = "";
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            sError = "";

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_INSERTA_OPERACION_GERENCIA";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = codigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_OPERACION", OracleDbType.Decimal)).Value = dt.Rows[i]["numero_operacion"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = dt.Rows[i]["codigo_socio"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PV_OBS_RECOMENDACION", OracleDbType.NVarchar2, 1000)).Value = dt.Rows[i]["obs_recomendaciones"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PV_estado_bandeja", OracleDbType.NVarchar2)).Value = dt.Rows[i]["estadoBandeja"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PV_TIPO_PROCESO", OracleDbType.NVarchar2)).Value = tipoProceso;

                OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPV_Error = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

                if (!r || sPV_Error.Trim().Length != 0 || sError.Length != 0)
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

        //--27/04/2023
        //--CredBandejaCreditosVinculados.aspx
        public Boolean guardarVinculadosConsejo(string codigoEmpresa, DataTable dt, string codigoSucursal, string codigoUsuario, string tipoProceso,
                                                string credCodigoVin, string codigoAgencia, string codigoMaquina, string codigoOpcion,
                                                out string sPV_Error, out string sError)
        {
            int aux = 1;
            Boolean r = true;
            sPV_Error = "";
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            sError = "";

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_INSERTA_OPERACION_CONSEJO";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = codigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_OPERACION", OracleDbType.Decimal)).Value = dt.Rows[i]["numero_operacion"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = dt.Rows[i]["codigo_socio"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PV_OBS_RECOMENDACION", OracleDbType.NVarchar2, 1000)).Value = dt.Rows[i]["obs_recomendaciones"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PV_estado_bandeja", OracleDbType.NVarchar2)).Value = dt.Rows[i]["estadoBandeja"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = codigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("PV_TIPO_PROCESO", OracleDbType.NVarchar2, 200)).Value = tipoProceso;
                myCMD.Parameters.Add(new OracleParameter("pn_cred_cod_vin", OracleDbType.Decimal)).Value = credCodigoVin;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = codigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_maquina", OracleDbType.NVarchar2, 200)).Value = codigoMaquina;
                myCMD.Parameters.Add(new OracleParameter("pn_num_registro", OracleDbType.Decimal)).Value = aux;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_opcion", OracleDbType.NVarchar2, 200)).Value = codigoOpcion;

                OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPV_Error = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

                if (!r || sPV_Error.Trim().Length != 0 || sError.Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                aux++;
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }

        //--29/04/2024
        //--CredBandejaCreditosVinculados.aspx
        public Boolean actualizaVinculadosConsejo(DataTable dt, string credCodigoVin, out string sPV_Error, out string sError)
        {
            int aux = 1;
            Boolean r = true;
            sPV_Error = "";
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            sError = "";

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_ACTUALIZA_OPERACIONES_CONSEJO";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_cred_cod_vin", OracleDbType.Decimal)).Value = credCodigoVin;
                myCMD.Parameters.Add(new OracleParameter("pn_num_registro", OracleDbType.Decimal)).Value = aux;
                myCMD.Parameters.Add(new OracleParameter("pn_numero_operacion", OracleDbType.Decimal)).Value = dt.Rows[i]["numero_operacion"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = dt.Rows[i]["codigo_socio"].ToString();

                OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPV_Error = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

                if (!r || sPV_Error.Trim().Length != 0 || sError.Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                aux++;
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }

        //--30/09/2024
        //--SolicitudCredito.aspx
        public DataSet GetZonaDeRiesgoSocio(string codigoSocio, out string sError)
        {
            DataSet info = null;
            string query = @"SELECT
                                a.direccion,
                                a.nombres,
                                (
                                    SELECT
                                        nivel_riesgo
                                    FROM
                                        vimacoop.sifv_zonas_riesgo
                                    WHERE
                                        codigo_core = a.direccion
                                ) AS nivel_riesgo
                            FROM
                                (
                                    SELECT
                                        codigo_pais
                                        || '-'
                                        || codigo_provincia
                                        || '-'
                                        || codigo_ciudad
                                        || '-'
                                        || codigo_parroquia                     AS direccion,
                                        coopcrea.f_nombre_socio(codigo_persona) AS nombres
                                    FROM
                                        vimacoop.pers_direcciones
                                    WHERE
                                            codigo_persona = :codigosocio
                                        AND principal = 1
                                        AND estado = 1
                                ) a";

            try
            {
                OracleCommand myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = query,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":CodigoSocio", OracleDbType.Int64, codigoSocio, ParameterDirection.Input);

                info = DevolverDataSet(myCMD, out sError);

                return info;
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);
                int linea = frame.GetFileLineNumber();

                sError = "Exception: " + ex.ToString() + "Linea: " + linea;
                return info;
            }
        }

        public DataSet sConsultaTablasCuotas(string sNumeroCredito, string sNumeroCuotas, string sCodigoUsuario, string sTerminal,
                                         string sGenera, string sNumCuotDist, string sIniFin, out string sOUTNumeroCuotas, out string sOUTCuotDistr, out string sOUTIniFin, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ALIVIO_FINANCIERO.P_TABLAS_ALIVIO_ELECTRICO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_numero_credito", OracleDbType.Decimal)).Value = sNumeroCredito;

            OracleParameter paramterNroCuotas = myCMD.Parameters.Add("Pn_NroCuotas", OracleDbType.Decimal);
            paramterNroCuotas.Direction = ParameterDirection.InputOutput;
            paramterNroCuotas.Value = sNumeroCuotas;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_terminal", OracleDbType.NVarchar2)).Value = sTerminal;
            myCMD.Parameters.Add(new OracleParameter("pv_genera", OracleDbType.NVarchar2)).Value = sGenera;

            OracleParameter paramterCuotDist = myCMD.Parameters.Add("Pn_Nro_cuotas_dist", OracleDbType.Decimal);
            paramterCuotDist.Direction = ParameterDirection.InputOutput;
            paramterCuotDist.Value = sNumCuotDist;

            OracleParameter paramterIniFin = myCMD.Parameters.Add("Pv_Forma_ini_final", OracleDbType.NVarchar2);
            paramterIniFin.Direction = ParameterDirection.InputOutput;
            paramterIniFin.Value = sIniFin;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_TABLA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);
            if (sError.Trim().Length > 0)
            {
                sOUTNumeroCuotas = null;
                sOUTCuotDistr = null;
                sOUTIniFin = null;
                sPVError = null;
                return dt;
            }

            sOUTNumeroCuotas = paramterNroCuotas.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterNroCuotas.Value.ToString();
            sOUTCuotDistr = paramterCuotDist.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCuotDist.Value.ToString();
            sOUTIniFin = paramterIniFin.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterIniFin.Value.ToString();
            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //--23/01/2025
        //-- ~/credito/SolicitudCondonaciones.aspx
        public Boolean guardarCondonacion(string codigoEmpresa, string sNumCredito, string sCodigoSocio, string sEstadoBandeja, string sPorcIntCondonacion, string sInteresCondonar,
                                          string sPorcMoraCondonar, string sMoraCondonar, string sCodigoUsuario, string sObservacion, string sCodigoSucursal, out string sPV_Error, out string sError)
        {
            Decimal sDecimal;
            Boolean r = true;
            sPV_Error = "";
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            sError = "";

            myCMD = new OracleCommand();
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_CREDITOS_CONDONACION.P_INSERTA_CONDONACION";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CREDITO", OracleDbType.Decimal)).Value = sNumCredito;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("PV_ESTADO_BANDEJA", OracleDbType.NVarchar2, 1)).Value = sEstadoBandeja;
            myCMD.Parameters.Add(new OracleParameter("PN_INTERES_CONDONAR", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sInteresCondonar, out sDecimal) ? sDecimal : 0); ;
            myCMD.Parameters.Add(new OracleParameter("PN_PORC_INT_CONDONAR", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sPorcIntCondonacion, out sDecimal) ? sDecimal : 0); ;
            myCMD.Parameters.Add(new OracleParameter("PN_MORA_CONDONAR", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sMoraCondonar, out sDecimal) ? sDecimal : 0); ;
            myCMD.Parameters.Add(new OracleParameter("PN_PORC_MORA_CONDONAR", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sPorcMoraCondonar, out sDecimal) ? sDecimal : 0); ;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACION", OracleDbType.NVarchar2, 1000)).Value = sObservacion;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = sCodigoSucursal;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPV_Error = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            if (!r || sPV_Error.Trim().Length != 0 || sError.Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }


        //23-01-2025
        //--  ~/credito/SolicitudCondonaciones.aspx
        public DataSet devuelveSolicitudesCondonacion(string sTipoBusqueda, string sFechaIni, string sFechaFinal, out string sPv_Error, out string sError)
        {//pagoscredito.aspx
            OracleCommand myCMD = new OracleCommand("PK_CREDITOS_CONDONACION.P_BANDEJA_SOLICONDONACION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIni).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add("c_creditos_condonacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 2000);
            paramter2.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            //sPv_Error = paramter2.Value.ToString();
            sPv_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            return dt;
        }

        //22-01-2025
        // solicitudesConodonacion.aspx 
        public DataSet devuelveCreditosCondonacion(string sCodEmp, string sCodMoneda, string sCodSocio, out string sPv_Error, out string sError)
        {//pagoscredito.aspx
            OracleCommand myCMD = new OracleCommand("PK_CREDITOS_CONDONACION.P_VERCREDITOSCONDONACION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodSocio;

            myCMD.Parameters.Add("c_creditos_socio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_cred_condona_devuelta", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 2000);
            paramter2.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            //sPv_Error = paramter2.Value.ToString();
            sPv_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            return dt;
        }

        //24-03-2025
        // solicitudesConodonacion.aspx 
        public DataSet devuelveCuotasCondonacion(string sNumcredito, out string sPv_Error, out string sError)
        {//pagoscredito.aspx
            OracleCommand myCMD = new OracleCommand("PK_CREDITOS_CONDONACION.P_CUOTAS_CREDITO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_numero_credito", OracleDbType.Decimal)).Value = sNumcredito;
            myCMD.Parameters.Add("c_cred_condonacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 2000);
            paramter2.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            //sPv_Error = paramter2.Value.ToString();
            sPv_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            return dt;
        }

        public Boolean GuardarObservacionInternaJuridico(int numeroCredito, int idObservacion, string codigo_usuario, string codigoJefeAgencia, string codUsrAgencia, string correo, string envioBody,
                                                        out string sPVError, out string sError)
        {
            Boolean r = true;
            sPVError = "";
            sError = "";
            cn.Open();
            OracleTransaction myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);

            try
            {
                
                OracleCommand insertCMD = new OracleCommand();
                insertCMD.Transaction = myTrans;
                insertCMD.Connection = cn;

                insertCMD.CommandText = @"insert into COOPCREA.CRED_CREDITOS_BDJ_JRD_OBSR_INTERNA(id_secuencial, numero_credito, id_observacion_interna, usuario_registro, fecha_registro, 
                usuario_jefe_agencia, codigo_sucursal_jefe, correo_envio, texto_envio) 
                values((select count(*) + 1 from COOPCREA.CRED_CREDITOS_BDJ_JRD_OBSR_INTERNA), :numeroCredito, :idObservacion, :codUsuario, sysdate, :codigoJefeAgencia, :codUsrAgencia, :correo, :envioBody) ";
                insertCMD.CommandType = CommandType.Text;
                insertCMD.Parameters.Add(new OracleParameter("numeroCredito", OracleDbType.Decimal)).Value = numeroCredito;
                insertCMD.Parameters.Add(new OracleParameter("idObservacion", OracleDbType.Decimal)).Value = idObservacion;                    
                insertCMD.Parameters.Add(new OracleParameter("codusuario", OracleDbType.Decimal)).Value = decimal.Parse(codigo_usuario);
                insertCMD.Parameters.Add(new OracleParameter("codigoJefeAgencia", OracleDbType.Decimal)).Value = decimal.Parse(codigoJefeAgencia);
                insertCMD.Parameters.Add(new OracleParameter("codUsrAgencia", OracleDbType.Decimal)).Value = decimal.Parse(codUsrAgencia);
                insertCMD.Parameters.Add(new OracleParameter("correo", OracleDbType.Varchar2, 100)).Value = correo;                
                insertCMD.Parameters.Add(new OracleParameter("envioBody", OracleDbType.Varchar2, 500)).Value = envioBody;
                // Ejecutar INSERT
                insertCMD.ExecuteNonQuery();
                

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
