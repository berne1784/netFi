using CapaDatosObjetos;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaRepositoryDB
{
    public class NewInformation : NewConnect
    {
        static string sFormatoFecha = "dd/MM/yyyy";

        public NewInformation(objGeneral obj)
            : base(obj)
        { } 


        //19/01/2016
        //Consultas/EstadoEconomico.aspx
        public DataSet devuelveEstadoEconomicoSocio(string sCodEmp, string sCodSocio, out string sCodSucPer, out string sNomSucPer, out string sCodAgenPer, out string sNomAgenPer, out string sNumID, out string sCambioSucursal, out string sMensajeCambio, out string sNombreSocio, out string sMensajeria, out string sError)
        {//estadoEconomico.aspx
            OracleCommand myCMD = new OracleCommand("pk_pagina_web.p_estado_economico", cn);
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

        //19/01/2016
        //Consultas/EstadoCuenta.aspx
        public DataSet CargarDatosSocios(string sCodigoEmpresa, string sCodigoMoneda, string sTipoCliente, string sCodigoProducto,
                            string sNumCuenta, string sCodUsuario, string sCodNomMaquina, out string sMensajeria, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ESTADO_CUENTA.P_Datos_Cabecera", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_tipo_Cli", OracleDbType.Decimal)).Value = sTipoCliente;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_numero_Cuenta", OracleDbType.Decimal)).Value = sNumCuenta;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_maquina", OracleDbType.NVarchar2, 200)).Value = sCodNomMaquina;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Mensajeria", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("cuentasSocios_cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sMensajeria = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //19/01/2016
        //Consultas/EstadoCuenta.aspx
        public DataSet CargarMoneda(string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.p_moneda", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("c_moneda", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }


        //19/01/2016
        //Consultas/EstadoCuenta.aspx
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

        //19/01/2016
        //Consultas/EstadoCuenta.aspx
        public DataSet MensajesSocio(string sCodigoEmpresa, string sCodSocio, out string sMensajes, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("P_MENSAJES_SOCIOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodSocio;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Mensajeria", OracleDbType.NVarchar2, 2000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sMensajes = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //19/01/2016
        //Consultas/EstadoCuenta.aspx
        public DataSet CargarDatosMovimientosSocios(string sCodigoEmpresa, string sCodigoMoneda, string sTipoCliente, string sCodigoProducto,
                            string sNumCuenta, string sFechaInicio, string sFechaFinal, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_Movimientos_Cuenta", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_tipo_Cli", OracleDbType.Decimal)).Value = sTipoCliente;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_numero_Cuenta", OracleDbType.Decimal)).Value = sNumCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pd_FechaInicio", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicio).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_FechaFin", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add("C_Saldos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_Momvimientos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }


        //20/01/2016
        //Consultas/EstadoCuenta.aspx
        public DataSet CargarDatosCheques(string sCodigoEmpresa, string sCodigoMoneda, string sTipoCliente, string sCodigoProducto,
                            string sNumCuenta, string sEstado, out string sTotal, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ESTADO_CUENTA.P_Datos_Cheques", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Tipo_cli", OracleDbType.Decimal)).Value = sTipoCliente;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_numero_Cuenta", OracleDbType.Decimal)).Value = sNumCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pv_Estado", OracleDbType.NVarchar2)).Value = sEstado;
            OracleParameter paramter1 = myCMD.Parameters.Add("Pn_valorTotalCheq", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_Detalle_Cheques", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            sTotal = Convert.ToString(paramter1.Value);
            return dt;
        }

        //20/01/2016
        //Consultas/EstadoCuenta.aspx
        public DataSet CargarDatosBloqueos(string sNumCuenta, string sCodigoProducto, string sCodigoEmpresa, string sCodigoMoneda,
                    string sTipoCliente, string sFecha, out string sTotal, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ESTADO_CUENTA.P_Bloqueo_Cuentas", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_Numero_Cuenta", OracleDbType.Decimal)).Value = sNumCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Tipo_cli", OracleDbType.Decimal)).Value = sTipoCliente;
            myCMD.Parameters.Add(new OracleParameter("Pd_FechaFin", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecha).ToString("dd/MM/yyyy")));
            OracleParameter paramter1 = myCMD.Parameters.Add("Pn_valorTotalBloqueo", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_Bloqueo_Cuentas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            sTotal = Convert.ToString(paramter1.Value);
            return dt;
        }

        //20/01/2016
        //Consultas/EstadoCuenta.aspx
        public DataSet CargarDatosSql(string sQsl, out string sError)
        {
            OracleCommand myCMD = new OracleCommand(sQsl, cn);
            myCMD.CommandType = CommandType.Text;
            return DevolverDatasetFunciones(myCMD, out sError);
        }

        //20/01/2016
        //Consultas/EstadoCuenta.aspx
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

        //20/01/2016
        //Consultas/PagosCredito.aspx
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

        //21/01/2016
        //Consultas/PagosCredito.aspx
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

            DataSet ds = DevolverDataSet(myCMD, out sError);

            pCuotaPend = Convert.ToString(paramter1.Value);
            pCuotaPendTotal = Convert.ToString(paramter2.Value);
            pFecCuotaPend = Convert.ToString(paramter3.Value);
            pCapitalPend = Convert.ToString(paramter4.Value);
            pTotalPend = Convert.ToString(paramter5.Value);

            return ds;
        }

        //21/01/2016
        //Consultas/PagosCredito.aspx
        public DataSet CargarP_TIPO_PAGOS_CRED(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_credito.P_TIPO_PAGOS_CRED", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("C_TIPO_PAGOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        //21/01/2016
        //Consultas/PagosCredito.aspx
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

        public DataSet Acceso1(string sNumId, string sClave, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.LOGINWEB", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Lv_Numero_Id", OracleDbType.NVarchar2, 200)).Value = sNumId;
            myCMD.Parameters.Add(new OracleParameter("Lv_Clave", OracleDbType.NVarchar2, 200)).Value = sClave;
            myCMD.Parameters.Add("Respuesta_cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }


        public DataSet CargaP_OFICIAL_CUENTA(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INFORMACION_SOCIOS.P_OFICIAL_CUENTA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("C_OFICIAL_CUENTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargaP_TIPOS_IDENTIFICA(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INFORMACION_SOCIOS.P_TIPOS_IDENTIFICA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("C_TIPOS_IDENTIFICA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarDatosP_TIPO_PERSONA(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INFORMACION_SOCIOS.P_TIPO_PERSONA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("C_TIPOPERSONA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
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

        public DataSet CargarDatosP_TIPO_TIEMPO(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INFORMACION_SOCIOS.P_TIPO_TIEMPO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("C_TIPO_TIEMPO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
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

        public DataSet CargarDatosP_SECTOR(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INFORMACION_SOCIOS.P_SECTOR", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("C_SECTOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            DataSet ds = DevolverDataSet(myCMD, out sError);
            return ds;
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

        public DataSet CargaP_CATEGORIA_OCUPA(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INFORMACION_SOCIOS.P_CATEGORIA_OCUPA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("C_CATEGORIA_OCUPA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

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

        //30/11/2015
        //*************INFORMACIOSOCIO.ASPX
        public DataSet CargarTipoVinculacion(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INFORMACION_SOCIOS.P_TIPOS_RELACION_COOP", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("C_TIPOS_VINCULACION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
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

        public Boolean ValidaRUC_ID(string sNumID, out string sPVError, out string sError)
        {//ingresosocios.aspx
            OracleCommand myCMD = new OracleCommand("PK_VALIDACIONES.P_VALIDA_IDENTIFICACION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pv_numero_identificacion", OracleDbType.NVarchar2, 200)).Value = sNumID;
            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminar(myCMD, out sError);
            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            return r;
        }

        public Boolean GrabarDatosSocios(string sPn_CodigoSocio, string sPn_CodigoEmpresa, string sPn_CodigoEstadoCivil, string sPn_McliSexo,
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

                                        string sPN_CODIGO_USUARIO_OFICIAL_PJ, string sPn_SueldoPromMensual_PJ, string sOriIngEco_PJ, string sCauVin_PJ, string sFechaCauVin_PJ, string sExpPoliticamente, out string sError
                                        )//string sProRelaComer, string sBenefMuerte, string sOriIngEco, string sCauVin, string sFechaCauVin, string sPn_TieneSeguro
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            Boolean r = false;
            int iresult;
            sPv_CodigoError = "";
            sError = "";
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
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoProfesion", OracleDbType.Decimal)).Value = sPn_CodigoProfesion;
                myCMD.Parameters.Add(new OracleParameter("Pn_McliLugNaci", OracleDbType.NVarchar2, 200)).Value = sPn_McliLugNaci;
                myCMD.Parameters.Add(new OracleParameter("Pn_McliFecNaci", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sPn_McliFecNaci).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoInstruccion", OracleDbType.Decimal)).Value = sPn_CodigoInstruccion;
                myCMD.Parameters.Add(new OracleParameter("Pn_McliCargasFami", OracleDbType.Decimal)).Value = Int32.TryParse(sPn_McliCargasFami, out iresult) ? sPn_McliCargasFami : "0";
                myCMD.Parameters.Add(new OracleParameter("Pn_McliNucleoFamiliar", OracleDbType.Decimal)).Value = Int32.TryParse(sPn_McliNucleoFamiliar, out iresult) ? sPn_McliNucleoFamiliar : "0";
                myCMD.Parameters.Add(new OracleParameter("Pn_ObservacionProfesion", OracleDbType.NVarchar2, 200)).Value = sPn_ObservacionProfesion;
                //myCMD.Parameters.Add(new OracleParameter("Pn_Apoderado", OracleDbType.NVarchar2, 200)).Value = sPn_Apoderado;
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
                myCMD.Parameters.Add(new OracleParameter("EXPO_POLITICA", OracleDbType.NVarchar2, 200)).Value = sExpPoliticamente;//DATO AGREGADO para cuando el socio esta expuestamente Politicamente SI="S" ó NO="N" (Personas Naturales)

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                sPv_CodigoError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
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

                OracleParameter paramter2 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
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
                myCMD.Parameters.Add(new OracleParameter("Pv_Mcli_Barrio", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_MCLI_LAT", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_MCLI_LONG", OracleDbType.NVarchar2, 200)).Value = ".";
                myCMD.Parameters.Add(new OracleParameter("Pv_MARGINAL", OracleDbType.NVarchar2, 200)).Value = ".";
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
                    myCMD.Parameters.Add(new OracleParameter("Pv_Mcli_Barrio", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["direccionsocio"].Rows[i]["mcli_barrio"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_MCLI_LAT", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["direccionsocio"].Rows[i]["mcli_lat"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_MCLI_LONG", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["direccionsocio"].Rows[i]["mcli_long"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_MARGINAL", OracleDbType.NVarchar2, 200)).Value = dtInfo.Tables["direccionsocio"].Rows[i]["marginal"].ToString();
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
                        myCMD.Parameters.Add(new OracleParameter("Pv_Est_Civil_socio", OracleDbType.Decimal)).Value = sPn_CodigoEstadoCivil;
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


                myTrans.Commit();
            }
            else
            {
                myTrans.Rollback();
            }
            cn.Close();
            return r;
        }


        public Boolean Asignacion_Cuentas(string sCodSocio, string sCodigoEmpresa, string sCodigoUsuario, string sPvHost, out string sError)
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

        //***25/03/2019
        //***Consultas/EstadoEconomico.aspx
        public DataSet ListaCuotasCredito(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoSocio, string sNumeroCredito,
                                          out string sCuotaPendiente, out string sCuotaTotalPendiente, out string sFechaCuotaPendiente,
                                          out string sCapitalPendiente, out string sTotalPendiente, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_CUOTAS_CREDITO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_COdigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_credito", OracleDbType.Decimal)).Value = sNumeroCredito;

            OracleParameter paramterCuotaPendiente = myCMD.Parameters.Add("Pv_Cuota_Pendiente", OracleDbType.NVarchar2, 200);
            paramterCuotaPendiente.Direction = ParameterDirection.Output;

            OracleParameter paramterCuotasTotalPendiente = myCMD.Parameters.Add("Pv_Cuotas_Total_Pendientes", OracleDbType.NVarchar2, 200);
            paramterCuotasTotalPendiente.Direction = ParameterDirection.Output;

            OracleParameter paramterFechaCuotaPendiente = myCMD.Parameters.Add("Pv_Fecha_Cuota_Pendiente", OracleDbType.NVarchar2, 200);
            paramterFechaCuotaPendiente.Direction = ParameterDirection.Output;

            OracleParameter paramterCapitalPendiente = myCMD.Parameters.Add("Pn_Capital_Pendiente", OracleDbType.Decimal);
            paramterCapitalPendiente.Direction = ParameterDirection.Output;

            OracleParameter paramterTotalPendiente = myCMD.Parameters.Add("Pn_total_pendiente", OracleDbType.Decimal);
            paramterTotalPendiente.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CUOTAS_TABLA_ORIGINAL", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CUOTAS_TABLA_VARIABLE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CUOTAS_PAGADAS_CABECERA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_TOTAL_CUOTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            sCuotaPendiente = paramterCuotaPendiente.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCuotaPendiente.Value.ToString();
            sCuotaTotalPendiente = paramterCuotasTotalPendiente.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCuotasTotalPendiente.Value.ToString();
            sFechaCuotaPendiente = paramterFechaCuotaPendiente.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterFechaCuotaPendiente.Value.ToString();
            sCapitalPendiente = paramterCapitalPendiente.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCapitalPendiente.Value.ToString();
            sTotalPendiente = paramterTotalPendiente.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterTotalPendiente.Value.ToString();

            return ds;
        }
    }
}
