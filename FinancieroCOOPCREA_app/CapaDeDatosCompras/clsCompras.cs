using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
using CapaDatosObjetos;
using CapaDeDatos;
using System.Web.UI;

namespace CapaDeDatosCompras
{
    public class clsCompras : clsConectar
    {
        public clsCompras(objGeneral obj)
            : base(obj)
        { }


        //....................................................................................................................................................
        //....................................................................................................................................................
        //....................................................................................................................................................
        //..............................................................CONSULTAS.............................................................................
        //....................................................................................................................................................
        //....................................................................................................................................................
        //....................................................................................................................................................
        //....................................................................................................................................................

        public DataSet CargaDatosSQL(string sQl, out string sError)
        {
            OracleCommand myCMD = new OracleCommand(sQl, cn);
            myCMD.CommandType = CommandType.Text;
            return DevolverDatasetFunciones(myCMD, out sError);
        }

        public DataSet cargarProveedor(string sCod, string sNom, string sCed, out string sError)
        {//
            OracleCommand myCMD = new OracleCommand("pk_compras_proveedores.p_obtiene_proveedor", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pv_filtro_codigo", OracleDbType.Decimal)).Value = sCod;
            myCMD.Parameters.Add(new OracleParameter("pv_filtro_nombres", OracleDbType.NVarchar2, 200)).Value = sNom;
            myCMD.Parameters.Add(new OracleParameter("pv_filtro_cedula", OracleDbType.NVarchar2, 200)).Value = sCed;

            myCMD.Parameters.Add("c_obtiene_proveedor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet cargarTipoContribuyente(out string sError)
        {//
            OracleCommand myCMD = new OracleCommand("pk_compras_proveedores.p_obtiene_tipo_contribuyente", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("c_tipo_contribuyente", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet p_obtiene_producto(string sCod, string sDesc, out string sError)
        {//
            OracleCommand myCMD = new OracleCommand("pk_compras_productos.p_obtiene_producto", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pv_filtro_codigo", OracleDbType.NVarchar2, 200)).Value = sCod;
            myCMD.Parameters.Add(new OracleParameter("pv_filtro_descripcion", OracleDbType.NVarchar2, 200)).Value = sDesc;

            myCMD.Parameters.Add("c_obtiene_producto", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet p_obtiene_cuentas_inventario(string sCodEmp, string sCodSuc, string sCodPeri, out string sError)
        {//
            OracleCommand myCMD = new OracleCommand("pk_compras_productos.p_obtiene_cuentas_inventario", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_sucursal", OracleDbType.Decimal)).Value = sCodSuc;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_periodo", OracleDbType.Decimal)).Value = sCodPeri;

            myCMD.Parameters.Add("c_obtiene_cuenta", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet p_obtiene_grupos(string sCodEmp, out string sError)
        {//
            OracleCommand myCMD = new OracleCommand("pk_compras_productos.p_obtiene_grupos", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;

            myCMD.Parameters.Add("c_obtiene_grupo", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet p_obtiene_tipo_documentos(string sCodEmp, string sCodAge, string sCodSuc, out string sError)
        {//
            OracleCommand myCMD = new OracleCommand("pk_compras.p_obtiene_tipo_documentos", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodAge;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodSuc;

            myCMD.Parameters.Add("c_obtiene_tipo_doc", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet p_obtiene_proveedores(string sCodEmp, out string sError)
        {//
            OracleCommand myCMD = new OracleCommand("pk_compras.p_obtiene_proveedores", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;

            myCMD.Parameters.Add("c_obtiene_proveedor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet p_obtiene_comprobantes(out string sError)
        {//
            OracleCommand myCMD = new OracleCommand("pk_compras.p_obtiene_comprobantes", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("c_obtiene_comprobantes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet p_obtiene_sustento_tributario(out string sError)
        {//
            OracleCommand myCMD = new OracleCommand("pk_compras.p_obtiene_sustento_tributario", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("c_obtiene_sustento_tributario", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet p_obtiene_bodegas(string sCodEmp, string sCodAge, string sCodSuc, out string sError)
        {//
            OracleCommand myCMD = new OracleCommand("pk_compras.p_obtiene_bodegas", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodAge;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodSuc;

            myCMD.Parameters.Add("c_obtiene_bodegas", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet p_obtiene_parametro(string sCodEmp, string sCodPar, out string sError)
        {//
            OracleCommand myCMD = new OracleCommand("pk_compras.p_obtiene_parametro", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("p_par_codigo", OracleDbType.NVarchar2, 200)).Value = sCodPar;

            myCMD.Parameters.Add("c_obtiene_parametro", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet p_obtiene_con_parametros(string sCodEmp, string sCodSuc, string sCodPerio, string sCodParMod, out string sError)
        {//
            OracleCommand myCMD = new OracleCommand("pk_compras.p_obtiene_con_parametros", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodSuc;
            myCMD.Parameters.Add(new OracleParameter("p_per_codigo", OracleDbType.NVarchar2, 200)).Value = sCodPerio;
            myCMD.Parameters.Add(new OracleParameter("p_par_modulo", OracleDbType.NVarchar2, 200)).Value = sCodParMod;

            myCMD.Parameters.Add("c_obtiene_con_parametros", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }



        //....................................................................................................................................................
        //....................................................................................................................................................
        //....................................................................................................................................................
        //..............................................................OPERACIONES...........................................................................
        //....................................................................................................................................................
        //....................................................................................................................................................
        //....................................................................................................................................................
        //....................................................................................................................................................


        public Boolean p_ingreso_proveedor(string sCodigoEmpresa, string sCodigoAgencia, string sCodigoSucursal, string sCodUsuario, string sRazonSoc,
            string sProvRepre, string sCodDirec, string sCallePrin, string sTelefs, string sCodiden, string sNumiden, string sMail, string sWeb, string sFechIng,
            string sContEsp, string sNumCasa, string sCallSec, string sRetIVA, string sRISE, string sNumAutorizaFac,
            string sTipoFormaPago, string sTipoInsFinanciera, string sCodigoInsFinanciera, string sTipoCuenta, string sNumeroCuenta, string sNomDuenioCuenta, string sNumIdDuenio,
            string sCuenNueroCuenta, string sIdRepLegal, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_compras_proveedores.p_ingreso_proveedor";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("p_prov_nombres_razon_soc", OracleDbType.NVarchar2, 200)).Value = sRazonSoc;
            myCMD.Parameters.Add(new OracleParameter("p_prov_representante", OracleDbType.NVarchar2, 200)).Value = sProvRepre;
            myCMD.Parameters.Add(new OracleParameter("p_prov_codigo_direccion", OracleDbType.NVarchar2, 200)).Value = sCodDirec;
            myCMD.Parameters.Add(new OracleParameter("p_prov_calle_principal", OracleDbType.NVarchar2, 200)).Value = sCallePrin;
            myCMD.Parameters.Add(new OracleParameter("p_prov_telefonos", OracleDbType.NVarchar2, 200)).Value = sTelefs;
            myCMD.Parameters.Add(new OracleParameter("p_codigo_identifica", OracleDbType.NVarchar2, 200)).Value = sCodiden;
            myCMD.Parameters.Add(new OracleParameter("p_prov_numero_identifica", OracleDbType.NVarchar2, 200)).Value = sNumiden;
            myCMD.Parameters.Add(new OracleParameter("p_prov_mail", OracleDbType.NVarchar2, 200)).Value = sMail;
            myCMD.Parameters.Add(new OracleParameter("p_prov_dirweb", OracleDbType.NVarchar2, 200)).Value = sWeb;
            myCMD.Parameters.Add(new OracleParameter("p_prov_fecha_ingreso", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(sFechIng));
            myCMD.Parameters.Add(new OracleParameter("pn_prov_cont_esp", OracleDbType.Decimal)).Value = sContEsp;
            myCMD.Parameters.Add(new OracleParameter("p_prov_numero_casa", OracleDbType.NVarchar2, 200)).Value = sNumCasa;
            myCMD.Parameters.Add(new OracleParameter("p_prov_calle_secundaria", OracleDbType.NVarchar2, 200)).Value = sCallSec;
            myCMD.Parameters.Add(new OracleParameter("p_prov_retiene_iva", OracleDbType.NVarchar2, 200)).Value = sRetIVA;
            myCMD.Parameters.Add(new OracleParameter("p_prov_tiene_rise", OracleDbType.NVarchar2, 200)).Value = sRISE;
            myCMD.Parameters.Add(new OracleParameter("p_num_autoriza_fac", OracleDbType.NVarchar2, 200)).Value = sNumAutorizaFac;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_doc_codigo", OracleDbType.NVarchar2, 200)).Value = sTipoFormaPago;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_ins_finan", OracleDbType.NVarchar2, 200)).Value = sTipoInsFinanciera;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_ins_finan", OracleDbType.NVarchar2, 200)).Value = sCodigoInsFinanciera;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_cuenta", OracleDbType.NVarchar2, 200)).Value = sTipoCuenta;
            myCMD.Parameters.Add(new OracleParameter("pv_numero_cuenta", OracleDbType.NVarchar2, 200)).Value = sNumeroCuenta;
            myCMD.Parameters.Add(new OracleParameter("pv_nom_duenio_cuenta", OracleDbType.NVarchar2, 200)).Value = sNomDuenioCuenta;
            myCMD.Parameters.Add(new OracleParameter("pv_num_id_duenio", OracleDbType.NVarchar2, 200)).Value = sNumIdDuenio;
            myCMD.Parameters.Add(new OracleParameter("pn_cuen_numero_cuenta", OracleDbType.Decimal)).Value = sCuenNueroCuenta.Equals("") ? "0" : sCuenNueroCuenta;
            myCMD.Parameters.Add(new OracleParameter("pv_numidenreplegal", OracleDbType.NVarchar2, 200)).Value = sIdRepLegal;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Err", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }


        public Boolean p_elimina_proveedor(string sCodigo, string sCodigoUsuario, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_compras_proveedores.p_elimina_proveedor";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("p_prov_codigo", OracleDbType.NVarchar2, 200)).Value = sCodigo;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            
            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }


        public Boolean p_modifica_proveedor(string sProvCod, string sCodigoEmpresa, string sCodigoAgencia, string sCodigoSucursal, string sCodUsuario, string sRazonSoc,
           string sProvRepre, string sCodDirec, string sCallePrin, string sTelefs, string sCodiden, string sNumiden, string sMail, string sWeb,
           string sContEsp, string sNumCasa, string sCallSec, string sRetIVA, string sRISE, string sNumAutorizaFac,
           string sTipoFormaPago, string sTipoInsFinanciera, string sCodigoInsFinanciera, string sTipoCuenta, string sNumeroCuenta, string sNomDuenioCuenta, string sNumIdDuenio,
           string sCuenNueroCuenta,string sIdRepLegal, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_compras_proveedores.p_modifica_proveedor";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("p_prov_codigo", OracleDbType.NVarchar2, 200)).Value = sProvCod;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("p_prov_nombres_razon_soc", OracleDbType.NVarchar2, 200)).Value = sRazonSoc;
            myCMD.Parameters.Add(new OracleParameter("p_prov_representante", OracleDbType.NVarchar2, 200)).Value = sProvRepre;
            myCMD.Parameters.Add(new OracleParameter("p_prov_codigo_direccion", OracleDbType.NVarchar2, 200)).Value = sCodDirec;
            myCMD.Parameters.Add(new OracleParameter("p_prov_calle_principal", OracleDbType.NVarchar2, 200)).Value = sCallePrin;
            myCMD.Parameters.Add(new OracleParameter("p_prov_telefonos", OracleDbType.NVarchar2, 200)).Value = sTelefs;
            myCMD.Parameters.Add(new OracleParameter("p_codigo_identifica", OracleDbType.NVarchar2, 200)).Value = sCodiden;
            myCMD.Parameters.Add(new OracleParameter("p_prov_numero_identifica", OracleDbType.NVarchar2, 200)).Value = sNumiden;
            myCMD.Parameters.Add(new OracleParameter("p_prov_mail", OracleDbType.NVarchar2, 200)).Value = sMail;
            myCMD.Parameters.Add(new OracleParameter("p_prov_dirweb", OracleDbType.NVarchar2, 200)).Value = sWeb;

            myCMD.Parameters.Add(new OracleParameter("pn_prov_cont_esp", OracleDbType.Decimal)).Value = sContEsp;
            myCMD.Parameters.Add(new OracleParameter("p_prov_numero_casa", OracleDbType.NVarchar2, 200)).Value = sNumCasa;
            myCMD.Parameters.Add(new OracleParameter("p_prov_calle_secundaria", OracleDbType.NVarchar2, 200)).Value = sCallSec;
            myCMD.Parameters.Add(new OracleParameter("p_prov_retiene_iva", OracleDbType.NVarchar2, 200)).Value = sRetIVA;
            myCMD.Parameters.Add(new OracleParameter("p_prov_tiene_rise", OracleDbType.NVarchar2, 200)).Value = sRISE;
            myCMD.Parameters.Add(new OracleParameter("p_num_autoriza_fac", OracleDbType.NVarchar2, 200)).Value = sNumAutorizaFac;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_doc_codigo", OracleDbType.NVarchar2, 200)).Value = sTipoFormaPago;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_ins_finan", OracleDbType.NVarchar2, 200)).Value = sTipoInsFinanciera;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_ins_finan", OracleDbType.NVarchar2, 200)).Value = sCodigoInsFinanciera;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_cuenta", OracleDbType.NVarchar2, 200)).Value = sTipoCuenta;
            myCMD.Parameters.Add(new OracleParameter("pv_numero_cuenta", OracleDbType.NVarchar2, 200)).Value = sNumeroCuenta;
            myCMD.Parameters.Add(new OracleParameter("pv_nom_duenio_cuenta", OracleDbType.NVarchar2, 200)).Value = sNomDuenioCuenta;
            myCMD.Parameters.Add(new OracleParameter("pv_num_id_duenio", OracleDbType.NVarchar2, 200)).Value = sNumIdDuenio;
            myCMD.Parameters.Add(new OracleParameter("pn_cuen_numero_cuenta", OracleDbType.Decimal)).Value = sCuenNueroCuenta.Equals("") ? "0" : sCuenNueroCuenta;
            myCMD.Parameters.Add(new OracleParameter("pv_numidenreplegal", OracleDbType.NVarchar2, 200)).Value = sIdRepLegal;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            //sPVError = Convert.ToString(paramter1.Value);
            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }

        //***********************************************************************************************************************************************************

        public Boolean p_ingreso_producto(string sCodigoEmpresa, string sCodigoAgencia, string sCodigoSucursal, string sCodUsuario, string sProdCod,
         string sProdCodRef, string sProdDesc, string sProdUniMed, string sGrupCod, string sProdRef, string sNumUnid, string sProdVidUtil, string sProdIva,
         string sAfecInvent, string sCambiaDesc, string sFecIngre, string sCueCod, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_compras_productos.p_ingreso_producto";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodUsuario;

            myCMD.Parameters.Add(new OracleParameter("p_prod_codigo", OracleDbType.NVarchar2, 200)).Value = sProdCod;
            myCMD.Parameters.Add(new OracleParameter("p_prod_codigo_ref", OracleDbType.NVarchar2, 200)).Value = sProdCodRef;
            myCMD.Parameters.Add(new OracleParameter("p_prod_descripcion", OracleDbType.NVarchar2, 200)).Value = sProdDesc;
            myCMD.Parameters.Add(new OracleParameter("p_prod_unidad_medida", OracleDbType.NVarchar2, 200)).Value = sProdUniMed;
            myCMD.Parameters.Add(new OracleParameter("p_grup_codigo", OracleDbType.NVarchar2, 200)).Value = sGrupCod;
            myCMD.Parameters.Add(new OracleParameter("p_prod_referencia", OracleDbType.NVarchar2, 200)).Value = sProdRef;
            myCMD.Parameters.Add(new OracleParameter("pn_prod_numero_unid", OracleDbType.Decimal)).Value = sNumUnid;
            myCMD.Parameters.Add(new OracleParameter("pn_prod_vida_util", OracleDbType.Decimal)).Value = sProdVidUtil;
            myCMD.Parameters.Add(new OracleParameter("pn_prod_iva", OracleDbType.Decimal)).Value = sProdIva;
            myCMD.Parameters.Add(new OracleParameter("pn_prod_afecta_inventario", OracleDbType.Decimal)).Value = sAfecInvent;
            myCMD.Parameters.Add(new OracleParameter("pn_prod_cambia_descripcion", OracleDbType.Decimal)).Value = sCambiaDesc;
            myCMD.Parameters.Add(new OracleParameter("p_prod_fecha_ingreso", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(sFecIngre));
            myCMD.Parameters.Add(new OracleParameter("p_cue_codigo", OracleDbType.NVarchar2, 200)).Value = sCueCod;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            //sPVError = Convert.ToString(paramter1.Value);
            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }

        public Boolean p_modifica_producto(string sCodigoEmpresa, string sCodigoAgencia, string sCodigoSucursal, string sCodUsuario, string sProdCod,
        string sProdCodRef, string sProdDesc, string sProdUniMed, string sGrupCod, string sProdRef, string sNumUnid, string sProdVidUtil, string sProdIva,
        string sAfecInvent, string sCambiaDesc, string sFecIngre, string sCueCod, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_compras_productos.p_modifica_producto";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodUsuario;

            myCMD.Parameters.Add(new OracleParameter("p_prod_codigo", OracleDbType.NVarchar2, 200)).Value = sProdCod;
            myCMD.Parameters.Add(new OracleParameter("p_prod_codigo_ref", OracleDbType.NVarchar2, 200)).Value = sProdCodRef;
            myCMD.Parameters.Add(new OracleParameter("p_prod_descripcion", OracleDbType.NVarchar2, 200)).Value = sProdDesc;
            myCMD.Parameters.Add(new OracleParameter("p_prod_unidad_medida", OracleDbType.NVarchar2, 200)).Value = sProdUniMed;
            myCMD.Parameters.Add(new OracleParameter("p_grup_codigo", OracleDbType.NVarchar2, 200)).Value = sGrupCod;
            myCMD.Parameters.Add(new OracleParameter("p_prod_referencia", OracleDbType.NVarchar2, 200)).Value = sProdRef;
            myCMD.Parameters.Add(new OracleParameter("pn_prod_numero_unid", OracleDbType.Decimal)).Value = sNumUnid;
            myCMD.Parameters.Add(new OracleParameter("pn_prod_vida_util", OracleDbType.Decimal)).Value = sProdVidUtil;
            myCMD.Parameters.Add(new OracleParameter("pn_prod_iva", OracleDbType.Decimal)).Value = sProdIva;
            myCMD.Parameters.Add(new OracleParameter("pn_prod_afecta_inventario", OracleDbType.Decimal)).Value = sAfecInvent;
            myCMD.Parameters.Add(new OracleParameter("pn_prod_cambia_descripcion", OracleDbType.Decimal)).Value = sCambiaDesc;
            myCMD.Parameters.Add(new OracleParameter("p_prod_fecha_ingreso", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(sFecIngre));
            myCMD.Parameters.Add(new OracleParameter("p_cue_codigo", OracleDbType.NVarchar2, 200)).Value = sCueCod;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            //sPVError = Convert.ToString(paramter1.Value);
            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }

        public Boolean p_elimina_producto(string sCodigo, string sCodigoUsuario, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_compras_productos.p_elimina_producto";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("p_prod_codigo", OracleDbType.NVarchar2, 200)).Value = sCodigo;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            
            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            
            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }

        //******************************************************************************************************************************************

        public DataSet cargarTipoIdentifica(out string sError)
        {//
            OracleCommand myCMD = new OracleCommand("pk_compras_proveedores.p_obtiene_tipo_identifica", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("c_tipo_identifica", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public Boolean p_ingreso_compras(string snumComm, string sCodigoEmpresa, string sCodigoAgencia, string sCodigoSucursal, string sCodUsuario, string sn_bod_codigo,
           string s_prov_codigo, string sAutorizacionSRI, string s_ccom_num_fac_establ, string s_ccom_num_fac_puntoemit, string s_ccom_num_fac_secuencia, string s_tipo_doc_codigo,
           string s_codigo_sustento, string sn_ccom_afecta_inventario, string sn_ccom_subtot_iva, string sn_ccom_subtot_sin_iva, string sn_ccom_porc_iva,
           string sn_ccom_valor_iva, string sn_ccom_porc_trans, string sn_ccom_valor_trans, string sn_ccom_descgen_iva_por, string sn_ccom_descgen_iva_val,
           string sn_ccom_descgen_s_iva_por, string sn_ccom_descgen_s_iva_val, string sn_ccom_total, string sn_ccom_retiva, string sn_ccom_retfue,
           string s_ccom_fecha_emision, string s_ccom_fecha_registro, string sn_ccom_trans_iva, string s_ccom_num_autori_sri_fact, string s_ccom_fechacaducafactura,
           string sn_ccom_baseimponibleice, string sn_cod_porcentaje_ice, string sn_ccom_porcentajeice, string sn_ccom_valorice, string s_codigo_tipo_comprob,
           string sn_ccom_saldo_compra, string s_ccom_pagolocext, string s_ccom_paisefecpago, string s_ccom_aplicconvdobtrib, string s_ccompagextsujretnorleg,
           DataTable dt,
           out string s_ccom_documento, out string sPVError, string sFormaPago, string sNotaCredito, string valorExcentoIVA, out string sError)//nuevo record!!
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_compras.P_INGRESO_COMPRAS_CABECERA";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_bod_codigo", OracleDbType.Decimal)).Value = sn_bod_codigo;
            myCMD.Parameters.Add(new OracleParameter("p_prov_codigo", OracleDbType.NVarchar2, 200)).Value = s_prov_codigo;
            myCMD.Parameters.Add(new OracleParameter("P_AUTORIZACION_SRI", OracleDbType.NVarchar2, 200)).Value = sAutorizacionSRI;
            myCMD.Parameters.Add(new OracleParameter("p_ccom_num_fac_establ", OracleDbType.NVarchar2, 200)).Value = s_ccom_num_fac_establ;
            myCMD.Parameters.Add(new OracleParameter("p_ccom_num_fac_puntoemit", OracleDbType.NVarchar2, 200)).Value = s_ccom_num_fac_puntoemit;
            myCMD.Parameters.Add(new OracleParameter("p_ccom_num_fac_secuencia", OracleDbType.NVarchar2, 200)).Value = s_ccom_num_fac_secuencia;
            myCMD.Parameters.Add(new OracleParameter("p_tipo_doc_codigo", OracleDbType.NVarchar2, 200)).Value = s_tipo_doc_codigo;
            myCMD.Parameters.Add(new OracleParameter("p_codigo_sustento", OracleDbType.NVarchar2, 200)).Value = s_codigo_sustento;
            myCMD.Parameters.Add(new OracleParameter("pn_ccom_afecta_inventario", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sn_ccom_afecta_inventario, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("pn_ccom_subtot_iva", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sn_ccom_subtot_iva, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("pn_ccom_subtot_sin_iva", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sn_ccom_subtot_sin_iva, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("pn_ccom_porc_iva", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sn_ccom_porc_iva, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("pn_ccom_valor_iva", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sn_ccom_valor_iva, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("pn_ccom_porc_trans", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sn_ccom_porc_trans, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("pn_ccom_valor_trans", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sn_ccom_valor_trans, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("pn_ccom_descgen_iva_por", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sn_ccom_descgen_iva_por, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("pn_ccom_descgen_iva_val", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sn_ccom_descgen_iva_val, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("pn_ccom_descgen_s_iva_por", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sn_ccom_descgen_s_iva_por, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("pn_ccom_descgen_s_iva_val", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sn_ccom_descgen_s_iva_val, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("pn_ccom_total", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sn_ccom_total, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("pn_ccom_retiva", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sn_ccom_retiva, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("pn_ccom_retfue", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sn_ccom_retfue, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("p_ccom_fecha_emision", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(s_ccom_fecha_emision));
            myCMD.Parameters.Add(new OracleParameter("p_ccom_fecha_registro", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(s_ccom_fecha_registro));
            myCMD.Parameters.Add(new OracleParameter("PN_CCOM_TRANS_IVA", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sn_ccom_trans_iva, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("p_ccom_num_autori_sri_fact", OracleDbType.NVarchar2, 200)).Value = s_ccom_num_autori_sri_fact;
            myCMD.Parameters.Add(new OracleParameter("p_ccom_fechacaducafactura", OracleDbType.NVarchar2, 200)).Value = s_ccom_fechacaducafactura;
            myCMD.Parameters.Add(new OracleParameter("pn_ccom_baseimponibleice", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sn_ccom_baseimponibleice, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("pn_cod_porcentaje_ice", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sn_cod_porcentaje_ice, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("pn_ccom_porcentajeice", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sn_ccom_porcentajeice, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("pn_ccom_valorice", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sn_ccom_valorice, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("p_codigo_tipo_comprob", OracleDbType.NVarchar2, 200)).Value = s_codigo_tipo_comprob;
            myCMD.Parameters.Add(new OracleParameter("pn_ccom_saldo_compra", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sn_ccom_saldo_compra, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("PV_CCOM_PAGOLOCEXT", OracleDbType.NVarchar2, 200)).Value = s_ccom_pagolocext;
            myCMD.Parameters.Add(new OracleParameter("PV_CCOM_PAISEFECPAGO", OracleDbType.NVarchar2, 200)).Value = s_ccom_paisefecpago;
            myCMD.Parameters.Add(new OracleParameter("PV_CCOM_APLICCONVDOBTRIB", OracleDbType.NVarchar2, 200)).Value = s_ccom_aplicconvdobtrib;
            myCMD.Parameters.Add(new OracleParameter("PV_CCOM_PAGEXTSUJRETNORLEG", OracleDbType.NVarchar2, 200)).Value = s_ccompagextsujretnorleg;

            OracleParameter paramter1 = myCMD.Parameters.Add("p_ccom_documento", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.InputOutput;
            paramter1.Value = snumComm;

            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_FORMA_PAGO", OracleDbType.NVarchar2, 200)).Value = sFormaPago;

            myCMD.Parameters.Add(new OracleParameter("PV_CCOM_DOCUMENTO_NOTA_CRED", OracleDbType.NVarchar2, 200)).Value = sNotaCredito;
            myCMD.Parameters.Add(new OracleParameter("PN_CCOM_SUBTOT_EXCENTO_IVA", OracleDbType.Decimal)).Value = valorExcentoIVA;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            s_ccom_documento = Convert.ToString(paramter1.Value);
            //sPVError = Convert.ToString(paramter2.Value);
            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (r && sPVError.Trim().Length == 0)
            {
                if (dt != null)//&& snumComm.Trim().Length == 0
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "pk_compras.P_INGRESO_COMPRAS_DETALLE";
                        myCMD.CommandType = CommandType.StoredProcedure;
                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_AGENCIA", OracleDbType.Decimal)).Value = sCodigoAgencia;
                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = sCodigoSucursal;
                        myCMD.Parameters.Add(new OracleParameter("PN_CCOM_DOCUMENTO", OracleDbType.Decimal)).Value = s_ccom_documento;
                        myCMD.Parameters.Add(new OracleParameter("PN_BOD_CODIGO", OracleDbType.Decimal)).Value = sn_bod_codigo;
                        myCMD.Parameters.Add(new OracleParameter("PN_DCOM_IVA", OracleDbType.Decimal)).Value = dt.Rows[i]["iva"].ToString().Equals("S") ? 1 : 0;
                        myCMD.Parameters.Add(new OracleParameter("PN_DCOM_COSTO_UNI", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["costototal"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("PV_TIPO_ITEM", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["tipoitem"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("PV_DCOM_RET", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["ret"].ToString().Equals("S") ? 1 : 0;
                        myCMD.Parameters.Add(new OracleParameter("PN_NUM_LINEA", OracleDbType.Decimal)).Value = dt.Rows[i]["numero"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("PN_DCOM_INC_IVA_GAS_COMP", OracleDbType.Decimal)).Value = dt.Rows[i]["ivagasto"].ToString().Equals("S") ? 1 : 0;
                        myCMD.Parameters.Add(new OracleParameter("PV_DCOM_GAS_ACT", OracleDbType.NVarchar2, 20)).Value = dt.Rows[i]["detalle"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("PV_EXCENTO_IVA", OracleDbType.NVarchar2, 20)).Value = dt.Rows[i]["excento_iva"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("PN_VALOR_EXCENTO_IVA", OracleDbType.Decimal)).Value = dt.Rows[i]["valor_excento_iva"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_TIPO_IVA", OracleDbType.NVarchar2,200)).Value = dt.Rows[i]["codigo_tipo_iva"].ToString();

                        paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter2.Direction = ParameterDirection.Output;
                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                        //sPVError = Convert.ToString(paramter2.Value);
                        sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

                        if (!r || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }


                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_BANDEJA_FACTURAS.P_GUARDA_COMPRA_BANDEJA";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodUsuario;
                myCMD.Parameters.Add(new OracleParameter("pv_numero_factura", OracleDbType.NVarchar2, 20)).Value = s_ccom_num_fac_establ + "-" + s_ccom_num_fac_puntoemit + "-" + s_ccom_num_fac_secuencia;
                myCMD.Parameters.Add(new OracleParameter("Pn_prov_codigo", OracleDbType.Decimal)).Value = s_prov_codigo;
                myCMD.Parameters.Add(new OracleParameter("Pv_numero_compra", OracleDbType.NVarchar2, 100)).Value = s_ccom_documento;

                paramter2 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
                paramter2.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

                if (!r || sPVError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                myTrans.Commit();
            }
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }

        public DataSet CargarDatosP_LISTADO_COMPRAS(string sCodigoEmpresa, string sCodigoAgencia, string sCodigoSucursal, string sCodigoProveedor,
                                string sFechaInicio, string sFechaFinal, string sCodigoNumero, string sTipo, out string sError)
        {//
            OracleCommand myCMD = new OracleCommand("pk_compras.P_LISTADO_COMPRAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_AGENCIA", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_PROVEDOR", OracleDbType.Decimal)).Value = sCodigoProveedor;
            myCMD.Parameters.Add(new OracleParameter("PV_FECHA_INICIO", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicio).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("PV_FECHA_FINAL", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("PV_NUMERO_COM", OracleDbType.NVarchar2, 20)).Value = sCodigoNumero;
            myCMD.Parameters.Add(new OracleParameter("PV_OPCION", OracleDbType.NVarchar2, 20)).Value = sTipo;
            myCMD.Parameters.Add("C_FACTURAS_CABECERA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_FACTURAS_DETALLE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet cargarPais(out string sError)
        {//
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS.p_pais", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("C_OBTIENE_PAIS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public Boolean grabarP_INGRESO_ACTIVOS(string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigodocumento, string sCodigoBodega, string sTipoItem,
                                        string sNumFactura, string sCodigoProveedor, string sNumLinea, string sIva,
                                        DataTable dt, out string sPVError, out string sError)//nuevo record!!
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            Boolean r = true;
            sError = "";
            sPVError = "";

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "pk_compras.P_INGRESO_ACTIVOS";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_AGENCIA", OracleDbType.Decimal)).Value = sCodigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("PV_CCOM_DOCUMENTO", OracleDbType.NVarchar2, 20)).Value = sCodigodocumento;
                myCMD.Parameters.Add(new OracleParameter("PN_BOD_CODIGO", OracleDbType.Decimal)).Value = sCodigoBodega;
                myCMD.Parameters.Add(new OracleParameter("PV_PROD_CODIGO", OracleDbType.NVarchar2, 200)).Value = "1";
                myCMD.Parameters.Add(new OracleParameter("PV_CI_TIPO", OracleDbType.NVarchar2, 200)).Value = sTipoItem;
                myCMD.Parameters.Add(new OracleParameter("PV_CI_FACTURA", OracleDbType.NVarchar2, 200)).Value = sNumFactura;
                myCMD.Parameters.Add(new OracleParameter("PV_PRO_CODIGO", OracleDbType.NVarchar2, 200)).Value = sCodigoProveedor;
                myCMD.Parameters.Add(new OracleParameter("PV_DI_CODIGO", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["SECUENCIAL"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PV_CI_DESCRIPCION", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["DESCRIPCION"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PN_DI_CANTIDAD", OracleDbType.Decimal)).Value = dt.Rows[i]["CANTIDAD"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PN_DI_VALUNI", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["VALOR"].ToString(), out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("PN_DI_VIDAUTIL", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["DI_VIDAUTIL"].ToString(), out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("PN_NUM_LINEA", OracleDbType.Decimal)).Value = i + 1;
                myCMD.Parameters.Add(new OracleParameter("PN_NUM_LINEA_COMP", OracleDbType.Decimal)).Value = sNumLinea;
                myCMD.Parameters.Add(new OracleParameter("PN_DI_IVA", OracleDbType.Decimal)).Value = sIva.Equals("S") ? 1 : 0;
                myCMD.Parameters.Add(new OracleParameter("PV_CUE_CODIGO", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["CODIGOCUENTA"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_GRUPO", OracleDbType.Decimal)).Value = dt.Rows[i]["CODIGO_GRUPO"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PV_TIPO_VIDA_UTIL", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["TIPO_VIDA_UTIL"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUBCLA_ACTIVOS", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["CODIGO_SUBCLA_ACTIVOS"].ToString();
                
                OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                if (!r || sPVError.Length != 0)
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


        public Boolean grabarP_INGRESO_GASTOS(string sCodigoEmpresa, string sCodigoAgencia, string sCodigodocumento, string sCodigoBodega, string sTipoItem,
                                                string sNumFactura, string sCodigoProveedor, string sNumLinea, string sIva,
                                                DataTable dt, out string sError)//nuevo record!!
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            Boolean r = true;
            sError = "";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "pk_compras.P_INGRESO_GASTOS";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_AGENCIA", OracleDbType.Decimal)).Value = sCodigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = dt.Rows[i]["CODIGOSUCURSAL"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PV_CCOM_DOCUMENTO", OracleDbType.NVarchar2, 20)).Value = sCodigodocumento;
                myCMD.Parameters.Add(new OracleParameter("PN_BOD_CODIGO", OracleDbType.Decimal)).Value = sCodigoBodega;
                myCMD.Parameters.Add(new OracleParameter("PV_TIPO_ITEM", OracleDbType.NVarchar2, 20)).Value = sTipoItem;
                myCMD.Parameters.Add(new OracleParameter("PV_CI_FACTURA", OracleDbType.NVarchar2, 200)).Value = sNumFactura;
                myCMD.Parameters.Add(new OracleParameter("PV_PRO_CODIGO", OracleDbType.NVarchar2, 200)).Value = sCodigoProveedor;
                myCMD.Parameters.Add(new OracleParameter("PV_CUE_CODIGO", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["CODIGOCUENTA"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PN_VALORUNI", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["VALOR"].ToString(), out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("PN_NUM_LINEA", OracleDbType.Decimal)).Value = i + 1;
                myCMD.Parameters.Add(new OracleParameter("PN_NUM_LINEA_COMP", OracleDbType.Decimal)).Value = sNumLinea;
                myCMD.Parameters.Add(new OracleParameter("PV_DI_IVA", OracleDbType.NVarchar2, 20)).Value = sIva.Equals("S") ? 1 : 0;
                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                if (!r)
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

        public DataSet CargaP_LISTADO_GASTOS(string sCodEmpresa, string sCodigoProvedor, string sNumFactura, string sTipo, string sNumLinea,string numeroCompra, out string sError)
        {//
            OracleCommand myCMD = new OracleCommand("pk_compras.P_LISTADO_GASTOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_PROVEDOR", OracleDbType.NVarchar2, 200)).Value = sCodigoProvedor;
            myCMD.Parameters.Add(new OracleParameter("NUM_FACTURA", OracleDbType.NVarchar2, 200)).Value = sNumFactura;
            myCMD.Parameters.Add(new OracleParameter("PN_NUM_LINEA_COMP", OracleDbType.Decimal)).Value = sNumLinea;
            myCMD.Parameters.Add(new OracleParameter("TIPO", OracleDbType.NVarchar2, 200)).Value = sTipo;
            myCMD.Parameters.Add(new OracleParameter("PV_CCOM_DOCUMENTO", OracleDbType.NVarchar2, 200)).Value = numeroCompra;

            myCMD.Parameters.Add("C_GASTOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargaP_LISTADO_SUBMINISTROS(string sCodEmpresa, string sNumFactura, string sNumLinea,string codigoCompra, out string sError)
        {//
            OracleCommand myCMD = new OracleCommand("pk_compras.P_LISTADO_SUBMINISTROS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("NUM_FACTURA", OracleDbType.NVarchar2, 200)).Value = sNumFactura;
            myCMD.Parameters.Add(new OracleParameter("PN_NUM_LINEA_COMP", OracleDbType.Decimal)).Value = sNumLinea;
            myCMD.Parameters.Add(new OracleParameter("PV_CCOM_DOCUMENTO", OracleDbType.NVarchar2)).Value = codigoCompra;
            
            myCMD.Parameters.Add("C_SUBMINISTROS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_SUBMINISTROS1", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }
        public DataSet CargaP_LISTADO_ACTIVOS(string sCodEmpresa, string sCodigoProvedor, string sNumFactura, string sTipo, string sNumLinea,string numeroCompra, out string sError)
        {//
            OracleCommand myCMD = new OracleCommand("pk_compras.P_LISTADO_ACTIVOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_PROVEDOR", OracleDbType.NVarchar2, 200)).Value = sCodigoProvedor;
            myCMD.Parameters.Add(new OracleParameter("NUM_FACTURA", OracleDbType.NVarchar2, 200)).Value = sNumFactura;
            myCMD.Parameters.Add(new OracleParameter("PN_NUM_LINEA_COMP", OracleDbType.Decimal)).Value = sNumLinea;
            myCMD.Parameters.Add(new OracleParameter("TIPO", OracleDbType.NVarchar2, 200)).Value = sTipo;
            myCMD.Parameters.Add(new OracleParameter("PV_CCOM_DOCUMENTO", OracleDbType.NVarchar2, 200)).Value = numeroCompra;
            
            myCMD.Parameters.Add("C_ACTIVOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public Boolean grabarP_INGRESO_SUBMINISTROS(string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigoUsuario, string sCodigodocumento,
                                        string sDescripcion, string sFecha, string sCodigoBodega, string sValorIva, string sValorSinIva, string sPorcIva, string sCostoIva,
                                        string sMotivo, string sEstado, string sTotalIngresos, string sCodigoCommDoc, string sNumFactura, string sNumLinea, string sTipoDocumento,
                                        string sIva, DataTable dt, out string sDevTipoDocumento, out string sError)//nuevo record!!
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD = new OracleCommand();
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_compras.P_INGRESO_SUBMINISTROS";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_AGENCIA", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("PV_TIPO_DOCUMENTO", OracleDbType.NVarchar2, 20)).Value = sTipoDocumento;
            myCMD.Parameters.Add(new OracleParameter("PV_DESCRIPCION", OracleDbType.NVarchar2, 200)).Value = sDescripcion;
            myCMD.Parameters.Add(new OracleParameter("PV_FECHA", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(sFecha));
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_BODEGA", OracleDbType.Decimal)).Value = sCodigoBodega;
            myCMD.Parameters.Add(new OracleParameter("PN_VALOR_IVA", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sValorIva, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("PN_VALOR_SIN_IVA", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sValorSinIva, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("PN_PORC_IVA", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sPorcIva, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("PN_COSTO_IVA", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCostoIva, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("PN_MOTIVO", OracleDbType.NVarchar2, 200)).Value = sMotivo;
            myCMD.Parameters.Add(new OracleParameter("PV_ESTADO", OracleDbType.NVarchar2, 20)).Value = sEstado;
            myCMD.Parameters.Add(new OracleParameter("PN_TOTAL_INGRESO", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sTotalIngresos, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("PV_CCOM_DOCUMENTO", OracleDbType.NVarchar2, 20)).Value = sCodigoCommDoc;
            myCMD.Parameters.Add(new OracleParameter("PV_CI_FACTURA", OracleDbType.NVarchar2, 200)).Value = sNumFactura;
            myCMD.Parameters.Add(new OracleParameter("PN_NUM_LINEA", OracleDbType.Decimal)).Value = sNumLinea;

            OracleParameter paramter = myCMD.Parameters.Add("PV_CODIGO_DOCUMENTO", OracleDbType.NVarchar2, 20);
            paramter.Direction = ParameterDirection.InputOutput;
            paramter.Value = sCodigodocumento;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            if (!r)
            {
                myTrans.Rollback();
                cn.Close();
                sDevTipoDocumento = "";
                return r;
            }

            sDevTipoDocumento = paramter.Value.ToString();

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "pk_compras.P_INGRESO_SUBMINISTROS_DETALLE";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_AGENCIA", OracleDbType.Decimal)).Value = sCodigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_DOCUMENTO", OracleDbType.NVarchar2, 20)).Value = sDevTipoDocumento;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_BODEGA", OracleDbType.Decimal)).Value = sCodigoBodega;
                myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_PRODUCTO", OracleDbType.NVarchar2, 20)).Value = dt.Rows[i]["CODIGOPROD"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PN_CANTIDAD", OracleDbType.Decimal)).Value = dt.Rows[i]["CANTIDAD"].ToString();
                myCMD.Parameters.Add(new OracleParameter("PV_IVA", OracleDbType.NVarchar2, 200)).Value = sIva.Equals("S") ? 1 : 0;
                myCMD.Parameters.Add(new OracleParameter("PN_COSTO", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["COSTOUNI"].ToString(), out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("PV_TIPO_DOCUMENTO", OracleDbType.NVarchar2, 200)).Value = sTipoDocumento;
                myCMD.Parameters.Add(new OracleParameter("PN_TOTAL_REGISTRO", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["TOTALREG"].ToString(), out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("PD_FECHA", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(sFecha));
                myCMD.Parameters.Add(new OracleParameter("PV_ESTADO", OracleDbType.NVarchar2, 20)).Value = sEstado;
                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                if (!r)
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

        public Boolean grabarP_CONTA_COMPRAS(string sCodigoEmpresa, string sCodigoSucursal, string sCodigoUsuario, string sCodProv, string sCodigodocumento,
                                            out string sPVError, out string sError)//nuevo record!!
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD = new OracleCommand();
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_compras.P_CONTA_COMPRAS";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("PV_PROV_CODIGO", OracleDbType.NVarchar2, 200)).Value = sCodProv;
            myCMD.Parameters.Add(new OracleParameter("PV_CCOM_DOCUMENTO", OracleDbType.NVarchar2, 200)).Value = sCodigodocumento;
            OracleParameter paramter = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sPVError = paramter.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter.Value.ToString();
            
            if (!r || sPVError.Length != 0 || sError.Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            //***ACTIVOS FIJOS
            myCMD = new OracleCommand();
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_ACTIVOSFIJOS.P_ACTUALIZA_DET_SOLI_COMPRA";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pv_numero_compra", OracleDbType.NVarchar2)).Value = sCodigodocumento;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_codigo_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            if (!r || sPVError.Trim().Length != 0 || sError.Trim().Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            //****SUMINISTROS
            myCMD = new OracleCommand();
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_COMPRAS_PRODUCTOS.P_ACTUALIZA_COMPRA_SOLICITUD";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pv_numero_compra", OracleDbType.NVarchar2)).Value = sCodigodocumento;

            OracleParameter paramterErrorSum = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterErrorSum.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sPVError = paramterErrorSum.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorSum.Value.ToString();

            if (!r || sPVError.Trim().Length != 0 || sError.Trim().Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }

        public Boolean grabarP_INGRESOS_OTROS_ING_ENG(string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigoUsuario, string sTipoDocumento,
                                string sDescripcion, string sCodigoTipoDocumento, string sFecha, string sCodigoBodega, string sValorIva, string sValorSinIva, string sPorcIva,
                                string sCostoIva, string sMotivo, string sEstado, string sTotalIngresos, string sTipoIE, string sCodigoSucursalLogeo,string sCodigoMaquina, DataTable dt, out string sDevTipoDocumento,
                                out string sPVError, out string sError)//nuevo record!!
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_compras.P_INGRESOS_OTROS_ING_ENG_CAB";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_AGENCIA", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
            OracleParameter paramter = myCMD.Parameters.Add("PV_CODIGO_DOCUMENTO", OracleDbType.NVarchar2, 20);
            paramter.Direction = ParameterDirection.InputOutput;
            paramter.Value = sTipoDocumento;
            myCMD.Parameters.Add(new OracleParameter("PV_DESCRIPCION", OracleDbType.NVarchar2, 200)).Value = sDescripcion;
            myCMD.Parameters.Add(new OracleParameter("PV_TIPO_DOCUMENTO", OracleDbType.NVarchar2, 20)).Value = sCodigoTipoDocumento;
            myCMD.Parameters.Add(new OracleParameter("PV_FECHA", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(sFecha));
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_BODEGA", OracleDbType.Decimal)).Value = sCodigoBodega;
            myCMD.Parameters.Add(new OracleParameter("PN_VALOR_IVA", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sValorIva, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("PN_VALOR_SIN_IVA", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sValorSinIva, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("PN_PORC_IVA", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sPorcIva, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("PN_COSTO_IVA", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCostoIva, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("PV_MOTIVO", OracleDbType.NVarchar2, 200)).Value = sMotivo;
            myCMD.Parameters.Add(new OracleParameter("PV_ESTADO", OracleDbType.NVarchar2, 20)).Value = sEstado;
            myCMD.Parameters.Add(new OracleParameter("PN_TOTAL_INGRESO", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sTotalIngresos, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("PV_TIPO", OracleDbType.NVarchar2, 20)).Value = sTipoIE;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUC_LOGEO", OracleDbType.Decimal)).Value = sCodigoSucursalLogeo;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_MAQUINA", OracleDbType.NVarchar2, 200)).Value = sCodigoMaquina;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 500);
            paramterError.Direction = ParameterDirection.Output;
            
            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
            if (r && sPVError.Trim().Length == 0)
            {
                sDevTipoDocumento = paramter.Value.ToString();
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "pk_compras.P_INGRESOS_OTROS_ING_ENG_DET";
                    myCMD.CommandType = CommandType.StoredProcedure;
                    myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = sCodigoSucursal;
                    myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_AGENCIA", OracleDbType.Decimal)).Value = sCodigoAgencia;
                    myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
                    myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_DOCUMENTO", OracleDbType.NVarchar2, 20)).Value = sDevTipoDocumento;
                    myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_BODEGA", OracleDbType.Decimal)).Value = sCodigoBodega;
                    myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_PRODUCTO", OracleDbType.NVarchar2, 20)).Value = dt.Rows[i]["CODIGOPRODUCTO"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("PN_CANTIDAD", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["CANTIDAD"].ToString(), out sDecimal) ? sDecimal : 0);
                    myCMD.Parameters.Add(new OracleParameter("PV_IVA", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["IVA"].ToString().Equals("S") ? 1 : 0;
                    myCMD.Parameters.Add(new OracleParameter("PN_COSTO", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["PRECIOUNITARIO"].ToString(), out sDecimal) ? sDecimal : 0);
                    myCMD.Parameters.Add(new OracleParameter("PV_TIPO_DOCUMENTO", OracleDbType.NVarchar2, 20)).Value = sCodigoTipoDocumento;
                    myCMD.Parameters.Add(new OracleParameter("PN_TOTAL_REGISTRO", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["TOTALUNITARIO"].ToString(), out sDecimal) ? sDecimal : 0);
                    myCMD.Parameters.Add(new OracleParameter("PV_CUE_CODIGO", OracleDbType.NVarchar2, 20)).Value = ".";
                    myCMD.Parameters.Add(new OracleParameter("PD_FECHA", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(sFecha));
                    myCMD.Parameters.Add(new OracleParameter("PV_ESTADO", OracleDbType.NVarchar2, 20)).Value = sEstado;
                    myCMD.Parameters.Add(new OracleParameter("PV_TIPO", OracleDbType.NVarchar2, 20)).Value = sTipoIE;

                    OracleParameter paramterErrorDet = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                    paramterErrorDet.Direction = ParameterDirection.Output;
                    
                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sPVError = paramterErrorDet.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorDet.Value.ToString();
                    if (!r || sPVError.Trim().Length != 0)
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
                sDevTipoDocumento = "";
            }

            cn.Close();
            return r;
        }

        public DataSet CargaP_LISTADO_OTROS_INGRESOS(string sCodigoEmpresa, string sCodigoAgencia, string sCodigoSucursal, string sTipoDocumento,
                                                     string sCodigoDocumento, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_compras.P_LISTADO_OTROS_INGRESOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_AGENCIA", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("PV_TIPO_DOCUMENTO", OracleDbType.NVarchar2, 2)).Value = sTipoDocumento;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_DOCUMENTO", OracleDbType.NVarchar2, 10)).Value = sCodigoDocumento;

            myCMD.Parameters.Add("C_OT_INGRE_CABECERA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_OT_INGRE_DETALLE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }


        public DataSet CargaP_LISTADO_OTROS_EGRESOS(string sCodigoEmpresa, string sCodigoAgencia, string sCodigoSucursal, string sTipoDocumento,
                                                     string sCodigoDocumento, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_compras.P_LISTADO_OTROS_EGRESOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_AGENCIA", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("PV_TIPO_DOCUMENTO", OracleDbType.NVarchar2, 2)).Value = sTipoDocumento;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_DOCUMENTO", OracleDbType.NVarchar2, 10)).Value = sCodigoDocumento;

            myCMD.Parameters.Add("C_OT_EGRE_CABECERA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_OT_EGRE_DETALLE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }


        public DataSet P_OBTIENE_DOCS_OTROS_ING(string sFiltroCodigoDoc, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_compras.P_OBTIENE_DOCS_OTROS_ING", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PV_FILTRO_CODIGO_DOC", OracleDbType.NVarchar2, 20)).Value = sFiltroCodigoDoc;

            myCMD.Parameters.Add("C_DOCS_OTROS_ING", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet P_OBTIENE_DOCS_OTROS_EGR(string sFiltroCodigoDoc, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_compras.P_OBTIENE_DOCS_OTROS_EGR", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PV_FILTRO_CODIGO_DOC", OracleDbType.NVarchar2, 20)).Value = sFiltroCodigoDoc;

            myCMD.Parameters.Add("C_DOCS_OTROS_EGR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarDatosXML(string sCodigoEmp, string sFechaInicio, string sFechaFinal, string sCodigoUsuario, out string sPvError, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_COMPRAS.P_GENERA_ATS", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmp;
            comando.Parameters.Add(new OracleParameter("PD_FECHAGENERA_INI", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicio).ToString("dd/MM/yyyy")));//sFechaInicio;
            comando.Parameters.Add(new OracleParameter("PD_FECHAGENERA_FIN", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));//sFechaFinal;
            comando.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
            comando.Parameters.Add("C_ATS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            OracleParameter paramter = comando.Parameters.Add("PV_CODIGO_ERROR", OracleDbType.NVarchar2, 500);
            paramter.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(comando, out sError);
            sPvError = paramter.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter.Value.ToString();
            return dt;
        }

        public DataSet CargarP_CUENTAS_SOCIOS_PROVEEEDOR(string sCodigoEmp, string sCuentaSocio, string sCodigoNombre, out string sError)
        {//
            OracleCommand myCMD = new OracleCommand("pk_compras.P_CUENTAS_SOCIOS_PROVEEEDOR", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmp;
            myCMD.Parameters.Add(new OracleParameter("PN_CUEN_NUMERO_CUENTA", OracleDbType.NVarchar2, 20)).Value = sCuentaSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_NOMBRE", OracleDbType.NVarchar2, 200)).Value = sCodigoNombre;
            myCMD.Parameters.Add("C_CUENTAS_SOCIOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarP_FORMA_PAGOS(string sCodigoEmp, out string sError)
        {//
            OracleCommand myCMD = new OracleCommand("pk_compras.P_FORMAS_PAGO_PROVEEEDOR", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmp;
            myCMD.Parameters.Add("C_FORMAS_PAGO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarP_BANCOS_PAGO_PROVEEEDOR(string sCodigoEmp, out string sError)
        {//
            OracleCommand myCMD = new OracleCommand("pk_compras.P_BANCOS_PAGO_PROVEEEDOR", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmp;
            myCMD.Parameters.Add("C_BANCOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarP_FACTURAS_PEND_PROVEEDOR(string sCodEmp, string sCodSuc, string sCodigoProveedor, out string sError)
        {//
            OracleCommand myCMD = new OracleCommand("pk_compras.P_FACTURAS_PEND_PROVEEDOR", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = sCodSuc;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PROVEEDOR", OracleDbType.Decimal)).Value = sCodigoProveedor;
            myCMD.Parameters.Add("C_FACT_PENDIENTES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public Boolean grabarP_GRABA_PAGO_FACT_PROV(string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigoUsuario, string sNumFacCanc, string sValorCancFac,
                                            string sFormaPago, string sCodigoBanco, string sCuentaContableBanco, string sNumCheque, string sNombreBeneficiario,
                                            string sCodigoProveedor, string sCuentaContableCheque, string sCodigoDescripcionBanco, string sValorTotalFacturas, DataTable dt,
                                            string sObservacion, string sNumCuenta, string sSucursalPago, string sCodigoPeriodo, string sCuentaContable,
                                            string sNombreProveedor, string sSecuenciaInput, string sFechaContable, 
                                            
                                            string sIdentificacionOri, string sClienteCtaInsFinan, string sClienteNombres,string sCodigoCtaInstBan, string sCodigoTipoCtaInsFinan,
                                            string sIdentificacionDestino, string sCodigoOrigenOrdenPago, string sCodigoConceptoOrdenPago, string sCodigoInsFinaniera,

                                            out string sNumComprobante, out string sSecuenciaOutPut, out string sPVError, out string sError)//nuevo record!!
        {
            Decimal sDecimal;
            sNumComprobante = "";
            sSecuenciaOutPut = "";
            Decimal dSaldo = Convert.ToDecimal(sValorCancFac);

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            Boolean r = false;

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "pk_compras.P_GRABA_PAGO_FACT_PROV";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoAgencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoUsuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("Pv_Codigo_Proveedor", OracleDbType.NVarchar2, 20)).Value = sCodigoProveedor;
                myCMD.Parameters.Add(new OracleParameter("Pv_Ccom_Documento", OracleDbType.NVarchar2, 20)).Value = dt.Rows[i]["Pv_Ccom_Documento"].ToString();  //Documento
                myCMD.Parameters.Add(new OracleParameter("Pv_Num_factura_Cancela", OracleDbType.NVarchar2, 20)).Value = dt.Rows[i]["Pv_Num_factura_Cancela"].ToString();//Factura
                myCMD.Parameters.Add(new OracleParameter("Pn_ValorOriginalFactura", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["Pn_ValorOriginalFactura"].ToString(), out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("Pn_ValorSaldoFactura", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["Pn_ValorSaldoFactura"].ToString(), out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("Pn_ValorCancelaFactura", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sValorCancFac, out sDecimal) ? sDecimal : 0);
                myCMD.Parameters.Add(new OracleParameter("Pv_Forma_Pago", OracleDbType.NVarchar2, 20)).Value = sFormaPago;
                myCMD.Parameters.Add(new OracleParameter("Pv_Cuenta_Contable_Banco", OracleDbType.NVarchar2, 20)).Value = sCuentaContableBanco;
                myCMD.Parameters.Add(new OracleParameter("Pv_Numero_cheque", OracleDbType.NVarchar2, 20)).Value = sNumCheque;
                myCMD.Parameters.Add(new OracleParameter("Pv_Cuenta_Cheque", OracleDbType.NVarchar2, 20)).Value = sCuentaContableCheque;
                myCMD.Parameters.Add(new OracleParameter("Pv_banco", OracleDbType.NVarchar2, 200)).Value = sCodigoDescripcionBanco;
                myCMD.Parameters.Add(new OracleParameter("Pv_Num_Cta_banco", OracleDbType.NVarchar2, 20)).Value = sCuentaContableCheque;
                myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2, 500)).Value = sObservacion;
                Decimal sSalida;
                myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_Numero_Cuenta", OracleDbType.Decimal)).Value = Decimal.TryParse(sNumCuenta, out sSalida) ? sSalida : 0;
                myCMD.Parameters.Add(new OracleParameter("Pv_Beneficiario_Cheque", OracleDbType.NVarchar2, 20)).Value = sNombreBeneficiario;

                OracleParameter paramterSaldo = myCMD.Parameters.Add("Pn_Saldo", OracleDbType.Decimal);
                paramterSaldo.Direction = ParameterDirection.InputOutput;
                paramterSaldo.Value = dSaldo;

                OracleParameter paramterSecuencia = myCMD.Parameters.Add("Pn_Secuencia", OracleDbType.Decimal);
                paramterSecuencia.Direction = ParameterDirection.InputOutput;
                paramterSecuencia.Value = new OracleDecimal(Decimal.TryParse(sSecuenciaInput, out sDecimal) ? sDecimal : -1);


                myCMD.Parameters.Add(new OracleParameter("pn_sucursal_pago", OracleDbType.Decimal)).Value = sSucursalPago;
                myCMD.Parameters.Add(new OracleParameter("pv_cuenta_plan", OracleDbType.NVarchar2, 100)).Value = sCuentaContable;
                myCMD.Parameters.Add(new OracleParameter("pd_fecha_contable", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaContable).ToString("dd/MM/yyyy")));

                myCMD.Parameters.Add(new OracleParameter("Pv_IdentificacionOri", OracleDbType.NVarchar2, 100)).Value = sIdentificacionOri;
                myCMD.Parameters.Add(new OracleParameter("Pv_ClienteCtaInstFin", OracleDbType.NVarchar2, 100)).Value = sClienteCtaInsFinan;
                myCMD.Parameters.Add(new OracleParameter("Pv_ClienteNombres", OracleDbType.NVarchar2, 100)).Value = sClienteNombres;
                myCMD.Parameters.Add(new OracleParameter("Pv_CodigoCtaInstBan", OracleDbType.NVarchar2, 100)).Value = sCodigoCtaInstBan;
                myCMD.Parameters.Add(new OracleParameter("Pv_CodTipCtaInstFin", OracleDbType.NVarchar2, 100)).Value = sCodigoTipoCtaInsFinan;
                myCMD.Parameters.Add(new OracleParameter("Pv_IdentificacionDestino", OracleDbType.NVarchar2, 100)).Value = sIdentificacionDestino;
                myCMD.Parameters.Add(new OracleParameter("Pv_CodOrigenOrdenPago", OracleDbType.NVarchar2, 100)).Value = sCodigoOrigenOrdenPago;
                myCMD.Parameters.Add(new OracleParameter("Pv_CodConceptoOrdenPago", OracleDbType.NVarchar2, 100)).Value = sCodigoConceptoOrdenPago;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodTipInstFinanciera", OracleDbType.Decimal)).Value = sCodigoInsFinaniera;
                
                OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 500);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                dSaldo = 0;
                dSaldo = Convert.ToDecimal(paramterSaldo.Value.ToString());

                sSecuenciaOutPut = paramterSecuencia.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterSecuencia.Value.ToString();
                sSecuenciaInput = sSecuenciaOutPut;
                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

                if (!r || sPVError.Trim().Length > 0 || sError.Trim().Length > 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                if (Convert.ToDecimal(dSaldo) == 0)
                {
                    break;
                }
            }


            myCMD = new OracleCommand();
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_CONTABILIZA_OTROS.P_CONTABILIZA_PAGOS_COMPRAS";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_numero_pago", OracleDbType.Decimal)).Value = sSecuenciaOutPut;
            myCMD.Parameters.Add(new OracleParameter("pv_cod_proveedor", OracleDbType.NVarchar2, 200)).Value = sCodigoProveedor;
            myCMD.Parameters.Add(new OracleParameter("pv_nom_proveedor", OracleDbType.NVarchar2, 200)).Value = sNombreProveedor;
            myCMD.Parameters.Add(new OracleParameter("Pn_sucursal_elabora", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_sucursal_pago", OracleDbType.Decimal)).Value = sSucursalPago;//combo seleccionar
            myCMD.Parameters.Add(new OracleParameter("pn_periodo", OracleDbType.Decimal)).Value = sCodigoPeriodo;
            myCMD.Parameters.Add(new OracleParameter("Pn_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_ValorPago", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sValorCancFac, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("Pv_Cuenta_Contable", OracleDbType.NVarchar2, 200)).Value = sCuentaContable;//txtNumCuenta  txtNumCuentaPlan
            myCMD.Parameters.Add(new OracleParameter("Pv_TipoPago", OracleDbType.NVarchar2, 200)).Value = sFormaPago;//forma decelar
            myCMD.Parameters.Add(new OracleParameter("Pv_Facturas", OracleDbType.NVarchar2, 200)).Value = sNumFacCanc;
            myCMD.Parameters.Add(new OracleParameter("Pv_BenefCheque", OracleDbType.NVarchar2, 200)).Value = sNombreBeneficiario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_banco", OracleDbType.Decimal)).Value = sCodigoBanco;
            myCMD.Parameters.Add(new OracleParameter("Pv_NumCheque", OracleDbType.NVarchar2, 200)).Value = sNumCheque;

            OracleParameter paramterNumComprobante = myCMD.Parameters.Add("Pv_NumComprobante", OracleDbType.NVarchar2, 500);
            paramterNumComprobante.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add(new OracleParameter("pd_fecha_contable", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaContable).ToString("dd/MM/yyyy")));

            OracleParameter paramterErrorConta = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 500);
            paramterErrorConta.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sNumComprobante = paramterNumComprobante.Value.ToString();

            sPVError = paramterErrorConta.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorConta.Value.ToString();

            if (!r || sPVError.Trim().Length > 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }

        public Boolean ELIMINAR_COMPRA(string sDocumento, string sCodigoUsuario, string sCodSucursal, string sCodAgencia, string sCodEmpresa, out string sPVError, out string sError)
        {

            cn.Open();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand();
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_COMPRAS.P_ELIMINA_COMPRA";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CCOM_DOCUMENTO", OracleDbType.Decimal)).Value = sDocumento;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = sCodSucursal;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_AGENCIA", OracleDbType.Decimal)).Value = sCodAgencia;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 500);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            if (!r || sPVError.Trim().Length > 0)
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

        public DataSet CargarNroDocumento(string sCodEmp, string sCodSucursal, out string sError)
        {//
            OracleCommand myCMD = new OracleCommand("pk_compras.P_OBTIENE_NRODOCUMENTO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.NVarchar2, 20)).Value = sCodSucursal;
            myCMD.Parameters.Add("C_ESTAB_PUNTO_SECUENCIAL", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarComprobantesContables(string sPeriodo, string sCodEmp, string sCodProveedor, string sNumCompra, out string sPVError, out string sError)
        {//
            OracleCommand myCMD = new OracleCommand("pk_compras.P_LISTA_COMPROB_CONTA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_PERIODO", OracleDbType.Decimal)).Value = sPeriodo;
            myCMD.Parameters.Add(new OracleParameter("PN_codigoempresa", OracleDbType.Decimal)).Value = sCodEmp;
            myCMD.Parameters.Add(new OracleParameter("PV_COD_PROVEEDOR", OracleDbType.NVarchar2, 200)).Value = sCodProveedor;
            myCMD.Parameters.Add(new OracleParameter("PV_NUMERO_COMPRA", OracleDbType.NVarchar2, 20)).Value = sNumCompra;

            myCMD.Parameters.Add("C_comprobantes", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 20);
            paramter.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramter.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter.Value.ToString();

            return dt;
        }

        //09/11/2015 compras.aspx
        public DataSet CargarFormaPago(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_compras.P_LISTA_FORMAS_PAGO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("(C_FORMAS_PAGO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 20);
            paramter.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramter.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter.Value.ToString();

            return dt;
        }

        //****12/01/2018***
        //****Compras/compras.aspx
        public Boolean EliminarDetalleCompra(string sCodigoEmpresa, string sCodigoSucursal, string sCcomDocumento, string sTipoItem,
                                             string sNumeroLinea, out string sMensaje, out string sPVError, out string sError)
        {

            cn.Open();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand();
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_COMPRAS.P_ELIMINAR_DETALLE_COMPRA";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pv_ccom_documento", OracleDbType.NVarchar2, 20)).Value = sCcomDocumento;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_item", OracleDbType.NVarchar2, 10)).Value = sTipoItem;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_linea", OracleDbType.Decimal)).Value = sNumeroLinea;

            OracleParameter paramterMesaje = myCMD.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 500);
            paramterMesaje.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 500);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sMensaje = paramterMesaje.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterMesaje.Value.ToString();
            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            if (!r || sPVError.Trim().Length > 0)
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

        public Boolean p_Act_AutorizacionProv(string sProvCod, string sCodigoEmpresa, string sCodigoAgencia, string sCodigoSucursal,
                                              string sCodUsuario, string sNumAutorizaFac, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_compras_proveedores.p_act_autoriz_prov";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("p_prov_codigo", OracleDbType.NVarchar2, 200)).Value = sProvCod;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("p_num_autoriza_fac", OracleDbType.NVarchar2, 200)).Value = sNumAutorizaFac;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            //sPVError = Convert.ToString(paramter1.Value);
            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }

        //***17/01/2018**
        //*****Compras/pagoproveedores.aspx
        public DataSet ConfiguracionPagos(string sCodigoSucursalElabora, string sCodigoSucursalPago, string sPeriodoCodigo, string sTipoPago,
                                          out string sMismaSucursal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONTABILIZA_OTROS.P_CONSULTA_CONFIG_PAGOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_sucursal_elabora", OracleDbType.Decimal)).Value = sCodigoSucursalElabora;
            myCMD.Parameters.Add(new OracleParameter("pn_sucursal_pago", OracleDbType.Decimal)).Value = sCodigoSucursalPago;
            myCMD.Parameters.Add(new OracleParameter("Pn_PerCodigo", OracleDbType.Decimal)).Value = sPeriodoCodigo;
            myCMD.Parameters.Add(new OracleParameter("Pv_TipoPago", OracleDbType.NVarchar2, 200)).Value = sTipoPago;

            myCMD.Parameters.Add("C_CONTA_ADMIN", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CONTA_OFI_PROV", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CONTA_MISMA_OFI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterMismaSucursal = myCMD.Parameters.Add("Pv_misma_sucursal", OracleDbType.NVarchar2, 20);
            paramterMismaSucursal.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sMismaSucursal = paramterMismaSucursal.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterMismaSucursal.Value.ToString();
            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //***18/01/2018**
        //*****Compras/pagoproveedores.aspx
        public DataSet ListaAsientosContables(string sNumeroPago, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS.P_LISTA_ASIENTOS_CONTABLES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_numero_pago", OracleDbType.Decimal)).Value = sNumeroPago;

            myCMD.Parameters.Add("C_LISTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //***22/01/2018**
        //*****Compras/pagoproveedores.aspx
        public DataSet DatosPagoProveedores(string sNumeroPago, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS.P_RECUPERA_DATOS_PAGOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_numero_pago", OracleDbType.Decimal)).Value = sNumeroPago;

            myCMD.Parameters.Add("C_FACTURAS_PAGA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_ASIENTOS_CONTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_FORMA_PAGOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //****22/01/2018***
        //****Compras/compras.aspx
        public Boolean AnularPagoProveedores(string sNumeroPago,string sCodigoUsuario, out string sPVError, out string sError)
        {

            cn.Open();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand();
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_COMPRAS.P_ANULA_PAGOS";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_numero_pago", OracleDbType.Decimal)).Value = sNumeroPago;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 500);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            if (!r || sPVError.Trim().Length > 0)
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

        //***18/01/2018**
        //*****Compras/BusquedaPagoProveedores.aspx
        public DataSet BusquedaPagoProveedores(string sCodigoEmpresa, string sFiltro, string sProveedorCodigo, string sNumeroCompra,
                                               string sFechaIncial, string sFechaFinal, string sNumeroPago,
                                               out string sPVError, out string sError)
        {
            Decimal sDecimal;
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS.P_CONSULTA_PAGO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PV_FILTRO", OracleDbType.NVarchar2, 200)).Value = sFiltro; //--'C','F','P'
            myCMD.Parameters.Add(new OracleParameter("PV_PROV_CODIGO", OracleDbType.NVarchar2, 200)).Value = sProveedorCodigo;
            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_COMPRA", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sNumeroCompra, out sDecimal) ? sDecimal : -1);
            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_INICIAL", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIncial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_FINAL", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pn_numero_pago", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sNumeroPago, out sDecimal) ? sDecimal : -1);

            myCMD.Parameters.Add("C_PAGOS_FACTURAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //***23/01/2018**
        //*****Compras/KardexProveedor.aspx
        public DataSet GenerarKardexProveedor(string sProveedorCodigo, string sFechaIncial, string sFechaFinal, string sCodigoUsuario,
                                              string sCodigoEmpresa, string sPendiente, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS.P_KARDEX_PROVEEDOR", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_PROV_CODIGO", OracleDbType.NVarchar2, 200)).Value = sProveedorCodigo;
            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_INICIAL", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIncial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_FINAL", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PV_PENDIENTES", OracleDbType.NVarchar2, 5)).Value = sPendiente;

            myCMD.Parameters.Add("C_KARDEX_CAB", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_KARDEX_DET", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //***14/08/2018**
        //*****Compras/Compras.aspx
        public DataSet ConsultaCajaChica(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CAJA_CHICA.P_CONSULTA_CAJA_CHICA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_CONTA_ADMIN", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public Boolean GuardarAsignacionCompras(string sCodigoUsuario, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigoCaja,
                                                string sNumeroCompras, string sTotalCompra, string sObservacionesCC, string sEstadoCompra,
                                                string sTipo, string sAsientoContable, string sPeriodoContable,
                                                out string sPVError, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_CAJA_CHICA.P_GRABA_CAJA_CHICA";
            myCMD.CommandType = CommandType.StoredProcedure;
            
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_caja", OracleDbType.Decimal)).Value = sCodigoCaja;
            myCMD.Parameters.Add(new OracleParameter("pv_ccom_documento", OracleDbType.NVarchar2, 100)).Value = sNumeroCompras;
            myCMD.Parameters.Add(new OracleParameter("pn_total", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sTotalCompra, out sDecimal) ? sDecimal : 0); ;
            myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 5000)).Value = sObservacionesCC;
            myCMD.Parameters.Add(new OracleParameter("pv_estado_compra", OracleDbType.NVarchar2, 100)).Value = sEstadoCompra;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo", OracleDbType.NVarchar2, 100)).Value = sTipo;
            myCMD.Parameters.Add(new OracleParameter("pv_asiento_contable", OracleDbType.NVarchar2, 100)).Value = sAsientoContable;
            myCMD.Parameters.Add(new OracleParameter("pv_periodo_contable", OracleDbType.NVarchar2, 100)).Value = sPeriodoContable;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (r && sPVError.Trim().Length == 0 && sError.Trim().Length == 0)
            {
                myTrans.Commit();
            }
            else
            {
                myTrans.Rollback();
            }

            cn.Close();
            return r;
        }


        //***30/08/2018**
        //*****Compras/ConsultaCajaChica.aspx
        public DataSet DatosCajaChica(string sEstado,string sFechaInicial, string sFechaFinal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CAJA_CHICA.P_OBTIENE_CAJA_CHICA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pv_estado", OracleDbType.NVarchar2, 5)).Value = sEstado;
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //***30/08/2018**
        //*****Compras/ConsultaCajaChica.aspx
        public DataSet DetalleCajaChica(string sNumeroCajaChica, string sCodigoCaja, string sCodigoSucursal, string sCodigoAgencia, string sCodigoEmpresa,
                                        string sEstadoCajaChica, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CAJA_CHICA.P_OBTIENE_DETALLE_C_CHICA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_num_caja_chica", OracleDbType.Decimal)).Value = sNumeroCajaChica;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_caja", OracleDbType.Decimal)).Value = sCodigoCaja;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pv_estado_caja", OracleDbType.NVarchar2, 5)).Value = sEstadoCajaChica;
            
            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //***30/08/2018**
        //*****Compras/ConsultaCajaChica.aspx
        public Boolean ElminaDetCajaChica(string sNumCajaChica, string sCodigoCajaChica, string sTipo, string sNumeroCompra, 
                                          string sAsientoContable, string sPeriodo, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_CAJA_CHICA.P_ELIMINA_COMPRA_CAJA_CHICA";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_num_caja_chica", OracleDbType.Decimal)).Value = sNumCajaChica;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_caja", OracleDbType.Decimal)).Value = sCodigoCajaChica;
            myCMD.Parameters.Add(new OracleParameter("Pv_Tipo", OracleDbType.NVarchar2, 200)).Value = sTipo;
            myCMD.Parameters.Add(new OracleParameter("Pv_numero_compra", OracleDbType.NVarchar2, 200)).Value = sNumeroCompra;
            myCMD.Parameters.Add(new OracleParameter("Pv_Asiento_contable", OracleDbType.NVarchar2, 200)).Value = sAsientoContable;
            myCMD.Parameters.Add(new OracleParameter("Pn_periodo", OracleDbType.Decimal)).Value = sPeriodo;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (r && sPVError.Trim().Length == 0 && sError.Trim().Length == 0)
            {
                myTrans.Commit();
            }
            else
            {
                myTrans.Rollback();
            }

            cn.Close();
            return r;
        }

        //***31/08/2018**
        //*****Compras/ConsultaCajaChica.aspx
        public Boolean CerrarCajaChica(string sNumCajaChica, string sDescripcionCaja, string sValorAcredita, string sCodigoCaja,
                                          string sCodigoSucursal, string sCodigoAgencia, string sCodigoEmpresa, string sCodigoUsuario,
                                          out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_CAJA_CHICA.P_CIERRE_CAJA_CHICA";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_num_caja_chica", OracleDbType.Decimal)).Value = sNumCajaChica;
            myCMD.Parameters.Add(new OracleParameter("Pv_descripcion_caja", OracleDbType.NVarchar2, 200)).Value = sDescripcionCaja;
            myCMD.Parameters.Add(new OracleParameter("Pn_valor_acredita", OracleDbType.Decimal)).Value = sValorAcredita;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_caja", OracleDbType.Decimal)).Value = sCodigoCaja;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (r && sPVError.Trim().Length == 0 && sError.Trim().Length == 0)
            {
                myTrans.Commit();
            }
            else
            {
                myTrans.Rollback();
            }

            cn.Close();
            return r;
        }

        //***04/09/2018**
        //*****Compras/mantenimientoProveedor.aspx
        public DataSet CuentasProveedor(string sNumeroIdProveedor, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS.P_LISTA_CUENTAS ", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_NUMERO_ID", OracleDbType.NVarchar2, 20)).Value = sNumeroIdProveedor;
            
            myCMD.Parameters.Add("C_CUENTAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //***04/09/2018**
        //*****Compras/mantenimientoProveedor.aspx
        public DataSet BuscaOtrosEgresos(string sTipoBusqueda, string sCodigoDocumento, string sTipoDocumento,string sFechaIncial,string sFechaFinal, 
                                         out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS.P_BUSCA_OTROS_EGRESOS ", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2, 200)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_documento", OracleDbType.NVarchar2, 200)).Value = sCodigoDocumento;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_documento", OracleDbType.NVarchar2, 200)).Value = sTipoDocumento;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIncial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CABECERA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DETALLE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //***01/11/2022**
        //*****Compras/mantenimientoProveedores.aspx.aspx
        public Boolean guardaRetencionesProveedores(string accion, string provCodigo,string tipoIVA, string retTipo, string retClase, string codigoEmpresa, string codigoSucursal,
                                                    string codigoAgencia, string codigoUsuario, string nombreMaquina,
                                                    out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            Boolean r = true;
            sPV_Error = "";
            sError = "";

            myCMD = new OracleCommand();
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_COMPRAS_PROVEEDORES.P_GUARDA_TIPO_RET_PROV";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2)).Value = accion;
            myCMD.Parameters.Add(new OracleParameter("pv_prov_codigo", OracleDbType.NVarchar2, 200)).Value = provCodigo;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_tipo_iva", OracleDbType.NVarchar2, 200)).Value = tipoIVA;
            myCMD.Parameters.Add(new OracleParameter("pv_ret_tipo", OracleDbType.NVarchar2, 200)).Value = retTipo;
            myCMD.Parameters.Add(new OracleParameter("pv_ret_clase", OracleDbType.NVarchar2)).Value = retClase;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = codigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2)).Value = nombreMaquina;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
            if (!r || sError.Trim().Length != 0 || sPV_Error.Trim().Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }

        //***01/11/2022**
        //*****Compras/mantenimientoProveedores.aspx.aspx
        public DataSet listaTipoRetenProveedor(string codigoProveedor, string perCodigo, string codigoSucursal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS_PROVEEDORES.P_LISTA_TIPO_RET_PROV", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            
            myCMD.Parameters.Add(new OracleParameter("pv_prov_codigo", OracleDbType.NVarchar2, 200)).Value = codigoProveedor;
            myCMD.Parameters.Add(new OracleParameter("pn_per_codigo", OracleDbType.Decimal)).Value = perCodigo;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;

            myCMD.Parameters.Add("C_TIPO_RET_PROV", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //***02/11/2022**
        //*****Compras/mantenimientoProveedores.aspx.aspx
        public DataSet listaTipoIVA(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS.P_LISTA_TIPO_IVA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //***07/11/2022**
        //*****Compras/crearretencio.aspx.aspx
        public DataSet datosRetencion(string codigoProveedor,string codigoCompra, string perCodigo, string codigoSucursal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS_PROVEEDORES.P_DATOS_RETENCIONES_COMPRA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_prov_codigo", OracleDbType.NVarchar2, 200)).Value = codigoProveedor;
            myCMD.Parameters.Add(new OracleParameter("pn_ccom_documento", OracleDbType.Decimal)).Value = codigoCompra;
            myCMD.Parameters.Add(new OracleParameter("pn_per_codigo", OracleDbType.Decimal)).Value = perCodigo;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;

            myCMD.Parameters.Add("C_TOTALES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DETALLE_RET", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //***29/03/2023**
        //*****Compras/mantenimientoProveedores.aspx
        public DataSet tipoRetencionProv(string perCodigo, string codigoEmpresa, string codigoSucursal, string tipoRet, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CONTABILIDAD.P_LISTA_RETENCIONES_PROV", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_per_codigo", OracleDbType.Decimal)).Value = perCodigo;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_ret", OracleDbType.NVarchar2)).Value = tipoRet;

            myCMD.Parameters.Add("C_TIPORETENCION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }
    }
}
