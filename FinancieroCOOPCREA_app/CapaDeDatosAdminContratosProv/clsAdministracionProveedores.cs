using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDeDatos;
using CapaDatosObjetos;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
using System.Data;

namespace CapaDeDatosAdminContratosProv
{
    public class clsAdministracionProveedores : clsConectar
    {
        public clsAdministracionProveedores(objGeneral obj)
            : base(obj)
        { }

        //***11/10/2018
        public Boolean GuardarMantTipoContrato(string sAccion, string sCodigoUsuario, string sCodigoTipoContrato, string sDescripcion,string sAbreviado,
                                               out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_CONTRATOS.P_MANT_TIPOS_CONTRATOS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2, 200)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoTipoContrato", OracleDbType.Decimal)).Value = sCodigoTipoContrato;
            myCMD.Parameters.Add(new OracleParameter("Pv_Descripcion", OracleDbType.NVarchar2, 200)).Value = sDescripcion;
            myCMD.Parameters.Add(new OracleParameter("Pv_Abreviado", OracleDbType.NVarchar2, 200)).Value = sAbreviado;
            //
            OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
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

        //***11/10/2018
        public DataSet ListaTiposContratos(string sTipoConsulta, string sCodigoTipoContrato, out string sPVError, out string sError)
        {
            Decimal sDecimal;

            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_CONTRATOS.P_CONSULTA_TIPOS_CONTRATOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_consulta", OracleDbType.NVarchar2, 200)).Value = sTipoConsulta;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoTipoContrato", OracleDbType.Decimal)).Value = Decimal.TryParse(sCodigoTipoContrato, out sDecimal) ? sDecimal : -1;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //***11/10/2018
        public Boolean GuardarMantTipoGarantias(string sAccion, string sCodigoUsuario, string sCodigoTipoGarantias, string sDescripcion,
                                               out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_CONTRATOS.P_MANT_TIPOS_GARANTIAS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2, 200)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoTipoGarantia", OracleDbType.Decimal)).Value = sCodigoTipoGarantias;
            myCMD.Parameters.Add(new OracleParameter("Pv_Descripcion", OracleDbType.NVarchar2, 200)).Value = sDescripcion;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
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

