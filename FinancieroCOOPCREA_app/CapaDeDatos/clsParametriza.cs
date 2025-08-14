using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Oracle.DataAccess.Client;
using CapaDatosObjetos;

namespace CapaDeDatos
{
    public class clsParametriza : clsConectar
    {
        public clsParametriza(objGeneral obj)
            : base(obj)
        { }


        public Boolean AgregaConceptosUsuarios(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoTrans, string sCodigoConceptoOt, string sUsuario, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_parametrizacion.p_ingreso_usu_transa_cptos_ot";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_ot_transaccion", OracleDbType.Decimal)).Value = sCodigoTrans;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_concepto_ot", OracleDbType.Decimal)).Value = sCodigoConceptoOt;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sUsuario;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            
            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramter1.Value);
      
            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }

        public Boolean QuitaConceptosUsuarios(string sCodigoEmpresa, string sCodOTTran, string sCodConcep, string sCodMone, string sUsuario, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_parametrizacion.p_eliminar_usu_transa_cptos_ot";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_ot_transaccion", OracleDbType.Decimal)).Value = sCodOTTran;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_concepto_ot", OracleDbType.Decimal)).Value = sCodConcep;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodMone;            
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sUsuario;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramter1.Value);

            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }

        public Boolean QuitaConceptosUsuariosTransa(string sUsuario, string sCodProdu, string sCodTransac, string sCodConcep, string sCodMoned, string sCodigoEmpresa, out string sPVError, out string sError)
        {//Frm_usuarioTransa.cs AQUI ESTUVE
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_parametrizacion.p_eliminar_usu_transa_concept";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = sCodProdu;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_transaccion", OracleDbType.Decimal)).Value = sCodTransac;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_concepto", OracleDbType.Decimal)).Value = sCodConcep;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodMoned;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramter1.Value);

            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }

        public Boolean AgregaConceptosUsuariosTransa(string sCodigoEmpresa, string sCodigoMoneda, string sCodProd, string sCodActFinan, string sCodigoTrans, string sCodigoConcepto, string sCodTipCli, string sUsuario, out string sPVError, out string sError)
        {//Frm_usuarioTransa.cs
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_parametrizacion.P_INGRESO_USU_TRANSA_CONCEPT";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodProd;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Act_Financiera", OracleDbType.Decimal)).Value = sCodActFinan;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTrans;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodigoConcepto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Tipo_Cli", OracleDbType.Decimal)).Value = sCodTipCli;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sUsuario;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramter1.Value);

            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }


        public Boolean QuitaRolesUsuarios(string sCodigoEmpresa, string sUsuario, string sCodRol, string sCodSuc, string sCodAgen, out string sPVError, out string sError)
        {//Frm_defUsuarioRol.cs
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_parametrizacion.p_eliminar_sifv_usuarios_roles";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_rol", OracleDbType.NVarchar2, 200)).Value = sCodRol;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodSuc;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodAgen;           

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramter1.Value);

            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }

        public Boolean AgregaRolesUsuarios(string sCodigoEmp, string sCodAgen, string sCodSuc, string sCodUsu, string sCodRol, string sDescrip, string sLun, string sMar,
            string sMie, string sJue, string sVie, string sSab, string sDom, out string sPVError, out string sError)
        {//Frm_defUsuarioRol.cs
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_parametrizacion.p_ingreso_sifv_usuarios_roles";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodAgen;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodSuc;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodUsu;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_rol", OracleDbType.NVarchar2, 200)).Value = sCodRol;
            myCMD.Parameters.Add(new OracleParameter("pv_descripcion", OracleDbType.NVarchar2, 200)).Value = sDescrip;
            myCMD.Parameters.Add(new OracleParameter("pv_usu_rol_dia_lunes", OracleDbType.NVarchar2, 200)).Value = sLun;
            myCMD.Parameters.Add(new OracleParameter("pv_usu_rol_dia_martes", OracleDbType.NVarchar2, 200)).Value = sMar;
            myCMD.Parameters.Add(new OracleParameter("pv_usu_rol_dia_miercoles", OracleDbType.NVarchar2, 200)).Value = sMie;
            myCMD.Parameters.Add(new OracleParameter("pv_usu_rol_dia_jueves", OracleDbType.NVarchar2, 200)).Value = sJue;
            myCMD.Parameters.Add(new OracleParameter("pv_usu_rol_dia_viernes", OracleDbType.NVarchar2, 200)).Value = sVie;
            myCMD.Parameters.Add(new OracleParameter("pv_usu_rol_dia_sabado", OracleDbType.NVarchar2, 200)).Value = sSab;
            myCMD.Parameters.Add(new OracleParameter("pv_usu_rol_dia_domingo", OracleDbType.NVarchar2, 200)).Value = sDom;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramter1.Value);

            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }

        ///////////

        public Boolean QuitaSucursalesUsuarios(string sCodigoEmp, string sCodAge, string sCodSuc, string sUsuario, out string sPVError, out string sError)
        {//Frm_usuSucurs.cs
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_parametrizacion.p_eliminar_sifv_usu_agencias";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodAge;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodSuc;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sUsuario;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramter1.Value);

            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }

        public Boolean AgregaSucursalesUsuarios(string sCodigoEmp, string sCodAgen, string sCodSuc, string sCodUsu, out string sPVError, out string sError)
        {//Frm_usuSucurs.cs
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_parametrizacion.p_ingreso_sifv_usu_agencias";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodAgen;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodSuc;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodUsu;          

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramter1.Value);

            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }

        /////////////////////////////7



        public Boolean QuitaRolesTransa(string sCodigoEmpresa, string sRol, string sCodProdu, string sCodTransa, string sCodConcep, string sCodMoneda, string sCodActFinan, out string sPVError, out string sError)
        {//Frm_rolesTransac.cs
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_parametrizacion.p_eliminar_sifv_roles_transa";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_rol", OracleDbType.NVarchar2, 200)).Value = sRol;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = sCodProdu;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_transaccion", OracleDbType.Decimal)).Value = sCodTransa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_concepto", OracleDbType.Decimal)).Value = sCodConcep;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_act_financiera", OracleDbType.Decimal)).Value = sCodActFinan;            

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramter1.Value);

            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }

        public Boolean AgregaRolesTransa(string sCodigoEmp, string sCodMone, string sCodProd, string sActFinan, 
            string sCodTrans, string sCodConcep, string sCodTipCli, string sCodRol, out string sPVError, out string sError)
        {//Frm_rolesTransac.cs
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_parametrizacion.p_ingreso_sifv_roles_transa";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodMone;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = sCodProd;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_act_financiera", OracleDbType.Decimal)).Value = sActFinan;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_transaccion", OracleDbType.Decimal)).Value = sCodTrans;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_concepto", OracleDbType.Decimal)).Value = sCodConcep;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_tipo_cli", OracleDbType.Decimal)).Value = sCodTipCli;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_rol", OracleDbType.NVarchar2, 200)).Value = sCodRol;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramter1.Value);

            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }

        /////////////////////////////7


        public Boolean QuitaPermisosEquip(string sCodMaq, out string sPVError, out string sError)
        {//Frm_maquinasequipos.cs
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_parametrizacion.P_ELIMINAR_CONF_PERMISO_COMPUT";
            myCMD.CommandType = CommandType.StoredProcedure;            
            myCMD.Parameters.Add(new OracleParameter("Pv_Codigo_Maquina", OracleDbType.NVarchar2, 200)).Value = sCodMaq;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramter1.Value);

            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }

        public Boolean AgregaPermisosEquip(string sCodigoEmp, string sCodMaq, string sCodAge, string sCodSuc, string sRutImpresora, out string sPVError, out string sError)
        {//Frm_maquinasequipos.cs
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_parametrizacion.P_INGRESO_CONF_PERMISO_COMPUT";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmp;
            myCMD.Parameters.Add(new OracleParameter("Pv_Codigo_Maquina", OracleDbType.NVarchar2, 200)).Value = sCodMaq;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Agencia", OracleDbType.Decimal)).Value = sCodAge;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = sCodSuc;
            myCMD.Parameters.Add(new OracleParameter("Pv_Ruta_Impresora", OracleDbType.NVarchar2, 200)).Value = sRutImpresora;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramter1.Value);

            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }

        /////////////////////////////7

        public Boolean QuitaOpcionesSistema(string sCodOpc, out string sPVError, out string sError)
        {//Frm_opcionesist.cs
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_parametrizacion.p_eliminar_sifv_op_del_sistema";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_codigo_opcion", OracleDbType.NVarchar2, 200)).Value = sCodOpc;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramter1.Value);

            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }

        public Boolean AgregaOpcionesSistema(string sCodOp, string sCodDes, string sCodPer, string sOrd, string sopNet, string sopJav, out string sPVError, out string sError)
        {//Frm_opcionesist.cs
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_parametrizacion.p_ingreso_sifv_op_del_sistema";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_codigo_opcion", OracleDbType.NVarchar2, 200)).Value = sCodOp;
            myCMD.Parameters.Add(new OracleParameter("pv_descripcion", OracleDbType.NVarchar2, 200)).Value = sCodDes;
            myCMD.Parameters.Add(new OracleParameter("pv_pertenece_a", OracleDbType.NVarchar2, 200)).Value = sCodPer;
            myCMD.Parameters.Add(new OracleParameter("pv_orden", OracleDbType.NVarchar2, 200)).Value = sOrd;
            myCMD.Parameters.Add(new OracleParameter("pv_opcion_net", OracleDbType.NVarchar2, 200)).Value = sopNet;
            myCMD.Parameters.Add(new OracleParameter("pv_opcion_java", OracleDbType.NVarchar2, 200)).Value = sopJav;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramter1.Value);

            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }



        /////////////////////////////7


        public Boolean QuitaPermisosRoles(string sCodRol, string sEmpr, out string sPVError, out string sError)
        {//Frm_opcionesist.cs
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_parametrizacion.p_eliminar_sifv_roles_de_usu";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_codigo_rol", OracleDbType.NVarchar2, 200)).Value = sCodRol;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sEmpr;
            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramter1.Value);

            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }

        public Boolean AgregaPermisosRoles(string sCodRol, string sDesc, string sAbrev, string sTodas, string sCodEmp, string sCodMod, out string sPVError, out string sError)
        {//Frm_opcionesist.cs
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_parametrizacion.p_ingreso_sifv_roles_de_usu";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_codigo_rol", OracleDbType.NVarchar2, 200)).Value = sCodRol;
            myCMD.Parameters.Add(new OracleParameter("pv_descripcion", OracleDbType.NVarchar2, 200)).Value = sDesc;
            myCMD.Parameters.Add(new OracleParameter("pv_abreviatura", OracleDbType.NVarchar2, 200)).Value = sAbrev;
            myCMD.Parameters.Add(new OracleParameter("pv_todas_opciones", OracleDbType.NVarchar2, 200)).Value = sTodas;          
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_modulo", OracleDbType.Decimal)).Value = sCodMod;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramter1.Value);

            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }

        //////////////////

        public Boolean AgregaCabComPuta(string sCodMaq, string sNomUsuario, string sDepar, out string sPVError, out string sError)
        {//Frm_MaquinasEquipos.cs
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_parametrizacion.p_ingreso_conf_cab_comput";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_codigo_maquina", OracleDbType.NVarchar2, 200)).Value = sCodMaq;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_usuario", OracleDbType.NVarchar2, 200)).Value = sNomUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_departamento", OracleDbType.NVarchar2, 200)).Value = sDepar;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramter1.Value);

            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }

        public Boolean ModificaCabComPuta(string sCodMaq, string sNomUsuario, string sDepar, out string sPVError, out string sError)
        {//Frm_MaquinasEquipos.cs
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_parametrizacion.p_modificar_conf_cab_comput";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_codigo_maquina", OracleDbType.NVarchar2, 200)).Value = sCodMaq;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_usuario", OracleDbType.NVarchar2, 200)).Value = sNomUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_departamento", OracleDbType.NVarchar2, 200)).Value = sDepar;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramter1.Value);

            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }

        //////////////////

        public Boolean AgregaUsuariosSistema(string sCedula, string sApelli, string sNomb, string sDir, string sTelf, string sCargo, string sCodEmp,
            string sFechaExp, string sMail, string sUsuBd, out string sPVError, out string sError)
        {//Frm_usuarioSist.cs
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_parametrizacion.p_ingresar_sifv_usu_sistema";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_usu_cedula", OracleDbType.NVarchar2, 200)).Value = sCedula;
            myCMD.Parameters.Add(new OracleParameter("pv_usu_apellidos", OracleDbType.NVarchar2, 200)).Value = sApelli;
            myCMD.Parameters.Add(new OracleParameter("pv_usu_nombres", OracleDbType.NVarchar2, 200)).Value = sNomb;
            myCMD.Parameters.Add(new OracleParameter("pv_usu_direccion", OracleDbType.NVarchar2, 200)).Value = sDir;
            myCMD.Parameters.Add(new OracleParameter("pv_usu_telefono", OracleDbType.NVarchar2, 200)).Value = sTelf;
            myCMD.Parameters.Add(new OracleParameter("pv_usu_cargo", OracleDbType.NVarchar2, 200)).Value = sCargo;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.NVarchar2, 200)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pd_usu_fecha_expiracion", OracleDbType.Date)).Value = sFechaExp;
            myCMD.Parameters.Add(new OracleParameter("pv_mail", OracleDbType.NVarchar2, 200)).Value = sMail;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_usuario_bd", OracleDbType.NVarchar2, 200)).Value = sUsuBd;
            

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramter1.Value);

            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }

        public Boolean ModificaUsuariosSistema(string sCodUsu, string sCedula, string sApelli, string sNomb, string sDir, string sTelf, string sCargo, 
          string sFechaExp, string sMail, string sUsuBd, out string sPVError, out string sError)
        {//Frm_usuarioSist.cs
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_parametrizacion.p_modificar_sifv_usu_sistema";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.NVarchar2, 200)).Value = sCodUsu;
            myCMD.Parameters.Add(new OracleParameter("pv_usu_cedula", OracleDbType.NVarchar2, 200)).Value = sCedula;
            myCMD.Parameters.Add(new OracleParameter("pv_usu_apellidos", OracleDbType.NVarchar2, 200)).Value = sApelli;
            myCMD.Parameters.Add(new OracleParameter("pv_usu_nombres", OracleDbType.NVarchar2, 200)).Value = sNomb;
            myCMD.Parameters.Add(new OracleParameter("pv_usu_direccion", OracleDbType.NVarchar2, 200)).Value = sDir;
            myCMD.Parameters.Add(new OracleParameter("pv_usu_telefono", OracleDbType.NVarchar2, 200)).Value = sTelf;
            myCMD.Parameters.Add(new OracleParameter("pv_usu_cargo", OracleDbType.NVarchar2, 200)).Value = sCargo;
            
            myCMD.Parameters.Add(new OracleParameter("pd_usu_fecha_expiracion", OracleDbType.Date)).Value = sFechaExp;
            myCMD.Parameters.Add(new OracleParameter("pv_mail", OracleDbType.NVarchar2, 200)).Value = sMail;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_usuario_bd", OracleDbType.NVarchar2, 200)).Value = sUsuBd;
            

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramter1.Value);

            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }




        //////////////////

        public Boolean AgregaDefEmpresas(string sNom, string sDire, string sTel, string sGer, string sRuc, out string sPVError, out string sError)
        {//Frm_defEmpresas.cs
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_parametrizacion.p_ingreso_sifv_empresas";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_nombre", OracleDbType.NVarchar2, 200)).Value = sNom;
            myCMD.Parameters.Add(new OracleParameter("pv_direccion", OracleDbType.NVarchar2, 200)).Value = sDire;
            myCMD.Parameters.Add(new OracleParameter("pv_telefono", OracleDbType.NVarchar2, 200)).Value = sTel;
            myCMD.Parameters.Add(new OracleParameter("pv_gerente", OracleDbType.NVarchar2, 200)).Value = sGer;
            myCMD.Parameters.Add(new OracleParameter("pv_ruc", OracleDbType.NVarchar2, 200)).Value = sRuc;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramter1.Value);

            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }

        public Boolean ModificaDefEmpresas(string sCod, string sNom, string sDire, string sTel, string sGer, string sRuc, out string sPVError, out string sError)
        {//Frm_defEmpresas.cs
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_parametrizacion.p_modificar_sifv_empresas";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCod;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre", OracleDbType.NVarchar2, 200)).Value = sNom;
            myCMD.Parameters.Add(new OracleParameter("pv_direccion", OracleDbType.NVarchar2, 200)).Value = sDire;
            myCMD.Parameters.Add(new OracleParameter("pv_telefono", OracleDbType.NVarchar2, 200)).Value = sTel;
            myCMD.Parameters.Add(new OracleParameter("pv_gerente", OracleDbType.NVarchar2, 200)).Value = sGer;
            myCMD.Parameters.Add(new OracleParameter("pv_ruc", OracleDbType.NVarchar2, 200)).Value = sRuc;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramter1.Value);

            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }

        public Boolean EliminaDefEmpresas(string sCod, out string sPVError, out string sError)
        {//Frm_defEmpresas.cs
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_parametrizacion.p_eliminar_sifv_empresas";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCod;          

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramter1.Value);

            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }




        //////////////////

        public Boolean AgregaUsuariosBD(string sCodUsu, string sApell, string sNomb, out string sPVError, out string sError)
        {//Frm_usuriosbd.cs
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_parametrizacion.p_ingreso_sifv_usu_del_sistema";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_codigo_usuario", OracleDbType.NVarchar2, 200)).Value = sCodUsu;
            myCMD.Parameters.Add(new OracleParameter("pv_apellidos", OracleDbType.NVarchar2, 200)).Value = sApell;
            myCMD.Parameters.Add(new OracleParameter("pv_nombres", OracleDbType.NVarchar2, 200)).Value = sNomb;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramter1.Value);

            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }

        public Boolean ModificaUsuariosBD(string sCodUsu, string sApell, string sNomb, out string sPVError, out string sError)
        {//Frm_usuariosbd.cs
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_parametrizacion.p_modificar_sifv_usu_del_sis";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pv_Codigo_Usuario", OracleDbType.NVarchar2, 200)).Value = sCodUsu;
            myCMD.Parameters.Add(new OracleParameter("pv_apellidos", OracleDbType.NVarchar2, 200)).Value = sApell;
            myCMD.Parameters.Add(new OracleParameter("pv_nombres", OracleDbType.NVarchar2, 200)).Value = sNomb;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramter1.Value);

            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }

        public Boolean EliminaUsuariosBD(string sCodUsu, out string sPVError, out string sError)
        {//Frm_usuariosbd.cs
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_parametrizacion.p_eliminar_sifv_usu_del_sis";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_codigo_usuario", OracleDbType.NVarchar2, 200)).Value = sCodUsu;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramter1.Value);

            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }

        ///////////////////////////////////////7

        public Boolean p_modificar_sifv_permiso_x_rol(string sCodRol, string sCodOpc, string sPermiso, string sCodEmp, out string sPVError, out string sError)
        {//Frm_permisosXRole.cs
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_parametrizacion.p_modificar_sifv_permiso_x_rol";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_codigo_rol", OracleDbType.NVarchar2, 200)).Value = sCodRol;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_opcion", OracleDbType.NVarchar2, 200)).Value = sCodOpc;
            myCMD.Parameters.Add(new OracleParameter("pv_tiene_permiso", OracleDbType.NVarchar2, 200)).Value = sPermiso;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramter1.Value);

            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }

        public Boolean p_ingreso_sifv_permisos_x_rol(string sCodRol, string sCodOpc, string sPermiso, string sCodEmp, out string sPVError, out string sError)
        {//Frm_permisosXRole.cs
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_parametrizacion.p_ingreso_sifv_permisos_x_rol";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_codigo_rol", OracleDbType.NVarchar2, 200)).Value = sCodRol;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_opcion", OracleDbType.NVarchar2, 200)).Value = sCodOpc;
            myCMD.Parameters.Add(new OracleParameter("pv_tiene_permiso", OracleDbType.NVarchar2, 200)).Value = sPermiso;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramter1.Value);

            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }    

        public Boolean p_eliminar_sifv_permiso_x_rol(string sCodRol, string sCodOpc, string sCodEmp, out string sPVError, out string sError)
        {//Frm_permisosXRole.cs
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_parametrizacion.p_eliminar_sifv_permiso_x_rol";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_codigo_rol", OracleDbType.NVarchar2, 200)).Value = sCodRol;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_opcion", OracleDbType.NVarchar2, 200)).Value = sCodOpc;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramter1.Value);

            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }

        ///////////////////////////////////////////////

        public Boolean p_ingreso_conf_permiso_comput(string sCodEmp, string sCodMoned, string sCodProd, string sCodActFinan, string sCodTransa, 
            string sCodConcep, string sCodDesc, string sVisua, string sCodTipCli, string sCodAbrv, string sAfectaCaja, string sConta, string sIdTransa, 
            out string sPVError, out string sError)
        {//Frm_defTransaProduct.cs
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_parame_prod_captaciones.p_ingreso_conf_permiso_comput";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodMoned;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = sCodProd;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_act_financiera", OracleDbType.Decimal)).Value = sCodActFinan;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_transaccion", OracleDbType.Decimal)).Value = sCodTransa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_concepto", OracleDbType.Decimal)).Value = sCodConcep;
            myCMD.Parameters.Add(new OracleParameter("pv_descripcion", OracleDbType.NVarchar2, 200)).Value = sCodDesc;
            myCMD.Parameters.Add(new OracleParameter("pv_visualiza", OracleDbType.NVarchar2, 200)).Value = sVisua;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_tipo_cli", OracleDbType.Decimal)).Value = sCodTipCli;
            myCMD.Parameters.Add(new OracleParameter("pv_abreviado", OracleDbType.NVarchar2, 200)).Value = sCodAbrv;
            myCMD.Parameters.Add(new OracleParameter("pv_afecta_caja", OracleDbType.NVarchar2, 200)).Value = sAfectaCaja;
            myCMD.Parameters.Add(new OracleParameter("pv_contabiliza", OracleDbType.NVarchar2, 200)).Value = sConta;
            myCMD.Parameters.Add(new OracleParameter("pn_id_transa", OracleDbType.Decimal)).Value = sIdTransa;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramter1.Value);

            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }


        public Boolean p_modificar_conf_permiso_compu(string sCodEmp, string sCodMoned, string sCodProd, string sCodActFinan, string sCodTransa,
           string sCodConcep, string sCodDesc, string sVisua, string sCodTipCli, string sCodAbrv, string sAfectaCaja, string sConta, string sIdTransa,
           out string sPVError, out string sError)
        {//Frm_defTransaProduct.cs
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_parame_prod_captaciones.p_modificar_conf_permiso_compu";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodMoned;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = sCodProd;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_act_financiera", OracleDbType.Decimal)).Value = sCodActFinan;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_transaccion", OracleDbType.Decimal)).Value = sCodTransa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_concepto", OracleDbType.Decimal)).Value = sCodConcep;
            myCMD.Parameters.Add(new OracleParameter("pv_descripcion", OracleDbType.NVarchar2, 200)).Value = sCodDesc;
            myCMD.Parameters.Add(new OracleParameter("pv_visualiza", OracleDbType.NVarchar2, 200)).Value = sVisua;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_tipo_cli", OracleDbType.Decimal)).Value = sCodTipCli;
            myCMD.Parameters.Add(new OracleParameter("pv_abreviado", OracleDbType.NVarchar2, 200)).Value = sCodAbrv;
            myCMD.Parameters.Add(new OracleParameter("pv_afecta_caja", OracleDbType.NVarchar2, 200)).Value = sAfectaCaja;
            myCMD.Parameters.Add(new OracleParameter("pv_contabiliza", OracleDbType.NVarchar2, 200)).Value = sConta;
            myCMD.Parameters.Add(new OracleParameter("pn_id_transa", OracleDbType.Decimal)).Value = sIdTransa;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramter1.Value);

            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }

        public Boolean p_eliminar_conf_permiso_compu(string sCodEmp, string sCodMoned, string sCodProd, string sCodActFinan, string sCodTransa, string sCodConcep, string sCodTipCli, 
           out string sPVError, out string sError)
        {//Frm_defTransaProduct.cs
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_parame_prod_captaciones.p_eliminar_conf_permiso_compu";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodMoned;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = sCodProd;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_act_financiera", OracleDbType.Decimal)).Value = sCodActFinan;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_transaccion", OracleDbType.Decimal)).Value = sCodTransa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_concepto", OracleDbType.Decimal)).Value = sCodConcep;           
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_tipo_cli", OracleDbType.Decimal)).Value = sCodTipCli;         

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramter1.Value);

            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }

        //****************************************************************************************************************+
        //AÚN NO UTILIZADOS (QUITAR ESTA ETIQUETA AL UTILIZAR)


        public Boolean p_modificar_conf_rang_calc_int(string sRanIni, string sRanFin, string sTipo, string sPeriod, string sFecVigIni, string sBasCal1, string sBasCal2,
            string sCodEmp, string sCodProd, string sCodCaptaVista, string sCodTipIntCaptaVista, string sCodRang, string sTasa, string sCodActFinan, string sCodMone,
            string sFecVigFin, string sRanIniT, string sRanFinT, out string sPVError, out string sError)
        {//Frm_TransaProduct.cs
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_parame_prod_captaciones.p_modificar_conf_rang_calc_int";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_rango_inicial", OracleDbType.Decimal)).Value = sRanIni;
            myCMD.Parameters.Add(new OracleParameter("pn_rango_final", OracleDbType.Decimal)).Value = sRanFin;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo", OracleDbType.NVarchar2, 200)).Value = sTipo;
            myCMD.Parameters.Add(new OracleParameter("pv_periodicidad", OracleDbType.NVarchar2, 200)).Value = sPeriod;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_vigencia_inicial", OracleDbType.Date)).Value = sFecVigIni;
            myCMD.Parameters.Add(new OracleParameter("pn_base_calculo1", OracleDbType.Decimal)).Value = sBasCal1;
            myCMD.Parameters.Add(new OracleParameter("pn_base_calculo2", OracleDbType.Decimal)).Value = sBasCal2;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = sCodProd;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_capta_vista", OracleDbType.Decimal)).Value = sCodCaptaVista;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_tip_int_capta_vista", OracleDbType.Decimal)).Value = sCodTipIntCaptaVista;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_rango", OracleDbType.Decimal)).Value = sCodRang;
            myCMD.Parameters.Add(new OracleParameter("pn_tasa", OracleDbType.Decimal)).Value = sTasa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_act_financiera", OracleDbType.Decimal)).Value = sCodActFinan;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodMone;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_vigencia_final", OracleDbType.Date)).Value = sFecVigFin;
            myCMD.Parameters.Add(new OracleParameter("pn_rango_inicial_tiempo", OracleDbType.Decimal)).Value = sRanIniT;
            myCMD.Parameters.Add(new OracleParameter("pn_rango_final_tiempo", OracleDbType.Decimal)).Value = sRanFinT;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramter1.Value);

            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }


        public Boolean p_ingreso_conf_rang_calc_int_c(string sRanIni, string sRanFin, string sTipo, string sPeriod, string sFecVigIni, string sBasCal1, string sBasCal2,
           string sCodEmp, string sCodProd, string sCodCaptaVista, string sCodTipIntCaptaVista, string sTasa, string sCodActFinan, string sCodMone,
           string sFecVigFin, string sRanIniT, string sRanFinT, out string sPVError, out string sError)
        {//Frm_TransaProduct.cs
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_parame_prod_captaciones.p_ingreso_conf_rang_calc_int_c";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_rango_inicial", OracleDbType.Decimal)).Value = sRanIni;
            myCMD.Parameters.Add(new OracleParameter("pn_rango_final", OracleDbType.Decimal)).Value = sRanFin;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo", OracleDbType.NVarchar2, 200)).Value = sTipo;
            myCMD.Parameters.Add(new OracleParameter("pv_periodicidad", OracleDbType.NVarchar2, 200)).Value = sPeriod;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_vigencia_inicial", OracleDbType.Date)).Value = sFecVigIni;
            myCMD.Parameters.Add(new OracleParameter("pn_base_calculo1", OracleDbType.Decimal)).Value = sBasCal1;
            myCMD.Parameters.Add(new OracleParameter("pn_base_calculo2", OracleDbType.Decimal)).Value = sBasCal2;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = sCodProd;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_capta_vista", OracleDbType.Decimal)).Value = sCodCaptaVista;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_tip_int_capta_vista", OracleDbType.Decimal)).Value = sCodTipIntCaptaVista;            
            myCMD.Parameters.Add(new OracleParameter("pn_tasa", OracleDbType.Decimal)).Value = sTasa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_act_financiera", OracleDbType.Decimal)).Value = sCodActFinan;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodMone;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_vigencia_final", OracleDbType.Date)).Value = sFecVigFin;
            myCMD.Parameters.Add(new OracleParameter("pn_rango_inicial_tiempo", OracleDbType.Decimal)).Value = sRanIniT;
            myCMD.Parameters.Add(new OracleParameter("pn_rango_final_tiempo", OracleDbType.Decimal)).Value = sRanFinT;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramter1.Value);

            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }


        public Boolean p_ingreso_conf_tipos_prod_capt(string sCodProd, string sCodCaptaVista, string sCodEmp, string sCodActFinan, string sCodMone, string sCodTipCli, 
             out string sPVError, out string sError)
        {//Frm_TransaProduct.cs
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_parame_prod_captaciones.p_ingreso_conf_tipos_prod_capt";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = sCodProd;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_capta_vista", OracleDbType.Decimal)).Value = sCodCaptaVista;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_act_financiera", OracleDbType.Decimal)).Value = sCodActFinan;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodMone;
            myCMD.Parameters.Add(new OracleParameter("p_codigo_tipo_cli", OracleDbType.Decimal)).Value = sCodTipCli;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramter1.Value);

            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }

        public Boolean p_modificar_conf_capita_capta(string sCodProd, string sCodCaptaVista, string sCodEmp, string sCodMone, string sCodTipProc, string sValor,
           string sPeriod, string sFromProc, string sCodActFinan, out string sPVError, out string sError)
        {//Frm_TransaProduct.cs
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_parame_prod_captaciones.p_modificar_conf_capita_capta";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = sCodProd;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_capta_vista", OracleDbType.Decimal)).Value = sCodCaptaVista;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodMone;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_proceso", OracleDbType.NVarchar2, 200)).Value = sCodTipProc;
            myCMD.Parameters.Add(new OracleParameter("pn_valor", OracleDbType.Decimal)).Value = sValor;
            myCMD.Parameters.Add(new OracleParameter("pv_periocidad", OracleDbType.NVarchar2, 200)).Value = sPeriod;
            myCMD.Parameters.Add(new OracleParameter("pv_forma_proceso", OracleDbType.NVarchar2, 200)).Value = sFromProc;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_act_financiera", OracleDbType.Decimal)).Value = sCodActFinan;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramter1.Value);

            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }

        public Boolean p_ingreso_conf_capita_capta(string sCodProd, string sCodCaptaVista, string sCodEmp, string sCodMone, string sCodTipProc, string sValor,
          string sPeriod, string sFromProc, string sCodActFinan, out string sPVError, out string sError)
        {//Frm_TransaProduct.cs
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_parame_prod_captaciones.p_ingreso_conf_capita_capta";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = sCodProd;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_capta_vista", OracleDbType.Decimal)).Value = sCodCaptaVista;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodMone;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_proceso", OracleDbType.NVarchar2, 200)).Value = sCodTipProc;
            myCMD.Parameters.Add(new OracleParameter("pn_valor", OracleDbType.Decimal)).Value = sValor;
            myCMD.Parameters.Add(new OracleParameter("pv_periocidad", OracleDbType.NVarchar2, 200)).Value = sPeriod;
            myCMD.Parameters.Add(new OracleParameter("pv_forma_proceso", OracleDbType.NVarchar2, 200)).Value = sFromProc;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_act_financiera", OracleDbType.Decimal)).Value = sCodActFinan;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = Convert.ToString(paramter1.Value);

            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }

     
    
    }
}
