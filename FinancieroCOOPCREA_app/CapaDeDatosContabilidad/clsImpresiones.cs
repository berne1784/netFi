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
    public class clsImpresiones : clsConectar
    {
        public clsImpresiones(objGeneral Obj)
            : base(Obj)
        { }

        public clsImpresiones(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        { }

        public DataSet sacarEmpresaSusursalAgenciaUsuarioPeriodo(string sCodigoPeriodo, string sCodigoEmpresa, string sCodigoSucursal,
                                            string sCodigoAgencia, string sCodigoUsuario, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONTABILIDAD.printperempsucageuser", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("codigoperiodo", OracleDbType.Decimal)).Value = sCodigoPeriodo;
            comando.Parameters.Add(new OracleParameter("codigoempresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            comando.Parameters.Add(new OracleParameter("codigosucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            comando.Parameters.Add(new OracleParameter("codigoagencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            comando.Parameters.Add(new OracleParameter("codigousuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            comando.Parameters.Add("C_PRINT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(comando, out sError);
        }
    }
}
