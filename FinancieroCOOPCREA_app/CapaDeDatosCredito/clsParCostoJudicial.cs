using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Oracle.DataAccess.Client;
using CapaDatosObjetos;
using CapaDeDatos;
using Oracle.DataAccess.Types;

namespace CapaDeDatosCredito
{
    public class clsParCostoJudicial : clsConectar
    {
        public clsParCostoJudicial(objGeneral obj)
            : base(obj)
        { }
        public DataSet CargaP_CostoJudicial(string sCodigo, string sRazon, string sEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_CARGA_DATOS_COSTOS_JUD", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO", OracleDbType.NVarchar2, 200)).Value = sCodigo;
            myCMD.Parameters.Add(new OracleParameter("PV_DESCRIPCION", OracleDbType.NVarchar2, 200)).Value = sRazon;
            myCMD.Parameters.Add(new OracleParameter("PV_EMPRESA", OracleDbType.NVarchar2, 200)).Value = sEmpresa;
            myCMD.Parameters.Add("C_COSTOSJUDICIALES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public Boolean GrabarP_CostoJudicial(string sCodigo,string sCodigoUsuario, string sDescripcion, string sEmpresa, string sOrden,string sEstado,
                                            string sAccion, out string sCodDev, out string sMensaje,out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_GRABAR_DATOS_COSTOS_JUD", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            OracleParameter paramter = myCMD.Parameters.Add("PV_CODIGO", OracleDbType.NVarchar2, 200);
            paramter.Direction = ParameterDirection.InputOutput;
            paramter.Value = sCodigo;
            
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("PV_DESCRIPCION", OracleDbType.NVarchar2, 200)).Value = sDescripcion;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PV_ORDEN", OracleDbType.Decimal)).Value = sOrden;
            myCMD.Parameters.Add(new OracleParameter("PV_ESTADO", OracleDbType.NVarchar2, 200)).Value = sEstado;
            myCMD.Parameters.Add(new OracleParameter("ACCION", OracleDbType.NVarchar2, 200)).Value = sAccion;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_MENSAJES", OracleDbType.NVarchar2, 2000);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean b = GrabarActualizarEliminar(myCMD, out sError);

            sCodDev = paramter.Value.ToString();
            sMensaje = paramter1.Value.ToString();

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
            return b;
        }

        //---19/04/2018--
        //****~/Credito/BandejaCreditosJudicial.aspx
        public DataSet ListaBandejaJudicial(string sCodigoEmpresa, string sCodigoUsuario, string sEstadoJudicial, string sFechaIncial,
                                            string sFechaFinal,string sFechaCorte, string sTodos, string sCodigoAbogado, string sMuentraTodoAbogados,
                                            out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_BANDEJA_JUDICIAL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pv_estado_judicial", OracleDbType.NVarchar2, 200)).Value = sEstadoJudicial;
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIncial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_corte", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaCorte).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pv_todos", OracleDbType.NVarchar2, 5)).Value = sTodos;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_abogado", OracleDbType.Decimal)).Value = sCodigoAbogado;
            myCMD.Parameters.Add(new OracleParameter("pv_muestra_todo_abogados", OracleDbType.NVarchar2, 100)).Value = sMuentraTodoAbogados;

            myCMD.Parameters.Add("C_CONS_CREDITOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
            return dt;
        }

        //---14/06/2018--
        //****~/Credito/frmparametros_costos_judiciales.aspx
        public DataSet EstadosCostosJudiciales(out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_JUDICIAL.P_CONS_EST_PROC_JUDI", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
            return dt;
        }
    }
}