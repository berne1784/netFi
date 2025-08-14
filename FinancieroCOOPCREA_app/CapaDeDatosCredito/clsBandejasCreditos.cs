using System;
using System.Collections.Generic;
using System.Data;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatosObjetos;
using CapaDeDatos;

namespace CapaDeDatosCredito
{
    public class clsBandejasCreditos : clsConectar
    {
        private readonly objGeneral credDB;
        public clsBandejasCreditos(objGeneral obj) : base(obj)
        {
            this.credDB = obj;
        }

        //--16/12/20204
        //--/Credito/BandejaCreditos.aspx.cs
        public DataSet listaEstadosBandejas(string codigoBandeja, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BANDEJA_CREDITOS.P_LISTA_ESTADOS_BANDEJA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_codigo_bandeja", OracleDbType.NVarchar2, 200)).Value = codigoBandeja;

            myCMD.Parameters.Add("C_ESTADOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //--16/12/20204
        //--/Credito/Credito/CredBandejaCreditosGerencia.aspx
        public DataSet listaCreditosBandejas(string codigoBandeja,string codigoEmpresa, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BANDEJA_CREDITOS.P_LISTA_CREDITOS_BANDEJAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_codigo_bandeja", OracleDbType.NVarchar2, 200)).Value = codigoBandeja;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;

            myCMD.Parameters.Add("C_CRED_BANDEJAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //--16/12/20204
        //--/Credito/Credito/CredBandejaCreditosGerencia.aspx
        public DataSet observacionesCreditosBandejas(string numeroCredito, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BANDEJA_CREDITOS.P_LISTA_OBS_BANDEJAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = numeroCredito;

            myCMD.Parameters.Add("C_OBSERVACIONES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //--16/12/20204
        //--/Credito/Credito/CredBandejaCreditosGerencia.aspx
        public DataSet listaCreditosAprobados(string tipoBusqueda, string codigoUsuario, string fechaInicial,string fechaFinal, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BANDEJA_CREDITOS.P_LISTA_CREDITOS_APROBADOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2, 200)).Value = tipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaFinal).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add("C_CREDITOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //--16/12/20204
        //--/Credito/Credito/CredBandejaCreditosGerencia.aspx
        public Boolean guardarActas(string accion, string observaciones, string estadoActa, string codigoEmpresa, string codigoAgencia,
                                    string codigoSucursal, string codigoUsuario, string nombreMaquina, string inptuCodigoActa,string inptuCodActaGer, DataTable dt, 
                                    string fechaActa, out string outCodigoActa,out string outCodActaGer, out string sPVError, out string sError)
        {
            int aux = 1;
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_BANDEJA_CREDITOS.P_GUARDA_ACTAS_BAN_CAB", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2, 200)).Value = accion;
            myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 1000)).Value = observaciones;
            myCMD.Parameters.Add(new OracleParameter("pv_estado_acta", OracleDbType.NVarchar2, 200)).Value = estadoActa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = codigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2, 200)).Value = nombreMaquina;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_acta", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaActa).ToString("dd/MM/yyyy")));

            OracleParameter paramtersCodigoActa = myCMD.Parameters.Add("pn_codigo_acta", OracleDbType.Decimal);
            paramtersCodigoActa.Direction = ParameterDirection.InputOutput;
            paramtersCodigoActa.Value = inptuCodigoActa.Length == 0 ? "-1" : inptuCodigoActa;

            OracleParameter paramtersCodActaGer = myCMD.Parameters.Add("pv_codigo_acta_ger", OracleDbType.NVarchar2, 200);
            paramtersCodActaGer.Direction = ParameterDirection.InputOutput;
            paramtersCodActaGer.Value = inptuCodActaGer;

            OracleParameter paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            outCodigoActa = paramtersCodigoActa.Value.ToString().ToUpper().Equals("NULL") ? "" : paramtersCodigoActa.Value.ToString();
            outCodActaGer = paramtersCodActaGer.Value.ToString().ToUpper().Equals("NULL") ? "" : paramtersCodActaGer.Value.ToString();

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (r && sError.Trim().Length == 0 && sPVError.Length == 0)
            {
                if (dt != null)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_BANDEJA_CREDITOS.P_GUARDA_ACTAS_BAN_DET";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2, 200)).Value = accion;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_acta", OracleDbType.Decimal)).Value = outCodigoActa;
                        myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = dt.Rows[i]["NUMERO_CREDITO"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_estado_det", OracleDbType.NVarchar2, 200)).Value = estadoActa;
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

        //--16/12/20204
        //--/Credito/Credito/CredBandejaCreditosGerencia.aspx
        public DataSet busquedaActas(string tipoBusqueda, string fechaInicial, string fechaFinal, string codigoActa, string firma, string firmaCompleta,
                                     out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BANDEJA_CREDITOS.P_BUSCA_ACTAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2, 200)).Value = tipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_acta", OracleDbType.Decimal)).Value = codigoActa;
            myCMD.Parameters.Add(new OracleParameter("pv_firma", OracleDbType.NVarchar2, 200)).Value = firma;
            myCMD.Parameters.Add(new OracleParameter("pv_firma_completa", OracleDbType.NVarchar2, 200)).Value = firmaCompleta;

            myCMD.Parameters.Add("C_ACTAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //--18/12/20204
        //--/Credito/Credito/CredBandejaCreditosGerencia.aspx
        public DataSet buscaCertificadosUsuarios(string codigoUsuario, string codigoSucursal, string firma, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BANDEJA_CREDITOS.P_BUSCA_CERTIFICADO_USUARIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pv_firma", OracleDbType.NVarchar2, 200)).Value = firma;

            myCMD.Parameters.Add("C_CERTIFICADO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //--18/12/20204
        //--/Credito/Credito/CredBandejaCreditosGerencia.aspx
        public DataSet buscaDocumentosFirmados(string codigoActa, string firma, out string outExisteActa, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BANDEJA_CREDITOS.P_BUSCA_DOC_BAN_FIRMADOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_acta", OracleDbType.Decimal)).Value = codigoActa;
            myCMD.Parameters.Add(new OracleParameter("pv_firma", OracleDbType.NVarchar2, 200)).Value = firma;

            OracleParameter paramterExisteAct = myCMD.Parameters.Add("pn_existe_act", OracleDbType.Decimal);
            paramterExisteAct.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_DOCUMENTO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            outExisteActa = Convert.ToString(paramterExisteAct.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterExisteAct.Value);
            sPV_Error = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //--16/12/20204
        //--/Credito/Credito/CredBandejaCreditosGerencia.aspx
        public Boolean guardarActasFirmadas(string accion, string codigoActa, string firma, string documento, string codigoRol, string codigoEmpresa,
                                            string codigoSucursal, string codigoAgencia, string codigoUsuario, string nombreMaquina, string estado,
                                            out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_BANDEJA_CREDITOS.P_GUARDA_ACTAS_BAN_FIRMADAS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2, 200)).Value = accion;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_acta", OracleDbType.Decimal)).Value = codigoActa;
            myCMD.Parameters.Add(new OracleParameter("pv_firma", OracleDbType.NVarchar2, 200)).Value = firma;
            myCMD.Parameters.Add(new OracleParameter("pc_documento", OracleDbType.Clob)).Value = documento;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_rol", OracleDbType.NVarchar2, 200)).Value = codigoRol;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = codigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2, 200)).Value = nombreMaquina;
            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2, 200)).Value = estado;

            OracleParameter paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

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
