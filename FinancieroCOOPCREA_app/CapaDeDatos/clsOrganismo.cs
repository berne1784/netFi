using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Oracle.DataAccess.Client;
using CapaDatosObjetos;

namespace CapaDeDatos
{
    public class clsOrganismo : clsConectar
    {
        public clsOrganismo(objGeneral obj)
            : base(obj)
        { }


        public DataSet p_estructura_seps_socios(string sFecIni, string sFecFin, out string sError)
        {//
            OracleCommand myCMD = new OracleCommand("pk_organismo_control.p_estructura_seps_socios", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_apertura_Ini", OracleDbType.Date)).Value = sFecIni;
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_apertura_Fin", OracleDbType.Date)).Value = sFecFin;

            myCMD.Parameters.Add("c_estructura_seps_socios", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet p_estructura_sfps_balances(out string sError)
        {//
            OracleCommand myCMD = new OracleCommand("pk_organismo_control.p_estructura_sfps_balances", cn);
            myCMD.CommandType = CommandType.StoredProcedure;          

            myCMD.Parameters.Add("c_estructura_sfps_balances", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet p_estructura_eps_balances(out string sError)
        {//
            OracleCommand myCMD = new OracleCommand("pk_organismo_control.p_estructura_eps_balances", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("c_estructura_eps_balances", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }



    }
}
