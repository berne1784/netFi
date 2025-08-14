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
    public class clsContabilidad : clsConectar
    {
        public clsContabilidad(objGeneral obj)
            : base(obj)
        { }

        public DataSet CargaP_LISTAR_PERIODOS(string sCodigoEmpresa, string sCodigoSucursal, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONTABILIDAD.P_LISTAR_PERIODOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add("C_LISTARPERIODOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

    }
}
