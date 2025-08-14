using CapaDatosObjetos;
using CapaDeDatos;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace CapaDeDatosHipotecas
{
    public class clsSolicitudHipotecas : clsConectar
    {
        public clsSolicitudHipotecas(objGeneral obj)
            : base(obj)
        { }

        //****Solicitud de Hipotecas
        public DataSet ListaMinutas(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONTROL_HIPOTECAS.P_LST_HIPOTECAS_MINUTAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_MINUTAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        public bool GrabarSolicitudHipoteca(string sNumeroCredito, string sCodigoGrupo, string sCodigoEmpresa, string sCodigoUsuario, 
                                            string sCodigoSucursal, string sCodigoTerminal,
                                            string sEspecificacionMinuta, string sObservaciones, string sPrecioCompraventa,
                                            out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CONTROL_HIPOTECAS.P_GRABAR_SOLI_HIPOTECA", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CREDITO", OracleDbType.Decimal)).Value = sNumeroCredito;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_MINUTA", OracleDbType.Decimal)).Value = sCodigoGrupo;
            myCMD.Parameters.Add(new OracleParameter("PV_ESPECIFICACION_MINUTA", OracleDbType.NVarchar2)).Value = sEspecificacionMinuta;
            myCMD.Parameters.Add(new OracleParameter("PN_PRECIO_COMPRAVENTA", OracleDbType.Decimal)).Value = sPrecioCompraventa.Trim().Length == 0 ? "0" : sPrecioCompraventa;
            myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES_JEFE_AG", OracleDbType.NVarchar2)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("PV_TERMINAL", OracleDbType.NVarchar2)).Value = sCodigoTerminal;                        

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            bool r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Commit();
                cn.Close();
                return r;
            }
        }

        public DataSet ListarBandejaSolicitudes(string sTipoUsuario, string sCodigoUsuario, string sOpcion, string sCodigoMinuta, string sFechaIni, string sFechaFin, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONTROL_HIPOTECAS.P_LST_BANDEJA_SOLI", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_usuario", OracleDbType.Varchar2, 2)).Value = sTipoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_opcion", OracleDbType.Varchar2, 1)).Value = sOpcion;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_minuta", OracleDbType.Decimal)).Value = sCodigoMinuta;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_ini", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIni).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_fin", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFin).ToString("dd/MM/yyyy")));

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_BANDEJA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }
        
        public DataSet ListarDatosTabla(string sCodigoTabla, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_solicitud_credito.P_TIPO_TABLAS_SOLI_CRED", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_tabla", OracleDbType.Decimal)).Value = sCodigoTabla;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_TIPO_TABLA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        public bool ModificarSolicitudHipoteca(string sTipoEstado, string sNumeroCredito, string sCodigoEstado, string sCodigoUsuario, 
                                            string sCodigoGrupo, string sCodigoEmpresa, string sCodigoTerminal, string sObservaciones, string tipoMinuta,
                                            out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CONTROL_HIPOTECAS.P_MODIFICAR_SOLICITUD_HIPOTECA", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_TIPO_ESTADO", OracleDbType.Decimal)).Value = sTipoEstado;
            myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES_JURIDICO", OracleDbType.NVarchar2, 100)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CREDITO", OracleDbType.Decimal)).Value = sNumeroCredito;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_ESTADO", OracleDbType.Decimal)).Value = sCodigoEstado;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_GRUPO", OracleDbType.Decimal)).Value = sCodigoGrupo;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PV_TERMINAL", OracleDbType.NVarchar2, 200)).Value = sCodigoTerminal;
            myCMD.Parameters.Add(new OracleParameter("PN_TIPO_MINUTA", OracleDbType.Decimal)).Value = tipoMinuta;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            bool r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Commit();
                cn.Close();
                return r;
            }
        }

        public DataSet CargarSql(string sql, out string sError)
        {
            OracleCommand myCMD = new OracleCommand(sql, cn);
            myCMD.CommandType = CommandType.Text;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet devuelveCreditos(string sCodEmp, string sCodMoneda, string sCodSocio, string sMCancelados, out string sMensajeria, out string sPv_Error, out string sError)
        {//pagoscredito.aspx
            OracleCommand myCMD = new OracleCommand("PK_CONTROL_HIPOTECAS.p_vercreditos", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("lv_muestra_cancelados", OracleDbType.NVarchar2, 200)).Value = sMCancelados;

            myCMD.Parameters.Add("c_creditos_socio", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Mensajeria", OracleDbType.NVarchar2, 2000);
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 2000);
            paramter2.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            sMensajeria = paramter1.Value.ToString();
            //sPv_Error = paramter2.Value.ToString();
            sPv_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            return dt;
        }

        //--30/11/2021
        //--Hipotecas/HipotecasEliminaSolicitudes.aspx
        public Boolean _eliminaSolicitudes(string sNumeroCredito, string sCodigoUsuario, string sFechaSolicitud, string sNombreMaquina, string sCodigoSucursal, string sObservaciones, string codigoMinuta,
                                           out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CONTROL_HIPOTECAS.P_ELIMINAR_SOLI_HIPO", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CREDITO", OracleDbType.Decimal)).Value = sNumeroCredito;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO_ELIMINA", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_SOLICITUD", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaSolicitud).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("PV_MAQUINA_ELIMINA", OracleDbType.NVarchar2, 200)).Value = sNombreMaquina;
            myCMD.Parameters.Add(new OracleParameter("PN_SUCURSAL_ELIMINA", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES_ELIMINA", OracleDbType.NVarchar2, 500)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_MINUTA", OracleDbType.Decimal)).Value = codigoMinuta;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            bool r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Commit();
                cn.Close();
                return r;
            }
        }
    }
}
