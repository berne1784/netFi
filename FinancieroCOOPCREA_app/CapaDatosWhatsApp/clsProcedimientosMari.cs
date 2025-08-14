using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatosObjetos;
using CapaDeDatos;
using Oracle.DataAccess.Types;
using Oracle.DataAccess.Client;
using System.Data;

namespace CapaDatosWhatsApp
{
    public class clsProcedimientosMari : clsConectar

    {
        public clsProcedimientosMari(objGeneral obj)
    : base(obj)
        { }

        public DataSet ObtieneDatosSocioMari(string sTipoBusqueda, string sFiltro, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("COOPCREA.PK_MARI.P_OBTIENE_NUMERO_CELULAR", cn);

            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pv_filtro", OracleDbType.NVarchar2)).Value = sFiltro;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }
        public Boolean MantenimientoMariAudit(string opcion, int codCanal, int codSocio, string sNumeroCedular, string sSolicitud, 
                                              string sRespuesta, string sPlantilla, string sOrigen, string sEstado, 
                                              out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("COOPCREA.PK_MARI.P_MANT_AUDITORIA_MARI", cn);

            myCMD.Transaction = myTrans;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_opcion", OracleDbType.NVarchar2)).Value = opcion;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_canal", OracleDbType.Decimal)).Value = codCanal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = codSocio;
            myCMD.Parameters.Add(new OracleParameter("pv_numero_celular", OracleDbType.NVarchar2)).Value = sNumeroCedular;
            myCMD.Parameters.Add(new OracleParameter("pv_solicitud", OracleDbType.NVarchar2)).Value = sSolicitud;
            myCMD.Parameters.Add(new OracleParameter("pv_respuesta", OracleDbType.NVarchar2)).Value = sRespuesta;
            myCMD.Parameters.Add(new OracleParameter("pv_plantilla", OracleDbType.NVarchar2)).Value = sPlantilla;
            myCMD.Parameters.Add(new OracleParameter("pv_origen", OracleDbType.NVarchar2)).Value = sOrigen;
            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2)).Value = sEstado;

            OracleParameter paramter3 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter3.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            myTrans.Commit();
            return r;
        }


    }
}
