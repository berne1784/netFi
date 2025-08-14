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
    public class clsInstitucion : clsConectar
    {
        public clsInstitucion(objGeneral obj)
            : base(obj)
        { }
        public DataSet CargaP_Institucion(string sCodigo, string sRazon, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_CARGA_DATOS_INSTITUCION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO", OracleDbType.NVarchar2, 200)).Value = sCodigo;
            myCMD.Parameters.Add(new OracleParameter("PV_RAZON", OracleDbType.NVarchar2, 200)).Value = sRazon;
            myCMD.Parameters.Add("C_INSTITUCION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public Boolean GrabarP_Institucion(string sCodigo, string sRazon, string sDireccion, string sTelefono, string sRepreLegal, string sObservacion,
                                            string sAccion, out string sCodDev, out string sMensaje, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_GRABAR_DATOS_INSTITUCION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            OracleParameter paramter = myCMD.Parameters.Add("PV_CODIGO", OracleDbType.NVarchar2, 200);
            paramter.Direction = ParameterDirection.InputOutput;
            paramter.Value = sCodigo;
            myCMD.Parameters.Add(new OracleParameter("PV_RAZON", OracleDbType.NVarchar2, 200)).Value = sRazon;
            myCMD.Parameters.Add(new OracleParameter("PV_DIRECCION", OracleDbType.NVarchar2, 200)).Value = sDireccion;
            myCMD.Parameters.Add(new OracleParameter("PV_TELEFONOS", OracleDbType.NVarchar2, 200)).Value = sTelefono;
            myCMD.Parameters.Add(new OracleParameter("PV_REPRE_LEGAL", OracleDbType.NVarchar2, 200)).Value = sRepreLegal;
            myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES", OracleDbType.NVarchar2, 200)).Value = sObservacion;
            myCMD.Parameters.Add(new OracleParameter("ACCION", OracleDbType.NVarchar2, 200)).Value = sAccion;
            OracleParameter paramter1 = myCMD.Parameters.Add("PV_MENSAJES", OracleDbType.NVarchar2, 2000);
            paramter1.Direction = ParameterDirection.Output;
            Boolean b = GrabarActualizarEliminar(myCMD, out sError);
            sCodDev = paramter.Value.ToString();
            sMensaje = paramter1.Value.ToString();
            return b;
        }
    }
}
