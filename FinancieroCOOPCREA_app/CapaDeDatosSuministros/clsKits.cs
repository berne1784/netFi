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

namespace CapaDeDatosSuministros
{
    public class clsKits : clsConectar
    {
        public clsKits(objGeneral obj)
            : base(obj)
        { }

        //**29/07/2020
        //*******************Suministros/---.aspx
        public Boolean GuardarTipoKits(string sAccion, string sInputCodigoTipoKit, string sCodigoUsuario, string sDescripcionTipoKit, string sEstado, string sOrden,
                                       out string sOutCodigoTipoKit, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS_PRODUCTOS.P_GUARDAR_MODULO_APLICA", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_descripcion_tipo_kit", OracleDbType.NVarchar2)).Value = sDescripcionTipoKit;
            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2)).Value = sEstado;
            myCMD.Parameters.Add(new OracleParameter("pn_orden", OracleDbType.Decimal)).Value = sOrden;

            OracleParameter paramtersCodigoTipoKit = myCMD.Parameters.Add("pn_codigo_tipo_kit", OracleDbType.Decimal);
            paramtersCodigoTipoKit.Direction = ParameterDirection.InputOutput;
            paramtersCodigoTipoKit.Value = sInputCodigoTipoKit.Length == 0 ? "-1" : sInputCodigoTipoKit;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sOutCodigoTipoKit = paramtersCodigoTipoKit.Value.ToString().ToUpper().Equals("NULL") ? "" : paramtersCodigoTipoKit.Value.ToString();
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

        //30/07/2020
        //******Suministros/---.aspx
        public DataSet BuscaTipoKits(string sTipoBusqueda,string sCodigoTipoKit, string sDescripcion, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS_PRODUCTOS.P_BUSCA_MODULO_APLICA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_tipo_kit", OracleDbType.Decimal)).Value = sCodigoTipoKit;
            myCMD.Parameters.Add(new OracleParameter("pv_descripcion_tipo_kit", OracleDbType.NVarchar2)).Value = sDescripcion;

            OracleParameter parameter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }
        
        //29/07/2020
        //******Suministros/SumMantenimientoKitSocio.aspx
        public DataSet ListaTipoKits(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS_PRODUCTOS.P_LISTA_MODULO_APLICA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter parameter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        //29/09/2020
        //******Suministros/SumMantenimientoKitSocio.aspx
        public DataSet LisProductosKits(string sTipoBusqueda, string sCodigoDescripcion, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS_PRODUCTOS.P_BUSCA_PRODUCTOS_PREMIOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2, 200)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pv_cod_descripcion", OracleDbType.NVarchar2, 200)).Value = sCodigoDescripcion;

            OracleParameter parameter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_LISTA_PRODUCTO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        //29/07/2020
        //******Suministros/SumMantenimientoKitSocio.aspx
        public Boolean GuardarKits(string sAccion,string sDescripcion, string sEstado, string sCodigoEmpresa, 
                                        string sCodigoSucursal, string sCodigoAgencia,string sCodigoUsuario, string sNombreMaquina, 
                                        string sInputCodigoKit, DataTable dt, out string sOutPutCodigoPremio, out string sPVError, out string sError)
        {

            int aux = 1;
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS_PRODUCTOS.P_GUARDAR_PREMIOS_CABECERA", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("pv_descripcion", OracleDbType.NVarchar2)).Value = sDescripcion;
            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2)).Value = sEstado;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2)).Value = sNombreMaquina;

            OracleParameter paramtersCodigoKit = myCMD.Parameters.Add("pn_codigo_premio", OracleDbType.Decimal);
            paramtersCodigoKit.Direction = ParameterDirection.InputOutput;
            paramtersCodigoKit.Value = sInputCodigoKit.Length == 0 ? "-1" : sInputCodigoKit;

            OracleParameter paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sOutPutCodigoPremio = paramtersCodigoKit.Value.ToString().ToUpper().Equals("NULL") ? "" : paramtersCodigoKit.Value.ToString();

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (r && sError.Trim().Length == 0 && sPVError.Length == 0)
            {
                if (dt != null)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_COMPRAS_PRODUCTOS.P_GUARDAR_PREMIOS_DETALLE";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_premio", OracleDbType.Decimal)).Value = sOutPutCodigoPremio;
                        myCMD.Parameters.Add(new OracleParameter("pv_prod_codigo", OracleDbType.NVarchar2)).Value = dt.Rows[i]["PROD_CODIGO"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_cantidad", OracleDbType.Decimal)).Value = dt.Rows[i]["CANTIDAD"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("pn_num_reg", OracleDbType.Decimal)).Value = aux;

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

        //29/07/2020
        //******Suministros/SumMantenimientoKitSocio.aspx
        public DataSet BuscaKits(string sTipoBusqueda, string sCodigoKit, string sFechaInicial,string sFechaFinal,string sCodigoSucursal, 
                                 out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS_PRODUCTOS.P_BUSCA_PREMIOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2,10)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_kit", OracleDbType.Decimal)).Value = sCodigoKit;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;

            OracleParameter parameter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_LISTA_KITS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_LISTA_KITS_DET", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        //**03/08/2020
        //*******************Suministros/SumKitSucursales.aspx
        public Boolean GuardarKitsSucursales(string sAccion,string sCodigoKit, string sCodigoSucursal, string sCantidad,string sObservaciones, 
                                             string sCodigoEmpresa, string sCodigoSucursalElabora, string sCodigoAgencia,string sCodigoUsuario, 
                                             string sNombreMaquina, string sInputCodigoKitSucursales, out string sOutCodigoKitSucursales, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS_PRODUCTOS.P_GUARDAR_PREMIOS_SUCURSAL", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_kit", OracleDbType.Decimal)).Value = sCodigoKit;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_cantidad", OracleDbType.Decimal)).Value = sCantidad;
            myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_suc_elabora", OracleDbType.Decimal)).Value = sCodigoSucursalElabora;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2)).Value = sNombreMaquina;

            OracleParameter paramtersCodigoTipoKit = myCMD.Parameters.Add("pn_id_transa", OracleDbType.Decimal);
            paramtersCodigoTipoKit.Direction = ParameterDirection.InputOutput;
            paramtersCodigoTipoKit.Value = sInputCodigoKitSucursales.Length == 0 ? "-1" : sInputCodigoKitSucursales;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sOutCodigoKitSucursales = paramtersCodigoTipoKit.Value.ToString().ToUpper().Equals("NULL") ? "" : paramtersCodigoTipoKit.Value.ToString();
            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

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

        //**03/08/2020
        //*******************Suministros/SumKitSucursales.aspx
        public Boolean ValidarPremios(string sNumeroTransaccion, string sModuloAplica, string sCodigoSucursal, string sCodigoEmpresa,
                                     string sCodigoAgencia, string sCodigoUsuario, string sNombreMaquina, out string sValida,
                                     out string sMensaje, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS_PRODUCTOS.P_VALIDA_PARAM_PREMIOS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_numero_transaccion", OracleDbType.Decimal)).Value = sNumeroTransaccion;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_mod_aplica", OracleDbType.Decimal)).Value = sModuloAplica;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2)).Value = sNombreMaquina;

            OracleParameter parameterValida = myCMD.Parameters.Add("pv_valida", OracleDbType.NVarchar2, 5000);
            parameterValida.Direction = ParameterDirection.Output;

            OracleParameter parameterMensaje = myCMD.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 5000);
            parameterMensaje.Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sValida = parameterValida.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterValida.Value.ToString();
            sMensaje = parameterMensaje.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterMensaje.Value.ToString();
            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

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
