using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Oracle.DataAccess.Client;
using CapaDatosObjetos;
using CapaDeDatos;

namespace CapaDeDatosContabilidad
{
    public class clsPlanCuentas : clsConectar
    {
        public clsPlanCuentas(objGeneral obj)
            : base(obj)
        { }
        public clsPlanCuentas(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        { }

        public DataSet  CargarDatosTipoCuentas(string sCodigoPer, string sCodigoEmp, string sCodigoSuc, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONTABILIDAD.lsttipocuentas", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("periodop", OracleDbType.NVarchar2)).Value = sCodigoPer;
            comando.Parameters.Add(new OracleParameter("empresap", OracleDbType.NVarchar2)).Value = sCodigoEmp;
            comando.Parameters.Add(new OracleParameter("sucursalp", OracleDbType.NVarchar2)).Value = sCodigoSuc;
            comando.Parameters.Add("C_TIPOCUENTAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(comando, out sError);
        }

        public DataSet CargarDatosNiveles(string sModulo, string sCodigoPer, string sCodigoEmp, string sCodigoSuc, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONTABILIDAD.devolver_niveles", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("modulop", OracleDbType.NVarchar2)).Value = sModulo;
            comando.Parameters.Add(new OracleParameter("periodop", OracleDbType.NVarchar2)).Value = sCodigoPer;
            comando.Parameters.Add(new OracleParameter("empresap", OracleDbType.NVarchar2)).Value = sCodigoEmp;
            comando.Parameters.Add(new OracleParameter("sucursalp", OracleDbType.NVarchar2)).Value = sCodigoSuc;
            comando.Parameters.Add("C_NIVELES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(comando, out sError);
        }

        public DataSet CargarDatosArbol(string sCodigoUsuario, string sCodigoPer, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoTipoCuenta, 
                                    string sModulo, string sNumCuenta, string sModuloPlan, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONTABILIDAD.lstplancuentas", cn);
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            comando.Parameters.Add(new OracleParameter("periodop", OracleDbType.NVarchar2)).Value = sCodigoPer;
            comando.Parameters.Add(new OracleParameter("empresap", OracleDbType.NVarchar2)).Value = sCodigoEmpresa;
            comando.Parameters.Add(new OracleParameter("sucursalp", OracleDbType.NVarchar2)).Value = sCodigoSucursal;
            comando.Parameters.Add(new OracleParameter("codigotipocuenta", OracleDbType.NVarchar2)).Value = sCodigoTipoCuenta;
            comando.Parameters.Add(new OracleParameter("modulop", OracleDbType.NVarchar2)).Value = sModulo;
            comando.Parameters.Add(new OracleParameter("numerocuenta", OracleDbType.NVarchar2)).Value = sNumCuenta;
            comando.Parameters.Add(new OracleParameter("modulotipoplan", OracleDbType.NVarchar2)).Value = sModuloPlan;
            comando.Parameters.Add("C_PLANCUENTAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(comando, out sError);
        }
        public string CargarDatosValidacion(string sCodigoPer, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoTipoCuenta,
                                        string sModulo, string sNumCuenta, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONTABILIDAD.devolver_cuentabienomal", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("periodop", OracleDbType.NVarchar2)).Value = sCodigoPer;
            comando.Parameters.Add(new OracleParameter("empresap", OracleDbType.NVarchar2)).Value = sCodigoEmpresa;
            comando.Parameters.Add(new OracleParameter("sucursalp", OracleDbType.NVarchar2)).Value = sCodigoSucursal;
            comando.Parameters.Add(new OracleParameter("tipocuentap", OracleDbType.NVarchar2)).Value = sCodigoTipoCuenta;
            comando.Parameters.Add(new OracleParameter("modulop", OracleDbType.NVarchar2)).Value = sModulo;
            comando.Parameters.Add(new OracleParameter("cuentap", OracleDbType.NVarchar2)).Value = sNumCuenta;
            OracleParameter paramter1 = comando.Parameters.Add("mensaje", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(comando, out sError);
            //Boolean bb = GrabarActualizarEliminar(comando, out sError);
            return paramter1.Value.ToString();
        }
        public string CargarDatosCrearPlan(string sCodigoUsuario, string sCodigoPer, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoTipoCuenta,
                                        string sModulo, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONTABILIDAD.lstplancuentascrear", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            comando.Parameters.Add(new OracleParameter("periodop", OracleDbType.NVarchar2)).Value = sCodigoPer;
            comando.Parameters.Add(new OracleParameter("empresap", OracleDbType.NVarchar2)).Value = sCodigoEmpresa;
            comando.Parameters.Add(new OracleParameter("sucursalp", OracleDbType.NVarchar2)).Value = sCodigoSucursal;
            comando.Parameters.Add(new OracleParameter("codigotipocuenta", OracleDbType.NVarchar2)).Value = sCodigoTipoCuenta;
            comando.Parameters.Add(new OracleParameter("modulotipoplan", OracleDbType.NVarchar2)).Value = sModulo;
            OracleParameter paramter1 = comando.Parameters.Add("mensaje", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(comando, out sError);
            return paramter1.Value.ToString();
        }
        public Boolean GrabarDatosPlanCuentas(string sCodigoPeriodo, string sCodigoUsuario, string sCodigoEmpresa, string sCodigoSucursal, string sTipoCuenta,
                                            string sCodigoCuenta, string sCodigoCuentaAnt, string sDescripcion, string sCodigoMoneda,
                                            string sCodigoActividad, string sCodigoBanco, string sNumeroCuenta, string sGrupo,
                                            string sModulo, string sTipo, out string sMensaje, out string sPVError,out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONTABILIDAD.ingmodeliplancuentas", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("periodop", OracleDbType.NVarchar2)).Value = sCodigoPeriodo;
            comando.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            comando.Parameters.Add(new OracleParameter("empresap", OracleDbType.NVarchar2)).Value = sCodigoEmpresa;
            comando.Parameters.Add(new OracleParameter("sucursalp", OracleDbType.NVarchar2)).Value = sCodigoSucursal;
            comando.Parameters.Add(new OracleParameter("tipocuentap", OracleDbType.NVarchar2)).Value = sTipoCuenta;
            comando.Parameters.Add(new OracleParameter("cuentacodigop", OracleDbType.NVarchar2)).Value = sCodigoCuenta;
            comando.Parameters.Add(new OracleParameter("cuentacodigoantp", OracleDbType.NVarchar2)).Value = sCodigoCuentaAnt;
            comando.Parameters.Add(new OracleParameter("descripcionp", OracleDbType.NVarchar2)).Value = sDescripcion;
            comando.Parameters.Add(new OracleParameter("monedap", OracleDbType.NVarchar2)).Value = sCodigoMoneda;
            comando.Parameters.Add(new OracleParameter("actividadp", OracleDbType.NVarchar2)).Value = sCodigoActividad;
            comando.Parameters.Add(new OracleParameter("bancop", OracleDbType.NVarchar2)).Value = sCodigoBanco;
            comando.Parameters.Add(new OracleParameter("numerocuentasp", OracleDbType.NVarchar2)).Value = sNumeroCuenta.Trim().Length == 0 ? "." : sNumeroCuenta;
            comando.Parameters.Add(new OracleParameter("movgrupop", OracleDbType.NVarchar2)).Value = sGrupo;
            comando.Parameters.Add(new OracleParameter("modulop", OracleDbType.NVarchar2)).Value = sModulo;
            comando.Parameters.Add(new OracleParameter("tipo", OracleDbType.NVarchar2)).Value = sTipo;

            OracleParameter paramter1 = comando.Parameters.Add("mensaje", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramterError = comando.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean bb = GrabarActualizarEliminar(comando, out sError);

            sMensaje = paramter1.Value.ToString();
            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return bb;
        }

        public DataSet CargarDatosPlancuentasNormal(string sCodigoUsuario, string sCodigoPer, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoMoneda, string sCodigoTipoCuenta,
                                                    string sNumeroCuenta, string sNombreCuenta, string sMovimiento, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONTABILIDAD.lstplancuentasnormal", cn);
            comando.CommandType = CommandType.StoredProcedure;
            
            comando.Parameters.Add(new OracleParameter("periodop", OracleDbType.NVarchar2)).Value = sCodigoPer;
            comando.Parameters.Add(new OracleParameter("empresap", OracleDbType.NVarchar2)).Value = sCodigoEmpresa;
            comando.Parameters.Add(new OracleParameter("sucursalp", OracleDbType.NVarchar2)).Value = sCodigoSucursal;
            comando.Parameters.Add(new OracleParameter("codigomoneda", OracleDbType.NVarchar2)).Value = sCodigoMoneda;
            comando.Parameters.Add(new OracleParameter("codigotipocuenta", OracleDbType.NVarchar2)).Value = sCodigoTipoCuenta;
            comando.Parameters.Add(new OracleParameter("cuentanumero", OracleDbType.NVarchar2)).Value = sNumeroCuenta;
            comando.Parameters.Add(new OracleParameter("cuentanombre", OracleDbType.NVarchar2)).Value = sNombreCuenta;
            comando.Parameters.Add(new OracleParameter("movimiento", OracleDbType.NVarchar2)).Value = sMovimiento;
            comando.Parameters.Add("C_PLANCUENTAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(comando, out sError);
        }



    }
}
