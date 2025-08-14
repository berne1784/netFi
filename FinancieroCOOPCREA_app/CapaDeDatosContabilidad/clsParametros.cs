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
    public class clsParametros : clsConectar
    {
        public clsParametros(objGeneral Obj)
            : base(Obj)
        { }

        public DataSet CargarDatosCierreANMEParametros(string sCodigoPeriodo, string sCodigoEmpresa, string sCodigoSucursal,
                                                        out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONTABILIDAD.devolver_cierre_periodo", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("codigoperiodo", OracleDbType.Decimal)).Value = sCodigoPeriodo;
            comando.Parameters.Add(new OracleParameter("codigoempresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            comando.Parameters.Add(new OracleParameter("codigosucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            comando.Parameters.Add("C_CIERRE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(comando, out sError);
        }
    }
}
