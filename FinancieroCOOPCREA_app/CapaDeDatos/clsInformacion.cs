using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Oracle.DataAccess.Client;
using CapaDatosObjetos;
using System.Collections;
using Oracle.DataAccess.Types;

namespace CapaDeDatos
{
    public class clsInformacion : clsConectar
    {
        public clsInformacion(objGeneral obj)
            : base(obj)
        { }

        public DataSet CargarMoneda(string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.p_moneda", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("c_moneda", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        } 

        public DataSet CargarTipoPersona(string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.p_tipo_persona", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("c_tipo_persona", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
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

        public DataSet CargarProducto_estcue(string sCodigoUsuario, string sCodigoMoneda, string sTipoCliente,
                                string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.p_productos_estcue", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_cliente", OracleDbType.Decimal)).Value = sTipoCliente;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("C_PRODUCTOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarCodigoTRX(string sCodigoUsuario, string sCodigoProducto, string sCodigoMoneda, string sTipoCliente,
                                        string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.P_TRANSACCIONES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_cliente", OracleDbType.Decimal)).Value = sTipoCliente;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("C_TRANSACCIONES_TN", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }


        public DataSet CargarCodigoTRX_OT(string sCodigoUsuario, string sCodigoMoneda, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.P_TRANSACCIONES_OT", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("C_TRANSACCIONES_OT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarConceptosTRX(string sCodigoUsuario, string sCodigoProducto, string sCodigoMoneda, string sTipoCliente,
                                       string sCodigoTRX, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.P_CONCEPTOS_TRANSACCION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_cliente", OracleDbType.Decimal)).Value = sTipoCliente;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTRX;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("c_conceptos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarConceptosTRX_OT(string sCodigoUsuario, string sCodigoMoneda, string sCodigoTRX_OT, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.P_CONCEPTOS_TRANSACCION_OT", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_ot_transaccion", OracleDbType.Decimal)).Value = sCodigoTRX_OT;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("c_conceptos_ot", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet _listaConceptos(string sCodigoMoneda, string sCodigoTRX_OT, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.P_LISTA_CONCEPTOS_OT", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_ot_transaccion", OracleDbType.Decimal)).Value = sCodigoTRX_OT;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("c_conceptos_ot", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarP_Cuentas_Socios(string sCodigoProducto, string sCodigoMoneda, string sTipoCliente,
                                                string sCodigoEmpresa, string sFiltro, string sFiltroCed, string sFiltroCod, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ESTADO_CUENTA.P_CUENTAS_SOCIOS", cn);//PK_TRANSACCIONES.P_CUENTAS_SOCIOS
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_cliente", OracleDbType.Decimal)).Value = sTipoCliente;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pv_filtro", OracleDbType.NVarchar2, 200)).Value = sFiltro;
            myCMD.Parameters.Add(new OracleParameter("pv_filtro_cedula", OracleDbType.NVarchar2, 200)).Value = sFiltroCed;
            myCMD.Parameters.Add(new OracleParameter("pv_filtro_codigo", OracleDbType.NVarchar2, 200)).Value = sFiltroCod;
            myCMD.Parameters.Add("c_socios_clientes_cuentas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        /// Cuentas Menores de Edad
        /// 13-03-2020
        public DataSet CargarPCuentasMenores(string sCodigoProducto, string sCodigoMoneda, string sTipoCliente,
                                        string sCodigoEmpresa, string sFiltro, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ESTADO_CUENTA.P_CUENTAS_MENORES", cn);//PK_TRANSACCIONES.P_CUENTAS_SOCIOS
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_cliente", OracleDbType.Decimal)).Value = sTipoCliente;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pv_filtro", OracleDbType.NVarchar2, 200)).Value = sFiltro;
            myCMD.Parameters.Add("c_cuentas_menores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet Cargar_Cuenta_Socio(string sCodigoProducto, string sCodigoMoneda, string sTipoCliente,
                                                string sCodigoEmpresa, string sCuenta, out string sMensajeria,
                                                out string sPv_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.P_OBTIENE_CUENTA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_NumeroCuenta", OracleDbType.NVarchar2)).Value = sCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_cliente", OracleDbType.Decimal)).Value = sTipoCliente;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("c_cuentas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_firmantes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Mensajeria", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;
            DataSet d = DevolverDataSet(myCMD, out sError);
            sMensajeria = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            sPv_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            //sPv_Error = paramter2.Value.ToString();
            return d;
        }

        public DataSet p_obtiene_pais_ResidFiscal(string sCodSocio, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_solicitud_socios.p_pais_resid_fiscal", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("C_PAISES_RESID_FISCAL", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet p_obtine_accionistas(string sCodSocio, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_solicitud_socios.P_OBTIENE_ACCIONISTAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add("C_CONSEJO_ACCIONISTAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }


        public DataSet p_obtiene_socios_retiro(string sCodSoc, string sCodigoMoneda, string sTipCli,
                                               string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_transacciones.p_obtiene_socios", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.NVarchar2)).Value = sCodSoc;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("pn_tipo_cliente", OracleDbType.Decimal)).Value = sTipCli;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("c_socios", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarDatosEfectivo(string sCodigoEmpresa, string sCodigoMoneda, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.P_DESGLOSE_EFECTIVO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add("c_desglose_efectivo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarDatosCheques(string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.P_SELECCION_CHEQUES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("C_PER_EFEC", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BANCOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarDatosConfigurables(string sCodigoEmpresa, string sCodigoMoneda, string sTipoCliente, string sCodigoProducto,
                                        string sCodigoTransaccion, string sCodigoConcepto, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.P_CONFIGURA_TRANSACCION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_cliente", OracleDbType.Decimal)).Value = sTipoCliente;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodigoConcepto;
            myCMD.Parameters.Add("C_CONFIGURA_TRANSACCION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarDatosConfigurables_OT(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoOTTransaccion,
                                                    string sCodigoOTConcepto, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.P_CONFIGURA_TRANSACCION_OT", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_ot_transaccion", OracleDbType.Decimal)).Value = sCodigoOTTransaccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto_ot", OracleDbType.Decimal)).Value = sCodigoOTConcepto;
            myCMD.Parameters.Add("C_CONFIGURA_TRANSACCION_OT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public string ValidaAperturaCaja(string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigoMoneda,
                                        string sTipoCliente, string sCodigoProducto, string sCodigoTransaccion, string sCodigoConcepto,
                                        string sCodigoUsuario, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.P_VALIDA_APERTURA_CAJA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_cliente", OracleDbType.Decimal)).Value = sTipoCliente;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodigoConcepto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            //myCMD.Parameters.Add("Pn_Codigo_Usuario", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 100);
            paramter1.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            return paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
        }

        public string ValidaAperturaCaja_OT(string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigoMoneda,
                                        string sCodigoUsuario, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.P_VALIDA_APERTURA_CAJA_OT", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            //myCMD.Parameters.Add("Pn_Codigo_Usuario", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 100);
            paramter1.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            return paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
        }

        public DataSet CargarDatosCuentasBancos(string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.P_CUENTAS_BANCOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("C_CUENTAS_BANCOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarDatosSql(string sQsl, out string sError)
        {
            OracleCommand myCMD = new OracleCommand(sQsl, cn);
            myCMD.CommandType = CommandType.Text;
            return DevolverDatasetFunciones(myCMD, out sError);
        }


        public DataSet CargarActividadProductoEmpresa(string sCodigoEmpresa, string sCodigoMoneda, out string sError)
        {
            OracleCommand comd = new OracleCommand("PK_CERTIFICADO_DEPOSITO_GEN.P_ACTIVIDAD_PRODUCTO", cn);
            comd.CommandType = CommandType.StoredProcedure;
            comd.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.NVarchar2)).Value = sCodigoEmpresa;
            comd.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.NVarchar2)).Value = sCodigoMoneda;
            comd.Parameters.Add("C_ACTIVIDAD_PRODUCTO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            comd.Parameters.Add("C_PERIODICIDAD", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(comd, out sError);
        }

        public DataSet Cargar_Cuenta_Socio_Certificados(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoSocio, string sCodigoUsuario, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CERTIFICADO_DEPOSITO_GEN.P_OBTIENE_CUENTAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 100);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CUENTAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_INFO_SOCIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public DataSet CargarP_Certificados_Socios(string sCodigoEmpresa, string sFiltro, string sFiltroCed, string sFiltroCod, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CERTIFICADO_DEPOSITO_GEN.P_OBTIENE_SOCIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pv_Filtro", OracleDbType.NVarchar2)).Value = sFiltro;
            myCMD.Parameters.Add(new OracleParameter("pv_filtro_cedula", OracleDbType.NVarchar2)).Value = sFiltroCed;
            myCMD.Parameters.Add(new OracleParameter("pv_filtro_codigo", OracleDbType.NVarchar2)).Value = sFiltroCod;
            myCMD.Parameters.Add("c_obtiene_socio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }


        public DataSet CargarP_Certificados_Parametros(string sCodigoMoneda, string sCodigoActFina, string sCodigoEmpresa,
                                   string sCodigoProdCert, string sCodigoTipoCli, string sCodigoUsuario, string dCapital,
                                   string dDiasPlazo, string sTipoFormaPago, string sPorcentajeImpRenta, string sCodigoSocio, out ArrayList Arr, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CERTIFICADO_DEPOSITO_GEN.P_CARGA_PARAMETROS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_act_financiera", OracleDbType.Decimal)).Value = sCodigoActFina;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Prod_Certificado", OracleDbType.Decimal)).Value = sCodigoProdCert;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Tipo_cli", OracleDbType.Decimal)).Value = sCodigoTipoCli;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Capital", OracleDbType.Decimal)).Value = dCapital;
            myCMD.Parameters.Add(new OracleParameter("Pn_Diasplazo", OracleDbType.Decimal)).Value = dDiasPlazo;
            myCMD.Parameters.Add(new OracleParameter("Pv_Forma_pago_Interes", OracleDbType.NVarchar2, 100)).Value = sTipoFormaPago;
            myCMD.Parameters.Add(new OracleParameter("Pn_Porcentaje_Imp_Renta", OracleDbType.Decimal)).Value = sPorcentajeImpRenta;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;

            myCMD.Parameters.Add("C_PARAMETROS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            OracleParameter paramter0 = myCMD.Parameters.Add("Pn_Permiso_Cambia_Int", OracleDbType.Decimal);
            paramter0.Direction = ParameterDirection.Output;
            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Tiene_Retencion", OracleDbType.NVarchar2, 100);
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = myCMD.Parameters.Add("Pn_Tasa_Interes", OracleDbType.Decimal);
            paramter2.Direction = ParameterDirection.Output;
            OracleParameter paramter3 = myCMD.Parameters.Add("Pn_Interes", OracleDbType.Decimal);
            paramter3.Direction = ParameterDirection.Output;
            OracleParameter paramter4 = myCMD.Parameters.Add("Pn_Interes_Mensual", OracleDbType.Decimal);
            paramter4.Direction = ParameterDirection.Output;
            OracleParameter paramter5 = myCMD.Parameters.Add("Pn_ret_impuestos", OracleDbType.Decimal);
            paramter5.Direction = ParameterDirection.Output;
            OracleParameter paramter6 = myCMD.Parameters.Add("Pn_total", OracleDbType.Decimal);
            paramter6.Direction = ParameterDirection.Output;
            OracleParameter paramter7 = myCMD.Parameters.Add("Pd_fecha_Vencimiento", OracleDbType.Date);
            paramter7.Direction = ParameterDirection.Output;

            OracleParameter paramter8 = myCMD.Parameters.Add("pv_dia_vencimiento", OracleDbType.NVarchar2, 200);
            paramter8.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            Arr = new ArrayList();
            Arr.Add(Convert.ToString(paramter0.Value));
            Arr.Add(Convert.ToString(paramter1.Value));
            Arr.Add(Convert.ToString(paramter2.Value));
            Arr.Add(Convert.ToString(paramter3.Value));
            Arr.Add(Convert.ToString(paramter4.Value));
            Arr.Add(Convert.ToString(paramter5.Value));
            Arr.Add(Convert.ToString(paramter6.Value));
            Arr.Add(Convert.ToString(paramter7.Value));
            Arr.Add(Convert.ToString(paramter8.Value));

            return dt;

        }


        public DataSet CargarP_Certificados_ParamCambiaTasaInt(string sCodigoMoneda, string sCodigoActFina, string sCodigoEmpresa,
                                   string sCodigoProdCert, string sCodigoTipoCli, string sCodigoUsuario, string dCapital,
                                   string dDiasPlazo, string sTipoFormaPago, string sPorcentajeImpRenta, string sTasaInteres, string sCodSocio,
                                   out ArrayList Arr, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CERTIFICADO_DEPOSITO_GEN.P_CARGA_PARAM_CAMBIA_TASA_INT", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_act_financiera", OracleDbType.Decimal)).Value = sCodigoActFina;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Prod_Certificado", OracleDbType.Decimal)).Value = sCodigoProdCert;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Tipo_cli", OracleDbType.Decimal)).Value = sCodigoTipoCli;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Capital", OracleDbType.Decimal)).Value = dCapital;
            myCMD.Parameters.Add(new OracleParameter("Pn_Diasplazo", OracleDbType.Decimal)).Value = dDiasPlazo;
            myCMD.Parameters.Add(new OracleParameter("Pv_Forma_pago_Interes", OracleDbType.NVarchar2, 100)).Value = sTipoFormaPago;
            myCMD.Parameters.Add(new OracleParameter("Pn_Porcentaje_Imp_Renta", OracleDbType.Decimal)).Value = sPorcentajeImpRenta;
            myCMD.Parameters.Add(new OracleParameter("Pv_Tasa_Interes", OracleDbType.Decimal)).Value = sTasaInteres;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_socio", OracleDbType.Decimal)).Value = sCodSocio;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Tiene_Retencion", OracleDbType.NVarchar2, 100);
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = myCMD.Parameters.Add("Pn_Interes", OracleDbType.Decimal);
            paramter2.Direction = ParameterDirection.Output;
            OracleParameter paramter3 = myCMD.Parameters.Add("Pn_Interes_Mensual", OracleDbType.Decimal);
            paramter3.Direction = ParameterDirection.Output;
            OracleParameter paramter4 = myCMD.Parameters.Add("Pn_ret_impuestos", OracleDbType.Decimal);
            paramter4.Direction = ParameterDirection.Output;
            OracleParameter paramter5 = myCMD.Parameters.Add("Pn_total", OracleDbType.Decimal);
            paramter5.Direction = ParameterDirection.Output;
            OracleParameter paramter6 = myCMD.Parameters.Add("Pd_fecha_Vencimiento", OracleDbType.Date);
            paramter6.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            Arr = new ArrayList();
            Arr.Add(Convert.ToString(paramter1.Value));
            Arr.Add(Convert.ToString(paramter2.Value));
            Arr.Add(Convert.ToString(paramter3.Value));
            Arr.Add(Convert.ToString(paramter4.Value));
            Arr.Add(Convert.ToString(paramter5.Value));
            Arr.Add(Convert.ToString(paramter6.Value));

