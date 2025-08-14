using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatosObjetos;
using CapaDeDatos;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
using System.Data;

namespace CapaDeDatosCompras
{
    public class clsComprasBandeja : clsConectar
    {
        public clsComprasBandeja(objGeneral obj)
            : base(obj)
        { }


        //***18/06/2018
        //***Compras/BandejaCompras.aspx
        public Boolean GuardarFacturas(string sCodigoEmpresa, string sCodigoUsuario, string sNuemroIdentificacion, string sFechaFactura,
                                       string sValorTotal, string sDepartamento, string sObservaciones, string sNombreFisico, string sNumeroFactura,
                                       byte[] sPDFRide, string sNumeroAutorizacion, string sActCodigoTramiteCompra, string sID, string sCodigoTramiteCompra,
                                       string sCodConceptoRecfact, out string sPVError, out string sError)
        {
            sPVError = "";
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            Boolean r = true;
            sError = "";

            myCMD = new OracleCommand();
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_BANDEJA_FACTURAS.P_RECEPCION_FACTURAS";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoUsuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_numero_identifica", OracleDbType.NVarchar2, 20)).Value = sNuemroIdentificacion;
            myCMD.Parameters.Add(new OracleParameter("Pd_fechaFactura", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFactura).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pn_ValorTotal", OracleDbType.Decimal)).Value = sValorTotal;
            myCMD.Parameters.Add(new OracleParameter("Pv_DepCodigo", OracleDbType.NVarchar2, 100)).Value = sDepartamento;
            myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2, 1000)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("Pv_nombreFisico", OracleDbType.NVarchar2, 200)).Value = sNombreFisico;
            myCMD.Parameters.Add(new OracleParameter("Pv_numero_factura", OracleDbType.NVarchar2, 200)).Value = sNumeroFactura;
            myCMD.Parameters.Add(new OracleParameter("Pb_pdf_ride", OracleDbType.Blob, ParameterDirection.Input)).Value = sPDFRide;
            myCMD.Parameters.Add(new OracleParameter("pv_numero_autorizacion", OracleDbType.NVarchar2, 200)).Value = sNumeroAutorizacion;
            myCMD.Parameters.Add(new OracleParameter("pn_act_codigo_tramite_comp", OracleDbType.Decimal)).Value = sActCodigoTramiteCompra.Length == 0 ? "-1" : sActCodigoTramiteCompra;
            myCMD.Parameters.Add(new OracleParameter("pn_id", OracleDbType.Decimal)).Value = sID.Length == 0 ? "-1" : sID;
            myCMD.Parameters.Add(new OracleParameter("pn_sum_cod_tramite_comp", OracleDbType.Decimal)).Value = sCodigoTramiteCompra.Length == 0 ? "-1" : sCodigoTramiteCompra;
            myCMD.Parameters.Add(new OracleParameter("pn_cod_concepto_recfact", OracleDbType.Decimal)).Value = sCodConceptoRecfact;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            if (!r || sError.ToString().Trim().Length != 0 || sPVError.Trim().Length != 0)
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

        //**18/06/2018
        //****BandejaCompras.aspx
        public DataSet VerificarProveedor(string sNumeroIdentificacion, string sCodigoEmpresa, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BANDEJA_FACTURAS.P_VERIFICA_PROV", cn);
            myCMD.CommandType = CommandType.StoredProcedure;


            myCMD.Parameters.Add(new OracleParameter("pv_numero_identifica", OracleDbType.NVarchar2, 100)).Value = sNumeroIdentificacion;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //**18/06/2018
        //****BandejaCompras.aspx
        public DataSet ListaFacturasPendientes(string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BANDEJA_FACTURAS.P_LISTADOFACT_PEND", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            myCMD.Parameters.Add("C_LISTADOFACT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //**19/06/2018
        //****BandejaCompras.aspx
        public DataSet ListaDepartamentos(string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BANDEJA_FACTURAS.P_DEPARTAMENTOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            myCMD.Parameters.Add("C_DEPARTAMENTOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }


        //**19/06/2018
        //****BandejaCompras.aspx
        public Boolean IngresoActulizaFacturas(string sCodigoEmpresa, string sCodigoUsuario, DataTable dt,
                                               out string sPVError, out string sError)
        {
            sPVError = "";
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
                myCMD.CommandText = "PK_BANDEJA_FACTURAS.P_RECEPCION_MODIFICA";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigoUsuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("Pn_provCodigo", OracleDbType.Decimal)).Value = dt.Rows[i]["PROV_CODIGO"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pd_fechaFactura", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(dt.Rows[i]["FECHA_FACTURA"].ToString()).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("Pn_valorTotal", OracleDbType.Decimal)).Value = dt.Rows[i]["VALOR_TOTAL"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_DepCodigo", OracleDbType.NVarchar2, 100)).Value = dt.Rows[i]["DEP_CODIGO"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2, 1000)).Value = dt.Rows[i]["OBSERVACIONES"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_nombreFisico", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["NOMBRE_ARCHIVO"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_estado", OracleDbType.NVarchar2, 5)).Value = dt.Rows[i]["ESTADO"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_numero_factura", OracleDbType.NVarchar2, 100)).Value = dt.Rows[i]["NUMERO_FACTURA"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_usuario_autoriza", OracleDbType.NVarchar2, 10)).Value = dt.Rows[i]["USUARIO_AUTORIZA"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_numero_autoriza", OracleDbType.NVarchar2, 10)).Value = dt.Rows[i]["NUMERO_AUTORIZA"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_registrado", OracleDbType.NVarchar2, 5)).Value = dt.Rows[i]["REGISTRADO"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pb_pdf_ride", OracleDbType.Blob, ParameterDirection.Input)).Value = dt.Rows[i]["PDF_RIDE"];
                myCMD.Parameters.Add(new OracleParameter("pn_act_codigo_tramite_comp", OracleDbType.Decimal)).Value = dt.Rows[i]["ACT_CODIGO_TRAMITE_COMP"].ToString().Length == 0 ? "-1" : dt.Rows[i]["ACT_CODIGO_TRAMITE_COMP"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_id", OracleDbType.Decimal)).Value = dt.Rows[i]["ID"].ToString().Length == 0 ? "-1" : dt.Rows[i]["ID"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_sum_cod_tramite_comp", OracleDbType.Decimal)).Value = dt.Rows[i]["SUM_COD_TRAMITE_COMP"].ToString().Length == 0 ? "-1" : dt.Rows[i]["SUM_COD_TRAMITE_COMP"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_estado_criterio", OracleDbType.NVarchar2, 2)).Value = dt.Rows[i]["CRITERIO"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_cod_concepto_recfact", OracleDbType.Decimal)).Value = dt.Rows[i]["COD_CONCEPTO_RECFACT"].ToString();

                OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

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

        //Cambio de estado de notificacion de autorizacion de facturas.
        public Boolean ActualizarMensajesOperativos(string sCodigoUsuario, DataTable dtFacturas, out string sError)
        {
            sError = "";
            bool r = true;
            cn.Open();
            OracleTransaction myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);

            try
            {
                for (int i = 0; i < dtFacturas.Rows.Count; i++)
                {
                    string numeroFactura = dtFacturas.Rows[i]["NUMERO_FACTURA"].ToString();

                    OracleCommand myCMD = new OracleCommand();
                    myCMD.Connection = cn;
                    myCMD.Transaction = myTrans;
                    myCMD.CommandType = CommandType.Text;
                    myCMD.CommandText = @"UPDATE COOPCREA.SIFV_MENSAJES_OPERATIVOS
                                          SET ESTADO = 'R',
                                          FECHA_RECIBE_MENSAJE = SYSDATE
                                          WHERE CODIGO_USUARIO_DESTINO = :codigoUsuario
                                          AND MENSAJE LIKE '%' || :numeroFactura || '%'";

                    myCMD.Parameters.Add(new OracleParameter("codigoUsuario", OracleDbType.Decimal)).Value = Convert.ToDecimal(sCodigoUsuario);
                    myCMD.Parameters.Add(new OracleParameter("numeroFactura", OracleDbType.Varchar2)).Value = numeroFactura;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    if (!r || sError.Trim().Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return false;
                    }
                }

                myTrans.Commit();
                cn.Close();
                return true;
            }
            catch (Exception ex)
            {
                if (cn.State == ConnectionState.Open)
                {
                    myTrans.Rollback();
                    cn.Close();
                }

                sError = "Error al actualizar mensajes operativos: " + ex.Message;
                return false;
            }
        }


        //**19/06/2018
        //****BandejaCompras.aspx
        public DataSet ListaUsuariosDep(string sCodigoEmpresa, string sDepCodigo, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BANDEJA_FACTURAS.P_LISTA_USU_DEP", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pv_dep_codigo", OracleDbType.NVarchar2, 200)).Value = sDepCodigo;

            myCMD.Parameters.Add("C_LISTAUSUARIOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //**19/06/2018
        //****BandejaCompras.aspx
        public DataSet EstadosBandejaVisualiza(string sCodigoProceso, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BANDEJA_FACTURAS.P_ESTADOS_BANDEJA_VISUALIZA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_proceso", OracleDbType.Decimal)).Value = sCodigoProceso;

            myCMD.Parameters.Add("C_ESTADOS_V", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //**20/06/2018
        //****BandejaCompras.aspx
        public DataSet EstadosBandejaEnvia(string sCodigoProceso, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BANDEJA_FACTURAS.P_ESTADOS_BANDEJA_ENVIA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_proceso", OracleDbType.Decimal)).Value = sCodigoProceso;

            myCMD.Parameters.Add("C_ESTADOS_E", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //**21/06/2018
        //****BandejaCompras.aspx
        public DataSet ListaFacturasBandeja(string sCodigoUsuairo, string sEstadoConsulta, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BANDEJA_FACTURAS.P_CONSULTA_BANDEJA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuairo;
            myCMD.Parameters.Add(new OracleParameter("Pv_estado_consulta", OracleDbType.NVarchar2, 200)).Value = sEstadoConsulta;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //**22/06/2018
        //****BandejaCompras.aspx
        public DataSet ListaEstados(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BANDEJA_FACTURAS.P_ESTADOS_BAND_COMPRAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_ESTADOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //**22/06/2018
        //****BandejaCompras.aspx
        public DataSet BusquedaFacturas(string sCodigoEmpresa, string sTipoBusqueda, string sFiltro, string sFechaInicial, string sFechaFinal,
                                        out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BANDEJA_FACTURAS.P_LISTA_FACTURAS_BUSQUEDA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PV_TIPO_BUS", OracleDbType.NVarchar2, 10)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("PV_FILTRO", OracleDbType.NVarchar2, 100)).Value = sFiltro;
            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_INICIAL", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_FINAL", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy"))); ;

            myCMD.Parameters.Add("C_FACTURAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //**11/07/2018
        //****BandejaCompras.aspx
        public DataSet ListaPDFRIDE(string sCodigoEmpresa, string sNumeroFactura, string sCodigoProveedor, string tipoFactura, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BANDEJA_FACTURAS.P_CONSULTA_PDF_RIDE", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pv_numero_factura", OracleDbType.NVarchar2, 200)).Value = sNumeroFactura;
            myCMD.Parameters.Add(new OracleParameter("pn_prov_codigo", OracleDbType.Decimal)).Value = sCodigoProveedor;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_factura", OracleDbType.NVarchar2)).Value = tipoFactura;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //***13/07/2018
        //***Compras/PopupImagenesFacturas.aspx
        public Boolean GuardarArchivosFacturas(string sAccion, string sCodigoArchivo, string sProveedorCodigo, string sNumeroFactura, byte[] sArchivo,
                                               string sNombreArchivo, string sObservaciones, string sCodigoUsuario, string sCodigoEmpresa, string sCodigoSucursal,
                                               string sCodigoMaquina, string sEstadoFactura, string tipoFactura, out string sPVError, out string sError)
        {
            Decimal sDecimal;
            sPVError = "";
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            Boolean r = true;
            sError = "";

            myCMD = new OracleCommand();
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "IMAGENES.PK_FACTURAS.P_GRABAR_IMG_FACTURAS";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2, 20)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_archivo", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCodigoArchivo, out sDecimal) ? sDecimal : -1);
            myCMD.Parameters.Add(new OracleParameter("pv_prov_codigo", OracleDbType.NVarchar2, 10)).Value = sProveedorCodigo;
            myCMD.Parameters.Add(new OracleParameter("pv_numero_factura", OracleDbType.NVarchar2, 20)).Value = sNumeroFactura;
            myCMD.Parameters.Add(new OracleParameter("pb_archivo", OracleDbType.Blob, ParameterDirection.Input)).Value = sArchivo;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_archivo", OracleDbType.NVarchar2, 200)).Value = sNombreArchivo;
            myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 5000)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_maquina", OracleDbType.NVarchar2, 200)).Value = sCodigoMaquina;
            myCMD.Parameters.Add(new OracleParameter("pv_estado_factura", OracleDbType.NVarchar2, 1)).Value = sEstadoFactura;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_factura", OracleDbType.NVarchar2)).Value = tipoFactura;
            
            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            if (!r || sError.ToString().Trim().Length != 0 || sPVError.Trim().Length != 0)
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


        //**13/07/2018
        //***Compras/PopupImagenesFacturas.aspx
        public DataSet ListaArchivosFacturas(string sTipoBusqueda, string sCodigoArchivo, string sCodigoProveedor, string sNumeroFactura,
                                             string sCodigoEmpresa, string tipoFactura, out string sPVError, out string sError)
        {
            Decimal sDecimal;

            OracleCommand myCMD = new OracleCommand("IMAGENES.PK_FACTURAS.P_LISTA_IMAGENES_FACT", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2, 5)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_archivo", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCodigoArchivo, out sDecimal) ? sDecimal : -1);
            myCMD.Parameters.Add(new OracleParameter("pv_prov_codigo", OracleDbType.NVarchar2, 100)).Value = sCodigoProveedor;
            myCMD.Parameters.Add(new OracleParameter("pv_numero_factura", OracleDbType.NVarchar2, 20)).Value = sNumeroFactura;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.NVarchar2, 10)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_factura", OracleDbType.NVarchar2)).Value = tipoFactura;
            
            myCMD.Parameters.Add("c_lista_fact", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }


        //**31/07/2018
        //***Compras/BandejaFlujoFacturas.aspx
        public DataSet ListaDepartamentosBandeja(string sCodigoEmpresa, string sEstadoBandeja, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BANDEJA_FACTURAS.P_DEPARTAMENTOS_FILTRO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pv_estado_bandeja", OracleDbType.NVarchar2, 5)).Value = sEstadoBandeja;

            myCMD.Parameters.Add("C_DEPARTAMENTOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //**16/10/2018
        //***Compras/BandejaFlujoFacturas.aspx
        public DataSet ValidaAutorizacionUsuario(string sCodigoUsuario, string sMontoAutorizacion, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BANDEJA_FACTURAS.p_valida_autorizacion", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_monto_autoriza", OracleDbType.Decimal)).Value = sMontoAutorizacion;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //**19/09/2019
        //****Compras/BadejaCompras.aspx
        public DataSet MensajeBandejaCompras(out string sMensaje, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("P_MENSAJE_BANDEJA_PROV", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramterMensaje = myCMD.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 5000);
            paramterMensaje.Direction = ParameterDirection.Output;

            OracleParameter paramterErro = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterErro.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sMensaje = paramterMensaje.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterMensaje.Value.ToString();
            sPV_Error = paramterErro.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErro.Value.ToString();

            return dt;
        }

        //**06/10/2021
        //****Compras/BadejaCompras.aspx
        public DataSet _listaConceptosBandejaCompras(out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BANDEJA_FACTURAS.P_LISTA_CONCEPTOS_BANDEJA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            OracleParameter paramterErro = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramterErro.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterErro.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErro.Value.ToString();

            return dt;
        }
    }
}
