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

namespace CapaDeDatosCaja
{
    public class clsFondoSmart : clsConectar
    {
        public clsFondoSmart(objGeneral obj)
           : base(obj)
        { }

        public DataSet ParametrosFondoSmart(string sPlazosMeses, string sMonto, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_FONDO_SMART.P_CONSULTA_PARAMETROS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Plazo_Meses", OracleDbType.Decimal)).Value = sPlazosMeses;
            myCMD.Parameters.Add(new OracleParameter("Pn_Monto", OracleDbType.Decimal)).Value = sMonto;

            myCMD.Parameters.Add("C_PARAMETROS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_CODIGO_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public Boolean GuardarAhorroSmart(string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigoUsuario, string sCodigoMoneda,
                                          string sCodigoActividadFinanciera, string sCodigoTipoCli, string sCodigoSocio, string sCodigoProducto, string sNumeroCuentaAV,
                                          string sPlazoMeses, string sMonto, string sTasaInteres, string sFechaCaptacion, string sFechaVencimiento,
                                          string sHost, string sPlataforma, string sObservaciones, string sCodigoAhorroMovil,
                                          out string sOUTCodigoAhorroMovil, out string sPVError, out string sError)
        {
            sPVError = "";
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            Boolean r = true;
            sError = "";

            myCMD = new OracleCommand();
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_FONDO_SMART.P_GRABA_CONTRATO";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_act_financiera", OracleDbType.Decimal)).Value = sCodigoActividadFinanciera;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Tipo_cli", OracleDbType.Decimal)).Value = sCodigoTipoCli;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_numero_CuentaAV", OracleDbType.Decimal)).Value = sNumeroCuentaAV;
            myCMD.Parameters.Add(new OracleParameter("Pn_plazo_Meses", OracleDbType.Decimal)).Value = sPlazoMeses;
            myCMD.Parameters.Add(new OracleParameter("Pn_monto", OracleDbType.Decimal)).Value = sMonto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tasa_Interes", OracleDbType.Decimal)).Value = sTasaInteres;
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_captacion", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaCaptacion).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_vencimiento", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaVencimiento).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pv_Host", OracleDbType.NVarchar2)).Value = sHost;
            myCMD.Parameters.Add(new OracleParameter("Pv_Plataforma", OracleDbType.NVarchar2)).Value = sPlataforma;
            myCMD.Parameters.Add(new OracleParameter("Pv_observaciones", OracleDbType.NVarchar2)).Value = sObservaciones;

            OracleParameter paramterCodigo = myCMD.Parameters.Add("Pn_Codigo_Secuencia", OracleDbType.Decimal);
            paramterCodigo.Direction = ParameterDirection.InputOutput;
            paramterCodigo.Value = sCodigoAhorroMovil.Length == 0 ? "-1" : sCodigoAhorroMovil;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
            sOUTCodigoAhorroMovil = paramterCodigo.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCodigo.Value.ToString();

            if (!r || sError.ToString().Trim().Length != 0 || sPVError.Trim().Length != 0)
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

        public DataSet CuentasSocio(string sCodigoSocio, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_FONDO_SMART.P_OBTIENE_CUENTAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;

            myCMD.Parameters.Add("C_CUENTAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet DatosImpresion(string sCodigoEmpresa, string sCodigoSecuencia, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_FONDO_SMART.P_DATOS_CONTRATO_DOCUMENTOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Secuencia", OracleDbType.Decimal)).Value = sCodigoSecuencia;

            myCMD.Parameters.Add("C_DATOS_CONTRATO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet ListaContratos(string sCodigoEmpresa, string sCodigoSocio, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_FONDO_SMART.P_LISTA_CONTRATOS_SOCIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;

            myCMD.Parameters.Add("C_DATOS_CONTRATO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet ListaContratosPrecancela(string sCodigoEmpresa, string sCodigoSocio, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_FONDO_SMART.P_LISTA_CONTRATOS_PRECANCELA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;

            myCMD.Parameters.Add("C_DATOS_CONTRATO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public Boolean GuardarPrecancelacion(string sCodigoEmpresa, string sCodigoSucursal, string sCodigoUsuario,string sCodigoSecuencia, 
                                             string sMotivoPrecancela,string sObservaciones,string sHost, out string sPVError, out string sError)
        {
            sPVError = "";
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            Boolean r = true;
            sError = "";

            myCMD = new OracleCommand();
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_FONDO_SMART.P_GRABA_PRECANCELACION";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Secuencia", OracleDbType.Decimal)).Value = sCodigoSecuencia;
            myCMD.Parameters.Add(new OracleParameter("Pv_Motivo_Precancela", OracleDbType.NVarchar2, 1000)).Value = sMotivoPrecancela;
            myCMD.Parameters.Add(new OracleParameter("Pv_Observacion", OracleDbType.NVarchar2, 1000)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("Pv_Host", OracleDbType.NVarchar2, 200)).Value = sHost;
            
            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            if (!r || sError.ToString().Trim().Length != 0 || sPVError.Trim().Length != 0)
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
    }
}
