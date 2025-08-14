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
    public class clsActividades : clsConectar
    {
        public clsActividades(objGeneral obj)
            : base(obj)
        { }

        public DataSet CargarDatos(string sCodigoPer, string sCodigoEmp, string sCodigoSuc, string sDescripcion, string sCodigoActividad, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONTABILIDAD.lstactividad", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("periodop", OracleDbType.NVarchar2)).Value = sCodigoPer;
            comando.Parameters.Add(new OracleParameter("empresap", OracleDbType.NVarchar2)).Value = sCodigoEmp;
            comando.Parameters.Add(new OracleParameter("sucursalp", OracleDbType.NVarchar2)).Value = sCodigoSuc;
            comando.Parameters.Add(new OracleParameter("descripcionp", OracleDbType.NVarchar2)).Value = sDescripcion;
            comando.Parameters.Add(new OracleParameter("codigop", OracleDbType.NVarchar2)).Value = sCodigoActividad;
            comando.Parameters.Add("C_ACTIVIDADES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(comando, out sError);
        }

        public Boolean GrabarDatos(string sCodigoPeriodo, string sCodigoEmpresa, string sCodigoSucursal, string sBanco,
                            string sCodigo, string sTipo, out string sCodigoDev, out string sMensaje, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONTABILIDAD.ingmodeliactividad", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("periodop", OracleDbType.Decimal)).Value = sCodigoPeriodo;
            comando.Parameters.Add(new OracleParameter("empresap", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            comando.Parameters.Add(new OracleParameter("sucursalp", OracleDbType.Decimal)).Value = sCodigoSucursal;
            comando.Parameters.Add(new OracleParameter("actividadp", OracleDbType.NVarchar2)).Value = sBanco;
            OracleParameter paramter = comando.Parameters.Add("codigop", OracleDbType.NVarchar2, 200);
            paramter.Value = sCodigo;
            paramter.Direction = ParameterDirection.InputOutput;
            comando.Parameters.Add(new OracleParameter("tipo", OracleDbType.NVarchar2)).Value = sTipo;
            OracleParameter paramter1 = comando.Parameters.Add("mensaje", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            Boolean bb = GrabarActualizarEliminar(comando, out sError);
            sCodigoDev = paramter.Value.ToString();
            sMensaje = paramter1.Value.ToString();
            return bb;
        }

    }
}
