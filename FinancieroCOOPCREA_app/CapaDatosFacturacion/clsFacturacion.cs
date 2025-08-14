using System;
using CapaDatosObjetos;
using CapaDeDatos;
using System.Data;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;

namespace CapaDatosFacturacion
{
    public class clsFacturacion : clsConectar
    {
        public clsFacturacion(objGeneral obj)
            : base(obj)
        { }

        public clsFacturacion(string sUser, string sPass, string sHost)
            : base(sUser, sPass, sHost)
        { }

        public DataSet CargaDatosSQL(string sQl, out string sError)
        {
            OracleCommand myCMD = new OracleCommand(sQl, cn);
            myCMD.CommandType = CommandType.Text;
            return DevolverDatasetFunciones(myCMD, out sError);
        }

        public DataSet CargaTipoDocumentos(string sCodigoEmpresa, string sCodigoAgencia, string sCodigoSucursal, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_FACTURACION.p_obtiene_tipo_documentos", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("codigoempresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            comando.Parameters.Add(new OracleParameter("codigoagencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            comando.Parameters.Add(new OracleParameter("codigosucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            comando.Parameters.Add("C_OBTIENE_TIPO_DOC", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(comando, out sError);
        }

        public DataSet ObtineProductos(string sCodigoEmpresa, string sCodigoAgencia, string sCodigoSucursal, string sCodigoProd,
                                        string sDescProd, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_FACTURACION.p_obtiene_productos", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("codigoempresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            comando.Parameters.Add(new OracleParameter("codigoagencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            comando.Parameters.Add(new OracleParameter("codigosucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            comando.Parameters.Add(new OracleParameter("codigoprod", OracleDbType.NVarchar2, 20)).Value = sCodigoProd;
            comando.Parameters.Add(new OracleParameter("descprod", OracleDbType.NVarchar2, 200)).Value = sDescProd;
            comando.Parameters.Add("C_PRODUCTOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(comando, out sError);
        }

        public DataSet p_obtiene_clientes(string sCodigoEmpresa, string sFiltro, string sCodigoCliente, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_FACTURACION.p_obtiene_clientes", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            comando.Parameters.Add(new OracleParameter("Pv_filtro_cliente", OracleDbType.NVarchar2, 200)).Value = sFiltro;
            comando.Parameters.Add(new OracleParameter("Pv_codigo_cliente", OracleDbType.Decimal)).Value = sCodigoCliente;
            comando.Parameters.Add("C_CLIENTES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(comando, out sError);
        }

        public DataSet p_obtiene_nrodoc(string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_FACTURACION.p_obtiene_nrodocumento", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            comando.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            comando.Parameters.Add(new OracleParameter("Pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            comando.Parameters.Add("C_ESTAB_PUNTO_SECUENCIAL", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            comando.Parameters.Add("C_DATOS_EMPRESA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            comando.Parameters.Add("C_ESTAB_PUNTO_SECUENCIAL_NC", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            comando.Parameters.Add("C_ESTAB_PUNTO_SECUENCIAL_LQC", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(comando, out sError);
        }

        public DataSet p_obtiene_ambiente(string sCodigoEmpresa, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_FACTURACION.p_obtiene_ambiente", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            comando.Parameters.Add("C_AMBIENTE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(comando, out sError);
        }

        public DataSet p_busca_factura(string sRucEmpresa, string sNroDocumento, string sEstablecimiento,
                                       string sPuntoEmision, string sSecuencial, string sAccion, string sFiltro, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_FACTURACION.p_busca_factura", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("lv_ruc_empresa", OracleDbType.NVarchar2, 30)).Value = sRucEmpresa;
            comando.Parameters.Add(new OracleParameter("lv_documento", OracleDbType.NVarchar2, 3)).Value = sNroDocumento;
            comando.Parameters.Add(new OracleParameter("lv_establecimiento", OracleDbType.NVarchar2, 3)).Value = sEstablecimiento;
            comando.Parameters.Add(new OracleParameter("lv_puntoemision", OracleDbType.NVarchar2, 3)).Value = sPuntoEmision;
            comando.Parameters.Add(new OracleParameter("lv_secuencial", OracleDbType.NVarchar2, 9)).Value = sSecuencial;
            comando.Parameters.Add(new OracleParameter("Pv_accion", OracleDbType.NVarchar2, 10)).Value = sAccion;
            comando.Parameters.Add(new OracleParameter("Pv_filtro_cliente", OracleDbType.NVarchar2, 300)).Value = sFiltro;
            comando.Parameters.Add("C_FACT_CLINOMB", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            comando.Parameters.Add("C_FACT_CLIRUC", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            comando.Parameters.Add("C_FACT_CABECERA_CLI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            comando.Parameters.Add("C_FACT_CABECERA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            comando.Parameters.Add("C_FACT_DETALLE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(comando, out sError);
        }

        public DataSet p_busca_liquidacion(string sRucEmpresa, string sNroDocumento, string sEstablecimiento,
                                       string sPuntoEmision, string sSecuencial, string sAccion, string sFiltro, out string sError)
        {
            OracleCommand comando = new OracleCommand("PK_FACTURACION.P_BUSCA_LIQUIDACION", cn);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.Add(new OracleParameter("lv_ruc_empresa", OracleDbType.NVarchar2, 30)).Value = sRucEmpresa;
            comando.Parameters.Add(new OracleParameter("lv_documento", OracleDbType.NVarchar2, 3)).Value = sNroDocumento;
            comando.Parameters.Add(new OracleParameter("lv_establecimiento", OracleDbType.NVarchar2, 3)).Value = sEstablecimiento;
            comando.Parameters.Add(new OracleParameter("lv_puntoemision", OracleDbType.NVarchar2, 3)).Value = sPuntoEmision;
            comando.Parameters.Add(new OracleParameter("lv_secuencial", OracleDbType.NVarchar2, 9)).Value = sSecuencial;
            comando.Parameters.Add(new OracleParameter("Pv_accion", OracleDbType.NVarchar2, 10)).Value = sAccion;
            comando.Parameters.Add(new OracleParameter("Pv_filtro_proveedor", OracleDbType.NVarchar2, 300)).Value = sFiltro;
            comando.Parameters.Add("C_LIQ_PROVNOMB", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            comando.Parameters.Add("C_LIQ_PROVRUC", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            comando.Parameters.Add("C_LIQ_CABECERA_CLI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            comando.Parameters.Add("C_LIQ_CABECERA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            comando.Parameters.Add("C_LIQ_DETALLE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(comando, out sError);
        }

        //....................................................................................................................................................
        //....................................................................................................................................................
        //....................................................................................................................................................
        //..............................................................OPERACIONES...........................................................................
        //....................................................................................................................................................
        //....................................................................................................................................................
        //....................................................................................................................................................
        //....................................................................................................................................................


        public Boolean p_ingreso_fact_socio(string sCodigoEmpresa, string sCodigoUsuario, string sCodigoCliente, string sCodigoSocio, string sNumeroId, string sCodIdentificacion, string sRazSocial, string sRepresentante, string sSexo, string sTelefono, string sDireccion,
                                            string sEmail, string sEsSocio, string sRelaEmpresa, string sEmpPublica, string sAccion, out string sMensaje, out string sError, out string sCodCliente)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_FACTURACION.p_ingreso_fact_cliente";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_cliente", OracleDbType.Decimal)).Value = sCodigoCliente;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pv_numero_id", OracleDbType.NVarchar2, 13)).Value = sNumeroId;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_identificacion", OracleDbType.NVarchar2, 3)).Value = sCodIdentificacion;
            myCMD.Parameters.Add(new OracleParameter("pv_razon_social", OracleDbType.NVarchar2, 150)).Value = sRazSocial;
            myCMD.Parameters.Add(new OracleParameter("pv_representante", OracleDbType.NVarchar2, 150)).Value = sRepresentante;
            myCMD.Parameters.Add(new OracleParameter("pv_sexo", OracleDbType.NVarchar2, 1)).Value = sSexo;
            myCMD.Parameters.Add(new OracleParameter("pv_telefono", OracleDbType.NVarchar2, 20)).Value = sTelefono;
            myCMD.Parameters.Add(new OracleParameter("pv_direccion", OracleDbType.NVarchar2, 250)).Value = sDireccion;
            myCMD.Parameters.Add(new OracleParameter("pv_email", OracleDbType.NVarchar2, 50)).Value = sEmail;
            myCMD.Parameters.Add(new OracleParameter("pv_es_socio", OracleDbType.NVarchar2, 1)).Value = sEsSocio;
            myCMD.Parameters.Add(new OracleParameter("pv_relacion_empresa", OracleDbType.NVarchar2, 1)).Value = sRelaEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pv_empresa_publica", OracleDbType.NVarchar2, 1)).Value = sEmpPublica;
            myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2, 10)).Value = sAccion;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Mensaje", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter2.Direction = ParameterDirection.Output;

            OracleParameter paramter3 = myCMD.Parameters.Add("Pv_cod_cliente", OracleDbType.NVarchar2, 200);
            paramter3.Direction = ParameterDirection.Output;


            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sMensaje = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            sError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            sCodCliente = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

            if (r && sError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }

        public Boolean p_ingreso_fact(string sAccion, string sRucEmpresa, string sAmbiente, string sDocumento, string sEstablecimiento, string sPuntoEmision, string sSecuencial, string sRazonSocial, string sNombreComercial, string sDirMatriz,
                                      string sFechaEmision, string sDirEstablecimiento, string sContribEspecial, string sObligadoContabil, string sTipoIdenComprador, string sRazonSocialComprador, string sIdentComprador, string sTotSinImpuestos,
                                      string sTotDescuentos, string sDescuentoAdicional, string sPropina, string sImporteTot, string sMoneda, string sGuiaRemision, string sCodDocModificado, string sNroModificado, string sFechaModificado, string sMotivo,
                                      string sDireccion, string sTelefono, string sEmail, string sNomCampoadd1, string sValCampoadd1, string sNomCampoadd2, string sValCampoadd2, string sClaveAcceso, string sNroAutoriza, string sMensError,
                                      string sEnviadoSri, string sFechaAutoriza, string sArchivoXml, string sArchivoPdf, DataTable dt, string SCodImpIva, string sCodPorcIva, string sBaseImpIva, string sValIva, string sCodPorcIce, string sTarifIce,
                                      string sBaseImpIce, string sCodImpIce, string sValIce, string sCodAux, string sNomCampoadd3, string sValCamapoAdd3, string sEmpresa, string sSucursal, string sAgencia, string sCodCliente, string sFechaVence,
                                      string sEstado, string sFormaPago, string sLiqSinIva, string sLiqConIva, string sSubTotConIva, string sSubTotSinIva, string sDescAdConIva, string sDescAdSinIva, string sValorIva, string sValTransporte,
                                      string sCotabilizado, string sPeriodo, string sMonCodigo, string sTipDocCodigo, string sComNumero, string sCodUsuario, string sIvaValor, string sDescripcion, out string sError)
        {
            Decimal sDecimal;

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_FACTURACION.P_FACT_ELECTRO_CAB";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_agencia", OracleDbType.Decimal)).Value = sAgencia;
            myCMD.Parameters.Add(new OracleParameter("lv_ruc_empresa", OracleDbType.NVarchar2, 30)).Value = sRucEmpresa;
            myCMD.Parameters.Add(new OracleParameter("ln_ambiente", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sAmbiente, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("lv_documento", OracleDbType.NVarchar2, 2)).Value = sDocumento;
            myCMD.Parameters.Add(new OracleParameter("lv_establecimiento", OracleDbType.NVarchar2, 3)).Value = sEstablecimiento;
            myCMD.Parameters.Add(new OracleParameter("lv_puntoemision", OracleDbType.NVarchar2, 3)).Value = sPuntoEmision;
            myCMD.Parameters.Add(new OracleParameter("lv_secuencial", OracleDbType.NVarchar2, 9)).Value = sSecuencial;
            myCMD.Parameters.Add(new OracleParameter("lv_razonsocial", OracleDbType.NVarchar2, 60)).Value = sRazonSocial;
            myCMD.Parameters.Add(new OracleParameter("lv_nombrecomercial", OracleDbType.NVarchar2, 60)).Value = sNombreComercial;
            myCMD.Parameters.Add(new OracleParameter("lv_dirmatriz", OracleDbType.NVarchar2, 60)).Value = sDirMatriz;
            myCMD.Parameters.Add(new OracleParameter("ld_fechaemision", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaEmision).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("lv_direstablecimiento", OracleDbType.NVarchar2, 60)).Value = sDirEstablecimiento;
            myCMD.Parameters.Add(new OracleParameter("ln_contribuyenteespecial", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sContribEspecial, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("lv_obligadocontabilidad", OracleDbType.NVarchar2, 2)).Value = sObligadoContabil;
            myCMD.Parameters.Add(new OracleParameter("lv_tipoidentificacioncomprador", OracleDbType.NVarchar2, 2)).Value = sTipoIdenComprador;
            myCMD.Parameters.Add(new OracleParameter("lv_razonsocialcomprador", OracleDbType.NVarchar2, 180)).Value = sRazonSocialComprador;
            myCMD.Parameters.Add(new OracleParameter("lv_identificacioncomprador", OracleDbType.NVarchar2, 13)).Value = sIdentComprador;
            myCMD.Parameters.Add(new OracleParameter("ln_totalsinimpuestos", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sTotSinImpuestos, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("ln_totaldescuentos", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sTotDescuentos, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("ln_descuentoadicional", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sDescuentoAdicional, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("ln_propina", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sPropina, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("ln_importetotal", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sImporteTot, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("lv_moneda", OracleDbType.NVarchar2, 30)).Value = sMoneda;
            myCMD.Parameters.Add(new OracleParameter("lv_guiaremision", OracleDbType.NVarchar2, 40)).Value = sGuiaRemision;
            myCMD.Parameters.Add(new OracleParameter("lv_coddocmodificado", OracleDbType.NVarchar2, 2)).Value = sCodDocModificado;
            myCMD.Parameters.Add(new OracleParameter("lv_numero_modificado", OracleDbType.NVarchar2, 47)).Value = sNroModificado;
            myCMD.Parameters.Add(new OracleParameter("ld_fecha_modificado", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaModificado).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("lv_motivo", OracleDbType.NVarchar2, 3000)).Value = sMotivo;
            myCMD.Parameters.Add(new OracleParameter("lv_direccion", OracleDbType.NVarchar2, 134)).Value = sDireccion;
            myCMD.Parameters.Add(new OracleParameter("lv_telefono", OracleDbType.NVarchar2, 30)).Value = sTelefono;
            myCMD.Parameters.Add(new OracleParameter("lv_email", OracleDbType.NVarchar2, 800)).Value = sEmail;
            myCMD.Parameters.Add(new OracleParameter("lv_nombre_campoadd1", OracleDbType.NVarchar2, 25)).Value = sNomCampoadd1;
            myCMD.Parameters.Add(new OracleParameter("lv_valor_campoadd1", OracleDbType.NVarchar2, 275)).Value = sValCampoadd1;
            myCMD.Parameters.Add(new OracleParameter("lv_nombre_campoadd2", OracleDbType.NVarchar2, 25)).Value = sNomCampoadd2;
            myCMD.Parameters.Add(new OracleParameter("lv_valor_campoadd2", OracleDbType.NVarchar2, 275)).Value = sValCampoadd2;
            myCMD.Parameters.Add(new OracleParameter("lv_clave_acceso", OracleDbType.NVarchar2, 300)).Value = sClaveAcceso;
            myCMD.Parameters.Add(new OracleParameter("lv_numero_autorizacion", OracleDbType.NVarchar2, 300)).Value = sNroAutoriza;
            myCMD.Parameters.Add(new OracleParameter("lv_mensaje_error", OracleDbType.NVarchar2, 3000)).Value = sMensError;
            myCMD.Parameters.Add(new OracleParameter("lv_enviado_sri", OracleDbType.NVarchar2, 300)).Value = sEnviadoSri;
            myCMD.Parameters.Add(new OracleParameter("ld_fecha_autorizacion", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaAutoriza).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("lv_archivo_xml", OracleDbType.NVarchar2, 300)).Value = sArchivoXml;
            myCMD.Parameters.Add(new OracleParameter("lv_archivo_pdf", OracleDbType.NVarchar2, 300)).Value = sArchivoPdf;
            myCMD.Parameters.Add(new OracleParameter("ln_codigo_cliente", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCodCliente, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("ld_fechavence", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaVence).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("lv_estado", OracleDbType.NVarchar2, 2)).Value = sEstado;
            myCMD.Parameters.Add(new OracleParameter("lv_forma_pago", OracleDbType.NVarchar2, 2)).Value = sFormaPago;
            myCMD.Parameters.Add(new OracleParameter("ln_liquidosin_iva", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sLiqSinIva, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("ln_liquidocon_iva", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sLiqConIva, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("ln_subtotalcon_iva", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sSubTotConIva, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("ln_subtotalsin_iva", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sSubTotSinIva, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("ln_desc_adicionalcon_iva", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sDescAdConIva, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("ln_desc_adicionalsin_iva", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sDescAdSinIva, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("ln_valoriva", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sValorIva, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("ln_valtransporte", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sValTransporte, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("lv_contabilizado", OracleDbType.NVarchar2, 10)).Value = sCotabilizado;
            myCMD.Parameters.Add(new OracleParameter("ln_per_codigo", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sPeriodo, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("ln_tip_doc_codigo", OracleDbType.Decimal)).Value = sTipDocCodigo;
            myCMD.Parameters.Add(new OracleParameter("ln_mon_codigo", OracleDbType.Decimal)).Value = sMonCodigo;
            myCMD.Parameters.Add(new OracleParameter("lv_com_numero", OracleDbType.NVarchar2, 2)).Value = sComNumero;
            myCMD.Parameters.Add(new OracleParameter("ln_codigo_usuario", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("lv_descripcion", OracleDbType.NVarchar2, 120)).Value = sDescripcion;


            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            int TarifaIva = int.Parse(sIvaValor);

            if (r && sError.Trim().Length == 0)
            {
                if (dt != null)// && snumComm.Trim().Length == 0)
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_FACTURACION.P_FACT_ELECTRO_DET";
                        myCMD.CommandType = CommandType.StoredProcedure;
                        myCMD.Parameters.Add(new OracleParameter("lv_ruc_empresa", OracleDbType.NVarchar2, 20)).Value = sRucEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("ln_ambiente", OracleDbType.Decimal)).Value = sAmbiente;
                        myCMD.Parameters.Add(new OracleParameter("lv_documento", OracleDbType.NVarchar2, 2)).Value = sDocumento;
                        myCMD.Parameters.Add(new OracleParameter("lv_establecimiento", OracleDbType.NVarchar2, 3)).Value = sEstablecimiento;
                        myCMD.Parameters.Add(new OracleParameter("lv_puntoemision", OracleDbType.NVarchar2, 3)).Value = sPuntoEmision;
                        myCMD.Parameters.Add(new OracleParameter("lv_secuencial", OracleDbType.NVarchar2, 10)).Value = sSecuencial;
                        myCMD.Parameters.Add(new OracleParameter("lv_codigoprincipal", OracleDbType.NVarchar2, 30)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["CODIGOPRINCIPAL"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("lv_descripcion", OracleDbType.NVarchar2, 300)).Value = dt.Rows[i]["DESCRIPCION"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("ln_cantidad", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["CANTIDAD"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("ln_precio", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["PRECIO"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("ln_descuento", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["DESCUENTO"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("ln_preciototalsinimpuesto", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["COSTO"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("ln_codimpuestoiva", OracleDbType.Decimal)).Value = SCodImpIva;
                        myCMD.Parameters.Add(new OracleParameter("ln_codigoporcentajeiva", OracleDbType.Decimal)).Value = sCodPorcIva;
                        myCMD.Parameters.Add(new OracleParameter("ln_tarifaiva", OracleDbType.Decimal)).Value = dt.Rows[i]["TARIFAIVA"].ToString().Equals("S") ? TarifaIva : 0;
                        myCMD.Parameters.Add(new OracleParameter("ln_baseimponibleiva", OracleDbType.Decimal)).Value = sBaseImpIva;
                        myCMD.Parameters.Add(new OracleParameter("ln_valoriva", OracleDbType.Decimal)).Value = sValIva;
                        myCMD.Parameters.Add(new OracleParameter("ln_codimpuestoice", OracleDbType.Decimal)).Value = sCodImpIce;
                        myCMD.Parameters.Add(new OracleParameter("ln_codigoporcentajeice", OracleDbType.Decimal)).Value = sCodPorcIce;
                        myCMD.Parameters.Add(new OracleParameter("ln_tarifaice", OracleDbType.Decimal)).Value = sTarifIce;
                        myCMD.Parameters.Add(new OracleParameter("ln_baseimponibleice", OracleDbType.Decimal)).Value = sBaseImpIce;
                        myCMD.Parameters.Add(new OracleParameter("ln_valorice", OracleDbType.Decimal)).Value = sValIce;
                        myCMD.Parameters.Add(new OracleParameter("lv_codigoaux", OracleDbType.NVarchar2, 30)).Value = sCodAux;
                        myCMD.Parameters.Add(new OracleParameter("lv_nombre_descadd1", OracleDbType.NVarchar2, 30)).Value = sNomCampoadd1;
                        myCMD.Parameters.Add(new OracleParameter("lv_valor_descadd1", OracleDbType.NVarchar2, 300)).Value = sValCampoadd1;
                        myCMD.Parameters.Add(new OracleParameter("lv_nombre_descadd2", OracleDbType.NVarchar2, 30)).Value = sNomCampoadd2;
                        myCMD.Parameters.Add(new OracleParameter("lv_valor_descadd2", OracleDbType.NVarchar2, 300)).Value = sValCampoadd2;
                        myCMD.Parameters.Add(new OracleParameter("lv_nombre_descadd3", OracleDbType.NVarchar2, 30)).Value = sNomCampoadd3;
                        myCMD.Parameters.Add(new OracleParameter("lv_valor_descadd3", OracleDbType.NVarchar2, 300)).Value = sValCamapoAdd3;


                        paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 300);
                        paramter1.Direction = ParameterDirection.Output;
                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

                        if (!r || sError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }

                if (sAccion.Equals("NUEVO"))
                {
                    if (r && sError.Trim().Length == 0)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_FACTURACION.p_actualiza_secuencia";
                        myCMD.CommandType = CommandType.StoredProcedure;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("pn_sucursal", OracleDbType.Decimal)).Value = sSucursal;
                        myCMD.Parameters.Add(new OracleParameter("pn_agencia", OracleDbType.Decimal)).Value = sAgencia;

                        paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 300);
                        paramter1.Direction = ParameterDirection.Output;
                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

                        if (!r || sError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                    }

                }

                myTrans.Commit();
            }
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }

        //public Boolean p_modifica_fact(  string sRucEmpresa, string sAmbiente, string sDocumento, string sEstablecimiento, string sPuntoEmision, string sSecuencial, 
        //                                 string sFechaEmision, string sTipoIdenComprador, string sRazonSocialComprador, string sIdentComprador, string sTotSinImpuestos,
        //                                 string sTotDescuentos, string sDescuentoAdicional, string sImporteTot, string sMoneda, 
        //                                 string sDireccion, string sTelefono, string sEmail,string sEnviadoSri, DataTable dt, string SCodImpIva, 
        //                                 string sCodPorcIva, string sBaseImpIva, string sValIva, string sEmpresa, string sSucursal, string sAgencia, 
        //                                 string sCodCliente, string sFechaVence, string sEstado, string sFormaPago, string sLiqSinIva, string sLiqConIva, 
        //                                 string sSubTotConIva, string sSubTotSinIva, string sDescAdConIva, string sDescAdSinIva, 
        //                                 string sValorIva, string sValTransporte, out string sError)
        //{
        //    Decimal sDecimal;

        //    cn.Open();
        //    OracleTransaction myTrans;
        //    OracleCommand myCMD = new OracleCommand();
        //    myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
        //    myCMD.Transaction = myTrans;
        //    myCMD.Connection = cn;
        //    myCMD.CommandText = "PK_FACTURACION.P_FACT_ELECTRO_CAB";
        //    myCMD.CommandType = CommandType.StoredProcedure;
        //    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sEmpresa;
        //    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sSucursal;
        //    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_agencia", OracleDbType.Decimal)).Value = sAgencia;
        //    myCMD.Parameters.Add(new OracleParameter("lv_ruc_empresa", OracleDbType.NVarchar2, 30)).Value = sRucEmpresa;
        //    myCMD.Parameters.Add(new OracleParameter("ln_ambiente", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sAmbiente, out sDecimal) ? sDecimal : 0);
        //    myCMD.Parameters.Add(new OracleParameter("lv_documento", OracleDbType.NVarchar2, 2)).Value = sDocumento;
        //    myCMD.Parameters.Add(new OracleParameter("lv_establecimiento", OracleDbType.NVarchar2, 3)).Value = sEstablecimiento;
        //    myCMD.Parameters.Add(new OracleParameter("lv_puntoemision", OracleDbType.NVarchar2, 3)).Value = sPuntoEmision;
        //    myCMD.Parameters.Add(new OracleParameter("lv_secuencial", OracleDbType.NVarchar2, 9)).Value = sSecuencial;
        //    myCMD.Parameters.Add(new OracleParameter("ld_fechaemision", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaEmision).ToString("dd/MM/yyyy")));
        //    myCMD.Parameters.Add(new OracleParameter("lv_tipoidentificacioncomprador", OracleDbType.NVarchar2, 2)).Value = sTipoIdenComprador;
        //    myCMD.Parameters.Add(new OracleParameter("lv_razonsocialcomprador", OracleDbType.NVarchar2, 180)).Value = sRazonSocialComprador;
        //    myCMD.Parameters.Add(new OracleParameter("lv_identificacioncomprador", OracleDbType.NVarchar2, 13)).Value = sIdentComprador;
        //    myCMD.Parameters.Add(new OracleParameter("ln_totalsinimpuestos", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sTotSinImpuestos, out sDecimal) ? sDecimal : 0);
        //    myCMD.Parameters.Add(new OracleParameter("ln_totaldescuentos", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sTotDescuentos, out sDecimal) ? sDecimal : 0);
        //    myCMD.Parameters.Add(new OracleParameter("ln_descuentoadicional", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sDescuentoAdicional, out sDecimal) ? sDecimal : 0);
        //    myCMD.Parameters.Add(new OracleParameter("ln_importetotal", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sImporteTot, out sDecimal) ? sDecimal : 0);
        //    myCMD.Parameters.Add(new OracleParameter("lv_moneda", OracleDbType.NVarchar2, 30)).Value = sMoneda;
        //    myCMD.Parameters.Add(new OracleParameter("lv_direccion", OracleDbType.NVarchar2, 134)).Value = sDireccion;
        //    myCMD.Parameters.Add(new OracleParameter("lv_telefono", OracleDbType.NVarchar2, 30)).Value = sTelefono;
        //    myCMD.Parameters.Add(new OracleParameter("lv_email", OracleDbType.NVarchar2, 800)).Value = sEmail;
        //    myCMD.Parameters.Add(new OracleParameter("lv_enviado_sri", OracleDbType.NVarchar2, 300)).Value = sEnviadoSri;
        //    myCMD.Parameters.Add(new OracleParameter("lv_codigo_cliente", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCodCliente, out sDecimal) ? sDecimal : 0);
        //    myCMD.Parameters.Add(new OracleParameter("ld_fechavence", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaVence).ToString("dd/MM/yyyy")));
        //    myCMD.Parameters.Add(new OracleParameter("lv_estado", OracleDbType.NVarchar2, 2)).Value = sEstado;
        //    myCMD.Parameters.Add(new OracleParameter("lv_forma_pago", OracleDbType.NVarchar2, 2)).Value = sFormaPago;
        //    myCMD.Parameters.Add(new OracleParameter("ln_liquidosin_iva", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sLiqSinIva, out sDecimal) ? sDecimal : 0);
        //    myCMD.Parameters.Add(new OracleParameter("ln_liquidocon_iva", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sLiqConIva, out sDecimal) ? sDecimal : 0);
        //    myCMD.Parameters.Add(new OracleParameter("ln_subtotalcon_iva", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sSubTotConIva, out sDecimal) ? sDecimal : 0);
        //    myCMD.Parameters.Add(new OracleParameter("ln_subtotalsin_iva", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sSubTotSinIva, out sDecimal) ? sDecimal : 0);
        //    myCMD.Parameters.Add(new OracleParameter("ln_desc_adicionalcon_iva", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sDescAdConIva, out sDecimal) ? sDecimal : 0);
        //    myCMD.Parameters.Add(new OracleParameter("ln_desc_adicionalsin_iva", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sDescAdSinIva, out sDecimal) ? sDecimal : 0);
        //    myCMD.Parameters.Add(new OracleParameter("ln_valoriva", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sValorIva, out sDecimal) ? sDecimal : 0);
        //    myCMD.Parameters.Add(new OracleParameter("ln_valtransporte", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sValTransporte, out sDecimal) ? sDecimal : 0);


        //    OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
        //    paramter1.Direction = ParameterDirection.Output;

        //    Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
        //    sError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

        //    if (r && sError.Trim().Length == 0)
        //    {
        //        if (dt != null)// && snumComm.Trim().Length == 0)
        //            for (int i = 0; i < dt.Rows.Count; i++)
        //            {
        //                myCMD = new OracleCommand();
        //                myCMD.Transaction = myTrans;
        //                myCMD.Connection = cn;
        //                myCMD.CommandText = "PK_FACTURACION.P_FACT_ELECTRO_DET";
        //                myCMD.CommandType = CommandType.StoredProcedure;
        //                myCMD.Parameters.Add(new OracleParameter("lv_ruc_empresa", OracleDbType.NVarchar2, 20)).Value = sRucEmpresa;
        //                myCMD.Parameters.Add(new OracleParameter("ln_ambiente", OracleDbType.Decimal)).Value = sAmbiente;
        //                myCMD.Parameters.Add(new OracleParameter("lv_documento", OracleDbType.NVarchar2, 2)).Value = sDocumento;
        //                myCMD.Parameters.Add(new OracleParameter("lv_establecimiento", OracleDbType.NVarchar2, 3)).Value = sEstablecimiento;
        //                myCMD.Parameters.Add(new OracleParameter("lv_puntoemision", OracleDbType.NVarchar2, 3)).Value = sPuntoEmision;
        //                myCMD.Parameters.Add(new OracleParameter("lv_secuencial", OracleDbType.NVarchar2, 10)).Value = sSecuencial;
        //                myCMD.Parameters.Add(new OracleParameter("lv_codigoprincipal", OracleDbType.NVarchar2, 30)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["CODIGOPRINCIPAL"].ToString(), out sDecimal) ? sDecimal : 0);
        //                myCMD.Parameters.Add(new OracleParameter("lv_descripcion", OracleDbType.NVarchar2, 300)).Value = dt.Rows[i]["DESCRIPCION"].ToString();
        //                myCMD.Parameters.Add(new OracleParameter("ln_cantidad", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["CANTIDAD"].ToString(), out sDecimal) ? sDecimal : 0);
        //                myCMD.Parameters.Add(new OracleParameter("ln_precio", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["PRECIO"].ToString(), out sDecimal) ? sDecimal : 0);
        //                myCMD.Parameters.Add(new OracleParameter("ln_descuento", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["DESCUENTO"].ToString(), out sDecimal) ? sDecimal : 0);
        //                myCMD.Parameters.Add(new OracleParameter("ln_preciototalsinimpuesto", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["COSTO"].ToString(), out sDecimal) ? sDecimal : 0);
        //                myCMD.Parameters.Add(new OracleParameter("ln_codimpuestoiva", OracleDbType.Decimal)).Value = SCodImpIva;
        //                myCMD.Parameters.Add(new OracleParameter("ln_codigoporcentajeiva", OracleDbType.Decimal)).Value = sCodPorcIva;
        //                myCMD.Parameters.Add(new OracleParameter("ln_tarifaiva", OracleDbType.Decimal)).Value = dt.Rows[i]["TARIFAIVA"].ToString().Equals("S") ? 12 : 0;
        //                myCMD.Parameters.Add(new OracleParameter("ln_baseimponibleiva", OracleDbType.Decimal)).Value = sBaseImpIva;
        //                myCMD.Parameters.Add(new OracleParameter("ln_valoriva", OracleDbType.Decimal)).Value = sValIva;
        //                myCMD.Parameters.Add(new OracleParameter("ln_codimpuestoice", OracleDbType.Decimal)).Value = "0";
        //                myCMD.Parameters.Add(new OracleParameter("ln_codigoporcentajeice", OracleDbType.Decimal)).Value = "0";
        //                myCMD.Parameters.Add(new OracleParameter("ln_tarifaice", OracleDbType.Decimal)).Value = "0";
        //                myCMD.Parameters.Add(new OracleParameter("ln_baseimponibleice", OracleDbType.Decimal)).Value = "0";
        //                myCMD.Parameters.Add(new OracleParameter("ln_valorice", OracleDbType.Decimal)).Value = "0";
        //                myCMD.Parameters.Add(new OracleParameter("lv_codigoaux", OracleDbType.NVarchar2, 30)).Value = "";
        //                myCMD.Parameters.Add(new OracleParameter("lv_nombre_descadd1", OracleDbType.NVarchar2, 30)).Value = "";
        //                myCMD.Parameters.Add(new OracleParameter("lv_valor_descadd1", OracleDbType.NVarchar2, 300)).Value = "";
        //                myCMD.Parameters.Add(new OracleParameter("lv_nombre_descadd2", OracleDbType.NVarchar2, 30)).Value = "";
        //                myCMD.Parameters.Add(new OracleParameter("lv_valor_descadd2", OracleDbType.NVarchar2, 300)).Value = "";
        //                myCMD.Parameters.Add(new OracleParameter("lv_nombre_descadd3", OracleDbType.NVarchar2, 30)).Value = "";
        //                myCMD.Parameters.Add(new OracleParameter("lv_valor_descadd3", OracleDbType.NVarchar2, 300)).Value = "";
        //                paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 300);
        //                paramter1.Direction = ParameterDirection.Output;
        //                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

        //                sError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

        //                if (!r || sError.Trim().Length != 0)
        //                {
        //                    myTrans.Rollback();
        //                    cn.Close();
        //                    return r;
        //                }
        //            }

        //        myTrans.Commit();
        //    }
        //    else
        //        myTrans.Rollback();

        //    cn.Close();
        //    return r;
        //}

        public Boolean p_ingreso_NotaCredito(string sAccion, string sRucEmpresa, string sCodigoUsuario, string sAmbiente, string sDocumento, string sEstablecimiento, string sPuntoEmision, string sSecuencial, string sRazonSocial, string sNombreComercial, string sDirMatriz,
                                      string sFechaEmision, string sDirEstablecimiento, string sContribEspecial, string sObligadoContabil, string sTipoIdenComprador, string sRazonSocialComprador, string sIdentComprador, string sTotSinImpuestos,
                                      string sTotDescuentos, string sDescuentoAdicional, string sPropina, string sImporteTot, string sMoneda, string sGuiaRemision, string sCodDocModificado, string sNroModificado, string sFechaModificado, string sMotivo,
                                      string sDireccion, string sTelefono, string sEmail, string sNomCampoadd1, string sValCampoadd1, string sNomCampoadd2, string sValCampoadd2, string sClaveAcceso, string sNroAutoriza, string sMensError,
                                      string sEnviadoSri, string sFechaAutoriza, string sArchivoXml, string sArchivoPdf, string sSubTotConIva, string sSubTotSinIva, DataTable dt, string SCodImpIva, string sCodPorcIva, string sBaseImpIva, string sValIva, string sCodPorcIce, string sTarifIce,
                                      string sBaseImpIce, string sCodImpIce, string sValIce, string sCodAux, string sNomCampoadd3, string sValCamapoAdd3, string sIvaValor, string sEmpresa, string sSucursal, string sAgencia, out string sError)
        {
            Decimal sDecimal;

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_FACTURACION.P_NOTACRED_ELECTRO_CAB";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("lv_ruc_empresa", OracleDbType.NVarchar2, 30)).Value = sRucEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            myCMD.Parameters.Add(new OracleParameter("ln_ambiente", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sAmbiente, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("lv_documento", OracleDbType.NVarchar2, 2)).Value = sDocumento;
            myCMD.Parameters.Add(new OracleParameter("lv_establecimiento", OracleDbType.NVarchar2, 3)).Value = sEstablecimiento;
            myCMD.Parameters.Add(new OracleParameter("lv_puntoemision", OracleDbType.NVarchar2, 3)).Value = sPuntoEmision;
            myCMD.Parameters.Add(new OracleParameter("lv_secuencial", OracleDbType.NVarchar2, 9)).Value = sSecuencial;
            myCMD.Parameters.Add(new OracleParameter("lv_razonsocial", OracleDbType.NVarchar2, 60)).Value = sRazonSocial;
            myCMD.Parameters.Add(new OracleParameter("lv_nombrecomercial", OracleDbType.NVarchar2, 60)).Value = sNombreComercial;
            myCMD.Parameters.Add(new OracleParameter("lv_dirmatriz", OracleDbType.NVarchar2, 60)).Value = sDirMatriz;
            myCMD.Parameters.Add(new OracleParameter("ld_fechaemision", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaEmision).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("lv_direstablecimiento", OracleDbType.NVarchar2, 60)).Value = sDirEstablecimiento;
            myCMD.Parameters.Add(new OracleParameter("ln_contribuyenteespecial", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sContribEspecial, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("lv_obligadocontabilidad", OracleDbType.NVarchar2, 2)).Value = sObligadoContabil;
            myCMD.Parameters.Add(new OracleParameter("lv_tipoidentificacioncomprador", OracleDbType.NVarchar2, 2)).Value = sTipoIdenComprador;
            myCMD.Parameters.Add(new OracleParameter("lv_razonsocialcomprador", OracleDbType.NVarchar2, 180)).Value = sRazonSocialComprador;
            myCMD.Parameters.Add(new OracleParameter("lv_identificacioncomprador", OracleDbType.NVarchar2, 13)).Value = sIdentComprador;
            myCMD.Parameters.Add(new OracleParameter("ln_totalsinimpuestos", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sTotSinImpuestos, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("ln_totaldescuentos", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sTotDescuentos, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("ln_descuentoadicional", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sDescuentoAdicional, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("ln_propina", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sPropina, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("ln_importetotal", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sImporteTot, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("lv_moneda", OracleDbType.NVarchar2, 30)).Value = sMoneda;
            myCMD.Parameters.Add(new OracleParameter("lv_guiaremision", OracleDbType.NVarchar2, 40)).Value = sGuiaRemision;
            myCMD.Parameters.Add(new OracleParameter("lv_coddocmodificado", OracleDbType.NVarchar2, 2)).Value = sCodDocModificado;
            myCMD.Parameters.Add(new OracleParameter("lv_numero_modificado", OracleDbType.NVarchar2, 47)).Value = sNroModificado;
            myCMD.Parameters.Add(new OracleParameter("ld_fecha_modificado", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaModificado).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("lv_motivo", OracleDbType.NVarchar2, 3000)).Value = sMotivo;
            myCMD.Parameters.Add(new OracleParameter("lv_direccion", OracleDbType.NVarchar2, 134)).Value = sDireccion;
            myCMD.Parameters.Add(new OracleParameter("lv_telefono", OracleDbType.NVarchar2, 30)).Value = sTelefono;
            myCMD.Parameters.Add(new OracleParameter("lv_email", OracleDbType.NVarchar2, 800)).Value = sEmail;
            myCMD.Parameters.Add(new OracleParameter("lv_nombre_campoadd1", OracleDbType.NVarchar2, 25)).Value = sNomCampoadd1;
            myCMD.Parameters.Add(new OracleParameter("lv_valor_campoadd1", OracleDbType.NVarchar2, 275)).Value = sValCampoadd1;
            myCMD.Parameters.Add(new OracleParameter("lv_nombre_campoadd2", OracleDbType.NVarchar2, 25)).Value = sNomCampoadd2;
            myCMD.Parameters.Add(new OracleParameter("lv_valor_campoadd2", OracleDbType.NVarchar2, 275)).Value = sValCampoadd2;
            myCMD.Parameters.Add(new OracleParameter("lv_clave_acceso", OracleDbType.NVarchar2, 300)).Value = sClaveAcceso;
            myCMD.Parameters.Add(new OracleParameter("lv_numero_autorizacion", OracleDbType.NVarchar2, 300)).Value = sNroAutoriza;
            myCMD.Parameters.Add(new OracleParameter("lv_mensaje_error", OracleDbType.NVarchar2, 3000)).Value = sMensError;
            myCMD.Parameters.Add(new OracleParameter("lv_enviado_sri", OracleDbType.NVarchar2, 300)).Value = sEnviadoSri;
            myCMD.Parameters.Add(new OracleParameter("ld_fecha_autorizacion", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaAutoriza).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("lv_archivo_xml", OracleDbType.NVarchar2, 300)).Value = sArchivoXml;
            myCMD.Parameters.Add(new OracleParameter("lv_archivo_pdf", OracleDbType.NVarchar2, 300)).Value = sArchivoPdf;
            myCMD.Parameters.Add(new OracleParameter("ln_subtotalcon_iva", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sSubTotConIva, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("ln_subtotalsin_iva", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sSubTotSinIva, out sDecimal) ? sDecimal : 0);


            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            int TarifaIva = int.Parse(sIvaValor);

            if (r && sError.Trim().Length == 0)
            {
                if (dt != null)// && snumComm.Trim().Length == 0)
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_FACTURACION.P_NOTACRED_ELECTRO_DET";
                        myCMD.CommandType = CommandType.StoredProcedure;
                        myCMD.Parameters.Add(new OracleParameter("lv_ruc_empresa", OracleDbType.NVarchar2, 20)).Value = sRucEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("ln_ambiente", OracleDbType.Decimal)).Value = sAmbiente;
                        myCMD.Parameters.Add(new OracleParameter("lv_documento", OracleDbType.NVarchar2, 2)).Value = sDocumento;
                        myCMD.Parameters.Add(new OracleParameter("lv_establecimiento", OracleDbType.NVarchar2, 3)).Value = sEstablecimiento;
                        myCMD.Parameters.Add(new OracleParameter("lv_puntoemision", OracleDbType.NVarchar2, 3)).Value = sPuntoEmision;
                        myCMD.Parameters.Add(new OracleParameter("lv_secuencial", OracleDbType.NVarchar2, 10)).Value = sSecuencial;
                        myCMD.Parameters.Add(new OracleParameter("lv_codigoprincipal", OracleDbType.NVarchar2, 30)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["CODIGOPRINCIPAL"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("lv_descripcion", OracleDbType.NVarchar2, 300)).Value = dt.Rows[i]["DESCRIPCION"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("ln_cantidad", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["CANTIDAD"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("ln_precio", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["PRECIO"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("ln_descuento", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["DESCUENTO"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("ln_preciototalsinimpuesto", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["COSTO"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("ln_codimpuestoiva", OracleDbType.Decimal)).Value = SCodImpIva;
                        myCMD.Parameters.Add(new OracleParameter("ln_codigoporcentajeiva", OracleDbType.Decimal)).Value = sCodPorcIva;
                        myCMD.Parameters.Add(new OracleParameter("ln_tarifaiva", OracleDbType.Decimal)).Value = dt.Rows[i]["TARIFAIVA"].ToString().Equals("S") ? TarifaIva : 0;
                        myCMD.Parameters.Add(new OracleParameter("ln_baseimponibleiva", OracleDbType.Decimal)).Value = sBaseImpIva;
                        myCMD.Parameters.Add(new OracleParameter("ln_valoriva", OracleDbType.Decimal)).Value = sValIva;
                        myCMD.Parameters.Add(new OracleParameter("ln_codimpuestoice", OracleDbType.Decimal)).Value = sCodImpIce;
                        myCMD.Parameters.Add(new OracleParameter("ln_codigoporcentajeice", OracleDbType.Decimal)).Value = sCodPorcIce;
                        myCMD.Parameters.Add(new OracleParameter("ln_tarifaice", OracleDbType.Decimal)).Value = sTarifIce;
                        myCMD.Parameters.Add(new OracleParameter("ln_baseimponibleice", OracleDbType.Decimal)).Value = sBaseImpIce;
                        myCMD.Parameters.Add(new OracleParameter("ln_valorice", OracleDbType.Decimal)).Value = sValIce;
                        myCMD.Parameters.Add(new OracleParameter("lv_codigoaux", OracleDbType.NVarchar2, 30)).Value = sCodAux;
                        myCMD.Parameters.Add(new OracleParameter("lv_nombre_descadd1", OracleDbType.NVarchar2, 30)).Value = sNomCampoadd1;
                        myCMD.Parameters.Add(new OracleParameter("lv_valor_descadd1", OracleDbType.NVarchar2, 300)).Value = sValCampoadd1;
                        myCMD.Parameters.Add(new OracleParameter("lv_nombre_descadd2", OracleDbType.NVarchar2, 30)).Value = sNomCampoadd2;
                        myCMD.Parameters.Add(new OracleParameter("lv_valor_descadd2", OracleDbType.NVarchar2, 300)).Value = sValCampoadd2;
                        myCMD.Parameters.Add(new OracleParameter("lv_nombre_descadd3", OracleDbType.NVarchar2, 30)).Value = sNomCampoadd3;
                        myCMD.Parameters.Add(new OracleParameter("lv_valor_descadd3", OracleDbType.NVarchar2, 300)).Value = sValCamapoAdd3;

                        paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 300);
                        paramter1.Direction = ParameterDirection.Output;
                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

                        if (!r || sError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }

                if (sAccion.Equals("NUEVO"))
                {
                    if (r && sError.Trim().Length == 0)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_FACTURACION.P_ACTUALIZA_SECUENCIA_NC";
                        myCMD.CommandType = CommandType.StoredProcedure;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("pn_sucursal", OracleDbType.Decimal)).Value = sSucursal;
                        myCMD.Parameters.Add(new OracleParameter("pn_agencia", OracleDbType.Decimal)).Value = sAgencia;

                        paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 300);
                        paramter1.Direction = ParameterDirection.Output;
                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

                        if (!r || sError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                    }

                }

                myTrans.Commit();
            }
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }

        public Boolean p_ingreso_Liquidacion(string sAccion, string sRucEmpresa, string sAmbiente, string sDocumento, string sEstablecimiento, string sPuntoEmision, string sSecuencial, string sRazonSocial, string sNombreComercial, string sDirMatriz,
                              string sFechaEmision, string sDirEstablecimiento, string sContribEspecial, string sObligadoContabil, string sTipoIdenProveedor, string sRazonSocialProveedor, string sIdentProveedor, string sTotSinImpuestos,
                              string sTotDescuentos, string sDescuentoAdicional, string sDocReembolso, string sTotalCompReembolso, string sTotalBaseImpReembolso, string sTotalImpuestoReembolso, string sImporteTot, string sMoneda,
                              string sDireccionProveedor, string sTelefono, string sEmail, string sNomCampoadd1, string sValCampoadd1, string sNomCampoadd2, string sValCampoadd2, string sClaveAcceso, string sNroAutoriza, string sMensError,
                              string sEnviadoSri, string sFechaAutoriza, string sArchivoXml, string sArchivoPdf, DataTable dt, string SCodImpIva, string sCodPorcIva, string sBaseImpIva, string sValIva, string sCodPorcIce, string sTarifIce,
                              string sBaseImpIce, string sCodImpIce, string sValIce, string sCodAux, string sNomCampoadd3, string sValCamapoAdd3, string sEmpresa, string sSucursal, string sAgencia, string sCodCliente, string sFechaVence,
                              string sEstado, string sFormaPago, string sLiqSinIva, string sLiqConIva, string sSubTotConIva, string sSubTotSinIva, string sDescAdConIva, string sDescAdSinIva, string sValorIva, string sValTransporte,
                              string sCotabilizado, string sPeriodo, string sMonCodigo, string sTipDocCodigo, string sComNumero, string sCodUsuario, string sIvaValor, string sDescripcion, out string sError)
        {
            Decimal sDecimal;

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_FACTURACION.P_LIQUIDACION_COMPRA_CAB";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_agencia", OracleDbType.Decimal)).Value = sAgencia;
            myCMD.Parameters.Add(new OracleParameter("lv_ruc_empresa", OracleDbType.NVarchar2, 30)).Value = sRucEmpresa;
            myCMD.Parameters.Add(new OracleParameter("ln_ambiente", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sAmbiente, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("lv_documento", OracleDbType.NVarchar2, 2)).Value = sDocumento;
            myCMD.Parameters.Add(new OracleParameter("lv_establecimiento", OracleDbType.NVarchar2, 3)).Value = sEstablecimiento;
            myCMD.Parameters.Add(new OracleParameter("lv_puntoemision", OracleDbType.NVarchar2, 3)).Value = sPuntoEmision;
            myCMD.Parameters.Add(new OracleParameter("lv_secuencial", OracleDbType.NVarchar2, 9)).Value = sSecuencial;
            myCMD.Parameters.Add(new OracleParameter("lv_razonsocial", OracleDbType.NVarchar2, 60)).Value = sRazonSocial;
            myCMD.Parameters.Add(new OracleParameter("lv_nombrecomercial", OracleDbType.NVarchar2, 60)).Value = sNombreComercial;
            myCMD.Parameters.Add(new OracleParameter("lv_dirmatriz", OracleDbType.NVarchar2, 60)).Value = sDirMatriz;
            myCMD.Parameters.Add(new OracleParameter("ld_fechaemision", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaEmision).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("lv_direstablecimiento", OracleDbType.NVarchar2, 60)).Value = sDirEstablecimiento;
            myCMD.Parameters.Add(new OracleParameter("ln_contribuyenteespecial", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sContribEspecial, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("lv_obligadocontabilidad", OracleDbType.NVarchar2, 2)).Value = sObligadoContabil;
            myCMD.Parameters.Add(new OracleParameter("lv_tipoidentificacionproveedor", OracleDbType.NVarchar2, 2)).Value = sTipoIdenProveedor;
            myCMD.Parameters.Add(new OracleParameter("lv_razonsocialproveedor", OracleDbType.NVarchar2, 180)).Value = sRazonSocialProveedor;
            myCMD.Parameters.Add(new OracleParameter("lv_identificacionproveedor", OracleDbType.NVarchar2, 13)).Value = sIdentProveedor;
            myCMD.Parameters.Add(new OracleParameter("lv_direccionproveedor", OracleDbType.NVarchar2, 200)).Value = sDireccionProveedor;
            myCMD.Parameters.Add(new OracleParameter("ln_totalsinimpuestos", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sTotSinImpuestos, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("ln_totaldescuentos", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sTotDescuentos, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("ln_descuentoadicional", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sDescuentoAdicional, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("ln_coddocreembolso", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sDocReembolso, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("ln_totalcomprobantesreembolso", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sTotalCompReembolso, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("ln_totalbaseimponiblereembolso", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sTotalBaseImpReembolso, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("ln_totalimpuestoreembolso", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sTotalImpuestoReembolso, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("ln_importetotal", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sImporteTot, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("lv_moneda", OracleDbType.NVarchar2, 30)).Value = sMoneda;
            myCMD.Parameters.Add(new OracleParameter("lv_telefono", OracleDbType.NVarchar2, 30)).Value = sTelefono;
            myCMD.Parameters.Add(new OracleParameter("lv_email", OracleDbType.NVarchar2, 800)).Value = sEmail;
            myCMD.Parameters.Add(new OracleParameter("lv_clave_acceso", OracleDbType.NVarchar2, 300)).Value = sClaveAcceso;
            myCMD.Parameters.Add(new OracleParameter("lv_numero_autorizacion", OracleDbType.NVarchar2, 300)).Value = sNroAutoriza;
            myCMD.Parameters.Add(new OracleParameter("lv_mensaje_error", OracleDbType.NVarchar2, 3000)).Value = sMensError;
            myCMD.Parameters.Add(new OracleParameter("lv_enviado_sri", OracleDbType.NVarchar2, 300)).Value = sEnviadoSri;
            myCMD.Parameters.Add(new OracleParameter("ld_fecha_autorizacion", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaAutoriza).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("lv_archivo_xml", OracleDbType.NVarchar2, 300)).Value = sArchivoXml;
            myCMD.Parameters.Add(new OracleParameter("lv_archivo_pdf", OracleDbType.NVarchar2, 300)).Value = sArchivoPdf;
            myCMD.Parameters.Add(new OracleParameter("ln_codigo_cliente", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCodCliente, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("ld_fechavence", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaVence).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("lv_estado", OracleDbType.NVarchar2, 2)).Value = sEstado;
            myCMD.Parameters.Add(new OracleParameter("lv_forma_pago", OracleDbType.NVarchar2, 2)).Value = sFormaPago;
            myCMD.Parameters.Add(new OracleParameter("ln_liquidosin_iva", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sLiqSinIva, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("ln_liquidocon_iva", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sLiqConIva, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("ln_subtotalcon_iva", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sSubTotConIva, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("ln_subtotalsin_iva", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sSubTotSinIva, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("ln_desc_adicionalcon_iva", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sDescAdConIva, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("ln_desc_adicionalsin_iva", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sDescAdSinIva, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("ln_valoriva", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sValorIva, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("ln_valtransporte", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sValTransporte, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("lv_contabilizado", OracleDbType.NVarchar2, 10)).Value = sCotabilizado;
            myCMD.Parameters.Add(new OracleParameter("ln_per_codigo", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sPeriodo, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("ln_tip_doc_codigo", OracleDbType.Decimal)).Value = sTipDocCodigo;
            myCMD.Parameters.Add(new OracleParameter("ln_mon_codigo", OracleDbType.Decimal)).Value = sMonCodigo;
            myCMD.Parameters.Add(new OracleParameter("lv_com_numero", OracleDbType.NVarchar2, 2)).Value = sComNumero;
            myCMD.Parameters.Add(new OracleParameter("ln_codigo_usuario", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("lv_descripcion", OracleDbType.NVarchar2, 120)).Value = sDescripcion;


            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            int TarifaIva = int.Parse(sIvaValor);

            if (r && sError.Trim().Length == 0)
            {
                if (dt != null)// && snumComm.Trim().Length == 0)
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_FACTURACION.P_LIQUIDACION_COMPRA_DET";
                        myCMD.CommandType = CommandType.StoredProcedure;
                        myCMD.Parameters.Add(new OracleParameter("lv_ruc_empresa", OracleDbType.NVarchar2, 20)).Value = sRucEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("ln_ambiente", OracleDbType.Decimal)).Value = sAmbiente;
                        myCMD.Parameters.Add(new OracleParameter("lv_documento", OracleDbType.NVarchar2, 2)).Value = sDocumento;
                        myCMD.Parameters.Add(new OracleParameter("lv_establecimiento", OracleDbType.NVarchar2, 3)).Value = sEstablecimiento;
                        myCMD.Parameters.Add(new OracleParameter("lv_puntoemision", OracleDbType.NVarchar2, 3)).Value = sPuntoEmision;
                        myCMD.Parameters.Add(new OracleParameter("lv_secuencial", OracleDbType.NVarchar2, 10)).Value = sSecuencial;
                        myCMD.Parameters.Add(new OracleParameter("lv_codigoprincipal", OracleDbType.NVarchar2, 30)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["CODIGOPRINCIPAL"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("lv_descripcion", OracleDbType.NVarchar2, 300)).Value = dt.Rows[i]["DESCRIPCION"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("ln_cantidad", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["CANTIDAD"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("ln_precio", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["PRECIO"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("ln_descuento", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["DESCUENTO"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("ln_preciototalsinimpuesto", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(dt.Rows[i]["COSTO"].ToString(), out sDecimal) ? sDecimal : 0);
                        myCMD.Parameters.Add(new OracleParameter("ln_codimpuestoiva", OracleDbType.Decimal)).Value = SCodImpIva;
                        myCMD.Parameters.Add(new OracleParameter("ln_codigoporcentajeiva", OracleDbType.Decimal)).Value = sCodPorcIva;
                        myCMD.Parameters.Add(new OracleParameter("ln_tarifaiva", OracleDbType.Decimal)).Value = dt.Rows[i]["TARIFAIVA"].ToString().Equals("S") ? TarifaIva : 0;
                        myCMD.Parameters.Add(new OracleParameter("ln_baseimponibleiva", OracleDbType.Decimal)).Value = sBaseImpIva;
                        myCMD.Parameters.Add(new OracleParameter("ln_valoriva", OracleDbType.Decimal)).Value = sValIva;
                        myCMD.Parameters.Add(new OracleParameter("ln_codimpuestoice", OracleDbType.Decimal)).Value = sCodImpIce;
                        myCMD.Parameters.Add(new OracleParameter("ln_codigoporcentajeice", OracleDbType.Decimal)).Value = sCodPorcIce;
                        myCMD.Parameters.Add(new OracleParameter("ln_tarifaice", OracleDbType.Decimal)).Value = sTarifIce;
                        myCMD.Parameters.Add(new OracleParameter("ln_baseimponibleice", OracleDbType.Decimal)).Value = sBaseImpIce;
                        myCMD.Parameters.Add(new OracleParameter("ln_valorice", OracleDbType.Decimal)).Value = sValIce;
                        myCMD.Parameters.Add(new OracleParameter("lv_codigoaux", OracleDbType.NVarchar2, 30)).Value = sCodAux;
                        myCMD.Parameters.Add(new OracleParameter("lv_nombre_descadd1", OracleDbType.NVarchar2, 30)).Value = sNomCampoadd1;
                        myCMD.Parameters.Add(new OracleParameter("lv_valor_descadd1", OracleDbType.NVarchar2, 300)).Value = sValCampoadd1;
                        myCMD.Parameters.Add(new OracleParameter("lv_nombre_descadd2", OracleDbType.NVarchar2, 30)).Value = sNomCampoadd2;
                        myCMD.Parameters.Add(new OracleParameter("lv_valor_descadd2", OracleDbType.NVarchar2, 300)).Value = sValCampoadd2;
                        myCMD.Parameters.Add(new OracleParameter("lv_nombre_descadd3", OracleDbType.NVarchar2, 30)).Value = sNomCampoadd3;
                        myCMD.Parameters.Add(new OracleParameter("lv_valor_descadd3", OracleDbType.NVarchar2, 300)).Value = sValCamapoAdd3;


                        paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 300);
                        paramter1.Direction = ParameterDirection.Output;
                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

                        if (!r || sError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }

                if (sAccion.Equals("NUEVO"))
                {
                    if (r && sError.Trim().Length == 0)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_FACTURACION.P_ACTUALIZA_SECUENCIA_LQ";
                        myCMD.CommandType = CommandType.StoredProcedure;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("pn_sucursal", OracleDbType.Decimal)).Value = sSucursal;
                        myCMD.Parameters.Add(new OracleParameter("pn_agencia", OracleDbType.Decimal)).Value = sAgencia;

                        paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 300);
                        paramter1.Direction = ParameterDirection.Output;
                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

                        if (!r || sError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }

                    }

                }

                myTrans.Commit();
            }
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }


        public Boolean p_EliminaFact(string sEmpresa, string sCodigoUsuario, string sSucursal, string sAgencia, string sRucEmpresa, string sAmbiente, string sNroDocumento, string sEstablecimiento,
                                     string sPuntoEmision, string sSecuencial, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_FACTURACION.P_FACT_ELECTRO_CAB_ELI";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_empresa", OracleDbType.Decimal)).Value = sEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_agencia", OracleDbType.Decimal)).Value = sAgencia;
            myCMD.Parameters.Add(new OracleParameter("lv_ruc_empresa", OracleDbType.NVarchar2, 30)).Value = sRucEmpresa;
            myCMD.Parameters.Add(new OracleParameter("ln_ambiente", OracleDbType.Decimal)).Value = sAmbiente;
            myCMD.Parameters.Add(new OracleParameter("lv_documento", OracleDbType.NVarchar2, 3)).Value = sNroDocumento;
            myCMD.Parameters.Add(new OracleParameter("lv_establecimiento", OracleDbType.NVarchar2, 3)).Value = sEstablecimiento;
            myCMD.Parameters.Add(new OracleParameter("lv_puntoemision", OracleDbType.NVarchar2, 3)).Value = sPuntoEmision;
            myCMD.Parameters.Add(new OracleParameter("lv_secuencial", OracleDbType.NVarchar2, 9)).Value = sSecuencial;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminar(myCMD, out sError);
            sError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            if (r && sError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }




        public Boolean p_actualizaSri(string sRucEmpresa, string sCodigoUsuario, string sAmbiente, string sNroDocumento, string sEstablecimiento,
                                     string sPuntoEmision, string sSecuencial, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_FACTURACION.p_actualiza_sri";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("lv_ruc_empresa", OracleDbType.NVarchar2, 30)).Value = sRucEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            myCMD.Parameters.Add(new OracleParameter("ln_ambiente", OracleDbType.Decimal)).Value = sAmbiente;
            myCMD.Parameters.Add(new OracleParameter("lv_documento", OracleDbType.NVarchar2, 3)).Value = sNroDocumento;
            myCMD.Parameters.Add(new OracleParameter("lv_establecimiento", OracleDbType.NVarchar2, 3)).Value = sEstablecimiento;
            myCMD.Parameters.Add(new OracleParameter("lv_puntoemision", OracleDbType.NVarchar2, 3)).Value = sPuntoEmision;
            myCMD.Parameters.Add(new OracleParameter("lv_secuencial", OracleDbType.NVarchar2, 9)).Value = sSecuencial;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            if (r && sError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }

        public Boolean p_actualizaSriNC(string sRucEmpresa, string sCodigoUsuario, string sAmbiente, string sNroDocumento, string sEstablecimiento,
                                     string sPuntoEmision, string sSecuencial, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_FACTURACION.p_actualiza_sri_nc";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("lv_ruc_empresa", OracleDbType.NVarchar2, 30)).Value = sRucEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("ln_ambiente", OracleDbType.Decimal)).Value = sAmbiente;
            myCMD.Parameters.Add(new OracleParameter("lv_documento", OracleDbType.NVarchar2, 3)).Value = sNroDocumento;
            myCMD.Parameters.Add(new OracleParameter("lv_establecimiento", OracleDbType.NVarchar2, 3)).Value = sEstablecimiento;
            myCMD.Parameters.Add(new OracleParameter("lv_puntoemision", OracleDbType.NVarchar2, 3)).Value = sPuntoEmision;
            myCMD.Parameters.Add(new OracleParameter("lv_secuencial", OracleDbType.NVarchar2, 9)).Value = sSecuencial;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            if (r && sError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }

        public Boolean p_actualizaSriLQ(string sRucEmpresa, string sCodigoUsuario, string sAmbiente, string sNroDocumento, string sEstablecimiento,
                             string sPuntoEmision, string sSecuencial, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_FACTURACION.P_ACTUALIZA_SRI_LQ";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("lv_ruc_empresa", OracleDbType.NVarchar2, 30)).Value = sRucEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("ln_ambiente", OracleDbType.Decimal)).Value = sAmbiente;
            myCMD.Parameters.Add(new OracleParameter("lv_documento", OracleDbType.NVarchar2, 3)).Value = sNroDocumento;
            myCMD.Parameters.Add(new OracleParameter("lv_establecimiento", OracleDbType.NVarchar2, 3)).Value = sEstablecimiento;
            myCMD.Parameters.Add(new OracleParameter("lv_puntoemision", OracleDbType.NVarchar2, 3)).Value = sPuntoEmision;
            myCMD.Parameters.Add(new OracleParameter("lv_secuencial", OracleDbType.NVarchar2, 9)).Value = sSecuencial;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            if (r && sError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }

    }
}