        //***11/10/2018
        public DataSet ListaTiposGarantias(string sTipoConsulta, string sCodigoTipoGarantia, out string sPVError, out string sError)
        {
            Decimal sDecimal;

            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_CONTRATOS.P_CONSULTA_TIPOS_GARANTIAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_consulta", OracleDbType.NVarchar2, 200)).Value = sTipoConsulta;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoTipoGarantia", OracleDbType.Decimal)).Value = Decimal.TryParse(sCodigoTipoGarantia, out sDecimal) ? sDecimal : -1;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //--15/10/2018
        //--AdministracionContratosProv/MantenimientoIngresoContrato.aspx
        public Boolean GuaradrIngresoContrato(string sAccion, string sCodigoEmpresa, string sCodigoContratoSecuencia, string sProveedorCodigo,
                                         string sCodigoTpoContrato, string sDescripcionContrato, string sCodigoSucursalEjecuta, string sCodigoDepartamento,
                                         string sFechaContrato, string sPeriodicidadPago, string sFechaTerminaContrato, string sFormaPago,
                                         string sValorAnticipo, string sValorTotal, string sObservaciones, string sCodigoUsuario, string sTiempoDuracion, 
                                         string sNombreRepresentanteLegal,string sIdRerpesentante,string sIncluyeIVA,string sAntcedente, string sObjeto,
                                         string sFechaIniPago,string sTiempoDuracionPeriodo,string sNumeroCuotas,string sCodigoUsuarioAdministrador, DataTable dtDetalle,
                                         DataTable dtDetalleFP, out string sOutCodigoContratoSec, out string sOutAbreviado, out string sMensaje, out string sPVError, out string sError)
        {
            Decimal sDecimal;
            int aux1 = 1;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;

            myCMD.CommandText = "PK_ADMINISTRACION_CONTRATOS.P_MANT_INGRESO_CONTRATO";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            OracleParameter paramterCodigoContratoSec = myCMD.Parameters.Add("Pn_CodigoContratoSecuencia", OracleDbType.Decimal);
            paramterCodigoContratoSec.Direction = ParameterDirection.InputOutput;
            paramterCodigoContratoSec.Value = new OracleDecimal(Decimal.TryParse(sCodigoContratoSecuencia, out sDecimal) ? sDecimal : 0);

            myCMD.Parameters.Add(new OracleParameter("Pv_ProvCodigo", OracleDbType.NVarchar2)).Value = sProveedorCodigo;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoTipoContrato", OracleDbType.Decimal)).Value = sCodigoTpoContrato;
            myCMD.Parameters.Add(new OracleParameter("Pv_DescripcionContrato", OracleDbType.NVarchar2)).Value = sDescripcionContrato;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSucursalEjecuta", OracleDbType.Decimal)).Value = sCodigoSucursalEjecuta;
            myCMD.Parameters.Add(new OracleParameter("Pv_DepCodigo", OracleDbType.NVarchar2)).Value = sCodigoDepartamento;
            myCMD.Parameters.Add(new OracleParameter("Pd_FechaContrato", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaContrato).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pv_PeriodicidadPago", OracleDbType.NVarchar2)).Value = sPeriodicidadPago;
            myCMD.Parameters.Add(new OracleParameter("Pd_FechaTerminaContrato", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaTerminaContrato).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pv_FormaPago", OracleDbType.NVarchar2)).Value = sFormaPago;
            myCMD.Parameters.Add(new OracleParameter("Pn_ValorAnticipo", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorAnticipo, out sDecimal) ? sDecimal : 0;
            myCMD.Parameters.Add(new OracleParameter("Pn_ValorTotal", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorTotal, out sDecimal) ? sDecimal : 0;
            myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigoUsuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_tiempo_duracion", OracleDbType.Decimal)).Value = sTiempoDuracion;

            myCMD.Parameters.Add(new OracleParameter("pv_NombresRepresentante", OracleDbType.NVarchar2)).Value = sNombreRepresentanteLegal;
            myCMD.Parameters.Add(new OracleParameter("pv_IdRepresentante", OracleDbType.NVarchar2)).Value = sIdRerpesentante;
            myCMD.Parameters.Add(new OracleParameter("pv_IncluyeIva", OracleDbType.NVarchar2)).Value = sIncluyeIVA;

            myCMD.Parameters.Add(new OracleParameter("Pv_antecedentes", OracleDbType.NVarchar2)).Value = sAntcedente;
            myCMD.Parameters.Add(new OracleParameter("Pv_Objeto", OracleDbType.NVarchar2)).Value = sObjeto;
            myCMD.Parameters.Add(new OracleParameter("Pd_fecIniPago", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIniPago).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add(new OracleParameter("Pv_tiempo_duracion_Per", OracleDbType.NVarchar2)).Value = sTiempoDuracionPeriodo;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_cuotas", OracleDbType.Decimal)).Value = sNumeroCuotas;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodUsuAdmCont", OracleDbType.Decimal)).Value = sCodigoUsuarioAdministrador;


            OracleParameter paramterAbreviado = myCMD.Parameters.Add("Pv_AbreviadoContrato", OracleDbType.NVarchar2, 5000);
            paramterAbreviado.Direction = ParameterDirection.Output;

            OracleParameter paramterMensaje = myCMD.Parameters.Add("Pv_Mensaje", OracleDbType.NVarchar2, 5000);
            paramterMensaje.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sOutCodigoContratoSec = paramterCodigoContratoSec.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCodigoContratoSec.Value.ToString();
            sOutAbreviado = paramterAbreviado.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterAbreviado.Value.ToString();
            sMensaje = paramterMensaje.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterMensaje.Value.ToString();
            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            if (r && sPVError.Trim().Length == 0)
            {
                if (dtDetalle != null)
                    for (int i = 0; i < dtDetalle.Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_ADMINISTRACION_CONTRATOS.P_INGRESO_GARANTIAS_CONTRATO";
                        myCMD.CommandType = CommandType.StoredProcedure;
                        myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("Pn_CodigoContratoSecuencia", OracleDbType.Decimal)).Value = sOutCodigoContratoSec;
                        myCMD.Parameters.Add(new OracleParameter("Pn_CodigoTipoGarantia", OracleDbType.Decimal)).Value = dtDetalle.Rows[i]["CODIGO_TIPO_GARANTIA"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pd_FechaInicioGarantia", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(dtDetalle.Rows[i]["FECHA_INICIO_GARANTIA"].ToString()).ToString("dd/MM/yyyy")));
                        myCMD.Parameters.Add(new OracleParameter("Pd_FechaFinalGarantia", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(dtDetalle.Rows[i]["FECHA_FINAL_GARANTIA"].ToString()).ToString("dd/MM/yyyy")));
                        myCMD.Parameters.Add(new OracleParameter("Pn_ValorGarantia", OracleDbType.Decimal)).Value = Decimal.TryParse(dtDetalle.Rows[i]["VALOR_GARANTIA"].ToString(), out sDecimal) ? sDecimal : 0;
                        myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2)).Value = dtDetalle.Rows[i]["OBSERVACIONES"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_codigoUsuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

                        paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
                        paramterError.Direction = ParameterDirection.Output;
                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                        if (!r || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }


                if (dtDetalleFP != null)
                    for (int i = 0; i < dtDetalleFP.Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_ADMINISTRACION_CONTRATOS.P_INGRESO_FORMAPAGO_CONTRATO";
                        myCMD.CommandType = CommandType.StoredProcedure;
                        myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("Pn_CodigoContratoSecuencia", OracleDbType.Decimal)).Value = sOutCodigoContratoSec;
                        myCMD.Parameters.Add(new OracleParameter("Pn_OrdenCuota", OracleDbType.Decimal)).Value = aux1;
                        myCMD.Parameters.Add(new OracleParameter("Pd_FechaPago", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(dtDetalleFP.Rows[i]["FECHA_PAGO"].ToString()).ToString("dd/MM/yyyy")));
                        myCMD.Parameters.Add(new OracleParameter("Pn_ValorPago", OracleDbType.Decimal)).Value = Decimal.TryParse(dtDetalleFP.Rows[i]["VALOR_PAGO"].ToString(), out sDecimal) ? sDecimal : 0;
                        myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2)).Value = dtDetalleFP.Rows[i]["OBSERVACIONES"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_codigoUsuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                        myCMD.Parameters.Add(new OracleParameter("Pv_TipoDocumentoPago", OracleDbType.NVarchar2)).Value = dtDetalleFP.Rows[i]["TIPO_DOCUMENTO_PAGO"].ToString();

                        paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
                        paramterError.Direction = ParameterDirection.Output;
                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                        if (!r || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                        aux1++;
                    }

                myTrans.Commit();
            }
            else
            {
                myTrans.Rollback();
            }
            cn.Close();
            return r;
        }


        //***12/10/2018
        public DataSet ListaContratoGarantias(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_CONTRATOS.P_CONSULTA_CONTRATO_GARANTIAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_CONSULTA_CONTRATO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CONSULTA_GARANTIAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //***12/10/2018
        public DataSet ListaDepartamentos(string sCodEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_CONTRATOS.P_DEPARTAMENTOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;

            myCMD.Parameters.Add("C_DEPARTAMENTOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }


        //***15/10/2018
        public DataSet BusquedaContratos(string sTipoBusqueda, string sCodigoUsuario, string sCodigo, string sFechaInicial, string sFechaFinal,
                                         out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_CONTRATOS.P_BUSQUEDA_CONTRATOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo", OracleDbType.NVarchar2)).Value = sCodigo;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_incial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }


        //***15/10/2018
        public DataSet BusquedaCabDetContratos(string sOpcion, string sCodigoContratoSecuencia, string sCodigoEmpresa, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_CONTRATOS.P_CONS_INGRESO_CONTRATOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pv_opcion", OracleDbType.NVarchar2)).Value = sOpcion;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoContratoSecuencia", OracleDbType.Decimal)).Value = sCodigoContratoSecuencia;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            myCMD.Parameters.Add("C_CURSOR_CONTRATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CURSOR_FORMAPAGO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CURSOR_GARANTIAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //***20/11/2018
        //****AdministracionContratosProv.aspx/BandejaContratos.aspx
        public DataSet BandejaContratos(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_CONTRATOS.P_BANDEJA_CONTRATOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_BANDEJA_PENDIENTES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BANDEJA_CANCELADOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BANDEJA_ELIMINADOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //***21/11/2018
        //****AdministracionContratosProv.aspx/BandejaContratos.aspx
        public DataSet BandejaContratosPagos(string sCodigoEmpresa, string sCodigoContratoSecuencia, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_CONTRATOS.P_BANDEJA_TABPAG_CONTRATO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoContratoSecuencia", OracleDbType.Decimal)).Value = sCodigoContratoSecuencia;

            myCMD.Parameters.Add("C_CURSOR_TABPAG_PENDIENTE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CURSOR_TABPAG_CANCELADO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //***21/11/2018
        //****AdministracionContratosProv.aspx/BandejaContratos.aspx
        public Boolean GuardarPagoContrato(string sAccion, string sCodigoUsuario, string sCodigoEmpresa, string sCodigoProveedor,
                                           DataTable dt,out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            Boolean r = false;
            sError = "";
            sPVError = "";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_ADMINISTRACION_CONTRATOS.P_GENERA_OP_CUOTA_CONTRATO";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pv_Accion", OracleDbType.NVarchar2, 20)).Value = sAccion;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoUsuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoContratoSecuencia", OracleDbType.Decimal)).Value = dt.Rows[i]["Pn_CodigoContratoSecuencia"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_ProvCodigo", OracleDbType.NVarchar2, 20)).Value = sCodigoProveedor;
                myCMD.Parameters.Add(new OracleParameter("Pn_OrdenCuota", OracleDbType.Decimal)).Value = dt.Rows[i]["Pn_OrdenCuota"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_ValorCuota", OracleDbType.Decimal)).Value = dt.Rows[i]["Pn_ValorCuota"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2)).Value = dt.Rows[i]["Pv_Observaciones"].ToString();

                OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

                if (!r || sPVError.Trim().Length != 0 || sError.Trim().Length != 0)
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

        //***21/11/2018
        //****AdministracionContratosProv.aspx/BandejaContratosCancelacion.aspx
        public DataSet BandejaContratosCancela(string sCodigoEmpresa, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_CONTRATOS.P_BANDEJA_OP_CONTRATO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            myCMD.Parameters.Add("C_CURSOR_OP_PENDIENTE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }


        //***21/11/2018
        //****AdministracionContratosProv.aspx/BandejaContratosCancelacion.aspx
        public Boolean ActualizaPagoContrato(string sCodigoEmpresa, string sCodigoUsuario, DataTable dt, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            Boolean r = false;
            sError = "";
            sPVError = "";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_ADMINISTRACION_CONTRATOS.P_ACTUALIZA_OP_CONTRATO";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pv_estado_OP", OracleDbType.NVarchar2)).Value = dt.Rows[i]["Pv_estado_OP"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoContratoSecuencia", OracleDbType.Decimal)).Value = dt.Rows[i]["Pn_CodigoContratoSecuencia"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_ProvCodigo", OracleDbType.NVarchar2)).Value = dt.Rows[i]["Pv_ProvCodigo"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_OrdenCuota", OracleDbType.Decimal)).Value = dt.Rows[i]["Pn_OrdenCuota"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_codigoUsuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("Pv_ObservacionesFinaliza", OracleDbType.NVarchar2)).Value = dt.Rows[i]["Pv_ObservacionesFinaliza"].ToString();

                OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

                if (!r || sPVError.Trim().Length != 0 || sError.Trim().Length != 0)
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


        //***22/11/2018
        //****AdministracionContratosProv.aspx/BandejaContratosCancelacion.aspx
        public Boolean BajaDeContrato(string sCodigoEmpresa, string sCodigoUsuario, DataTable dt, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            Boolean r = false;
            sError = "";
            sPVError = "";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_ADMINISTRACION_CONTRATOS.P_DAR_BAJA_CONTRATO";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoUsuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoContratoSecuencia", OracleDbType.Decimal)).Value = dt.Rows[i]["Pn_CodigoContratoSecuencia"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_ProvCodigo", OracleDbType.NVarchar2)).Value = dt.Rows[i]["Pv_ProvCodigo"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_EstadoContrato", OracleDbType.NVarchar2)).Value = dt.Rows[i]["Pv_EstadoContrato"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2)).Value = dt.Rows[i]["Pv_Observaciones"].ToString();

                OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

                if (!r || sPVError.Trim().Length != 0 || sError.Trim().Length != 0)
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

        //***27/11/2018
        //****AdministracionContratosProv.aspx/MantenimientoIngresoContratos.aspx
        public DataSet GenerarTabla(string sCodigoEmpresa, string sCodigoUsuario, string sCodigoPeriodicidad,
                                    string sNumeroCuotas,string sValorTotal,string sFechaIniPago, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_CONTRATOS.P_GENERA_TABLA_AMORTIZA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pv_Codigo_Periodicidad", OracleDbType.NVarchar2)).Value = sCodigoPeriodicidad;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Cuotas", OracleDbType.Decimal)).Value = sNumeroCuotas;
            myCMD.Parameters.Add(new OracleParameter("Pn_ValorTotal", OracleDbType.Decimal)).Value = sValorTotal;
            myCMD.Parameters.Add(new OracleParameter("Pd_fecIniPag", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIniPago).ToString("dd/MM/yyyy"))); ;

            myCMD.Parameters.Add("C_TABLA_PAGOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //***27/11/2018
        //****AdministracionContratosProv.aspx/MantenimientoIngresoContratos.aspx
        public DataSet DatosRepresentateLegal(string sCodigoEmpresa, string sCodigoProveedor, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_CONTRATOS.P_DATOS_PROVEEDOR_REPLEG", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoProveedor", OracleDbType.Decimal)).Value = sCodigoProveedor;
            

            myCMD.Parameters.Add("C_DATOSPROVREPLEG", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //***26/06/2019
        //****AdministracionContratosProv.aspx/MantenimientoIngresoContratos.aspx
        public DataSet ListaAdministradorContrato(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_CONTRATOS.P_LISTA_USUARIOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //***26/06/2019
        //****AdministracionContratosProv.aspx/BandejaJuridico.aspx
        public DataSet ListaContratosIngresado(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_CONTRATOS.P_BANDEJA_CONTRATOS_JUR", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_BANDEJA_PENDIENTES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_BANDEJA_APROBADOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //***26/06/2019
        //****AdministracionContratosProv.aspx/BandejaJuridico.aspx
        public Boolean ActualizaContratoJur(string sCodigoEmpresa, string sCodigoUsuario, DataTable dt, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            Boolean r = false;
            sError = "";
            sPVError = "";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_ADMINISTRACION_CONTRATOS.P_ACTUALIZA_CONTRATO_JUR";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoUsuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoContratoSecuencia", OracleDbType.Decimal)).Value = dt.Rows[i]["Pn_CodigoContratoSecuencia"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Estado_Transito", OracleDbType.NVarchar2)).Value = dt.Rows[i]["Pv_Estado_Transito"].ToString();
                
                OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

                if (!r || sPVError.Trim().Length != 0 || sError.Trim().Length != 0)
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


        //***26/06/2019
        //****AdministracionContratosProv.aspx/BandejaLider.aspx
        public DataSet ListaContratosLider(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMINISTRACION_CONTRATOS.P_BANDEJA_CONTRATOS_LIDER", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_BANDEJA_PENDIENTES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }


        //***26/06/2019
        //****AdministracionContratosProv.aspx/BandejaLider.aspx
        public Boolean ActualizaContratoLider(string sCodigoEmpresa,string sCodigoUsuario, DataTable dt, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            Boolean r = false;
            sError = "";
            sPVError = "";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_ADMINISTRACION_CONTRATOS.P_ACTUALIZA_CONTRATO_LIDER";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoUsuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoContratoSecuencia", OracleDbType.Decimal)).Value = dt.Rows[i]["Pn_CodigoContratoSecuencia"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Estado_Transito", OracleDbType.NVarchar2)).Value = dt.Rows[i]["Pv_Estado_Transito"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2)).Value = dt.Rows[i]["Pv_Observaciones"].ToString();

                OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

                if (!r || sPVError.Trim().Length != 0 || sError.Trim().Length != 0)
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
    }
}
