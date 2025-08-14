using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
using CapaDatosObjetos;
using System.Globalization;
using CapaDeDatos;

namespace CapaDeDatosContabilidad
{
    public class clsConciliacion : clsConectar
    {
        public clsConciliacion(objGeneral obj)
            : base(obj)
        { }

        public clsConciliacion(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        { }

        public Boolean GrabarDatos(string sCodigoUsuario, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sFechaInicio,
                                   string sFechaFinal, string sCodigoCuenta, string sDescripcionCuenta, string sSaldoInicial, string sSaldoFinEstCue,
                                   string sTotalCheqMesAntNoCob, string sTotalDepMesAntNoCob, string sDepReg, string sCheqCob, string sDepNoReg,
                                   string sCheqNoCob, string sSaldoFinReg, string sValorConciliado, string sNumConsiliacion, string sCodigoMoneda,
                                    DataTable dt, out string sNumCon, out string sMensaje, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand comando = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            comando.Transaction = myTrans;
            comando.Connection = cn;
            comando.CommandText = "PK_CONTABILIDAD.P_GRABA_CAB_CONCILIA";
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            comando.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            comando.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            comando.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            comando.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(sFechaInicio));
            comando.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(sFechaFinal));
            comando.Parameters.Add(new OracleParameter("PV_CUE_CODIGO", OracleDbType.NVarchar2)).Value = sCodigoCuenta;
            comando.Parameters.Add(new OracleParameter("PV_DESCRIPCION_CUENTA", OracleDbType.NVarchar2)).Value = sDescripcionCuenta;
            comando.Parameters.Add(new OracleParameter("PN_SALDO_INICIAL", OracleDbType.Decimal)).Value = new OracleDecimal(Convert.ToDecimal(sSaldoInicial));
            comando.Parameters.Add(new OracleParameter("PN_SALDO_FIN_EST_CUE", OracleDbType.Decimal)).Value = new OracleDecimal(Convert.ToDecimal(sSaldoFinEstCue));
            comando.Parameters.Add(new OracleParameter("PN_TOTCHEQ_MES_ANT_NO_COB", OracleDbType.Decimal)).Value = new OracleDecimal(Convert.ToDecimal(sTotalCheqMesAntNoCob));
            comando.Parameters.Add(new OracleParameter("PN_TOT_DEP_MES_ANT_NO_REG", OracleDbType.Decimal)).Value = new OracleDecimal(Convert.ToDecimal(sTotalDepMesAntNoCob));
            comando.Parameters.Add(new OracleParameter("PN_DEPOSITOS_REG", OracleDbType.Decimal)).Value = new OracleDecimal(Convert.ToDecimal(sDepReg));
            comando.Parameters.Add(new OracleParameter("PN_CHEQUES_COB", OracleDbType.Decimal)).Value = new OracleDecimal(Convert.ToDecimal(sCheqCob));
            comando.Parameters.Add(new OracleParameter("PN_DEPOSITOS_NO_REG", OracleDbType.Decimal)).Value = new OracleDecimal(Convert.ToDecimal(sDepNoReg));
            comando.Parameters.Add(new OracleParameter("PN_CHEQUES_NO_COB", OracleDbType.Decimal)).Value = new OracleDecimal(Convert.ToDecimal(sCheqNoCob));
            comando.Parameters.Add(new OracleParameter("PN_SALDO_FIN_REG", OracleDbType.Decimal)).Value = new OracleDecimal(Convert.ToDecimal(sSaldoFinReg)); // UICulture="es" Culture="es-MX" 
            comando.Parameters.Add(new OracleParameter("PN_VALOR_CONCILIADO", OracleDbType.Decimal)).Value = new OracleDecimal(Convert.ToDecimal(sValorConciliado));
            OracleParameter paramter1 = comando.Parameters.Add("pn_numero_conciliacion", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.InputOutput;
            paramter1.Value = sNumConsiliacion;
            OracleParameter paramter2 = comando.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter2.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminarTransaccion(comando, out sError);
            sNumCon = Convert.ToString(paramter1.Value);
            sMensaje = Convert.ToString(paramter2.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter2.Value);
            if (r && sMensaje.Trim().Length == 0)
            {
                if (dt != null)
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        comando = new OracleCommand();
                        comando.Transaction = myTrans;
                        comando.Connection = cn;
                        comando.CommandText = "PK_CONTABILIDAD.P_GRABA_DET_CONCILIA";
                        comando.CommandType = CommandType.StoredProcedure;
                        comando.Parameters.Add(new OracleParameter("pn_numero_conciliacion", OracleDbType.Decimal)).Value = sNumCon;
                        comando.Parameters.Add(new OracleParameter("pv_com_numero", OracleDbType.NVarchar2)).Value = dt.Rows[i]["com_numero"].ToString();
                        comando.Parameters.Add(new OracleParameter("PN_mon_codigo", OracleDbType.Decimal)).Value = sCodigoMoneda;
                        comando.Parameters.Add(new OracleParameter("PD_com_fecha", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(dt.Rows[i]["COM_FECHA"].ToString()));
                        comando.Parameters.Add(new OracleParameter("PV_cue_codigo", OracleDbType.NVarchar2)).Value = sCodigoCuenta;
                        comando.Parameters.Add(new OracleParameter("PV_com_concepto", OracleDbType.NVarchar2)).Value = dt.Rows[i]["com_concepto"].ToString();
                        comando.Parameters.Add(new OracleParameter("PV_che_dep", OracleDbType.NVarchar2)).Value = dt.Rows[i]["com_cheque"].ToString();
                        comando.Parameters.Add(new OracleParameter("PN_DEBITO", OracleDbType.Decimal)).Value = new OracleDecimal(Convert.ToDecimal(dt.Rows[i]["debito"].ToString()));
                        comando.Parameters.Add(new OracleParameter("PN_CREDITO", OracleDbType.Decimal)).Value = new OracleDecimal(Convert.ToDecimal(dt.Rows[i]["credito"].ToString()));
                        comando.Parameters.Add(new OracleParameter("PN_SALDO", OracleDbType.Decimal)).Value = new OracleDecimal(Convert.ToDecimal(dt.Rows[i]["saldo"].ToString()));
                        comando.Parameters.Add(new OracleParameter("PV_COM_ESTADO", OracleDbType.NVarchar2)).Value = dt.Rows[i]["com_estado"].ToString();
                        comando.Parameters.Add(new OracleParameter("PV_REGISTRADO_BANCO", OracleDbType.NVarchar2)).Value = dt.Rows[i]["r"].ToString();
                        OracleParameter paramter3 = comando.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
                        paramter3.Direction = ParameterDirection.Output;
                        r = GrabarActualizarEliminarTransaccion(comando, out sError);
                        sMensaje = Convert.ToString(paramter3.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramter3.Value);
                        if (!r || sMensaje.Trim().Length > 0)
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

        public DataSet CargaP_CONSULTA_CONCILIACION(string sNumeroConciliacion, out string sMensaje, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONTABILIDAD.P_CONSULTA_CONCILIACION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_conciliacion", OracleDbType.Decimal)).Value = sNumeroConciliacion;
            myCMD.Parameters.Add("C_CABECERA_CONCILIA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DETALLE_CONCILIA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            sMensaje = paramter1.ToString();
            return dt;
        }

        public DataSet CargaP_LISTA_CONCILIACION(out string sMensaje, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONTABILIDAD.P_LISTA_CONCILIACION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("C_LISTA_CONCILIA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            DataSet dt= DevolverDataSet(myCMD, out sError);
            sMensaje = paramter1.ToString();
            return dt;
        }

        public DataSet CargaP_CHEQUES_NO_REG_CONCI(string sNumeroConciliacion, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONTABILIDAD.P_CHEQUES_NO_REG_CONCI", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_conciliacion", OracleDbType.Decimal)).Value = sNumeroConciliacion;
            myCMD.Parameters.Add("C_CHEQ_NO_CONCILIA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }
    }
}
