using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Oracle.DataAccess.Client;
using CapaDatosObjetos;
using CapaDeDatos;
using Oracle.DataAccess.Types;

namespace CapaDeDatosContabilidad
{
    public class clsManteReportes : clsConectar
    {
        public clsManteReportes(objGeneral obj)
            : base(obj)
        { }
        public clsManteReportes(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        { }

        public DataSet CargarDatosMatReporte(string sCodigoEmpresa, string sCodigoPeriodo, string sCodigoReporte,
                                        out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONTABILIDAD.P_LISTAR_MANT_REP", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("pn_codigoempresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            comando.Parameters.Add(new OracleParameter("pn_codigo_periodo", OracleDbType.Decimal)).Value = sCodigoPeriodo;
            comando.Parameters.Add(new OracleParameter("pn_codigo_reporte", OracleDbType.NVarchar2)).Value = sCodigoReporte;
            comando.Parameters.Add("C_MATEREPORTECAB", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            comando.Parameters.Add("C_MATEREPORTEDET", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(comando, out sError);
        }

        public DataSet CargarDatosP_GENERAR_REPORTE(string sCodigoEmpresa,string sCodigoSucursal, string sFechaInicio, string sFechaFinal,
                                                    string sCodigoPeriodo, string sCodigoReporte,string sCodigoUsuario,string sNombreMaquina,
                                                    out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_CONTABILIDAD.P_GENERAR_REPORTE", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("pn_codigoempresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            comando.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.NVarchar2)).Value = sCodigoSucursal;
            comando.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicio).ToString("dd/MM/yyyy")));
            comando.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));
            comando.Parameters.Add(new OracleParameter("pn_codigo_periodo", OracleDbType.Decimal)).Value = sCodigoPeriodo;
            comando.Parameters.Add(new OracleParameter("pn_codigo_reporte", OracleDbType.NVarchar2)).Value = sCodigoReporte;
            comando.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            comando.Parameters.Add(new OracleParameter("pv_maquina", OracleDbType.NVarchar2)).Value = sNombreMaquina;
            comando.Parameters.Add("C_RES_REPORTE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            comando.Parameters.Add("C_RES_REPORTE1", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(comando, out sError);
        }
        
        public Boolean GrabarDatos(string sCodigoRep, string sDescripcioRep, string sColumnaARep, string sColumnaBRep, string sColumnaCRep,
                                    string sColumnaDRep, string sTipoRep, string sCodigoPeriodo, string sCodigoEmpresa, string sCodigoMoneda,
                                    DataTable dt, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand comando = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            comando.Transaction = myTrans;
            comando.Connection = cn;
            comando.CommandText = "PK_CONTABILIDAD.P_GRABA_CAB_MAN_REPORTE";
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("PV_REP_CODIGO", OracleDbType.NVarchar2)).Value = sCodigoRep;
            comando.Parameters.Add(new OracleParameter("PV_REP_DESCRIPCION", OracleDbType.NVarchar2)).Value = sDescripcioRep;
            comando.Parameters.Add(new OracleParameter("PV_REP_COLUMNA1", OracleDbType.NVarchar2)).Value = sColumnaARep;
            comando.Parameters.Add(new OracleParameter("PV_REP_COLUMNA2", OracleDbType.NVarchar2)).Value = sColumnaBRep;
            comando.Parameters.Add(new OracleParameter("PV_REP_COLUMNA3", OracleDbType.NVarchar2)).Value = sColumnaCRep;
            comando.Parameters.Add(new OracleParameter("PV_REP_COLUMNA4", OracleDbType.NVarchar2)).Value = sColumnaDRep;
            comando.Parameters.Add(new OracleParameter("PV_REP_TIPO", OracleDbType.NVarchar2)).Value = sTipoRep;
            comando.Parameters.Add(new OracleParameter("PV_PER_CODIGO", OracleDbType.Decimal)).Value = sCodigoPeriodo;
            comando.Parameters.Add(new OracleParameter("PV_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            Boolean r = GrabarActualizarEliminarTransaccion(comando, out sError);
            if (r)
            {
                if (dt != null)
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        comando = new OracleCommand();
                        comando.Transaction = myTrans;
                        comando.Connection = cn;
                        comando.CommandText = "PK_CONTABILIDAD.P_GRABA_DET_MAN_REPORTE";
                        comando.CommandType = CommandType.StoredProcedure;
                        comando.Parameters.Add(new OracleParameter("PV_REP_CODIGO", OracleDbType.NVarchar2)).Value = sCodigoRep;
                        comando.Parameters.Add(new OracleParameter("PV_TIP_CUE_CODIGO", OracleDbType.Decimal)).Value = dt.Rows[i]["CODIGOTIPOCUENTA"].ToString();
                        comando.Parameters.Add(new OracleParameter("PV_CUE_CODIGO", OracleDbType.NVarchar2)).Value = dt.Rows[i]["NUMEROCUENTAPLAN"].ToString();
                        comando.Parameters.Add(new OracleParameter("PV_CUE_DESCRIPCION", OracleDbType.NVarchar2)).Value = dt.Rows[i]["CONCEPTO"].ToString();
                        comando.Parameters.Add(new OracleParameter("PV_MON_CODIGO", OracleDbType.Decimal)).Value = sCodigoMoneda;
                        comando.Parameters.Add(new OracleParameter("PV_REP_COLUMNA", OracleDbType.Decimal)).Value = dt.Rows[i]["REP_COLUMNA"].ToString();
                        comando.Parameters.Add(new OracleParameter("PV_REP_CON_VAL", OracleDbType.Decimal)).Value = dt.Rows[i]["REP_CON_VAL"].ToString();
                        comando.Parameters.Add(new OracleParameter("PV_REP_VALOR_OBTIENE", OracleDbType.NVarchar2)).Value = dt.Rows[i]["REP_VALOR_OBTIENE"].ToString();
                        comando.Parameters.Add(new OracleParameter("PV_REP_IMPRIME", OracleDbType.NVarchar2)).Value = dt.Rows[i]["REP_IMPRIME"].ToString();
                        comando.Parameters.Add(new OracleParameter("PV_REP_ACUMULA", OracleDbType.NVarchar2)).Value = dt.Rows[i]["REP_ACUMULA"].ToString();
                        comando.Parameters.Add(new OracleParameter("PV_REP_OPERACION", OracleDbType.NVarchar2)).Value = dt.Rows[i]["REP_OPERACION"].ToString();
                        comando.Parameters.Add(new OracleParameter("PV_NUMERO_LINEA", OracleDbType.Decimal)).Value = dt.Rows[i]["NUMERO_LINEA"].ToString();
                        comando.Parameters.Add(new OracleParameter("PV_PER_CODIGO", OracleDbType.Decimal)).Value = sCodigoPeriodo;
                        comando.Parameters.Add(new OracleParameter("PV_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        r = GrabarActualizarEliminarTransaccion(comando, out sError);
                        if (!r)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                myTrans.Commit();
            }
            else
            {
                myTrans.Rollback();
            }
            cn.Close();
            return r;
        }

    }
}
