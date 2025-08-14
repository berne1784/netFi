using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
using CapaDatosObjetos;
using CapaDeDatos;

namespace CapaDatosGeneradorReportes
{
    public class clsInformacion : clsConectar
    {
        objGeneral objp;
        public clsInformacion(objGeneral Obj)
            : base(Obj)
        {
            objp = Obj;
        }

        public DataSet CargarP_Certificados_Socios(string sCodigoEmpresa, string sFiltro, string sFiltroCed, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CERTIFICADO_DEPOSITO_GEN.P_OBTIENE_SOCIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pv_Filtro", OracleDbType.NVarchar2)).Value = sFiltro;
            myCMD.Parameters.Add(new OracleParameter("pv_filtro_cedula", OracleDbType.NVarchar2)).Value = sFiltroCed;
            myCMD.Parameters.Add("c_obtiene_socio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarP_Cuentas_Socios(string sCodigoProducto, string sCodigoMoneda, string sTipoCliente,
                                                string sCodigoEmpresa, string sFiltro, string sFiltroCed, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ESTADO_CUENTA.P_CUENTAS_SOCIOS", cn);//PK_TRANSACCIONES.P_CUENTAS_SOCIOS
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_cliente", OracleDbType.Decimal)).Value = sTipoCliente;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pv_filtro", OracleDbType.NVarchar2, 200)).Value = sFiltro;
            myCMD.Parameters.Add(new OracleParameter("pv_filtro_cedula", OracleDbType.NVarchar2, 200)).Value = sFiltroCed;
            myCMD.Parameters.Add("c_socios_clientes_cuentas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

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


        public DataSet CargarMoneda(string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.p_moneda", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("c_moneda", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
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

        public DataSet CargarDatosSocios(string sCodigoEmpresa, string sCodigoMoneda, string sTipoCliente, string sCodigoProducto,
                           string sNumCuenta, string sCodUsuario, string sCodNomMaquina, out string sError)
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

            myCMD.Parameters.Add("cuentasSocios_cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        
        public Boolean GuardarCambioEstado(string sCodUsuario,string sCodActFinan,string sCodEmpresa,string sCodTipCli,string sCodProd,string sCodMoneda,
                                           string sCodSocio,string sNumCuenta,string sEstadoAnt,string sEstCambia,string sMaquina, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("P_CAMBIA_ESTADO_CTA", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Act_Financiera", OracleDbType.Decimal)).Value = sCodActFinan;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Tipo_Cli", OracleDbType.Decimal)).Value = sCodTipCli;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodProd;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_cuen_numero_cuenta", OracleDbType.Decimal)).Value = sNumCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pn_estado_ant", OracleDbType.Decimal)).Value = sEstadoAnt;
            myCMD.Parameters.Add(new OracleParameter("Pn_estado_cambia", OracleDbType.Decimal)).Value = sEstCambia;
            myCMD.Parameters.Add(new OracleParameter("Pv_codigo_maquina", OracleDbType.NVarchar2, 200)).Value = sMaquina;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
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
            }
            return r;
        }
        
    }
}
