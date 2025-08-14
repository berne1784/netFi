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
    public class clsTipoComprobante: clsConectar
    {
        public clsTipoComprobante(objGeneral obj)
            : base(obj)
        { }
        public clsTipoComprobante(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        { }

        public DataSet CargarDatos(string sCodigo, string sDescripcion, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONTABILIDAD.lsttipocomprobantes", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("codigop", OracleDbType.NVarchar2)).Value = sCodigo;
            comando.Parameters.Add(new OracleParameter("descripcionp", OracleDbType.NVarchar2)).Value = sDescripcion;
            comando.Parameters.Add("C_TIPOCOMPROBANTES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(comando, out sError);
        }

        public DataSet CargarDatosTipoComprobantes(string sCodigo, string sDescripcion, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONTABILIDAD.lstcomptipocomprobantes", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("codigo", OracleDbType.NVarchar2)).Value = sCodigo;
            comando.Parameters.Add(new OracleParameter("descripcionp", OracleDbType.NVarchar2)).Value = sDescripcion;
            comando.Parameters.Add("C_COMTIPOCOMPROBANTES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(comando, out sError);
        }
    }
}
