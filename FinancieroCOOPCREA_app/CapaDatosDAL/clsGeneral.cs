using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Oracle.DataAccess.Client;
using CapaDatosObjetos;
using CapaDeDatos;

namespace CapaDatosDAL
{
    public class clsGeneral : clsConectar
    {
        public clsGeneral(objGeneral Obj)
            : base(Obj)
        { }
        public DataSet CargarGeneral(string sCampos, string sTable, string sCondicion, string sOrdenar, out string sError)
        {
            OracleCommand comando = new OracleCommand("sisgen.lstlistado", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("camposp", OracleDbType.NVarchar2, 200)).Value = sCampos;
            comando.Parameters.Add(new OracleParameter("tablap", OracleDbType.NVarchar2, 200)).Value = sTable;
            comando.Parameters.Add(new OracleParameter("condicionp", OracleDbType.NVarchar2, 200)).Value = sCondicion;
            comando.Parameters.Add(new OracleParameter("ordenarp", OracleDbType.NVarchar2, 200)).Value = sOrdenar;
            return DevolverDataSet(comando, out sError);
        }


        public DataSet CargarDatosPlancuentasNormal(string sCodigoPer, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoMoneda, string sCodigoTipoCuenta,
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
