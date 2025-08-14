using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
using CapaDatosObjetos;
using CapaDeDatos;

namespace CapaDeDatosContabilidad
{
    public class clsContabilizacionMasiva : clsConectar
    {
        public clsContabilizacionMasiva(objGeneral obj)
            : base(obj)
        { }

        public clsContabilizacionMasiva(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        { }


        //30/09/2024
        //******Contabilidad/ContaGeneracionMasivaComprobantes.aspx
        public Boolean guardarContaMasiva(string accion, string tipoDocCodigo, string fecha, string comConcepto, string estado, string codigoEmpresa, 
                                          string codigoAgencia, string codigoSucursal, string codigoUsuario, string nombreMaquina, string inputCodigoContaMasiva,
                                          DataTable dt, out string outCodigoContaMasiva, out string sPVError, out string sError)
        {
            int aux = 1;
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CONTABILIZACION_MASIVA.P_GUARDA_CAB_CONTA_MASIVA", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2, 200)).Value = accion;
            myCMD.Parameters.Add(new OracleParameter("pn_tip_doc_codigo", OracleDbType.Decimal)).Value = tipoDocCodigo;
            myCMD.Parameters.Add(new OracleParameter("pd_com_fecha", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fecha).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pv_com_concepto", OracleDbType.NVarchar2, 1000)).Value = comConcepto;
            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2, 200)).Value = estado;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = codigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2, 200)).Value = nombreMaquina;

            OracleParameter paramtersCodigoContaMasiva = myCMD.Parameters.Add("pn_codigo_conta_masiva", OracleDbType.Decimal);
            paramtersCodigoContaMasiva.Direction = ParameterDirection.InputOutput;
            paramtersCodigoContaMasiva.Value = inputCodigoContaMasiva.Length == 0 ? "-1" : inputCodigoContaMasiva;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            outCodigoContaMasiva = paramtersCodigoContaMasiva.Value.ToString().ToUpper().Equals("NULL") ? "" : paramtersCodigoContaMasiva.Value.ToString();
            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            if (r && sError.Trim().Length == 0 && sPVError.Length == 0)
            {
                if (dt != null)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_CONTABILIZACION_MASIVA.P_GUARDA_DET_CONTA_MASIVA";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_conta_masiva", OracleDbType.Decimal)).Value = outCodigoContaMasiva;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = dt.Rows[i]["C1"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_cue_codigo", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["C2"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_com_concepto", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["C3"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_com_cred_deb", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["C4"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_com_valor", OracleDbType.Decimal)).Value = dt.Rows[i]["C5"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_registro", OracleDbType.Decimal)).Value = aux;

                        OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                        paramter3.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans1.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux++;
                    }
                }
            }
            else
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }

            myTrans1.Commit();
            cn.Close();
            return r;
        }

        //01/10/2024
        //******Contabilidad/ContaGeneracionMasivaComprobantes.aspx
        public DataSet buquedaCargaMasiva(string tipoBusqueda, string codigoContaMasiva, string fechaIncial, string fechaFinal, string estado, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONTABILIZACION_MASIVA.P_BUSCA_CARGA_MASIVA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2, 200)).Value = tipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_conta_masiva", OracleDbType.Decimal)).Value = codigoContaMasiva;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaIncial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2, 200)).Value = estado;

            OracleParameter parameter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }


        //01/10/2024
        //******Contabilidad/ContaGeneracionMasivaComprobantes.aspx
        public Boolean generaContaMasiva(string codigoCargaMasiva, string codigoUsuario, string perCodigo, string codigoEmpresa, string codigoAgencia,
                                         string codigoSucursal, string nombreMaquina, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CONTABILIZACION_MASIVA.P_GENERA_COMPROBANTES_MASIVO", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_conta_masiva", OracleDbType.Decimal)).Value = codigoCargaMasiva;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_per_codigo", OracleDbType.Decimal)).Value = perCodigo;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = codigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2, 200)).Value = nombreMaquina;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            if (r && sError.Trim().Length == 0 && sPVError.Length == 0)
            {
                myTrans1.Commit();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
        }
    }
}
