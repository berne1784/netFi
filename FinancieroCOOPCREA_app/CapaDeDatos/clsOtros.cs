using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Oracle.DataAccess.Client;
using CapaDatosObjetos;

namespace CapaDeDatos
{
    public class clsOtros : clsConectar
    {
        public clsOtros(objGeneral obj)
            : base(obj)
        { }

        public DataSet cargarParametrizaUsuarios(out string sError)
        {//Frm_DefOtrasTransac.cs
            OracleCommand myCMD = new OracleCommand("pk_parametrizacion.p_usuario", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("c_usuario", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet cargarConfTransaOt(string sCodigoEmpresa, out string sError)
        {//Frm_DefOtrasTransac.cs
            OracleCommand myCMD = new OracleCommand("pk_parametrizacion.p_conf_transacciones_ot", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("c_conf_transacciones_ot", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet cargarConfConcepOt(string sCodigoEmpresa, string sTransa, out string sError)
        {//Frm_DefOtrasTransac.cs
            OracleCommand myCMD = new OracleCommand("pk_parametrizacion.p_conf_codigo_cptos_tran_ot", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_ot_transaccion", OracleDbType.Decimal)).Value = sTransa;
            myCMD.Parameters.Add("c_conf_codigo_cptos_tran_ot", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet cargarUsuarioTransaConcepOT(string sCodigoEmpresa, string sUsuarioCod, string sTransa, out string sError)
        {//Frm_DefOtrasTransac.cs
            OracleCommand myCMD = new OracleCommand("pk_parametrizacion.p_sifv_usu_transa_cptos_ot", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sUsuarioCod;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_ot_transaccion", OracleDbType.Decimal)).Value = sTransa;
            myCMD.Parameters.Add("c_conf_codigo_cptos_tran_ot", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }


        public DataSet cargarActFinanciera(string sCodigoEmpresa, out string sError)
        {//Frm_usuarioTransa.cs
            OracleCommand myCMD = new OracleCommand("pk_parametrizacion.p_conf_productos_financieros", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("c_conf_productos_financieros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet cargarTipoSocios(string sCodigoEmpresa, out string sError)
        {//Frm_usuarioTransa.cs
            OracleCommand myCMD = new OracleCommand("pk_parametrizacion.p_socios_tipos_socios", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("c_socios_tipos_socios", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet cargarProductosTr(string sCodigoEmpresa, string sCodActFinan, out string sError)
        {//Frm_usuarioTransa.cs
            OracleCommand myCMD = new OracleCommand("pk_parametrizacion.p_conf_productos_tipo_cliente", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_act_financiera", OracleDbType.Decimal)).Value = sCodActFinan;
            myCMD.Parameters.Add("c_conf_productos_tipo_cliente", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet cargarConfTransa(string sCodigoEmpresa, string sCodProduc, string sCodActFinan, string sCodTipoCli, out string sError)
        {//Frm_usuarioTransa.cs
            OracleCommand myCMD = new OracleCommand("pk_parametrizacion.p_conf_transacciones_tn", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = sCodProduc;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_act_financiera", OracleDbType.Decimal)).Value = sCodActFinan;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_tipo_cli", OracleDbType.Decimal)).Value = sCodTipoCli;
            myCMD.Parameters.Add("c_conf_transacciones_tn", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet cargarConceptoTransaPrevio(string sCodigoEmpresa, string sCodProduc, string sCodTransa, string sCodActFinan, string sCodTipoCli, out string sError)
        {//Frm_usuarioTransa.cs
            OracleCommand myCMD = new OracleCommand("pk_parametrizacion.p_conf_codigo_cptos_tran_tn", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = sCodProduc;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_transaccion", OracleDbType.Decimal)).Value = sCodTransa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_act_financiera", OracleDbType.Decimal)).Value = sCodActFinan;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_tipo_cli", OracleDbType.Decimal)).Value = sCodTipoCli;
            myCMD.Parameters.Add("c_conf_codigo_cptos_tran_tn", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet cargarConceptoTransa(string sCodigoEmpresa, string sCodusuario, out string sError)
        {//Frm_usuarioTransa.cs
            OracleCommand myCMD = new OracleCommand("pk_parametrizacion.p_sifv_usuarios_transa_concept", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodusuario;
            myCMD.Parameters.Add("c_sifv_usuarios_transa_concept", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }


        public DataSet cargarUsuarioAgencias(string sCodusuario, out string sError)
        {//Frm_defUsuarioRol.cs
            OracleCommand myCMD = new OracleCommand("pk_parametrizacion.p_sifv_usuarios_agencias", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodusuario;
            myCMD.Parameters.Add("c_sifv_usuarios_agencias", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet cargarUsuarioRoles(string sCodusuario, out string sError)
        {//Frm_defUsuarioRol.cs
            OracleCommand myCMD = new OracleCommand("pk_parametrizacion.p_sifv_usuarios_roles", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodusuario;
            myCMD.Parameters.Add("c_sifv_usuarios_roles", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet cargar_Roles(string sCodigoEmpresa, out string sError)
        {//Frm_defUsuarioRol.cs
            OracleCommand myCMD = new OracleCommand("pk_parametrizacion.p_sifv_roles_de_usuario", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("c_sifv_roles_de_usuario", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }


        public DataSet cargar_AgenciasSi(out string sError)
        {//Frm_usuSucurs.cs
            OracleCommand myCMD = new OracleCommand("pk_parametrizacion.p_sifv_agencias", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("c_sifv_agencias", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet cargar_Usuarios_Agencia(string sCodusuario, string sCodigoEmpresa, out string sError)
        {//Frm_usuSucurs.cs
            OracleCommand myCMD = new OracleCommand("pk_parametrizacion.p_sifv_usuarios_agencia", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodusuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("c_sifv_usuarios_agencia", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }


        //
        public DataSet cargar_Roles_Transac(string sCodRol, string sCodProd, string sCodTran, string sCodigoEmpresa, out string sError)
        {//Frm_rolesTransac.cs
            OracleCommand myCMD = new OracleCommand("pk_parametrizacion.p_sifv_roles_transacciones", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_rol", OracleDbType.NVarchar2, 200)).Value = sCodRol;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = sCodProd;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_transaccion", OracleDbType.Decimal)).Value = sCodTran;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("c_sifv_roles_tranasaciones", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }
        //


        public DataSet cargar_Cabecera_permisos_computas(out string sError)
        {//Frm_MaquinasEquipos.cs
            OracleCommand myCMD = new OracleCommand("pk_parametrizacion.p_conf_cab_permisos_computador", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("c_conf_cab_permisos_computador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet cargar_conf_Permisos(string sCodMaq, out string sError)
        {//Frm_MaquinasEquipos.cs
            OracleCommand myCMD = new OracleCommand("pk_parametrizacion.p_conf_permisos_computador", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_maquina", OracleDbType.NVarchar2, 200)).Value = sCodMaq;
            myCMD.Parameters.Add("c_conf_permisos_computador", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet cargar_opciones_sistema(out string sError)
        {//Frm_opcionesist
            OracleCommand myCMD = new OracleCommand("pk_parametrizacion.p_sifv_opciones_del_sistema", cn);
            myCMD.CommandType = CommandType.StoredProcedure;           
            myCMD.Parameters.Add("c_sifv_opciones_del_sistema", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet cargar_si_opciones_orden(out string sError)
        {//Frm_opcionesist
            OracleCommand myCMD = new OracleCommand("pk_parametrizacion.p_sifv_opciones_orden", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("c_sifv_opciones_orden", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        //

        public DataSet cargar_def_roles_usuario(out string sError)
        {//Frm_RolesdeUsuario.cs
            OracleCommand myCMD = new OracleCommand("pk_parametrizacion.p_sifv_roles_del_usuario", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("c_sifv_roles_del_usuario", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet cargar_modulos_roles_usuario(out string sError)
        {//Frm_RolesdeUsuario.cs
            OracleCommand myCMD = new OracleCommand("pk_parametrizacion.p_conf_modulos_sistema_finan", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("c_conf_modulos_sistema_finan", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet cargar_usuario_sistemas(string sCodigoEmpresa, out string sError)
        {//Frm_UsuarioBD.cs
            OracleCommand myCMD = new OracleCommand("pk_parametrizacion.p_sifv_usuarios_sistema", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            myCMD.Parameters.Add("c_sifv_usuarios_sistema", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet cargar_usuarios_BD(out string sError)
        {//Frm_UsuarioBD.cs
            OracleCommand myCMD = new OracleCommand("pk_parametrizacion.p_sifv_usuarios_del_sistema", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("c_sifv_usuarios_del_sistema", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet cargar_Def_Empresas(out string sError)
        {//Frm_defEmpresas.cs
            OracleCommand myCMD = new OracleCommand("pk_parametrizacion.p_sifv_empresas", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("c_sifv_empresas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet cargar_socios_tipos_socios(string sCodEmp, out string sError)
        {//Frm_defTransaProduct.cs
            OracleCommand myCMD = new OracleCommand("pk_parame_prod_captaciones.p_socios_tipos_socios", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;

            myCMD.Parameters.Add("c_socios_tipos_socios", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet cargar_conf_productos_financieros(string sCodEmp, out string sError)
        {//Frm_defTransaProduct.cs
            OracleCommand myCMD = new OracleCommand("pk_parame_prod_captaciones.p_conf_productos_financieros", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;

            myCMD.Parameters.Add("c_conf_productos_financieros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet cargar_productos_tipo_cliente(string sCodEmp, string sActFinan, out string sError)
        {//Frm_defTransaProduct.cs
            OracleCommand myCMD = new OracleCommand("pk_parame_prod_captaciones.p_conf_productos_tipo_cliente", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_act_financiera", OracleDbType.Decimal)).Value = sActFinan;

            myCMD.Parameters.Add("c_conf_productos_tipo_cliente", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet p_conf_transacciones_tn(string sCodEmp, string sCodMon, string sCodPro, string sTipCli, string sActFin, out string sError)
        {//Frm_defTransaProduct.cs
            OracleCommand myCMD = new OracleCommand("pk_parame_prod_captaciones.p_conf_transacciones_tn", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodMon;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = sCodPro;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_tipo_cli", OracleDbType.Decimal)).Value = sTipCli;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_act_financiera", OracleDbType.Decimal)).Value = sActFin;

            myCMD.Parameters.Add("c_conf_transacciones_tn", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet p_conf_codigo_concepto_tran_tn(string sCodEmp, string sCodMon, string sCodPro, string sCodTran, string sTipCli, string sActFin, out string sError)
        {//Frm_defTransaProduct.cs
            OracleCommand myCMD = new OracleCommand("pk_parame_prod_captaciones.p_conf_codigo_concepto_tran_tn", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodMon;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = sCodPro;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_transaccion", OracleDbType.Decimal)).Value = sCodTran;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_tipo_cli", OracleDbType.Decimal)).Value = sTipCli;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_act_financiera", OracleDbType.Decimal)).Value = sActFin;

            myCMD.Parameters.Add("c_conf_codigo_concepto_tran_tn", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        /////////

        public DataSet p_sifv_permisos_x_rol(string sCodEmp, string sCodRol, out string sError)
        {//Frm_permisosXrole.cs
            OracleCommand myCMD = new OracleCommand("pk_parametrizacion.p_sifv_permisos_x_rol", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_rol", OracleDbType.NVarchar2, 200)).Value = sCodRol;         

            myCMD.Parameters.Add("c_sifv_permisos_x_rol", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet p_sifv_opciones_del_sistema(out string sError)
        {//Frm_permisosXrole.cs
            OracleCommand myCMD = new OracleCommand("pk_parametrizacion.p_sifv_opciones_del_sistema", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("c_sifv_opciones_del_sistema", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet p_seg_auditoria_acceso_sistema(string sNomusuarioSist, string sCoduser, string sCodEmp, out string sError)
        {//Frm_permisosXrole.cs
            OracleCommand myCMD = new OracleCommand("pk_parametrizacion.p_seg_auditoria_acceso_sistema", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_usu_sistema", OracleDbType.NVarchar2, 200)).Value = sNomusuarioSist;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_usuario", OracleDbType.NVarchar2, 200)).Value = sCoduser;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;

            myCMD.Parameters.Add("c_seg_aud_acceso_sistema", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet p_sifv_op_del_sistema_x_rol(string sCodRol, out string sError)
        {//Frm_permisosXrole.cs
            OracleCommand myCMD = new OracleCommand("pk_parametrizacion.p_sifv_op_del_sistema_x_rol", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_rol", OracleDbType.NVarchar2, 200)).Value = sCodRol;

            myCMD.Parameters.Add("c_sifv_permisos_x_rol", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        //

        public DataSet p_conf_tipos_transacciones(out string sError)
        {//Frm_defTransaProdduct.cs
            OracleCommand myCMD = new OracleCommand("pk_parame_prod_captaciones.p_conf_tipos_transacciones", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("c_conf_tipos_transacciones", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet p_conf_tipos_productos_capta(string sCodEmp, string sCodProd, string sCodActFin, out string sError)
        {//Frm_permisosXrole.cs
            OracleCommand myCMD = new OracleCommand("pk_parame_prod_captaciones.p_conf_tipos_productos_capta", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = sCodProd;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_act_financiera", OracleDbType.Decimal)).Value = sCodActFin;

            myCMD.Parameters.Add("c_conf_tipos_productos_capta", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }


        public DataSet p_conf_costo_administrat_capta(string sCodEmp, string sCodMon, string sCodCaptaVis, string sCodProd, string sCodActFinan, string sCodTipCli, out string sError)
        {//Frm_TransaProdduct.cs
            OracleCommand myCMD = new OracleCommand("pk_parame_prod_captaciones.p_conf_costo_administrat_capta", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodMon;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_capta_vista", OracleDbType.Decimal)).Value = sCodCaptaVis;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = sCodProd;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_act_financiera", OracleDbType.Decimal)).Value = sCodActFinan;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_tipo_cli", OracleDbType.Decimal)).Value = sCodTipCli;

            myCMD.Parameters.Add("c_conf_costo_administrat_capta", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet p_conf_interes_productos_capta(string sCodEmp, string sCodProduc, string sCodCaptaVis, string sCodActFinan, string sCodMnoed, out string sError)
        {//Frm_TransaProdduct.cs
            OracleCommand myCMD = new OracleCommand("pk_parame_prod_captaciones.p_conf_interes_productos_capta", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = sCodProduc;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_capta_vista", OracleDbType.Decimal)).Value = sCodCaptaVis;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_act_financiera", OracleDbType.Decimal)).Value = sCodActFinan;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodMnoed;


            myCMD.Parameters.Add("c_conf_interes_productos_capta", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet p_conf_rangos_calc_int_capta(string sCodEmp, string sCodProduc, string sCodCaptaVis, string sCodActFinan, string sCodMoned, 
            string sTipInCaptaVista, out string sError)
        {//Frm_TransaProdduct.cs
            OracleCommand myCMD = new OracleCommand("pk_parame_prod_captaciones.p_conf_rangos_calc_int_capta", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = sCodProduc;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_capta_vista", OracleDbType.Decimal)).Value = sCodCaptaVis;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_act_financiera", OracleDbType.Decimal)).Value = sCodActFinan;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodMoned;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_tip_int_capta_vista", OracleDbType.Decimal)).Value = sTipInCaptaVista;
            //myCMD.Parameters.Add(new OracleParameter("pn_codigo_rango", OracleDbType.Decimal)).Value = sCodRango;

            myCMD.Parameters.Add("c_conf_rangos_calc_int_capta", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        //****************************************************************************************************************+
        //AÚN NO UTILIZADOS (QUITAR ESTA ETIQUETA AL UTILIZAR)

        public DataSet p_conf_capitalizacion_capta(string sCodEmp, string sCodProduc, string sCodCaptaVis, string sCodActFinan, string sCodMoned, out string sError)
        {//Frm_TransaProdduct.cs
            OracleCommand myCMD = new OracleCommand("pk_parame_prod_captaciones.p_conf_capitalizacion_capta", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = sCodProduc;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_capta_vista", OracleDbType.Decimal)).Value = sCodCaptaVis;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_act_financiera", OracleDbType.Decimal)).Value = sCodActFinan;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodMoned;

            myCMD.Parameters.Add("c_conf_capitalizacion_capta", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

       


    }
}
