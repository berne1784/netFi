using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Oracle.DataAccess.Client;
using CapaDatosObjetos;
using CapaDeDatos;
using Oracle.DataAccess.Types;

namespace CapaDeDatos
{
    public class clsRegistroInversiones : clsConectar
    {
        public clsRegistroInversiones(objGeneral obj)
            : base(obj)
        { }

        public DataSet CargaP_LSTREGISTRO_INVERSIONES(string sCodigo, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_REGISTRO_INVERSIONES.P_LSTREGISTRO_INVERSIONES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Inversion", OracleDbType.NVarchar2, 200)).Value = sCodigo;
            myCMD.Parameters.Add("C_REGISTRO_INVERSION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public Boolean GrabarP_INGREGISTRO_INVERSIONES(string sCodigo, string sCapital, string sTasa, string sPorcentaje, string sDias, string sEstado, string sCodigoInst, string sFechaColocacion,
                                        string sAccion, out string sMensaje, out string sCodDev, out string sError)
        {
            Decimal sDecimal;
            OracleCommand myCMD = new OracleCommand("PK_REGISTRO_INVERSIONES.P_INGREGISTRO_INVERSIONES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            OracleParameter paramter = myCMD.Parameters.Add("PN_CODIGO_INVERSION", OracleDbType.NVarchar2, 2000);
            paramter.Direction = ParameterDirection.InputOutput;
            paramter.Value = sCodigo;
            myCMD.Parameters.Add(new OracleParameter("PN_CAPITAL", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCapital, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("PN_TASA_INTERES", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sTasa, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("PN_PORCENTAJE_RET_INTERES", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sPorcentaje, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("PN_DIASPLAZO", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sDias, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("PN_ESTADO", OracleDbType.NVarchar2,20)).Value = sEstado;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_INSTITUCION", OracleDbType.Decimal)).Value = sCodigoInst;
            myCMD.Parameters.Add(new OracleParameter("PN_FECHA_COLOCACION", OracleDbType.Date)).Value = new OracleDate(sFechaColocacion);
            myCMD.Parameters.Add(new OracleParameter("ACCION", OracleDbType.NVarchar2, 200)).Value = sAccion;
            OracleParameter paramter1 = myCMD.Parameters.Add("PN_MENSAJES", OracleDbType.NVarchar2, 2000);
            paramter1.Direction = ParameterDirection.Output;
            Boolean b = GrabarActualizarEliminar(myCMD, out sError);
            sCodDev = paramter.Value.ToString();
            sMensaje = paramter1.Value.ToString();
            return b;
        }
    }
}
