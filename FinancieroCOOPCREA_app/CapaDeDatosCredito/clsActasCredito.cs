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
    public class clsActasCredito : clsConectar
    {
        public clsActasCredito(objGeneral obj)
            : base(obj)
        { }

        // 03/08/2021
        // Impresion de Acta de Creditos
        public DataSet ListaBandejaAnalistas(string sCodEmpresa, string sCodUsuario, string sFechaInicial, string sFechaFinal, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BANDEJA_ANALISTAS.P_BANDEJA_ACTAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add("C_CONS_CRED_APROBADOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("PV_ERROR", OracleDbType.Varchar2).Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            return dt;
        }

        // 03/08/2021
        // Impresion de Acta de Creditos

        public bool GrabaActaAnalistas(DataTable dt, string codEmpresa, string codUsuario, string observacion, string nombrePC, string sFechaActa,
                                       out string sPV_Error, out string sError)
        {
            DataTable dtAux = dt;
            sPV_Error = "";
            sError = "";

            string sNumActaValue = string.Empty;

            cn.Open();
            OracleTransaction trx = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand cmd = new OracleCommand("PK_BANDEJA_ANALISTAS.P_GRABA_ACTA", cn);
            cmd.Transaction = trx;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Int32)).Value = codEmpresa;
            cmd.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Int32)).Value = codUsuario;
            cmd.Parameters.Add(new OracleParameter("pv_primera_vez", OracleDbType.Varchar2)).Value = "S";
            cmd.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.Varchar2)).Value = observacion;
            cmd.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Int32)).Value = "0";
            cmd.Parameters.Add(new OracleParameter("pn_valor_credito", OracleDbType.Decimal)).Value = "0";
            cmd.Parameters.Add(new OracleParameter("pv_estado_cred", OracleDbType.Varchar2)).Value = "0";
            cmd.Parameters.Add(new OracleParameter("pv_codigo_terminal", OracleDbType.Varchar2)).Value = nombrePC;
            cmd.Parameters.Add(new OracleParameter("Pd_fecha_acta", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaActa).ToString("dd/MM/yyyy")));
            
            OracleParameter numActa = cmd.Parameters.Add("pn_numero_acta", OracleDbType.Int32);
            numActa.Direction = ParameterDirection.InputOutput;

            OracleParameter paramterError = cmd.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean trxOk = GrabarActualizarEliminarTransaccion(cmd, out sError);

            sPV_Error = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);
            sNumActaValue = numActa.Value.ToString().ToUpper().Equals("NULL") ? "" : numActa.Value.ToString();

            if (trxOk && sError.Trim().Length == 0 && sPV_Error.Trim().Length == 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    string numCredito = dtAux.Rows[i]["NUMERO_CREDITO"].ToString();
                    string valorCredito = dtAux.Rows[i]["CANT_SOLI"].ToString();
                    string estadoCredito = dtAux.Rows[i]["ESTADO_CRED"].ToString();

                    cmd = new OracleCommand("PK_BANDEJA_ANALISTAS.P_GRABA_ACTA", cn);
                    cmd.Transaction = trx;
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Int32)).Value = codEmpresa;
                    cmd.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Int32)).Value = codUsuario;
                    cmd.Parameters.Add(new OracleParameter("pv_primera_vez", OracleDbType.Varchar2)).Value = "N";
                    cmd.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.Varchar2)).Value = observacion;
                    cmd.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Int32)).Value = numCredito;
                    cmd.Parameters.Add(new OracleParameter("pn_valor_credito", OracleDbType.Decimal)).Value = valorCredito;
                    cmd.Parameters.Add(new OracleParameter("pv_estado_cred", OracleDbType.Varchar2)).Value = estadoCredito;
                    cmd.Parameters.Add(new OracleParameter("pv_codigo_terminal", OracleDbType.Varchar2)).Value = nombrePC;

                    cmd.Parameters.Add(new OracleParameter("Pd_fecha_acta", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaActa).ToString("dd/MM/yyyy")));

                    cmd.Parameters.Add((new OracleParameter("pn_numero_acta", OracleDbType.Int32, sNumActaValue, ParameterDirection.InputOutput)));

                    OracleParameter paramterErrorDet = cmd.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                    paramterErrorDet.Direction = ParameterDirection.Output;

                    trxOk = GrabarActualizarEliminarTransaccion(cmd, out sError);

                    sPV_Error = Convert.ToString(paramterErrorDet.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterErrorDet.Value);
                    if (!trxOk || sError.Trim().Length != 0 || sPV_Error.Trim().Length != 0)
                    {
                        trx.Rollback();
                        cn.Close();
                        return trxOk;
                    }
                }
            }
            else
            {
                trx.Rollback();
                cn.Close();
                return trxOk;
            }

            trx.Commit();
            cn.Close();
            return trxOk;
        }


        //--05/08/2021--
        //--Credito/ImpresionActaCredito.aspx
        public DataSet _listaActas(string sTipoBusqueda, string sCodigoUsuario, string sCodigoRol, string sNumeroActa, string sFechaInicial, string sFechaFinal, string sCabDetalle,
                                   out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BANDEJA_ANALISTAS.P_CONSULTA_ACTAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pv_rol", OracleDbType.NVarchar2)).Value = sCodigoRol;
            myCMD.Parameters.Add(new OracleParameter("Pn_num_act_num_cre", OracleDbType.Decimal)).Value = sNumeroActa;
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pv_cab_detalle", OracleDbType.NVarchar2)).Value = sCabDetalle;

            myCMD.Parameters.Add("C_CONS_CAB_ACTAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CONS_DET_ACTAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //--11/08/2021--
        //--Credito/ImpresionActaCredito.aspx
        public bool GuardarDocumentosFirmados(string sNumeroActa, string sFirma, string sDocumento, string sCodigoRol, string sCodigoEmpresa,
                                              string sCodigoSucursal, string sCodigoAgencia, string sCodigoUsuario, string sNombreMaquina, string sObservaciones,
                                              DataSet ds,string sSecuencial, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_BANDEJA_ANALISTAS.P_GRABA_DOCUMENTOS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_numero_acta", OracleDbType.Decimal)).Value = sNumeroActa;
            myCMD.Parameters.Add(new OracleParameter("pv_firma", OracleDbType.NVarchar2)).Value = sFirma;
            myCMD.Parameters.Add(new OracleParameter("pc_documento", OracleDbType.Clob)).Value = sDocumento;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_rol", OracleDbType.NVarchar2)).Value = sCodigoRol;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2)).Value = sNombreMaquina;
            myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 5000)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("pv_primera_vez", OracleDbType.NVarchar2, 10)).Value = "S";

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            bool r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            if (r && sError.Trim().Length == 0 && sPVError.Trim().Length == 0)
            {
                //--Guarda las actas tecnicas
                for (int i = 0; i < ds.Tables["ACTAS_TECNICAS"].Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_BANDEJA_ANALISTAS.P_GRABAR_ACTAS_TECNICAS";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("pn_numero_acta", OracleDbType.Decimal)).Value = sNumeroActa;
                    myCMD.Parameters.Add(new OracleParameter("pv_firma", OracleDbType.NVarchar2)).Value = sFirma;
                    myCMD.Parameters.Add(new OracleParameter("pc_documento", OracleDbType.Clob)).Value = ds.Tables["ACTAS_TECNICAS"].Rows[i]["documento"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pv_codigo_rol", OracleDbType.NVarchar2)).Value = sCodigoRol;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                    myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = ds.Tables["ACTAS_TECNICAS"].Rows[i]["numero_credito"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pn_id", OracleDbType.Decimal)).Value = sSecuencial;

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


        //--16/09/2021--
        //--Credito/ImpresionActaCredito.aspx
        public Boolean _guardarActas(string sFirma, string sCodigoRol, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia,
                                      string sCodigoUsuario, string sNombreMaquina, string sObservaciones, DataSet ds, string sSecuencial, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            Boolean r = true;
            sPVError = "";
            sError = "";
            string aux = "S";

            for (int i = 0; i < ds.Tables["ACTAS_FIRMAS"].Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_BANDEJA_ANALISTAS.P_GRABA_DOCUMENTOS";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_numero_acta", OracleDbType.Decimal)).Value = ds.Tables["ACTAS_FIRMAS"].Rows[i]["NUMERO_ACTA"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_firma", OracleDbType.NVarchar2)).Value = sFirma;
                myCMD.Parameters.Add(new OracleParameter("pc_documento", OracleDbType.Clob)).Value = ds.Tables["ACTAS_FIRMAS"].Rows[i]["DOCUMENTO"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_rol", OracleDbType.NVarchar2)).Value = sCodigoRol;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2)).Value = sNombreMaquina;
                myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 5000)).Value = sObservaciones;
                myCMD.Parameters.Add(new OracleParameter("pv_primera_vez", OracleDbType.NVarchar2, 10)).Value = aux;
                
                OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                aux = "N";
            }

            //--Guarda las actas tecnicas
            for (int i = 0; i < ds.Tables["ACTAS_TECNICAS"].Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_BANDEJA_ANALISTAS.P_GRABAR_ACTAS_TECNICAS";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_numero_acta", OracleDbType.Decimal)).Value = ds.Tables["ACTAS_TECNICAS"].Rows[i]["numero_acta"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_firma", OracleDbType.NVarchar2)).Value = sFirma;
                myCMD.Parameters.Add(new OracleParameter("pc_documento", OracleDbType.Clob)).Value = ds.Tables["ACTAS_TECNICAS"].Rows[i]["documento"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_rol", OracleDbType.NVarchar2)).Value = sCodigoRol;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = ds.Tables["ACTAS_TECNICAS"].Rows[i]["numero_credito"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_id", OracleDbType.Decimal)).Value = sSecuencial;

                OracleParameter paramterErrorActas = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterErrorActas.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterErrorActas.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorActas.Value.ToString();

                if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }

        //--11/08/2021--
        //--Credito/ImpresionActaCredito.aspx
        public DataSet _DocumentosFirmados(string sNumeroActa,string sCodigoUsuario, string sFirma, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BANDEJA_ANALISTAS.P_CONUSULTA_DOCUMENTOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_numero_acta", OracleDbType.Decimal)).Value = sNumeroActa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_firma", OracleDbType.NVarchar2)).Value = sFirma;

            myCMD.Parameters.Add("C_DOCUMENTOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //--18/08/2021--
        //--Credito/ImpresionActaCredito.aspx
        public DataSet _Firmas(string sCodigoBandeja, string sCodigoUsuario, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BANDEJA_ANALISTAS.P_CERTIFICADOS_FIRMAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_bandeja", OracleDbType.Decimal)).Value = sCodigoBandeja;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            myCMD.Parameters.Add("C_FIRMAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_FDIRECTOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_FGERENTE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //--15/09/2021--
        //--Credito/ImpresionActaCredito.aspx
        public DataSet _actasTecFirmadas(string sTipoBusqueda, string sNumeroActa, string sFirma,string sNumeroCredito, string sCodigoUsuario, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BANDEJA_ANALISTAS.P_CONUSULTA_DOC_ACTAS_TEC", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("Pn_numero_acta", OracleDbType.Decimal)).Value = sNumeroActa;
            myCMD.Parameters.Add(new OracleParameter("pv_firma", OracleDbType.NVarchar2)).Value = sFirma;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = sNumeroCredito;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            
            myCMD.Parameters.Add("C_DOCUMENTOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        public DataSet CargarDatosSql(string sQsl, out string sError)
        {
            OracleCommand myCMD = new OracleCommand(sQsl, cn);
            myCMD.CommandType = CommandType.Text;
            return DevolverDataSet(myCMD, out sError);
        }

        //--11/10/2021--

        //--Credito/SolicitudCredito.aspx
        public Boolean _guardarActasTecnicas(string sNumeroActa, string sFirma,string sDocumento, string sCodigoRol, string sCodigoUsuario, string sNumeroCredito, 
                                             string sSecuencial, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            Boolean r = true;
            sPVError = "";
            sError = "";


            myCMD = new OracleCommand();
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_BANDEJA_ANALISTAS.P_GRABAR_ACTAS_TECNICAS";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_numero_acta", OracleDbType.Decimal)).Value = sNumeroActa;
            myCMD.Parameters.Add(new OracleParameter("pv_firma", OracleDbType.NVarchar2)).Value = sFirma;
            myCMD.Parameters.Add(new OracleParameter("pc_documento", OracleDbType.Clob)).Value = sDocumento;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_rol", OracleDbType.NVarchar2)).Value = sCodigoRol;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = sNumeroCredito;
            myCMD.Parameters.Add(new OracleParameter("pn_id", OracleDbType.Decimal)).Value = sSecuencial;

            OracleParameter paramterErrorActas = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterErrorActas.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramterErrorActas.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorActas.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans.Commit();
                cn.Close();
                return r;
            }
        }
    }
}
