using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Oracle.DataAccess.Client;
using CapaDatosObjetos;
using Oracle.DataAccess.Types;

namespace CapaDeDatos
{
    public class clsEstadoCuenta : clsConectar
    {
        public clsEstadoCuenta(objGeneral obj)
            : base(obj)
        { }

        public DataSet CargarDatosMovimientosSocios(string sCodigoEmpresa, string sCodigoMoneda, string sTipoCliente, string sCodigoProducto, 
                            string sNumCuenta, string sFechaInicio,string sFechaFinal,out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ESTADO_CUENTA.P_Movimientos_Cuenta", cn);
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

        public DataSet CargarDatosSocios(string sCodigoEmpresa, string sCodigoMoneda, string sTipoCliente, string sCodigoProducto,
                            string sNumCuenta, string sCodUsuario, string sCodNomMaquina, out string sMensajeria,out string sError)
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

        public DataSet CargarDatosBloqueos(string sNumCuenta, string sCodigoProducto, string sCodigoEmpresa, string sCodigoMoneda,
                    string sTipoCliente, string sFecha,out string sTotal, out string sError)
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

    }
}
