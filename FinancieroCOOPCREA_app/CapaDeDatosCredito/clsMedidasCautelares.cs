using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Oracle.DataAccess.Client;
using CapaDatosObjetos;
using CapaDeDatos;

namespace CapaDeDatosCredito
{
    public class clsMedidasCautelares : clsConectar
    {
        public clsMedidasCautelares(objGeneral obj)
            : base(obj)
        { }

        public DataSet CargaP_MEDIDASCAUTELARES(string sCodigo, string sNombre, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_credito.LSTMEDIDASCAUTELARES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO", OracleDbType.NVarchar2, 200)).Value = sCodigo;
            myCMD.Parameters.Add(new OracleParameter("PN_NOMBRE", OracleDbType.NVarchar2, 200)).Value = sNombre;
            myCMD.Parameters.Add("C_MEDIDASCAUTELARES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public Boolean GrabarP_MEDIDASCAUTELARES(string sCodigo, string sNombre, string sAccion, out string sCodigoDev,
                                           out string sMensaje, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_credito.INGMODELIMEDIDASCAUTELARES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            OracleParameter paramter1 = myCMD.Parameters.Add("PN_CODIGO", OracleDbType.NVarchar2, 2000);
            paramter1.Direction = ParameterDirection.InputOutput;
            paramter1.Value = sCodigo;
            myCMD.Parameters.Add(new OracleParameter("PN_NOMBRE", OracleDbType.NVarchar2, 200)).Value = sNombre;
            myCMD.Parameters.Add(new OracleParameter("ACCION", OracleDbType.NVarchar2, 200)).Value = sAccion;
            OracleParameter paramter2 = myCMD.Parameters.Add("MENSAJE", OracleDbType.NVarchar2, 2000);
            paramter2.Direction = ParameterDirection.Output;
            Boolean b = GrabarActualizarEliminar(myCMD, out sError);
            sCodigoDev = paramter1.Value.ToString();
            sMensaje = paramter2.Value.ToString();
            return b;
        }

        //**16/05/2018
        //~/Credito/costosjudiciales.aspx
        public DataSet ListaMedidasCautelares(string sCodigoProceso, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CREDITO.P_MEDIDAS_CAUTE_PROCESOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PROCESO", OracleDbType.Decimal)).Value = sCodigoProceso;

            myCMD.Parameters.Add("C_MEDIDASCAUTELARES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }
    }
}
