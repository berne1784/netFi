using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CapaDatosObjetos;
using CapaDeDatos;
using Oracle.DataAccess.Types;
using Oracle.DataAccess.Client;
using System.Data;

//16/12/2015
namespace CapaSPI
{
    public class clsSPI : clsConectar
    {
        public clsSPI(objGeneral obj)
            : base(obj)
        { }

        public DataSet CargarDatosSql(string sQsl, out string sError)
        {
            OracleCommand myCMD = new OracleCommand(sQsl, cn);
            myCMD.CommandType = CommandType.Text;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //16/12/2015
        //SPI/SolicitudTrnaferenciaSPI1.aspx
        public DataSet ListarOrigenOrdenanteSPI1(out string sError, out string sPvError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSFERENCIAS_BCO_CENTRAL.P_ORIGEN_ORDENANTE_SPI", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_ORIGEN_ORDENANTE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }


        //16/12/2015
        //SPI/SolicitudTrnaferenciaSPI1.aspx
        public DataSet ListarConceptosOrdenanteSPI1(out string sError, out string sPvError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSFERENCIAS_BCO_CENTRAL.P_CONCEPTOS_ORDENANTE_SPI", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_CONCEPTOS_ORDENANTE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }


        //16/12/2015
        //SPI/SolicitudTrnaferenciaSPI1.aspx
        public DataSet ListarTiposInstitucionesSPI1(out string sError, out string sPvError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSFERENCIAS_BCO_CENTRAL.P_TIPOS_INSTITUCIONES_FIN", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_TIPINSTFINAN", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //16/12/2015
        //SPI/SolicitudTrnaferenciaSPI1.aspx
        public DataSet ListarInstitucionesSPI1(string sCodInstFinan, out string sError, out string sPvError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSFERENCIAS_BCO_CENTRAL.P_INSTITUCIONES_FINANCIERAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoInstFinan", OracleDbType.Decimal)).Value = sCodInstFinan;

            myCMD.Parameters.Add("C_INSTFINAN", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //16/12/2015
        //SPI/SolicitudTrnaferenciaSPI1.aspx
        public DataSet ListarTipCuentasFianSPI1(out string sError, out string sPvError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSFERENCIAS_BCO_CENTRAL.P_TIPOS_CUENTAS_FINANCIERAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_TIPOSCUENTASFINAN", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //18/12/2015
        //*******************SPI1/SolicitudTransferenciaSPI1.aspx
        public Boolean GrabarSP1(string sCodEmpresa, string sCodSucursal, string sCodAgencia, string sCodMoneda, string sCodusuario, string sCueNumCuenta,
                                 string sCodProducto, string sCodTransaccion, string sCodConcepto, string sIdentificacion, string sNumComprobante, string sValEfectivo,
                                 string sObservaciones, string sCliCtaInsFin, string sCliNom, string sCodCtaInsban, string sCodTipCtaInsFin, string sIDDestino,
                                 string sCodOriOrdenPago, string CodConceptoOrdenPago, string sCodTipInstFinanciera, out string sPVError, out string sError, out string sNumeroTrx, out string sLicitudOUT)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_TRANSFERENCIAS_BCO_CENTRAL.P_GRABAR_SPI1_INGRESO", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSucursal", OracleDbType.Decimal)).Value = sCodSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoAgencia", OracleDbType.Decimal)).Value = sCodAgencia;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoUsuario", OracleDbType.Decimal)).Value = sCodusuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_CuenNumerocuenta", OracleDbType.Decimal)).Value = sCueNumCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoProducto", OracleDbType.Decimal)).Value = sCodProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoTransaccion", OracleDbType.Decimal)).Value = sCodTransaccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoConcepto", OracleDbType.Decimal)).Value = sCodConcepto;
            myCMD.Parameters.Add(new OracleParameter("Pv_Identificacion", OracleDbType.NVarchar2, 200)).Value = sIdentificacion;
            myCMD.Parameters.Add(new OracleParameter("Pv_NumeroComprobante", OracleDbType.NVarchar2, 200)).Value = sNumComprobante;
            myCMD.Parameters.Add(new OracleParameter("Pn_ValorEfectivo", OracleDbType.Decimal)).Value = sValEfectivo;
            myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2, 200)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("Pv_ClienteCtaInstFin", OracleDbType.NVarchar2, 200)).Value = sCliCtaInsFin;
            myCMD.Parameters.Add(new OracleParameter("Pv_ClienteNombres", OracleDbType.NVarchar2, 200)).Value = sCliNom;
            myCMD.Parameters.Add(new OracleParameter("Pv_CodigoCtaInstBan", OracleDbType.NVarchar2, 200)).Value = sCodCtaInsban;
            myCMD.Parameters.Add(new OracleParameter("Pv_CodTipCtaInstFin", OracleDbType.NVarchar2, 200)).Value = sCodTipCtaInsFin;
            myCMD.Parameters.Add(new OracleParameter("Pv_IdentificacionDestino", OracleDbType.NVarchar2, 200)).Value = sIDDestino;
            myCMD.Parameters.Add(new OracleParameter("Pv_CodOrigenOrdenPago", OracleDbType.NVarchar2, 200)).Value = sCodOriOrdenPago;
            myCMD.Parameters.Add(new OracleParameter("Pv_CodConceptoOrdenPago", OracleDbType.NVarchar2, 200)).Value = CodConceptoOrdenPago;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodTipInstFinanciera", OracleDbType.Decimal)).Value = sCodTipInstFinanciera;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            OracleParameter paramter3 = myCMD.Parameters.Add("Pn_NumeroTrx", OracleDbType.NVarchar2, 100);
            paramter3.Direction = ParameterDirection.Output;

            OracleParameter paramterLicitud = myCMD.Parameters.Add("Pv_licitud", OracleDbType.NVarchar2, 100);
            paramterLicitud.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sNumeroTrx = Convert.ToString(paramter3.Value);

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            sLicitudOUT = paramterLicitud.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterLicitud.Value.ToString();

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

        //03/02/2016
        //*******************SPI1/GenerarArchivoSPI1.aspx
        public DataSet ImprimirSPI1(string sCodEmpresa, string sNumSecRef, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSFERENCIAS_BCO_CENTRAL_CURSORES.P_GENERA_SPI1", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_NumSecReferencia", OracleDbType.Decimal)).Value = sNumSecRef;

            myCMD.Parameters.Add("C_CABECERA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_DETALLE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        public Boolean ActualizarSPI1(string sCodEmpresa, string sNumRef, out string sPvError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_TRANSFERENCIAS_BCO_CENTRAL.P_ACTUALIZA_SPI1", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_NumSecReferencia", OracleDbType.Decimal)).Value = sNumRef;

            OracleParameter paramter0 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter0.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPvError = paramter0.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter0.Value.ToString();

            if(r && sError.Trim().Length == 0 && sPvError.Trim().Length == 0)
            {
                //myTrans1.Commit();
                myTrans1.Rollback();
                cn.Close();
                return r;
            }

            myTrans1.Rollback();
            cn.Close();
            return r;
        }

        //03/03/2016
        //*******************SPI1/SolicitudTransferencia.aspx
        public DataSet Cargar_Lista_Transferencia(string sCodigoEmpresa, string sCodUsuario, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSFERENCIAS_BCO_CENTRAL.P_BUSCA_TRANSACCION_SPI", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoUsuario", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add("C_TRANSAC_USUARIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        //03/03/2016
        //*******************SPI1/SolicitudTransferencia.aspx
        public DataSet Cargar_Datos_Transferencia(string sCodigoEmpresa, string sCodMovi, string sMovNumCom, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSFERENCIAS_BCO_CENTRAL.P_CARGA_TRANSAC_BUSQ_SPI", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoMovimiento", OracleDbType.Decimal)).Value = sCodMovi;
            myCMD.Parameters.Add(new OracleParameter("Pv_moviNumeroComprob", OracleDbType.NVarchar2, 200)).Value = sMovNumCom;
            myCMD.Parameters.Add("C_TRANSAC_BUSQ_SPI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        //22/08/2016
        //*****************SPI/DebitarSPI
        public DataSet ListaSociosSPI(string sFecInicial, string sFecFinal,string sTipoBusqueda, string sSecuencia, string sFiltro, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSFERENCIAS_BCO_CENTRAL.P_SELECCIONA_SPI_PEND_DEBITO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pd_FecIni", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_FecFin", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pv_tipo_Busqueda", OracleDbType.NVarchar2)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Secuencia", OracleDbType.Decimal)).Value = sSecuencia;
            myCMD.Parameters.Add(new OracleParameter("pv_filtro", OracleDbType.NVarchar2)).Value = sFiltro;

            myCMD.Parameters.Add("C_SPI_PENDIENTES_DEB", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        //23/12/2020
        //*****************SPI/DebitarSPI
        public DataSet ListaSecuenciasSPI(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSFERENCIAS_BCO_CENTRAL.P_SECUENCIAS_PENDIENTES_DEBITO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_SEC_PENDIENTES_DEB", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            return DevolverDataSet(myCMD, out sError);
        }

        //22/08/2016
        //*****************SPI/DebitarSPI
        public Boolean GrabarDebitoSP1(string sCodEpresa, string sCodMoneda, string sCodSocio, string sCuenNumCuenta, string sCodProducto,
                                       string sCodTransa, string sCodConcepto, string sValTransa, string sCostoTransa, string sMoviNumCompro,
                                       string sPvObservaciones, string sCodSucursalT, string sCodAgencia, string sCodSucursalS, string sCodUsuario,
                                       string sManquina, string sCodBanco, string sCodMovi, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_TRANSFERENCIAS_BCO_CENTRAL.P_DEBITA_CONFIRMACION_SPI", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_socio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_cuen_numero_cuenta", OracleDbType.Decimal)).Value = sCuenNumCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_transaccion", OracleDbType.Decimal)).Value = sCodTransa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodConcepto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Valor_Transaccion", OracleDbType.Decimal)).Value = sValTransa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Costo_Transaccion", OracleDbType.Decimal)).Value = sCostoTransa;
            myCMD.Parameters.Add(new OracleParameter("Pv_moviNumeroComprob", OracleDbType.NVarchar2, 200)).Value = sMoviNumCompro;
            myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2, 200)).Value = sPvObservaciones;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_SucursalT", OracleDbType.Decimal)).Value = sCodSucursalT;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodAgencia;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_SucursalS", OracleDbType.Decimal)).Value = sCodSucursalS;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Usuario", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pv_Maquina", OracleDbType.NVarchar2, 200)).Value = sManquina;
            myCMD.Parameters.Add(new OracleParameter("Pv_codigoBanco", OracleDbType.NVarchar2, 200)).Value = sCodBanco;
            myCMD.Parameters.Add(new OracleParameter("Pv_codigo_Movimiento", OracleDbType.NVarchar2, 200)).Value = sCodMovi;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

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
                return r;
            }
            
        }

        //22/08/2016
        //*****************SPI/DebitarSPI
        public Boolean GrabarEliminaOrdenante(string sCuenNumCuenta, string sCodigoSocio, string sCodProducto, string sValTransa, string sCostoTransa, string sCodMovimiento,
                                              out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_TRANSFERENCIAS_BCO_CENTRAL.P_ELIMINA_ORDENANTE_SPI", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_cuen_numero_cuenta", OracleDbType.Decimal)).Value = sCuenNumCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Valor_Transaccion", OracleDbType.Decimal)).Value = sValTransa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Costo_Transaccion", OracleDbType.Decimal)).Value = sCostoTransa;
            myCMD.Parameters.Add(new OracleParameter("Pv_codigo_Movimiento", OracleDbType.Decimal)).Value = sCodMovimiento;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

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
                return r;
            }
        }

        //10/10/2016
        //*****************SPI/SPI2
        public Boolean GuardarCabDetSPI2(DataSet ds, string sCodUsuario, out string sSecuencia, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_TRANSFERENCIAS_BCO_CENTRAL.P_INSERTA_CABECERA_SPI_2", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_FECHA_COMPENSA", OracleDbType.NVarchar2, 200)).Value = ds.Tables["CABECERA"].Rows[0]["Column1"].ToString();
            myCMD.Parameters.Add(new OracleParameter("PN_NUM_OPI_ACREDITAR", OracleDbType.Decimal)).Value = ds.Tables["CABECERA"].Rows[0]["Column2"].ToString();
            myCMD.Parameters.Add(new OracleParameter("PN_VALOR_TOTAL_OPI", OracleDbType.Decimal)).Value = ds.Tables["CABECERA"].Rows[0]["Column3"].ToString();
            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CORTE", OracleDbType.Decimal)).Value = ds.Tables["CABECERA"].Rows[0]["Column4"].ToString();
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodUsuario;

            OracleParameter paramter0 = myCMD.Parameters.Add("Pv_secuencia", OracleDbType.Decimal);
            paramter0.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sSecuencia = paramter0.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter0.Value.ToString();

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (r && sError.Trim().Length == 0 && sPVError.Length == 0)
            {
                for (int i = 0; i < ds.Tables["DETALLE"].Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_TRANSFERENCIAS_BCO_CENTRAL.P_INSERTA_DETALLE_SPI_2";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("PV_FECHA_REGISTRO", OracleDbType.NVarchar2, 200)).Value = ds.Tables["DETALLE"].Rows[i]["Column1"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_COMPROBANTE", OracleDbType.Decimal)).Value = ds.Tables["DETALLE"].Rows[i]["Column2"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_IDENTIFICA", OracleDbType.Decimal)).Value = ds.Tables["DETALLE"].Rows[i]["Column3"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_MONEDA", OracleDbType.Decimal)).Value = ds.Tables["DETALLE"].Rows[i]["Column4"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("PN_VALOR_TRANSFERIDO", OracleDbType.Decimal)).Value = ds.Tables["DETALLE"].Rows[i]["Column5"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_CONCEPTO", OracleDbType.Decimal)).Value = ds.Tables["DETALLE"].Rows[i]["Column6"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("PN_CUENTA_CORRIENTE_RECEPTORA", OracleDbType.Decimal)).Value = ds.Tables["DETALLE"].Rows[i]["Column7"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CUENTA", OracleDbType.Decimal)).Value = ds.Tables["DETALLE"].Rows[i]["Column8"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("PN_TIPO_CUENTA", OracleDbType.Decimal)).Value = ds.Tables["DETALLE"].Rows[i]["Column9"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("PV_BENEFICIARIO_ORDENANTE", OracleDbType.NVarchar2, 200)).Value = ds.Tables["DETALLE"].Rows[i]["Column10"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("PV_LOCALIDAD", OracleDbType.NVarchar2, 200)).Value = ds.Tables["DETALLE"].Rows[i]["Column11"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_CUENTA_LOCAL", OracleDbType.Decimal)).Value = ds.Tables["DETALLE"].Rows[i]["Column12"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("PN_TIPO_CUENTA_LOCAL", OracleDbType.Decimal)).Value = ds.Tables["DETALLE"].Rows[i]["Column13"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("PV_BENEFICIARIO_OPI", OracleDbType.NVarchar2, 200)).Value = ds.Tables["DETALLE"].Rows[i]["Column14"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("PV_OBSERVACIONES_OPI", OracleDbType.NVarchar2, 200)).Value = ds.Tables["DETALLE"].Rows[i]["Column15"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("PV_CEDULA_BENEF_OPI", OracleDbType.NVarchar2, 200)).Value = ds.Tables["DETALLE"].Rows[i]["Column16"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_REFERENCIA", OracleDbType.Decimal)).Value = ds.Tables["DETALLE"].Rows[i]["Column17"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_SECUENCIAL", OracleDbType.Decimal)).Value = ds.Tables["DETALLE"].Rows[i]["Column18"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("PV_FECHA_COMPENSA", OracleDbType.NVarchar2, 200)).Value = ds.Tables["DETALLE"].Rows[i]["Column19"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("PN_CUENTA_CORRIENTE_ORDENANTE", OracleDbType.Decimal)).Value = ds.Tables["DETALLE"].Rows[i]["Column20"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodUsuario;
                    myCMD.Parameters.Add(new OracleParameter("PN_SECUENCIA", OracleDbType.Decimal)).Value = sSecuencia;

                    OracleParameter paramter3 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
                    paramter3.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                    if (!r || sPVError.Length != 0 || sError.Length != 0)
                    {
                        if (sPVError.Length != 0)
                        {
                            sPVError = "MENSAJE BD : GUARDAR DETALLE SPI2 : PK_TRANSFERENCIAS_BCO_CENTRAL.P_INSERTA_DETALLE_SPI : " + sPVError;
                        }
                        if (sError.Length != 0)
                        {
                            sError = "ERROR : GUARDAR DETALLE SPI2 : PK_TRANSFERENCIAS_BCO_CENTRAL.P_INSERTA_DETALLE_SPI : " + sError;
                        }
                        myTrans1.Rollback();
                        cn.Close();
                        return r;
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

        //01/11/2016
        //*****************SPI/PSI2
        public DataSet RecuperaDetalleSPI2(string sSecuencia, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSFERENCIAS_BCO_CENTRAL.P_RECUPERA_DETALLE_SPI_2", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pv_secuencia", OracleDbType.NVarchar2, 200)).Value = sSecuencia;

            myCMD.Parameters.Add("C_DETALLE_SPI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //01/11/2016
        //*****************SPI/SPI2
        public Boolean SaveCabDetSPI2(string sNumCabSecuencia, DataSet ds, string sCodAgencia, string sCodUsuario, string sCodMaquina,
                                      out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_TRANSFERENCIAS_BCO_CENTRAL.P_GRABA_CABCERA_SPI_2", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_cab_numero_secuencial", OracleDbType.Decimal)).Value = sNumCabSecuencia;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (r && sError.Trim().Length == 0 && sPVError.Length == 0)
            {
                for (int i = 0; i < ds.Tables["DETALLE"].Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_TRANSFERENCIAS_BCO_CENTRAL.P_GRABA_DETALLE_SPI_2";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodAgencia;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Usuario", OracleDbType.Decimal)).Value = sCodUsuario;
                    myCMD.Parameters.Add(new OracleParameter("Pn_cab_numero_secuencial", OracleDbType.Decimal)).Value = sNumCabSecuencia;
                    myCMD.Parameters.Add(new OracleParameter("Pn_numero_referencia", OracleDbType.Decimal)).Value = ds.Tables["DETALLE"].Rows[i]["Pn_numero_referencia"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pn_det_numero_secuencial", OracleDbType.Decimal)).Value = ds.Tables["DETALLE"].Rows[i]["Pn_det_numero_secuencial"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("Pv_maquina", OracleDbType.NVarchar2, 200)).Value = sCodMaquina;

                    OracleParameter paramter3 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
                    paramter3.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                    if (!r || sPVError.Length != 0 || sError.Length != 0)
                    {
                        if (sPVError.Length != 0)
                        {
                            sPVError = "MENSAJE BD : GUARDAR DETALLE SPI2 : PK_TRANSFERENCIAS_BCO_CENTRAL.P_GRABA_DETALLE_SPI_2 : " + sPVError;
                        }
                        if (sError.Length != 0)
                        {
                            sError = "ERROR : GUARDAR DETALLE SPI2 : PK_TRANSFERENCIAS_BCO_CENTRAL.P_GRABA_DETALLE_SPI_2 : " + sError;
                        }
                        myTrans1.Rollback();
                        cn.Close();
                        return r;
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
            //myTrans1.Rollback();
            cn.Close();
            return r;
        }

        //07/11/2016
        //*****************SPI/PSI2
        public DataSet RecuperaCabDet(string sSecuencia, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSFERENCIAS_BCO_CENTRAL.P_LISTA_CAB_DET_SPI2", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_SECUENCIA", OracleDbType.NVarchar2, 200)).Value = sSecuencia;

            myCMD.Parameters.Add("C_CABECERA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_DETALLE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //07/11/2016
        //*****************SPI/PSI2
        public DataSet VerificaAcreditacion(string sSecuencia, string sNumRef, string sNumSecuen, out string sPvError, out string sLVCod_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("P_VERIFICA_ACREDITACION_SPI", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_SECUENCIA", OracleDbType.Decimal)).Value = sSecuencia;
            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_REFERENCIA", OracleDbType.Decimal)).Value = sNumRef;
            myCMD.Parameters.Add(new OracleParameter("PN_NUMERO_SECUENCIAL", OracleDbType.Decimal)).Value = sNumSecuen;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_CODIGO_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("LV_CODIGO_ERROR", OracleDbType.NVarchar2, 200);
            paramter2.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            sLVCod_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        //13/11/2017
        //SPI/SolicitudTrnaferenciaSPI1.aspx
        public DataSet BuscaInstitucionesSPI1(string sCodInstFinan,string sNombreInstitucion, out string sError, out string sPvError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSFERENCIAS_BCO_CENTRAL.P_BUSCA_INST_FINANCIERAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoInstFinan", OracleDbType.Decimal)).Value = sCodInstFinan;
            myCMD.Parameters.Add(new OracleParameter("Pv_nombre_insitucion", OracleDbType.NVarchar2, 200)).Value = sNombreInstitucion;

            myCMD.Parameters.Add("C_INSTFINAN", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //***05/03/2018
        //****SPI/SPI2.aspx
        public DataSet GenreraArchivoPSI4(out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSFERENCIAS_BCO_CENTRAL.P_GENERA_ARCHIVO_SPI4", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_ARCH_SPI4", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        //**12/09/2018
        //******SPI/GenerarArchivoSPI1.aspx
        public DataSet CargarDetalleSPI1(string sCodEmpresa, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSFERENCIAS_BCO_CENTRAL_CURSORES.P_CARGA_TRANSF_PENDIENTES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;

            myCMD.Parameters.Add("C_DETALLE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        public DataSet ConsultaSPI1(string sCodEmpresa, string sFecIni, string sFecFin, out string sPvError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSFERENCIAS_BCO_CENTRAL.P_CONSULTA_SPI", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecIni).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecFin).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPvError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            return dt;
        }

        public Boolean grabarDatosSeleccionadosSPI1(string sCodEmpresa,string sCodigoUsuario, DataSet ds, out string sPVError, out string sError)
        {
            Boolean r = false;
            sPVError = "";
            sError = "";
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD;

            for (int i = 0; i < ds.Tables["DETALLE"].Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_TRANSFERENCIAS_BCO_CENTRAL.P_GRABA_TRANSF_PARA_SPI1";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoMovimiento", OracleDbType.Decimal)).Value = ds.Tables["DETALLE"].Rows[i]["CodMovimiento"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_NumSecReferencia", OracleDbType.Decimal)).Value = ds.Tables["DETALLE"].Rows[i]["NumSecReferencia"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                
                OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramter2.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

                if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                {
                    myTrans1.Rollback();
                    cn.Close();
                    return r;
                }                
            }

            myTrans1.Commit();
            //myTrans1.Rollback();            
            cn.Close();
            return r;
        }
    }
}
