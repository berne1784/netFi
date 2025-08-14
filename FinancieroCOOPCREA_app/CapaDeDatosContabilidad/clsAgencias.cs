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
    public class clsAgencias : clsConectar
    {
        public clsAgencias(objGeneral obj)
            : base(obj)
        { }
        public clsAgencias(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        { }

        public DataSet CargarDatosUsuariosAgencia(string sCodigoEmpresa, string sCodigoSucursal, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONTABILIDAD.lstusuariosagencia", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("codigoempresap", OracleDbType.NVarchar2)).Value = sCodigoEmpresa;
            comando.Parameters.Add(new OracleParameter("codigosucursalp", OracleDbType.NVarchar2)).Value = sCodigoSucursal;
            comando.Parameters.Add("C_USUARIOSAGENCIAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            comando.Parameters.Add("C_USUARIOSAGENCIAS1", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(comando, out sError);
        }
    }
}