            return dt;
        }

        public ArrayList CargarCambio_Retencion(string sCodigoActFina, string sCodigoEmpresa, string sCodigoProdCert,
                                    string sCodigoTipoCli, string dCapital, string dDiasPlazo, string dTasaInt, string sTieneRetencion,
                                    string sTipoFormaPago, string sPorcentajeImpRenta, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CERTIFICADO_DEPOSITO_GEN.P_CAMBIA_RETENCION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_act_financiera", OracleDbType.Decimal)).Value = sCodigoActFina;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Prod_Certificado", OracleDbType.Decimal)).Value = sCodigoProdCert;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Tipo_cli", OracleDbType.Decimal)).Value = sCodigoTipoCli;
            myCMD.Parameters.Add(new OracleParameter("Pn_Capital", OracleDbType.Decimal)).Value = dCapital;
            myCMD.Parameters.Add(new OracleParameter("Pn_Diasplazo", OracleDbType.Decimal)).Value = dDiasPlazo;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tasa_Interes", OracleDbType.Decimal)).Value = dTasaInt;
            myCMD.Parameters.Add(new OracleParameter("Pv_Tiene_Retencion", OracleDbType.NVarchar2, 100)).Value = sTieneRetencion;
            myCMD.Parameters.Add(new OracleParameter("Pv_Forma_pago_Interes", OracleDbType.NVarchar2, 100)).Value = sTipoFormaPago;
            myCMD.Parameters.Add(new OracleParameter("Pn_Porcentaje_Imp_Renta", OracleDbType.Decimal)).Value = sPorcentajeImpRenta;

            OracleParameter paramter0 = myCMD.Parameters.Add("Pn_Interes", OracleDbType.Decimal);
            paramter0.Direction = ParameterDirection.Output;
            OracleParameter paramter1 = myCMD.Parameters.Add("Pn_Interes_Mensual", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = myCMD.Parameters.Add("Pn_ret_impuestos", OracleDbType.Decimal);
            paramter2.Direction = ParameterDirection.Output;
            OracleParameter paramter3 = myCMD.Parameters.Add("Pn_total", OracleDbType.Decimal);
            paramter3.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            ArrayList Arr = new ArrayList();
            Arr.Add(Convert.ToString(paramter0.Value));
            Arr.Add(Convert.ToString(paramter1.Value));
            Arr.Add(Convert.ToString(paramter2.Value));
            Arr.Add(Convert.ToString(paramter3.Value));
            return Arr;
        }

        public DataSet CargarProductoOrigen(string sCodigoMoneda, string sTipoCliente, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.P_PRODUCTOS_ORIGEN", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_cliente", OracleDbType.Decimal)).Value = sTipoCliente;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("C_PRODUCTOS_ORIGEN", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarP_TRANSACCIONESOrigen(string sCodigoEmpresa, string sCodigoMoneda, string sTipoCliente, string sCodigoProducto, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.P_TRANSACCIONES_ORIGEN", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_cliente", OracleDbType.Decimal)).Value = sTipoCliente;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add("C_TRANSACCIONES_ORIGEN", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarP_CONCEPTOS_TRANSACCIONOrigen(string sCodigoEmpresa, string sCodigoMoneda, string sTipoCliente, string sCodigoProducto,
                                                            string sCodigoTransaccion, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.P_CONCEPTOS_TRANSACCION_ORIGEN", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_cliente", OracleDbType.Decimal)).Value = sTipoCliente;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccion;
            myCMD.Parameters.Add("C_CONCEPTOS_ORIGEN", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarProductoDestino(string sCodigoMoneda, string sTipoCliente, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.P_PRODUCTOS_DESTINO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_cliente", OracleDbType.Decimal)).Value = sTipoCliente;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("C_PRODUCTOS_DESTINO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarP_TRANSACCIONESDestino(string sCodigoEmpresa, string sCodigoMoneda, string sTipoCliente, string sCodigoProducto, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.P_TRANSACCIONES_DESTINO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_cliente", OracleDbType.Decimal)).Value = sTipoCliente;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add("C_TRANSACCIONES_DESTINO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarP_CONCEPTOS_TRANSACCIONDestino(string sCodigoEmpresa, string sCodigoMoneda, string sTipoCliente, string sCodigoProducto,
                                                            string sCodigoTransaccion, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.P_CONCEPTOS_TRANSACCION_DEST", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_cliente", OracleDbType.Decimal)).Value = sTipoCliente;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccion;
            myCMD.Parameters.Add("C_CONCEPTOS_DESTINO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarP_LISTA_TRANSFER(string sCodigoEmpresa, string sNumCuenta, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.P_LISTA_TRANSFER", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_Numero_cuenta", OracleDbType.Decimal)).Value = sNumCuenta;
            myCMD.Parameters.Add("C_LISTA_TRANSFER", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarP_BUSCA_TRANSFER(string sCodigoEmpresa, string sNumCuenta, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.P_BUSCA_TRANSFER", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Transfer", OracleDbType.Decimal)).Value = sNumCuenta;
            myCMD.Parameters.Add("C_BUSCA_TRANSFER", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CUENTAS_ORIGEN", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CUENTAS_DESTINO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }


        /******************************************************************************************************************************************
         * ****************************************************************************************************************************************
         * *************************************  JOSE ********************************************************************************************
         * ****************************************************************************************************************************************
         * ***************************************************************************************************************************************/


        public DataSet CargarMonedaTipo(string sCodigoEmpresa, out string sError)
        {//José (aperturaCaja.aspx) VV
            OracleCommand comd = new OracleCommand("pk_transacciones.P_MONEDA", cn);
            comd.CommandType = CommandType.StoredProcedure;
            comd.Parameters.Add(new OracleParameter("Pn_codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            comd.Parameters.Add("C_MONEDA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(comd, out sError);
        }

        public DataSet CargarDatosChequesDesglose(string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, out string sError)
        {//jose (aperturaCaja.aspx) VV
            OracleCommand myCMD = new OracleCommand("PK_APERTURA_CAJA_TN.P_CARGA_CHEQUES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add("C_CHEQUES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public string validaAperturaCajaAP(string sCodigoUsuario, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigoMoneda, out string sError)
        {

            string sVError;
            OracleCommand myCMD = new OracleCommand("PK_APERTURA_CAJA_TN.P_VALIDA_APERTURA_CAJA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 100);
            paramter1.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            sVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            //sVError = Convert.ToString(paramter1.Value);
            return sVError;
        }

        public DataSet CargarDatosEfectivoAP(string sCodigoEmpresa, string sCodigoMoneda, out string sError)
        {//jose (aperturaCaja.aspx) VV
            OracleCommand myCMD = new OracleCommand("pk_transacciones.p_desglose_efectivo", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add("C_DESGLOSE_EFECTIVO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public string validaAperturaCajaGrabarAP(string sCodigoUsuario, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigoMoneda, out string sError)
        {//jose (aperturaCaja.aspx) V
            string sVError;
            OracleCommand myCMD = new OracleCommand("PK_APERTURA_CAJA_TN.P_VALIDA_APERTURA_AL_GRABAR", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 100);
            paramter1.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            sVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            //sVError = Convert.ToString(paramter1.Value);
            return sVError;
        }


        public DataSet devuelveEfectivoBuscaApertura(string sCodEmp, string sCodigoMoneda, string sCodMovimiento, out string sError)
        {//aperturaCaja.aspx busquedas
            OracleCommand myCMD = new OracleCommand("pk_apertura_caja_tn.p_busqueda_desgolse_efectivo", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento_ot", OracleDbType.Decimal)).Value = sCodMovimiento;

            myCMD.Parameters.Add("c_carga_efectivo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }



        public DataSet CargarCerramientoCaja(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoSucursal, string sCodigoAgencia,
            string sFecha, string sCodigoUsuario, out string sNumeroApertura, out string sFechaHoraApertura, out string sAperturaEfec,
            out string sAperturaCheque, out string sCodigoMovimiento, out string sSadoEfectivo, out string sArqueoCheque, out string sPVError,
            out string sError)
        { //Jose (cierreCaja.aspx) VV

            OracleCommand myCMD = new OracleCommand("PK_CIERRE_CAJA.P_VALIDA_APERTURA_CAJA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("Pd_Fecha", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecha).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter paramter1 = myCMD.Parameters.Add("Ln_numero_apertura", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = myCMD.Parameters.Add("pv_fecha_hora_apertura", OracleDbType.NVarchar2, 200);
            paramter2.Direction = ParameterDirection.Output;
            OracleParameter paramter3 = myCMD.Parameters.Add("Ln_apertura_efectivo", OracleDbType.Decimal);
            paramter3.Direction = ParameterDirection.Output;
            OracleParameter paramter4 = myCMD.Parameters.Add("Ln_apertura_cheque", OracleDbType.Decimal);
            paramter4.Direction = ParameterDirection.Output;
            OracleParameter paramter5 = myCMD.Parameters.Add("Ln_codigo_movimiento_ot", OracleDbType.Decimal);
            paramter5.Direction = ParameterDirection.Output;
            OracleParameter paramter6 = myCMD.Parameters.Add("Ln_Sado_efectivo", OracleDbType.Decimal);
            paramter6.Direction = ParameterDirection.Output;
            OracleParameter paramter7 = myCMD.Parameters.Add("Ln_arqueo_cheque", OracleDbType.Decimal);
            paramter7.Direction = ParameterDirection.Output;
            OracleParameter paramter8 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter8.Direction = ParameterDirection.Output;

            DataSet r = DevolverDataSet(myCMD, out sError);
            sNumeroApertura = Convert.ToString(paramter1.Value);
            sFechaHoraApertura = paramter2.Value.ToString();
            sAperturaEfec = Convert.ToString(paramter3.Value);
            sAperturaCheque = Convert.ToString(paramter4.Value);
            sCodigoMovimiento = Convert.ToString(paramter5.Value);
            sSadoEfectivo = Convert.ToString(paramter6.Value);
            sArqueoCheque = Convert.ToString(paramter7.Value);
            //sPVError = Convert.ToString(paramter8.Value);
            sPVError = paramter8.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter8.Value.ToString();
            return r;
        }

        public DataSet CargarChequesArqueo(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoSucursal, string sCodigoAgencia,
            string sFecha, string sCodigoUsuario, string sFHoraApertura, string sMovimiento, out string sError)
        {//José (CierreCaja.aspx) V
            OracleCommand myCMD = new OracleCommand("PK_CIERRE_CAJA.P_CARGA_CHEQUES_CIERRE", cn);

            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("Pd_Fecha", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(sFecha));
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_hora_apertura", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFHoraApertura).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_movimiento_ot", OracleDbType.NVarchar2, 200)).Value = sMovimiento;//OJO CON EL TIPO

            myCMD.Parameters.Add("c_carga_cheques_cierre", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet cargarActividadProducto(string sCodigoEmpresa, string sCodigoMoneda, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_ahorro_programado.p_actividad_producto", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add("c_actividad_producto", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_periodicidad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        /*/////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
         ////////////////////////////////////////////////////////CODIGO MENSAJERIA/////////////////////////////////////////////////////////////
         //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////*/
        public DataSet Mensajeria(string sCodSocio, string sCodigoEmpresa, out string sError)
        {//busqueda con filtro
            OracleCommand myCMD = new OracleCommand("PK_MENSAJERIA_TRANSACCIONAL.p_mensajes_transaccionales", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_socio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("C_MENSAJES_TRANSA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DATOS_SOCIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);


        }

        /*INSERTAR DATOS-------MENSAJES------------------------------------------------------------------*/
        public Boolean MensajeriaInsertar(string sCodUsuario, string sCodSocio, string sCodEmpresa, string sCodSuc, string sMensaje, string sFecha, string sCodMen, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_MENSAJERIA_TRANSACCIONAL.p_ing_mensajes_transa", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = sCodSuc;
            myCMD.Parameters.Add(new OracleParameter("Pv_Mensaje", OracleDbType.Varchar2, 500)).Value = sMensaje;
            myCMD.Parameters.Add(new OracleParameter("Pd_Fecha_vigencia", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(sFecha));
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Mensaje", OracleDbType.Decimal)).Value = sCodMen;
            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);

            paramter1.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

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
        }

        /*////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
         ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
         ///////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////*/

        public DataSet cargarSocioAhorro(string sCodigoEmpresa, string sCodigoMoneda, string sTipoSocio, string sFiltro, out string sError)
        {//busqueda con filtro
            OracleCommand myCMD = new OracleCommand("pk_ahorro_programado.p_obtiene_socio", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_tipo_cli", OracleDbType.Decimal)).Value = sTipoSocio;
            myCMD.Parameters.Add(new OracleParameter("pv_filtro", OracleDbType.NVarchar2, 200)).Value = sFiltro;

            myCMD.Parameters.Add("C_OBTIENE_SOCIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet cargarCuentasSocioAhorro(string sCodigoEmpresa, string sCodigoMoneda, string sSocio, out string sError, out string sPvError)
        {//busqueda con filtro
            OracleCommand myCMD = new OracleCommand("pk_ahorro_programado.p_obtiene_cuentas", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("pn_codigosocio", OracleDbType.Decimal)).Value = sSocio;

            myCMD.Parameters.Add("c_cuentas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            //sPvError = Convert.ToString(paramter1.Value);
            return dt;
        }

        public Boolean cargarTasaInteres(string sCodigoEmpresa, string sCodigoMoneda, string sProducto, string sCodAProg, string sCodPeriodo,
            string sNCuotas, string sApoPeriodo, out string sTasa, out string sAtraso, out string sError)
        {
            Decimal sDecimal;
            OracleCommand myCMD = new OracleCommand("pk_ahorro_programado.p_obtiene_tasa_interes", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = sProducto;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_ah_programado", OracleDbType.Decimal)).Value = sCodAProg;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_periodicidad", OracleDbType.NVarchar2, 200)).Value = sCodPeriodo;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_cuotas", OracleDbType.Decimal)).Value = sNCuotas;
            myCMD.Parameters.Add(new OracleParameter("pn_aporte_periodico", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sApoPeriodo, out sDecimal) ? sDecimal : 0);

            OracleParameter paramter1 = myCMD.Parameters.Add("pn_tasa_interes", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = myCMD.Parameters.Add("pn_dias_atraso", OracleDbType.Decimal);
            paramter2.Direction = ParameterDirection.Output;
            OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter3.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminar(myCMD, out sError);

            sTasa = Convert.ToString(paramter1.Value);
            sAtraso = Convert.ToString(paramter2.Value);
            //sError = Convert.ToString(paramter3.Value);
            sError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();
            return r;
        }

        public DataSet generaAmortizacion(string sCodigoEmpresa, string sCodigoMoneda, string sUsuario, string sProducto, string sCodAhorroPrg, string sCodPeriodi,
            string sNCuotas, string sApoPeriodo, string sDiasPrimer, string sTasa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_ahorro_programado.P_GENERA_TABLA_AMORTIZA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = sProducto;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_ahorro_prog", OracleDbType.Decimal)).Value = sCodAhorroPrg;

            myCMD.Parameters.Add(new OracleParameter("pv_codigo_periodicidad", OracleDbType.NVarchar2, 200)).Value = sCodPeriodi;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_cuotas", OracleDbType.Decimal)).Value = sNCuotas;
            myCMD.Parameters.Add(new OracleParameter("pn_aporte_periodico", OracleDbType.Decimal)).Value = sApoPeriodo;
            myCMD.Parameters.Add(new OracleParameter("pn_dias_primer_pago", OracleDbType.Decimal)).Value = sDiasPrimer;
            myCMD.Parameters.Add(new OracleParameter("pn_tasa_interes", OracleDbType.Decimal)).Value = sTasa;

            myCMD.Parameters.Add("c_tabla_ahprog", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet recuperaChequesEfe(string sCodigoEmpresa, string sCodigoAgencia, string sCodigoSucursal, out string sError)
        {//efectivizacioncheques.aspx
            OracleCommand myCMD = new OracleCommand("pk_efectivizacion_cheques.p_carga_cheques_efectivizacion", cn);

            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigoempresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigoagencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigosucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;

            myCMD.Parameters.Add("c_desglose_cheques", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet seleccionaChequesGuia(string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigoMoneda, string sUsuario, string sFecha, out string sError)
        {//GUIASDEPOSITOBANCO.ASPX
            OracleCommand myCMD = new OracleCommand("PK_GUIA_DEPOSITOS.P_SELECCIONA_CHEQUES", cn);

            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sUsuario;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_guiadep", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecha).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add("c_cheques", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet seleccionaAhorroProgramado(string sCodigoEmpresa, string sCodigoSocio, out string sError)
        { //AHORROLRGOPLAZO.aspx
            OracleCommand myCMD = new OracleCommand("pk_ahorro_programado.p_lista_ah_programado", cn);

            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add("c_lista_ah_programado", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet devuelveDetallesAhorro(string sCodigoEmpresa, string sSecuencia, out string sError)
        {//AHORROLRGOPLAZO.aspx
            OracleCommand myCMD = new OracleCommand("pk_ahorro_programado.p_busca_ahorro_prog", cn);

            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_secuencia_ahorro_prog", OracleDbType.Decimal)).Value = sSecuencia;
            myCMD.Parameters.Add("c_busca_ahorro_prog", OracleDbType.RefCursor).Direction = ParameterDirection.Output;//X
            myCMD.Parameters.Add("c_busca_cuenta", OracleDbType.RefCursor).Direction = ParameterDirection.Output;//X
            myCMD.Parameters.Add("c_busca_tabla_amort", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_busca_beneficiario", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet devuelveSocioAhorroCodigo(string sCodigoEmpresa, string sCodigoMoneda, string sTipoSocio, string sFiltro, out string sError)
        {//AHORROLRGOPLAZO.aspx---> busqueda con filtro
            OracleCommand myCMD = new OracleCommand("pk_ahorro_programado.p_obtiene_socio_cod", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_tipo_cli", OracleDbType.Decimal)).Value = sTipoSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sFiltro;

            myCMD.Parameters.Add("C_OBTIENE_SOCIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public Boolean DevuelveBSolingreInformales(string s_sing_razon_social, string s_sing_apellido_repres1, string s_sing_nombre_repres1, string s_sing_cedula_rep1,
            string s_sing_fecnaci_rep1, string s_sing_apellido_repres2, string s_sing_nombre_repres2, string s_sing_cedula_rep2, string s_sing_fecnaci_rep2, string s_sing_estado,
            string s_codigo_empresa, string s_codigo_socio, string s_sing_observaciones, string s_codigo_ocupacion_principal, string sn_codigo_destino_det, string s_codigo_ocupacion,
            out string sError)
        {//ingresosocios.aspx --> PENDIENTE con errores
            OracleCommand myCMD = new OracleCommand("pk_ahorro_programado.p_obtiene_socio_cod", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("p_sing_razon_social", OracleDbType.Decimal)).Value = s_sing_razon_social;
            myCMD.Parameters.Add(new OracleParameter("p_sing_apellido_repres1", OracleDbType.Decimal)).Value = s_sing_apellido_repres1;
            myCMD.Parameters.Add(new OracleParameter("p_sing_nombre_repres1", OracleDbType.Decimal)).Value = s_sing_nombre_repres1;
            myCMD.Parameters.Add(new OracleParameter("p_sing_cedula_rep1", OracleDbType.Decimal)).Value = s_sing_cedula_rep1;
            myCMD.Parameters.Add(new OracleParameter("p_sing_fecnaci_rep1", OracleDbType.Decimal)).Value = s_sing_fecnaci_rep1;
            myCMD.Parameters.Add(new OracleParameter("p_sing_apellido_repres2", OracleDbType.Decimal)).Value = s_sing_apellido_repres2;
            myCMD.Parameters.Add(new OracleParameter("p_sing_nombre_repres2", OracleDbType.Decimal)).Value = s_sing_nombre_repres2;
            myCMD.Parameters.Add(new OracleParameter("p_sing_cedula_rep2", OracleDbType.Decimal)).Value = s_sing_cedula_rep2;
            myCMD.Parameters.Add(new OracleParameter("p_sing_fecnaci_rep2", OracleDbType.Decimal)).Value = s_sing_fecnaci_rep2;
            myCMD.Parameters.Add(new OracleParameter("p_sing_estado", OracleDbType.Decimal)).Value = s_sing_estado;
            myCMD.Parameters.Add(new OracleParameter("p_codigo_empresa", OracleDbType.Decimal)).Value = s_codigo_empresa;
            myCMD.Parameters.Add(new OracleParameter("p_codigo_socio", OracleDbType.Decimal)).Value = s_codigo_socio;
            myCMD.Parameters.Add(new OracleParameter("p_sing_observaciones", OracleDbType.Decimal)).Value = s_sing_observaciones;
            myCMD.Parameters.Add(new OracleParameter("p_codigo_ocupacion_principal", OracleDbType.Decimal)).Value = s_codigo_ocupacion_principal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_destino_det", OracleDbType.Decimal)).Value = sn_codigo_destino_det;
            myCMD.Parameters.Add(new OracleParameter("p_codigo_ocupacion", OracleDbType.Decimal)).Value = s_codigo_ocupacion;

            //myCMD.Parameters.Add(new OracleParameter("p_err", OracleDbType.Decimal)).Value = spv_err;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.Output;


            Boolean r = GrabarActualizarEliminar(myCMD, out sError);

            //sError = Convert.ToString(paramter1.Value);
            sError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return r;
        }

        //*************************************************************************************************************************+

        public DataSet devuelveTransaccionesCierre(string sCodigoEmpresa, string sCodigoMoneda, string sTipoUsuario, string sFecha, out string sError)
        {//cierreCaja.aspx
            OracleCommand myCMD = new OracleCommand("pk_cierre_caja.p_busqueda_transa_cierre", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sTipoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_busqueda", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecha).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add("c_busqueda_cierre", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public Boolean devuelveTotalesBCierre(string sCodEmp, string sCodigoMoneda, string sCodUsuario, string sFecha, string sCodMovimiento, string sTotCheques,
            out string sAperCheque, out string sAperefecti, out string sSalCheq, out string sSalEfec, out string sArqEfec, out string sArqCheq, out string sDifEfec, out string sDifCheq, out string sFechaCierre, out string sError)
        {//cierreCaja.aspx
            OracleCommand myCMD = new OracleCommand("pk_cierre_caja.p_busqueda_totales_cierre_caja", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodUsuario;
            string fec = Convert.ToDateTime(sFecha).ToShortDateString();
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_busqueda", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fec).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento_ot", OracleDbType.Decimal)).Value = sCodMovimiento;
            myCMD.Parameters.Add(new OracleParameter("pn_total_cheques", OracleDbType.Decimal)).Value = sTotCheques;

            OracleParameter paramter1_1 = myCMD.Parameters.Add("Pn_apertura_efectivo", OracleDbType.Decimal);
            paramter1_1.Direction = ParameterDirection.Output;

            OracleParameter paramter1_2 = myCMD.Parameters.Add("Pn_apertura_cheque", OracleDbType.Decimal);
            paramter1_2.Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("pn_saldos_cheque", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = myCMD.Parameters.Add("pn_saldos_efectivo", OracleDbType.Decimal);
            paramter2.Direction = ParameterDirection.Output;
            OracleParameter paramter3 = myCMD.Parameters.Add("pn_arqueo_efectivo", OracleDbType.Decimal);
            paramter3.Direction = ParameterDirection.Output;
            OracleParameter paramter4 = myCMD.Parameters.Add("pn_arqueo_cheques", OracleDbType.Decimal);
            paramter4.Direction = ParameterDirection.Output;
            OracleParameter paramter5 = myCMD.Parameters.Add("pn_diferencia_efectivo", OracleDbType.Decimal);
            paramter5.Direction = ParameterDirection.Output;
            OracleParameter paramter6 = myCMD.Parameters.Add("pn_diferencia_cheques", OracleDbType.Decimal);
            paramter6.Direction = ParameterDirection.Output;
            OracleParameter paramter7 = myCMD.Parameters.Add("Pv_fecha_cierre", OracleDbType.NVarchar2, 200);
            paramter7.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminar(myCMD, out sError);

            sAperCheque = Convert.ToString(paramter1_1.Value);
            sAperefecti = Convert.ToString(paramter1_2.Value);

            sSalCheq = Convert.ToString(paramter1.Value);
            sSalEfec = Convert.ToString(paramter2.Value);
            sArqEfec = Convert.ToString(paramter3.Value);
            sArqCheq = Convert.ToString(paramter4.Value);
            sDifEfec = Convert.ToString(paramter5.Value);
            sDifCheq = Convert.ToString(paramter6.Value);
            sFechaCierre = Convert.ToString(paramter7.Value);

            return r;
        }


        public DataSet devuelveChequesBCierre(string sCodEmp, string sCodigoMoneda, string sCodSuc, string sCodAgencia, string sCodMovimiento, out string sTotCred,
            out string sTotDeb, out string sTotCheq, out string sError)
        {//cierreCaja.aspx
            OracleCommand myCMD = new OracleCommand("pk_cierre_caja.p_busqueda_cheques_cierre", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodSuc;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Agencia", OracleDbType.Decimal)).Value = sCodAgencia;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_movimiento_ot", OracleDbType.Decimal)).Value = sCodMovimiento;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pn_Total_Credito", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = myCMD.Parameters.Add("Pn_Total_Debito", OracleDbType.Decimal);
            paramter2.Direction = ParameterDirection.Output;
            OracleParameter paramter3 = myCMD.Parameters.Add("Pn_Total_Cheques", OracleDbType.Decimal);
            paramter3.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("c_carga_cheques_cierre_total", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet r = DevolverDataSet(myCMD, out sError);

            sTotCred = Convert.ToString(paramter1.Value);
            sTotDeb = Convert.ToString(paramter2.Value);
            sTotCheq = Convert.ToString(paramter3.Value);

            return r;
        }

        public DataSet devuelveEfectivoBCierre(string sCodEmp, string sCodigoMoneda, string sCodMovimiento, out string sError)
        {//cierreCaja.aspx
            OracleCommand myCMD = new OracleCommand("pk_cierre_caja.p_busqueda_desgolse_efectivo", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_movimiento_ot", OracleDbType.Decimal)).Value = sCodMovimiento;

            myCMD.Parameters.Add("c_carga_efectivo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        //*+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++

        public DataSet devuelveTransaccionesApertura(string sCodigoEmpresa, string sCodigoMoneda, string sCodUsuario, string sFecha, out string sError)
        {//cierreCaja.aspx
            OracleCommand myCMD = new OracleCommand("pk_apertura_caja_tn.p_busqueda_transa_apertura", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_busqueda", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecha).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add("c_busqueda_apertura", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet devuelveChequesBApertura(string sCodEmp, string sCodigoMoneda, string sCodSuc, string sCodAgencia, string sCodUsuario, string sCodMovimiento, string sFechab,
            out string sAperEfe, out string sAperChe, out string sError)
        {//cierreCaja.aspx
            OracleCommand myCMD = new OracleCommand("pk_apertura_caja_tn.p_busqueda_cheques_apertura", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodSuc;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento_ot", OracleDbType.Decimal)).Value = sCodMovimiento;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_busqueda", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechab).ToString("dd/MM/yyyy")));

            OracleParameter paramter1 = myCMD.Parameters.Add("pn_apertura_efectivo", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = myCMD.Parameters.Add("pn_apertura_cheques", OracleDbType.Decimal);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("c_datos_apertura_cheques", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet r = DevolverDataSet(myCMD, out sError);

            sAperEfe = Convert.ToString(paramter1.Value);
            sAperChe = Convert.ToString(paramter2.Value);

            return r;
        }

        public Boolean devuelveTotalesBApertura(string sCodEmp, string sCodigoMoneda, string sCodUsuario, string sFecha, string sCodMovimiento, string sTotCheques,
            out string sSalCheq, out string sSalEfec, out string sArqEfec, out string sArqCheq, out string sDifEfec, out string sDifCheq, out string sFechaCierre, out string sError)
        {//cierreCaja.aspx
            OracleCommand myCMD = new OracleCommand("pk_cierre_caja.p_busqueda_totales_cierre_caja", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodUsuario;
            string fec = Convert.ToDateTime(sFecha).ToShortDateString();
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_busqueda", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fec).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento_ot", OracleDbType.Decimal)).Value = sCodMovimiento;
            myCMD.Parameters.Add(new OracleParameter("pn_total_cheques", OracleDbType.Decimal)).Value = sTotCheques;

            OracleParameter paramter1 = myCMD.Parameters.Add("pn_saldos_cheque", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = myCMD.Parameters.Add("pn_saldos_efectivo", OracleDbType.Decimal);
            paramter2.Direction = ParameterDirection.Output;
            OracleParameter paramter3 = myCMD.Parameters.Add("pn_arqueo_efectivo", OracleDbType.Decimal);
            paramter3.Direction = ParameterDirection.Output;
            OracleParameter paramter4 = myCMD.Parameters.Add("pn_arqueo_cheques", OracleDbType.Decimal);
            paramter4.Direction = ParameterDirection.Output;
            OracleParameter paramter5 = myCMD.Parameters.Add("pn_diferencia_efectivo", OracleDbType.Decimal);
            paramter5.Direction = ParameterDirection.Output;
            OracleParameter paramter6 = myCMD.Parameters.Add("pn_diferencia_cheques", OracleDbType.Decimal);
            paramter6.Direction = ParameterDirection.Output;
            OracleParameter paramter7 = myCMD.Parameters.Add("Pd_fecha_cierre", OracleDbType.Date);
            paramter7.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminar(myCMD, out sError);

            sSalCheq = Convert.ToString(paramter1.Value);
            sSalEfec = Convert.ToString(paramter2.Value);
            sArqEfec = Convert.ToString(paramter3.Value);
            sArqCheq = Convert.ToString(paramter4.Value);
            sDifEfec = Convert.ToString(paramter5.Value);
            sDifCheq = Convert.ToString(paramter6.Value);
            sFechaCierre = Convert.ToString(paramter7.Value);

            return r;
        }


        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
        //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++ ACTUALIZAR AÑO 2013 ++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++
        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++

        public DataSet devuelveLugaresIngresoSocio(string sFiltro, out string sError)
        {//ingresosocios.aspx ~ lugarespopup.aspx
            OracleCommand myCMD = new OracleCommand("pk_solicitud_socios.p_lugares", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_filtro", OracleDbType.NVarchar2, 200)).Value = sFiltro;

            myCMD.Parameters.Add("c_lugares", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet r = DevolverDataSet(myCMD, out sError);
            return r;
        }

        public DataSet devuelveTipoIdentificacionIngresoSocio(out string sError)
        {//ingresosocios.aspx
            OracleCommand myCMD = new OracleCommand("pk_solicitud_socios.p_tipos_identificacion", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("c_tipos_identificacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet r = DevolverDataSet(myCMD, out sError);
            return r;
        }

        public DataSet devuelveInstruccionIngresoSocio(out string sError)
        {//ingresosocios.aspx
            OracleCommand myCMD = new OracleCommand("pk_solicitud_socios.p_instrucciones", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("c_instrucciones", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet r = DevolverDataSet(myCMD, out sError);
            return r;
        }
        //******************
        public DataSet devuelveProfesionesIngresoSocio(string sCodEmp, out string sError)
        {//ingresosocios.aspx
            OracleCommand myCMD = new OracleCommand("pk_solicitud_socios.p_profesiones", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;

            myCMD.Parameters.Add("c_profesiones", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet r = DevolverDataSet(myCMD, out sError);
            return r;
        }

        /*RPIMER NIVEL*/
        public DataSet devuelveSectorActividadIngresoSocio(out string sError)
        {//ingresosocios.aspx
            OracleCommand myCMD = new OracleCommand("pk_solicitud_socios.p_sector_actividad", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("c_sector_actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet r = DevolverDataSet(myCMD, out sError);
            return r;
        }

        /*SEGUNDO NIVEL*/
        public DataSet devuelveSubSectorActividadIngresoSocio(string sCodSect, out string sError)
        {//ingresosocios.aspx
            OracleCommand myCMD = new OracleCommand("pk_solicitud_socios.p_subsector_actividad", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_codigo_sector", OracleDbType.NVarchar2, 200)).Value = sCodSect;
            myCMD.Parameters.Add("c_subsector_actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet r = DevolverDataSet(myCMD, out sError);
            return r;
        }

        /*TERCER NIVEL*/
        public DataSet devuelveIndustriaNivActividadIngresoSocio(string sCodSubSect, out string sError)
        {//ingresosocios.aspx
            OracleCommand myCMD = new OracleCommand("pk_solicitud_socios.p_industria_nivel_actividad", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_codigo_subsector", OracleDbType.NVarchar2, 200)).Value = sCodSubSect;
            myCMD.Parameters.Add("c_industria_nivel_actividad", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet r = DevolverDataSet(myCMD, out sError);
            return r;
        }

        //***IngresoSocios.aspx
        public DataSet devuelveTipoPersonaIngresoSocio(string sCodEmp, string sCodigoSucursal, out string sError)
        {//ingresosocios.aspx
            OracleCommand myCMD = new OracleCommand("pk_solicitud_socios.p_tipos_personas", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;

            myCMD.Parameters.Add("C_TIPOS_PERSONAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_LUGSOLI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet r = DevolverDataSet(myCMD, out sError);
            return r;
        }

        public DataSet devuelveTipoPersonaIngresoSocioNUEVO(string sCodEmp, string sCodigoSucursal, out string sError)
        {//ingresosocios.aspx
            OracleCommand myCMD = new OracleCommand("pk_solicitud_socios.P_TIPOS_PERSONAS_N", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;

            myCMD.Parameters.Add("C_TIPOS_PERSONAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_LUGSOLI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet r = DevolverDataSet(myCMD, out sError);
            return r;
        }

        public Boolean ValidaIDIngresoSocio(string sCodID, string sNumID, string sCodEmp, out string sMensaje, out string sPVError, out string sError)
        {//ingresosocios.aspx
            OracleCommand myCMD = new OracleCommand("pk_solicitud_socios.p_valida_identificacion", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_codigo_identificacion", OracleDbType.NVarchar2, 200)).Value = sCodID;
            myCMD.Parameters.Add(new OracleParameter("pv_numero_identificacion", OracleDbType.NVarchar2, 200)).Value = sNumID;
            myCMD.Parameters.Add(new OracleParameter("pn_codigoempresa", OracleDbType.Decimal)).Value = sCodEmp;

            OracleParameter paramterMensaje = myCMD.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 5000);
            paramterMensaje.Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminar(myCMD, out sError);

            sMensaje = paramterMensaje.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterMensaje.Value.ToString();

            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return r;
        }

        public string MuestaMensajes(string sCodigoEmpresa, string sCodigoSocio, string sCedula, out string sContinua, out string sMensaje, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("P_MUESTRA_MENSAJES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pv_cedula", OracleDbType.NVarchar2, 200)).Value = sCedula;

            OracleParameter paramterMensaje = myCMD.Parameters.Add("Pv_mensajeria", OracleDbType.NVarchar2, 5000);
            paramterMensaje.Direction = ParameterDirection.Output;

            OracleParameter paramterContinua = myCMD.Parameters.Add("Pv_continua", OracleDbType.NVarchar2, 5000);
            paramterContinua.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet r = DevolverDataSet(myCMD, out sError);

            sMensaje = paramterMensaje.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterMensaje.Value.ToString();
            sContinua = paramterContinua.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterContinua.Value.ToString();
            return sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

        }

        /*//////////////////////////////////CODIGO DEVUELVE SECUENCIAS/////////////////////////////////////////////////////*/
        //public Boolean devuelveSecuenciasIngresoSocio(string sCodEmp, string sCodAgencia, string sCodSuc, out string sSoli, out string sSocio, out string sArchi, out string spvError, out string sError)
        //{//ingresosocios.aspx

        //    OracleCommand myCMD = new OracleCommand("pk_solicitud_socios.p_secuencias", cn);
        //    myCMD.CommandType = CommandType.StoredProcedure;

        //    myCMD.Parameters.Add(new OracleParameter("pn_codigoempresa", OracleDbType.Decimal)).Value = sCodEmp;
        //    myCMD.Parameters.Add(new OracleParameter("pn_agencia", OracleDbType.Decimal)).Value = sCodAgencia;
        //    myCMD.Parameters.Add(new OracleParameter("pn_sucursal", OracleDbType.Decimal)).Value = sCodSuc;

        //    OracleParameter paramter1 = myCMD.Parameters.Add("pn_secuencia_solicitud", OracleDbType.Decimal);
        //    paramter1.Direction = ParameterDirection.Output;
        //    OracleParameter paramter2 = myCMD.Parameters.Add("pn_secuencia_socio", OracleDbType.Decimal);
        //    paramter2.Direction = ParameterDirection.Output;
        //    OracleParameter paramter3 = myCMD.Parameters.Add("pn_secuencia_archivo", OracleDbType.Decimal);
        //    paramter3.Direction = ParameterDirection.Output;
        //    OracleParameter paramter4 = myCMD.Parameters.Add("pv_codigoerror", OracleDbType.NVarchar2, 200);
        //    paramter4.Direction = ParameterDirection.Output;

        //    Boolean r = GrabarActualizarEliminar(myCMD, out sError);
        //    //Boolean sError1;
        //    sSoli = Convert.ToString(paramter1.Value);
        //    sSocio = Convert.ToString(paramter2.Value);
        //    sArchi = Convert.ToString(paramter3.Value);
        //    //spvError = Convert.ToString(paramter4.Value);
        //    spvError = paramter4.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter4.Value.ToString();
        //    return r;



        //}


        //public Boolean devuelveSecuenciasIngresoSocio(string sCodEmp, string sCodAgencia, string sCodSuc, out string sSoli, out string sSocio, out string sArchi, out string spvError, out string sError)
        //{//ingresosocios.aspx


        //    cn.Open();
        //    OracleTransaction myTrans1;
        //    myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
        //    OracleCommand myCMD = new OracleCommand("pk_solicitud_socios.p_secuencias", cn);
        //    myCMD.Transaction = myTrans1;
        //    myCMD.CommandType = CommandType.StoredProcedure;


        //    //OracleCommand myCMD = new OracleCommand("pk_solicitud_socios.p_secuencias", cn);
        //    //myCMD.CommandType = CommandType.StoredProcedure;

        //    myCMD.Parameters.Add(new OracleParameter("pn_codigoempresa", OracleDbType.Decimal)).Value = sCodEmp;
        //    myCMD.Parameters.Add(new OracleParameter("pn_agencia", OracleDbType.Decimal)).Value = sCodAgencia;
        //    myCMD.Parameters.Add(new OracleParameter("pn_sucursal", OracleDbType.Decimal)).Value = sCodSuc;

        //    OracleParameter paramter1 = myCMD.Parameters.Add("pn_secuencia_solicitud", OracleDbType.Decimal);
        //    paramter1.Direction = ParameterDirection.Output;
        //    OracleParameter paramter2 = myCMD.Parameters.Add("pn_secuencia_socio", OracleDbType.Decimal);
        //    paramter2.Direction = ParameterDirection.Output;
        //    OracleParameter paramter3 = myCMD.Parameters.Add("pn_secuencia_archivo", OracleDbType.Decimal);
        //    paramter3.Direction = ParameterDirection.Output;
        //    OracleParameter paramter4 = myCMD.Parameters.Add("pv_codigoerror", OracleDbType.NVarchar2, 200);
        //    paramter4.Direction = ParameterDirection.Output;

        //    Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
        //    //Boolean sError1;
        //    sSoli = Convert.ToString(paramter1.Value);
        //    sSocio = Convert.ToString(paramter2.Value);
        //    sArchi = Convert.ToString(paramter3.Value);
        //    //spvError = Convert.ToString(paramter4.Value);
        //    spvError = paramter4.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter4.Value.ToString();
        //    return r;



        //}


        //public Boolean IngresoSecuencia(string sCodEmp, string sCodAgencia, string sCodSuc, out string sSoli, out string sSocio, out string sArchi, out string spvError, out string sError)
        //{//ingresosocios.aspx

        //    OracleCommand myCMD = new OracleCommand("pk_solicitud_socios.p_secuencias", cn);
        //    myCMD.CommandType = CommandType.StoredProcedure;

        //    myCMD.Parameters.Add(new OracleParameter("pn_codigoempresa", OracleDbType.Decimal)).Value = sCodEmp;
        //    myCMD.Parameters.Add(new OracleParameter("pn_agencia", OracleDbType.Decimal)).Value = sCodAgencia;
        //    myCMD.Parameters.Add(new OracleParameter("pn_sucursal", OracleDbType.Decimal)).Value = sCodSuc;

        //    OracleParameter paramter1 = myCMD.Parameters.Add("pn_secuencia_solicitud", OracleDbType.Decimal);
        //    paramter1.Direction = ParameterDirection.Output;
        //    OracleParameter paramter2 = myCMD.Parameters.Add("pn_secuencia_socio", OracleDbType.Decimal);
        //    paramter2.Direction = ParameterDirection.Output;
        //    OracleParameter paramter3 = myCMD.Parameters.Add("pn_secuencia_archivo", OracleDbType.Decimal);
        //    paramter3.Direction = ParameterDirection.Output;
        //    OracleParameter paramter4 = myCMD.Parameters.Add("pv_codigoerror", OracleDbType.NVarchar2, 200);
        //    paramter4.Direction = ParameterDirection.Output;

        //    Boolean r = GrabarActualizarEliminar(myCMD, out sError);
        //    //Boolean sError1;
        //    sSoli = Convert.ToString(paramter1.Value);
        //    sSocio = Convert.ToString(paramter2.Value);
        //    sArchi = Convert.ToString(paramter3.Value);
        //    //spvError = Convert.ToString(paramter4.Value);
        //    spvError = paramter4.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter4.Value.ToString();
        //    return r;



        //}




        //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++

        public DataSet devuelveCabeceraReimp(string sCodEmp, string sCodigoMoneda, string sTipCli, string sCodProd, string sNumCuen, out string sError)
        {//reimpresionLibreta.aspx
            OracleCommand myCMD = new OracleCommand("pk_reimp_libreta.p_datos_cabecera", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_tipo_cli", OracleDbType.Decimal)).Value = sTipCli;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = sCodProd;
            myCMD.Parameters.Add(new OracleParameter("pn_cuen_numero_cuenta", OracleDbType.Decimal)).Value = sNumCuen;

            myCMD.Parameters.Add("cuentassocios_cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet devuelveMovimientosReimp(string sCodEmp, string sCodigoMoneda, string sCodProd, string sNumCuen, string sNumLib, out string sError)
        {//reimpresionLibreta.aspx
            OracleCommand myCMD = new OracleCommand("pk_reimp_libreta.p_movimientos_cuenta", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = sCodProd;
            myCMD.Parameters.Add(new OracleParameter("pn_cuen_numero_cuenta", OracleDbType.Decimal)).Value = sNumCuen;
            myCMD.Parameters.Add(new OracleParameter("pv_cuen_numero_libreta", OracleDbType.NVarchar2, 200)).Value = sNumLib;

            myCMD.Parameters.Add("c_momvimientos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }



        public DataSet devuelveEstadoEconomicoSocio(string sCodEmp, string sCodSocio, out string sCodSucPer, out string sNomSucPer, out string sCodAgenPer, out string sNomAgenPer, out string sNumID, out string sCambioSucursal, out string sMensajeCambio, out string sNombreSocio, out string sMensajeria, out string sError)
        {//estadoEconomico.aspx
            OracleCommand myCMD = new OracleCommand("pk_estado_economico_socio.p_estado_economico", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSocio;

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

            // ==S ok   si N muestra mensaje
            myCMD.Parameters.Add("c_cuentas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_creditos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_inversiones", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_garantias", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_AHORRO_MOVIL", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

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

            sMensajeria = paramter8.Value.ToString();

            return dt;

        }



        public DataSet devuelveGruposEmpresas(string sCodEmp, out string sError)
        {//ingresosocios.aspx
            OracleCommand myCMD = new OracleCommand("pk_solicitud_socios.p_grupos_empresas", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;

            myCMD.Parameters.Add("c_empresas_gruporg", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++

        public DataSet devuelveCreditos(string sCodEmp, string sCodMoneda, string sCodSocio, string sMCancelados, out string sMensajeria, out string sPv_Error, out string sError)
        {//pagoscredito.aspx
            OracleCommand myCMD = new OracleCommand("pk_pagos_credito.p_vercreditos", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("lv_muestra_cancelados", OracleDbType.NVarchar2, 200)).Value = sMCancelados;

            myCMD.Parameters.Add("c_creditos_socio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Mensajeria", OracleDbType.NVarchar2, 2000);
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 2000);
            paramter2.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            sMensajeria = paramter1.Value.ToString();
            //sPv_Error = paramter2.Value.ToString();
            sPv_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            return dt;
        }

        public DataSet devuelvePagosCuotasCreditos(string sCodEmp, string sCodMoneda, string sCodSocio, string sNumCred, out string pCuotaPend, out string pCuotaPendTotal, out string pFecCuotaPend, out string pCapitalPend, out string pTotalPend, out string sError)
        {//pagoscredito.aspx
            OracleCommand myCMD = new OracleCommand("pk_pagos_credito.p_cuotas_credito", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = sNumCred;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_cuota_pendiente", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = myCMD.Parameters.Add("pv_cuotas_total_pendientes", OracleDbType.NVarchar2, 200);
            paramter2.Direction = ParameterDirection.Output;
            OracleParameter paramter3 = myCMD.Parameters.Add("pv_fecha_cuota_pendiente", OracleDbType.NVarchar2, 200);
            paramter3.Direction = ParameterDirection.Output;
            OracleParameter paramter4 = myCMD.Parameters.Add("Pn_Capital_Pendiente", OracleDbType.Decimal);
            paramter4.Direction = ParameterDirection.Output;
            OracleParameter paramter5 = myCMD.Parameters.Add("Pn_total_pendiente", OracleDbType.Decimal);
            paramter5.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("c_cuotas_tabla_original", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_cuotas_tabla_variable", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_cuotas_pagadas_cabecera", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_total_cuota", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_TABLA_ORI_EMERGENCIA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            pCuotaPend = Convert.ToString(paramter1.Value);
            pCuotaPendTotal = Convert.ToString(paramter2.Value);
            pFecCuotaPend = Convert.ToString(paramter3.Value);
            pCapitalPend = Convert.ToString(paramter4.Value);
            pTotalPend = Convert.ToString(paramter5.Value);

            return ds;
        }


        public DataSet devuelvePagosCuotasDetalles(string sCodEmp, string sNumCred, string sNumPag, out string sError)
        {//pagoscredito.aspx
            OracleCommand myCMD = new OracleCommand("pk_pagos_credito.p_cuotas_pagadas", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = sNumCred;
            myCMD.Parameters.Add(new OracleParameter("pn_pago_numero", OracleDbType.Decimal)).Value = sNumPag;

            myCMD.Parameters.Add("c_cuotas_pagadas_detalle", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        public Boolean devuelveCuantoDebePagar(string sCodEmp, string sCodMoneda, string sNumCred, string sNumCuotasCal, out string pValorCal, out string sError)
        {//pagoscredito.aspx
            OracleCommand myCMD = new OracleCommand("pk_pagos_credito.p_debe_pagarcal", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = sNumCred;
            myCMD.Parameters.Add(new OracleParameter("pn_numcuotascalcula", OracleDbType.Decimal)).Value = sNumCuotasCal;

            OracleParameter paramter1 = myCMD.Parameters.Add("pn_valorcal", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);
            pValorCal = Convert.ToString(paramter1.Value);

            return true;
        }

        public DataSet devuelveDatosCuotasApagar(string sCodEmp, string sCodMoneda, string sNumCred, string sValCancela, out string pVError, out string sError)
        {//pagoscredito.aspx
            OracleCommand myCMD = new OracleCommand("pk_pagos_credito.p_valor_cuotas_a_pagar", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = sNumCred;
            myCMD.Parameters.Add(new OracleParameter("pn_valor_cancela", OracleDbType.Decimal)).Value = Convert.ToDecimal(sValCancela);

            myCMD.Parameters.Add("c_detalle_cuota", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            //pVError = Convert.ToString(paramter1.Value);
            pVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            return ds;
        }

        //++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++

        public DataSet retCheqPagosSucursal(string sCodEmp, string sCodSuc, string sCodAgen, out string sError)
        {//retiroChequesTransa.aspx
            OracleCommand myCMD = new OracleCommand("pk_modulo_retiro_cheques.p_bancos_sucursal", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodSuc;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodAgen;

            myCMD.Parameters.Add("c_bancos_sucursal", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet devuelveChequesPendientes(string sCodEmp, string sCodSuc, string sCodAgen, string sCodBanc, out string sError)
        {//ALTERAR TODO POR FAVOR:
            OracleCommand myCMD = new OracleCommand("pk_modulo_retiro_cheques.p_cheques_pendientes", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodSuc;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodAgen;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Banco", OracleDbType.Decimal)).Value = sCodBanc;

            myCMD.Parameters.Add("C_CHEQUES_PENDIENTES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet devuelveChequesXSecuencia(string sCodEmp, string sCodBanc, string sSecuencia, out string sError)
        {//retiroChequesTrnasa.aspx
            OracleCommand myCMD = new OracleCommand("pk_modulo_retiro_cheques.p_busq_secuencia", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_banco", OracleDbType.Decimal)).Value = sCodBanc;
            myCMD.Parameters.Add(new OracleParameter("pn_secuencia_id", OracleDbType.Decimal)).Value = sSecuencia;

            myCMD.Parameters.Add("c_cabecera_ch", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_detalle_ch", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet entregaBancoLista(string sCodEmp, out string sError)
        {//retiroChequesTransa.aspx
            OracleCommand myCMD = new OracleCommand("pk_modulo_retiro_cheques.p_busq_lista_bancos_suc", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;

            myCMD.Parameters.Add("c_lista_bancos_suc", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet entregaListaSecuencias(string sCodEmp, string sCodBanc, out string sError)
        {//retiroChequesTransa.aspx
            OracleCommand myCMD = new OracleCommand("pk_modulo_retiro_cheques.p_busq_lista_secuencia_cheques", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_banco", OracleDbType.Decimal)).Value = sCodBanc;

            myCMD.Parameters.Add("c_lista_secuencias", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet buscaChequesXSecuencia(string sCodEmp, string sCodBanc, string sCodSec, out string sError)
        {//retiroChequesTransa.aspx
            OracleCommand myCMD = new OracleCommand("pk_modulo_retiro_cheques.p_busq_secuencia", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_banco", OracleDbType.Decimal)).Value = sCodBanc;
            myCMD.Parameters.Add(new OracleParameter("pn_secuencia_id", OracleDbType.Decimal)).Value = sCodSec;

            myCMD.Parameters.Add("c_cabecera_ch", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_detalle_ch", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet seleccionaChequesTransac(string sCodEmp, string sCodSuc, string sCodAgen, string sCodigoUsuario, out string sError)
        {//AnulacionCheques.aspx
            OracleCommand myCMD = new OracleCommand("pk_modulo_retiro_cheques.p_selecciona_cheque_transac", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodSuc;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodAgen;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoUsuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            myCMD.Parameters.Add("c_cheques_transacciones", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet recuperaCuentasXSocio(string sCodEmp, string sCodMone, string sCodSoci, out string sError)
        {//AnulacionCheques.aspx
            OracleCommand myCMD = new OracleCommand("pk_modulo_retiro_cheques.p_lista_cuentas_socios", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodMone;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodSoci;

            myCMD.Parameters.Add("c_lista_cuentas_socios", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }




        public DataSet Cargar_Socios_creditos(string sCodSocio, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_pagos_credito.p_obtiene_socio", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigosocio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("c_socios", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        //busquedas ingreso socio

        public DataSet p_bsolingre_natural(string sCodSocio, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_solicitud_socios.p_bsolingre_natural", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("p_codigo_socio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("p_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("c_bsolingre_natural", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_BUSCA_ACTIVIDADES_PRIN", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_ACTIVIDADES_SECU", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet p_bsolingre_juridica(string sCodSocio, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_solicitud_socios.p_bsolingre_juridica", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("p_codigo_socio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("p_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("c_bsolingre_juridica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet p_bsolingre_informales(string sCodSocio, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_solicitud_socios.P_BSOLINGRE_INFORMALES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("P_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("P_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add("C_BSOLINGRE_INFORMALES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        //++++++++++++++++++++++++++++

        public DataSet p_obtiene_ref_bancarias(string sCodSocio, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_solicitud_socios.p_obtiene_ref_bancarias", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("c_obtiene_ref_bancarias", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet p_obtiene_ref_personales(string sCodSocio, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_solicitud_socios.p_obtiene_ref_personales", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("c_obtiene_ref_personales", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet p_obtiene_ref_comerciales(string sCodSocio, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_solicitud_socios.p_obtiene_ref_comerciales", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("c_obtiene_ref_comerciales", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet p_obtiene_socios(string sCodigoEmpresa, string sCodSocio, string sNomSocio, string sCedSocio, string sTipo, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_solicitud_socios.p_obtiene_socios", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("p_nombre_socio", OracleDbType.NVarchar2, 200)).Value = sNomSocio;
            myCMD.Parameters.Add(new OracleParameter("p_cedula_socio", OracleDbType.NVarchar2, 200)).Value = sCedSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_tipo", OracleDbType.Decimal)).Value = sTipo;

            myCMD.Parameters.Add("c_obtiene_socios", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet p_obtiene_socios_gen(string sCodSocio, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_solicitud_socios.p_obtiene_socios_gen", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            myCMD.Parameters.Add("c_obtiene_socios_gen", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet p_lista_etnias(string sCodEmp, out string sError)
        {//ingresosocios.aspx
            OracleCommand myCMD = new OracleCommand("pk_solicitud_socios.P_LISTA_ETNIAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;

            myCMD.Parameters.Add("C_ETNIAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet r = DevolverDataSet(myCMD, out sError);
            return r;
        }

        //NUEVO CIERRE DE CAJA
        public DataSet p_imprime_cierre_caja_n(string sCodCierre, string sCodUsu, string sCodEmp, string sCodMoned, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_cierre_caja.p_imprime_cierre_caja_n", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigocierre", OracleDbType.Decimal)).Value = sCodCierre;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodUsu;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodMoned;

            myCMD.Parameters.Add("c_totales", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_ingresos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_egresos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_arqueo_efectivo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_arqueo_cheques", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter0 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter0.Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        //********************************************************

        public DataSet p_plazo_fijo(string sCodEmpr, string sCodSoc, string sCodPlaz, out string sCantletr, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_impresiones.p_plazo_fijo", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmpr;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodSoc;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_plazo", OracleDbType.Decimal)).Value = sCodPlaz;

            OracleParameter paramter0 = myCMD.Parameters.Add("pv_cant_letras", OracleDbType.NVarchar2, 200);
            paramter0.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("c_plazo_fijo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sCantletr = Convert.ToString(paramter0.Value);

            return ds;

        }

        //********************************************************

        public DataSet p_busqueda_guia_deposito(string sCodEmpr, string sCodSuc, string sCodAge, string sCodMone, string sCodUsu, string sFecGuia, string sCodBanco,
             out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_guia_depositos.p_busqueda_guia_deposito", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmpr;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodSuc;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodAge;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodMone;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodUsu;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_guiadep", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecGuia).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_dep_banco", OracleDbType.Decimal)).Value = sCodBanco;

            myCMD.Parameters.Add("c_cabecera_guia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("c_cheques", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            return ds;

        }

        //****************PROCEDIMIENTO PARA BUSCAR Y RECUPERAR MOVIMIENTOS DE GUIAS DEP BANCO**********//

        public DataSet busqueda_guia_dep_mov(string sCodEmpr, string sCodUsu, string sFecGuia, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_guia_depositos.p_busqueda_guia_dep_mov", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmpr;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodUsu;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_guiadep", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecGuia).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add("c_guia_movi", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            return ds;

        }


        public DataSet CargarDatosP_RECUPERA_SOCIOS(string sCodigoSocio, string sCodigoEmpresa, out string sMensajeria, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INFORMACION_SOCIOS.P_RECUPERA_SOCIOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("C_BUSCA_CLIENTES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_CERT_VOTACION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_VINCULADOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_CELULAR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_CARGAS_FAM", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_DIRECCIONES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_ACTIVIDADES_PRIN", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_ACTIVIDADES_SECU", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_RED_RELACIONES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_REF_BANCARIAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_REF_PERSONALES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_REF_COMERCIALES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_DAT_CONY_CLI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_DIR_CONY_CLI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_SOCIOS_VINCULA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_SOC_BENEFICIARIOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BUSCA_RELACION_EXT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter0 = myCMD.Parameters.Add("Pv_Mensajeria", OracleDbType.NVarchar2, 5000);
            paramter0.Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sMensajeria = paramter0.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter0.Value.ToString();

            return ds;
        }


        public DataSet CargarDatosP_DATOS_TELEFONO_SOCIO(string sCodigoSocio, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INFORMACION_SOCIOS.P_DATOS_TELEFONO_SOCIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add("C_DATOS_SOCIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            DataSet ds = DevolverDataSet(myCMD, out sError);
            return ds;
        }

        public DataSet CargarDatosP_TIPO_PERSONA(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INFORMACION_SOCIOS.P_TIPO_PERSONA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("C_TIPOPERSONA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            DataSet ds = DevolverDataSet(myCMD, out sError);
            return ds;
        }
        public DataSet CargarDatosP_TIPO_TIEMPO(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INFORMACION_SOCIOS.P_TIPO_TIEMPO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("C_TIPO_TIEMPO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            DataSet ds = DevolverDataSet(myCMD, out sError);
            return ds;
        }
        public DataSet CargarDatosP_SECTORES(string sFiltro, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INFORMACION_SOCIOS.P_SECTORES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pv_Filtro", OracleDbType.NVarchar2, 200)).Value = sFiltro;
            myCMD.Parameters.Add("C_SECTOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            DataSet ds = DevolverDataSet(myCMD, out sError);
            return ds;
        }

        public DataSet CargarDatosP_SECTOR(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INFORMACION_SOCIOS.P_SECTOR", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("C_SECTOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            DataSet ds = DevolverDataSet(myCMD, out sError);
            return ds;
        }

        public DataSet CargarDatosP_SUBSECTOR(string sCodSector, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INFORMACION_SOCIOS.P_SUBSECTOR", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SECTOR", OracleDbType.NVarchar2, 20)).Value = sCodSector;
            myCMD.Parameters.Add("C_SUBSECTOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            DataSet ds = DevolverDataSet(myCMD, out sError);
            return ds;
        }

        public DataSet CargarDatosP_INDUSTRIA(string sCodSector, string sCodSubSector, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INFORMACION_SOCIOS.P_INDUSTRIA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SECTOR", OracleDbType.NVarchar2, 20)).Value = sCodSector;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUBSECTOR", OracleDbType.NVarchar2, 20)).Value = sCodSubSector;
            myCMD.Parameters.Add("C_INDUSTRIA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            DataSet ds = DevolverDataSet(myCMD, out sError);
            return ds;
        }


        public DataSet CargarDatosP_TIPOS_RESIDENCIA(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INFORMACION_SOCIOS.P_TIPOS_RESIDENCIA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("C_TIPOS_RESIDENCIA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            DataSet ds = DevolverDataSet(myCMD, out sError);
            return ds;
        }

        public DataSet CargarDatosP_PARENTESCO(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INFORMACION_SOCIOS.P_PARENTESCO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("C_PARENTESCO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            DataSet ds = DevolverDataSet(myCMD, out sError);
            return ds;
        }

        public DataSet CargaP_TIPOS_IDENTIFICA(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INFORMACION_SOCIOS.P_TIPOS_IDENTIFICA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("C_TIPOS_IDENTIFICA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargaP_OFICIAL_CUENTA(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INFORMACION_SOCIOS.P_OFICIAL_CUENTA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("C_OFICIAL_CUENTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargaP_RED_RELACION(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INFORMACION_SOCIOS.P_RED_RELACION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("C_RED_RELACION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargaP_TIPO_RELACION(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INFORMACION_SOCIOS.P_TIPO_RELACION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("C_TIPO_RELACION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargaP_CALIFICA_RELACION(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INFORMACION_SOCIOS.P_CALIFICA_RELACION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("C_CALIFICA_RELACION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargaP_CUENTAS_COBRAR(string sCodigoEmpresa, string sCodigoSocio, out string sMensaje, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PAGOS_CREDITO.P_CUENTAS_COBRAR", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.NVarchar2, 20)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.NVarchar2, 20)).Value = sCodigoSocio;
            myCMD.Parameters.Add("C_CUENTAS_COB", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            OracleParameter paramter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            sMensaje = paramter.Value.ToString();
            return dt;
        }

        public DataSet CargaP_CATEGORIA_OCUPA(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INFORMACION_SOCIOS.P_CATEGORIA_OCUPA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("C_CATEGORIA_OCUPA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet GrabarDatos(string sCodigoEmpresa, string sCodigoSocio, out string sMensaje, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INFORMACION_SOCIOS.P_CUENTAS_COBRAR", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.NVarchar2, 20)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.NVarchar2, 20)).Value = sCodigoSocio;
            myCMD.Parameters.Add("C_CUENTAS_COB", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            OracleParameter paramter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            sMensaje = paramter.Value.ToString();
            return dt;
        }

        /*/////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
         ////////////////////////////////////////CODIGO MODIFICADO/////////////////////////////////////////////////////////////////////////////////////////////
         ////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////*/
        public Boolean GrabarDatosSocios(string sPn_CodigoSocio, string sPn_CodigoEmpresa, string sPn_CodigoEstadoCivil, string sPn_McliSexo, string sPn_ETNIA,
                                       string sPn_CodigoProfesion, string sPn_McliLugNaci, string sPn_McliFecNaci, string sPn_CodigoInstruccion,
                                       string sPn_McliCargasFami, string sPn_McliNucleoFamiliar, string sPn_ObservacionProfesion, string sPn_Apoderado,
                                       string sPn_ApoNumId, string sPn_ApoNom, string sPn_Codigo_Identificacion, string sPn_Mcli_Numero_Id,
                                       string sPV_EMAIL, string sPV_NUM_SERVICIO_BASICO, string sPV_DESC_SERVICIO_BASICO, string sPV_HABILIDADES_ESPECIALES,
                                       string sPN_CODIGO_USUARIO_OFICIAL, string sPn_SueldoPromMensual, string sPn_BonoGobierno,
                                       string sTipoPersona, out string sPv_CodigoError,
                                       string sPv_SING_APELLIDO_REPRES1, string sPv_SING_NOMBRE_REPRES1, string sPv_SING_APELLIDO_REPRES2, string sPv_SING_NOMBRE_REPRES2,
                                       string sPv_EMAIL, string sPv_FECHA_CONSTITUCION,
                                       string sPv_mcli_sexo_conyu, string sPv_codigo_profesion_conyu, string sPv_codigo_ocupacion_conyu, string sPv_codigo_instruccion_conyu,
                                       string sPv_mcli_lugnaci_conyu, string sPv_mcli_fecnaci_conyu, string sPv_codigo_identificacion_conyu, string sPv_codigo_numero_id_conyu,
                                       string sPv_mcli_nombres_conyu, string sPv_mcli_apellidos_conyu, string sPv_ingresos_conyuge, string sPv_lugtracon_conyu, string spn_CODIGO_DESTINO_conyu,
                                       string spn_CODIGO_DESTINO_DET_conyu, string sCodigoUsuario,
                                       DataSet dtInfo, string sProRelaComer, string sBenefMuerte, string sOriIngEco, string sCauVin, string sFechaCauVin, string sPn_TieneSeguro, string sPn_Tip_Rela_Coop,
                                       string sPN_CODIGO_USUARIO_OFICIAL_PJ, string sPn_SueldoPromMensual_PJ, string sOriIngEco_PJ, string sCauVin_PJ, string sFechaCauVin_PJ, DataSet dt, string sExpPoliticamente,
                                       string sCargoPolitico, string sVinculoPolitico, string sNombPersona, string sVinculoPersona, string sTieneRela, string sRecibira, string sEnviara,
                                       string sNombNegocio, string CargoNegocio, string sFecIngNegocio, string sIngNegocio, string sActNegocio, string sDirecNegocio, string sTelfNegocio,
                                       string sFechaDesvinPerNatu, string sFechaDesvinPerJuri, string sEsFinanciera, string sGeneroRepres1, string sGeneroRepres2,
                                       string sTipoIdentRep1, string sTipoIdentRep2, string sCedulaRep1, string sCedulaRep2, string sTieneCuenOtrInsFinanciera, string sTieneFinalidadLucro, string sTieneVulnerabilidad,
                                       string sObservacionEmail, string sAceptaTarjeta, string sMotivo, string sInterdicto, string sCanal, string sCodigoSucursal, string sCodigoAgencia, string sNombreMaquina, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            Boolean r = false;
            int iresult;
            sPv_CodigoError = "";
            sError = "";
            string sPrimeraVezIS = "S", sPrimeraVezES = "S", sPrimeraVezAS = "S", sPrimeraVezPS = "S";

            if (sTipoPersona.Equals("1"))
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_CLIENTES.P_ACTUALIZA_CLIENTES";
                myCMD.CommandType = CommandType.StoredProcedure;
                OracleParameter paramter0 = myCMD.Parameters.Add("Pn_CodigoSocio", OracleDbType.Decimal);
                paramter0.Direction = ParameterDirection.InputOutput;
                paramter0.Value = sPn_CodigoSocio;
                OracleParameter paramter1 = myCMD.Parameters.Add("Pn_CodigoEmpresa", OracleDbType.Decimal);
                paramter1.Direction = ParameterDirection.InputOutput;
                paramter1.Value = sPn_CodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEstadoCivil", OracleDbType.Decimal)).Value = sPn_CodigoEstadoCivil;
                myCMD.Parameters.Add(new OracleParameter("Pn_McliSexo", OracleDbType.NVarchar2, 200)).Value = sPn_McliSexo;
                myCMD.Parameters.Add(new OracleParameter("Pn_ETNIA", OracleDbType.Decimal)).Value = sPn_ETNIA;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoProfesion", OracleDbType.Decimal)).Value = sPn_CodigoProfesion;
                myCMD.Parameters.Add(new OracleParameter("Pn_McliLugNaci", OracleDbType.NVarchar2, 200)).Value = sPn_McliLugNaci;
                myCMD.Parameters.Add(new OracleParameter("Pn_McliFecNaci", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sPn_McliFecNaci).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoInstruccion", OracleDbType.Decimal)).Value = sPn_CodigoInstruccion;
                myCMD.Parameters.Add(new OracleParameter("Pn_McliCargasFami", OracleDbType.Decimal)).Value = Int32.TryParse(sPn_McliCargasFami, out iresult) ? sPn_McliCargasFami : "0";
                myCMD.Parameters.Add(new OracleParameter("Pn_McliNucleoFamiliar", OracleDbType.Decimal)).Value = Int32.TryParse(sPn_McliNucleoFamiliar, out iresult) ? sPn_McliNucleoFamiliar : "0";
                myCMD.Parameters.Add(new OracleParameter("Pn_ObservacionProfesion", OracleDbType.NVarchar2, 200)).Value = sPn_ObservacionProfesion;

                myCMD.Parameters.Add(new OracleParameter("Pn_Apoderado", OracleDbType.Decimal)).Value = sPn_Apoderado;//DATO CAMBIADO A NUMERICO

                myCMD.Parameters.Add(new OracleParameter("Pn_ApoNumId", OracleDbType.NVarchar2, 200)).Value = sPn_ApoNumId;
                myCMD.Parameters.Add(new OracleParameter("Pn_ApoNom", OracleDbType.NVarchar2, 200)).Value = sPn_ApoNom;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Identificacion", OracleDbType.NVarchar2, 200)).Value = sPn_Codigo_Identificacion;
                myCMD.Parameters.Add(new OracleParameter("Pn_Mcli_Numero_Id", OracleDbType.NVarchar2, 200)).Value = sPn_Mcli_Numero_Id;
                OracleParameter paramter2 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                paramter2.Direction = ParameterDirection.Output;
                myCMD.Parameters.Add(new OracleParameter("PV_EMAIL", OracleDbType.NVarchar2, 200)).Value = sPV_EMAIL;
                myCMD.Parameters.Add(new OracleParameter("PV_NUM_SERVICIO_BASICO", OracleDbType.NVarchar2, 200)).Value = sPV_NUM_SERVICIO_BASICO;
                myCMD.Parameters.Add(new OracleParameter("PV_DESC_SERVICIO_BASICO", OracleDbType.NVarchar2, 200)).Value = sPV_DESC_SERVICIO_BASICO;
                myCMD.Parameters.Add(new OracleParameter("PV_HABILIDADES_ESPECIALES", OracleDbType.NVarchar2, 200)).Value = sPV_HABILIDADES_ESPECIALES;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO_OFICIAL", OracleDbType.Decimal)).Value = Int32.TryParse(sPN_CODIGO_USUARIO_OFICIAL, out iresult) ? sPN_CODIGO_USUARIO_OFICIAL : "0";
                myCMD.Parameters.Add(new OracleParameter("Pn_SueldoPromMensual", OracleDbType.Decimal)).Value = Int32.TryParse(sPn_SueldoPromMensual, out iresult) ? sPn_SueldoPromMensual : "0";
                myCMD.Parameters.Add(new OracleParameter("Pn_BonoGobierno", OracleDbType.NVarchar2, 200)).Value = sPn_BonoGobierno;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

                myCMD.Parameters.Add(new OracleParameter("Pv_Proposito", OracleDbType.NVarchar2, 200)).Value = sProRelaComer;//DATO AGREGADO
                myCMD.Parameters.Add(new OracleParameter("Pv_Benef_Muerte", OracleDbType.NVarchar2, 200)).Value = sBenefMuerte;//DATO AGREGADO
                myCMD.Parameters.Add(new OracleParameter("Pv_Origen_Ingreso_economico", OracleDbType.NVarchar2, 200)).Value = sOriIngEco;//DATO AGREGADO
                myCMD.Parameters.Add(new OracleParameter("Pv_Causal_Vinculacion", OracleDbType.NVarchar2, 200)).Value = sCauVin;//DATO AGREGADO
                myCMD.Parameters.Add(new OracleParameter("Pd_Fecha_Vinculacion", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaCauVin).ToString("dd/MM/yyyy")));//DATO AGREGADO
                myCMD.Parameters.Add(new OracleParameter("Pv_TieneSeguro", OracleDbType.NVarchar2, 200)).Value = sPn_TieneSeguro;//DATO AGREGADO
                myCMD.Parameters.Add(new OracleParameter("Pn_TIPO_RELA_COOP", OracleDbType.Decimal)).Value = sPn_Tip_Rela_Coop;
                ////datos para exposicion politica de socio
                myCMD.Parameters.Add(new OracleParameter("Pn_Expo_Politicamente", OracleDbType.NVarchar2, 2)).Value = sExpPoliticamente;//DATO AGREGADO
                myCMD.Parameters.Add(new OracleParameter("Pn_Cargo_Politico", OracleDbType.NVarchar2, 100)).Value = sCargoPolitico;//DATO AGREGADO
                myCMD.Parameters.Add(new OracleParameter("Pn_vinculo_Politico", OracleDbType.NVarchar2, 100)).Value = sVinculoPolitico;//DATO AGREGADO
                myCMD.Parameters.Add(new OracleParameter("Pn_NombPer_Politico", OracleDbType.NVarchar2, 100)).Value = sNombPersona;//DATO AGREGADO
                myCMD.Parameters.Add(new OracleParameter("Pn_VinculoPer_Politico", OracleDbType.NVarchar2, 100)).Value = sVinculoPersona;//DATO AGREGADO
                myCMD.Parameters.Add(new OracleParameter("Pd_Fecha_Desviculacion", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaDesvinPerNatu).ToString("dd/MM/yyyy")));//DATO AGREGADO

                myCMD.Parameters.Add(new OracleParameter("Pv_tiene_cuen_otr_ins_finan", OracleDbType.NVarchar2, 100)).Value = sTieneCuenOtrInsFinanciera;
                myCMD.Parameters.Add(new OracleParameter("Pv_tiene_finalidad_lucro", OracleDbType.NVarchar2, 100)).Value = sTieneFinalidadLucro;
                myCMD.Parameters.Add(new OracleParameter("Pv_tiene_vulnerabilidad", OracleDbType.NVarchar2, 1)).Value = sTieneVulnerabilidad;
                myCMD.Parameters.Add(new OracleParameter("Pv_observacion_email", OracleDbType.NVarchar2, 150)).Value = sObservacionEmail;
                myCMD.Parameters.Add(new OracleParameter("pv_sing_acepta_tarjeta", OracleDbType.NVarchar2, 150)).Value = sAceptaTarjeta;
                myCMD.Parameters.Add(new OracleParameter("pv_sing_motivo", OracleDbType.NVarchar2, 1000)).Value = sMotivo;
                myCMD.Parameters.Add(new OracleParameter("Pn_Interdicto", OracleDbType.Decimal)).Value = sInterdicto;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                sPv_CodigoError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

                if (!r || sPv_CodigoError.Trim().Length != 0)
                {
                    sPv_CodigoError = "actualiza clientes : " + sPv_CodigoError;
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_CLIENTES.P_ACTUALIZA_RELA_EXTERIOR";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sPn_CodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sPn_CodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pv_Recibira", OracleDbType.NVarchar2, 200)).Value = sRecibira;
                myCMD.Parameters.Add(new OracleParameter("Pv_Recibira", OracleDbType.NVarchar2, 200)).Value = sEnviara;
                myCMD.Parameters.Add(new OracleParameter("Pv_Tiene_rela", OracleDbType.NVarchar2, 2)).Value = sTieneRela;
                OracleParameter paramter5 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                paramter5.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                sPv_CodigoError = paramter5.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter5.Value.ToString();

                if (!r || sPv_CodigoError.Trim().Length != 0)
                {
                    sPv_CodigoError = "actualiza rela_exterior : " + sPv_CodigoError;
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
            }
            if (sTipoPersona.Equals("2"))
            {
                DateTime fresult;
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_CLIENTES.P_ACTUALIZA_CLI_JUR";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sPn_CodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sPn_CodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pv_SING_APELLIDO_REPRES1", OracleDbType.NVarchar2, 200)).Value = sPv_SING_APELLIDO_REPRES1;
                myCMD.Parameters.Add(new OracleParameter("Pv_SING_NOMBRE_REPRES1", OracleDbType.NVarchar2, 200)).Value = sPv_SING_NOMBRE_REPRES1;
                myCMD.Parameters.Add(new OracleParameter("Pv_SING_APELLIDO_REPRES2", OracleDbType.NVarchar2, 200)).Value = sPv_SING_APELLIDO_REPRES2;
                myCMD.Parameters.Add(new OracleParameter("Pv_SING_NOMBRE_REPRES2", OracleDbType.NVarchar2, 200)).Value = sPv_SING_NOMBRE_REPRES2;
                myCMD.Parameters.Add(new OracleParameter("Pv_EMAIL", OracleDbType.NVarchar2, 200)).Value = sPv_EMAIL;
                myCMD.Parameters.Add(new OracleParameter("Pv_FECHA_CONSTITUCION", OracleDbType.Date)).Value = DateTime.TryParse(sPv_FECHA_CONSTITUCION, out fresult) ? new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sPv_FECHA_CONSTITUCION).ToString("dd/MM/yyyy"))) : new OracleDate(Convert.ToDateTime(Convert.ToDateTime(DateTime.Today).ToString("dd/MM/yyyy")));

                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO_OFICIAL", OracleDbType.Decimal)).Value = Int32.TryParse(sPN_CODIGO_USUARIO_OFICIAL_PJ, out iresult) ? sPN_CODIGO_USUARIO_OFICIAL_PJ : "0";
                myCMD.Parameters.Add(new OracleParameter("Pn_SueldoPromMensual", OracleDbType.Decimal)).Value = Int32.TryParse(sPn_SueldoPromMensual_PJ, out iresult) ? sPn_SueldoPromMensual_PJ : "0";
                myCMD.Parameters.Add(new OracleParameter("Pv_Origen_Ingreso_economico", OracleDbType.NVarchar2, 200)).Value = sOriIngEco_PJ;
                myCMD.Parameters.Add(new OracleParameter("Pv_Causal_Vinculacion", OracleDbType.NVarchar2, 200)).Value = sCauVin_PJ;
                myCMD.Parameters.Add(new OracleParameter("Pd_Fecha_Vinculacion", OracleDbType.Date)).Value = DateTime.TryParse(sFechaCauVin_PJ, out fresult) ? new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaCauVin_PJ).ToString("dd/MM/yyyy"))) : new OracleDate(Convert.ToDateTime(Convert.ToDateTime(DateTime.Today).ToString("dd/MM/yyyy")));//new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaCauVin_PJ).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("Pd_Fecha_Desvinculacion", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaDesvinPerJuri).ToString("dd/MM/yyyy")));//DATO AGREGADO;
                myCMD.Parameters.Add(new OracleParameter("pv_es_financiera", OracleDbType.NVarchar2, 10)).Value = sEsFinanciera;

                myCMD.Parameters.Add(new OracleParameter("PV_GENERO_REPRES1", OracleDbType.NVarchar2, 5)).Value = sGeneroRepres1;
                myCMD.Parameters.Add(new OracleParameter("PV_GENERO_REPRES2", OracleDbType.NVarchar2, 5)).Value = sGeneroRepres2;

                myCMD.Parameters.Add(new OracleParameter("Pv_sing_idenf_rep1", OracleDbType.NVarchar2, 5)).Value = sTipoIdentRep1;
                myCMD.Parameters.Add(new OracleParameter("Pv_sing_idenf_rep2", OracleDbType.NVarchar2, 5)).Value = sTipoIdentRep2;
                myCMD.Parameters.Add(new OracleParameter("Pv_sing_cedula_rep1", OracleDbType.NVarchar2, 20)).Value = sCedulaRep1;
                myCMD.Parameters.Add(new OracleParameter("Pv_sing_cedula_rep2", OracleDbType.NVarchar2, 20)).Value = sCedulaRep2;

                myCMD.Parameters.Add(new OracleParameter("Pv_tiene_cuen_otr_ins_finan", OracleDbType.NVarchar2, 100)).Value = sTieneCuenOtrInsFinanciera;
                myCMD.Parameters.Add(new OracleParameter("Pv_tiene_finalidad_lucro", OracleDbType.NVarchar2, 100)).Value = sTieneFinalidadLucro;
                myCMD.Parameters.Add(new OracleParameter("Pv_tiene_vulnerabilidad", OracleDbType.NVarchar2, 1)).Value = sTieneVulnerabilidad;

                OracleParameter paramter2 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
                paramter2.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPv_CodigoError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            }
            if (r && sPv_CodigoError.Trim().Length == 0)
            {


                //*BORRA LOS DATOS EXISTENTES CELULARES
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_CLIENTES.P_ACTUALIZA_CELULARES";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sPn_CodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sPn_CodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("PV_NUMERO", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("PV_COMPANIA", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pn_num_reg", OracleDbType.Decimal)).Value = 0;
                OracleParameter paramterC = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                paramterC.Direction = ParameterDirection.Output;
                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                sPv_CodigoError = paramterC.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterC.Value.ToString();
                if (!r || sPv_CodigoError.Trim().Length != 0)
                {
                    sPv_CodigoError = "ELIMINA  CELULARES : " + sPv_CodigoError;
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
                //FIN BORRA LOS DATOS EXISTENTES CELULARES   


                for (int i = 0; i < dtInfo.Tables["celulares"].Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_CLIENTES.P_ACTUALIZA_CELULARES";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sPn_CodigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sPn_CodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("PV_NUMERO", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["celulares"].Rows[i]["NUMERO"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("PV_COMPANIA", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["celulares"].Rows[i]["COMPANIA"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["celulares"].Rows[i]["OBSERVACIONES"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_num_reg", OracleDbType.Decimal)).Value = (i + 1).ToString();
                    OracleParameter paramter2 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                    paramter2.Direction = ParameterDirection.Output;
                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    sPv_CodigoError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                    if (!r || sPv_CodigoError.Trim().Length != 0)
                    {
                        sPv_CodigoError = "ACTUALIZAR CELULARES : " + sPv_CodigoError;
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                if (sTipoPersona.Equals("1"))
                {
                    //*BORRA LOS DATOS EXIXTENTES CERTIFICADOS
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_CLIENTES.P_ACTUALIZA_CERT_VOTACION";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sPn_CodigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sPn_CodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_NUM_CERT", OracleDbType.NVarchar2, 200)).Value = ".";
                    myCMD.Parameters.Add(new OracleParameter("PV_FECHA_CERT", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime("01/01/1900"));
                    myCMD.Parameters.Add(new OracleParameter("PV_OBSERVA_CERT", OracleDbType.NVarchar2, 200)).Value = ".";
                    myCMD.Parameters.Add(new OracleParameter("Pn_num_reg", OracleDbType.Decimal)).Value = 0;
                    OracleParameter paramterCER = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                    paramterCER.Direction = ParameterDirection.Output;
                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    sPv_CodigoError = paramterCER.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCER.Value.ToString();
                    if (!r || sPv_CodigoError.Trim().Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                    //FIN BORRA LOS DATOS EXIXTENTES CERTIFICADOS




                    for (int i = 0; i < dtInfo.Tables["certificados"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_CLIENTES.P_ACTUALIZA_CERT_VOTACION";
                        myCMD.CommandType = CommandType.StoredProcedure;
                        myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sPn_CodigoSocio;
                        myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sPn_CodigoEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("Pn_NUM_CERT", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["certificados"].Rows[i]["NUM_CERTIFICADO"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("PV_FECHA_CERT", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(dtInfo.Tables["certificados"].Rows[i]["FECHA_CERT"].ToString()));//dtInfo.Tables["certificados"].Rows[i]["FECHA_CERT"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("PV_OBSERVA_CERT", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["certificados"].Rows[i]["OBSERVA_CERT"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_num_reg", OracleDbType.Decimal)).Value = (i + 1).ToString();
                        OracleParameter paramter2 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                        paramter2.Direction = ParameterDirection.Output;
                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                        sPv_CodigoError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                        if (!r || sPv_CodigoError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }


                    //*BORRA LOS DATOS EXIXTENTES BENEFICIARIOS
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_CLIENTES.P_ACTUALIZA_BENEFICIARIOS";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sPn_CodigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sPn_CodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_nombres_apellidos", OracleDbType.NVarchar2, 200)).Value = ".";
                    myCMD.Parameters.Add(new OracleParameter("Pn_parentesco", OracleDbType.NVarchar2, 200)).Value = ".";
                    myCMD.Parameters.Add(new OracleParameter("Pn_porcentaje", OracleDbType.Decimal)).Value = 0;
                    myCMD.Parameters.Add(new OracleParameter("Pn_num_reg", OracleDbType.Decimal)).Value = 0;
                    OracleParameter paramterBEN = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                    paramterBEN.Direction = ParameterDirection.Output;
                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    sPv_CodigoError = paramterBEN.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterBEN.Value.ToString();
                    if (!r || sPv_CodigoError.Trim().Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                    //FIN BORRA LOS DATOS EXIXTENTES BENEFICIARIOS


                    for (int i = 0; i < dtInfo.Tables["beneficiarios"].Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_CLIENTES.P_ACTUALIZA_BENEFICIARIOS";
                        myCMD.CommandType = CommandType.StoredProcedure;
                        myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sPn_CodigoSocio;
                        myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sPn_CodigoEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("Pn_nombres_apellidos", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["beneficiarios"].Rows[i]["nombres_apellidos"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_parentesco", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["beneficiarios"].Rows[i]["parentesco"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_porcentaje", OracleDbType.Decimal)).Value = dtInfo.Tables["beneficiarios"].Rows[i]["porcentaje"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_num_reg", OracleDbType.Decimal)).Value = (i + 1).ToString();

                        OracleParameter paramter4 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                        paramter4.Direction = ParameterDirection.Output;
                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                        sPv_CodigoError = paramter4.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter4.Value.ToString();
                        if (!r || sPv_CodigoError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }

                }


                //*BORRA LOS DATOS EXISTENTES
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_CLIENTES.P_ACTUALIZA_CARGAS_FAM";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sPn_CodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sPn_CodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_CODIGO_PARENTESCO", OracleDbType.Decimal)).Value = 1;
                myCMD.Parameters.Add(new OracleParameter("PV_FECHA_NACIMIENTO", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime("01/01/1900"));
                myCMD.Parameters.Add(new OracleParameter("PV_GENERO", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("PV_NOMBRES", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("PV_ESCOLARIDAD", OracleDbType.NVarchar2, 200)).Value = "1";
                myCMD.Parameters.Add(new OracleParameter("PV_NOMBRE_ESTAB_EDU", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("PV_OBSER", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pn_num_reg", OracleDbType.Decimal)).Value = 0;

                myCMD.Parameters.Add(new OracleParameter("Pv_Cedula", OracleDbType.NVarchar2, 200)).Value = ".";

                OracleParameter paramtercf = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                paramtercf.Direction = ParameterDirection.Output;
                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                sPv_CodigoError = paramtercf.Value.ToString().ToUpper().Equals("NULL") ? "" : paramtercf.Value.ToString();
                if (!r || sPv_CodigoError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
                //FIN BORRA LOS DATOS EXISTENTES

                for (int i = 0; i < dtInfo.Tables["cargasfamiliares"].Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_CLIENTES.P_ACTUALIZA_CARGAS_FAM";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sPn_CodigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sPn_CodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_CODIGO_PARENTESCO", OracleDbType.Decimal)).Value = dtInfo.Tables["cargasfamiliares"].Rows[i]["CODIGO_PARENTESCO"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("PV_FECHA_NACIMIENTO", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(dtInfo.Tables["cargasfamiliares"].Rows[i]["FECHA_NACIMIENTO"].ToString()));
                    myCMD.Parameters.Add(new OracleParameter("PV_GENERO", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["cargasfamiliares"].Rows[i]["GENERO"].ToString().Substring(0, 1);
                    myCMD.Parameters.Add(new OracleParameter("PV_NOMBRES", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["cargasfamiliares"].Rows[i]["NOMBRES"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("PV_ESCOLARIDAD", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["cargasfamiliares"].Rows[i]["escolaridad"].ToString();//codigoinstrucion
                    myCMD.Parameters.Add(new OracleParameter("PV_NOMBRE_ESTAB_EDU", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["cargasfamiliares"].Rows[i]["NOMBRE_ESTAB_EDU"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("PV_OBSER", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["cargasfamiliares"].Rows[i]["OBSER"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_num_reg", OracleDbType.Decimal)).Value = (i + 1).ToString();

                    myCMD.Parameters.Add(new OracleParameter("Pv_Cedula", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["cargasfamiliares"].Rows[i]["CEDULA"].ToString();

                    OracleParameter paramter2 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                    paramter2.Direction = ParameterDirection.Output;
                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    sPv_CodigoError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                    if (!r || sPv_CodigoError.Trim().Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                //*BORRA LOS DATOS EXISTENTES DIRECCIONES
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_CLIENTES.P_ACTUALIZA_DIR_CLI";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sPn_CodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sPn_CodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pv_Mcli_Lugar_Dir", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_Mcli_Calle_Prin", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_Mcli_Calle_Secu", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_Mcli_Numerocasa", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_Mcli_Sector", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_Mcli_Telefonos", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_Codigo_Residencia", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pd_Fecha_Ingreso", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime("01/01/1900").ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("Pv_Tiempo_Residencia", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_Tipo_Tiempo", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_Mcli_Telefono_Celular", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_Tipo_Sector", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pn_Num_registro_dir", OracleDbType.Decimal)).Value = 0;
                myCMD.Parameters.Add(new OracleParameter("Pv_Mcli_Barrio", OracleDbType.NVarchar2, 2000)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_MCLI_LAT", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_MCLI_LONG", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_MARGINAL", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_Codigo_Postal", OracleDbType.NVarchar2, 200)).Value = ".";
                OracleParameter paramterDIR = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                paramterDIR.Direction = ParameterDirection.Output;
                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                sPv_CodigoError = paramterDIR.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterDIR.Value.ToString();
                if (!r || sPv_CodigoError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
                //FIN BORRA LOS DATOS EXISTENTES DIRECCIONES




                for (int i = 0; i < dtInfo.Tables["direccionsocio"].Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_CLIENTES.P_ACTUALIZA_DIR_CLI";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sPn_CodigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sPn_CodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Mcli_Lugar_Dir", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["direccionsocio"].Rows[i]["mcli_lugar_dir"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Mcli_Calle_Prin", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["direccionsocio"].Rows[i]["mcli_calle_prin"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Mcli_Calle_Secu", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["direccionsocio"].Rows[i]["mcli_calle_secu"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Mcli_Numerocasa", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["direccionsocio"].Rows[i]["mcli_numerocasa"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Mcli_Sector", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["direccionsocio"].Rows[i]["mcli_sector"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Mcli_Telefonos", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["direccionsocio"].Rows[i]["mcli_telefonos"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Codigo_Residencia", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["direccionsocio"].Rows[i]["codigo_residencia"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pd_Fecha_Ingreso", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(dtInfo.Tables["direccionsocio"].Rows[i]["fecha_ingreso"].ToString()).ToString("dd/MM/yyyy")));
                    myCMD.Parameters.Add(new OracleParameter("Pv_Tiempo_Residencia", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["direccionsocio"].Rows[i]["tiempo_residencia"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Tipo_Tiempo", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["direccionsocio"].Rows[i]["tipo_tiempo"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Mcli_Telefono_Celular", OracleDbType.NVarchar2, 200)).Value = "";
                    myCMD.Parameters.Add(new OracleParameter("Pv_Tipo_Sector", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["direccionsocio"].Rows[i]["tipo_sector"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Num_registro_dir", OracleDbType.Decimal)).Value = (i + 1).ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Mcli_Barrio", OracleDbType.NVarchar2, 2000)).Value = dtInfo.Tables["direccionsocio"].Rows[i]["mcli_barrio"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_MCLI_LAT", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["direccionsocio"].Rows[i]["mcli_lat"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_MCLI_LONG", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["direccionsocio"].Rows[i]["mcli_long"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_MARGINAL", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["direccionsocio"].Rows[i]["marginal"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Codigo_Postal", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["direccionsocio"].Rows[i]["codigo_postal"].ToString();

                    OracleParameter paramter2 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                    paramter2.Direction = ParameterDirection.Output;
                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    sPv_CodigoError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                    if (!r || sPv_CodigoError.Trim().Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                //*BORRA DATOS TRABAJO PRINCIPAL
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_CLIENTES.P_ACTUALIZA_ACTIVIDADES_PRIN";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sPn_CodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sPn_CodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pv_tiempo_act_principal", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_CODIGO_SECTOR", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_direccion", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_telefono", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_cargo", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pd_fecha_ingreso_trab", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime("01/01/1900").ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("Pv_razon_social", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_tipo_tiempo_trab", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_observaciones", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pn_Num_registro_actp", OracleDbType.Decimal)).Value = 0;
                myCMD.Parameters.Add(new OracleParameter("Pn_CODIGO_SUBSECTOR", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pn_CODIGO_INDUSTRIA_NIVEL1", OracleDbType.NVarchar2, 200)).Value = ".";
                OracleParameter paramterAP = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                paramterAP.Direction = ParameterDirection.Output;
                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                sPv_CodigoError = paramterAP.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterAP.Value.ToString();
                if (!r || sPv_CodigoError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
                //FIN BORRA DATOS TRABAJO PRINCIPAL


                for (int i = 0; i < dtInfo.Tables["trabajoprin"].Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_CLIENTES.P_ACTUALIZA_ACTIVIDADES_PRIN";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sPn_CodigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sPn_CodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pv_tiempo_act_principal", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["trabajoprin"].Rows[i]["tiempo_act_principal"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_CODIGO_SECTOR", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["trabajoprin"].Rows[i]["codigo_sector"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_direccion", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["trabajoprin"].Rows[i]["direccion"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_telefono", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["trabajoprin"].Rows[i]["telefono"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_cargo", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["trabajoprin"].Rows[i]["cargo"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pd_fecha_ingreso_trab", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(dtInfo.Tables["trabajoprin"].Rows[i]["fecha_ingreso"].ToString()).ToString("dd/MM/yyyy")));
                    myCMD.Parameters.Add(new OracleParameter("Pv_razon_social", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["trabajoprin"].Rows[i]["razon_social"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_tipo_tiempo_trab", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["trabajoprin"].Rows[i]["tipo_tiempo"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_observaciones", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["trabajoprin"].Rows[i]["observaciones"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Num_registro_actp", OracleDbType.Decimal)).Value = (i + 1).ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_CODIGO_SUBSECTOR", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["trabajoprin"].Rows[i]["codigo_subsector"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_CODIGO_INDUSTRIA_NIVEL1", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["trabajoprin"].Rows[i]["codigo_industria_nivel1"].ToString();
                    OracleParameter paramter2 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                    paramter2.Direction = ParameterDirection.Output;
                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    sPv_CodigoError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                    if (!r || sPv_CodigoError.Trim().Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                //*BORRA DATOS ACTIVIDAD SECUNDARIA
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_CLIENTES.P_ACTUALIZA_ACTIVIDADES_SECU";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sPn_CodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sPn_CodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pv_tiempo_act_sec", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_CODIGO_SECTOR", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_direccion_sec", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_telefono_sec", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_cargo_sec", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pd_fecha_ingreso_trab_sec", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime("01/01/1900").ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("Pv_razon_social_sec", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_tipo_tiempo_trab_sec", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_observaciones_sec", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pn_Num_registro_acts", OracleDbType.Decimal)).Value = 0;
                myCMD.Parameters.Add(new OracleParameter("Pn_CODIGO_SUBSECTOR", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pn_CODIGO_INDUSTRIA_NIVEL1", OracleDbType.NVarchar2, 200)).Value = ".";
                OracleParameter paramterTRABSEC = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                paramterTRABSEC.Direction = ParameterDirection.Output;
                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                sPv_CodigoError = paramterTRABSEC.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterTRABSEC.Value.ToString();
                if (!r || sPv_CodigoError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
                //FIN BORRA DATOS ACTIVIDAD SECUNDARIA




                for (int i = 0; i < dtInfo.Tables["trabajosec"].Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_CLIENTES.P_ACTUALIZA_ACTIVIDADES_SECU";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sPn_CodigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sPn_CodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pv_tiempo_act_sec", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["trabajosec"].Rows[i]["tiempo_act_sec"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_CODIGO_SECTOR", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["trabajosec"].Rows[i]["codigo_sector"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_direccion_sec", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["trabajosec"].Rows[i]["direccion"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_telefono_sec", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["trabajosec"].Rows[i]["telefono"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_cargo_sec", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["trabajosec"].Rows[i]["cargo"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pd_fecha_ingreso_trab_sec", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(dtInfo.Tables["trabajosec"].Rows[i]["fecha_ingreso"].ToString()).ToString("dd/MM/yyyy")));
                    myCMD.Parameters.Add(new OracleParameter("Pv_razon_social_sec", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["trabajosec"].Rows[i]["razon_social"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_tipo_tiempo_trab_sec", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["trabajosec"].Rows[i]["tipo_tiempo"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_observaciones_sec", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["trabajosec"].Rows[i]["observaciones"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Num_registro_acts", OracleDbType.Decimal)).Value = (i + 1).ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_CODIGO_SUBSECTOR", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["trabajosec"].Rows[i]["codigo_subsector"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_CODIGO_INDUSTRIA_NIVEL1", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["trabajosec"].Rows[i]["codigo_industria_nivel1"].ToString();
                    OracleParameter paramter2 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                    paramter2.Direction = ParameterDirection.Output;
                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    sPv_CodigoError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                    if (!r || sPv_CodigoError.Trim().Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }


                //*BORRA DATOS REFERENCIAS BANCARIAS
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_CLIENTES.P_ACTUALIZA_REF_BANCARIAS";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sPn_CodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sPn_CodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pv_Refb_Tipo_Cta", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_Refb_Num_Cta", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_Refb_Nom_Inst", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_Refb_Cifras", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_Refb_Observac", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pn_Num_registro_refB", OracleDbType.Decimal)).Value = 0;
                OracleParameter paramterREFBAN = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                paramterREFBAN.Direction = ParameterDirection.Output;
                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                sPv_CodigoError = paramterREFBAN.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterREFBAN.Value.ToString();
                if (!r || sPv_CodigoError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
                //FIN BORRA DATOS REFERENCIAS BANCARIAS




                for (int i = 0; i < dtInfo.Tables["refbancarias"].Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_CLIENTES.P_ACTUALIZA_REF_BANCARIAS";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sPn_CodigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sPn_CodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Refb_Tipo_Cta", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["refbancarias"].Rows[i]["refb_tipo_cta"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Refb_Num_Cta", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["refbancarias"].Rows[i]["refb_num_cta"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Refb_Nom_Inst", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["refbancarias"].Rows[i]["refb_nom_inst"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Refb_Cifras", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["refbancarias"].Rows[i]["refb_cifras"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Refb_Observac", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["refbancarias"].Rows[i]["refb_observac"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Num_registro_refB", OracleDbType.Decimal)).Value = (i + 1).ToString();
                    OracleParameter paramter2 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                    paramter2.Direction = ParameterDirection.Output;
                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    sPv_CodigoError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                    if (!r || sPv_CodigoError.Trim().Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                //*BORRA DATOS REFERENCIAS PERSONALES
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_CLIENTES.P_ACTUALIZA_REF_PERSONALES";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sPn_CodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sPn_CodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pv_Rper_Nombre", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_Rper_Direccion", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_Rper_Telefono", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pn_Num_registro_refP", OracleDbType.Decimal)).Value = 0;
                OracleParameter paramterREFPER = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                paramterREFPER.Direction = ParameterDirection.Output;
                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                sPv_CodigoError = paramterREFPER.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterREFPER.Value.ToString();
                if (!r || sPv_CodigoError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
                //FIN BORRA DATOS REFERENCIAS PERSONALES


                for (int i = 0; i < dtInfo.Tables["refpersonales"].Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_CLIENTES.P_ACTUALIZA_REF_PERSONALES";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sPn_CodigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sPn_CodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Rper_Nombre", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["refpersonales"].Rows[i]["rper_nombre"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Rper_Direccion", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["refpersonales"].Rows[i]["rper_direccion"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Rper_Telefono", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["refpersonales"].Rows[i]["rper_telefono"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Num_registro_refP", OracleDbType.Decimal)).Value = (i + 1).ToString();
                    OracleParameter paramter2 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                    paramter2.Direction = ParameterDirection.Output;
                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    sPv_CodigoError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                    if (!r || sPv_CodigoError.Trim().Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                //*BORRA DATOS REFERENCIAS COMERCIALES
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_CLIENTES.P_ACTUALIZA_REF_COMERCIALES";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sPn_CodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sPn_CodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pv_Reco_Estableci", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_Reco_Deuda", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_Reco_Plazo", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_Reco_Per_Plazo", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_Reco_Telefono", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pn_Num_registro_refC", OracleDbType.Decimal)).Value = 0;
                OracleParameter paramterREFCO = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                paramterREFCO.Direction = ParameterDirection.Output;
                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                sPv_CodigoError = paramterREFCO.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterREFCO.Value.ToString();
                if (!r || sPv_CodigoError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
                //FIN BORRA DATOS REFERENCIAS COMERCIALES



                for (int i = 0; i < dtInfo.Tables["refcomerciales"].Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_CLIENTES.P_ACTUALIZA_REF_COMERCIALES";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sPn_CodigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sPn_CodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Reco_Estableci", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["refcomerciales"].Rows[i]["reco_estableci"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Reco_Deuda", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["refcomerciales"].Rows[i]["reco_deuda"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Reco_Plazo", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["refcomerciales"].Rows[i]["reco_plazo"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Reco_Per_Plazo", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["refcomerciales"].Rows[i]["reco_per_plazo"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Reco_Telefono", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["refcomerciales"].Rows[i]["reco_telefono"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Num_registro_refC", OracleDbType.Decimal)).Value = (i + 1).ToString();
                    OracleParameter paramter2 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                    paramter2.Direction = ParameterDirection.Output;
                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    sPv_CodigoError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                    if (!r || sPv_CodigoError.Trim().Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                //*BORRA DATOS RED RELACIONES
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_CLIENTES.P_ACTUALIZA_RED_RELACIONES";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sPn_CodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sPn_CodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pv_Mcli_Fami_o_Socio", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_Mcli_Parentesco", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_Mcli_Direc_Fami", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_Mcli_Telef_Fami", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_Socio_Si_No", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_Tipo_Relacion", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_Conocido_Por", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_Calificacion", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pn_Num_registro_rel", OracleDbType.Decimal)).Value = 0;
                OracleParameter paramterREDRELA = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                paramterREDRELA.Direction = ParameterDirection.Output;
                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                sPv_CodigoError = paramterREDRELA.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterREDRELA.Value.ToString();
                if (!r || sPv_CodigoError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
                //FIN BORRA DATOS RED RELACIONES



                for (int i = 0; i < dtInfo.Tables["refredrelacion"].Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_CLIENTES.P_ACTUALIZA_RED_RELACIONES";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sPn_CodigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sPn_CodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Mcli_Fami_o_Socio", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["refredrelacion"].Rows[i]["mcli_fami_o_socio"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Mcli_Parentesco", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["refredrelacion"].Rows[i]["mcli_parentesco"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Mcli_Direc_Fami", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["refredrelacion"].Rows[i]["mcli_direc_fami"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Mcli_Telef_Fami", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["refredrelacion"].Rows[i]["mcli_telef_fami"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Socio_Si_No", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["refredrelacion"].Rows[i]["socio_si_no"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Tipo_Relacion", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["refredrelacion"].Rows[i]["tipo_relacion"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Conocido_Por", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["refredrelacion"].Rows[i]["conocido_por"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Calificacion", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["refredrelacion"].Rows[i]["calificacion"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Num_registro_rel", OracleDbType.Decimal)).Value = (i + 1).ToString();
                    OracleParameter paramter2 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                    paramter2.Direction = ParameterDirection.Output;
                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    sPv_CodigoError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                    if (!r || sPv_CodigoError.Trim().Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }


                if (sTipoPersona.Equals("1"))
                {
                    if (sPn_CodigoEstadoCivil == "1" || sPn_CodigoEstadoCivil == "5")
                    {
                        DateTime fresult;
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_CLIENTES.P_ACTUALIZA_DAT_CONY_CLI";
                        myCMD.CommandType = CommandType.StoredProcedure;
                        myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sPn_CodigoSocio;
                        myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sPn_CodigoEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("Pv_mcli_sexo", OracleDbType.NVarchar2, 200)).Value = ".";
                        myCMD.Parameters.Add(new OracleParameter("Pv_codigo_profesion", OracleDbType.NVarchar2, 200)).Value = ".";
                        myCMD.Parameters.Add(new OracleParameter("Pv_codigo_ocupacion", OracleDbType.NVarchar2, 200)).Value = ".";
                        myCMD.Parameters.Add(new OracleParameter("Pv_codigo_instruccion", OracleDbType.NVarchar2, 200)).Value = ".";
                        myCMD.Parameters.Add(new OracleParameter("Pv_mcli_lugnaci", OracleDbType.NVarchar2, 200)).Value = ".";
                        myCMD.Parameters.Add(new OracleParameter("Pv_mcli_fecnaci", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(DateTime.TryParse("01/01/1900", out fresult) ? Convert.ToDateTime("01/01/1900").ToString("dd/MM/yyyy") : DateTime.Today.ToString("dd/MM/yyyy")));
                        myCMD.Parameters.Add(new OracleParameter("Pv_codigo_identificacion", OracleDbType.NVarchar2, 200)).Value = ".";
                        myCMD.Parameters.Add(new OracleParameter("Pv_codigo_numero_id", OracleDbType.NVarchar2, 200)).Value = ".";
                        myCMD.Parameters.Add(new OracleParameter("Pv_mcli_nombres", OracleDbType.NVarchar2, 200)).Value = ".";
                        myCMD.Parameters.Add(new OracleParameter("Pv_mcli_apellidos", OracleDbType.NVarchar2, 200)).Value = ".";
                        myCMD.Parameters.Add(new OracleParameter("Pv_ingresos_conyuge", OracleDbType.NVarchar2, 200)).Value = ".";
                        myCMD.Parameters.Add(new OracleParameter("Pv_lugtracon", OracleDbType.NVarchar2, 200)).Value = ".";
                        myCMD.Parameters.Add(new OracleParameter("Pn_Num_registro_DatCC", OracleDbType.NVarchar2, 200)).Value = 0;
                        OracleParameter paramterACTDATCONCLI = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                        paramterACTDATCONCLI.Direction = ParameterDirection.Output;
                        myCMD.Parameters.Add(new OracleParameter("pn_CODIGO_DESTINO", OracleDbType.NVarchar2, 200)).Value = ".";
                        myCMD.Parameters.Add(new OracleParameter("pn_CODIGO_DESTINO_DET", OracleDbType.NVarchar2, 200)).Value = ".";
                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                        sPv_CodigoError = paramterACTDATCONCLI.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterACTDATCONCLI.Value.ToString();
                        if (!r || sPv_CodigoError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }




                        //DateTime fresult;
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_CLIENTES.P_ACTUALIZA_DAT_CONY_CLI";
                        myCMD.CommandType = CommandType.StoredProcedure;
                        myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sPn_CodigoSocio;
                        myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sPn_CodigoEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("Pv_mcli_sexo", OracleDbType.NVarchar2, 200)).Value = sPv_mcli_sexo_conyu;
                        myCMD.Parameters.Add(new OracleParameter("Pv_codigo_profesion", OracleDbType.NVarchar2, 200)).Value = sPv_codigo_profesion_conyu;
                        myCMD.Parameters.Add(new OracleParameter("Pv_codigo_ocupacion", OracleDbType.NVarchar2, 200)).Value = sPv_codigo_ocupacion_conyu;
                        myCMD.Parameters.Add(new OracleParameter("Pv_codigo_instruccion", OracleDbType.NVarchar2, 200)).Value = sPv_codigo_instruccion_conyu;
                        myCMD.Parameters.Add(new OracleParameter("Pv_mcli_lugnaci", OracleDbType.NVarchar2, 200)).Value = sPv_mcli_lugnaci_conyu;
                        myCMD.Parameters.Add(new OracleParameter("Pv_mcli_fecnaci", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(DateTime.TryParse(sPv_mcli_fecnaci_conyu, out fresult) ? Convert.ToDateTime(sPv_mcli_fecnaci_conyu).ToString("dd/MM/yyyy") : DateTime.Today.ToString("dd/MM/yyyy")));
                        myCMD.Parameters.Add(new OracleParameter("Pv_codigo_identificacion", OracleDbType.NVarchar2, 200)).Value = sPv_codigo_identificacion_conyu;
                        myCMD.Parameters.Add(new OracleParameter("Pv_codigo_numero_id", OracleDbType.NVarchar2, 200)).Value = sPv_codigo_numero_id_conyu;
                        myCMD.Parameters.Add(new OracleParameter("Pv_mcli_nombres", OracleDbType.NVarchar2, 200)).Value = sPv_mcli_nombres_conyu;
                        myCMD.Parameters.Add(new OracleParameter("Pv_mcli_apellidos", OracleDbType.NVarchar2, 200)).Value = sPv_mcli_apellidos_conyu;
                        myCMD.Parameters.Add(new OracleParameter("Pv_ingresos_conyuge", OracleDbType.NVarchar2, 200)).Value = sPv_ingresos_conyuge;
                        myCMD.Parameters.Add(new OracleParameter("Pv_lugtracon", OracleDbType.NVarchar2, 200)).Value = sPv_lugtracon_conyu;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Num_registro_DatCC", OracleDbType.NVarchar2, 200)).Value = "1";
                        OracleParameter paramter2 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                        paramter2.Direction = ParameterDirection.Output;
                        myCMD.Parameters.Add(new OracleParameter("pn_CODIGO_DESTINO", OracleDbType.NVarchar2, 200)).Value = spn_CODIGO_DESTINO_conyu;
                        myCMD.Parameters.Add(new OracleParameter("pn_CODIGO_DESTINO_DET", OracleDbType.NVarchar2, 200)).Value = spn_CODIGO_DESTINO_DET_conyu;
                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                        sPv_CodigoError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

                        if (r && sPv_CodigoError.Trim().Length == 0)
                        {

                            //*BORRA DATOS RED DIR CONY CLI
                            myCMD = new OracleCommand();
                            myCMD.Transaction = myTrans;
                            myCMD.Connection = cn;
                            myCMD.CommandText = "PK_CLIENTES.P_ACTUALIZA_DIR_CONY_CLI";
                            myCMD.CommandType = CommandType.StoredProcedure;
                            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sPn_CodigoSocio;
                            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sPn_CodigoEmpresa;
                            myCMD.Parameters.Add(new OracleParameter("Pv_Fecha_Ingreso", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime("01/01/1900").ToString("dd/MM/yyyy")));
                            myCMD.Parameters.Add(new OracleParameter("Pv_Mcli_Lugar_Dir", OracleDbType.NVarchar2, 200)).Value = ".";
                            myCMD.Parameters.Add(new OracleParameter("Pv_Mcli_Calle_Prin", OracleDbType.NVarchar2, 200)).Value = ".";
                            myCMD.Parameters.Add(new OracleParameter("Pv_Mcli_Calle_Secu", OracleDbType.NVarchar2, 200)).Value = ".";
                            myCMD.Parameters.Add(new OracleParameter("Pv_Mcli_Numerocasa", OracleDbType.NVarchar2, 200)).Value = ".";
                            myCMD.Parameters.Add(new OracleParameter("Pv_Mcli_Sector", OracleDbType.NVarchar2, 200)).Value = ".";
                            myCMD.Parameters.Add(new OracleParameter("Pv_Mcli_Telefonos", OracleDbType.NVarchar2, 200)).Value = ".";
                            myCMD.Parameters.Add(new OracleParameter("Pv_Codigo_Residencia", OracleDbType.NVarchar2, 200)).Value = ".";
                            myCMD.Parameters.Add(new OracleParameter("Pv_Tiempo_Residencia", OracleDbType.NVarchar2, 200)).Value = ".";
                            myCMD.Parameters.Add(new OracleParameter("Pv_Tipo_Tiempo", OracleDbType.NVarchar2, 200)).Value = ".";
                            myCMD.Parameters.Add(new OracleParameter("Pn_Num_registro_DirCC", OracleDbType.NVarchar2, 200)).Value = 0;
                            myCMD.Parameters.Add(new OracleParameter("Pv_Mcli_Barrio", OracleDbType.NVarchar2, 200)).Value = ".";
                            OracleParameter paramterDIRCONCLI = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                            paramterDIRCONCLI.Direction = ParameterDirection.Output;
                            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                            sPv_CodigoError = paramterDIRCONCLI.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterDIRCONCLI.Value.ToString();
                            if (!r || sPv_CodigoError.Trim().Length != 0)
                            {
                                myTrans.Rollback();
                                cn.Close();
                                return r;
                            }
                            //FIN BORRA DATOS RED DIR CONY CLI




                            for (int i = 0; i < dtInfo.Tables["direccionconyu"].Rows.Count; i++)
                            {
                                myCMD = new OracleCommand();
                                myCMD.Transaction = myTrans;
                                myCMD.Connection = cn;
                                myCMD.CommandText = "PK_CLIENTES.P_ACTUALIZA_DIR_CONY_CLI";
                                myCMD.CommandType = CommandType.StoredProcedure;
                                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sPn_CodigoSocio;
                                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sPn_CodigoEmpresa;
                                myCMD.Parameters.Add(new OracleParameter("Pv_Fecha_Ingreso", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(dtInfo.Tables["direccionconyu"].Rows[i]["Fecha_Ingreso"].ToString()).ToString("dd/MM/yyyy")));
                                myCMD.Parameters.Add(new OracleParameter("Pv_Mcli_Lugar_Dir", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["direccionconyu"].Rows[i]["Mcli_Lugar_Dir"].ToString();
                                myCMD.Parameters.Add(new OracleParameter("Pv_Mcli_Calle_Prin", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["direccionconyu"].Rows[i]["Mcli_Calle_Prin"].ToString();
                                myCMD.Parameters.Add(new OracleParameter("Pv_Mcli_Calle_Secu", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["direccionconyu"].Rows[i]["Mcli_Calle_Secu"].ToString();
                                myCMD.Parameters.Add(new OracleParameter("Pv_Mcli_Numerocasa", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["direccionconyu"].Rows[i]["Mcli_Numerocasa"].ToString();
                                myCMD.Parameters.Add(new OracleParameter("Pv_Mcli_Sector", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["direccionconyu"].Rows[i]["Mcli_Sector"].ToString();
                                myCMD.Parameters.Add(new OracleParameter("Pv_Mcli_Telefonos", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["direccionconyu"].Rows[i]["Mcli_Telefonos"].ToString();
                                myCMD.Parameters.Add(new OracleParameter("Pv_Codigo_Residencia", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["direccionconyu"].Rows[i]["Codigo_Residencia"].ToString();
                                myCMD.Parameters.Add(new OracleParameter("Pv_Tiempo_Residencia", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["direccionconyu"].Rows[i]["Tiempo_Residencia"].ToString();
                                myCMD.Parameters.Add(new OracleParameter("Pv_Tipo_Tiempo", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["direccionconyu"].Rows[i]["Tipo_Tiempo"].ToString();
                                myCMD.Parameters.Add(new OracleParameter("Pn_Num_registro_DirCC", OracleDbType.NVarchar2, 200)).Value = (i + 1).ToString();
                                myCMD.Parameters.Add(new OracleParameter("Pv_Mcli_Barrio", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["direccionconyu"].Rows[i]["MCLI_BARRIO"].ToString();
                                paramter2 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                                paramter2.Direction = ParameterDirection.Output;
                                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                                sPv_CodigoError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                                if (!r || sPv_CodigoError.Trim().Length != 0)
                                {
                                    myTrans.Rollback();
                                    cn.Close();
                                    return r;
                                }
                            }
                        }

                        else
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                }



                //*BORRA DATOS VINCULADOS
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_CLIENTES.P_ACTUALIZA_VINCULADOS";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sPn_CodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sPn_CodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_CODIGO_SOCIO_V", OracleDbType.Decimal)).Value = 1;
                myCMD.Parameters.Add(new OracleParameter("Pn_COD_PARENTESCO", OracleDbType.Decimal)).Value = 1;
                myCMD.Parameters.Add(new OracleParameter("Pv_OBSERVACION", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pn_num_reg", OracleDbType.Decimal)).Value = 0;
                OracleParameter paramterVIN = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                paramterVIN.Direction = ParameterDirection.Output;
                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                sPv_CodigoError = paramterVIN.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterVIN.Value.ToString();
                if (!r || sPv_CodigoError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
                //FIN BORRA DATOS VINCULADOS


                for (int i = 0; i < dtInfo.Tables["vinculados"].Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_CLIENTES.P_ACTUALIZA_VINCULADOS";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sPn_CodigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sPn_CodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_CODIGO_SOCIO_V", OracleDbType.Decimal)).Value = dtInfo.Tables["vinculados"].Rows[i]["codigo_socio_v"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_COD_PARENTESCO", OracleDbType.Decimal)).Value = dtInfo.Tables["vinculados"].Rows[i]["cod_parentesco"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_OBSERVACION", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["vinculados"].Rows[i]["observacion"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_num_reg", OracleDbType.Decimal)).Value = (i + 1).ToString();
                    OracleParameter paramter2 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
                    paramter2.Direction = ParameterDirection.Output;
                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    sPv_CodigoError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                    if (!r || sPv_CodigoError.Trim().Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                ///Nuevo..!!! Informacion Financiera, Activos-Pasivos, Ingresos-Egresos para ficha Informacion Socios

                for (int i = 0; i < dt.Tables["infofinancieraCredito"].Rows.Count - 1; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_INFORMACION_SOCIOS.P_GRABA_INF_FINANCIERA_SOCIO";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sPn_CodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = 1;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sPn_CodigoSocio;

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

                    //datos nuevos para ficha de socio coopcrea  
                    myCMD.Parameters.Add(new OracleParameter("Pv_Nombre_negocio", OracleDbType.NVarchar2, 200)).Value = sNombNegocio;
                    myCMD.Parameters.Add(new OracleParameter("Pv_cargo_negocio", OracleDbType.NVarchar2, 200)).Value = CargoNegocio;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Nombre_negocio", OracleDbType.NVarchar2, 200)).Value = sFecIngNegocio;
                    myCMD.Parameters.Add(new OracleParameter("Pn_ingreso_negocio", OracleDbType.Decimal)).Value = sIngNegocio;
                    myCMD.Parameters.Add(new OracleParameter("Pv_actividad_negocio", OracleDbType.NVarchar2, 200)).Value = sActNegocio;
                    myCMD.Parameters.Add(new OracleParameter("Pv_direccion_negocio", OracleDbType.NVarchar2, 200)).Value = sDirecNegocio;
                    myCMD.Parameters.Add(new OracleParameter("Pv_telefono_negocio", OracleDbType.NVarchar2, 200)).Value = sTelfNegocio;
                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    if (!r || sError.Trim().Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_INFORMACION_SOCIOS.P_GRABA_ACTIVOS_SOCIOS";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sPn_CodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = 1;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sPn_CodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pv_Cue_Codigo", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_Cue_Descripcion", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pn_Valor", OracleDbType.Decimal)).Value = "0";
                myCMD.Parameters.Add(new OracleParameter("Pv_Observacion", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_Primera_vez", OracleDbType.NVarchar2, 200)).Value = "E";

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                if (!r)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                for (int i = 0; i < dt.Tables["activosCredito"].Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_INFORMACION_SOCIOS.P_GRABA_ACTIVOS_SOCIOS";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sPn_CodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = 1;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sPn_CodigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cue_Codigo", OracleDbType.NVarchar2, 200)).Value = dt.Tables["activosCredito"].Rows[i]["Pv_Cue_Codigo"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cue_Descripcion", OracleDbType.NVarchar2, 200)).Value = dt.Tables["activosCredito"].Rows[i]["Pv_Cue_Descripcion"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Valor", OracleDbType.Decimal)).Value = dt.Tables["activosCredito"].Rows[i]["Pn_Valor"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Observacion", OracleDbType.NVarchar2, 200)).Value = dt.Tables["activosCredito"].Rows[i]["Pv_Observacion"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Primera_vez", OracleDbType.NVarchar2, 200)).Value = sPrimeraVezAS;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    if (!r)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }

                    sPrimeraVezAS = "N";
                }

                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_INFORMACION_SOCIOS.P_GRABA_PASIVOS_SOCIOS";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sPn_CodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = 1;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sPn_CodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pv_Cue_Codigo", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_Cue_Descripcion", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pn_Valor", OracleDbType.Decimal)).Value = "0";
                myCMD.Parameters.Add(new OracleParameter("Pv_Observacion", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_Primera_vez", OracleDbType.NVarchar2, 200)).Value = "E";

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                if (!r)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                for (int i = 0; i < dt.Tables["pasivosCredito"].Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_INFORMACION_SOCIOS.P_GRABA_PASIVOS_SOCIOS";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sPn_CodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = 1;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sPn_CodigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cue_Codigo", OracleDbType.NVarchar2, 200)).Value = dt.Tables["pasivosCredito"].Rows[i]["Pv_Cue_Codigo"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cue_Descripcion", OracleDbType.NVarchar2, 200)).Value = dt.Tables["pasivosCredito"].Rows[i]["Pv_Cue_Descripcion"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Valor", OracleDbType.Decimal)).Value = dt.Tables["pasivosCredito"].Rows[i]["Pn_Valor"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Observacion", OracleDbType.NVarchar2, 200)).Value = dt.Tables["pasivosCredito"].Rows[i]["Pv_Observacion"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Primera_vez", OracleDbType.NVarchar2, 200)).Value = sPrimeraVezPS;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    if (!r)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }

                    sPrimeraVezPS = "N";
                }


                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_INFORMACION_SOCIOS.P_GRABA_INGRESOS_SOCIOS";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sPn_CodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = 1;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sPn_CodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pv_Cue_Codigo", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_Cue_Descripcion", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pn_Valor", OracleDbType.Decimal)).Value = "0";
                myCMD.Parameters.Add(new OracleParameter("Pv_Observacion", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_Primera_vez", OracleDbType.NVarchar2, 200)).Value = "E";

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                if (!r)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                for (int i = 0; i < dt.Tables["ingresosCredito"].Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_INFORMACION_SOCIOS.P_GRABA_INGRESOS_SOCIOS";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sPn_CodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = 1;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sPn_CodigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cue_Codigo", OracleDbType.NVarchar2, 200)).Value = dt.Tables["ingresosCredito"].Rows[i]["Pv_Cue_Codigo"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cue_Descripcion", OracleDbType.NVarchar2, 200)).Value = dt.Tables["ingresosCredito"].Rows[i]["Pv_Cue_Descripcion"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Valor", OracleDbType.Decimal)).Value = dt.Tables["ingresosCredito"].Rows[i]["Pn_Valor"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Observacion", OracleDbType.NVarchar2, 200)).Value = dt.Tables["ingresosCredito"].Rows[i]["Pv_Observacion"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Primera_vez", OracleDbType.NVarchar2, 200)).Value = sPrimeraVezIS;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    if (!r)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }

                    sPrimeraVezIS = "N";
                }


                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_INFORMACION_SOCIOS.P_GRABA_EGRESOS_SOCIOS";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sPn_CodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = 1;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sPn_CodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("Pv_Cue_Codigo", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_Cue_Descripcion", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pn_Valor", OracleDbType.Decimal)).Value = "0";
                myCMD.Parameters.Add(new OracleParameter("Pv_Observacion", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_Primera_vez", OracleDbType.NVarchar2, 200)).Value = "E";
                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                if (!r)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }


                for (int i = 0; i < dt.Tables["egresosCredito"].Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_INFORMACION_SOCIOS.P_GRABA_EGRESOS_SOCIOS";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sPn_CodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = 1;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sPn_CodigoSocio;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cue_Codigo", OracleDbType.NVarchar2, 200)).Value = dt.Tables["egresosCredito"].Rows[i]["Pv_Cue_Codigo"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cue_Descripcion", OracleDbType.NVarchar2, 200)).Value = dt.Tables["egresosCredito"].Rows[i]["Pv_Cue_Descripcion"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Valor", OracleDbType.Decimal)).Value = dt.Tables["egresosCredito"].Rows[i]["Pn_Valor"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Observacion", OracleDbType.NVarchar2, 200)).Value = dt.Tables["egresosCredito"].Rows[i]["Pv_Observacion"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Primera_vez", OracleDbType.NVarchar2, 200)).Value = sPrimeraVezES;
                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    if (!r)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }

                    sPrimeraVezES = "N";
                }


                //---
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_ASIGNACION_CUENTAS.P_GUARDA_SOCIOS_CTA_TIPO_CANAL";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sPn_CodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("pv_canal", OracleDbType.NVarchar2)).Value = sCanal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sPn_CodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2, 200)).Value = sNombreMaquina;

                OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPv_CodigoError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                if (!r || sPv_CodigoError.Trim().Length != 0)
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

        //12/03/2015---
        /*********************************************************************************************************************************************************
        ************************************************CODIGO PARA GUARDAR LOS PARAMETROS DE CABECERA--Mantenimiento.aspx***************************************
        *********************************************************************************************************************************************************/
        public Boolean ParametrosCabGenerales(string sAccion, string sOpcion, string sCodGen, string sDesGen, string sCodUsuario, out string Mensaje, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_PARAMETROS_VARIABLES.MANT_PARAM_CABECERA", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter0 = myCMD.Parameters.Add("PV_ACCION", OracleDbType.NVarchar2, 200);
            paramter0.Direction = ParameterDirection.InputOutput;
            paramter0.Value = sAccion;


            myCMD.Parameters.Add(new OracleParameter("PV_OPCION", OracleDbType.NVarchar2, 200)).Value = sOpcion;
            myCMD.Parameters.Add(new OracleParameter("PN_COD_PAR_GEN", OracleDbType.Decimal)).Value = sCodGen;
            myCMD.Parameters.Add(new OracleParameter("PV_DESCRIPCION", OracleDbType.NVarchar2, 200)).Value = sDesGen;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodUsuario;

            OracleParameter paramter1 = myCMD.Parameters.Add("MENSAJE", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            Mensaje = Convert.ToString(paramter1.Value);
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
            }


            return r;

        }





        //--12/03/2015---
        /*********************************************************************************************************************************************************        
        ******************************************CODIGO PARA GUARDAR LOS PARAMETROS DE DETALLE--Mantenimiento.aspx***********************************************
        ***********************************************************************************************************************************************************/
        public Boolean ParametrosDetGenerales(string sAccion, string sOpcion, string sCodParGen, string sCodParDet, string sDesParDet, string sCodUsuario, out string Mensaje, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_PARAMETROS_VARIABLES.MANT_PARAM_DETALLE", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter0 = myCMD.Parameters.Add("PV_ACCION", OracleDbType.NVarchar2, 200);
            paramter0.Direction = ParameterDirection.InputOutput;
            paramter0.Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("PV_OPCION", OracleDbType.NVarchar2, 200)).Value = sOpcion;
            myCMD.Parameters.Add(new OracleParameter("PN_COD_PAR_GEN", OracleDbType.Decimal)).Value = sCodParGen;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_DET_PARAM", OracleDbType.Decimal)).Value = sCodParDet;
            myCMD.Parameters.Add(new OracleParameter("PV_DESCRIPCION", OracleDbType.NVarchar2, 200)).Value = sDesParDet;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodUsuario;

            OracleParameter paramter1 = myCMD.Parameters.Add("MENSAJE", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            Mensaje = Convert.ToString(paramter1.Value);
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
            }


            return r;

        }
        /*********************************************************************************************************************************************
         **********************************************************************************************************************************************/




        /*********************************************************************************************************************************************************        
        *******************************CARGAR PARAMETROS GENERALES---Mantenimiento.aspx---************************************************************************
        **********************************************************************************************************************************************************/
        public DataSet CargarParGenerales(string sDesGen, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PARAMETROS_VARIABLES.P_LISTA_PARAM_CAB_GENERALES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pv_descripcion", OracleDbType.NVarchar2, 200)).Value = sDesGen;

            myCMD.Parameters.Add("C_PARAM_GEN", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }
        /**********************************************************************************************************************************************************
         * ********************************************************************************************************************************************************/



        /**********************************************************************************************************************************************************
        **********************************CARGAR DETALLES DE LOS PARAMETROS GENERALES---Mantenimiento.aspx---******************************************************
        ***********************************************************************************************************************************************************/

        public DataSet CargarDetParGenerales(string sCodParGen, string sDesGen, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PARAMETROS_VARIABLES.P_LISTA_PARAM_DET_GENERALES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_COD_PAR_GEN", OracleDbType.Decimal)).Value = sCodParGen;
            myCMD.Parameters.Add(new OracleParameter("PV_DESCRIPCION", OracleDbType.NVarchar2, 200)).Value = sDesGen;

            myCMD.Parameters.Add("C_PARAM_DET", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }
        /**********************************************************************************************************************************************************
        * ********************************************************************************************************************************************************/




        /**************************************************************************************************************************************************
        ***************************CARGAR PARAMETROS GENERALES RANGOS---MantenimientoRangos.aspx---********************************************************
        ***************************************************************************************************************************************************/
        //27/04/2015
        public DataSet CargarParGeneralesRango(string sDesGen, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PARAMETROS_VARIABLES.P_LISTA_PARAM_CAB_GEN_RANGOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PV_DESCRIPCION", OracleDbType.NVarchar2, 200)).Value = sDesGen;

            myCMD.Parameters.Add("C_PARAM_GEN", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }
        /*************************************************************************************************************************************************
         **************************************************************************************************************************************************/






        /***************************************************************************************************************************************
        **********************************CARGAR DETALLES DE LOS PARAMETROS GENERALES RANGO---MantenimientoRango.aspx---*****************************
        ***************************************************************************************************************************************/
        //27/04/2015
        public DataSet CargarDetParGeneralesRango(string sCodParGen, string sDesGen, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PARAMETROS_VARIABLES.P_LISTA_PARAM_DET_GEN_RANGOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_COD_PAR_GEN", OracleDbType.Decimal)).Value = sCodParGen;
            myCMD.Parameters.Add(new OracleParameter("PV_DESCRIPCION", OracleDbType.NVarchar2, 200)).Value = sDesGen;

            myCMD.Parameters.Add("C_PARAM_DET", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }
        /********************************************************************************************************************************************/
        /********************************************************************************************************************************************/





        /********************************************************************************************************************************************
        ********************************CODIGO PARA GUARDAR LOS PARAMETROS DE CABECERA RANGO--MantenimientoRango.aspx********************************
        /********************************************************************************************************************************************/
        //27/04/2015
        public Boolean ParametrosCabGeneralesRango(string sAccion, string sOpcion, string sCodGen, string sDesGen, string sCodUsuario, out string Mensaje, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_PARAMETROS_VARIABLES.MANT_PARAM_CAB_RANGOS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter0 = myCMD.Parameters.Add("PV_ACCION", OracleDbType.NVarchar2, 200);
            paramter0.Direction = ParameterDirection.InputOutput;
            paramter0.Value = sAccion;


            myCMD.Parameters.Add(new OracleParameter("PV_OPCION", OracleDbType.NVarchar2, 200)).Value = sOpcion;
            myCMD.Parameters.Add(new OracleParameter("PN_COD_PAR_GEN", OracleDbType.Decimal)).Value = sCodGen;
            myCMD.Parameters.Add(new OracleParameter("PV_DESCRIPCION", OracleDbType.NVarchar2, 200)).Value = sDesGen;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodUsuario;

            OracleParameter paramter1 = myCMD.Parameters.Add("MENSAJE", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            Mensaje = Convert.ToString(paramter1.Value);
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
            }


            return r;

        }
        /********************************************************************************************************************************************/
        /********************************************************************************************************************************************/




        /********************************************************************************************************************************************
        **********************************CODIGO PARA GUARDAR LOS PARAMETROS DE DETALLE RANGO--MantenimientoRango.aspx*******************************
        /********************************************************************************************************************************************/
        //27/04/2015
        public Boolean ParametrosDetGeneralesRango(string sAccion, string sOpcion, string sCodParGen, string sCodParDet, string sDesParDet, string sLimInf, string sLimSup, string sDatoAdi, string sCodUsuario, out string Mensaje, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_PARAMETROS_VARIABLES.MANT_PARAM_DET_RANGOS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter0 = myCMD.Parameters.Add("PV_ACCION", OracleDbType.NVarchar2, 200);
            paramter0.Direction = ParameterDirection.InputOutput;
            paramter0.Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("PV_OPCION", OracleDbType.NVarchar2, 200)).Value = sOpcion;
            myCMD.Parameters.Add(new OracleParameter("PN_COD_PAR_GEN", OracleDbType.Decimal)).Value = sCodParGen;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_DET_PARAM", OracleDbType.Decimal)).Value = sCodParDet;
            myCMD.Parameters.Add(new OracleParameter("PV_DESCRIPCION", OracleDbType.NVarchar2, 200)).Value = sDesParDet;
            myCMD.Parameters.Add(new OracleParameter("PN_LIMITE_IFERIOR", OracleDbType.Decimal)).Value = sLimInf;
            myCMD.Parameters.Add(new OracleParameter("PN_LIMITE_SUPERIOR", OracleDbType.Decimal)).Value = sLimSup;
            myCMD.Parameters.Add(new OracleParameter("PV_DATO_ADICIONAL", OracleDbType.NVarchar2, 200)).Value = sDatoAdi;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodUsuario;

            OracleParameter paramter1 = myCMD.Parameters.Add("MENSAJE", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            Mensaje = Convert.ToString(paramter1.Value);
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
            }


            return r;

        }
        /********************************************************************************************************************************************/
        /********************************************************************************************************************************************/







        public DataSet devuelveOriEco(out string sError)
        {//ingresosocios.aspx
            OracleCommand myCMD = new OracleCommand("PK_CLIENTES.P_ORIGEN_INGRESOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_ORIGEN", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet r = DevolverDataSet(myCMD, out sError);
            return r;
        }


        public DataSet devuelveCauVin(out string sError)
        {//ingresosocios.aspx
            OracleCommand myCMD = new OracleCommand("PK_CLIENTES.P_CAUSAL_VINCULACION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_VINCULA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet r = DevolverDataSet(myCMD, out sError);
            return r;
        }

        //29/01/2016
        //Raiz GeneraClaveWeb.aspx
        public Boolean Genera_Clave(string sCodSocio, string sCedula, string sClave, out string sMensaje, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_ENCRIPTA_DESENCRIPTA_WEB", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cedula", OracleDbType.NVarchar2, 200)).Value = sCedula;
            myCMD.Parameters.Add(new OracleParameter("Pn_Encripta_Desencripta", OracleDbType.Decimal)).Value = 1;
            myCMD.Parameters.Add(new OracleParameter("Pv_Clave", OracleDbType.NVarchar2, 200)).Value = sClave;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoImagen", OracleDbType.Decimal)).Value = null;
            myCMD.Parameters.Add(new OracleParameter("Pv_Usuario_Web", OracleDbType.NVarchar2, 200)).Value = null;

            OracleParameter paramter = myCMD.Parameters.Add("Pn_resultado", OracleDbType.Decimal);
            paramter.Direction = ParameterDirection.Output;
            Boolean bb = GrabarActualizarEliminar(myCMD, out sError);
            sMensaje = paramter.Value.ToString();
            return bb;
        }

        ////  REIMPRESIÓN DE LIBRETAS ANTERIORES  ////

        public DataSet CargarHistLibreta(string sCodMoneda, string sCodProducto, string sNumCuenta, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_REIMP_LIBRETA.P_HISTORIAL_LIBRETAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_Numero_Cuenta", OracleDbType.Decimal)).Value = sNumCuenta;

            myCMD.Parameters.Add("c_arreglo_libretas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }




        public DataSet CargarMovimientosLibreta(string sCodMoneda, string sCodProducto, string sNumCuenta, string sNumLibreta, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_REIMP_LIBRETA.P_MOVIMIENTOS_LIBRETAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_Numero_Cuenta", OracleDbType.Decimal)).Value = sNumCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pv_numero_libreta", OracleDbType.NVarchar2, 200)).Value = sNumLibreta;

            myCMD.Parameters.Add("c_movimientos_libretas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        ////  CIERRE DE CAJA PROVISIONAL  ////

        public DataSet ImpCierreCajaProvisional(string sCodUsuario, string sCodEmp, string sCodMoned, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CIERRE_CAJA.P_IMP_CIERRE_CAJA_N_PROVI", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodMoned;

            myCMD.Parameters.Add("C_TOTALES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_INGRESOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_EGRESOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_ARQUEO_EFECTIVO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_ARQUEO_CHEQUES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter0 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter0.Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);

        }


        public DataSet CargarUsuarios(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PARAMETRIZACION.P_USUARIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("C_USUARIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            DataSet r = DevolverDataSet(myCMD, out sError);
            return r;
        }

        public DataSet ConsultaAutorizacionCredito(string sAccion, string sCodigoUsuarioSesion, string sCodEmp, string sCodUsu, string sMonCred, string sAccCred, string sCodUsuSis, string sMontoIncial, out string sMensaje, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PARAMETRIZACION.P_MANT_NIVEL_AUTORIZA_CRED", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            OracleParameter paramter0 = myCMD.Parameters.Add("PV_ACCION", OracleDbType.NVarchar2, 200);
            paramter0.Direction = ParameterDirection.InputOutput;
            paramter0.Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("PN_USER_SESION", OracleDbType.Decimal)).Value = sCodigoUsuarioSesion;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodUsu;
            myCMD.Parameters.Add(new OracleParameter("PN_MONTO_CREDITO", OracleDbType.Decimal)).Value = 0;
            myCMD.Parameters.Add(new OracleParameter("PV_ACCION_CREDITO", OracleDbType.NVarchar2, 200)).Value = sAccCred;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO_SIS", OracleDbType.Decimal)).Value = sCodUsuSis;
            myCMD.Parameters.Add(new OracleParameter("PN_MONTO_INCIAL", OracleDbType.Decimal)).Value = sMontoIncial;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            DataSet r = DevolverDataSet(myCMD, out sError);
            sMensaje = Convert.ToString(paramter1.Value);
            return r;
        }

        public Boolean GrabarManteCredito(string sAccion, string sCodigoUsuarioSesion, string sCodEmp, string sCodUsu, string sMonCred, string sAccCred, string sCodUsuSis, string sMontoIncial, out string sMensaje, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_PARAMETRIZACION.P_MANT_NIVEL_AUTORIZA_CRED", cn);
            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;
            OracleParameter paramter0 = myCMD.Parameters.Add("PV_ACCION", OracleDbType.NVarchar2, 200);
            paramter0.Direction = ParameterDirection.InputOutput;
            paramter0.Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("PN_USER_SESION", OracleDbType.Decimal)).Value = sCodigoUsuarioSesion;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodUsu;
            myCMD.Parameters.Add(new OracleParameter("PN_MONTO_CREDITO", OracleDbType.Decimal)).Value = sMonCred;
            myCMD.Parameters.Add(new OracleParameter("PV_ACCION_CREDITO", OracleDbType.NVarchar2, 200)).Value = sAccCred;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO_SIS", OracleDbType.Decimal)).Value = sCodUsuSis;
            myCMD.Parameters.Add(new OracleParameter("PN_MONTO_INCIAL", OracleDbType.Decimal)).Value = sMontoIncial;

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
            }
            return r;
        }

        public DataSet Liquidez(string sCodigoUsuario, string sCodEmpresa, string sCodSucursal, string sCodMoneda, string sFecha, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_liquidez_caja.p_liquidez_caja", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_apertura", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecha).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add("c_liquidez_caja", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public Boolean GrabarArreglo(string sCodEmpresa, string sCodigoUsuario, string sCodMoneda, string sCodProducto, string sNumCuen, string sNumMoviLinea, string sNumLibreta, string sCodMovi, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("pk_reimp_libreta.p_arreglo_libretas", cn);
            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = sCodProducto;
            myCMD.Parameters.Add(new OracleParameter("pn_cuen_numero_cuenta", OracleDbType.Decimal)).Value = sNumCuen;
            myCMD.Parameters.Add(new OracleParameter("pn_movi_num_linea", OracleDbType.Decimal)).Value = sNumMoviLinea;
            myCMD.Parameters.Add(new OracleParameter("pv_numero_libreta", OracleDbType.NVarchar2, 200)).Value = sNumLibreta;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento", OracleDbType.Decimal)).Value = sCodMovi;

            OracleParameter paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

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
            }
            return r;
        }

        public Boolean Guardar_Cambio_Sucursal(string sCodEmprsa, string sCodSocio, string sCodUsuario, string sCodSucOri, string sCodSucDes, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);

            myCMD = new OracleCommand();
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_ESTADO_ECONOMICO_SOCIO.P_CAMBIO_SUC_SOCIO";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmprsa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("PN_COD_SUC_ORIGEN", OracleDbType.Decimal)).Value = sCodSucOri;
            myCMD.Parameters.Add(new OracleParameter("PN_COD_SUC_DESTINO", OracleDbType.Decimal)).Value = sCodSucDes;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            if (!r || sError.Trim().Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans.Commit();
            }

            return r;
        }


        public Boolean Asignacion_Cuentas(string sCodSocio, string sCodigoEmpresa, string sCodigoUsuario, string sPvHost, string sCodAgencia, string sCanal, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);

            myCMD = new OracleCommand();
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_INFORMACION_SOCIOS.P_CREA_CUENTAS_AUTO";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_host", OracleDbType.NVarchar2, 200)).Value = sPvHost;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodAgencia;
            myCMD.Parameters.Add(new OracleParameter("pv_canal", OracleDbType.NVarchar2, 1)).Value = sCanal;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            if (!r || sError.Trim().Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans.Commit();
            }

            return r;
        }


        public Boolean GuardarEliminarTasas(string sAccion, string sCodigoUsuarioSesion, string sCodEmpresa, string sCodUsuario, out string sMensaje, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_PARAMETRIZACION.P_MANT_USU_TASAS_PF", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter0 = myCMD.Parameters.Add("PV_ACCION", OracleDbType.NVarchar2, 200);
            paramter0.Direction = ParameterDirection.InputOutput;
            paramter0.Value = sAccion;

            myCMD.Parameters.Add(new OracleParameter("PN_USER_SESION", OracleDbType.Decimal)).Value = sCodigoUsuarioSesion;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodUsuario;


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
            }
            return r;
        }

        public DataSet CargarUsuariosPermisos(string sAccion, string sCodigoUsuarioSesion, string sCodEmpresa, string sCodUsuario, out string sMensaje, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PARAMETRIZACION.P_MANT_USU_TASAS_PF", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter0 = myCMD.Parameters.Add("PV_ACCION", OracleDbType.NVarchar2, 200);
            paramter0.Direction = ParameterDirection.InputOutput;
            paramter0.Value = sAccion;

            myCMD.Parameters.Add(new OracleParameter("PN_USER_SESION", OracleDbType.Decimal)).Value = sCodigoUsuarioSesion;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodUsuario;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            sMensaje = Convert.ToString(paramter1.Value);

            return DevolverDataSet(myCMD, out sError);
        }

        //PK_PARAMETRIZACION.P_MANT_OFICIALES_CRED

        public Boolean GuardarEliminarOficiales(string sCodUsuarioSesion, string sAccion, string sCodEmpresa, string sCodUsuario, string sCodSucursal, out string sMensaje, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_PARAMETRIZACION.P_MANT_OFICIALES_CRED", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_COD_USER_SESION", OracleDbType.Decimal)).Value = sCodUsuarioSesion;

            OracleParameter paramter0 = myCMD.Parameters.Add("PV_ACCION", OracleDbType.NVarchar2, 200);
            paramter0.Direction = ParameterDirection.InputOutput;
            paramter0.Value = sAccion;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = sCodSucursal;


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
            }
            return r;
        }

        public DataSet CargarOficiales(string sCodUsuarioSesion, string sAccion, string sCodEmpresa, string sCodUsuario, string sCodSucursal, out string sMensaje, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PARAMETRIZACION.P_MANT_OFICIALES_CRED", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_COD_USER_SESION", OracleDbType.Decimal)).Value = sCodUsuarioSesion;

            OracleParameter paramter0 = myCMD.Parameters.Add("PV_ACCION", OracleDbType.NVarchar2, 200);
            paramter0.Direction = ParameterDirection.InputOutput;
            paramter0.Value = sAccion;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = sCodUsuario;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            sMensaje = Convert.ToString(paramter1.Value);

            return DevolverDataSet(myCMD, out sError);
        }


        //30/11/2015
        //*************INFORMACIOSOCIO.ASPX
        public DataSet CargarTipoVinculacion(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INFORMACION_SOCIOS.P_TIPOS_RELACION_COOP", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("C_TIPOS_VINCULACION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet p_FlujoInfoFin(string sCodigoEmpresa, string sCodSocio, out string sTotActivos, out string sTotPasivos,
                                       out string sTotPatriminio, out string sTotIngreso, out string sTotEgresos, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INFORMACION_SOCIOS.P_INFORMACION_FINAN_CAJA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodSocio;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pn_activos", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = myCMD.Parameters.Add("Pn_pasivos", OracleDbType.Decimal);
            paramter2.Direction = ParameterDirection.Output;
            OracleParameter paramter3 = myCMD.Parameters.Add("Pn_patrimonio", OracleDbType.Decimal);
            paramter3.Direction = ParameterDirection.Output;
            OracleParameter paramter4 = myCMD.Parameters.Add("Pn_ingresos", OracleDbType.Decimal);
            paramter4.Direction = ParameterDirection.Output;
            OracleParameter paramter5 = myCMD.Parameters.Add("Pn_egresos", OracleDbType.Decimal);
            paramter5.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_SOCIOS_ACTIVOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_SOCIOS_PASIVOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_SOCIOS_INGRESOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_SOCIOS_EGRESOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_INFO_FINAN_SOCIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter6 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter6.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);
            sError = paramter6.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter6.Value.ToString();

            sTotActivos = Convert.ToString(paramter1.Value);
            sTotPasivos = Convert.ToString(paramter2.Value);
            sTotPatriminio = Convert.ToString(paramter3.Value);
            sTotIngreso = Convert.ToString(paramter4.Value);
            sTotEgresos = Convert.ToString(paramter5.Value);
            return dt;


        }

        //busquedas ingreso socio

        public DataSet p_bsolingre(string sCodSocio, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_solicitud_socios.p_bsolingre", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("P_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("P_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("C_BSOLINGRE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        //08/11/2017  tabla de amortizacion temporal
        public DataSet p_TablaAmortiza(string sCodEmpr, string sCodUser, string sCodPeriodicidad,string sDiasPlazo, string sValIntTotal, string sDiasPrimerPago,
                                       string sTasaInt, string sFecInicial, string sFecFinalDPF,string sCapital, string sTieneRela, string sPorcImpRent, string sClasePoliza,
                                       out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CERTIFICADO_DEPOSITO_GEN.P_TABLA_PAGOS_INTERES_TEMP", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmpr;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodUser;
            myCMD.Parameters.Add(new OracleParameter("Pv_Codigo_Periodicidad", OracleDbType.NVarchar2, 200)).Value = sCodPeriodicidad;
            myCMD.Parameters.Add(new OracleParameter("Pn_DiasPlazo", OracleDbType.Decimal)).Value = sDiasPlazo;
            myCMD.Parameters.Add(new OracleParameter("Pn_valor_Interes_Total", OracleDbType.Decimal)).Value = sValIntTotal;
            myCMD.Parameters.Add(new OracleParameter("Pn_Dias_Primer_pago", OracleDbType.Decimal)).Value = sDiasPrimerPago;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tasa_Interes", OracleDbType.Decimal)).Value = sTasaInt;
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_FecFinalPlzfjo", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecFinalDPF).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pn_capital", OracleDbType.Decimal)).Value = sCapital;
            myCMD.Parameters.Add(new OracleParameter("Pv_Tiene_Retencion", OracleDbType.NVarchar2, 200)).Value = sTieneRela;
            myCMD.Parameters.Add(new OracleParameter("Pn_Porcentaje_Imp_Renta", OracleDbType.Decimal)).Value = sPorcImpRent;
            myCMD.Parameters.Add(new OracleParameter("pv_clase_poliza", OracleDbType.NVarchar2)).Value = sClasePoliza;

            myCMD.Parameters.Add("C_TABLA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter0 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 200);
            paramter0.Direction = ParameterDirection.Output;


            DataSet ds = DevolverDataSet(myCMD, out sError);

            sPvError = paramter0.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter0.Value.ToString();

            return ds;

        }

        public DataSet devuelvePaises(string sFiltro, out string sError)
        {//ingresosocios.aspx ~ Paisespopup.aspx
            OracleCommand myCMD = new OracleCommand("pk_solicitud_socios.p_paises", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pv_filtro", OracleDbType.NVarchar2, 200)).Value = sFiltro;
            myCMD.Parameters.Add("c_paises", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet r = DevolverDataSet(myCMD, out sError);
            return r;
        }

        ///Detalle de Efectivo 22/10/2021 Cierre de caja en cero
        public Boolean GrabarEnvioSupervisor(string sCodEmpresa, string sCodMoneda, string sCodUsuario, string sCodApertura,
                                             string sCodCierre, string sEstadoDetCierre, DataTable dtDinero, string sFecCierre, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            Boolean r = false;
            sPVError = "";
            sError = "";

            if (dtDinero != null)
                for (int i = 0; i < dtDinero.Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_CIERRE_CAJA.P_REGIS_DETALLE_EFECTIVO";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodMoneda;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_usuario", OracleDbType.Decimal)).Value = sCodUsuario;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Desglose", OracleDbType.Decimal)).Value = dtDinero.Rows[i]["codigo"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Cantidad", OracleDbType.Decimal)).Value = dtDinero.Rows[i]["cantidad"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Valor", OracleDbType.Decimal)).Value = dtDinero.Rows[i]["valor"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_apertura", OracleDbType.Decimal)).Value = sCodApertura;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Cierre", OracleDbType.Decimal)).Value = sCodCierre;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Estado_det_efectivo", OracleDbType.NVarchar2, 200)).Value = sEstadoDetCierre;
                    myCMD.Parameters.Add(new OracleParameter("Pd_Fecha_Cierre", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecCierre).ToString("dd/MM/yyyy HH:mm:ss")));
                    OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                    paramter1.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

                    if (!r || sPVError.Trim().Length != 0)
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

        //23-10-2021 (CierreCaja.aspx)
        public DataSet CargarDetalleEfectivoLiquidez(string sCodigoUsuario, string sCodigoApertura, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CIERRE_CAJA.P_RECUP_DET_EFEC_LIQ", cn);

            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_apertura", OracleDbType.Decimal)).Value = sCodigoApertura;

            myCMD.Parameters.Add("C_DETALLE_EFECTIVO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DETALLE_LIQUIDEZ", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        //24-10-2021 (LiquidezCaja.aspx)
        public Boolean IngresoActualizaLiquidez(string sCodEmpresa, string sCodMoneda, string sCodUsuario, DataTable dtLiquidez, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            Boolean r = false;
            sPVError = "";
            sError = "";

            if (dtLiquidez != null)
                for (int i = 0; i < dtLiquidez.Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_CIERRE_CAJA.P_REGISTRA_LIQUIDEZ_CAJA";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = dtLiquidez.Rows[i]["CODIGO_SUCURSAL"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = dtLiquidez.Rows[i]["CODIGO_USUARIO"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Apertura_efectivo", OracleDbType.Decimal)).Value = dtLiquidez.Rows[i]["APERTURA_EFECTIVO"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_saldo", OracleDbType.Decimal)).Value = Convert.ToDecimal(dtLiquidez.Rows[i]["SALDO"].ToString());
                    myCMD.Parameters.Add(new OracleParameter("Pn_rol", OracleDbType.NVarchar2, 200)).Value = dtLiquidez.Rows[i]["ROL"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_fecha_apertura", OracleDbType.NVarchar2, 20)).Value = dtLiquidez.Rows[i]["FECHA_APERTURA"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_cod_usu_genera", OracleDbType.Decimal)).Value = dtLiquidez.Rows[i]["CODIGO_USUARIO_GENERA"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_fecha_cierre", OracleDbType.NVarchar2, 20)).Value = dtLiquidez.Rows[i]["FECHA_CIERRE"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Estado_det_efectivo", OracleDbType.NVarchar2, 3)).Value = dtLiquidez.Rows[i]["ESTADO_CIERRE_DET_EFEC"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_valor", OracleDbType.Decimal)).Value = Convert.ToDecimal(dtLiquidez.Rows[i]["VALOR"].ToString());
                    myCMD.Parameters.Add(new OracleParameter("Pn_estado_liquidez", OracleDbType.NVarchar2, 2)).Value = dtLiquidez.Rows[i]["ESTADO_LIQUIDEZ"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_apertura", OracleDbType.Decimal)).Value = dtLiquidez.Rows[i]["CODIGO_APERTURA"].ToString();

                    OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                    paramter1.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

                    if (!r || sPVError.Trim().Length != 0)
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

        // Lista de la nueva direccion del socio
        public DataSet CargarDatosNUEVA_DIRECCION_COBRANZAS(string sCodigoSocio, string sAccion, out string sError, out string sPVError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INFORMACION_SOCIOS.P_ACTUALIZACION_DIRECCION", cn);
            //myCMD.CommandType = CommandType.StoredProcedure;
            //myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.NVarchar2)).Value = sCodigoSocio;
            //myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            //DataSet ds = DevolverDataSet(myCMD, out sError);
            //return ds;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.NVarchar2)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2)).Value = sAccion;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //26-10-2021 Liquidez de caja  generacion automatica de E/C, I/C (Fondeo Interno entre cajas) estado 'RECIBIDO/ENTREGADO'.
        public Boolean GrabarTransaccOTLiquidezCaja(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoSucursal,
                                                    string sCodigoAgencia, string sCuentaBancos, string sNumeroComprobante, string sValorCheque,
                                                    string sObservaciones, string sMaquina, string sCodigoUsuario1, DataTable dtLiquidez, string sCedulaPersonaRealizaTransa,
                                                    string sNombrePersonaRealizaTransa, string sNumeroTransaccion, out string sDevNumeTransaccion1,
                                                    out string sDevNumeTransaccion2, out string sPVError, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            Boolean r = false;
            sDevNumeTransaccion1 = "";
            sDevNumeTransaccion2 = "";
            sPVError = "";
            sError = "";
            string sCodOt_1, sCodOt_2, sCodConceptoOt1, sCodConceptoOt2;

            if (dtLiquidez != null)
                for (int i = 0; i < dtLiquidez.Rows.Count; i++)
                {
                    if (dtLiquidez.Rows[i]["ESTADO_LIQUIDEZ"].ToString() == "E")
                    {
                        sCodOt_1 = "1";
                        sCodConceptoOt1 = "16";
                        sCodOt_2 = "2";
                        sCodConceptoOt2 = "31";
                    }
                    else
                    {
                        sCodOt_1 = "2";
                        sCodConceptoOt1 = "31";
                        sCodOt_2 = "1";
                        sCodConceptoOt2 = "16";
                    }

                    myCMD.CommandText = "PK_CIERRE_CAJA.P_GENERA_TRANSA_FONDEO";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_ot_tran_1", OracleDbType.Decimal)).Value = Convert.ToDecimal(sCodOt_1);
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_ot_tran_2", OracleDbType.Decimal)).Value = Convert.ToDecimal(sCodOt_2);
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto_ot_1", OracleDbType.Decimal)).Value = Convert.ToDecimal(sCodConceptoOt1);
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto_ot_2", OracleDbType.Decimal)).Value = Convert.ToDecimal(sCodConceptoOt2);
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cuenta_Bancos", OracleDbType.NVarchar2)).Value = sCuentaBancos;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Comprobante", OracleDbType.NVarchar2)).Value = sNumeroComprobante;
                    myCMD.Parameters.Add(new OracleParameter("Pn_ValorEfectivo", OracleDbType.Decimal)).Value = Decimal.TryParse(dtLiquidez.Rows[i]["VALOR"].ToString(), out sDecimal) ? sDecimal : 0; //dtLiquidez
                    myCMD.Parameters.Add(new OracleParameter("Pn_ValorCheque", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorCheque, out sDecimal) ? sDecimal : 0;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2)).Value = sObservaciones;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Maquina", OracleDbType.NVarchar2)).Value = sMaquina;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario_1", OracleDbType.Decimal)).Value = dtLiquidez.Rows[i]["CODIGO_USUARIO_GENERA"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario_2", OracleDbType.Decimal)).Value = dtLiquidez.Rows[i]["CODIGO_USUARIO_GENERA"].ToString(); //dtLiquidez
                    myCMD.Parameters.Add(new OracleParameter("Pn_sucursal_destino", OracleDbType.Decimal)).Value = dtLiquidez.Rows[i]["CODIGO_SUCURSAL"].ToString(); //dtLiquidez

                    myCMD.Parameters.Add(new OracleParameter("Pv_ced_realiza_transa", OracleDbType.NVarchar2, 200)).Value = sCedulaPersonaRealizaTransa;
                    myCMD.Parameters.Add(new OracleParameter("Pv_nomb_realiza_transa", OracleDbType.NVarchar2, 200)).Value = sNombrePersonaRealizaTransa;

                    OracleParameter paramter1 = myCMD.Parameters.Add("Pn_numero_transa_1", OracleDbType.Decimal);
                    paramter1.Direction = ParameterDirection.Output;

                    OracleParameter paramter2 = myCMD.Parameters.Add("Pn_numero_transa_2", OracleDbType.Decimal);
                    paramter2.Direction = ParameterDirection.Output;

                    OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
                    paramter3.Direction = ParameterDirection.Output;


                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sDevNumeTransaccion1 = Convert.ToString(paramter1.Value);
                    sDevNumeTransaccion2 = Convert.ToString(paramter2.Value);
                    sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                    if (!r || sPVError.Trim().Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

            if (dtLiquidez != null)
                for (int i = 0; i < dtLiquidez.Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_CIERRE_CAJA.P_REGISTRA_LIQUIDEZ_CAJA";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = dtLiquidez.Rows[i]["CODIGO_SUCURSAL"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = dtLiquidez.Rows[i]["CODIGO_USUARIO"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Apertura_efectivo", OracleDbType.Decimal)).Value = dtLiquidez.Rows[i]["APERTURA_EFECTIVO"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_saldo", OracleDbType.Decimal)).Value = Convert.ToDecimal(dtLiquidez.Rows[i]["SALDO"].ToString());
                    myCMD.Parameters.Add(new OracleParameter("Pn_rol", OracleDbType.NVarchar2, 200)).Value = dtLiquidez.Rows[i]["ROL"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_fecha_apertura", OracleDbType.NVarchar2, 20)).Value = dtLiquidez.Rows[i]["FECHA_APERTURA"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_cod_usu_genera", OracleDbType.Decimal)).Value = dtLiquidez.Rows[i]["CODIGO_USUARIO_GENERA"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_fecha_cierre", OracleDbType.NVarchar2, 20)).Value = dtLiquidez.Rows[i]["FECHA_CIERRE"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Estado_det_efectivo", OracleDbType.NVarchar2, 3)).Value = dtLiquidez.Rows[i]["ESTADO_CIERRE_DET_EFEC"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_valor", OracleDbType.Decimal)).Value = Convert.ToDecimal(dtLiquidez.Rows[i]["VALOR"].ToString());
                    myCMD.Parameters.Add(new OracleParameter("Pn_estado_liquidez", OracleDbType.NVarchar2, 2)).Value = dtLiquidez.Rows[i]["ESTADO_LIQUIDEZ"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_apertura", OracleDbType.Decimal)).Value = dtLiquidez.Rows[i]["CODIGO_APERTURA"].ToString();

                    OracleParameter paramter3 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                    paramter3.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                    if (!r || sPVError.Trim().Length != 0)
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

        //02-11-2021 (AperturaCaja.aspx)
        public DataSet CargarDetalleEfectivoAperturaLiquidez(string sCodigoUsuario, string sCodigoSucursal, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_APERTURA_CAJA_TN.P_RECUP_DET_EFEC_LIQ", cn);

            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;

            myCMD.Parameters.Add("C_DETALLE_EFECTIVO_APERTURA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DETALLE_LIQUIDEZ", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        ///Detalle de Efectivo 02/11/2021 Apertura de caja en cero
        public Boolean GrabarEnvioSupervisorApertura(string sCodEmpresa, string sCodMoneda, string sCodUsuario, string sCodSucursal, string sCodApertura,
                                                string sCodCierre, string sEstadoDetCierre, string sFecApertura, DataTable dtDinero, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            Boolean r = false;
            sPVError = "";
            sError = "";

            if (dtDinero != null)
                for (int i = 0; i < dtDinero.Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_APERTURA_CAJA_TN.P_REGIS_DETALLE_EFECTIVO";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodMoneda;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_usuario", OracleDbType.Decimal)).Value = sCodUsuario;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = sCodSucursal;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Desglose", OracleDbType.Decimal)).Value = dtDinero.Rows[i]["codigo"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Cantidad", OracleDbType.Decimal)).Value = dtDinero.Rows[i]["cantidad"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Valor", OracleDbType.Decimal)).Value = dtDinero.Rows[i]["valor"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_apertura", OracleDbType.Decimal)).Value = sCodApertura;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Cierre", OracleDbType.Decimal)).Value = sCodCierre;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Estado_det_efectivo", OracleDbType.NVarchar2, 200)).Value = sEstadoDetCierre;
                    myCMD.Parameters.Add(new OracleParameter("Pd_Fecha_Apertura", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecApertura).ToString("dd/MM/yyyy HH:mm:ss")));

                    OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                    paramter1.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

                    if (!r || sPVError.Trim().Length != 0)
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

        ///Detalle de Efectivo 22/10/2021 Cierre de caja en cero
        public Boolean GrabarEnvioSupervisor(string sCodEmpresa, string sCodMoneda, string sCodUsuario, string sCodApertura,
                                             string sCodCierre, string sEstadoDetCierre, DataTable dtDinero, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            Boolean r = false;
            sPVError = "";
            sError = "";

            if (dtDinero != null)
                for (int i = 0; i < dtDinero.Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_CIERRE_CAJA.P_REGIS_DETALLE_EFECTIVO";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodMoneda;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_usuario", OracleDbType.Decimal)).Value = sCodUsuario;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Desglose", OracleDbType.Decimal)).Value = dtDinero.Rows[i]["codigo"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Cantidad", OracleDbType.Decimal)).Value = dtDinero.Rows[i]["cantidad"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Valor", OracleDbType.Decimal)).Value = dtDinero.Rows[i]["valor"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_apertura", OracleDbType.Decimal)).Value = sCodApertura;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Cierre", OracleDbType.Decimal)).Value = sCodCierre;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Estado_det_efectivo", OracleDbType.NVarchar2, 200)).Value = sEstadoDetCierre;

                    OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                    paramter1.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

                    if (!r || sPVError.Trim().Length != 0)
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

        //26-10-2021 Liquidez de caja  generacion automatica de E/C, I/C (Fondeo Interno entre cajas) estado 'RECIBIDO/ENTREGADO'.
        public Boolean GrabarTransaccOTFaltanteSobrante(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoSucursal,
                                                        string sCodigoAgencia, string sCuentaBancos, string sNumeroComprobante, string sValorCheque,
                                                        string sObservaciones, string sMaquina, string sCodigoUsuario1, DataTable dtLiquidez, string sCedulaPersonaRealizaTransa,
                                                        string sNombrePersonaRealizaTransa, string sNumeroTransaccion, out string sDevNumeTransaccion1,
                                                        out string sDevNumeTransaccion2, out string sPVError, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            Boolean r = false;
            sDevNumeTransaccion1 = "";
            sDevNumeTransaccion2 = "";
            sPVError = "";
            sError = "";
            string sCodOt_1, sCodOt_2, sCodConceptoOt1, sCodConceptoOt2;

            if (dtLiquidez != null)
                for (int i = 0; i < dtLiquidez.Rows.Count; i++)
                {
                    if (dtLiquidez.Rows[i]["ESTADO_LIQUIDEZ"].ToString() == "E")
                    {
                        sCodOt_1 = "1";
                        sCodConceptoOt1 = "16";
                        sCodOt_2 = "2";
                        sCodConceptoOt2 = "31";
                    }
                    else
                    {
                        sCodOt_1 = "2";
                        sCodConceptoOt1 = "31";
                        sCodOt_2 = "1";
                        sCodConceptoOt2 = "16";
                    }

                    myCMD.CommandText = "PK_CIERRE_CAJA.P_GENERA_TRANSA_FONDEO";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_ot_tran_1", OracleDbType.Decimal)).Value = Convert.ToDecimal(sCodOt_1);
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_ot_tran_2", OracleDbType.Decimal)).Value = Convert.ToDecimal(sCodOt_2);
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto_ot_1", OracleDbType.Decimal)).Value = Convert.ToDecimal(sCodConceptoOt1);
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto_ot_2", OracleDbType.Decimal)).Value = Convert.ToDecimal(sCodConceptoOt2);
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cuenta_Bancos", OracleDbType.NVarchar2)).Value = sCuentaBancos;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Comprobante", OracleDbType.NVarchar2)).Value = sNumeroComprobante;
                    myCMD.Parameters.Add(new OracleParameter("Pn_ValorEfectivo", OracleDbType.Decimal)).Value = Decimal.TryParse(dtLiquidez.Rows[i]["VALOR"].ToString(), out sDecimal) ? sDecimal : 0; //dtLiquidez
                    myCMD.Parameters.Add(new OracleParameter("Pn_ValorCheque", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorCheque, out sDecimal) ? sDecimal : 0;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2)).Value = sObservaciones;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Maquina", OracleDbType.NVarchar2)).Value = sMaquina;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario_1", OracleDbType.Decimal)).Value = dtLiquidez.Rows[i]["CODIGO_USUARIO_GENERA"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario_2", OracleDbType.Decimal)).Value = dtLiquidez.Rows[i]["CODIGO_USUARIO_GENERA"].ToString(); //dtLiquidez
                    myCMD.Parameters.Add(new OracleParameter("Pn_sucursal_destino", OracleDbType.Decimal)).Value = dtLiquidez.Rows[i]["CODIGO_SUCURSAL"].ToString(); //dtLiquidez

                    myCMD.Parameters.Add(new OracleParameter("Pv_ced_realiza_transa", OracleDbType.NVarchar2, 200)).Value = sCedulaPersonaRealizaTransa;
                    myCMD.Parameters.Add(new OracleParameter("Pv_nomb_realiza_transa", OracleDbType.NVarchar2, 200)).Value = sNombrePersonaRealizaTransa;

                    OracleParameter paramter1 = myCMD.Parameters.Add("Pn_numero_transa_1", OracleDbType.Decimal);
                    paramter1.Direction = ParameterDirection.Output;

                    OracleParameter paramter2 = myCMD.Parameters.Add("Pn_numero_transa_2", OracleDbType.Decimal);
                    paramter2.Direction = ParameterDirection.Output;

                    OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
                    paramter3.Direction = ParameterDirection.Output;


                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sDevNumeTransaccion1 = Convert.ToString(paramter1.Value);
                    sDevNumeTransaccion2 = Convert.ToString(paramter2.Value);
                    sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                    if (!r || sPVError.Trim().Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }
                }

            if (dtLiquidez != null)
                for (int i = 0; i < dtLiquidez.Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_CIERRE_CAJA.P_REGISTRA_LIQUIDEZ_CAJA";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = dtLiquidez.Rows[i]["CODIGO_SUCURSAL"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = dtLiquidez.Rows[i]["CODIGO_USUARIO"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Apertura_efectivo", OracleDbType.Decimal)).Value = dtLiquidez.Rows[i]["APERTURA_EFECTIVO"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_saldo", OracleDbType.Decimal)).Value = Convert.ToDecimal(dtLiquidez.Rows[i]["SALDO"].ToString());
                    myCMD.Parameters.Add(new OracleParameter("Pn_rol", OracleDbType.NVarchar2, 200)).Value = dtLiquidez.Rows[i]["ROL"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_fecha_apertura", OracleDbType.NVarchar2, 20)).Value = dtLiquidez.Rows[i]["FECHA_APERTURA"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_cod_usu_genera", OracleDbType.Decimal)).Value = dtLiquidez.Rows[i]["CODIGO_USUARIO_GENERA"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_fecha_cierre", OracleDbType.NVarchar2, 20)).Value = dtLiquidez.Rows[i]["FECHA_CIERRE"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_Estado_det_efectivo", OracleDbType.NVarchar2, 3)).Value = dtLiquidez.Rows[i]["ESTADO_CIERRE_DET_EFEC"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_valor", OracleDbType.Decimal)).Value = Convert.ToDecimal(dtLiquidez.Rows[i]["VALOR"].ToString());
                    myCMD.Parameters.Add(new OracleParameter("Pn_estado_liquidez", OracleDbType.NVarchar2, 2)).Value = dtLiquidez.Rows[i]["ESTADO_LIQUIDEZ"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_apertura", OracleDbType.Decimal)).Value = dtLiquidez.Rows[i]["CODIGO_APERTURA"].ToString();

                    OracleParameter paramter3 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                    paramter3.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                    sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                    if (!r || sPVError.Trim().Length != 0)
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

        //--08/06/2022
        //---informacionSocio.aspx
        public DataSet listaTipoCanal(out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ASIGNACION_CUENTAS.P_LISTA_TIPO_CANAL", cn);

            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_CANAL", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter0 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 200);
            paramter0.Direction = ParameterDirection.Output;


            DataSet ds = DevolverDataSet(myCMD, out sError);

            sPvError = paramter0.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter0.Value.ToString();

            return ds;
        }

        public DataSet devuelvePagosCuotasCabAnticipoCapital(string sCodEmp, string sNumCred, string sNumPag, out string sError)
        {//pagoscredito.aspx
            OracleCommand myCMD = new OracleCommand("PK_RENEGOCIACION_CREDITO.P_COUTAS_ANTICIPO_CAPITAL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumCred;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_pago", OracleDbType.Decimal)).Value = sNumPag;

            myCMD.Parameters.Add("C_CUOTAS_PAGADAS_CABECERA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet devuelvePagosCuotasDetAnticipoCapital(string sCodEmp, string sNumCred, string sNumPag, out string sError)
        {//pagoscredito.aspx
            OracleCommand myCMD = new OracleCommand("PK_RENEGOCIACION_CREDITO.P_TABLAS_ANTICIPO_CAPITAL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Credito", OracleDbType.Decimal)).Value = sNumCred;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_pago", OracleDbType.Decimal)).Value = sNumPag;

            myCMD.Parameters.Add("C_TABLA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        public Boolean insertImpServContratado(string strcodigoservicio, string strcodigosocio, string strcodigoempresa, string strcodigusuarioimpreso, string strcodigosucursal,
                                               string strcodusuarioresponsable, string strrolresponsable, out string sPVError, out string sError)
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


                // Comando INSERT
                insertCMD.CommandText = @"
                insert into coopcrea.socios_servicios_contratados_impreso(SECUENCIAL, CODIGO_SERVICIO, CODIGO_SOCIO, CODIGO_EMPRESA, cod_usuario_impresion, cod_sucursal_impresion, fecha_impresion, COD_USUARIO_RESPONSABLE, ROL_RESPONSABLE)
                values((select nvl(count(*),0)+1 from coopcrea.socios_servicios_contratados_impreso), :codservicio, :codsocio, :codempresa, :codusrimpreso, :codsucimpresion, sysdate, :codusrresponsable, :rolresponsable) ";
                insertCMD.CommandType = CommandType.Text;
                insertCMD.Parameters.Add(new OracleParameter("codservicio", OracleDbType.Decimal)).Value = decimal.Parse(strcodigoservicio.ToString());
                insertCMD.Parameters.Add(new OracleParameter("codsocio", OracleDbType.Decimal)).Value = decimal.Parse(strcodigosocio.ToString());
                insertCMD.Parameters.Add(new OracleParameter("codempresa", OracleDbType.Decimal)).Value = decimal.Parse(strcodigoempresa.ToString());
                insertCMD.Parameters.Add(new OracleParameter("codusrimpreso", OracleDbType.Varchar2, 50)).Value = strcodigusuarioimpreso;
                insertCMD.Parameters.Add(new OracleParameter("codsucimpresion", OracleDbType.Decimal)).Value = decimal.Parse(strcodigosucursal.ToString());
                insertCMD.Parameters.Add(new OracleParameter("codusrresponsable", OracleDbType.Varchar2, 50)).Value = strcodusuarioresponsable;
                insertCMD.Parameters.Add(new OracleParameter("rolresponsable", OracleDbType.Varchar2, 50)).Value = strrolresponsable;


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