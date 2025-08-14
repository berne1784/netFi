using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDeDatosSqlServer;

namespace CapaDeDatosSqlServerConsultasTarjetas
{
    //--Autor: Walter Acevedo
    //--Fecha: 21/11/2023

    public class clsSqlServerConsultaTarjetas : clsSqlServerConexionBase
    {
        public clsSqlServerConsultaTarjetas(clsSqlServerVarSession obj)
            : base(obj)
        { }

        public DataSet CargarDatosSql(string cosultaSql, out string sError)
        {
            SqlCommand myCMD = new SqlCommand(cosultaSql, cn);
            myCMD.CommandType = CommandType.Text;

            DataSet ds = DevolverDataSet(myCMD, out sError);

            return ds;
        }
    }
}
