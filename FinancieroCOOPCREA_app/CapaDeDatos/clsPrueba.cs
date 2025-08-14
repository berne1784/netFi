using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Oracle.DataAccess.Client;
using CapaDatosObjetos;


namespace CapaDeDatos
{
    public class clsPrueba : clsConectar
    {
        public clsPrueba(objGeneral obj)
            : base(obj)
        { }


        public DataSet ListadoEmpleados(string sFiltro, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("prueba.GetEmpleados", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("filtro", OracleDbType.NVarchar2)).Value = sFiltro;
            myCMD.Parameters.Add("p_cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDatasetFunciones(myCMD, out sError);
        }

        public Boolean GrabarBancos(DataTable dt, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("prueba.PR_SREE_TEST", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("p_recordset", OracleDbType.RefCursor)).Value = dt;
            return GrabarActualizarEliminar(myCMD, out sError);
        }

        public DataSet listadoImagen(string sQl,out string sError)
        {
            OracleCommand myCMD = new OracleCommand(sQl, cn);
            myCMD.CommandType = CommandType.Text;
            return DevolverDatasetFunciones(myCMD, out sError);
        }
    }
}
