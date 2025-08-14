using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CapaDatosObjetos;
using Oracle.DataAccess.Client;
using System.Data;
using CapaDeDatos;

namespace CapaDatosGeneradorReportes
{
    public class clsParametrosVariables : clsConectar
    {
        objGeneral objp;
        public clsParametrosVariables(objGeneral Obj)
            : base(Obj)
        {
            objp = Obj;
        }

        public DataSet CargarDatosParametrosVariables(string sTipo, string sCodigo, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_GENERADOR_REPORTES.lst_par_var_rep", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("tipo", OracleDbType.NVarchar2, 500)).Value = sTipo;
            comando.Parameters.Add(new OracleParameter("codigop", OracleDbType.NVarchar2, 200)).Value = sCodigo;
            comando.Parameters.Add("c_variables", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(comando, out sError);
        }

        public Boolean GrabarDatosParametrosVariables(string sCodigo, string sEtiqueta, string sNombre, string sTipoVarible, string sConsulta,
                                                        decimal iOrden, string sTipo, out string sCod, out string sMensaje, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_GENERADOR_REPORTES.ingmodele_par_var_rep", cn);
            comando.CommandType = CommandType.StoredProcedure;
            OracleParameter paramter = comando.Parameters.Add("codigop", OracleDbType.NVarchar2, 20);
            paramter.Direction = ParameterDirection.InputOutput;
            paramter.Value = sCodigo;
            comando.Parameters.Add(new OracleParameter("etiquetap", OracleDbType.NVarchar2, 500)).Value = sEtiqueta;
            comando.Parameters.Add(new OracleParameter("nombrep", OracleDbType.NVarchar2, 200)).Value = sNombre;
            comando.Parameters.Add(new OracleParameter("tipo_variablep", OracleDbType.NVarchar2, 200)).Value = sTipoVarible;
            comando.Parameters.Add(new OracleParameter("consultap", OracleDbType.NVarchar2, 500)).Value = sConsulta;
            comando.Parameters.Add(new OracleParameter("orderp", OracleDbType.Decimal)).Value = iOrden;
            comando.Parameters.Add(new OracleParameter("tipo", OracleDbType.NVarchar2, 200)).Value = sTipo;
            OracleParameter paramter1 = comando.Parameters.Add("mensaje", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            Boolean bb = GrabarActualizarEliminar(comando, out sError);
            if (bb)
            {
                sCod = Convert.ToString(paramter.Value);
                sMensaje = paramter1.Value.ToString();
            }
            else
            {
                sCod = sCodigo;
                sMensaje = "";
            }
            return bb;
        }

    }
}
