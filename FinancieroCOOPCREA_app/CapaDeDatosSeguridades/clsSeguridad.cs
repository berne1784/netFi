using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CapaDatosObjetos;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
using CapaDeDatos;
using System.Data;

namespace CapaDeDatosSeguridades
{
    public class clsSeguridad : clsConectar
    {
        public clsSeguridad(objGeneral obj)
            : base(obj)
        { }

        //23/11/2015
        //*******************Seguridades/UsuariosSistema.aspx
        public DataSet CargarUsuariosBaseDatos(out string sError, out string sPvError)
        {
            OracleCommand myCMD = new OracleCommand("PK_USUARIOS_SISTEMA.P_LISTA_USUARIOS_BASE", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_USUARIOSBD", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }


        //23/11/2015
        //*******************Seguridades/UsuariosSistema.aspx
        public DataSet CargarListadoUsuarios(string sCodEmpresa, out string sError, out string sPvError)
        {
            OracleCommand myCMD = new OracleCommand("PK_USUARIOS_SISTEMA.P_LISTA_USUARIOS_SISTEMA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;

            myCMD.Parameters.Add("C_USUARIOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //24/11/2015
        //*******************Seguridades/UsuariosSistema.aspx
        public Boolean GuardarEliminarUsuariosSistema(string sCodigoUsuarioSession, string sCodUsuario, string sApeUsuario, string sNomUsuario, string sCedUsuario,
                                                      string sDirUsuario, string sTelfUsuario, string sCargoUsuario, string sFechaExpira, string sCodEmpresa,
                                                      string sEmail, string sCodUsuarioBD, string sCodigoInstitucion, string sCodigoCargo, string sCodigoDepartamento, string scodigosucursal, string sAccion,
                                                      string sUsuarioDirectorioActivo, out string sMensaje, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_USUARIOS_SISTEMA.P_MANT_USUARIOS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_usuario_sesion", OracleDbType.Decimal)).Value = sCodigoUsuarioSession;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pv_usu_apellidos", OracleDbType.NVarchar2, 200)).Value = sApeUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pv_usu_nombres", OracleDbType.NVarchar2, 200)).Value = sNomUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pv_usu_cedula", OracleDbType.NVarchar2, 200)).Value = sCedUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pv_usu_direccion", OracleDbType.NVarchar2, 200)).Value = sDirUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pv_usu_telefono", OracleDbType.NVarchar2, 200)).Value = sTelfUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pv_usu_cargo", OracleDbType.NVarchar2, 200)).Value = sCargoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pd_usu_fecha_expiracion", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaExpira).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pv_email", OracleDbType.NVarchar2, 200)).Value = sEmail;
            myCMD.Parameters.Add(new OracleParameter("Pv_codigo_usuario_bd", OracleDbType.NVarchar2, 200)).Value = sCodUsuarioBD;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_ins", OracleDbType.Decimal)).Value = sCodigoInstitucion;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_cargo", OracleDbType.Decimal)).Value = sCodigoCargo;
            myCMD.Parameters.Add(new OracleParameter("Pv_codigo_dep", OracleDbType.NVarchar2, 200)).Value = sCodigoDepartamento;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = scodigosucursal;

            myCMD.Parameters.Add(new OracleParameter("PV_ACCION", OracleDbType.NVarchar2, 200)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("pv_user_directorio_activo", OracleDbType.NVarchar2, 200)).Value = sUsuarioDirectorioActivo;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sMensaje = Convert.ToString(paramter1.Value);
            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Commit();
            }
            return r;
        }

        //24/11/2015
        //*******************Seguridades/UsuariosSistema.aspx
        public Boolean ActivarUsuarios(string sCodUsuario, string sCodEmpresa, out string sMensaje, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_USUARIOS_SISTEMA.P_ACTIVA_USUARIOS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmpresa;

            OracleParameter paramter1 = myCMD.Parameters.Add("LV_MENSAJE", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sMensaje = Convert.ToString(paramter1.Value);
            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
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

        //25/11/2015
        //*******************Seguridades/UsuariosBD.aspx
        public DataSet ListarUsuariosBD(out string sError, out string sPvError)
        {
            OracleCommand myCMD = new OracleCommand("PK_USUARIOS_SISTEMA.P_LISTA_USUARIOS_BASE", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_USUARIOSBD", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter2.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        //25/11/2015
        //*******************Seguridades/UsuariosBD.aspx
        public Boolean GuardarUsuariosBD(string sCodigoUsuairoSession, string sCodUsuairo, string sApellido, string sNombre, string sClave, string sAccion, out string sMensaje, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_USUARIOS_SISTEMA.P_MANT_USUARIOS_BD", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_usuario_sesion", OracleDbType.NVarchar2, 200)).Value = sCodigoUsuairoSession;
            myCMD.Parameters.Add(new OracleParameter("Pv_codigo_usuario", OracleDbType.NVarchar2, 200)).Value = sCodUsuairo;
            myCMD.Parameters.Add(new OracleParameter("Pv_usu_apellidos", OracleDbType.NVarchar2, 200)).Value = sApellido;
            myCMD.Parameters.Add(new OracleParameter("Pv_usu_nombres", OracleDbType.NVarchar2, 200)).Value = sNombre;
            myCMD.Parameters.Add(new OracleParameter("Pv_clave", OracleDbType.NVarchar2, 500)).Value = sClave;
            myCMD.Parameters.Add(new OracleParameter("PV_ACCION", OracleDbType.NVarchar2, 200)).Value = sAccion;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sMensaje = Convert.ToString(paramter1.Value);
            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Commit();
            }
            return r;
        }


        //24/12/2015
        //*******************Seguridades/UsuariosSistema.aspx
        public Boolean ResetearClave(string sCodUsuairo, string sCodEmpresa, out string sMensaje, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_USUARIOS_SISTEMA.P_RESETEA_CLAVE", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodUsuairo;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmpresa;


            OracleParameter paramter1 = myCMD.Parameters.Add("LV_MENSAJE", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sMensaje = Convert.ToString(paramter1.Value);
            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Commit();
            }
            return r;
        }

        //31/03/2016
        //************************Seguridades/UsuariosPermisos.aspx
        public DataSet CargarDatosSucursal(out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRA_PERMISOS.P_CONSULTA_AGENCIAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        //31/03/2016
        //********************************Seguridades/UsuariosPermiso.aspx
        public Boolean GrabarRolesUsuario(string sAccion, string sCodigoUsuarioSesion, string sCodUsuario, string sCodEmpresa, string sCodAgencia,
                                          string sCodSucursal, string sCodSucursal_ant, string sCodRol, string sDescripcion, string sUsuRolDiaLunes, string sUsuRolDiaMartes,
                                          string sUsuRolDiaMiercoles, string sUsuRolDiaJueves, string sUsuRolDiaViernes, string sUsuRolDiaSabado,
                                          string sUsuRolDiaDomingo, out string Mensaje, out string sPvError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRA_PERMISOS.P_ASIGNA_ROLES_USUARIO", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter0 = myCMD.Parameters.Add("PV_ACCION", OracleDbType.NVarchar2, 200);
            paramter0.Direction = ParameterDirection.InputOutput;
            paramter0.Value = sAccion;

            myCMD.Parameters.Add(new OracleParameter("PN_USUARIO_SESION", OracleDbType.Decimal)).Value = sCodigoUsuarioSesion;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_AGENCIA", OracleDbType.Decimal)).Value = sCodAgencia;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = sCodSucursal;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL_ANT", OracleDbType.Decimal)).Value = sCodSucursal_ant;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_ROL", OracleDbType.NVarchar2, 200)).Value = sCodRol;
            myCMD.Parameters.Add(new OracleParameter("PV_DESCRIPCION", OracleDbType.NVarchar2, 200)).Value = sDescripcion;
            myCMD.Parameters.Add(new OracleParameter("PV_USU_ROL_DIA_LUNES", OracleDbType.NVarchar2, 200)).Value = sUsuRolDiaLunes;
            myCMD.Parameters.Add(new OracleParameter("PV_USU_ROL_DIA_MARTES", OracleDbType.NVarchar2, 200)).Value = sUsuRolDiaMartes;
            myCMD.Parameters.Add(new OracleParameter("PV_USU_ROL_DIA_MIERCOLES", OracleDbType.NVarchar2, 200)).Value = sUsuRolDiaMiercoles;
            myCMD.Parameters.Add(new OracleParameter("PV_USU_ROL_DIA_JUEVES", OracleDbType.NVarchar2, 200)).Value = sUsuRolDiaJueves;
            myCMD.Parameters.Add(new OracleParameter("PV_USU_ROL_DIA_VIERNES", OracleDbType.NVarchar2, 200)).Value = sUsuRolDiaViernes;
            myCMD.Parameters.Add(new OracleParameter("PV_USU_ROL_DIA_SABADO", OracleDbType.NVarchar2, 200)).Value = sUsuRolDiaSabado;
            myCMD.Parameters.Add(new OracleParameter("PV_USU_ROL_DIA_DOMINGO", OracleDbType.NVarchar2, 200)).Value = sUsuRolDiaDomingo;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            Mensaje = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPvError.Trim().Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Commit();
            }
            return r;
        }

        //31/03/2016
        //********************************Seguridades/UsuariosPermiso.aspx
        public DataSet ConsultarROLUsuarios(string sCodUsuario, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRA_PERMISOS.P_CONSULTA_ROLES_ASIGNA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;


            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodUsuario;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        //01/04/2016
        //********************************Seguridades/UsuariosPermiso.aspx
        public DataSet Roles(out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRA_PERMISOS.P_CONSULTA_ROLES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }


        //01/04/2016
        //********************************Seguridades/UsuariosPermiso.aspx
        public DataSet ListarMonedas(out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRA_PERMISOS.P_CONSULTA_MONEDAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        //01/04/2016
        //********************************Seguridades/UsuariosPermiso.aspx
        public DataSet ListarProductos(string sMoneda, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRA_PERMISOS.P_CONSULTA_PRODUCTOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_MONEDA", OracleDbType.Decimal)).Value = sMoneda;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        //01/04/2016
        //********************************Seguridades/UsuariosPermiso.aspx
        public DataSet ListarTransacciones(string sMoneda, string sCodActFinan, string sCodProd, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRA_PERMISOS.P_CONSULTA_TRANSACCION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_MONEDA", OracleDbType.Decimal)).Value = sMoneda;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_ACT_FINANCIERA", OracleDbType.Decimal)).Value = sCodActFinan;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PRODUCTO", OracleDbType.Decimal)).Value = sCodProd;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        //04/04/2016
        //**********************Seguridades/UsuariosPermisos.aspx********
        public DataSet ListarTrancciones(string sMoneda, string sActFinan, string sCodProducto, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRA_PERMISOS.P_CONSULTA_TRANSACCION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_MONEDA", OracleDbType.Decimal)).Value = sMoneda;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_ACT_FINANCIERA", OracleDbType.Decimal)).Value = sActFinan;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PRODUCTO", OracleDbType.Decimal)).Value = sCodProducto;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.ToString();

            return dt;
        }

        //04/04/2016
        //**********************Seguridades/UsuariosPermisos.aspx
        public DataSet ListarConceptos(string sMoneda, string sActFinan, string sCodProducto, string sCodTransa, string sCodUsuario, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRA_PERMISOS.P_CONSULTA_TRANSA_CONCEPTO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_MONEDA", OracleDbType.Decimal)).Value = sMoneda;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_ACT_FINANCIERA", OracleDbType.Decimal)).Value = sActFinan;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PRODUCTO", OracleDbType.Decimal)).Value = sCodProducto;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_TRANSA", OracleDbType.Decimal)).Value = sCodTransa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodUsuario;
            //
            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.ToString();

            return dt;
        }

        //04/04/2016
        //**********************Seguridades/UsuariosPermisos.aspx
        public DataSet ListarTransaccioneAsignadas(string sCodUsuario, string sMoneda, string sActFinan, string sCodProducto, string sCodTransa, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRA_PERMISOS.P_CONSULTA_TRANSA_ASIGNADAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_MONEDA", OracleDbType.Decimal)).Value = sMoneda;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_ACT_FINANCIERA", OracleDbType.Decimal)).Value = sActFinan;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PRODUCTO", OracleDbType.Decimal)).Value = sCodProducto;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_TRASACCION", OracleDbType.Decimal)).Value = sCodTransa;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.ToString();

            return dt;
        }


        //04/04/2016
        //********************************Seguridades/UsuariosPermiso.aspx
        public Boolean GrabarAsigTransa(string sAccion, string sCodigoUsuarioSesion, string sCodEmpresa, string sMoneda, string sCodProducto, string sActFinan,
                                        string sCodTransa, string sCodConcepto, string sTipCli, string sCodUsuario, out string Mensaje,
                                        out string sPvError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRA_PERMISOS.P_ASIGNA_TRANSA", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter0 = myCMD.Parameters.Add("PV_ACCION", OracleDbType.NVarchar2, 200);
            paramter0.Direction = ParameterDirection.InputOutput;
            paramter0.Value = sAccion;

            myCMD.Parameters.Add(new OracleParameter("PN_USUARIO_SESION", OracleDbType.Decimal)).Value = sCodigoUsuarioSesion;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_MONEDA", OracleDbType.Decimal)).Value = sMoneda;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PRODUCTO", OracleDbType.Decimal)).Value = sCodProducto;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_ACT_FINANCIERA", OracleDbType.Decimal)).Value = sActFinan;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_TRANSACCION", OracleDbType.Decimal)).Value = sCodTransa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_CONCEPTO", OracleDbType.Decimal)).Value = sCodConcepto;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_TIPO_CLI", OracleDbType.Decimal)).Value = sTipCli;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodUsuario;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            Mensaje = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPvError.Trim().Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Commit();
            }
            return r;
        }

        //14/04/2016
        //********************************Seguridades/UsuariosPermiso.aspx
        public DataSet ListarOtrasTranacc(string sMoneda, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRA_PERMISOS.P_CONS_OTRAS_TRANSACC", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_MONEDA", OracleDbType.Decimal)).Value = sMoneda;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        //15/04/2016
        //********************************Seguridades/UsuariosPermiso.aspx
        public DataSet ListarOtrConcepto(string sMoneda, string sCodOtrTransa, string sCodUsuario, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRA_PERMISOS.P_CONS_OTRAS_TRANSA_CONCEP", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_MONEDA", OracleDbType.Decimal)).Value = sMoneda;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_OT_TRANSACCION", OracleDbType.Decimal)).Value = sCodOtrTransa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodUsuario;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        //15/04/2016
        //********************************Seguridades/UsuariosPermiso.aspx
        public DataSet ListarOtrAsignadas(string sCodEmpresa, string sMoneda, string sCodUsuario, string sCodOtrTransa, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRA_PERMISOS.P_CONS_OTRAS_TRANSA_ASIGNA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_MONEDA", OracleDbType.Decimal)).Value = sMoneda;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_OT_TRANSACCION", OracleDbType.Decimal)).Value = sCodOtrTransa;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        //04/04/2016
        //********************************Seguridades/UsuariosPermiso.aspx
        public Boolean GrabarAsigOTRTransa(string sAccion, string sCodigoUsuarioSession, string sCodEmpresa, string sMoneda, string sCodOtrTransa, string sCodOtrConcep,
                                           string sCodUsuario, out string Mensaje, out string sPvError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRA_PERMISOS.P_ASIGNA_OTRAS_TRANSA", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter0 = myCMD.Parameters.Add("PV_ACCION", OracleDbType.NVarchar2, 200);
            paramter0.Direction = ParameterDirection.InputOutput;
            paramter0.Value = sAccion;

            myCMD.Parameters.Add(new OracleParameter("PN_USUARIO_SESION", OracleDbType.Decimal)).Value = sCodigoUsuarioSession;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_MONEDA", OracleDbType.Decimal)).Value = sMoneda;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_OT_TRANSACCION", OracleDbType.Decimal)).Value = sCodOtrTransa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_CONCEPTO_OT", OracleDbType.Decimal)).Value = sCodOtrConcep;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodUsuario;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            Mensaje = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPvError.Trim().Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Commit();
            }
            return r;
        }

        //09/05/2016
        //********************************************Seguridades/MantenimientoRoles.aspx
        public DataSet CargarListaROLES(out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRA_PERMISOS.P_CONSULTA_ROLES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        //09/05/2016
        //********************************************Seguridades/MantenimientoRoles.aspx
        public DataSet CargarListaMODULOS(out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRA_PERMISOS.P_CONSULTA_MODULOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }


        //09/05/2016
        //********************************Seguridades/MantenimientoRoles.aspx
        public Boolean GrabarMantRoles(string sAccion, string sCodigoUsuario, string sCodEmpresa, string sCodRol, string sDesRol, string sAbreviatura, string sOpciones, string sFechaIni,
                                           string sFechaFin, string sCodMod, string sHoraIni, string sHoraFin, out string Mensaje, out string sPvError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRA_PERMISOS.P_MANT_ROLES", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter0 = myCMD.Parameters.Add("PV_ACCION", OracleDbType.NVarchar2, 200);
            paramter0.Direction = ParameterDirection.InputOutput;
            paramter0.Value = sAccion;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_rol", OracleDbType.NVarchar2, 200)).Value = sCodRol;
            myCMD.Parameters.Add(new OracleParameter("pv_descripcion", OracleDbType.NVarchar2, 200)).Value = sDesRol;
            myCMD.Parameters.Add(new OracleParameter("pv_abreviatura", OracleDbType.NVarchar2, 200)).Value = sAbreviatura;
            myCMD.Parameters.Add(new OracleParameter("pv_todas_las_opciones", OracleDbType.NVarchar2, 200)).Value = sOpciones;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIni).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFin).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_modulo", OracleDbType.Decimal)).Value = sCodMod;
            myCMD.Parameters.Add(new OracleParameter("pv_hora_inicial", OracleDbType.NVarchar2, 200)).Value = sHoraIni;
            myCMD.Parameters.Add(new OracleParameter("pv_hora_final", OracleDbType.NVarchar2, 200)).Value = sHoraFin;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            Mensaje = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPvError.Trim().Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Commit();
            }
            return r;
        }


        //10/05/2016
        //********************************************Seguridades/MantenimientoRoles.aspx
        public DataSet CargarListaOpcionesSistema(string sCodRol, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRA_PERMISOS.P_CONSULTA_OPCIONES_SISTEMA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_ROL", OracleDbType.NVarchar2, 200)).Value = sCodRol;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        //10/05/2016
        //********************************************Seguridades/MantenimientoRoles.aspx
        public DataSet CargarListaOpcionesRol(string sCodRol, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRA_PERMISOS.P_CONSULTA_OPCIONES_ROL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_ROL", OracleDbType.NVarchar2, 200)).Value = sCodRol;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        //11/05/2016
        //***************************************Seguridades/Mantenimiento.aspx
        public Boolean GrabarRolOpciones(string sAccion, string sCodigoUsuario, string sCodEmpresa, string sCodRol, string sCodOpcion, string sTienePermiso,
                                         out string Mensaje, out string sPvError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRA_PERMISOS.P_ASIGNA_OPCIONES_ROL", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter0 = myCMD.Parameters.Add("PV_ACCION", OracleDbType.NVarchar2, 200);
            paramter0.Direction = ParameterDirection.InputOutput;
            paramter0.Value = sAccion;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_ROL", OracleDbType.NVarchar2, 200)).Value = sCodRol;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_OPCION", OracleDbType.NVarchar2, 200)).Value = sCodOpcion;
            myCMD.Parameters.Add(new OracleParameter("PV_TIENE_PERMISO", OracleDbType.NVarchar2, 200)).Value = sTienePermiso;


            OracleParameter paramter1 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            Mensaje = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPvError.Trim().Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Commit();
            }
            return r;
        }

        //06/10/2016
        //********************************************Seguridades/MantenimientoRolesTransa.aspx
        public DataSet ListaConceptosTransa(string sCodMoneda, string sCodActFinan, string sCodProd, string sCodTransa, string sCodRol, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRA_PERMISOS.P_CONSULTA_TRANSA_CONCEPTO_ROL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_MONEDA", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_ACT_FINANCIERA", OracleDbType.Decimal)).Value = sCodActFinan;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PRODUCTO", OracleDbType.Decimal)).Value = sCodProd;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_TRANSA", OracleDbType.Decimal)).Value = sCodTransa;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_ROL", OracleDbType.NVarchar2, 200)).Value = sCodRol;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        //07/10/2016
        //********************************************Seguridades/MantenimientoRolesTransa.aspx
        public DataSet ListaConceptosOTRTransa(string sCodMoneda, string sCodOTRTransa, string sCodRol, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRA_PERMISOS.P_CONS_OTRAS_TRANSA_CONCEP_ROL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_MONEDA", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_OT_TRANSACCION", OracleDbType.Decimal)).Value = sCodOTRTransa;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_ROL", OracleDbType.NVarchar2, 200)).Value = sCodRol;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        //06/10/2016
        //********************************************Seguridades/MantenimientoRolesTransa.aspx
        public DataSet ListaRolTransaAsig(string sCodRol, string sCodMoneda, string sCodActFinan, string sCodProd, string sCodTransa, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRA_PERMISOS.P_CONSULTA_ROL_TRANSA_ASIG", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_ROL", OracleDbType.NVarchar2, 200)).Value = sCodRol;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_MONEDA", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_ACT_FINANCIERA", OracleDbType.Decimal)).Value = sCodActFinan;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PRODUCTO", OracleDbType.Decimal)).Value = sCodProd;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_TRASACCION", OracleDbType.Decimal)).Value = sCodTransa;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        //07/10/2016
        //********************************************Seguridades/MantenimientoRolesTransa.aspx
        public DataSet ListaRolotrTransaAsig(string sCodRol, string sCodMoneda, string sCodOtrTransa, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRA_PERMISOS.P_CONSULTA_ROL_OTR_TRANSA_ASIG", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_ROL", OracleDbType.NVarchar2, 200)).Value = sCodRol;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_MONEDA", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_OTR_TRASACCION", OracleDbType.Decimal)).Value = sCodOtrTransa;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }



        //07/10/2016
        //********************************************Seguridades/MantenimientoRolesTransa.aspx
        public Boolean GrabarRolTransacciones(string sAccion, string sCodigoUsuarioSesion, string sCodEmpresa, string sCodMoneda, string sCodProducto, string sCodActFinan,
                                              string sCodTransa, string sCodConcepto, string sCodTipCli, string sCodRol, out string Mensaje, out string sPvError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRA_PERMISOS.P_MANT_ROLES_TRANSA", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_ACCION", OracleDbType.NVarchar2, 200)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("PN_USUARIO_SESION", OracleDbType.Decimal)).Value = sCodigoUsuarioSesion;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_MONEDA", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PRODUCTO", OracleDbType.Decimal)).Value = sCodProducto;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_ACT_FINANCIERA", OracleDbType.Decimal)).Value = sCodActFinan;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_TRANSACCION", OracleDbType.Decimal)).Value = sCodTransa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_CONCEPTO", OracleDbType.Decimal)).Value = sCodConcepto;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_TIPO_CLI", OracleDbType.Decimal)).Value = sCodTipCli;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_ROL", OracleDbType.NVarchar2, 200)).Value = sCodRol;


            OracleParameter paramter1 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            Mensaje = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPvError.Trim().Length != 0)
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

        //****02/01/2018
        //********************************************Seguridades/UsuariosPermisosCampos.aspx
        public Boolean GrabarUsuariosCampos(string sSolicitud, string sCodigoUsuarioSesion, string sCodigoUsuario, string sCodigoOpcion, string sNuevo, string sBuscar,
                                            string sGrabar, string sEliminar, string sEditar, string sImprimir, string sHabilitar,
                                            string sModificaCausalVinculacion, out string Mensaje, out string sPvError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRA_PERMISOS.P_GUARDA_USUARIOS_PERMISOS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_solicitud", OracleDbType.NVarchar2, 200)).Value = sSolicitud;
            myCMD.Parameters.Add(new OracleParameter("pn_usuario_sesion", OracleDbType.Decimal)).Value = sCodigoUsuarioSesion;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_opcion", OracleDbType.NVarchar2, 200)).Value = sCodigoOpcion;
            myCMD.Parameters.Add(new OracleParameter("pv_nuevo", OracleDbType.NVarchar2, 200)).Value = sNuevo;
            myCMD.Parameters.Add(new OracleParameter("pv_buscar", OracleDbType.NVarchar2, 200)).Value = sBuscar;
            myCMD.Parameters.Add(new OracleParameter("pv_grabar", OracleDbType.NVarchar2, 200)).Value = sGrabar;
            myCMD.Parameters.Add(new OracleParameter("pv_eliminar", OracleDbType.NVarchar2, 200)).Value = sEliminar;
            myCMD.Parameters.Add(new OracleParameter("pv_editar", OracleDbType.NVarchar2, 200)).Value = sEditar;
            myCMD.Parameters.Add(new OracleParameter("pv_imprimir", OracleDbType.NVarchar2, 200)).Value = sImprimir;
            myCMD.Parameters.Add(new OracleParameter("pv_habilitar", OracleDbType.NVarchar2, 200)).Value = sHabilitar;
            myCMD.Parameters.Add(new OracleParameter("pv_mod_causal_vin", OracleDbType.NVarchar2, 200)).Value = sModificaCausalVinculacion;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            Mensaje = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPvError.Trim().Length != 0)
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

        //****02/01/2018
        //********************************************Seguridades/UsuariosPermisosCampos.aspx
        public DataSet ListaUsuariosPermisosCampos(string sCodigoUsuario, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRA_PERMISOS.P_LISTA_USUARIOS_PERMISOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_LISTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        //****02/01/2018
        //********************************************ingresosocios.aspx
        public DataSet ConsultaUsuariosPermisos(string sCodigoUsuario, string sCodigoOpcion, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRA_PERMISOS.P_CONSULTA_USUARIOS_PERMISOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_opcion", OracleDbType.NVarchar2, 200)).Value = sCodigoOpcion;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }
        public Boolean GrabarRolesCampos(string sSolicitud, string sCodigoUsuarioSesion, string sCodigoRol, string sCodigoOpcion, string sNuevo, string sBuscar,
                                         string sGrabar, string sEliminar, string sEditar, string sImprimir, string sHabilitar,
                                         string sModificaCausalVinculacion, out string Mensaje, out string sPvError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRA_PERMISOS.P_GUARDA_ROLES_PERMISOS_CAMPOS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_solicitud", OracleDbType.NVarchar2, 200)).Value = sSolicitud;
            myCMD.Parameters.Add(new OracleParameter("pn_usuario_sesion", OracleDbType.Decimal)).Value = sCodigoUsuarioSesion;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_rol", OracleDbType.NVarchar2, 200)).Value = sCodigoRol;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_opcion", OracleDbType.NVarchar2, 200)).Value = sCodigoOpcion;
            myCMD.Parameters.Add(new OracleParameter("pv_nuevo", OracleDbType.NVarchar2, 200)).Value = sNuevo;
            myCMD.Parameters.Add(new OracleParameter("pv_buscar", OracleDbType.NVarchar2, 200)).Value = sBuscar;
            myCMD.Parameters.Add(new OracleParameter("pv_grabar", OracleDbType.NVarchar2, 200)).Value = sGrabar;
            myCMD.Parameters.Add(new OracleParameter("pv_eliminar", OracleDbType.NVarchar2, 200)).Value = sEliminar;
            myCMD.Parameters.Add(new OracleParameter("pv_editar", OracleDbType.NVarchar2, 200)).Value = sEditar;
            myCMD.Parameters.Add(new OracleParameter("pv_imprimir", OracleDbType.NVarchar2, 200)).Value = sImprimir;
            myCMD.Parameters.Add(new OracleParameter("pv_habilitar", OracleDbType.NVarchar2, 200)).Value = sHabilitar;
            myCMD.Parameters.Add(new OracleParameter("pv_mod_causal_vin", OracleDbType.NVarchar2, 200)).Value = sModificaCausalVinculacion;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            Mensaje = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPvError.Trim().Length != 0)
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

        public DataSet ListaRolesPermisosCampos(string sCodigoRol, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRA_PERMISOS.P_LISTA_ROLES_PERMISOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_rol", OracleDbType.NVarchar2, 200)).Value = sCodigoRol;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_LISTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        public Boolean GrabarCamposCopiar(string sAccion, string sCodigoUsuarioSesion, string sCodigoUsuarioIni, string sCodigoUsuarioFin,
                                           out string Mensaje, out string sPvError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRA_PERMISOS.P_GUARDA_PERMISOS_COPIAR", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pv_solicitud", OracleDbType.NVarchar2)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("pn_usuario_sesion", OracleDbType.Decimal)).Value = sCodigoUsuarioSesion;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario_ini", OracleDbType.Decimal)).Value = sCodigoUsuarioIni;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario_Fin", OracleDbType.Decimal)).Value = sCodigoUsuarioFin;


            OracleParameter paramter1 = myCMD.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            Mensaje = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPvError.Trim().Length != 0)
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


        //--04/02/2021
        //--Seguridades/SegUsuariosPermisosAcciones.aspx
        public Boolean GurdarPermisosAcciones(string sAccion, string sInputCodigoPermiso, string sCodigOpcion, string sCodigoUsuario, string sCodigoAccion,
                                              string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigoUsuarioSesion,
                                              string sNombreMaquina, string sObservacionesElimina, out string sOUTCodigoPermiso, out string sPvError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRA_PERMISOS.P_GUARDA_PERMISOS_ACCIONES", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_solicitud", OracleDbType.NVarchar2)).Value = sAccion;

            OracleParameter paramterCodPermiso = myCMD.Parameters.Add("pn_codigo_permiso", OracleDbType.Decimal);
            paramterCodPermiso.Direction = ParameterDirection.InputOutput;
            paramterCodPermiso.Value = sInputCodigoPermiso;

            myCMD.Parameters.Add(new OracleParameter("pv_codigo_opcion", OracleDbType.NVarchar2)).Value = sCodigOpcion;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_accion", OracleDbType.Decimal)).Value = sCodigoAccion;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario_sesion", OracleDbType.Decimal)).Value = sCodigoUsuarioSesion;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_maquina", OracleDbType.NVarchar2)).Value = sNombreMaquina;
            myCMD.Parameters.Add(new OracleParameter("pv_observaciones_elimina", OracleDbType.NVarchar2, 1000)).Value = sObservacionesElimina;

            OracleParameter paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sOUTCodigoPermiso = paramterCodPermiso.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCodPermiso.Value.ToString();
            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPvError.Trim().Length != 0)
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

        //--04/02/2021
        //--Seguridades/SegUsuariosPermisosAcciones.aspx
        public DataSet ListaAccionesUsuarios(string sTipoBusqueda, string sCodigoUsuario, string sCodigoAccion, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRA_PERMISOS.P_LISTA_USUARIOS_ACCIONES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2, 200)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_accion", OracleDbType.Decimal)).Value = sCodigoAccion;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_LISTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        //--04/02/2021
        //--Raiz/CERTIFICADOPLAZOFIJO.aspx
        public DataSet PermisosAccionesUsuarios(string sCodigoOpcion, string sCodigoUsuario, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRA_PERMISOS.P_VERIFICA_USUARIOS_ACCIONES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_codigo_opcion", OracleDbType.NVarchar2, 200)).Value = sCodigoOpcion;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_LISTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        //--11/01/2022
        //--
        public DataSet _consultaOpcion(string sCodigoUsuario, string sCodigoSucursal, string sNombreForma, out string sAcceso, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACCESOS.P_VERIFICA_OPCION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_forma", OracleDbType.NVarchar2, 200)).Value = sNombreForma;

            OracleParameter paramter2Acceso = myCMD.Parameters.Add("pv_acceso", OracleDbType.NVarchar2, 5000);
            paramter2Acceso.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sAcceso = paramter2Acceso.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2Acceso.Value.ToString();
            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        //--04/01/2021
        //--GeneradorReportes/GeneradorConsultasCopleto.aspx
        public DataSet _recuperaClave(string sCodigoUsuario, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_GENERADOR_REPORTES.P_RECUPERA_CLAVE", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.Varchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPvError = paramter1.Value.ToString().Equals("null") ? "" : paramter1.Value.ToString();
            return dt;
        }

        //--04/02/2021
        //--Raiz/.aspx
        public DataSet listAccionesSistema(out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRA_PERMISOS.P_LISTA_ACCIONES_SISTEMA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_LISTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }


        //**04/03/2024
        //**Seguridades/SegMatriculacionEquipos.aspx
        public Boolean guardarDatosEquipo(string accion, string codigoEmpresa, string codigoMaquina, string codigoAgencia,
                                          string codigoSucursal, string rutaImpresora, string ipMaquina, string numExtension,
                                          string codigoUsuMaquina, string mac, string depCodigo, string fechaInicio,
                                          string fechaCaduca, string codigoSucIngre, string codigoAgeIngre, string codigoUsuIngre,
                                          string nombreMaquinaIngre, string estado, string inputCodigoConfPermiso,
                                          out string outCodigoConfPermiso, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SEGURIDAD_SISTEMA.P_GUARDA_DATOS_USU_MAQUINA", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2, 200)).Value = accion;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_maquina", OracleDbType.NVarchar2, 200)).Value = codigoMaquina;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = codigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pv_ruta_impresora", OracleDbType.NVarchar2, 200)).Value = rutaImpresora;
            myCMD.Parameters.Add(new OracleParameter("pv_ipmaquina", OracleDbType.NVarchar2, 200)).Value = ipMaquina;
            myCMD.Parameters.Add(new OracleParameter("pv_num_extension", OracleDbType.NVarchar2, 200)).Value = numExtension;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usu_maquina", OracleDbType.Decimal)).Value = codigoUsuMaquina;
            myCMD.Parameters.Add(new OracleParameter("pv_mac", OracleDbType.NVarchar2, 200)).Value = mac;
            myCMD.Parameters.Add(new OracleParameter("pv_dep_codigo", OracleDbType.NVarchar2, 200)).Value = depCodigo;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicio", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaInicio).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_caduca", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaCaduca).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_suc_ingre", OracleDbType.Decimal)).Value = codigoSucIngre;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_age_ingre", OracleDbType.Decimal)).Value = codigoAgeIngre;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usu_ingre", OracleDbType.Decimal)).Value = codigoUsuIngre;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina_ingre", OracleDbType.NVarchar2, 200)).Value = nombreMaquinaIngre;
            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2, 200)).Value = estado;

            OracleParameter paramterCodigoConfPermiso = myCMD.Parameters.Add("pn_codigo_conf_permiso", OracleDbType.Decimal);
            paramterCodigoConfPermiso.Direction = ParameterDirection.InputOutput;
            paramterCodigoConfPermiso.Value = inputCodigoConfPermiso;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            outCodigoConfPermiso = paramterCodigoConfPermiso.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCodigoConfPermiso.Value.ToString();
            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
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

        //**04/03/2024
        //**Seguridades/SegMatriculacionEquipos.aspx
        public DataSet listMaquinas(string tipoBusqueda, string paramNumber, string paramVarchar, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SEGURIDAD_SISTEMA.P_LISTA_USU_MAQUINAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2, 200)).Value = tipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pn_param_number", OracleDbType.Decimal)).Value = paramNumber;
            myCMD.Parameters.Add(new OracleParameter("pv_param_varchar", OracleDbType.NVarchar2, 200)).Value = paramVarchar;

            myCMD.Parameters.Add("C_MAQUINAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        //**04/03/2024
        //**Seguridades/SegMatriculacionEquipos.aspx
        public DataSet verificaSesion(string codigoMaquina, string codigoUsuario, string modulo, string codigoEmpresa, string codigoSucursal,
                                      string codigoAgencia, string maquinaIP, string ipPublica, string ipPrivada, string navegador, string inputCodigoMensaje,
                                      out string outCodigoMensaje, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SEGURIDAD_SISTEMA.P_VALIDA_ACCESO_USUARIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_codigo_maquina", OracleDbType.NVarchar2, 200)).Value = codigoMaquina;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usu_maquina", OracleDbType.Decimal)).Value = codigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_modulo", OracleDbType.NVarchar2, 200)).Value = modulo;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = codigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pv_maquina_ip", OracleDbType.NVarchar2, 200)).Value = maquinaIP;
            myCMD.Parameters.Add(new OracleParameter("pv_ip_publica", OracleDbType.NVarchar2, 200)).Value = ipPublica;
            myCMD.Parameters.Add(new OracleParameter("pv_ip_privada", OracleDbType.NVarchar2, 200)).Value = ipPrivada;
            myCMD.Parameters.Add(new OracleParameter("pv_navegador", OracleDbType.NVarchar2, 500)).Value = navegador;

            OracleParameter paramtersCodigoMensaje = myCMD.Parameters.Add("pn_codigo_mensaje", OracleDbType.Decimal);
            paramtersCodigoMensaje.Direction = ParameterDirection.InputOutput;
            paramtersCodigoMensaje.Value = inputCodigoMensaje.Length == 0 ? "-1" : inputCodigoMensaje;

            OracleParameter paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            outCodigoMensaje = paramtersCodigoMensaje.Value.ToString().ToUpper().Equals("NULL") ? "" : paramtersCodigoMensaje.Value.ToString();
            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        //**27/03/2024
        //**Seguridades/SegUsuariosPermisosContadoras.aspx
        public Boolean guardarUsuContadora(string accion, string ipContadora, string usuarioContadora, string sucursalContadora,
                                          string estado, string codigoEmpresa, string codigoSucursal, string codigoAgencia,
                                          string codigoUsuario, string nombreMaquina,  string inputCodigoContadora,
                                          out string outCodigoContadora, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SEGURIDAD_SISTEMA.P_GUARDA_DATOS_USU_CONTADORAS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2, 200)).Value = accion;
            myCMD.Parameters.Add(new OracleParameter("pv_ip_contadora", OracleDbType.NVarchar2, 200)).Value = ipContadora;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usu_conta", OracleDbType.Decimal)).Value = usuarioContadora;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_suc_conta", OracleDbType.Decimal)).Value = sucursalContadora;
            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2, 200)).Value = estado;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = codigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2, 200)).Value = nombreMaquina;

            OracleParameter paramterCodigoContadora = myCMD.Parameters.Add("pn_cod_usu_conta", OracleDbType.Decimal);
            paramterCodigoContadora.Direction = ParameterDirection.InputOutput;
            paramterCodigoContadora.Value = inputCodigoContadora;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            outCodigoContadora = paramterCodigoContadora.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCodigoContadora.Value.ToString();
            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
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

        //**28/03/2024
        //**Seguridades/SegUsuariosPermisosContadoras.aspx
        public DataSet listaUsuContadoras(string tipoBusqueda, string paramNumber, string paramVarchar, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SEGURIDAD_SISTEMA.P_LISTA_USU_CONTADORAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2, 200)).Value = tipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pn_param_number", OracleDbType.Decimal)).Value = paramNumber;
            myCMD.Parameters.Add(new OracleParameter("pv_param_varchar", OracleDbType.NVarchar2, 200)).Value = paramVarchar;

            myCMD.Parameters.Add("C_CONTADORAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        //**08/04/2024
        //**../TRANSACCIONES.aspx
        public DataSet datosUsuContadoras(string codigoUsuario, string codigoSucursal, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SEGURIDAD_SISTEMA.P_DATOS_USU_CONTADORA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usu_conta", OracleDbType.Decimal)).Value = codigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_suc_conta", OracleDbType.Decimal)).Value = codigoSucursal;

            myCMD.Parameters.Add("C_CONTADORAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

    }
}