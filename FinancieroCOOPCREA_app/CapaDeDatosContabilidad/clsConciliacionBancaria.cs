using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CapaDatosObjetos;
using CapaDeDatos;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;

namespace CapaDeDatosContabilidad
{
    public class clsConciliacionBancaria : clsConectar
    {
        public clsConciliacionBancaria(objGeneral obj)
            : base(obj)
        { }

        public DataSet CargarParametrosModulo(out string sSucursalConta,out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONCILIACION.P_OBTIENE_SUCURSAL_CONTA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramterERRORCab = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramterERRORCab.Direction = ParameterDirection.Output;

            OracleParameter paramterSucursalConta = myCMD.Parameters.Add("Pn_sucursal_conta", OracleDbType.NVarchar2, 5000);
            paramterSucursalConta.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterERRORCab.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterERRORCab.Value.ToString();
            sSucursalConta = paramterSucursalConta.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterSucursalConta.Value.ToString();
            return dt;
        }

        //**05/10/2017**
        //***~/Contabilidad/ConciliacionBancaria.aspx
        public Boolean GrabarDatosConciliacion(string sInsertCab,string sFechaIncial,string sFechaFinal, string sCueCodigo, string sCueDecripcion, string sSaldoIncial, 
                                               string sSaldoFinEstCue, string sTotalCheqMesNoReg,string sTotalDepMesNoReg, string sDepositosReg, string sChequesCob,
                                               string sDepositosNoReg, string sChequesNoCobrados, string sSaldoFinReg, string sValorConciliado,string sObservaciones,
                                               string sDiferencia, string sCodigoUsuario, string sCodigoSucursal, string sCodigoTermial,string sCodigoEmpresa,string sNumeroConciliacion, DataTable dt,
                                               out string sOutNumeroConciliacionBan,out string sMensaje, out string sPVError , out string sError)
        {
            Decimal sDecimal;
            int sNumLinea = 1;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand comando = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            comando.Transaction = myTrans;
            comando.Connection = cn;
            Boolean r = true;
            sError = "";
            sMensaje = "";
            sPVError = "";
            sOutNumeroConciliacionBan = "";


            comando = new OracleCommand();
            comando.Transaction = myTrans;
            comando.Connection = cn;
            comando.CommandText = "PK_CONCILIACION.P_GRABA_CONCILIACION";
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.Add(new OracleParameter("pv_inserta_cab", OracleDbType.NVarchar2, 200)).Value = sInsertCab;
            comando.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIncial).ToString("dd/MM/yyyy")));
            comando.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));
            comando.Parameters.Add(new OracleParameter("pv_cue_codigo", OracleDbType.NVarchar2, 200)).Value = sCueCodigo;
            comando.Parameters.Add(new OracleParameter("pv_cue_descripcion", OracleDbType.NVarchar2, 200)).Value = sCueDecripcion;
            comando.Parameters.Add(new OracleParameter("pn_saldo_inicial", OracleDbType.Decimal)).Value = (Decimal.TryParse(sSaldoIncial, out sDecimal) ? sDecimal : 0);
            comando.Parameters.Add(new OracleParameter("pn_saldo_fin_est_cue", OracleDbType.Decimal)).Value = (Decimal.TryParse(sSaldoFinEstCue, out sDecimal) ? sDecimal : 0);
            comando.Parameters.Add(new OracleParameter("pn_tot_cheq_mes_no_cob", OracleDbType.Decimal)).Value = (Decimal.TryParse(sTotalCheqMesNoReg, out sDecimal) ? sDecimal : 0);
            comando.Parameters.Add(new OracleParameter("pn_tot_dep_mes_no_reg", OracleDbType.Decimal)).Value = (Decimal.TryParse(sTotalDepMesNoReg, out sDecimal) ? sDecimal : 0);
            comando.Parameters.Add(new OracleParameter("pn_depositos_reg", OracleDbType.Decimal)).Value = (Decimal.TryParse(sDepositosReg, out sDecimal) ? sDecimal : 0);
            comando.Parameters.Add(new OracleParameter("pn_cheques_cob", OracleDbType.Decimal)).Value = (Decimal.TryParse(sChequesCob, out sDecimal) ? sDecimal : 0);
            comando.Parameters.Add(new OracleParameter("pn_depositos_no_reg", OracleDbType.Decimal)).Value = (Decimal.TryParse(sDepositosNoReg, out sDecimal) ? sDecimal : 0);
            comando.Parameters.Add(new OracleParameter("pn_cheques_no_cob", OracleDbType.Decimal)).Value = (Decimal.TryParse(sChequesNoCobrados, out sDecimal) ? sDecimal : 0);
            comando.Parameters.Add(new OracleParameter("pn_saldo_fin_reg", OracleDbType.Decimal)).Value = (Decimal.TryParse(sSaldoFinReg, out sDecimal) ? sDecimal : 0);
            comando.Parameters.Add(new OracleParameter("pn_valor_conciliado", OracleDbType.Decimal)).Value = (Decimal.TryParse(sValorConciliado, out sDecimal) ? sDecimal : 0); ;
            comando.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 500)).Value = sObservaciones;
            comando.Parameters.Add(new OracleParameter("pn_diferencia", OracleDbType.Decimal)).Value = (Decimal.TryParse(sDiferencia, out sDecimal) ? sDecimal : 0);
            comando.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            comando.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            comando.Parameters.Add(new OracleParameter("pv_codigo_terminal", OracleDbType.NVarchar2, 200)).Value = sCodigoTermial;

            //****INGRESO DEL DETALLE****
            comando.Parameters.Add(new OracleParameter("pd_fecha_comprobante", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIncial).ToString("dd/MM/yyyy")));
            comando.Parameters.Add(new OracleParameter("pv_com_numero", OracleDbType.NVarchar2)).Value = "";
            comando.Parameters.Add(new OracleParameter("pn_mes", OracleDbType.Decimal)).Value = "0";
            comando.Parameters.Add(new OracleParameter("pv_beneficiario", OracleDbType.NVarchar2, 200)).Value = "";
            comando.Parameters.Add(new OracleParameter("pv_com_concepto", OracleDbType.NVarchar2)).Value = "";
            comando.Parameters.Add(new OracleParameter("pv_numero_cheque", OracleDbType.NVarchar2, 200)).Value = "";
            comando.Parameters.Add(new OracleParameter("pn_debito", OracleDbType.Decimal)).Value = (Decimal.TryParse("0", out sDecimal) ? sDecimal : 0);
            comando.Parameters.Add(new OracleParameter("pn_credito", OracleDbType.Decimal)).Value = (Decimal.TryParse("0", out sDecimal) ? sDecimal : 0);
            comando.Parameters.Add(new OracleParameter("pn_saldo", OracleDbType.Decimal)).Value = (Decimal.TryParse("0", out sDecimal) ? sDecimal : 0);
            comando.Parameters.Add(new OracleParameter("pn_numero_linea", OracleDbType.Decimal)).Value = sNumLinea;
            comando.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            comando.Parameters.Add(new OracleParameter("pv_registrado", OracleDbType.NVarchar2)).Value = (Decimal.TryParse("0", out sDecimal) ? sDecimal : 0);

            OracleParameter paramterNumConciliacionCab = comando.Parameters.Add("pn_numero_conciliacion", OracleDbType.Decimal);
            paramterNumConciliacionCab.Direction = ParameterDirection.InputOutput;
            paramterNumConciliacionCab.Value = (Decimal.TryParse(sNumeroConciliacion, out sDecimal) ? sDecimal : 0);

            OracleParameter paramterMensajeCab = comando.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 200);
            paramterMensajeCab.Direction = ParameterDirection.Output;

            OracleParameter paramterERRORCab = comando.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterERRORCab.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(comando, out sError);

            sMensaje = paramterMensajeCab.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterMensajeCab.Value.ToString();
            sPVError = paramterERRORCab.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterERRORCab.Value.ToString();
            sOutNumeroConciliacionBan = paramterNumConciliacionCab.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterNumConciliacionCab.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }


            //**************INGRESO DEL DETALLE***********
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                sInsertCab = "N";

                comando = new OracleCommand();
                comando.Transaction = myTrans;
                comando.Connection = cn;
                comando.CommandText = "PK_CONCILIACION.P_GRABA_CONCILIACION";
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add(new OracleParameter("pv_inserta_cab", OracleDbType.NVarchar2, 200)).Value = sInsertCab;
                comando.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIncial).ToString("dd/MM/yyyy")));
                comando.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));
                comando.Parameters.Add(new OracleParameter("pv_cue_codigo", OracleDbType.NVarchar2, 200)).Value = sCueCodigo;
                comando.Parameters.Add(new OracleParameter("pv_cue_descripcion", OracleDbType.NVarchar2, 200)).Value = sCueDecripcion;
                comando.Parameters.Add(new OracleParameter("pn_saldo_inicial", OracleDbType.Decimal)).Value = (Decimal.TryParse(sSaldoIncial, out sDecimal) ? sDecimal : 0);
                comando.Parameters.Add(new OracleParameter("pn_saldo_fin_est_cue", OracleDbType.Decimal)).Value = (Decimal.TryParse(sSaldoFinEstCue, out sDecimal) ? sDecimal : 0);
                comando.Parameters.Add(new OracleParameter("pn_tot_cheq_mes_no_cob", OracleDbType.Decimal)).Value = (Decimal.TryParse(sTotalCheqMesNoReg, out sDecimal) ? sDecimal : 0);
                comando.Parameters.Add(new OracleParameter("pn_tot_dep_mes_no_reg", OracleDbType.Decimal)).Value = (Decimal.TryParse(sTotalDepMesNoReg, out sDecimal) ? sDecimal : 0);
                comando.Parameters.Add(new OracleParameter("pn_depositos_reg", OracleDbType.Decimal)).Value = (Decimal.TryParse(sDepositosReg, out sDecimal) ? sDecimal : 0);
                comando.Parameters.Add(new OracleParameter("pn_cheques_cob", OracleDbType.Decimal)).Value = (Decimal.TryParse(sChequesCob, out sDecimal) ? sDecimal : 0);
                comando.Parameters.Add(new OracleParameter("pn_depositos_no_reg", OracleDbType.Decimal)).Value = (Decimal.TryParse(sDepositosNoReg, out sDecimal) ? sDecimal : 0);
                comando.Parameters.Add(new OracleParameter("pn_cheques_no_cob", OracleDbType.Decimal)).Value = (Decimal.TryParse(sChequesNoCobrados, out sDecimal) ? sDecimal : 0);
                comando.Parameters.Add(new OracleParameter("pn_saldo_fin_reg", OracleDbType.Decimal)).Value = (Decimal.TryParse(sSaldoFinReg, out sDecimal) ? sDecimal : 0);
                comando.Parameters.Add(new OracleParameter("pn_valor_conciliado", OracleDbType.Decimal)).Value = (Decimal.TryParse(sValorConciliado, out sDecimal) ? sDecimal : 0);
                comando.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 500)).Value = sObservaciones;
                comando.Parameters.Add(new OracleParameter("pn_diferencia", OracleDbType.Decimal)).Value = (Decimal.TryParse(sDiferencia, out sDecimal) ? sDecimal : 0);
                comando.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                comando.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                comando.Parameters.Add(new OracleParameter("pv_codigo_terminal", OracleDbType.NVarchar2, 200)).Value = sCodigoTermial;

                //****INGRESO DEL DETALLE****
                comando.Parameters.Add(new OracleParameter("pd_fecha_comprobante", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(dt.Rows[i]["pd_fecha_comprobante"].ToString()).ToString("dd/MM/yyyy")));
                comando.Parameters.Add(new OracleParameter("pv_com_numero", OracleDbType.NVarchar2)).Value = dt.Rows[i]["pv_com_numero"].ToString();
                comando.Parameters.Add(new OracleParameter("pn_mes", OracleDbType.Decimal)).Value = dt.Rows[i]["pn_mes"].ToString();
                comando.Parameters.Add(new OracleParameter("pv_beneficiario", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["pv_beneficiario"].ToString();
                comando.Parameters.Add(new OracleParameter("pv_com_concepto", OracleDbType.NVarchar2)).Value = dt.Rows[i]["pv_com_concepto"].ToString();
                comando.Parameters.Add(new OracleParameter("pv_numero_cheque", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["pv_numero_cheque"].ToString();
                comando.Parameters.Add(new OracleParameter("pn_debito", OracleDbType.Decimal)).Value = (Decimal.TryParse(dt.Rows[i]["pn_debito"].ToString(), out sDecimal) ? sDecimal : 0);
                comando.Parameters.Add(new OracleParameter("pn_credito", OracleDbType.Decimal)).Value = (Decimal.TryParse(dt.Rows[i]["pn_credito"].ToString(), out sDecimal) ? sDecimal : 0);
                comando.Parameters.Add(new OracleParameter("pn_saldo", OracleDbType.Decimal)).Value = (Decimal.TryParse(dt.Rows[i]["pn_saldo"].ToString(), out sDecimal) ? sDecimal : 0);
                comando.Parameters.Add(new OracleParameter("pn_numero_linea", OracleDbType.Decimal)).Value = sNumLinea;
                comando.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                comando.Parameters.Add(new OracleParameter("pv_registrado", OracleDbType.NVarchar2)).Value = dt.Rows[i]["pv_registrado"].ToString();

                OracleParameter paramterNumConciliacion = comando.Parameters.Add("pn_numero_conciliacion", OracleDbType.Decimal, 200);
                paramterNumConciliacion.Direction = ParameterDirection.InputOutput;
                paramterNumConciliacion.Value = sOutNumeroConciliacionBan;

                OracleParameter paramterMensaje = comando.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 200);
                paramterMensaje.Direction = ParameterDirection.Output;

                OracleParameter paramterERROR = comando.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterERROR.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(comando, out sError);

                sMensaje = paramterMensaje.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterMensaje.Value.ToString();
                sPVError = paramterERROR.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterERROR.Value.ToString();

                //sOutNumeroConciliacionBan = paramterNumConciliacion.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterNumConciliacion.Value.ToString();

                if (!r || sError.Trim().Length !=0 || sPVError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                sNumLinea++;
                
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }

        //***05/10/2017
        //***~/Contabilidad/ConciliacionBancaria.aspx
        public DataSet ListaConciliacionBancaria(string sOpcion,string sNumeroConciliacion,string sCueCodigo, 
                                                 string sCueDescripcion,string sFechaInicial,string sFechaFinal,
                                                 string sCodigoEmpresa,string sCodigoSucursal, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONCILIACION.P_LISTADO_CONCILIACION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_opcion", OracleDbType.NVarchar2, 200)).Value = sOpcion;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_conciliacion", OracleDbType.Decimal)).Value = sNumeroConciliacion;
            myCMD.Parameters.Add(new OracleParameter("pv_cue_codigo", OracleDbType.NVarchar2, 200)).Value = sCueCodigo;
            myCMD.Parameters.Add(new OracleParameter("pv_cue_descripcion", OracleDbType.NVarchar2, 200)).Value = sCueDescripcion;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicio", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;

            myCMD.Parameters.Add("c_conciliacion_cab", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("c_conciliacion_det", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("c_conciliacion_det_ant", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //***10/10/2017
        //***~/Contabilidad/ConciliacionBancaria.aspx
        public DataSet ListaConciliacionNoReg(string sCodigoEmpresa, string sCodigoSucursal, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONCILIACION.P_LISTA_CONCILIACION_NO_REG", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;

            myCMD.Parameters.Add("c_conciliacion", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("c_errores", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }
    }
}
