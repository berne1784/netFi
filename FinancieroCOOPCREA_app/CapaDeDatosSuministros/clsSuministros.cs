using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using CapaDeDatos;
using CapaDatosObjetos;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
using System.Diagnostics;

namespace CapaDeDatosSuministros
{
    public class clsSuministros : clsConectar
    {
        public clsSuministros(objGeneral obj)
            : base(obj)
        { }


        //**04/07/2019
        //*******************Suministros/SumMantenimientoSuministros.aspx
        public Boolean GuardarSuministros(string sAccion, string sCodigoEmpresa, string sCodigoAgencia, string sCodigoSucursal,
                                          string sCodigoUsuario, string sProdDescripcion, string sPordUnidadMedida, string sProdGrupo,
                                          string sProdReferencia, string sProdNumeroUnidad, string sProdVidaUtil, string sProdIva,
                                          string sProdAfectaInventario, string sProdCambiaDescripcion, string sCueCodigo, string sCodigoMaquina,
                                          string sInputProdCodigo, string sTipoProducto, string sEstadoProducto, string sDepartamentoCodigo,
                                          string sCuentaCodigoGasto, out string sOutProdCodigo, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS_PRODUCTOS.P_GUARDAR_PRODUCTO", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_prod_descripcion", OracleDbType.NVarchar2)).Value = sProdDescripcion;
            myCMD.Parameters.Add(new OracleParameter("pv_prod_unidad_medida", OracleDbType.NVarchar2)).Value = sPordUnidadMedida;
            myCMD.Parameters.Add(new OracleParameter("pv_grup_codigo", OracleDbType.NVarchar2)).Value = sProdGrupo;
            myCMD.Parameters.Add(new OracleParameter("pv_prod_referencia", OracleDbType.NVarchar2)).Value = sProdReferencia;
            myCMD.Parameters.Add(new OracleParameter("pn_prod_numero_unid", OracleDbType.Decimal)).Value = sProdNumeroUnidad;
            myCMD.Parameters.Add(new OracleParameter("pn_prod_vidautil", OracleDbType.Decimal)).Value = sProdVidaUtil;
            myCMD.Parameters.Add(new OracleParameter("pn_prod_iva", OracleDbType.Decimal)).Value = sProdIva;
            myCMD.Parameters.Add(new OracleParameter("pn_prod_afecta_inventario", OracleDbType.Decimal)).Value = sProdAfectaInventario;
            myCMD.Parameters.Add(new OracleParameter("pn_prod_cambia_descripcion", OracleDbType.Decimal)).Value = sProdCambiaDescripcion;
            myCMD.Parameters.Add(new OracleParameter("pv_cue_codigo", OracleDbType.NVarchar2, 200)).Value = sCueCodigo;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_maquina", OracleDbType.NVarchar2, 200)).Value = sCodigoMaquina;
            myCMD.Parameters.Add(new OracleParameter("pv_empleado_socio", OracleDbType.NVarchar2, 200)).Value = sTipoProducto;
            myCMD.Parameters.Add(new OracleParameter("pv_estado_producto", OracleDbType.NVarchar2, 200)).Value = sEstadoProducto;
            myCMD.Parameters.Add(new OracleParameter("pv_dep_codigo", OracleDbType.NVarchar2, 200)).Value = sDepartamentoCodigo;
            myCMD.Parameters.Add(new OracleParameter("pv_cue_codigo_Gasto", OracleDbType.NVarchar2, 200)).Value = sCuentaCodigoGasto;

            OracleParameter paramterProdCodigo = myCMD.Parameters.Add("pv_prod_codigo", OracleDbType.NVarchar2, 200);
            paramterProdCodigo.Direction = ParameterDirection.InputOutput;
            paramterProdCodigo.Value = sInputProdCodigo;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sOutProdCodigo = paramterProdCodigo.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterProdCodigo.Value.ToString();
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

        //**05/07/2019
        //*******************Suministros/SumMantenimientoSuministros.aspx
        public DataSet BuscarSuministros(string sTipoBusqueda, string sCodigoDescripcion, string sFechaInicial, string sFechaFinal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS_PRODUCTOS.P_BUSCA_PRODUCTO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2, 200)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pv_cod_descripcion", OracleDbType.NVarchar2, 200)).Value = sCodigoDescripcion;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));

