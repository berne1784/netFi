using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatosObjetos;
using CapaDeDatos;
using System.Data;
using Oracle.DataAccess.Types;
using Oracle.DataAccess.Client;

namespace CapaDeDatosContactCenter
{
    //--09/06/2021
    //--Walter Acevedo
    public class clsContactCenter : clsConectar
    {
        public clsContactCenter(objGeneral obj)
           : base(obj)
        { }

        //--09/06/2021
        //--ContactCenter/CCBandejaContacCenter.aspx
        public DataSet _AsignacionContactCenter(out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BANDEJA_COBRANZAS.P_ASIGNA_CONTACT_CENTER", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        //--09/06/2021
        //--ContactCenter/CCBandejaContacCenter.aspx
        public DataSet _ContactCenter(string sCodigoEmpresa, string sCodigoUsuario, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BANDEJA_COBRANZAS.P_CONTAC_CENTER", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            myCMD.Parameters.Add("C_CONTACT_CENTER", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        //--10/06/2021
        //--ContactCenter/CCBandejaContacCenter.aspx
        public DataSet _MensajesSocio(string sCodigoEmpresa, string sCodigoSocio, string sCedula, out string sMensajes, out string sContinua,
                                      out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("P_MUESTRA_MENSAJES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pv_cedula", OracleDbType.NVarchar2)).Value = sCedula;

            OracleParameter paramterMensaje = myCMD.Parameters.Add("Pv_mensajeria", OracleDbType.NVarchar2, 5000);
            paramterMensaje.Direction = ParameterDirection.Output;

            OracleParameter paramterContinua = myCMD.Parameters.Add("Pv_continua", OracleDbType.NVarchar2, 5000);
            paramterContinua.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sMensajes = paramterMensaje.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterMensaje.Value.ToString();

            sContinua = paramterContinua.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterContinua.Value.ToString();

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //--10/06/2021
        //--ContactCenter/CCBandejaContacCenter.aspx
        public DataSet _TipoBandejas(string sCodigoEmpresa, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BANDEJA_COBRANZAS.P_CONS_TIPO_BANDEJAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            myCMD.Parameters.Add("C_BANDEJAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }


        //--14/06/2021
        //--ContactCenter/CCAdministraUsuariosCobranza.aspx
        public DataSet _AdministradUsuariosCobranza(string sCodigoEmpresa, string sOpcion, string sCodigoBandeja, string sCodigoUsuarioBandeja, string sEstado, string sCodigoUsuario,
                                                    out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BANDEJA_COBRANZAS.P_ADMIN_USUARIOS_BANDEJA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pv_opcion", OracleDbType.NVarchar2)).Value = sOpcion;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_bandeja", OracleDbType.Decimal)).Value = sCodigoBandeja;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_user_bandeja", OracleDbType.Decimal)).Value = sCodigoUsuarioBandeja;
            myCMD.Parameters.Add(new OracleParameter("Pv_estado", OracleDbType.NVarchar2)).Value = sEstado;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            myCMD.Parameters.Add("C_USUARIOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //--14/06/2021
        //--ContactCenter/CCAdministraUsuariosCobranza.aspx
        public Boolean _GuardaUsuariosCobranza(string sCodigoEmpresa, string sOpcion, string sCodigoBandeja, string sCodigoUsuarioBandeja, string sEstado, string sCodigoUsuario,
                                               out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_BANDEJA_COBRANZAS.P_ADMIN_USUARIOS_BANDEJA", cn);
            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pv_opcion", OracleDbType.NVarchar2)).Value = sOpcion;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_bandeja", OracleDbType.Decimal)).Value = sCodigoBandeja;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_user_bandeja", OracleDbType.Decimal)).Value = sCodigoUsuarioBandeja;
            myCMD.Parameters.Add(new OracleParameter("Pv_estado", OracleDbType.NVarchar2)).Value = sEstado;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            myCMD.Parameters.Add("C_USUARIOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            if (!r || sPV_Error.Trim().Length != 0 || sError.Trim().Length != 0)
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

        //--15/06/2021
        //--ContactCenter/CCBandejaConbranzas.aspx
        public DataSet _BandejaCobranzas(string sCodigoEmpresa, string sCodigoUsuario, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BANDEJA_COBRANZAS.P_BANDEJA_COBRANZAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            myCMD.Parameters.Add("C_CONTACT_CENTER", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        //--14/07/2021--
        //--Credito/CredAdministradorUsuariosBandeja.aspx
        public DataSet _ListaUsuarioOfiCob(string sCodigoEmpresa, string CodigoSucursal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BANDEJA_COBRANZAS.P_USUARIOS_COBRANZAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Sucursal", OracleDbType.Decimal)).Value = CodigoSucursal;

            myCMD.Parameters.Add("c_usuarios_cobranza", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_codigo_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //--14/07/2021--
        //--Credito/AsignacionOficialCobranzas.aspx
        public Boolean ActualizarOfiCob(DataTable dt, out string sPV_Error, out string sError)
        {
            Boolean r = true;
            sPV_Error = "";
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            sError = "";

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_BANDEJA_COBRANZAS.P_REASIGNA_USUARIO_COBRANZA";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = dt.Rows[i]["Pn_codigo_usuario"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_numero_credito", OracleDbType.Decimal)).Value = dt.Rows[i]["Pn_numero_credito"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_cod_user_cob_nue", OracleDbType.Decimal)).Value = dt.Rows[i]["Pn_cod_user_cob_nue"].ToString();

                OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPV_Error = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

                if (!r || sPV_Error.Trim().Length != 0 || sError.Length != 0)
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

        //--16/07/2021--
        //--Credito/AsignacionOficialCobranza.aspx
        public bool AsignacionMasiva(string sCodigoUsuario, string sCodigoBandeja, string sUsuCobActual, string sUsuCobNuevo, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_BANDEJA_COBRANZAS.P_REASIGNA_USU_COBR_MASIVO", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_bandeja", OracleDbType.Decimal)).Value = sCodigoBandeja;
            myCMD.Parameters.Add(new OracleParameter("pn_usu_cob_actual ", OracleDbType.Decimal)).Value = sUsuCobActual;
            myCMD.Parameters.Add(new OracleParameter("pn_usu_cob_nuevo ", OracleDbType.Decimal)).Value = sUsuCobNuevo;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            bool r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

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
            }
            return r;
        }

        //--06/02/2024--
        //--ContactCenter/CCCargaArchivoPrejudicial.aspx
        public Boolean guardarCargaUsuarioCob(string accion, string observaciones, string estado, string codigoEmpresa, string codigoAgencia, string codigoSucursal,
                                              string codigoUsuario, string nombreMaquina, string sInputCodigoCar, DataTable dt,
                                              out string outCodigoCar, out string sPV_Error, out string sError)
        {
            int aux = 1;
            Boolean r = true;
            sPV_Error = "";
            outCodigoCar = "";
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            sError = "";
            string tipoProducto;

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_BANDEJA_COBRANZAS.P_GUARDA_CARGA_USU_COB";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2, 200)).Value = accion;
                myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 1000)).Value = observaciones;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usu_pre_judi", OracleDbType.Decimal)).Value = dt.Rows[i]["C5"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = dt.Rows[i]["C2"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2, 200)).Value = estado;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = codigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2, 200)).Value = nombreMaquina;
                myCMD.Parameters.Add(new OracleParameter("pn_num_registro", OracleDbType.Decimal)).Value = aux;

                tipoProducto = dt.Rows[i]["C4"].ToString().ToUpper().Equals("TC") ? "TC" : "CRED";

                myCMD.Parameters.Add(new OracleParameter("pv_producto", OracleDbType.NVarchar2)).Value = tipoProducto;

                OracleParameter paramterCodigoCar = myCMD.Parameters.Add("pn_codigo_carga", OracleDbType.Decimal);
                paramterCodigoCar.Direction = ParameterDirection.InputOutput;
                paramterCodigoCar.Value = sInputCodigoCar;

                OracleParameter paramterError = myCMD.Parameters.Add("pv_codigo_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                outCodigoCar = paramterCodigoCar.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCodigoCar.Value.ToString();
                sPV_Error = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

                if (!r || sPV_Error.Trim().Length != 0 || sError.Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                if (aux == 1)
                    sInputCodigoCar = outCodigoCar;

                aux++;
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }


        //--07/02/2024--
        //--Credito/CredAdministradorUsuariosBandeja.aspx
        public DataSet listaCargaUsuCob(string tipoBusqueda, string codigoUsuario, string codigoCarga, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BANDEJA_COBRANZAS.P_BUSCA_CARGA_USU_COB", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2, 200)).Value = tipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_carga", OracleDbType.Decimal)).Value = codigoCarga;

            myCMD.Parameters.Add("C_USU_COB", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_codigo_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //--07/02/2024--
        //--Credito/CredAdministradorUsuariosBandeja.aspx
        public bool asignacionUsuPrejudicial(string codigoCarga, string codigoEmpresa, string codigoSucursal, string codigoAgencia, string codigoUsuario, string nombreMaquina, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_BANDEJA_COBRANZAS.P_ASIGNACION_USU_PREJUDICIAL", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_carga", OracleDbType.Decimal)).Value = codigoCarga;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = codigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2, 200)).Value = nombreMaquina;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_codigo_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            bool r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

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