            OracleParameter parameter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_LISTA_PRODUCTO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        //22/07/2019
        //******Suministros/SumSolicitudSuministros.aspx
        public DataSet ListaDepartamentosSoli(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS_PRODUCTOS.P_LISTA_DEPARTAMENTOS_SOLI", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter parameter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_LISTA_DEP", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        //08/07/2019
        //******Suministros/SumSolicitudSuministros.aspx
        public Boolean GuardarSolicitud(string sAccion, string sCodigoUsuarioSolicitante, string sFechaSolicitud, string sObservaciones,
                                        string sEstado, string sCodigoPrioridad, string sCodigoUsuario, string sCodigoEmpresa, string sCodigoSucursal,
                                        string sCodigoAgencia, string sCodigoTerminal, string sInputCodigSolicitud, string sCodigoDepartamento, DataTable dt,
                                        string sCodigoDestino, string sCodigoSubdestino, string tipoSolicitud, out string sOutPutCodigoSolicitud, out string sPVError, out string sError)
        {
            int aux = 1;
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS_PRODUCTOS.P_GUARDAR_SOLICITUD_CAB", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usu_solicitante", OracleDbType.Decimal)).Value = sCodigoUsuarioSolicitante;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_solicitud", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaSolicitud).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2, 200)).Value = sEstado;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_prioridad", OracleDbType.NVarchar2, 200)).Value = sCodigoPrioridad;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_terminal", OracleDbType.NVarchar2, 200)).Value = sCodigoTerminal;
            myCMD.Parameters.Add(new OracleParameter("pv_dep_codigo", OracleDbType.NVarchar2, 200)).Value = sCodigoDepartamento;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_destino", OracleDbType.NVarchar2, 200)).Value = sCodigoDestino;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_subdestino", OracleDbType.NVarchar2, 200)).Value = sCodigoSubdestino;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_solicitud", OracleDbType.NVarchar2, 200)).Value = tipoSolicitud;

            OracleParameter paramtersCodigoSoli = myCMD.Parameters.Add("pn_sum_codigo_solicitud", OracleDbType.Decimal);
            paramtersCodigoSoli.Direction = ParameterDirection.InputOutput;
            paramtersCodigoSoli.Value = sInputCodigSolicitud.Length == 0 ? "-1" : sInputCodigSolicitud;

            OracleParameter paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sOutPutCodigoSolicitud = paramtersCodigoSoli.Value.ToString().ToUpper().Equals("NULL") ? "" : paramtersCodigoSoli.Value.ToString();

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (r && sError.Trim().Length == 0 && sPVError.Length == 0)
            {
                if (dt != null)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_COMPRAS_PRODUCTOS.P_GUARDAR_SOLICITUD_DET";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_sum_codigo_solicitud", OracleDbType.Decimal)).Value = sOutPutCodigoSolicitud;
                        myCMD.Parameters.Add(new OracleParameter("pv_prod_codigo", OracleDbType.NVarchar2)).Value = dt.Rows[i]["PROD_CODIGO"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_cantidad", OracleDbType.Decimal)).Value = dt.Rows[i]["CANTIDAD"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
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

        //08/07/2019
        //******Suministros/SumSolicitudSuministros.aspx
        public DataSet BuscarSolicitud(string sTipoBusqueda, string sCodigoSolicitud, string sCodigoUsuario, string sFechaInicial, string sFechaFinal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS_PRODUCTOS.P_BUSCA_SOLICITUD", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2, 200)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pn_sum_codigo_solicitud", OracleDbType.Decimal)).Value = sCodigoSolicitud;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));

            OracleParameter parameter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_LISTA_SOLICITUD", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DETALLE_SOLI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        //09/07/2019
        //******Suministros/SumBadejaSolicitudSuministros.aspx
        public DataSet ListaSolicitudBadeja(string sTipoBusqueda, string sCodigoSolicitud, string sCodigoUsuario, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS_PRODUCTOS.P_LISTA_SOLICITUD_BANDEJA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2, 200)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pn_sum_codigo_solicitud", OracleDbType.Decimal)).Value = sCodigoSolicitud;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter parameter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_SOLICITUD", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        //09/07/2019
        //******Suministros/SumBadejaSolicitudSuministros.aspx
        public Boolean ActualizaDetalleSuminitros(string sCodigoSolicitud, string sCodigoUsuarioResponsable, string sCodigoSucursal, string sCodigoMaquina, DataTable dt,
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

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_COMPRAS_PRODUCTOS.P_ACTUALIZA_SOLI_BANDEJA";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_sum_codigo_solicitud", OracleDbType.Decimal)).Value = sCodigoSolicitud;
                myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2)).Value = dt.Rows[i]["pv_estado"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_usuario_responsable", OracleDbType.Decimal)).Value = sCodigoUsuarioResponsable;
                myCMD.Parameters.Add(new OracleParameter("pn_cantidad_entregar", OracleDbType.Decimal)).Value = dt.Rows[i]["pn_cantidad_entregar"].ToString().Length == 0 ? "0" : dt.Rows[i]["pn_cantidad_entregar"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_estado_entrega", OracleDbType.NVarchar2)).Value = dt.Rows[i]["pv_estado_entrega"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_cantidad_compra", OracleDbType.Decimal)).Value = dt.Rows[i]["pn_cantidad_compra"].ToString().Length == 0 ? "0" : dt.Rows[i]["pn_cantidad_compra"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_estado_compra", OracleDbType.NVarchar2)).Value = dt.Rows[i]["pv_estado_compra"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal_mod", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_maquina_mod", OracleDbType.NVarchar2)).Value = sCodigoMaquina;
                myCMD.Parameters.Add(new OracleParameter("pn_num_registro", OracleDbType.Decimal)).Value = dt.Rows[i]["pn_num_registro"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_prod_codigo", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["pv_prod_codigo"].ToString();

                OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                if (!r || sError.Trim().Length != 0 || sPV_Error.Trim().Length != 0)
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

        //16/07/2019
        //******Suministros/SumRecepcionSuministros.aspx
        public DataSet ListaSolicitudRecepcion(string sTipoBusqueda, string sCodigoSolicitud, string sUsuarioSolicitante, string sFechaInicial,
                                               string sFechaFinal, string sTipoSolicitud, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS_PRODUCTOS.P_BUSCA_SOLICITUD_RECEPCION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2, 200)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pn_sum_codigo_solicitud", OracleDbType.Decimal)).Value = sCodigoSolicitud;
            myCMD.Parameters.Add(new OracleParameter("pn_usu_solicitante", OracleDbType.Decimal)).Value = sUsuarioSolicitante;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_solicitud", OracleDbType.NVarchar2, 200)).Value = sTipoSolicitud;

            OracleParameter parameter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_LISTA_SOLICITUD", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        //16/07/2019
        //******Suministros/SumRecepcionSuministros.aspx
        public Boolean GuardarRecepcion(string sCodigSolicitud, string sCodigoUsuario, string sNombreUsuario, string sFechaRecepcion, string sObservaciones,
                                        string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigoMaquina,
                                        string sInputCodigoRecepcion, string sTipoSolicitud, DataTable dt, string sTotalIngresosEgresos,
                                        string sSumTipoRecepcion, string sEstado, out string sOutPutCodigoRecepcion, out string sPVError, out string sError)
        {
            int aux = 1;
            string sCodigoDocumentoEgreso = "", sCodigoDocumentoIngreso = "";
            string sTipoDocEgreso = "08", sTipoDocumentoIngreso = "04";
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS_PRODUCTOS.P_GUARDAR_RECEPCION_CAB", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_sum_codigo_solicitud", OracleDbType.Decimal)).Value = sCodigSolicitud;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_recepcion", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaRecepcion).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_maquina", OracleDbType.NVarchar2)).Value = sCodigoMaquina;
            myCMD.Parameters.Add(new OracleParameter("pv_sum_tipo_recepcion", OracleDbType.NVarchar2)).Value = sSumTipoRecepcion;
            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2, 200)).Value = sEstado;

            OracleParameter paramtersCodigoRecepcion = myCMD.Parameters.Add("pv_sum_codigo_recepcion", OracleDbType.NVarchar2, 200);
            paramtersCodigoRecepcion.Direction = ParameterDirection.InputOutput;
            paramtersCodigoRecepcion.Value = sInputCodigoRecepcion;

            OracleParameter paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sOutPutCodigoRecepcion = paramtersCodigoRecepcion.Value.ToString().ToUpper().Equals("NULL") ? "" : paramtersCodigoRecepcion.Value.ToString();

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (r && sError.Trim().Length == 0 && sPVError.Length == 0)
            {
                if (sSumTipoRecepcion == "U")//--S = SOCIOS U = COOPERATIVA Solo cuando es para la cooperativa se realizar la descarga del Kardex
                {
                    //---EGRESO CABECERA---
                    myCMD = new OracleCommand();
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_COMPRAS.P_INGRESOS_OTROS_ING_ENG_CAB";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = "0";
                    myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_AGENCIA", OracleDbType.Decimal)).Value = sCodigoAgencia;
                    myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;

                    OracleParameter paramtersCodigoDocumento = myCMD.Parameters.Add("PV_CODIGO_DOCUMENTO", OracleDbType.NVarchar2, 200);
                    paramtersCodigoDocumento.Direction = ParameterDirection.InputOutput;
                    paramtersCodigoDocumento.Value = "NEW";

                    myCMD.Parameters.Add(new OracleParameter("PV_DESCRIPCION", OracleDbType.NVarchar2)).Value = sOutPutCodigoRecepcion;
                    myCMD.Parameters.Add(new OracleParameter("PV_TIPO_DOCUMENTO", OracleDbType.NVarchar2)).Value = sTipoDocEgreso;
                    myCMD.Parameters.Add(new OracleParameter("PV_FECHA", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaRecepcion).ToString("dd/MM/yyyy")));
                    myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_BODEGA", OracleDbType.Decimal)).Value = "1";
                    myCMD.Parameters.Add(new OracleParameter("PN_VALOR_IVA", OracleDbType.Decimal)).Value = "0";
                    myCMD.Parameters.Add(new OracleParameter("PN_VALOR_SIN_IVA", OracleDbType.Decimal)).Value = "0";
                    myCMD.Parameters.Add(new OracleParameter("PN_PORC_IVA", OracleDbType.Decimal)).Value = "12";
                    myCMD.Parameters.Add(new OracleParameter("PN_COSTO_IVA", OracleDbType.Decimal)).Value = "0";
                    myCMD.Parameters.Add(new OracleParameter("PV_MOTIVO", OracleDbType.NVarchar2)).Value = "Egreso por recepcion de suministro usuario: " + sCodigoUsuario + " " + sNombreUsuario + " Nro.Recepcion: " + sOutPutCodigoRecepcion;
                    myCMD.Parameters.Add(new OracleParameter("PV_ESTADO", OracleDbType.NVarchar2)).Value = "N";
                    myCMD.Parameters.Add(new OracleParameter("PN_TOTAL_INGRESO", OracleDbType.Decimal)).Value = sTotalIngresosEgresos;
                    myCMD.Parameters.Add(new OracleParameter("PV_TIPO", OracleDbType.NVarchar2)).Value = "E";

                    myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUC_LOGEO", OracleDbType.Decimal)).Value = sCodigoSucursal;
                    myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_MAQUINA", OracleDbType.NVarchar2, 200)).Value = sCodigoMaquina;

                    OracleParameter paramterErrorEgreso = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                    paramterErrorEgreso.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sCodigoDocumentoEgreso = paramtersCodigoDocumento.Value.ToString().ToUpper().Equals("NULL") ? "" : paramtersCodigoDocumento.Value.ToString();
                    sPVError = paramterErrorEgreso.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorEgreso.Value.ToString();

                    if (r && sError.Trim().Length == 0 && sPVError.Trim().Length == 0)
                    {
                        //---INGRESO CABECERA---
                        /*myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_COMPRAS.P_INGRESOS_OTROS_ING_ENG_CAB";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = sCodigoSucursal;
                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_AGENCIA", OracleDbType.Decimal)).Value = sCodigoAgencia;
                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;

                        OracleParameter paramtersCodigoDocumentoIngre = myCMD.Parameters.Add("PV_CODIGO_DOCUMENTO", OracleDbType.NVarchar2, 200);
                        paramtersCodigoDocumentoIngre.Direction = ParameterDirection.InputOutput;
                        paramtersCodigoDocumentoIngre.Value = "NEW";

                        myCMD.Parameters.Add(new OracleParameter("PV_DESCRIPCION", OracleDbType.NVarchar2)).Value = sOutPutCodigoRecepcion;
                        myCMD.Parameters.Add(new OracleParameter("PV_TIPO_DOCUMENTO", OracleDbType.NVarchar2)).Value = sTipoDocumentoIngreso;
                        myCMD.Parameters.Add(new OracleParameter("PV_FECHA", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaRecepcion).ToString("dd/MM/yyyy")));
                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_BODEGA", OracleDbType.Decimal)).Value = "1";
                        myCMD.Parameters.Add(new OracleParameter("PN_VALOR_IVA", OracleDbType.Decimal)).Value = "0";
                        myCMD.Parameters.Add(new OracleParameter("PN_VALOR_SIN_IVA", OracleDbType.Decimal)).Value = "0";
                        myCMD.Parameters.Add(new OracleParameter("PN_PORC_IVA", OracleDbType.Decimal)).Value = "12";
                        myCMD.Parameters.Add(new OracleParameter("PN_COSTO_IVA", OracleDbType.Decimal)).Value = "0";
                        myCMD.Parameters.Add(new OracleParameter("PV_MOTIVO", OracleDbType.NVarchar2)).Value = "Ingreso por recepcion de suministro usuario: " + sCodigoUsuario + " Nro.Recepcion: " + sOutPutCodigoRecepcion;
                        myCMD.Parameters.Add(new OracleParameter("PV_ESTADO", OracleDbType.NVarchar2)).Value = "N";
                        myCMD.Parameters.Add(new OracleParameter("PN_TOTAL_INGRESO", OracleDbType.Decimal)).Value = sTotalIngresosEgresos;
                        myCMD.Parameters.Add(new OracleParameter("PV_TIPO", OracleDbType.NVarchar2)).Value = "I";

                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUC_LOGEO", OracleDbType.Decimal)).Value = sCodigoSucursal;
                        myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_MAQUINA", OracleDbType.NVarchar2, 200)).Value = sCodigoMaquina;

                        OracleParameter paramterErrorIngreso = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                        paramterErrorIngreso.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sCodigoDocumentoIngreso = paramtersCodigoDocumentoIngre.Value.ToString().ToUpper().Equals("NULL") ? "" : paramtersCodigoDocumentoIngre.Value.ToString();
                        sPVError = paramterErrorEgreso.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorEgreso.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans1.Rollback();
                            cn.Close();
                            return r;
                        }*/

                    }
                    else
                    {
                        myTrans1.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                if (dt != null)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_COMPRAS_PRODUCTOS.P_GUARDAR_RECEPCION_DET";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pv_sum_codigo_recepcion", OracleDbType.NVarchar2)).Value = sOutPutCodigoRecepcion;
                        myCMD.Parameters.Add(new OracleParameter("pn_sum_codigo_solicitud", OracleDbType.Decimal)).Value = sCodigSolicitud;
                        myCMD.Parameters.Add(new OracleParameter("pv_prod_codigo", OracleDbType.NVarchar2)).Value = dt.Rows[i]["PROD_CODIGO"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_cantidad", OracleDbType.Decimal)).Value = dt.Rows[i]["CANTIDAD"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_registro", OracleDbType.Decimal)).Value = aux;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("pv_tipo_solicitud", OracleDbType.NVarchar2)).Value = sTipoSolicitud;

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

                        if (sSumTipoRecepcion == "U")
                        {
                            //--EGRESO DETALLE--
                            myCMD = new OracleCommand();
                            myCMD.Connection = cn;
                            myCMD.CommandText = "PK_COMPRAS.P_INGRESOS_OTROS_ING_ENG_DET";
                            myCMD.CommandType = CommandType.StoredProcedure;

                            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = "0";
                            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_AGENCIA", OracleDbType.Decimal)).Value = sCodigoAgencia;
                            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
                            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_DOCUMENTO", OracleDbType.NVarchar2)).Value = sCodigoDocumentoEgreso;
                            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_BODEGA", OracleDbType.Decimal)).Value = "1";
                            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_PRODUCTO", OracleDbType.NVarchar2)).Value = dt.Rows[i]["PROD_CODIGO"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PN_CANTIDAD", OracleDbType.Decimal)).Value = dt.Rows[i]["CANTIDAD"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_IVA", OracleDbType.NVarchar2)).Value = "0";
                            myCMD.Parameters.Add(new OracleParameter("PN_COSTO", OracleDbType.Decimal)).Value = dt.Rows[i]["COSTO"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_TIPO_DOCUMENTO", OracleDbType.NVarchar2)).Value = sTipoDocEgreso;
                            myCMD.Parameters.Add(new OracleParameter("PN_TOTAL_REGISTRO", OracleDbType.Decimal)).Value = dt.Rows[i]["TOTAL"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_CUE_CODIGO", OracleDbType.NVarchar2)).Value = ".";
                            myCMD.Parameters.Add(new OracleParameter("PD_FECHA", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaRecepcion).ToString("dd/MM/yyyy")));
                            myCMD.Parameters.Add(new OracleParameter("PV_ESTADO", OracleDbType.NVarchar2)).Value = "N";
                            myCMD.Parameters.Add(new OracleParameter("PV_TIPO", OracleDbType.NVarchar2)).Value = "E";

                            OracleParameter paramterErrorDetEgreso = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                            paramterErrorDetEgreso.Direction = ParameterDirection.Output;

                            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                            sPVError = paramterErrorDetEgreso.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorDetEgreso.Value.ToString();

                            if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                            {
                                myTrans1.Rollback();
                                cn.Close();
                                return r;
                            }

                            //--INGRESO DETALLE--
                            /*myCMD = new OracleCommand();
                            myCMD.Connection = cn;
                            myCMD.CommandText = "PK_COMPRAS.P_INGRESOS_OTROS_ING_ENG_DET";
                            myCMD.CommandType = CommandType.StoredProcedure;

                            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = sCodigoSucursal;
                            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_AGENCIA", OracleDbType.Decimal)).Value = sCodigoAgencia;
                            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
                            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_DOCUMENTO", OracleDbType.NVarchar2)).Value = sCodigoDocumentoIngreso;
                            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_BODEGA", OracleDbType.Decimal)).Value = "1";
                            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_PRODUCTO", OracleDbType.NVarchar2)).Value = dt.Rows[i]["PROD_CODIGO"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PN_CANTIDAD", OracleDbType.Decimal)).Value = dt.Rows[i]["CANTIDAD"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_IVA", OracleDbType.NVarchar2)).Value = "0";
                            myCMD.Parameters.Add(new OracleParameter("PN_COSTO", OracleDbType.Decimal)).Value = dt.Rows[i]["COSTO"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_TIPO_DOCUMENTO", OracleDbType.NVarchar2)).Value = sTipoDocumentoIngreso;
                            myCMD.Parameters.Add(new OracleParameter("PN_TOTAL_REGISTRO", OracleDbType.Decimal)).Value = dt.Rows[i]["TOTAL"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("PV_CUE_CODIGO", OracleDbType.NVarchar2)).Value = ".";
                            myCMD.Parameters.Add(new OracleParameter("PD_FECHA", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaRecepcion).ToString("dd/MM/yyyy")));
                            myCMD.Parameters.Add(new OracleParameter("PV_ESTADO", OracleDbType.NVarchar2)).Value = "N";
                            myCMD.Parameters.Add(new OracleParameter("PV_TIPO", OracleDbType.NVarchar2)).Value = "I";

                            OracleParameter paramterErrorDetIngreso = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                            paramterErrorDetIngreso.Direction = ParameterDirection.Output;

                            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                            sPVError = paramterErrorDetIngreso.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorDetIngreso.Value.ToString();

                            if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length !=0)
                            {
                                myTrans1.Rollback();
                                cn.Close();
                                return r;
                            }*/
                        }
                    }


                    if (sSumTipoRecepcion == "U")
                    {
                        //--ACTUALIZA LOS CODIGOS DE INGRESO Y EGRESO
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_COMPRAS_PRODUCTOS.P_ACTUALIZA_COD_INGRESO_EGRESO";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pv_sum_codigo_recepcion", OracleDbType.NVarchar2)).Value = sOutPutCodigoRecepcion;
                        myCMD.Parameters.Add(new OracleParameter("pv_codigo_doc_egreso", OracleDbType.NVarchar2)).Value = sCodigoDocumentoEgreso;
                        myCMD.Parameters.Add(new OracleParameter("pv_tipo_doc_egreso", OracleDbType.NVarchar2)).Value = sTipoDocEgreso;
                        myCMD.Parameters.Add(new OracleParameter("pv_codigo_doc_ingreso", OracleDbType.NVarchar2)).Value = sCodigoDocumentoIngreso;
                        myCMD.Parameters.Add(new OracleParameter("pv_tipo_doc_ingreso", OracleDbType.NVarchar2)).Value = sTipoDocumentoIngreso;

                        OracleParameter paramterErrorActCod = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                        paramterErrorActCod.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramterErrorActCod.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorActCod.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans1.Rollback();
                            cn.Close();
                            return r;
                        }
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


        //16/07/2019
        //******Suministros/SumRecepcionSuministros.aspx
        public DataSet BuscaRecepcionSuministros(string sTipoBusqueda, string sCodigoRecepcion, string sCodigoUsuario, string sFechaInicial,
                                                 string sFechaFinal, string sSumTipoRecepcion, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS_PRODUCTOS.P_BUSCA_RECEP_SUMINISTROS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2, 200)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pv_sum_codigo_recepcion", OracleDbType.NVarchar2, 200)).Value = sCodigoRecepcion;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pv_sum_tipo_recepcion", OracleDbType.NVarchar2, 200)).Value = sSumTipoRecepcion;

            OracleParameter parameter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_RECEPCION_CAB", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_RECEPCION_DET", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        //18/07/2019
        //******Suministros/SumTramiteComprasSuministros.aspx
        public DataSet ListaSuminsitrosCompras(string sTipoBusqueda, string sCodigoSolicitud, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS_PRODUCTOS.P_BUSCA_SOLICITUD_COMPRA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2, 200)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pn_sum_codigo_solicitud", OracleDbType.Decimal)).Value = sCodigoSolicitud;

            OracleParameter parameter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_SOLICITUD_COMPRA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        //09/07/2019
        //******Suministros/SumTramiteComprasSuministros.aspx
        public Boolean GuardaTramiteCompras(string sAccion, string sCodigoSolicitud, string sCodigoProveedor, string sValor,
                                            string sObservaciones, string sCodigoUsuairo, string sCodigoEmpresa, string sCodigoSucursal,
                                            string sCodigoAgencia, string sCodigoMaquina, string sInputCodigoTramiteCompra, string compraTarDeb,
                                            out string sOutputCodigoTramiteCompra, DataTable dt, out string sPV_Error, out string sError)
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
            myCMD.CommandText = "PK_COMPRAS_PRODUCTOS.P_GUARDA_TRAMITE_COMPRA_CAB";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("pn_sum_codigo_solicitud", OracleDbType.Decimal)).Value = sCodigoSolicitud;
            myCMD.Parameters.Add(new OracleParameter("pv_prov_codigo", OracleDbType.NVarchar2)).Value = sCodigoProveedor;
            myCMD.Parameters.Add(new OracleParameter("pn_valor", OracleDbType.Decimal)).Value = sValor;
            myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuairo;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_maquina", OracleDbType.NVarchar2)).Value = sCodigoMaquina;
            myCMD.Parameters.Add(new OracleParameter("pv_compra_tar_deb", OracleDbType.NVarchar2)).Value = compraTarDeb;

            OracleParameter paramtersCodigoTramiteCompra = myCMD.Parameters.Add("pn_sum_cod_tramite_comp", OracleDbType.Decimal, 200);
            paramtersCodigoTramiteCompra.Direction = ParameterDirection.InputOutput;
            paramtersCodigoTramiteCompra.Value = sInputCodigoTramiteCompra.Length == 0 ? "-1" : sInputCodigoTramiteCompra;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sOutputCodigoTramiteCompra = paramtersCodigoTramiteCompra.Value.ToString().ToUpper().Equals("NULL") ? "" : paramtersCodigoTramiteCompra.Value.ToString();
            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            if (r && sError.Trim().Length == 0 && sPV_Error.Trim().Length == 0)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_COMPRAS_PRODUCTOS.P_GUARDA_TRAMITE_COMPRA_DET";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("pn_sum_codigo_solicitud", OracleDbType.Decimal)).Value = sCodigoSolicitud;
                    myCMD.Parameters.Add(new OracleParameter("pn_sum_cod_tramite_comp", OracleDbType.Decimal)).Value = sOutputCodigoTramiteCompra;
                    myCMD.Parameters.Add(new OracleParameter("pv_prod_codigo", OracleDbType.NVarchar2)).Value = dt.Rows[i]["PROD_CODIGO"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pn_cantidad", OracleDbType.Decimal)).Value = dt.Rows[i]["CANTIDAD"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

                    OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                    paramter3.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sPV_Error = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                    if (!r || sError.Trim().Length != 0 || sPV_Error.Trim().Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }

                }
            }
            else
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }

        //18/07/2019
        //******Suministros/PopupSumBuscaTramiteCompra.aspx
        public DataSet ListaTramiteCompra(string sTipoBusqueda, string sCodigoTramiteCompra, string sFechaInicial, string sFechaFinal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS_PRODUCTOS.P_BUSCA_TRAMITE_COMPRA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pv_sum_cod_tramite_comp", OracleDbType.NVarchar2)).Value = sCodigoTramiteCompra;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));

            OracleParameter parameter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_TRAMITE_COMPRA_CAB", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_TRAMITE_COMPRA_DET", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        //22/07/2019
        //******Suministros/PopupSumBuscaSolicitudCompra.aspx
        public DataSet ListaCompraSuministrosPendientes(string sTipoBusqueda, string sCodigoTramiteCompra, string sFechaInicial, string sFechaFinal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS_PRODUCTOS.P_LISTA_COMPRA_SUMI_PEND", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pv_sum_cod_tramite_comp", OracleDbType.NVarchar2)).Value = sCodigoTramiteCompra;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));

            OracleParameter parameter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_SUM_COMPRA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        //24/07/2019
        //******Compras/PopupSumBuscaSolicitudCompra.aspx
        public DataSet DetalleProductoCompra(string sNumeroFacturaEstablecimiento, string sNumeroFacturaPuntoEmi, string sNumeroFactSecuencia, string sCodigoProveedor,
                                             out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS_PRODUCTOS.P_DETALLE_PRODUCTO_COMPRA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_ccom_num_fac_establ", OracleDbType.NVarchar2, 200)).Value = sNumeroFacturaEstablecimiento;
            myCMD.Parameters.Add(new OracleParameter("pv_ccom_num_fac_puntoemite", OracleDbType.NVarchar2, 200)).Value = sNumeroFacturaPuntoEmi;
            myCMD.Parameters.Add(new OracleParameter("pv_ccom_num_fac_secuencia", OracleDbType.NVarchar2, 200)).Value = sNumeroFactSecuencia;
            myCMD.Parameters.Add(new OracleParameter("pv_prov_codigo", OracleDbType.NVarchar2, 200)).Value = sCodigoProveedor;

            OracleParameter parameter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_DET_PRODUCTO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        //26/07/2019
        //******Suministros/SumKardexSiministros.aspx
        public DataSet KardexSuministros(string sProductoInicial, string sProductoFinal, string sSucursalInicial, string sSucursalFinal,
                                         string sFechaInicial, string sFechaFinal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS_PRODUCTOS.P_KARDEX_SUMINISTROS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_prod_incio", OracleDbType.NVarchar2, 200)).Value = sProductoInicial;
            myCMD.Parameters.Add(new OracleParameter("pv_prod_final", OracleDbType.NVarchar2, 200)).Value = sProductoFinal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_suc_ini", OracleDbType.Decimal)).Value = sSucursalInicial;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_suc_fin", OracleDbType.Decimal)).Value = sSucursalFinal;
            myCMD.Parameters.Add(new OracleParameter("pd_fechainicio", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fechafinal", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));

            OracleParameter parameter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_KARDEX_CAB", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_KARDEX_DET", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        //29/07/2019
        //******Suministros/SumBandejaSolicitudSuministros.aspx
        public DataSet ExistenciaProductos(string sCodigoSucursal, string sCodigoProducto, out string sIngresos, out string sEgresos, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS_PRODUCTOS.P_EXISTENCIA_POR_PRODUCTO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pv_producto", OracleDbType.NVarchar2, 200)).Value = sCodigoProducto;

            OracleParameter parameterIngresos = myCMD.Parameters.Add("pn_ingresos", OracleDbType.NVarchar2, 5000);
            parameterIngresos.Direction = ParameterDirection.Output;

            OracleParameter parameterEgresos = myCMD.Parameters.Add("pn_egresos", OracleDbType.NVarchar2, 5000);
            parameterEgresos.Direction = ParameterDirection.Output;

            OracleParameter parameterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_SUM_COMPRA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sIngresos = parameterIngresos.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterIngresos.Value.ToString();
            sEgresos = parameterEgresos.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterEgresos.Value.ToString();
            sPVError = parameterError.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterError.Value.ToString();

            return dt;
        }

        //01/08/2019
        //******Compras/OtrosEgresos.aspx
        public DataSet DocumentosIngresosEgreso(string sCodigoEmpresa, string sTipoDocCodigo, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS_PRODUCTOS.P_TIPO_DOC_INGRESOS_EGRESOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_doc_codigo", OracleDbType.NVarchar2, 200)).Value = sTipoDocCodigo;

            OracleParameter parameter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_DOCUMENTO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        //01/08/2019
        //******Suministros/SumSolicitudSumnistros.aspx
        public DataSet ListaProductoSolicitud(string sTipoBusqueda, string sCodigoDescripcion, string sDepartamentoCodigo, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS_PRODUCTOS.P_BUSCA_PRODUCTOS_SOLI", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2, 200)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pv_cod_descripcion", OracleDbType.NVarchar2, 200)).Value = sCodigoDescripcion;
            myCMD.Parameters.Add(new OracleParameter("pv_dep_codigo", OracleDbType.NVarchar2, 200)).Value = sDepartamentoCodigo;

            OracleParameter parameter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_LISTA_PRODUCTO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        //22/08/2019
        //******Suministros/SumSolicitudSumnistros.aspx
        public DataSet ListaDestino(string sCodigoTabla, string sDepartamentoCodigo, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS_PRODUCTOS.P_DESTINO_SOLI_SUM", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_tabla", OracleDbType.Decimal)).Value = sCodigoTabla;
            myCMD.Parameters.Add(new OracleParameter("pv_dep_codigo", OracleDbType.NVarchar2, 200)).Value = sDepartamentoCodigo;

            OracleParameter parameter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_DESTINO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        //22/08/2019
        //******Suministros/SumSolicitudSumnistros.aspx
        public DataSet ListaSubDestino(string sCodigoTabla, string sCodigoCampo1, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS_PRODUCTOS.P_SUBDESTINO_SOLI_SUM", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_tabla", OracleDbType.Decimal)).Value = sCodigoTabla;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_campo1", OracleDbType.NVarchar2, 200)).Value = sCodigoCampo1;

            OracleParameter parameter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_SUBDESTINO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        //22/08/2019
        //******Suministros/SumRecepcionSumnistrosSocios.aspx
        public DataSet ListaSolicitudRecepcionSocios(string sTipoBusqueda, string sCodigoSolicitud, string sUsuarioSolicitante, string sFechaInicial,
                                               string sFechaFinal, string sTipoSolicitud, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS_PRODUCTOS.P_BUSCA_SOLI_RECEPCION_SOCIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2, 200)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pn_sum_codigo_solicitud", OracleDbType.Decimal)).Value = sCodigoSolicitud;
            myCMD.Parameters.Add(new OracleParameter("pn_usu_solicitante", OracleDbType.Decimal)).Value = sUsuarioSolicitante;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_solicitud", OracleDbType.NVarchar2, 200)).Value = sTipoSolicitud;

            OracleParameter parameter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_LISTA_SOLICITUD", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();
            return dt;
        }

        //23/08/2019
        //******Suministros/SumAsignacionSuministrosSocios.aspx
        public DataSet ListaSuministrosSocios(string sCodigoSucursal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS_PRODUCTOS.P_LISTA_SUMINISTROS_SOCIOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;

            OracleParameter parameter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_DET_PRODUCTO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            return dt;
        }

        //26/08/2019
        //******Suministros/SumAsignacionSuministrosSocios.aspx
        public DataSet ListaRecepcionSocios(string sCodigoSucursal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS_PRODUCTOS.P_LISTA_RECEPCION_SOCIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;

            OracleParameter parameter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_DET_PRODUCTO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            return dt;
        }

        //08/07/2019
        //******Suministros/SumAsignacionSuministrosSocios.aspx
        public Boolean GuardarAsignacionSuministro(string sAccion, string sCodigoSocio, string sObservaciones, string sCodigoUsuario,
                                                   string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigoTerminal,
                                                   string sEstado, string sCodigoMovimiento, string sInputCodigAsignacion, DataTable dt, out string sOutPutCodigoAsignacion, out string sPVError, out string sError)
        {
            int aux = 1;
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS_PRODUCTOS.P_GUARDA_ASIG_SUMI_SOCIO_CAB", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 200)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pv_terminal", OracleDbType.NVarchar2, 200)).Value = sCodigoTerminal;
            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2)).Value = sEstado;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento", OracleDbType.NVarchar2)).Value = sCodigoMovimiento;

            OracleParameter paramtersCodigoSoli = myCMD.Parameters.Add("pn_sum_codigo_asignacion", OracleDbType.Decimal);
            paramtersCodigoSoli.Direction = ParameterDirection.InputOutput;
            paramtersCodigoSoli.Value = sInputCodigAsignacion.Length == 0 ? "-1" : sInputCodigAsignacion;

            OracleParameter paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sOutPutCodigoAsignacion = paramtersCodigoSoli.Value.ToString().ToUpper().Equals("NULL") ? "" : paramtersCodigoSoli.Value.ToString();

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (r && sError.Trim().Length == 0 && sPVError.Length == 0)
            {
                if (dt != null)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_COMPRAS_PRODUCTOS.P_GUARDA_ASIG_SUMI_SOCIO_DET";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_sum_codigo_asignacion", OracleDbType.Decimal)).Value = sOutPutCodigoAsignacion;
                        myCMD.Parameters.Add(new OracleParameter("pv_sum_codigo_recepcion", OracleDbType.NVarchar2)).Value = dt.Rows[i]["sum_codigo_recepcion"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_prod_codigo", OracleDbType.NVarchar2)).Value = dt.Rows[i]["prod_codigo"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_cantidad", OracleDbType.Decimal)).Value = dt.Rows[i]["cantidad"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2)).Value = sEstado;
                        myCMD.Parameters.Add(new OracleParameter("pn_orden", OracleDbType.Decimal)).Value = aux;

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

        //26/08/2019
        //******Suministros/SumAsignacionSuministrosSocios.aspx
        public DataSet ListaAsignacionSocios(string sTipoBusqueda, string sFiltro, string sFechaInicial, string sFechaFinal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS_PRODUCTOS.P_BUSCA_ASIG_SUMI_SOCIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pn_filtro", OracleDbType.Decimal)).Value = sFiltro;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));

            OracleParameter parameter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CAB_ASIGNACION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DET_ASIGNACION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            return dt;
        }

        //27/08/2019
        //******Suministros/SumAsignacionSuministrosSocios.aspx
        public Boolean GuardarEntregaSumiSocios(string sCodigoEmpresa, string sCodigoSucursalEgreso, string sCodigoAgencia, string sCodigoUsuario,
                                                string sTipoDocumento, string sDescripcion, string sCodigoTipoDocumento, string sFecha,
                                                string sCodigoBodega, string sValorIva, string sValorSinIva, string sPorcIva, string sCostoIva,
                                                string sMotivo, string sEstado, string sTotalIngresos, string sTipoIE, string sCodigoSucursalLogeo,
                                                string sCodigoMaquina, DataTable dt, string sCodigoAsignacion, string sObservacionesEntrega,
                                                out string sDevTipoDocumento, out string sPVError, out string sError)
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
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = sCodigoSucursalEgreso;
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
                    myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = sCodigoSucursalEgreso;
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

                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_COMPRAS_PRODUCTOS.P_ACTUALIZA_ENTREGA_SUM_SOCIO";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("pn_sum_codigo_asignacion", OracleDbType.Decimal)).Value = sCodigoAsignacion;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario_entrega", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal_ntrega", OracleDbType.Decimal)).Value = sCodigoSucursalLogeo;
                myCMD.Parameters.Add(new OracleParameter("pv_observaciones_entrega", OracleDbType.NVarchar2, 500)).Value = sObservacionesEntrega;
                myCMD.Parameters.Add(new OracleParameter("pv_terminal_entrega", OracleDbType.NVarchar2, 200)).Value = sCodigoMaquina;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_doc_egreso", OracleDbType.NVarchar2, 200)).Value = sDevTipoDocumento;
                myCMD.Parameters.Add(new OracleParameter("pv_tipo_doc_egreso", OracleDbType.NVarchar2, 200)).Value = sCodigoTipoDocumento;

                OracleParameter paramterErrorAct = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterErrorAct.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterErrorAct.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorAct.Value.ToString();
                if (!r || sPVError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }


                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_CONTABILIZA_COMPRAS.P_CONTA_SUMUNISTROS_PROMOCION";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("PV_SUM_CODIGO_ASIGNACION", OracleDbType.NVarchar2)).Value = sCodigoAsignacion;
                myCMD.Parameters.Add(new OracleParameter("Pv_destino_entrega", OracleDbType.NVarchar2)).Value = "SOCIO";
                myCMD.Parameters.Add(new OracleParameter("Pd_fecha_registro", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(System.DateTime.Now.ToString()).ToString("dd/MM/yyyy")));

                OracleParameter paramterErrorConta = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
                paramterErrorConta.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterErrorConta.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorConta.Value.ToString();
                if (!r || sPVError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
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

        //27/08/2019
        //******Suministros/SumAsignacionSuministrosSocios.aspx
        public DataSet ImprimirEntregaSumiSocios(string sCodigoAsignacion, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS_PRODUCTOS.P_IMPRIME_ASIG_SUMI_SOCIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_sum_codigo_asignacion", OracleDbType.Decimal)).Value = sCodigoAsignacion;

            OracleParameter parameter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CAB_ASIGNACION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DET_ASIGNACION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            return dt;
        }

        //27/08/2019
        //******TRANSACCIONES.aspx
        public DataSet ValidaEntregarSemillas(string sCodigoSocio, string sCodigoMovimiento, string sCodigoProducto,
                                              string sCodigoEmpresa, string sCodigoSucursal, out string sValidaEntrega, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS_PRODUCTOS.P_VAL_ENTREGA_SEMILLA_SOCIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento", OracleDbType.Decimal)).Value = sCodigoMovimiento;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;

            OracleParameter parameterValida = myCMD.Parameters.Add("pv_valida_entrega", OracleDbType.NVarchar2, 5000);
            parameterValida.Direction = ParameterDirection.Output;

            OracleParameter parameterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sValidaEntrega = parameterValida.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterValida.Value.ToString();
            sPVError = parameterError.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterError.Value.ToString();

            return dt;
        }

        //**29/08/2019
        //******TRANSACCIONES.aspx
        public Boolean GuardarSemillaSocios(string sCodigoSocio, string sCodigoUsuario, string sCodigoEmpresa, string sCodigoSucursal,
                                            string sCodigoAgencia, string sTerminal, string sCodigoMoviento, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS_PRODUCTOS.P_GUARDA_SEMILLA_SOCIOS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pv_terminal", OracleDbType.NVarchar2)).Value = sTerminal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento", OracleDbType.Decimal)).Value = sCodigoMoviento;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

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

        //30/08/2019
        //******Suministros/SumDevolucionSuministros.aspx
        public DataSet ListaRecepcionSuministrosDev(string sTipoBusqueda, string sSumCodigoRecepcion, string sCodigoUsuario, string sTipoRecepcion,
                                                    string sFechaInicial, string sFechaFinal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS_PRODUCTOS.P_BUSCA_RECEP_SUMI_DEV", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pv_sum_codigo_recepcion", OracleDbType.NVarchar2)).Value = sSumCodigoRecepcion;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_sum_tipo_recepcion", OracleDbType.NVarchar2)).Value = sTipoRecepcion;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));

            OracleParameter parameterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_RECEP_SUM", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameterError.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterError.Value.ToString();

            return dt;
        }

        //30/08/2019
        //******Suministros/SumDevolucionSuministros.aspx
        public Boolean GuardarDevolucionSuministro(string sSumCodigoRecepcion, string sFechaDevolucion, string sObservaciones, string sEstado,
                                                   string sCodigoUsuario, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia,
                                                   string sCodigoTerminal, string sInputSumCodigoDevolucion, DataTable dt,
                                                   out string sOutPutCodigoSumDevolucion, out string sPVError, out string sError)
        {
            int aux = 1;
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS_PRODUCTOS.P_GUARDAR_DEVOLUCION_CAB", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_sum_codigo_recepcion", OracleDbType.NVarchar2)).Value = sSumCodigoRecepcion;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_devolucion", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaDevolucion).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 200)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2)).Value = sEstado;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_maquina", OracleDbType.NVarchar2)).Value = sCodigoTerminal;

            OracleParameter paramtersCodigoDevolucion = myCMD.Parameters.Add("pv_sum_codigo_devolucion", OracleDbType.NVarchar2, 200);
            paramtersCodigoDevolucion.Direction = ParameterDirection.InputOutput;
            paramtersCodigoDevolucion.Value = sInputSumCodigoDevolucion;

            OracleParameter paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sOutPutCodigoSumDevolucion = paramtersCodigoDevolucion.Value.ToString().ToUpper().Equals("NULL") ? "" : paramtersCodigoDevolucion.Value.ToString();

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (r && sError.Trim().Length == 0 && sPVError.Length == 0)
            {
                if (dt != null)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_COMPRAS_PRODUCTOS.P_GUARDAR_DEVOLUCION_DET";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pv_sum_codigo_devolucion", OracleDbType.NVarchar2)).Value = sOutPutCodigoSumDevolucion;
                        myCMD.Parameters.Add(new OracleParameter("pv_prod_codigo", OracleDbType.NVarchar2)).Value = dt.Rows[i]["prod_codigo"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_cantidad", OracleDbType.Decimal)).Value = dt.Rows[i]["cantidad"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_num_registro", OracleDbType.Decimal)).Value = aux;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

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

        //02/09/2019
        //******Suministros/PopuSumBuscaDevolucionSumi.aspx
        public DataSet BuscaDevolucionSuministros(string sTipoBusqueda, string sSumCodigoDevolucion, string sCodigoUsuario,
                                                  string sFechaInicial, string sFechaFinal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS_PRODUCTOS.P_BUSCA_DEVOLUCION_SUMI", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pv_sum_codigo_devolucion", OracleDbType.NVarchar2)).Value = sSumCodigoDevolucion;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));

            OracleParameter parameterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_DEV_CAB", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DEV_DET", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameterError.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterError.Value.ToString();

            return dt;
        }

        //02/09/2019
        //******Suministros/PopuSumBuscaDevolucionSumi.aspx
        public DataSet DevolucionSuministrosBandeja(string sTipoBusqueda, string sSumCodigoDevolucion, string sCodigoUsuario,
                                                    string sFechaInicial, string sFechaFinal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS_PRODUCTOS.P_BUSCA_DEVOLUCION_SUMI_BAND", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pv_sum_codigo_devolucion", OracleDbType.NVarchar2)).Value = sSumCodigoDevolucion;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));

            OracleParameter parameterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_DEVOLUCION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameterError.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterError.Value.ToString();

            return dt;
        }

        //03/09/2019
        //******Suministros/SumBandejaSolicitudSuministros.aspx
        public Boolean RecibirDevolucion(string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigoUsuario,
                                         string sInputCodigoDocumentoIngreso, string sDescripcionIngreso, string sTipoDocumentoIngreso,
                                         string sFechaRecepcion, string sMotivo, string sTotalIngresosEgresos, string sCodigoMaquina,
                                         string sSumCodigoDevolucion, out string sCodigoDocumentoIngreso, string sEstado,
                                         string sObservacionesRecibe, DataTable dt, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS.P_INGRESOS_OTROS_ING_ENG_CAB", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = "0";
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_AGENCIA", OracleDbType.Decimal)).Value = "1";
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter paramtersCodigoDocumentoIngre = myCMD.Parameters.Add("PV_CODIGO_DOCUMENTO", OracleDbType.NVarchar2, 200);
            paramtersCodigoDocumentoIngre.Direction = ParameterDirection.InputOutput;
            paramtersCodigoDocumentoIngre.Value = sInputCodigoDocumentoIngreso;

            myCMD.Parameters.Add(new OracleParameter("PV_DESCRIPCION", OracleDbType.NVarchar2)).Value = sDescripcionIngreso;
            myCMD.Parameters.Add(new OracleParameter("PV_TIPO_DOCUMENTO", OracleDbType.NVarchar2)).Value = sTipoDocumentoIngreso;
            myCMD.Parameters.Add(new OracleParameter("PV_FECHA", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaRecepcion).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_BODEGA", OracleDbType.Decimal)).Value = "1";
            myCMD.Parameters.Add(new OracleParameter("PN_VALOR_IVA", OracleDbType.Decimal)).Value = "0";
            myCMD.Parameters.Add(new OracleParameter("PN_VALOR_SIN_IVA", OracleDbType.Decimal)).Value = "0";
            myCMD.Parameters.Add(new OracleParameter("PN_PORC_IVA", OracleDbType.Decimal)).Value = "12";
            myCMD.Parameters.Add(new OracleParameter("PN_COSTO_IVA", OracleDbType.Decimal)).Value = "0";
            myCMD.Parameters.Add(new OracleParameter("PV_MOTIVO", OracleDbType.NVarchar2)).Value = sMotivo;
            myCMD.Parameters.Add(new OracleParameter("PV_ESTADO", OracleDbType.NVarchar2)).Value = "N";
            myCMD.Parameters.Add(new OracleParameter("PN_TOTAL_INGRESO", OracleDbType.Decimal)).Value = sTotalIngresosEgresos;
            myCMD.Parameters.Add(new OracleParameter("PV_TIPO", OracleDbType.NVarchar2)).Value = "I";

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUC_LOGEO", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_MAQUINA", OracleDbType.NVarchar2, 200)).Value = sCodigoMaquina;

            OracleParameter paramterErrorIngreso = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterErrorIngreso.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sCodigoDocumentoIngreso = paramtersCodigoDocumentoIngre.Value.ToString().ToUpper().Equals("NULL") ? "" : paramtersCodigoDocumentoIngre.Value.ToString();
            sPVError = paramterErrorIngreso.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorIngreso.Value.ToString();

            if (r && sError.Trim().Length == 0 && sPVError.Length == 0)
            {
                //--ACTUALIZA LOS CODIGOS DE INGRESO
                myCMD = new OracleCommand();
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_COMPRAS_PRODUCTOS.P_ACTUALIZA_DEV_RECEPCION_CAB";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2)).Value = sEstado;
                myCMD.Parameters.Add(new OracleParameter("pv_tipo_doc_ingreso", OracleDbType.NVarchar2)).Value = sTipoDocumentoIngreso;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_doc_ingreso", OracleDbType.NVarchar2)).Value = sCodigoDocumentoIngreso;
                myCMD.Parameters.Add(new OracleParameter("pv_observaciones_recep_dev", OracleDbType.NVarchar2, 500)).Value = sObservacionesRecibe;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usu_recep_dev", OracleDbType.NVarchar2)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_suc_recep_dev", OracleDbType.NVarchar2)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_agen_recep_dev", OracleDbType.NVarchar2)).Value = sCodigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("pv_codigo_maq_recep_dev", OracleDbType.NVarchar2)).Value = sCodigoMaquina;
                myCMD.Parameters.Add(new OracleParameter("pv_sum_codigo_devolucion", OracleDbType.NVarchar2)).Value = sSumCodigoDevolucion;

                OracleParameter paramterErrorActCod = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterErrorActCod.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterErrorActCod.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorActCod.Value.ToString();

                if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                {
                    myTrans1.Rollback();
                    cn.Close();
                    return r;
                }

                if (dt != null)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        //--INGRESO DETALLE--
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_COMPRAS.P_INGRESOS_OTROS_ING_ENG_DET";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = "0";
                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_AGENCIA", OracleDbType.Decimal)).Value = "1";
                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
                        myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_DOCUMENTO", OracleDbType.NVarchar2)).Value = sCodigoDocumentoIngreso;
                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_BODEGA", OracleDbType.Decimal)).Value = "1";
                        myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_PRODUCTO", OracleDbType.NVarchar2)).Value = dt.Rows[i]["PROD_CODIGO"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("PN_CANTIDAD", OracleDbType.Decimal)).Value = dt.Rows[i]["CANTIDAD"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("PV_IVA", OracleDbType.NVarchar2)).Value = "0";
                        myCMD.Parameters.Add(new OracleParameter("PN_COSTO", OracleDbType.Decimal)).Value = dt.Rows[i]["COSTO"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("PV_TIPO_DOCUMENTO", OracleDbType.NVarchar2)).Value = sTipoDocumentoIngreso;
                        myCMD.Parameters.Add(new OracleParameter("PN_TOTAL_REGISTRO", OracleDbType.Decimal)).Value = dt.Rows[i]["TOTAL"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("PV_CUE_CODIGO", OracleDbType.NVarchar2)).Value = ".";
                        myCMD.Parameters.Add(new OracleParameter("PD_FECHA", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaRecepcion).ToString("dd/MM/yyyy")));
                        myCMD.Parameters.Add(new OracleParameter("PV_ESTADO", OracleDbType.NVarchar2)).Value = "N";
                        myCMD.Parameters.Add(new OracleParameter("PV_TIPO", OracleDbType.NVarchar2)).Value = "I";

                        OracleParameter paramterErrorDetIngreso = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                        paramterErrorDetIngreso.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramterErrorDetIngreso.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorDetIngreso.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans1.Rollback();
                            cn.Close();
                            return r;
                        }

                        //--INGRESO DETALLE--
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_COMPRAS_PRODUCTOS.P_ACTUALIZA_DEV_RECEPCION_DET";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_cantidad_recep_dev", OracleDbType.Decimal)).Value = dt.Rows[i]["CANTIDAD"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_sum_codigo_devolucion", OracleDbType.NVarchar2)).Value = sSumCodigoDevolucion;
                        myCMD.Parameters.Add(new OracleParameter("pv_prod_codigo", OracleDbType.NVarchar2)).Value = dt.Rows[i]["PROD_CODIGO"].ToString();

                        OracleParameter paramterErrorDetDev = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                        paramterErrorDetDev.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramterErrorDetDev.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorDetDev.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans1.Rollback();
                            cn.Close();
                            return r;
                        }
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

        //03/09/2019
        //******Suministros/SumBandejaSolicitudSuministros.aspx
        public Boolean RecibirDevolucionSocios(string sCodigoSucursal, string sCodigoAgencia, string sCodigoUsuario,
                                               string sTipoDocumentoIngreso, string sCodigoDocIngreso, string sCodigoMaquina, string sSumCodigoDevolucion, string sEstado,
                                               string sObservacionesRecibe, DataTable dt, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS_PRODUCTOS.P_ACTUALIZA_DEV_RECEPCION_CAB", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2)).Value = sEstado;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_doc_ingreso", OracleDbType.NVarchar2)).Value = sTipoDocumentoIngreso;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_doc_ingreso", OracleDbType.NVarchar2)).Value = sCodigoDocIngreso;
            myCMD.Parameters.Add(new OracleParameter("pv_observaciones_recep_dev", OracleDbType.NVarchar2, 500)).Value = sObservacionesRecibe;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usu_recep_dev", OracleDbType.NVarchar2)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_suc_recep_dev", OracleDbType.NVarchar2)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agen_recep_dev", OracleDbType.NVarchar2)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_maq_recep_dev", OracleDbType.NVarchar2)).Value = sCodigoMaquina;
            myCMD.Parameters.Add(new OracleParameter("pv_sum_codigo_devolucion", OracleDbType.NVarchar2)).Value = sSumCodigoDevolucion;

            OracleParameter paramterErrorActCod = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterErrorActCod.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramterErrorActCod.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorActCod.Value.ToString();

            if (r && sError.Trim().Length == 0 && sPVError.Length == 0)
            {

                if (dt != null)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        //--INGRESO DETALLE--
                        myCMD = new OracleCommand();
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_COMPRAS_PRODUCTOS.P_ACTUALIZA_DEV_RECEPCION_DET";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_cantidad_recep_dev", OracleDbType.Decimal)).Value = dt.Rows[i]["CANTIDAD"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_sum_codigo_devolucion", OracleDbType.NVarchar2)).Value = sSumCodigoDevolucion;
                        myCMD.Parameters.Add(new OracleParameter("pv_prod_codigo", OracleDbType.NVarchar2)).Value = dt.Rows[i]["PROD_CODIGO"].ToString();

                        OracleParameter paramterErrorDetDev = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                        paramterErrorDetDev.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramterErrorDetDev.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorDetDev.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                        {
                            myTrans1.Rollback();
                            cn.Close();
                            return r;
                        }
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
        //04/09/2019
        //******Suministros/PopuSumBuscaRecepcionDevolucion.aspx
        public DataSet BuscaRecepcionDevolucion(string sTipoBusqueda, string sSumCodigoDevolucion, string sCodigoUsuario,
                                                string sFechaInicial, string sFechaFinal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS_PRODUCTOS.P_BUSCA_RECEPCION_DEV", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pv_sum_codigo_devolucion", OracleDbType.NVarchar2)).Value = sSumCodigoDevolucion;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));

            OracleParameter parameterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_DEVOLUCION_CAB", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DEVOLUCION_DET", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameterError.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterError.Value.ToString();

            return dt;
        }

        //**18/03/2020
        //******Suministros/PopupSumBuscaSolicitudCompras.aspx
        public DataSet ListaDetalleSuministros(string sCodigoTramiteCompra, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS_PRODUCTOS.P_LISTA_DET_SUMINISTROS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_sum_cod_tramite_comp", OracleDbType.Decimal)).Value = sCodigoTramiteCompra;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }


        //**10/12/2020
        //******Suministros/SumAsignacionPremiosInversiones.aspx
        public DataSet ListaPremiosSocios(out string sMensajeError, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_INCENTIVOS.P_ASIGNA_PREMIOS_POLIZAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramterMensaje = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
            paramterMensaje.Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_PROD_SOLICITA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_SUCURSALES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_PREMIOS_SOCIOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sMensajeError = paramterMensaje.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterMensaje.Value.ToString();
            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //10/12/2020
        //******Suministros/SumAsignacionPremiosInversiones.aspx
        public Boolean GuardarAsignacionPremiosPoliza(string sAccion, string sCodigoUsuarioSolicitante, string sCodigoPrioridad, string sCodigoUsuario, string sCodigoEmpresa,
                                                      string sCodigoAgencia, string sCodigoTerminal, string sCodigoDepartamento, DataTable dtSucursales, DataTable dtPremios, DataTable dtSocios, DataTable dtPremiosSocio,
                                                      string sCodigoDestino, string sCodigoSubdestino, string sObservacionesAsigSumiSocio,
                                                      out string sOutPutCodigoSolicitud, out string sOutPutCodigoRecepcion, out string sOutPutCodigoAsignacionSocio, out string sPVError, out string sError)
        {
            int aux = 1;

            cn.Open();
            OracleTransaction myTrans1;
            OracleCommand myCMD = new OracleCommand();
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans1;
            myCMD.Connection = cn;
            Boolean r = true;
            sError = "";
            sPVError = "";
            sOutPutCodigoSolicitud = "";
            sOutPutCodigoRecepcion = "";
            sOutPutCodigoAsignacionSocio = "";

            try
            {
                for (int i = 0; i < dtSucursales.Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans1;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_COMPRAS_PRODUCTOS.P_GUARDAR_SOLI_CAB_PREMIOS";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2)).Value = sAccion;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_usu_solicitante", OracleDbType.Decimal)).Value = sCodigoUsuarioSolicitante;
                    myCMD.Parameters.Add(new OracleParameter("pv_codigo_prioridad", OracleDbType.NVarchar2, 200)).Value = sCodigoPrioridad;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = dtSucursales.Rows[i]["codigo_sucursal"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                    myCMD.Parameters.Add(new OracleParameter("pv_codigo_terminal", OracleDbType.NVarchar2, 200)).Value = sCodigoTerminal;
                    myCMD.Parameters.Add(new OracleParameter("pv_dep_codigo", OracleDbType.NVarchar2, 200)).Value = sCodigoDepartamento;
                    myCMD.Parameters.Add(new OracleParameter("pv_codigo_destino", OracleDbType.NVarchar2, 200)).Value = sCodigoDestino;
                    myCMD.Parameters.Add(new OracleParameter("pv_codigo_subdestino", OracleDbType.NVarchar2, 200)).Value = sCodigoSubdestino;

                    OracleParameter paramtersCodigoSoli = myCMD.Parameters.Add("pn_sum_codigo_solicitud", OracleDbType.Decimal);
                    paramtersCodigoSoli.Direction = ParameterDirection.Output;

                    OracleParameter paramtersCodigoRecepcion = myCMD.Parameters.Add("pv_sum_codigo_recepcion", OracleDbType.NVarchar2, 50);
                    paramtersCodigoRecepcion.Direction = ParameterDirection.Output;

                    OracleParameter paramter2 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                    paramter2.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sOutPutCodigoSolicitud = paramtersCodigoSoli.Value.ToString().ToUpper().Equals("NULL") ? "" : paramtersCodigoSoli.Value.ToString();
                    sOutPutCodigoRecepcion = paramtersCodigoRecepcion.Value.ToString().ToUpper().Equals("NULL") ? "" : paramtersCodigoRecepcion.Value.ToString();

                    sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

                    if (r && sError.Trim().Length == 0 && sPVError.Length == 0)
                    {
                        if (dtPremios != null)
                        {
                            for (int j = 0; j < dtPremios.Rows.Count; j++)
                            {
                                if (dtSucursales.Rows[i]["codigo_sucursal"].ToString() == dtPremios.Rows[j]["codigo_sucursal"].ToString())
                                {
                                    myCMD = new OracleCommand();
                                    myCMD.Connection = cn;
                                    myCMD.CommandText = "PK_COMPRAS_PRODUCTOS.P_GUARDAR_SOLI_DET_PREMIOS";
                                    myCMD.CommandType = CommandType.StoredProcedure;

                                    myCMD.Parameters.Add(new OracleParameter("pn_sum_codigo_solicitud", OracleDbType.Decimal)).Value = sOutPutCodigoSolicitud;
                                    myCMD.Parameters.Add(new OracleParameter("pv_sum_codigo_recepcion", OracleDbType.NVarchar2)).Value = sOutPutCodigoRecepcion;
                                    myCMD.Parameters.Add(new OracleParameter("pv_prod_codigo", OracleDbType.NVarchar2)).Value = dtPremios.Rows[j]["PROD_CODIGO"].ToString();
                                    myCMD.Parameters.Add(new OracleParameter("pn_cantidad", OracleDbType.Decimal)).Value = dtPremios.Rows[j]["CANTIDAD_SOLICITA"].ToString();
                                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                                    myCMD.Parameters.Add(new OracleParameter("pn_num_registro", OracleDbType.Decimal)).Value = aux;
                                    myCMD.Parameters.Add(new OracleParameter("pn_usuario_responsable", OracleDbType.Decimal)).Value = sCodigoUsuario;
                                    myCMD.Parameters.Add(new OracleParameter("pn_cantidad_entregar", OracleDbType.Decimal)).Value = dtPremios.Rows[j]["CANTIDAD_SOLICITA"].ToString();
                                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal_mod", OracleDbType.Decimal)).Value = dtSucursales.Rows[i]["codigo_sucursal"].ToString();
                                    myCMD.Parameters.Add(new OracleParameter("pv_codigo_maquina_mod", OracleDbType.NVarchar2)).Value = sCodigoTerminal;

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

                        for (int k = 0; k < dtSocios.Rows.Count; k++)
                        {
                            if (dtSocios.Rows[k]["estado"].ToString() == "T")//--
                            {
                                if (dtSucursales.Rows[i]["codigo_sucursal"].ToString() == dtSocios.Rows[k]["sucursal_socio"].ToString())
                                {
                                    myCMD = new OracleCommand();
                                    myCMD.Connection = cn;
                                    myCMD.CommandText = "PK_COMPRAS_PRODUCTOS.P_GUARDA_ASIG_SUMI_SOCIO_CAB";
                                    myCMD.CommandType = CommandType.StoredProcedure;

                                    myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2)).Value = sAccion;
                                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = dtSocios.Rows[k]["codigo_socio"].ToString();
                                    myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 200)).Value = sObservacionesAsigSumiSocio;
                                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = dtSucursales.Rows[i]["codigo_sucursal"].ToString();//--Sucursal del socio
                                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                                    myCMD.Parameters.Add(new OracleParameter("pv_terminal", OracleDbType.NVarchar2, 200)).Value = sCodigoTerminal;
                                    myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2)).Value = "P";
                                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento", OracleDbType.NVarchar2)).Value = "-1";

                                    OracleParameter paramtersCodigoAsigSocio = myCMD.Parameters.Add("pn_sum_codigo_asignacion", OracleDbType.Decimal);
                                    paramtersCodigoAsigSocio.Direction = ParameterDirection.InputOutput;
                                    paramtersCodigoAsigSocio.Value = "-1";

                                    OracleParameter paramterErrorAsig = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                                    paramterErrorAsig.Direction = ParameterDirection.Output;

                                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                                    sOutPutCodigoAsignacionSocio = paramtersCodigoAsigSocio.Value.ToString().ToUpper().Equals("NULL") ? "" : paramtersCodigoAsigSocio.Value.ToString();

                                    sPVError = paramterErrorAsig.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorAsig.Value.ToString();

                                    if (r && sError.Trim().Length == 0 && sPVError.Length == 0)
                                    {
                                        if (dtPremiosSocio != null)
                                        {
                                            aux = 1;
                                            for (int l = 0; l < dtPremiosSocio.Rows.Count; l++)
                                            {
                                                if (dtSocios.Rows[k]["codigo_socio"].ToString() == dtPremiosSocio.Rows[l]["codigo_socio"].ToString())
                                                {
                                                    myCMD = new OracleCommand();
                                                    myCMD.Connection = cn;
                                                    myCMD.CommandText = "PK_COMPRAS_PRODUCTOS.P_GUARDA_ASIG_SUMI_SOCIO_DET";
                                                    myCMD.CommandType = CommandType.StoredProcedure;

                                                    myCMD.Parameters.Add(new OracleParameter("pn_sum_codigo_asignacion", OracleDbType.Decimal)).Value = sOutPutCodigoAsignacionSocio;
                                                    myCMD.Parameters.Add(new OracleParameter("pv_sum_codigo_recepcion", OracleDbType.NVarchar2)).Value = sOutPutCodigoRecepcion;
                                                    myCMD.Parameters.Add(new OracleParameter("pv_prod_codigo", OracleDbType.NVarchar2)).Value = dtPremiosSocio.Rows[l]["prod_codigo"].ToString();
                                                    myCMD.Parameters.Add(new OracleParameter("pn_cantidad", OracleDbType.Decimal)).Value = dtPremiosSocio.Rows[l]["cantidad"].ToString();
                                                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                                                    myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2)).Value = "P";
                                                    myCMD.Parameters.Add(new OracleParameter("pn_orden", OracleDbType.Decimal)).Value = aux;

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

                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans1;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_INCENTIVOS.P_ACTUALIZA_ESTADO_PREMIO";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                        paramterError.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                        if (!r || sPVError.Trim().Length != 0 || sError.Trim().Length != 0)
                        {
                            myTrans1.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                    else
                    {
                        myTrans1.Rollback();
                        cn.Close();
                        return r;
                    }
                }

                myTrans1.Commit();
                cn.Close();
                return r;
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                sPVError = sError + " " + sPVError + " " + "Exception : CAPA " + "Ha ocurrido un error al momento de procesar la información." + "<br>" +
                                "Mensaje de Error: " + ex.Message + "<br>" +
                                "Número Línea: " + linea;
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
        }

        //**05/10/2023
        //**Suministros/SumMantenimientoCodSumi.aspx
        public Boolean guardarIniCodigoSuministros(string accion, string sumIniCodigo, string sumIniDescripcion, string sumIniEstado,
                                                   string codigoEmpresa, string codigoAgencia, string codigoSucursal, string codigoUsuario,
                                                   string nombreMaquina, string sInputNumRegistro, out string sOutNumRegistro, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS_PRODUCTOS.P_GUARDA_INI_CODIGOS_SUMI", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2, 200)).Value = accion;
            myCMD.Parameters.Add(new OracleParameter("pv_sum_ini_codigo", OracleDbType.NVarchar2, 200)).Value = sumIniCodigo;
            myCMD.Parameters.Add(new OracleParameter("pv_sum_ini_descripcion", OracleDbType.NVarchar2, 200)).Value = sumIniDescripcion;
            myCMD.Parameters.Add(new OracleParameter("pv_sum_ini_estado", OracleDbType.NVarchar2, 200)).Value = sumIniEstado;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = codigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = codigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2, 200)).Value = nombreMaquina;

            OracleParameter paramterProdCodigo = myCMD.Parameters.Add("pn_numero_registro", OracleDbType.Decimal);
            paramterProdCodigo.Direction = ParameterDirection.InputOutput;
            paramterProdCodigo.Value = sInputNumRegistro;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sOutNumRegistro = paramterProdCodigo.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterProdCodigo.Value.ToString();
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

        //**05/10/2023
        //******Suministros/SumMantenimientoCodSumi.aspx
        public DataSet listaIniCodigoSumi(string tipoBusqueda, string paramVarchar, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS_PRODUCTOS.P_LISTA_INI_CODIGOS_SUMI", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2, 200)).Value = tipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pv_param_varchar", OracleDbType.NVarchar2, 200)).Value = paramVarchar;

            myCMD.Parameters.Add("C_LISTA_INI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //**05/10/2023
        //**Suministros/SumTramiteComprasSuministros.aspx
        public Boolean eliminaSolicitudBandeja(string codigoSolicitud, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_COMPRAS_PRODUCTOS.P_ANULA_SOLICITUD_BANDEJA_COMP", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_sum_codigo_solicitud", OracleDbType.Decimal)).Value = codigoSolicitud;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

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

        //14/08/2023
        //******~/Default2.aspx
        public DataSet verificaActBienesControlUsu(string codigoUsuario, out string mensaje, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ACTIVOSFIJOS.P_VERIFICA_ACTI_BIENES_CTRL_USU", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;

            OracleParameter paramterMensaje = myCMD.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 5000);
            paramterMensaje.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            mensaje = paramterMensaje.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterMensaje.Value.ToString();
            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }
    }
}
