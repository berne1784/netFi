using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace CapaDeDatosFacilito
{
    //----Autor: Walter Acevedo
    //----06/07/2018
    public class clsWebServicesFACILITO
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public void ConsumoProductos(string sURLPoductos, string sInstitucion, string sIDGrupo, out DataSet ds, out string sCodigoMensaje, out string sMensaje)
        {
            sCodigoMensaje = "";
            sMensaje = "";
            ds = null;

            string content;
            string Method = "POST";
            string uri = @"" + sURLPoductos + "";

            HttpWebRequest req = WebRequest.Create(uri) as HttpWebRequest;
            req.KeepAlive = false;
            req.Method = Method.ToUpper();

            if (("POST,PUT").Split(',').Contains(Method.ToUpper()))
            {
                content = @"<ListadoProductos xmlns=""http://schemas.datacontract.org/2004/07/SW.SEG.Entidades"">
                                <Institucion>" + sInstitucion + @"</Institucion>
                                <IDGrupo>" + sIDGrupo + @"</IDGrupo>
                            </ListadoProductos>";

                byte[] buffer = Encoding.ASCII.GetBytes(content);
                req.ContentLength = buffer.Length;
                req.ContentType = "text/xml";
                Stream PostData = req.GetRequestStream();
                PostData.Write(buffer, 0, buffer.Length);
                PostData.Close();
            }

            HttpWebResponse resp = req.GetResponse() as HttpWebResponse;

            Encoding enc = System.Text.Encoding.GetEncoding(1252);
            StreamReader loResponseStream = new StreamReader(resp.GetResponseStream(), enc);

            string Response = loResponseStream.ReadToEnd();

            loResponseStream.Close();
            resp.Close();
            var sDatosProductos = new JavaScriptSerializer().Deserialize<Cabecera>(Response);

            sCodigoMensaje = sDatosProductos.Respuesta.Codigo;
            sMensaje = sDatosProductos.Respuesta.Mensaje;

            DataTable dtProductos = new DataTable("Productos");

            dtProductos.Columns.Add("ID");
            dtProductos.Columns.Add("Servicio");
            dtProductos.Columns.Add("Proveedor");
            dtProductos.Columns.Add("Producto");
            dtProductos.Columns.Add("Nombre");
            dtProductos.Columns.Add("IDAuxiliar");
            dtProductos.Columns.Add("TipoTrxConsulta");
            dtProductos.Columns.Add("TipoTrxPago");
            dtProductos.Columns.Add("TipoTrxReverso");
            dtProductos.Columns.Add("TipoTrxAux");
            dtProductos.Columns.Add("ComisionxRubros");
            dtProductos.Columns.Add("TituloReferencia");
            dtProductos.Columns.Add("TipoDatoReferencia");
            dtProductos.Columns.Add("LongitudReferencia");
            dtProductos.Columns.Add("TipoPago");
            dtProductos.Columns.Add("ConsultaAuxiliar");
            dtProductos.Columns.Add("InfoAdd");
            dtProductos.Columns.Add("UrlImagen");
            dtProductos.Columns.Add("TipoControl");

            if (sCodigoMensaje == "000")
            {
                for (int i = 0; i < sDatosProductos.Productos.Length; i++)
                {

                }
            }
        }

        public void sConsultaPagoReverso(string sTraceSW, string sTokenData, string sXML_ADD, string sXML_DATA, int sAbaAdquiriente, string sCodigo_Autorizacion,
                                         string sCodigo_Terminal, int sCodigo_Transaccion, string sDato_Factura, string sDatos_Transaccion_Original,
                                         string sFecha_Hora_Switch, string sFecha_Transaccion, string sHora_Transccion, decimal sImpuestos, byte sIndicador_Reverso,
                                         short sMoneda, string sNombres, string sNumero_Contrato, string sNumero_Factura, int sOperador, string sProducto,
                                         string sReferencia, string sSbd_Password, string sSbd_Usuario, int sSecuencia_Adquiriente, int sSecuencia_Switch,
                                         string sSeguridad, byte sServicio_Bancario, decimal sValorPagado, decimal sValorSubtotal, decimal sValorTotal, string sTipoTrama,
                                         int sTimeOUT, int sCodigoTransaccionRev,

                                         out string sCEDULARUC, out string sCODIGO_AUTORIZACION, out string sCODIGO_RESULTADO, out string sCOD_PAGO, out decimal COMISION,
                                         out string sDIRECCION, out string sFECHA_COMPENSACION, out string sFECHA_TRANSACCION, out string sFECHORA_SWITCH, out string sHORA_TRANSACCION,
                                         out string sMENSAJE, out string sNOMBRE, out string sPRODUCTO, out string sSECUENCIA_ADQUIRENTE, out string sSECUENCIA_SWITCH, out string sTERMINAL,
                                         out string sTYPE_TRN, out decimal VALOR_TOTAL, out string sXML_ADD_OUT, out string sXML_DATA_OUT, out string sXML_FACT, out string sXML_REPLY_CONSULTA,
                                         out string XML_REPLY_PAGOS, out string sExeptionWS)
        {
            sCEDULARUC = ""; sCODIGO_AUTORIZACION = ""; sCODIGO_RESULTADO = ""; sCOD_PAGO = ""; COMISION = 0;
            sDIRECCION = ""; sFECHA_COMPENSACION = ""; sFECHA_TRANSACCION = ""; sFECHORA_SWITCH = ""; sHORA_TRANSACCION = "";
            sMENSAJE = ""; sNOMBRE = ""; sPRODUCTO = ""; sSECUENCIA_ADQUIRENTE = ""; sSECUENCIA_SWITCH = ""; sTERMINAL = "";
            sTYPE_TRN = ""; VALOR_TOTAL = 0; sXML_ADD_OUT = ""; sXML_DATA_OUT = ""; sXML_FACT = ""; sXML_REPLY_CONSULTA = "";
            XML_REPLY_PAGOS = ""; sExeptionWS = "";

            var tokenSource2 = new CancellationTokenSource();
            CancellationToken ct = tokenSource2.Token;

            ServiceConsultaPagoReverso.Service1Client WS = new ServiceConsultaPagoReverso.Service1Client();
            ServiceConsultaPagoReverso.Request_Structure_SBD sRequestStructura = new ServiceConsultaPagoReverso.Request_Structure_SBD();
            ServiceConsultaPagoReverso.Reply_Structure_SBD sReplyStructure = new ServiceConsultaPagoReverso.Reply_Structure_SBD();

            try
            {
                sRequestStructura.TRACE_SW = sTraceSW;
                sRequestStructura.TokenData = sTokenData;
                sRequestStructura.XML_ADD = sXML_ADD;
                sRequestStructura.XML_DATA = sXML_DATA;
                sRequestStructura.aba_adquirente = sAbaAdquiriente;
                sRequestStructura.codigo_autorizacion = sCodigo_Autorizacion;
                sRequestStructura.codigo_terminal = sCodigo_Terminal;
                sRequestStructura.codigo_transaccion = sCodigo_Transaccion;
                sRequestStructura.dato_factura = sDato_Factura;
                sRequestStructura.datos_transaccion_original = sDatos_Transaccion_Original;
                sRequestStructura.fecha_hora_switch = sFecha_Hora_Switch;
                sRequestStructura.fecha_transaccion = sFecha_Transaccion;
                sRequestStructura.hora_transaccion = sHora_Transccion;
                sRequestStructura.impuestos = sImpuestos;
                sRequestStructura.indicador_reverso = sIndicador_Reverso;
                sRequestStructura.moneda = sMoneda;
                sRequestStructura.nombres = sNombres;
                sRequestStructura.numero_contrato = sNumero_Contrato;
                sRequestStructura.numero_factura = sNumero_Factura;
                sRequestStructura.operador = sOperador;
                sRequestStructura.producto = sProducto;
                sRequestStructura.referencia = sReferencia;
                sRequestStructura.sbd_password = sSbd_Password;
                sRequestStructura.sbd_usuario = sSbd_Usuario;
                sRequestStructura.secuencia_adquirente = sSecuencia_Adquiriente;
                sRequestStructura.secuencia_switch = sSecuencia_Switch;
                sRequestStructura.seguridad = sSeguridad;
                sRequestStructura.servicio_bancario = sServicio_Bancario;
                sRequestStructura.valor_pagado = sValorPagado;
                sRequestStructura.valor_subtotal = sValorSubtotal;
                sRequestStructura.valor_total = sValorTotal;

                if (sTipoTrama == "C")//--SOLO CUANDO ES UNA CONSULTA
                {
                    sReplyStructure = WS.ExecuteWebServiceSolution(sRequestStructura);

                    sCEDULARUC = sReplyStructure.CEDULARUC;
                    sCODIGO_AUTORIZACION = sReplyStructure.CODIGO_AUTORIZACION;
                    sCODIGO_RESULTADO = sReplyStructure.CODIGO_RESULTADO;
                    sCOD_PAGO = sReplyStructure.COD_PAGO;
                    COMISION = sReplyStructure.COMISION;
                    sDIRECCION = sReplyStructure.DIRECCION;
                    sFECHA_COMPENSACION = sReplyStructure.FECHA_COMPENSACION;
                    sFECHA_TRANSACCION = sReplyStructure.FECHA_TRANSACCION;
                    sFECHORA_SWITCH = sReplyStructure.FECHORA_SWITCH;
                    sHORA_TRANSACCION = sReplyStructure.HORA_TRANSACCION;
                    sMENSAJE = sReplyStructure.MENSAJE;
                    sNOMBRE = sReplyStructure.NOMBRE;
                    sPRODUCTO = sReplyStructure.PRODUCTO;
                    sSECUENCIA_ADQUIRENTE = sReplyStructure.SECUENCIA_ADQUIRENTE;
                    sSECUENCIA_SWITCH = sReplyStructure.SECUENCIA_SWITCH;
                    sTERMINAL = sReplyStructure.TERMINAL;
                    sTYPE_TRN = sReplyStructure.TYPE_TRN;
                    VALOR_TOTAL = sReplyStructure.VALOR_TOTAL;
                    sXML_ADD_OUT = sReplyStructure.XML_ADD;
                    sXML_DATA_OUT = sReplyStructure.XML_DATA;
                    sXML_FACT = sReplyStructure.XML_FACT;
                    sXML_REPLY_CONSULTA = sReplyStructure.XML_REPLY_CONSULTA;
                    XML_REPLY_PAGOS = sReplyStructure.XML_REPLY_PAGOS;
                }

                if (sTipoTrama == "P")
                {
                    try
                    {
                        log.Info("|P1E:CODIGO: " + sCODIGO_RESULTADO + " |MENSAJE: " + sMENSAJE + " |SECUENCIA: " + sSecuencia_Adquiriente + "|");
                        var task = Task.Run(() => WS.ExecuteWebServiceSolutionAsync(sRequestStructura), ct);
                        if (task.Wait(TimeSpan.FromSeconds(sTimeOUT)))
                        {
                            sCEDULARUC = task.Result.CEDULARUC;
                            sCODIGO_AUTORIZACION = task.Result.CODIGO_AUTORIZACION;
                            sCODIGO_RESULTADO = task.Result.CODIGO_RESULTADO;
                            sCOD_PAGO = task.Result.COD_PAGO;
                            COMISION = task.Result.COMISION;
                            sDIRECCION = task.Result.DIRECCION;
                            sFECHA_COMPENSACION = task.Result.FECHA_COMPENSACION;
                            sFECHA_TRANSACCION = task.Result.FECHA_TRANSACCION;
                            sFECHORA_SWITCH = task.Result.FECHORA_SWITCH;
                            sHORA_TRANSACCION = task.Result.HORA_TRANSACCION;
                            sMENSAJE = task.Result.MENSAJE;
                            sNOMBRE = task.Result.NOMBRE;
                            sPRODUCTO = task.Result.PRODUCTO;
                            sSECUENCIA_ADQUIRENTE = task.Result.SECUENCIA_ADQUIRENTE;
                            sSECUENCIA_SWITCH = task.Result.SECUENCIA_SWITCH;
                            sTERMINAL = task.Result.TERMINAL;
                            sTYPE_TRN = task.Result.TYPE_TRN;
                            VALOR_TOTAL = task.Result.VALOR_TOTAL;
                            sXML_ADD_OUT = task.Result.XML_ADD;
                            sXML_DATA_OUT = task.Result.XML_DATA;
                            sXML_FACT = task.Result.XML_FACT;
                            sXML_REPLY_CONSULTA = task.Result.XML_REPLY_CONSULTA;
                            XML_REPLY_PAGOS = task.Result.XML_REPLY_PAGOS;

                            //--- 091 Autorizador OFFLINE
                            //--- 093 Timeout
                            //--- 096 Error interno
                            log.Info("|P1S:CODIGO: " + sCODIGO_RESULTADO + " |MENSAJE: " + sMENSAJE + " |SECUENCIA: " + sSecuencia_Adquiriente + "|");
                            if (sCODIGO_RESULTADO == "091" || sCODIGO_RESULTADO == "093" || sCODIGO_RESULTADO == "096")
                            {
                                ConfirmacionPagoPruebas(sSecuencia_Adquiriente.ToString(), sFecha_Transaccion, sReferencia, sProducto, sCodigo_Transaccion.ToString(), sCodigo_Terminal,

                                                        out sCEDULARUC, out sCODIGO_AUTORIZACION, out sCODIGO_RESULTADO, out sCOD_PAGO,
                                                        out COMISION, out sDIRECCION, out sFECHA_COMPENSACION, out sFECHA_TRANSACCION,
                                                        out sFECHORA_SWITCH, out sHORA_TRANSACCION, out sMENSAJE, out sNOMBRE, out sPRODUCTO,
                                                        out sSECUENCIA_ADQUIRENTE, out sSECUENCIA_SWITCH, out sTERMINAL, out sTYPE_TRN, out VALOR_TOTAL,
                                                        out sXML_ADD_OUT, out sXML_DATA_OUT, out sXML_FACT, out sXML_REPLY_CONSULTA, out XML_REPLY_PAGOS, out sExeptionWS);
                                log.Info("|PC:CODIGO: " + sCODIGO_RESULTADO + " |MENSAJE: " + sMENSAJE + " |SECUENCIA: " + sSecuencia_Adquiriente + "|");
                                if (sCODIGO_RESULTADO == "000")
                                {
                                    return;
                                }
                                else
                                {
                                    if (sCODIGO_RESULTADO == "063")//--PAGO EN PROCESO
                                    {
                                        ConfirmacionPagoPruebas(sSecuencia_Adquiriente.ToString(), sFecha_Transaccion, sReferencia, sProducto, sCodigo_Transaccion.ToString(), sCodigo_Terminal,

                                                                out sCEDULARUC, out sCODIGO_AUTORIZACION, out sCODIGO_RESULTADO, out sCOD_PAGO,
                                                                out COMISION, out sDIRECCION, out sFECHA_COMPENSACION, out sFECHA_TRANSACCION,
                                                                out sFECHORA_SWITCH, out sHORA_TRANSACCION, out sMENSAJE, out sNOMBRE, out sPRODUCTO,
                                                                out sSECUENCIA_ADQUIRENTE, out sSECUENCIA_SWITCH, out sTERMINAL, out sTYPE_TRN, out VALOR_TOTAL,
                                                                out sXML_ADD_OUT, out sXML_DATA_OUT, out sXML_FACT, out sXML_REPLY_CONSULTA, out XML_REPLY_PAGOS, out sExeptionWS);

                                        if (sCODIGO_RESULTADO == "000")
                                        {
                                            return;
                                        }
                                        else
                                        {
                                            if (sCODIGO_RESULTADO == "063")
                                            {
                                                if (sCodigoTransaccionRev.ToString().Length != 0)//---Cuando existe el codigo de reverso debido a que no todos los productos se pueden hacer el revserso.
                                                {
                                                    //--Reverso---
                                                    sRequestStructura.TRACE_SW = sTraceSW;
                                                    sRequestStructura.TokenData = sTokenData;
                                                    sRequestStructura.XML_ADD = sXML_ADD;
                                                    sRequestStructura.XML_DATA = sXML_DATA;
                                                    sRequestStructura.aba_adquirente = sAbaAdquiriente;
                                                    sRequestStructura.codigo_autorizacion = sCodigo_Autorizacion;
                                                    sRequestStructura.codigo_terminal = sCodigo_Terminal;
                                                    sRequestStructura.codigo_transaccion = sCodigoTransaccionRev;
                                                    sRequestStructura.dato_factura = sDato_Factura;
                                                    sRequestStructura.datos_transaccion_original = sDatos_Transaccion_Original;
                                                    sRequestStructura.fecha_hora_switch = sFecha_Hora_Switch;
                                                    sRequestStructura.fecha_transaccion = sFecha_Transaccion;
                                                    sRequestStructura.hora_transaccion = sHora_Transccion;
                                                    sRequestStructura.impuestos = sImpuestos;
                                                    sRequestStructura.indicador_reverso = 7;//--reverso automatico
                                                    sRequestStructura.moneda = sMoneda;
                                                    sRequestStructura.nombres = sNombres;
                                                    sRequestStructura.numero_contrato = sNumero_Contrato;
                                                    sRequestStructura.numero_factura = sNumero_Factura;
                                                    sRequestStructura.operador = sOperador;
                                                    sRequestStructura.producto = sProducto;
                                                    sRequestStructura.referencia = sReferencia;
                                                    sRequestStructura.sbd_password = sSbd_Password;
                                                    sRequestStructura.sbd_usuario = sSbd_Usuario;
                                                    sRequestStructura.secuencia_adquirente = sSecuencia_Adquiriente;
                                                    sRequestStructura.secuencia_switch = sSecuencia_Switch;
                                                    sRequestStructura.seguridad = sSeguridad;
                                                    sRequestStructura.servicio_bancario = sServicio_Bancario;
                                                    sRequestStructura.valor_pagado = sValorPagado;
                                                    sRequestStructura.valor_subtotal = sValorSubtotal;
                                                    sRequestStructura.valor_total = sValorTotal;

                                                    var tokenSourceR1 = new CancellationTokenSource();
                                                    CancellationToken ctR1 = tokenSourceR1.Token;

                                                    try
                                                    {
                                                        var taskRev = Task.Run(() => WS.ExecuteWebServiceSolutionAsync(sRequestStructura), ctR1);
                                                        if (taskRev.Wait(TimeSpan.FromSeconds(sTimeOUT)))
                                                        {
                                                            sCEDULARUC = taskRev.Result.CEDULARUC;
                                                            sCODIGO_AUTORIZACION = taskRev.Result.CODIGO_AUTORIZACION;
                                                            sCODIGO_RESULTADO = taskRev.Result.CODIGO_RESULTADO;
                                                            sCOD_PAGO = taskRev.Result.COD_PAGO;
                                                            COMISION = taskRev.Result.COMISION;
                                                            sDIRECCION = taskRev.Result.DIRECCION;
                                                            sFECHA_COMPENSACION = taskRev.Result.FECHA_COMPENSACION;
                                                            sFECHA_TRANSACCION = taskRev.Result.FECHA_TRANSACCION;
                                                            sFECHORA_SWITCH = taskRev.Result.FECHORA_SWITCH;
                                                            sHORA_TRANSACCION = taskRev.Result.HORA_TRANSACCION;
                                                            sMENSAJE = taskRev.Result.MENSAJE;
                                                            sNOMBRE = taskRev.Result.NOMBRE;
                                                            sPRODUCTO = taskRev.Result.PRODUCTO;
                                                            sSECUENCIA_ADQUIRENTE = taskRev.Result.SECUENCIA_ADQUIRENTE;
                                                            sSECUENCIA_SWITCH = taskRev.Result.SECUENCIA_SWITCH;
                                                            sTERMINAL = taskRev.Result.TERMINAL;
                                                            sTYPE_TRN = taskRev.Result.TYPE_TRN;
                                                            VALOR_TOTAL = taskRev.Result.VALOR_TOTAL;
                                                            sXML_ADD_OUT = taskRev.Result.XML_ADD;
                                                            sXML_DATA_OUT = taskRev.Result.XML_DATA;
                                                            sXML_FACT = taskRev.Result.XML_FACT;
                                                            sXML_REPLY_CONSULTA = taskRev.Result.XML_REPLY_CONSULTA;
                                                            XML_REPLY_PAGOS = taskRev.Result.XML_REPLY_PAGOS;

                                                            sCODIGO_RESULTADO = sCODIGO_RESULTADO + "999";
                                                            sMENSAJE = sMENSAJE + "<br>" + "1 Reverso Automatico. Por favor realice la consulta...";
                                                        }
                                                        else
                                                        {
                                                            tokenSourceR1.Cancel();

                                                            if (ctR1.IsCancellationRequested)
                                                                throw new TaskCanceledException(taskRev);
                                                        }
                                                    }
                                                    catch (TaskCanceledException ex)
                                                    {
                                                        return;
                                                    }

                                                }
                                                else
                                                    return;

                                            }
                                            else
                                                return;
                                        }
                                    }
                                    else
                                    {
                                        if (sCODIGO_RESULTADO == "091" || sCODIGO_RESULTADO == "093" || sCODIGO_RESULTADO == "096")
                                        {
                                            if (sCodigoTransaccionRev.ToString().Length != 0)//---Cuando existe el codigo de reverso debido a que no todos los productos se pueden hacer el revserso.
                                            {
                                                //--Reverso---
                                                sRequestStructura.TRACE_SW = sTraceSW;
                                                sRequestStructura.TokenData = sTokenData;
                                                sRequestStructura.XML_ADD = sXML_ADD;
                                                sRequestStructura.XML_DATA = sXML_DATA;
                                                sRequestStructura.aba_adquirente = sAbaAdquiriente;
                                                sRequestStructura.codigo_autorizacion = sCodigo_Autorizacion;
                                                sRequestStructura.codigo_terminal = sCodigo_Terminal;
                                                sRequestStructura.codigo_transaccion = sCodigoTransaccionRev;
                                                sRequestStructura.dato_factura = sDato_Factura;
                                                sRequestStructura.datos_transaccion_original = sDatos_Transaccion_Original;
                                                sRequestStructura.fecha_hora_switch = sFecha_Hora_Switch;
                                                sRequestStructura.fecha_transaccion = sFecha_Transaccion;
                                                sRequestStructura.hora_transaccion = sHora_Transccion;
                                                sRequestStructura.impuestos = sImpuestos;
                                                sRequestStructura.indicador_reverso = 7;//--reverso automatico
                                                sRequestStructura.moneda = sMoneda;
                                                sRequestStructura.nombres = sNombres;
                                                sRequestStructura.numero_contrato = sNumero_Contrato;
                                                sRequestStructura.numero_factura = sNumero_Factura;
                                                sRequestStructura.operador = sOperador;
                                                sRequestStructura.producto = sProducto;
                                                sRequestStructura.referencia = sReferencia;
                                                sRequestStructura.sbd_password = sSbd_Password;
                                                sRequestStructura.sbd_usuario = sSbd_Usuario;
                                                sRequestStructura.secuencia_adquirente = sSecuencia_Adquiriente;
                                                sRequestStructura.secuencia_switch = sSecuencia_Switch;
                                                sRequestStructura.seguridad = sSeguridad;
                                                sRequestStructura.servicio_bancario = sServicio_Bancario;
                                                sRequestStructura.valor_pagado = sValorPagado;
                                                sRequestStructura.valor_subtotal = sValorSubtotal;
                                                sRequestStructura.valor_total = sValorTotal;

                                                var tokenSourceR2 = new CancellationTokenSource();
                                                CancellationToken ctR2 = tokenSourceR2.Token;

                                                try
                                                {
                                                    var taskR2 = Task.Run(() => WS.ExecuteWebServiceSolutionAsync(sRequestStructura), ctR2);
                                                    if (taskR2.Wait(TimeSpan.FromSeconds(sTimeOUT)))
                                                    {
                                                        sCEDULARUC = taskR2.Result.CEDULARUC;
                                                        sCODIGO_AUTORIZACION = taskR2.Result.CODIGO_AUTORIZACION;
                                                        sCODIGO_RESULTADO = taskR2.Result.CODIGO_RESULTADO;
                                                        sCOD_PAGO = taskR2.Result.COD_PAGO;
                                                        COMISION = taskR2.Result.COMISION;
                                                        sDIRECCION = taskR2.Result.DIRECCION;
                                                        sFECHA_COMPENSACION = taskR2.Result.FECHA_COMPENSACION;
                                                        sFECHA_TRANSACCION = taskR2.Result.FECHA_TRANSACCION;
                                                        sFECHORA_SWITCH = taskR2.Result.FECHORA_SWITCH;
                                                        sHORA_TRANSACCION = taskR2.Result.HORA_TRANSACCION;
                                                        sMENSAJE = taskR2.Result.MENSAJE;
                                                        sNOMBRE = taskR2.Result.NOMBRE;
                                                        sPRODUCTO = taskR2.Result.PRODUCTO;
                                                        sSECUENCIA_ADQUIRENTE = taskR2.Result.SECUENCIA_ADQUIRENTE;
                                                        sSECUENCIA_SWITCH = taskR2.Result.SECUENCIA_SWITCH;
                                                        sTERMINAL = taskR2.Result.TERMINAL;
                                                        sTYPE_TRN = taskR2.Result.TYPE_TRN;
                                                        VALOR_TOTAL = taskR2.Result.VALOR_TOTAL;
                                                        sXML_ADD_OUT = taskR2.Result.XML_ADD;
                                                        sXML_DATA_OUT = taskR2.Result.XML_DATA;
                                                        sXML_FACT = taskR2.Result.XML_FACT;
                                                        sXML_REPLY_CONSULTA = taskR2.Result.XML_REPLY_CONSULTA;
                                                        XML_REPLY_PAGOS = taskR2.Result.XML_REPLY_PAGOS;

                                                        sCODIGO_RESULTADO = sCODIGO_RESULTADO + "99";
                                                        sMENSAJE = sMENSAJE + "<br>" + "Reverso Automatico. Por favor realice la consulta...";
                                                    }
                                                    else
                                                    {
                                                        tokenSourceR2.Cancel();

                                                        if (ctR2.IsCancellationRequested)
                                                            throw new TaskCanceledException(taskR2);
                                                    }
                                                }
                                                catch (TaskCanceledException ex)
                                                {
                                                    return;
                                                }

                                            }
                                            else
                                                return;
                                        }
                                        else
                                            return;
                                    }
                                }
                            }
                            else
                                return;
                        }
                        else
                        {
                            tokenSource2.Cancel();

                            if (ct.IsCancellationRequested)
                                throw new TaskCanceledException(task);
                        }
                    }
                    catch (TaskCanceledException ex)
                    {
                        log.Info("|TIME OUT E:" + ex + " |REFERENCIA: " + sReferencia + " |PRODUCTO: " + sProducto +" |TRANSACCION: " + sCodigo_Transaccion.ToString() + " |SECUENCIA: " + sSecuencia_Adquiriente.ToString() + "|");
                        ConfirmacionPagoPruebas(sSecuencia_Adquiriente.ToString(), sFecha_Transaccion, sReferencia, sProducto, sCodigo_Transaccion.ToString(), sCodigo_Terminal,

                                out sCEDULARUC, out sCODIGO_AUTORIZACION, out sCODIGO_RESULTADO, out sCOD_PAGO,
                                out COMISION, out sDIRECCION, out sFECHA_COMPENSACION, out sFECHA_TRANSACCION,
                                out sFECHORA_SWITCH, out sHORA_TRANSACCION, out sMENSAJE, out sNOMBRE, out sPRODUCTO,
                                out sSECUENCIA_ADQUIRENTE, out sSECUENCIA_SWITCH, out sTERMINAL, out sTYPE_TRN, out VALOR_TOTAL,
                                out sXML_ADD_OUT, out sXML_DATA_OUT, out sXML_FACT, out sXML_REPLY_CONSULTA, out XML_REPLY_PAGOS, out sExeptionWS);
                        log.Info("|TIME OUT S: CODIGO: " + sCODIGO_RESULTADO + " |MENSAJE: " + sMENSAJE + " |SECUENCIA: " + sSecuencia_Adquiriente + "|");
                        if (sCODIGO_RESULTADO == "000")
                            return;
                        else
                        {
                            if (sCODIGO_RESULTADO == "063")//--PAGO EN PROCESO
                            {
                                ConfirmacionPagoPruebas(sSecuencia_Adquiriente.ToString(), sFecha_Transaccion, sReferencia, sProducto, sCodigo_Transaccion.ToString(), sCodigo_Terminal,

                                                out sCEDULARUC, out sCODIGO_AUTORIZACION, out sCODIGO_RESULTADO, out sCOD_PAGO,
                                                out COMISION, out sDIRECCION, out sFECHA_COMPENSACION, out sFECHA_TRANSACCION,
                                                out sFECHORA_SWITCH, out sHORA_TRANSACCION, out sMENSAJE, out sNOMBRE, out sPRODUCTO,
                                                out sSECUENCIA_ADQUIRENTE, out sSECUENCIA_SWITCH, out sTERMINAL, out sTYPE_TRN, out VALOR_TOTAL,
                                                out sXML_ADD_OUT, out sXML_DATA_OUT, out sXML_FACT, out sXML_REPLY_CONSULTA, out XML_REPLY_PAGOS, out sExeptionWS);

                                if (sCODIGO_RESULTADO == "000")
                                    return;
                                else
                                {
                                    if (sCODIGO_RESULTADO == "063")
                                    {
                                        if (sCodigoTransaccionRev.ToString().Length != 0)//---Cuando existe el codigo de reverso debido a que no todos los productos se pueden hacer el revserso.
                                        {
                                            //--Reverso---
                                            sRequestStructura.TRACE_SW = sTraceSW;
                                            sRequestStructura.TokenData = sTokenData;
                                            sRequestStructura.XML_ADD = sXML_ADD;
                                            sRequestStructura.XML_DATA = sXML_DATA;
                                            sRequestStructura.aba_adquirente = sAbaAdquiriente;
                                            sRequestStructura.codigo_autorizacion = sCodigo_Autorizacion;
                                            sRequestStructura.codigo_terminal = sCodigo_Terminal;
                                            sRequestStructura.codigo_transaccion = sCodigoTransaccionRev;
                                            sRequestStructura.dato_factura = sDato_Factura;
                                            sRequestStructura.datos_transaccion_original = sDatos_Transaccion_Original;
                                            sRequestStructura.fecha_hora_switch = sFecha_Hora_Switch;
                                            sRequestStructura.fecha_transaccion = sFecha_Transaccion;
                                            sRequestStructura.hora_transaccion = sHora_Transccion;
                                            sRequestStructura.impuestos = sImpuestos;
                                            sRequestStructura.indicador_reverso = 7;//--reverso automatico
                                            sRequestStructura.moneda = sMoneda;
                                            sRequestStructura.nombres = sNombres;
                                            sRequestStructura.numero_contrato = sNumero_Contrato;
                                            sRequestStructura.numero_factura = sNumero_Factura;
                                            sRequestStructura.operador = sOperador;
                                            sRequestStructura.producto = sProducto;
                                            sRequestStructura.referencia = sReferencia;
                                            sRequestStructura.sbd_password = sSbd_Password;
                                            sRequestStructura.sbd_usuario = sSbd_Usuario;
                                            sRequestStructura.secuencia_adquirente = sSecuencia_Adquiriente;
                                            sRequestStructura.secuencia_switch = sSecuencia_Switch;
                                            sRequestStructura.seguridad = sSeguridad;
                                            sRequestStructura.servicio_bancario = sServicio_Bancario;
                                            sRequestStructura.valor_pagado = sValorPagado;
                                            sRequestStructura.valor_subtotal = sValorSubtotal;
                                            sRequestStructura.valor_total = sValorTotal;

                                            var tokenSourceR3 = new CancellationTokenSource();
                                            CancellationToken ctR3 = tokenSourceR3.Token;

                                            try
                                            {
                                                var taskR3 = Task.Run(() => WS.ExecuteWebServiceSolutionAsync(sRequestStructura), ctR3);
                                                if (taskR3.Wait(TimeSpan.FromSeconds(sTimeOUT)))
                                                {
                                                    sCEDULARUC = taskR3.Result.CEDULARUC;
                                                    sCODIGO_AUTORIZACION = taskR3.Result.CODIGO_AUTORIZACION;
                                                    sCODIGO_RESULTADO = taskR3.Result.CODIGO_RESULTADO;
                                                    sCOD_PAGO = taskR3.Result.COD_PAGO;
                                                    COMISION = taskR3.Result.COMISION;
                                                    sDIRECCION = taskR3.Result.DIRECCION;
                                                    sFECHA_COMPENSACION = taskR3.Result.FECHA_COMPENSACION;
                                                    sFECHA_TRANSACCION = taskR3.Result.FECHA_TRANSACCION;
                                                    sFECHORA_SWITCH = taskR3.Result.FECHORA_SWITCH;
                                                    sHORA_TRANSACCION = taskR3.Result.HORA_TRANSACCION;
                                                    sMENSAJE = taskR3.Result.MENSAJE;
                                                    sNOMBRE = taskR3.Result.NOMBRE;
                                                    sPRODUCTO = taskR3.Result.PRODUCTO;
                                                    sSECUENCIA_ADQUIRENTE = taskR3.Result.SECUENCIA_ADQUIRENTE;
                                                    sSECUENCIA_SWITCH = taskR3.Result.SECUENCIA_SWITCH;
                                                    sTERMINAL = taskR3.Result.TERMINAL;
                                                    sTYPE_TRN = taskR3.Result.TYPE_TRN;
                                                    VALOR_TOTAL = taskR3.Result.VALOR_TOTAL;
                                                    sXML_ADD_OUT = taskR3.Result.XML_ADD;
                                                    sXML_DATA_OUT = taskR3.Result.XML_DATA;
                                                    sXML_FACT = taskR3.Result.XML_FACT;
                                                    sXML_REPLY_CONSULTA = taskR3.Result.XML_REPLY_CONSULTA;
                                                    XML_REPLY_PAGOS = taskR3.Result.XML_REPLY_PAGOS;

                                                    sCODIGO_RESULTADO = sCODIGO_RESULTADO + "999";
                                                    sMENSAJE = sMENSAJE + "<br>" + "3 Reverso Automatico. Por favor realice la consulta...";
                                                }
                                                else
                                                {
                                                    tokenSourceR3.Cancel();

                                                    if (ctR3.IsCancellationRequested)
                                                        throw new TaskCanceledException(taskR3);
                                                }
                                            }
                                            catch (TaskCanceledException ex1)
                                            {
                                                return;
                                            }
                                        }
                                        else
                                            return;

                                    }
                                    else
                                        return;
                                }
                            }
                            else
                            {
                                if (sCODIGO_RESULTADO == "091" || sCODIGO_RESULTADO == "093" || sCODIGO_RESULTADO == "096")
                                {
                                    if (sCodigoTransaccionRev.ToString().Length != 0)//---Cuando existe el codigo de reverso debido a que no todos los productos se pueden hacer el revserso.
                                    {
                                        //--Reverso---
                                        sRequestStructura.TRACE_SW = sTraceSW;
                                        sRequestStructura.TokenData = sTokenData;
                                        sRequestStructura.XML_ADD = sXML_ADD;
                                        sRequestStructura.XML_DATA = sXML_DATA;
                                        sRequestStructura.aba_adquirente = sAbaAdquiriente;
                                        sRequestStructura.codigo_autorizacion = sCodigo_Autorizacion;
                                        sRequestStructura.codigo_terminal = sCodigo_Terminal;
                                        sRequestStructura.codigo_transaccion = sCodigoTransaccionRev;
                                        sRequestStructura.dato_factura = sDato_Factura;
                                        sRequestStructura.datos_transaccion_original = sDatos_Transaccion_Original;
                                        sRequestStructura.fecha_hora_switch = sFecha_Hora_Switch;
                                        sRequestStructura.fecha_transaccion = sFecha_Transaccion;
                                        sRequestStructura.hora_transaccion = sHora_Transccion;
                                        sRequestStructura.impuestos = sImpuestos;
                                        sRequestStructura.indicador_reverso = 7;//--reverso automatico
                                        sRequestStructura.moneda = sMoneda;
                                        sRequestStructura.nombres = sNombres;
                                        sRequestStructura.numero_contrato = sNumero_Contrato;
                                        sRequestStructura.numero_factura = sNumero_Factura;
                                        sRequestStructura.operador = sOperador;
                                        sRequestStructura.producto = sProducto;
                                        sRequestStructura.referencia = sReferencia;
                                        sRequestStructura.sbd_password = sSbd_Password;
                                        sRequestStructura.sbd_usuario = sSbd_Usuario;
                                        sRequestStructura.secuencia_adquirente = sSecuencia_Adquiriente;
                                        sRequestStructura.secuencia_switch = sSecuencia_Switch;
                                        sRequestStructura.seguridad = sSeguridad;
                                        sRequestStructura.servicio_bancario = sServicio_Bancario;
                                        sRequestStructura.valor_pagado = sValorPagado;
                                        sRequestStructura.valor_subtotal = sValorSubtotal;
                                        sRequestStructura.valor_total = sValorTotal;

                                        var tokenSourceR4 = new CancellationTokenSource();
                                        CancellationToken ctR4 = tokenSourceR4.Token;

                                        try
                                        {
                                            var taskR4 = Task.Run(() => WS.ExecuteWebServiceSolutionAsync(sRequestStructura), ctR4);
                                            if (taskR4.Wait(TimeSpan.FromSeconds(sTimeOUT)))
                                            {
                                                sCEDULARUC = taskR4.Result.CEDULARUC;
                                                sCODIGO_AUTORIZACION = taskR4.Result.CODIGO_AUTORIZACION;
                                                sCODIGO_RESULTADO = taskR4.Result.CODIGO_RESULTADO;
                                                sCOD_PAGO = taskR4.Result.COD_PAGO;
                                                COMISION = taskR4.Result.COMISION;
                                                sDIRECCION = taskR4.Result.DIRECCION;
                                                sFECHA_COMPENSACION = taskR4.Result.FECHA_COMPENSACION;
                                                sFECHA_TRANSACCION = taskR4.Result.FECHA_TRANSACCION;
                                                sFECHORA_SWITCH = taskR4.Result.FECHORA_SWITCH;
                                                sHORA_TRANSACCION = taskR4.Result.HORA_TRANSACCION;
                                                sMENSAJE = taskR4.Result.MENSAJE;
                                                sNOMBRE = taskR4.Result.NOMBRE;
                                                sPRODUCTO = taskR4.Result.PRODUCTO;
                                                sSECUENCIA_ADQUIRENTE = taskR4.Result.SECUENCIA_ADQUIRENTE;
                                                sSECUENCIA_SWITCH = taskR4.Result.SECUENCIA_SWITCH;
                                                sTERMINAL = taskR4.Result.TERMINAL;
                                                sTYPE_TRN = taskR4.Result.TYPE_TRN;
                                                VALOR_TOTAL = taskR4.Result.VALOR_TOTAL;
                                                sXML_ADD_OUT = taskR4.Result.XML_ADD;
                                                sXML_DATA_OUT = taskR4.Result.XML_DATA;
                                                sXML_FACT = taskR4.Result.XML_FACT;
                                                sXML_REPLY_CONSULTA = taskR4.Result.XML_REPLY_CONSULTA;
                                                XML_REPLY_PAGOS = taskR4.Result.XML_REPLY_PAGOS;

                                                sCODIGO_RESULTADO = sCODIGO_RESULTADO + "99";
                                                sMENSAJE = sMENSAJE + "<br>" + "4 Reverso Automatico. Por favor realice la consulta...";
                                            }
                                            else
                                            {
                                                tokenSourceR4.Cancel();

                                                if (ctR4.IsCancellationRequested)
                                                    throw new TaskCanceledException(taskR4);
                                            }
                                        }
                                        catch (TaskCanceledException ex1)
                                        {
                                            return;
                                        }

                                    }
                                    else
                                        return;
                                }
                                else
                                    return;
                            }
                        }
                    }
                }

                if (sTipoTrama == "R")
                {
                    var tokenSourceR5 = new CancellationTokenSource();
                    CancellationToken ctR5 = tokenSourceR5.Token;

                    try
                    {
                        var taskR5 = Task.Run(() => WS.ExecuteWebServiceSolutionAsync(sRequestStructura), ctR5);
                        if (taskR5.Wait(TimeSpan.FromSeconds(sTimeOUT)))
                        {
                            sCEDULARUC = taskR5.Result.CEDULARUC;
                            sCODIGO_AUTORIZACION = taskR5.Result.CODIGO_AUTORIZACION;
                            sCODIGO_RESULTADO = taskR5.Result.CODIGO_RESULTADO;
                            sCOD_PAGO = taskR5.Result.COD_PAGO;
                            COMISION = taskR5.Result.COMISION;
                            sDIRECCION = taskR5.Result.DIRECCION;
                            sFECHA_COMPENSACION = taskR5.Result.FECHA_COMPENSACION;
                            sFECHA_TRANSACCION = taskR5.Result.FECHA_TRANSACCION;
                            sFECHORA_SWITCH = taskR5.Result.FECHORA_SWITCH;
                            sHORA_TRANSACCION = taskR5.Result.HORA_TRANSACCION;
                            sMENSAJE = taskR5.Result.MENSAJE;
                            sNOMBRE = taskR5.Result.NOMBRE;
                            sPRODUCTO = taskR5.Result.PRODUCTO;
                            sSECUENCIA_ADQUIRENTE = taskR5.Result.SECUENCIA_ADQUIRENTE;
                            sSECUENCIA_SWITCH = taskR5.Result.SECUENCIA_SWITCH;
                            sTERMINAL = taskR5.Result.TERMINAL;
                            sTYPE_TRN = taskR5.Result.TYPE_TRN;
                            VALOR_TOTAL = taskR5.Result.VALOR_TOTAL;
                            sXML_ADD_OUT = taskR5.Result.XML_ADD;
                            sXML_DATA_OUT = taskR5.Result.XML_DATA;
                            sXML_FACT = taskR5.Result.XML_FACT;
                            sXML_REPLY_CONSULTA = taskR5.Result.XML_REPLY_CONSULTA;
                            XML_REPLY_PAGOS = taskR5.Result.XML_REPLY_PAGOS;

                            //--- 091 Autorizador OFFLINE
                            //--- 093 Timeout
                            //--- 096 Error interno

                            if (sCODIGO_RESULTADO == "091" || sCODIGO_RESULTADO == "093" || sCODIGO_RESULTADO == "096")
                            {
                                ConfirmacionPagoPruebas(sSecuencia_Adquiriente.ToString(), sFecha_Transaccion, sReferencia, sProducto, sCodigo_Transaccion.ToString(), sCodigo_Terminal,

                                                            out sCEDULARUC, out sCODIGO_AUTORIZACION, out sCODIGO_RESULTADO, out sCOD_PAGO,
                                                            out COMISION, out sDIRECCION, out sFECHA_COMPENSACION, out sFECHA_TRANSACCION,
                                                            out sFECHORA_SWITCH, out sHORA_TRANSACCION, out sMENSAJE, out sNOMBRE, out sPRODUCTO,
                                                            out sSECUENCIA_ADQUIRENTE, out sSECUENCIA_SWITCH, out sTERMINAL, out sTYPE_TRN, out VALOR_TOTAL,
                                                            out sXML_ADD_OUT, out sXML_DATA_OUT, out sXML_FACT, out sXML_REPLY_CONSULTA, out XML_REPLY_PAGOS, out sExeptionWS);

                                if (sCODIGO_RESULTADO == "062")
                                    return;
                                else
                                {
                                    //--Reverso---
                                    sRequestStructura.TRACE_SW = sTraceSW;
                                    sRequestStructura.TokenData = sTokenData;
                                    sRequestStructura.XML_ADD = sXML_ADD;
                                    sRequestStructura.XML_DATA = sXML_DATA;
                                    sRequestStructura.aba_adquirente = sAbaAdquiriente;
                                    sRequestStructura.codigo_autorizacion = sCodigo_Autorizacion;
                                    sRequestStructura.codigo_terminal = sCodigo_Terminal;
                                    sRequestStructura.codigo_transaccion = sCodigoTransaccionRev;
                                    sRequestStructura.dato_factura = sDato_Factura;
                                    sRequestStructura.datos_transaccion_original = sDatos_Transaccion_Original;
                                    sRequestStructura.fecha_hora_switch = sFecha_Hora_Switch;
                                    sRequestStructura.fecha_transaccion = sFecha_Transaccion;
                                    sRequestStructura.hora_transaccion = sHora_Transccion;
                                    sRequestStructura.impuestos = sImpuestos;
                                    sRequestStructura.indicador_reverso = 7;//--reverso automatico
                                    sRequestStructura.moneda = sMoneda;
                                    sRequestStructura.nombres = sNombres;
                                    sRequestStructura.numero_contrato = sNumero_Contrato;
                                    sRequestStructura.numero_factura = sNumero_Factura;
                                    sRequestStructura.operador = sOperador;
                                    sRequestStructura.producto = sProducto;
                                    sRequestStructura.referencia = sReferencia;
                                    sRequestStructura.sbd_password = sSbd_Password;
                                    sRequestStructura.sbd_usuario = sSbd_Usuario;
                                    sRequestStructura.secuencia_adquirente = sSecuencia_Adquiriente;
                                    sRequestStructura.secuencia_switch = sSecuencia_Switch;
                                    sRequestStructura.seguridad = sSeguridad;
                                    sRequestStructura.servicio_bancario = sServicio_Bancario;
                                    sRequestStructura.valor_pagado = sValorPagado;
                                    sRequestStructura.valor_subtotal = sValorSubtotal;
                                    sRequestStructura.valor_total = sValorTotal;

                                    var tokenSourceR6 = new CancellationTokenSource();
                                    CancellationToken ctR6 = tokenSourceR6.Token;

                                    for (int i = 0; i < 3; i++)
                                    {
                                        try
                                        {
                                            var taskR6 = Task.Run(() => WS.ExecuteWebServiceSolutionAsync(sRequestStructura), ctR6);
                                            if (taskR6.Wait(TimeSpan.FromSeconds(sTimeOUT)))
                                            {
                                                sCEDULARUC = taskR6.Result.CEDULARUC;
                                                sCODIGO_AUTORIZACION = taskR6.Result.CODIGO_AUTORIZACION;
                                                sCODIGO_RESULTADO = taskR6.Result.CODIGO_RESULTADO;
                                                sCOD_PAGO = taskR6.Result.COD_PAGO;
                                                COMISION = taskR6.Result.COMISION;
                                                sDIRECCION = taskR6.Result.DIRECCION;
                                                sFECHA_COMPENSACION = taskR6.Result.FECHA_COMPENSACION;
                                                sFECHA_TRANSACCION = taskR6.Result.FECHA_TRANSACCION;
                                                sFECHORA_SWITCH = taskR6.Result.FECHORA_SWITCH;
                                                sHORA_TRANSACCION = taskR6.Result.HORA_TRANSACCION;
                                                sMENSAJE = taskR6.Result.MENSAJE;
                                                sNOMBRE = taskR6.Result.NOMBRE;
                                                sPRODUCTO = taskR6.Result.PRODUCTO;
                                                sSECUENCIA_ADQUIRENTE = taskR6.Result.SECUENCIA_ADQUIRENTE;
                                                sSECUENCIA_SWITCH = taskR6.Result.SECUENCIA_SWITCH;
                                                sTERMINAL = taskR6.Result.TERMINAL;
                                                sTYPE_TRN = taskR6.Result.TYPE_TRN;
                                                VALOR_TOTAL = taskR6.Result.VALOR_TOTAL;
                                                sXML_ADD_OUT = taskR6.Result.XML_ADD;
                                                sXML_DATA_OUT = taskR6.Result.XML_DATA;
                                                sXML_FACT = taskR6.Result.XML_FACT;
                                                sXML_REPLY_CONSULTA = taskR6.Result.XML_REPLY_CONSULTA;
                                                XML_REPLY_PAGOS = taskR6.Result.XML_REPLY_PAGOS;

                                                sCODIGO_RESULTADO = sCODIGO_RESULTADO + "999";
                                                sMENSAJE = sMENSAJE + "<br>" + "6 Reverso Automatico. Por favor realice la consulta...";
                                            }
                                            else
                                            {
                                                tokenSourceR6.Cancel();

                                                if (ctR6.IsCancellationRequested)
                                                    throw new TaskCanceledException(taskR6);
                                            }
                                        }
                                        catch (TaskCanceledException ex1)
                                        {
                                            return;
                                        }
                                    }
                                }
                            }
                            else
                                return;
                        }
                        else
                        {
                            tokenSourceR5.Cancel();

                            if (ctR5.IsCancellationRequested)
                                throw new TaskCanceledException(taskR5);
                        }
                    }
                    catch (TaskCanceledException ex1)
                    {
                        return;
                    }
                }

            }
            catch (Exception ex)
            {
                log.Info("|Exception WS: " + ex + "|");
                if (sTipoTrama == "P")
                {
                    log.Info("|Exception WS E:" + ex + " |REFERENCIA: " + sReferencia + " |PRODUCTO: " + sProducto + " |TRANSACCION: " + sCodigo_Transaccion.ToString() + " |SECUENCIA: " + sSecuencia_Adquiriente.ToString() + " |TERMINAL: " + sCodigo_Terminal + "|");
                    ConfirmacionPagoPruebas(sSecuencia_Adquiriente.ToString(), sFecha_Transaccion, sReferencia, sProducto, sCodigo_Transaccion.ToString(), sCodigo_Terminal,
                                    out sCEDULARUC, out sCODIGO_AUTORIZACION, out sCODIGO_RESULTADO, out sCOD_PAGO,
                                    out COMISION, out sDIRECCION, out sFECHA_COMPENSACION, out sFECHA_TRANSACCION,
                                    out sFECHORA_SWITCH, out sHORA_TRANSACCION, out sMENSAJE, out sNOMBRE, out sPRODUCTO,
                                    out sSECUENCIA_ADQUIRENTE, out sSECUENCIA_SWITCH, out sTERMINAL, out sTYPE_TRN, out VALOR_TOTAL,
                                    out sXML_ADD_OUT, out sXML_DATA_OUT, out sXML_FACT, out sXML_REPLY_CONSULTA, out XML_REPLY_PAGOS, out sExeptionWS);
                    log.Info("|Exception WS S: CODIGO: " + sCODIGO_RESULTADO + " |MENSAJE: " + sMENSAJE + " |SECUENCIA: " + sSecuencia_Adquiriente + "|");
                    if (sCODIGO_RESULTADO == "000")
                        return;
                    else
                    {
                        if (sCODIGO_RESULTADO == "063")//--PAGO EN PROCESO
                        {
                            ConfirmacionPagoPruebas(sSecuencia_Adquiriente.ToString(), sFecha_Transaccion, sReferencia, sProducto, sCodigo_Transaccion.ToString(), sCodigo_Terminal,

                                            out sCEDULARUC, out sCODIGO_AUTORIZACION, out sCODIGO_RESULTADO, out sCOD_PAGO,
                                            out COMISION, out sDIRECCION, out sFECHA_COMPENSACION, out sFECHA_TRANSACCION,
                                            out sFECHORA_SWITCH, out sHORA_TRANSACCION, out sMENSAJE, out sNOMBRE, out sPRODUCTO,
                                            out sSECUENCIA_ADQUIRENTE, out sSECUENCIA_SWITCH, out sTERMINAL, out sTYPE_TRN, out VALOR_TOTAL,
                                            out sXML_ADD_OUT, out sXML_DATA_OUT, out sXML_FACT, out sXML_REPLY_CONSULTA, out XML_REPLY_PAGOS, out sExeptionWS);

                            if (sCODIGO_RESULTADO == "000")
                                return;
                            else
                            {
                                if (sCodigoTransaccionRev.ToString().Length != 0)//---Cuando existe el codigo de reverso debido a que no todos los productos se pueden hacer el revserso.
                                {
                                    //--Reverso---
                                    sRequestStructura.TRACE_SW = sTraceSW;
                                    sRequestStructura.TokenData = sTokenData;
                                    sRequestStructura.XML_ADD = sXML_ADD;
                                    sRequestStructura.XML_DATA = sXML_DATA;
                                    sRequestStructura.aba_adquirente = sAbaAdquiriente;
                                    sRequestStructura.codigo_autorizacion = sCodigo_Autorizacion;
                                    sRequestStructura.codigo_terminal = sCodigo_Terminal;
                                    sRequestStructura.codigo_transaccion = sCodigoTransaccionRev;
                                    sRequestStructura.dato_factura = sDato_Factura;
                                    sRequestStructura.datos_transaccion_original = sDatos_Transaccion_Original;
                                    sRequestStructura.fecha_hora_switch = sFecha_Hora_Switch;
                                    sRequestStructura.fecha_transaccion = sFecha_Transaccion;
                                    sRequestStructura.hora_transaccion = sHora_Transccion;
                                    sRequestStructura.impuestos = sImpuestos;
                                    sRequestStructura.indicador_reverso = 7;//--reverso automatico
                                    sRequestStructura.moneda = sMoneda;
                                    sRequestStructura.nombres = sNombres;
                                    sRequestStructura.numero_contrato = sNumero_Contrato;
                                    sRequestStructura.numero_factura = sNumero_Factura;
                                    sRequestStructura.operador = sOperador;
                                    sRequestStructura.producto = sProducto;
                                    sRequestStructura.referencia = sReferencia;
                                    sRequestStructura.sbd_password = sSbd_Password;
                                    sRequestStructura.sbd_usuario = sSbd_Usuario;
                                    sRequestStructura.secuencia_adquirente = sSecuencia_Adquiriente;
                                    sRequestStructura.secuencia_switch = sSecuencia_Switch;
                                    sRequestStructura.seguridad = sSeguridad;
                                    sRequestStructura.servicio_bancario = sServicio_Bancario;
                                    sRequestStructura.valor_pagado = sValorPagado;
                                    sRequestStructura.valor_subtotal = sValorSubtotal;
                                    sRequestStructura.valor_total = sValorTotal;

                                    var tokenSourceR7 = new CancellationTokenSource();
                                    CancellationToken ctR7 = tokenSourceR7.Token;

                                    try
                                    {
                                        var taskR7 = Task.Run(() => WS.ExecuteWebServiceSolutionAsync(sRequestStructura), ctR7);
                                        if (taskR7.Wait(TimeSpan.FromSeconds(sTimeOUT)))
                                        {
                                            sCEDULARUC = taskR7.Result.CEDULARUC;
                                            sCODIGO_AUTORIZACION = taskR7.Result.CODIGO_AUTORIZACION;
                                            sCODIGO_RESULTADO = taskR7.Result.CODIGO_RESULTADO;
                                            sCOD_PAGO = taskR7.Result.COD_PAGO;
                                            COMISION = taskR7.Result.COMISION;
                                            sDIRECCION = taskR7.Result.DIRECCION;
                                            sFECHA_COMPENSACION = taskR7.Result.FECHA_COMPENSACION;
                                            sFECHA_TRANSACCION = taskR7.Result.FECHA_TRANSACCION;
                                            sFECHORA_SWITCH = taskR7.Result.FECHORA_SWITCH;
                                            sHORA_TRANSACCION = taskR7.Result.HORA_TRANSACCION;
                                            sMENSAJE = taskR7.Result.MENSAJE;
                                            sNOMBRE = taskR7.Result.NOMBRE;
                                            sPRODUCTO = taskR7.Result.PRODUCTO;
                                            sSECUENCIA_ADQUIRENTE = taskR7.Result.SECUENCIA_ADQUIRENTE;
                                            sSECUENCIA_SWITCH = taskR7.Result.SECUENCIA_SWITCH;
                                            sTERMINAL = taskR7.Result.TERMINAL;
                                            sTYPE_TRN = taskR7.Result.TYPE_TRN;
                                            VALOR_TOTAL = taskR7.Result.VALOR_TOTAL;
                                            sXML_ADD_OUT = taskR7.Result.XML_ADD;
                                            sXML_DATA_OUT = taskR7.Result.XML_DATA;
                                            sXML_FACT = taskR7.Result.XML_FACT;
                                            sXML_REPLY_CONSULTA = taskR7.Result.XML_REPLY_CONSULTA;
                                            XML_REPLY_PAGOS = taskR7.Result.XML_REPLY_PAGOS;

                                            sCODIGO_RESULTADO = sCODIGO_RESULTADO + "999";
                                            sMENSAJE = sMENSAJE + "<br>" + "Exception: Reverso Automatico. Por favor realice la consulta...";
                                        }
                                        else
                                        {
                                            tokenSourceR7.Cancel();

                                            if (ctR7.IsCancellationRequested)
                                                throw new TaskCanceledException(taskR7);
                                        }
                                    }
                                    catch (TaskCanceledException ex1)
                                    {
                                        return;
                                    }
                                }
                                else
                                    return;
                            }
                        }
                        else
                        {
                            if (sCodigoTransaccionRev.ToString().Length != 0)//---Cuando existe el codigo de reverso debido a que no todos los productos se pueden hacer el revserso.
                            {
                                //--Reverso---
                                sRequestStructura.TRACE_SW = sTraceSW;
                                sRequestStructura.TokenData = sTokenData;
                                sRequestStructura.XML_ADD = sXML_ADD;
                                sRequestStructura.XML_DATA = sXML_DATA;
                                sRequestStructura.aba_adquirente = sAbaAdquiriente;
                                sRequestStructura.codigo_autorizacion = sCodigo_Autorizacion;
                                sRequestStructura.codigo_terminal = sCodigo_Terminal;
                                sRequestStructura.codigo_transaccion = sCodigoTransaccionRev;
                                sRequestStructura.dato_factura = sDato_Factura;
                                sRequestStructura.datos_transaccion_original = sDatos_Transaccion_Original;
                                sRequestStructura.fecha_hora_switch = sFecha_Hora_Switch;
                                sRequestStructura.fecha_transaccion = sFecha_Transaccion;
                                sRequestStructura.hora_transaccion = sHora_Transccion;
                                sRequestStructura.impuestos = sImpuestos;
                                sRequestStructura.indicador_reverso = 7;//--reverso automatico
                                sRequestStructura.moneda = sMoneda;
                                sRequestStructura.nombres = sNombres;
                                sRequestStructura.numero_contrato = sNumero_Contrato;
                                sRequestStructura.numero_factura = sNumero_Factura;
                                sRequestStructura.operador = sOperador;
                                sRequestStructura.producto = sProducto;
                                sRequestStructura.referencia = sReferencia;
                                sRequestStructura.sbd_password = sSbd_Password;
                                sRequestStructura.sbd_usuario = sSbd_Usuario;
                                sRequestStructura.secuencia_adquirente = sSecuencia_Adquiriente;
                                sRequestStructura.secuencia_switch = sSecuencia_Switch;
                                sRequestStructura.seguridad = sSeguridad;
                                sRequestStructura.servicio_bancario = sServicio_Bancario;
                                sRequestStructura.valor_pagado = sValorPagado;
                                sRequestStructura.valor_subtotal = sValorSubtotal;
                                sRequestStructura.valor_total = sValorTotal;

                                var tokenSourceR8 = new CancellationTokenSource();
                                CancellationToken ctR8 = tokenSourceR8.Token;

                                try
                                {
                                    var taskR8 = Task.Run(() => WS.ExecuteWebServiceSolutionAsync(sRequestStructura), ctR8);
                                    if (taskR8.Wait(TimeSpan.FromSeconds(sTimeOUT)))
                                    {
                                        sCEDULARUC = taskR8.Result.CEDULARUC;
                                        sCODIGO_AUTORIZACION = taskR8.Result.CODIGO_AUTORIZACION;
                                        sCODIGO_RESULTADO = taskR8.Result.CODIGO_RESULTADO;
                                        sCOD_PAGO = taskR8.Result.COD_PAGO;
                                        COMISION = taskR8.Result.COMISION;
                                        sDIRECCION = taskR8.Result.DIRECCION;
                                        sFECHA_COMPENSACION = taskR8.Result.FECHA_COMPENSACION;
                                        sFECHA_TRANSACCION = taskR8.Result.FECHA_TRANSACCION;
                                        sFECHORA_SWITCH = taskR8.Result.FECHORA_SWITCH;
                                        sHORA_TRANSACCION = taskR8.Result.HORA_TRANSACCION;
                                        sMENSAJE = taskR8.Result.MENSAJE;
                                        sNOMBRE = taskR8.Result.NOMBRE;
                                        sPRODUCTO = taskR8.Result.PRODUCTO;
                                        sSECUENCIA_ADQUIRENTE = taskR8.Result.SECUENCIA_ADQUIRENTE;
                                        sSECUENCIA_SWITCH = taskR8.Result.SECUENCIA_SWITCH;
                                        sTERMINAL = taskR8.Result.TERMINAL;
                                        sTYPE_TRN = taskR8.Result.TYPE_TRN;
                                        VALOR_TOTAL = taskR8.Result.VALOR_TOTAL;
                                        sXML_ADD_OUT = taskR8.Result.XML_ADD;
                                        sXML_DATA_OUT = taskR8.Result.XML_DATA;
                                        sXML_FACT = taskR8.Result.XML_FACT;
                                        sXML_REPLY_CONSULTA = taskR8.Result.XML_REPLY_CONSULTA;
                                        XML_REPLY_PAGOS = taskR8.Result.XML_REPLY_PAGOS;

                                        sCODIGO_RESULTADO = sCODIGO_RESULTADO + "99";
                                        sMENSAJE = sMENSAJE + "<br>" + "Exception 1: Reverso Automatico. Por favor realice la consulta...";
                                    }
                                    else
                                    {
                                        tokenSourceR8.Cancel();

                                        if (ctR8.IsCancellationRequested)
                                            throw new TaskCanceledException(taskR8);
                                    }
                                }
                                catch (TaskCanceledException ex1)
                                {
                                    return;
                                }
                            }
                            else
                                return;
                        }
                    }
                }

                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                sExeptionWS = "Exception : " + ex + "Número de Línea: " + linea;
            }
        }




        public void ConfirmacionPagoPruebas(string sSecuencia_Adquirente, string sFecha, string sReferencia, string sProducto, string sType_Trn, string sTerminal,

                                     out string sCEDULARUC, out string sCODIGO_AUTORIZACION, out string sCODIGO_RESULTADO, out string sCOD_PAGO, out Decimal sCOMISION,
                                     out string sDIRECCION, out string sFECHA_COMPENSACION, out string sFECHA_TRANSACCION, out string sFECHORA_SWITCH,
                                     out string sHORA_TRANSACCION, out string sMENSAJE, out string sNOMBRE, out string sPRODUCTO, out string sSECUENCIA_ADQUIRENTE,
                                     out string sSECUENCIA_SWITCH, out string sTERMINAL, out string sTYPE_TRN, out Decimal sVALOR_TOTAL, out string sXML_ADD,
                                     out string sXML_DATA, out string sXML_FACT, out string sXML_REPLY_CONSULTA, out string sXML_REPLY_PAGOS, out string sExeptionWS)
        {
            sCEDULARUC = ""; sCODIGO_AUTORIZACION = ""; sCODIGO_RESULTADO = ""; sCOD_PAGO = ""; sCOMISION = 0;
            sDIRECCION = ""; sFECHA_COMPENSACION = ""; sFECHA_TRANSACCION = ""; sFECHORA_SWITCH = "";
            sHORA_TRANSACCION = ""; sMENSAJE = ""; sNOMBRE = ""; sPRODUCTO = ""; sSECUENCIA_ADQUIRENTE = "";
            sSECUENCIA_SWITCH = ""; sTERMINAL = ""; sTYPE_TRN = ""; sVALOR_TOTAL = 0; sXML_ADD = "";
            sXML_DATA = ""; sXML_FACT = ""; sXML_REPLY_CONSULTA = ""; sXML_REPLY_PAGOS = ""; sExeptionWS = "";

            var tokenSource2 = new CancellationTokenSource();
            CancellationToken ct = tokenSource2.Token;

            try
            {
                ServicesConfirmacionPago.ConfirmaTransaccionClient WS = new ServicesConfirmacionPago.ConfirmaTransaccionClient();
                ServicesConfirmacionPago.DatosConfirmacion sRequestStructura = new ServicesConfirmacionPago.DatosConfirmacion();
                ServicesConfirmacionPago.Reply_SW sReplyStructure = new ServicesConfirmacionPago.Reply_SW();

                sRequestStructura.Secuencia_Adquirente = sSecuencia_Adquirente.PadLeft(6, '0');
                sRequestStructura.Fecha = sFecha;
                sRequestStructura.Referencia = sReferencia;
                sRequestStructura.Producto = sProducto;
                sRequestStructura.Type_Trn = sType_Trn.PadLeft(6, '0');
                sRequestStructura.Terminal = sTerminal;

                log.Info("|CONFIRMACION TRX:" + " |SECUENCIA: " + sSecuencia_Adquirente.PadLeft(6, '0') + " |FECHA:" + sFecha + 
                         " |REFERENCIA:" + sReferencia + " |PRODUCTO: " + sType_Trn.PadLeft(6, '0') + " |TERMINAL: " + sTerminal + "|");

                for (int i = 0; i < 6; i++)
                {
                    sReplyStructure = WS.ConfirmacionTransaccion(sRequestStructura);

                    sCEDULARUC = sReplyStructure.CEDULARUC;
                    sCODIGO_AUTORIZACION = sReplyStructure.CODIGO_AUTORIZACION;
                    sCODIGO_RESULTADO = sReplyStructure.CODIGO_RESULTADO;
                    sCOD_PAGO = sReplyStructure.COD_PAGO;
                    sCOMISION = sReplyStructure.COMISION;
                    sDIRECCION = sReplyStructure.DIRECCION;
                    sFECHA_COMPENSACION = sReplyStructure.FECHA_COMPENSACION;
                    sFECHA_TRANSACCION = sReplyStructure.FECHA_TRANSACCION;
                    sFECHORA_SWITCH = sReplyStructure.FECHORA_SWITCH;
                    sHORA_TRANSACCION = sReplyStructure.HORA_TRANSACCION;
                    sMENSAJE = sReplyStructure.MENSAJE;
                    sNOMBRE = sReplyStructure.NOMBRE;
                    sPRODUCTO = sReplyStructure.PRODUCTO;
                    sSECUENCIA_ADQUIRENTE = sReplyStructure.SECUENCIA_ADQUIRENTE;
                    sSECUENCIA_SWITCH = sReplyStructure.SECUENCIA_SWITCH;
                    sTERMINAL = sReplyStructure.TERMINAL;
                    sTYPE_TRN = sReplyStructure.TYPE_TRN;
                    sVALOR_TOTAL = sReplyStructure.VALOR_TOTAL;
                    sXML_ADD = sReplyStructure.XML_ADD;
                    sXML_DATA = sReplyStructure.XML_DATA;
                    sXML_FACT = sReplyStructure.XML_FACT;
                    sXML_REPLY_CONSULTA = sReplyStructure.XML_REPLY_CONSULTA;
                    sXML_REPLY_PAGOS = sReplyStructure.XML_REPLY_PAGOS;

                    if (sCODIGO_RESULTADO == "000")
                    {
                        log.Info("|CONFIRMACION TRX: CODIGO: " + sCODIGO_RESULTADO + " |MENSAJE: " + sMENSAJE + " |SECUENCIA: " + sSECUENCIA_ADQUIRENTE + "|");
                        break;
                    }
                    else
                    {
                        log.Info("|CONFIRMACION TRX: CODIGO: " + sCODIGO_RESULTADO + " |MENSAJE: " + sMENSAJE + " |SECUENCIA: " + sSECUENCIA_ADQUIRENTE + "|");
                        if (sCODIGO_RESULTADO.Trim() == "091" || sCODIGO_RESULTADO.Trim() == "093" || sCODIGO_RESULTADO.Trim() == "096" || sCODIGO_RESULTADO.Trim() == "063")
                            Thread.Sleep(20000);
                        else
                            break;
                    }
                }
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

                sExeptionWS = "Exception : " + ex + "Número de Línea: " + linea;
            }
        }

        public void sConsultaPagoReversoProduccion(string sTraceSW, string sTokenData, string sXML_ADD, string sXML_DATA, int sAbaAdquiriente, string sCodigo_Autorizacion,
                                         string sCodigo_Terminal, int sCodigo_Transaccion, string sDato_Factura, string sDatos_Transaccion_Original,
                                         string sFecha_Hora_Switch, string sFecha_Transaccion, string sHora_Transccion, decimal sImpuestos, byte sIndicador_Reverso,
                                         short sMoneda, string sNombres, string sNumero_Contrato, string sNumero_Factura, int sOperador, string sProducto,
                                         string sReferencia, string sSbd_Password, string sSbd_Usuario, int sSecuencia_Adquiriente, int sSecuencia_Switch,
                                         string sSeguridad, byte sServicio_Bancario, decimal sValorPagado, decimal sValorSubtotal, decimal sValorTotal, string sTipoTrama,
                                         int sTimeOUT, int sCodigoTransaccionRev,

                                         out string sCEDULARUC, out string sCODIGO_AUTORIZACION, out string sCODIGO_RESULTADO, out string sCOD_PAGO, out decimal COMISION,
                                         out string sDIRECCION, out string sFECHA_COMPENSACION, out string sFECHA_TRANSACCION, out string sFECHORA_SWITCH, out string sHORA_TRANSACCION,
                                         out string sMENSAJE, out string sNOMBRE, out string sPRODUCTO, out string sSECUENCIA_ADQUIRENTE, out string sSECUENCIA_SWITCH, out string sTERMINAL,
                                         out string sTYPE_TRN, out decimal VALOR_TOTAL, out string sXML_ADD_OUT, out string sXML_DATA_OUT, out string sXML_FACT, out string sXML_REPLY_CONSULTA,
                                         out string XML_REPLY_PAGOS, out string sExeptionWS)
        {
            sCEDULARUC = ""; sCODIGO_AUTORIZACION = ""; sCODIGO_RESULTADO = ""; sCOD_PAGO = ""; COMISION = 0;
            sDIRECCION = ""; sFECHA_COMPENSACION = ""; sFECHA_TRANSACCION = ""; sFECHORA_SWITCH = ""; sHORA_TRANSACCION = "";
            sMENSAJE = ""; sNOMBRE = ""; sPRODUCTO = ""; sSECUENCIA_ADQUIRENTE = ""; sSECUENCIA_SWITCH = ""; sTERMINAL = "";
            sTYPE_TRN = ""; VALOR_TOTAL = 0; sXML_ADD_OUT = ""; sXML_DATA_OUT = ""; sXML_FACT = ""; sXML_REPLY_CONSULTA = "";
            XML_REPLY_PAGOS = ""; sExeptionWS = "";

            var tokenSource2 = new CancellationTokenSource();
            CancellationToken ct = tokenSource2.Token;

            try
            {
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                System.Net.ServicePointManager.CertificatePolicy = new clsValida();

                string certPath = @"C:\CERTIFICA\Crea.pfx";
                X509Certificate2 certificadocer = new X509Certificate2(certPath, "Cre@Facilit02018_2");

                WSHttpBinding myBinding = new WSHttpBinding();
                myBinding.Security.Mode = System.ServiceModel.SecurityMode.Transport;
                myBinding.Security.Transport.ClientCredentialType = System.ServiceModel.HttpClientCredentialType.Certificate;
                myBinding.Security.Transport.ProxyCredentialType = System.ServiceModel.HttpProxyCredentialType.None;

                ServiceConsultaPagoReverso.Service1Client WS = new ServiceConsultaPagoReverso.Service1Client();

                WS.ClientCredentials.UserName.UserName = sSbd_Usuario;
                WS.ClientCredentials.UserName.Password = sSbd_Password;

                WS.ClientCredentials.ClientCertificate.Certificate = certificadocer;

                using (OperationContextScope scope = new OperationContextScope(WS.InnerChannel))
                {
                    HttpRequestMessageProperty httpRequestProperty = new HttpRequestMessageProperty();
                    httpRequestProperty.Headers[System.Net.HttpRequestHeader.Authorization] = "Basic " + Convert.ToBase64String(Encoding.ASCII.GetBytes(WS.ClientCredentials.UserName.UserName + ":" + WS.ClientCredentials.UserName.Password));
                    OperationContext.Current.OutgoingMessageProperties[HttpRequestMessageProperty.Name] = httpRequestProperty;

                    ServiceConsultaPagoReverso.Request_Structure_SBD sRequestStructura = new ServiceConsultaPagoReverso.Request_Structure_SBD();
                    ServiceConsultaPagoReverso.Reply_Structure_SBD sReplyStructure = new ServiceConsultaPagoReverso.Reply_Structure_SBD();

                    sRequestStructura.TRACE_SW = sTraceSW;
                    sRequestStructura.TokenData = sTokenData;
                    sRequestStructura.XML_ADD = sXML_ADD;
                    sRequestStructura.XML_DATA = sXML_DATA;
                    sRequestStructura.aba_adquirente = sAbaAdquiriente;
                    sRequestStructura.codigo_autorizacion = sCodigo_Autorizacion;
                    sRequestStructura.codigo_terminal = sCodigo_Terminal;
                    sRequestStructura.codigo_transaccion = sCodigo_Transaccion;
                    sRequestStructura.dato_factura = sDato_Factura;
                    sRequestStructura.datos_transaccion_original = sDatos_Transaccion_Original;
                    sRequestStructura.fecha_hora_switch = sFecha_Hora_Switch;
                    sRequestStructura.fecha_transaccion = sFecha_Transaccion;
                    sRequestStructura.hora_transaccion = sHora_Transccion;
                    sRequestStructura.impuestos = sImpuestos;
                    sRequestStructura.indicador_reverso = sIndicador_Reverso;
                    sRequestStructura.moneda = sMoneda;
                    sRequestStructura.nombres = sNombres;
                    sRequestStructura.numero_contrato = sNumero_Contrato;
                    sRequestStructura.numero_factura = sNumero_Factura;
                    sRequestStructura.operador = sOperador;
                    sRequestStructura.producto = sProducto;
                    sRequestStructura.referencia = sReferencia;
                    sRequestStructura.sbd_password = sSbd_Password;
                    sRequestStructura.sbd_usuario = sSbd_Usuario;
                    sRequestStructura.secuencia_adquirente = sSecuencia_Adquiriente;
                    sRequestStructura.secuencia_switch = sSecuencia_Switch;
                    sRequestStructura.seguridad = sSeguridad;
                    sRequestStructura.servicio_bancario = sServicio_Bancario;
                    sRequestStructura.valor_pagado = sValorPagado;
                    sRequestStructura.valor_subtotal = sValorSubtotal;
                    sRequestStructura.valor_total = sValorTotal;

                    if (sTipoTrama == "C")//--SOLO CUANDO ES UNA CONSULTA
                    {
                        sReplyStructure = WS.ExecuteWebServiceSolution(sRequestStructura);

                        sCEDULARUC = sReplyStructure.CEDULARUC;
                        sCODIGO_AUTORIZACION = sReplyStructure.CODIGO_AUTORIZACION;
                        sCODIGO_RESULTADO = sReplyStructure.CODIGO_RESULTADO;
                        sCOD_PAGO = sReplyStructure.COD_PAGO;
                        COMISION = sReplyStructure.COMISION;
                        sDIRECCION = sReplyStructure.DIRECCION;
                        sFECHA_COMPENSACION = sReplyStructure.FECHA_COMPENSACION;
                        sFECHA_TRANSACCION = sReplyStructure.FECHA_TRANSACCION;
                        sFECHORA_SWITCH = sReplyStructure.FECHORA_SWITCH;
                        sHORA_TRANSACCION = sReplyStructure.HORA_TRANSACCION;
                        sMENSAJE = sReplyStructure.MENSAJE;
                        sNOMBRE = sReplyStructure.NOMBRE;
                        sPRODUCTO = sReplyStructure.PRODUCTO;
                        sSECUENCIA_ADQUIRENTE = sReplyStructure.SECUENCIA_ADQUIRENTE;
                        sSECUENCIA_SWITCH = sReplyStructure.SECUENCIA_SWITCH;
                        sTERMINAL = sReplyStructure.TERMINAL;
                        sTYPE_TRN = sReplyStructure.TYPE_TRN;
                        VALOR_TOTAL = sReplyStructure.VALOR_TOTAL;
                        sXML_ADD_OUT = sReplyStructure.XML_ADD;
                        sXML_DATA_OUT = sReplyStructure.XML_DATA;
                        sXML_FACT = sReplyStructure.XML_FACT;
                        sXML_REPLY_CONSULTA = sReplyStructure.XML_REPLY_CONSULTA;
                        XML_REPLY_PAGOS = sReplyStructure.XML_REPLY_PAGOS;
                    }

                    if (sTipoTrama == "P")
                    {
                        try
                        {
                            log.Info("|P1E:CODIGO: " + sCODIGO_RESULTADO + " |MENSAJE: " + sMENSAJE + " |SECUENCIA: " + sSecuencia_Adquiriente + "|");
                            var task = Task.Run(() => WS.ExecuteWebServiceSolutionAsync(sRequestStructura), ct);
                            if (task.Wait(TimeSpan.FromSeconds(sTimeOUT)))
                            {
                                tokenSource2.Cancel();

                                sCEDULARUC = task.Result.CEDULARUC;
                                sCODIGO_AUTORIZACION = task.Result.CODIGO_AUTORIZACION;
                                sCODIGO_RESULTADO = task.Result.CODIGO_RESULTADO;
                                sCOD_PAGO = task.Result.COD_PAGO;
                                COMISION = task.Result.COMISION;
                                sDIRECCION = task.Result.DIRECCION;
                                sFECHA_COMPENSACION = task.Result.FECHA_COMPENSACION;
                                sFECHA_TRANSACCION = task.Result.FECHA_TRANSACCION;
                                sFECHORA_SWITCH = task.Result.FECHORA_SWITCH;
                                sHORA_TRANSACCION = task.Result.HORA_TRANSACCION;
                                sMENSAJE = task.Result.MENSAJE;
                                sNOMBRE = task.Result.NOMBRE;
                                sPRODUCTO = task.Result.PRODUCTO;
                                sSECUENCIA_ADQUIRENTE = task.Result.SECUENCIA_ADQUIRENTE;
                                sSECUENCIA_SWITCH = task.Result.SECUENCIA_SWITCH;
                                sTERMINAL = task.Result.TERMINAL;
                                sTYPE_TRN = task.Result.TYPE_TRN;
                                VALOR_TOTAL = task.Result.VALOR_TOTAL;
                                sXML_ADD_OUT = task.Result.XML_ADD;
                                sXML_DATA_OUT = task.Result.XML_DATA;
                                sXML_FACT = task.Result.XML_FACT;
                                sXML_REPLY_CONSULTA = task.Result.XML_REPLY_CONSULTA;
                                XML_REPLY_PAGOS = task.Result.XML_REPLY_PAGOS;

                                //--- 091 Autorizador OFFLINE
                                //--- 093 Timeout
                                //--- 096 Error interno
                                log.Info("|P1S:CODIGO: " + sCODIGO_RESULTADO + " |MENSAJE: " + sMENSAJE + " |SECUENCIA: " + sSecuencia_Adquiriente + "|");
                                if (sCODIGO_RESULTADO == "091" || sCODIGO_RESULTADO == "093" || sCODIGO_RESULTADO == "096")
                                {
                                    ConfirmacionPagoProduccion(sSecuencia_Adquiriente.ToString(), sFecha_Transaccion, sReferencia, sProducto, sCodigo_Transaccion.ToString(), sCodigo_Terminal,

                                                            out sCEDULARUC, out sCODIGO_AUTORIZACION, out sCODIGO_RESULTADO, out sCOD_PAGO,
                                                            out COMISION, out sDIRECCION, out sFECHA_COMPENSACION, out sFECHA_TRANSACCION,
                                                            out sFECHORA_SWITCH, out sHORA_TRANSACCION, out sMENSAJE, out sNOMBRE, out sPRODUCTO,
                                                            out sSECUENCIA_ADQUIRENTE, out sSECUENCIA_SWITCH, out sTERMINAL, out sTYPE_TRN, out VALOR_TOTAL,
                                                            out sXML_ADD_OUT, out sXML_DATA_OUT, out sXML_FACT, out sXML_REPLY_CONSULTA, out XML_REPLY_PAGOS, out sExeptionWS);
                                    log.Info("|PC:CODIGO: " + sCODIGO_RESULTADO + " |MENSAJE: " + sMENSAJE + " |SECUENCIA: " + sSecuencia_Adquiriente + "|");
                                    if (sCODIGO_RESULTADO == "000")
                                        return;
                                    else
                                    {
                                        if (sCODIGO_RESULTADO == "063")//--PAGO EN PROCESO
                                        {
                                            ConfirmacionPagoProduccion(sSecuencia_Adquiriente.ToString(), sFecha_Transaccion, sReferencia, sProducto, sCodigo_Transaccion.ToString(), sCodigo_Terminal,

                                                                    out sCEDULARUC, out sCODIGO_AUTORIZACION, out sCODIGO_RESULTADO, out sCOD_PAGO,
                                                                    out COMISION, out sDIRECCION, out sFECHA_COMPENSACION, out sFECHA_TRANSACCION,
                                                                    out sFECHORA_SWITCH, out sHORA_TRANSACCION, out sMENSAJE, out sNOMBRE, out sPRODUCTO,
                                                                    out sSECUENCIA_ADQUIRENTE, out sSECUENCIA_SWITCH, out sTERMINAL, out sTYPE_TRN, out VALOR_TOTAL,
                                                                    out sXML_ADD_OUT, out sXML_DATA_OUT, out sXML_FACT, out sXML_REPLY_CONSULTA, out XML_REPLY_PAGOS, out sExeptionWS);

                                            if (sCODIGO_RESULTADO == "000")
                                                return;
                                            else
                                            {
                                                if (sCODIGO_RESULTADO == "063")
                                                {
                                                    if (sCodigoTransaccionRev.ToString().Length != 0)//---Cuando existe el codigo de reverso debido a que no todos los productos se pueden hacer el revserso.
                                                    {
                                                        //--Reverso---
                                                        sRequestStructura.TRACE_SW = sTraceSW;
                                                        sRequestStructura.TokenData = sTokenData;
                                                        sRequestStructura.XML_ADD = sXML_ADD;
                                                        sRequestStructura.XML_DATA = sXML_DATA;
                                                        sRequestStructura.aba_adquirente = sAbaAdquiriente;
                                                        sRequestStructura.codigo_autorizacion = sCodigo_Autorizacion;
                                                        sRequestStructura.codigo_terminal = sCodigo_Terminal;
                                                        sRequestStructura.codigo_transaccion = sCodigoTransaccionRev;
                                                        sRequestStructura.dato_factura = sDato_Factura;
                                                        sRequestStructura.datos_transaccion_original = sDatos_Transaccion_Original;
                                                        sRequestStructura.fecha_hora_switch = sFecha_Hora_Switch;
                                                        sRequestStructura.fecha_transaccion = sFecha_Transaccion;
                                                        sRequestStructura.hora_transaccion = sHora_Transccion;
                                                        sRequestStructura.impuestos = sImpuestos;
                                                        sRequestStructura.indicador_reverso = 7;//--reverso automatico
                                                        sRequestStructura.moneda = sMoneda;
                                                        sRequestStructura.nombres = sNombres;
                                                        sRequestStructura.numero_contrato = sNumero_Contrato;
                                                        sRequestStructura.numero_factura = sNumero_Factura;
                                                        sRequestStructura.operador = sOperador;
                                                        sRequestStructura.producto = sProducto;
                                                        sRequestStructura.referencia = sReferencia;
                                                        sRequestStructura.sbd_password = sSbd_Password;
                                                        sRequestStructura.sbd_usuario = sSbd_Usuario;
                                                        sRequestStructura.secuencia_adquirente = sSecuencia_Adquiriente;
                                                        sRequestStructura.secuencia_switch = sSecuencia_Switch;
                                                        sRequestStructura.seguridad = sSeguridad;
                                                        sRequestStructura.servicio_bancario = sServicio_Bancario;
                                                        sRequestStructura.valor_pagado = sValorPagado;
                                                        sRequestStructura.valor_subtotal = sValorSubtotal;
                                                        sRequestStructura.valor_total = sValorTotal;

                                                        var tokenSourceR1 = new CancellationTokenSource();
                                                        CancellationToken ctR1 = tokenSourceR1.Token;

                                                        try
                                                        {
                                                            var taskRev = Task.Run(() => WS.ExecuteWebServiceSolutionAsync(sRequestStructura), ctR1);
                                                            if (taskRev.Wait(TimeSpan.FromSeconds(sTimeOUT)))
                                                            {
                                                                tokenSourceR1.Cancel();

                                                                sCEDULARUC = taskRev.Result.CEDULARUC;
                                                                sCODIGO_AUTORIZACION = taskRev.Result.CODIGO_AUTORIZACION;
                                                                sCODIGO_RESULTADO = taskRev.Result.CODIGO_RESULTADO;
                                                                sCOD_PAGO = taskRev.Result.COD_PAGO;
                                                                COMISION = taskRev.Result.COMISION;
                                                                sDIRECCION = taskRev.Result.DIRECCION;
                                                                sFECHA_COMPENSACION = taskRev.Result.FECHA_COMPENSACION;
                                                                sFECHA_TRANSACCION = taskRev.Result.FECHA_TRANSACCION;
                                                                sFECHORA_SWITCH = taskRev.Result.FECHORA_SWITCH;
                                                                sHORA_TRANSACCION = taskRev.Result.HORA_TRANSACCION;
                                                                sMENSAJE = taskRev.Result.MENSAJE;
                                                                sNOMBRE = taskRev.Result.NOMBRE;
                                                                sPRODUCTO = taskRev.Result.PRODUCTO;
                                                                sSECUENCIA_ADQUIRENTE = taskRev.Result.SECUENCIA_ADQUIRENTE;
                                                                sSECUENCIA_SWITCH = taskRev.Result.SECUENCIA_SWITCH;
                                                                sTERMINAL = taskRev.Result.TERMINAL;
                                                                sTYPE_TRN = taskRev.Result.TYPE_TRN;
                                                                VALOR_TOTAL = taskRev.Result.VALOR_TOTAL;
                                                                sXML_ADD_OUT = taskRev.Result.XML_ADD;
                                                                sXML_DATA_OUT = taskRev.Result.XML_DATA;
                                                                sXML_FACT = taskRev.Result.XML_FACT;
                                                                sXML_REPLY_CONSULTA = taskRev.Result.XML_REPLY_CONSULTA;
                                                                XML_REPLY_PAGOS = taskRev.Result.XML_REPLY_PAGOS;

                                                                sCODIGO_RESULTADO = sCODIGO_RESULTADO + "999";
                                                                sMENSAJE = sMENSAJE + "<br>" + "1 Reverso Autoamtico. Por favor realice la consulta...";
                                                            }
                                                            else
                                                            {
                                                                tokenSourceR1.Cancel();

                                                                if (ctR1.IsCancellationRequested)
                                                                    throw new TaskCanceledException(taskRev);
                                                            }
                                                        }
                                                        catch (TaskCanceledException ex)
                                                        {
                                                            return;
                                                        }

                                                    }
                                                    else
                                                        return;

                                                }
                                                else
                                                    return;
                                            }
                                        }
                                        else
                                        {
                                            if (sCODIGO_RESULTADO == "091" || sCODIGO_RESULTADO == "093" || sCODIGO_RESULTADO == "096")
                                            {
                                                if (sCodigoTransaccionRev.ToString().Length != 0)//---Cuando existe el codigo de reverso debido a que no todos los productos se pueden hacer el revserso.
                                                {
                                                    //--Reverso---
                                                    sRequestStructura.TRACE_SW = sTraceSW;
                                                    sRequestStructura.TokenData = sTokenData;
                                                    sRequestStructura.XML_ADD = sXML_ADD;
                                                    sRequestStructura.XML_DATA = sXML_DATA;
                                                    sRequestStructura.aba_adquirente = sAbaAdquiriente;
                                                    sRequestStructura.codigo_autorizacion = sCodigo_Autorizacion;
                                                    sRequestStructura.codigo_terminal = sCodigo_Terminal;
                                                    sRequestStructura.codigo_transaccion = sCodigoTransaccionRev;
                                                    sRequestStructura.dato_factura = sDato_Factura;
                                                    sRequestStructura.datos_transaccion_original = sDatos_Transaccion_Original;
                                                    sRequestStructura.fecha_hora_switch = sFecha_Hora_Switch;
                                                    sRequestStructura.fecha_transaccion = sFecha_Transaccion;
                                                    sRequestStructura.hora_transaccion = sHora_Transccion;
                                                    sRequestStructura.impuestos = sImpuestos;
                                                    sRequestStructura.indicador_reverso = 7;//--reverso automatico
                                                    sRequestStructura.moneda = sMoneda;
                                                    sRequestStructura.nombres = sNombres;
                                                    sRequestStructura.numero_contrato = sNumero_Contrato;
                                                    sRequestStructura.numero_factura = sNumero_Factura;
                                                    sRequestStructura.operador = sOperador;
                                                    sRequestStructura.producto = sProducto;
                                                    sRequestStructura.referencia = sReferencia;
                                                    sRequestStructura.sbd_password = sSbd_Password;
                                                    sRequestStructura.sbd_usuario = sSbd_Usuario;
                                                    sRequestStructura.secuencia_adquirente = sSecuencia_Adquiriente;
                                                    sRequestStructura.secuencia_switch = sSecuencia_Switch;
                                                    sRequestStructura.seguridad = sSeguridad;
                                                    sRequestStructura.servicio_bancario = sServicio_Bancario;
                                                    sRequestStructura.valor_pagado = sValorPagado;
                                                    sRequestStructura.valor_subtotal = sValorSubtotal;
                                                    sRequestStructura.valor_total = sValorTotal;

                                                    var tokenSourceR2 = new CancellationTokenSource();
                                                    CancellationToken ctR2 = tokenSourceR2.Token;

                                                    try
                                                    {
                                                        var taskR2 = Task.Run(() => WS.ExecuteWebServiceSolutionAsync(sRequestStructura), ctR2);
                                                        if (taskR2.Wait(TimeSpan.FromSeconds(sTimeOUT)))
                                                        {
                                                            tokenSourceR2.Cancel();

                                                            sCEDULARUC = taskR2.Result.CEDULARUC;
                                                            sCODIGO_AUTORIZACION = taskR2.Result.CODIGO_AUTORIZACION;
                                                            sCODIGO_RESULTADO = taskR2.Result.CODIGO_RESULTADO;
                                                            sCOD_PAGO = taskR2.Result.COD_PAGO;
                                                            COMISION = taskR2.Result.COMISION;
                                                            sDIRECCION = taskR2.Result.DIRECCION;
                                                            sFECHA_COMPENSACION = taskR2.Result.FECHA_COMPENSACION;
                                                            sFECHA_TRANSACCION = taskR2.Result.FECHA_TRANSACCION;
                                                            sFECHORA_SWITCH = taskR2.Result.FECHORA_SWITCH;
                                                            sHORA_TRANSACCION = taskR2.Result.HORA_TRANSACCION;
                                                            sMENSAJE = taskR2.Result.MENSAJE;
                                                            sNOMBRE = taskR2.Result.NOMBRE;
                                                            sPRODUCTO = taskR2.Result.PRODUCTO;
                                                            sSECUENCIA_ADQUIRENTE = taskR2.Result.SECUENCIA_ADQUIRENTE;
                                                            sSECUENCIA_SWITCH = taskR2.Result.SECUENCIA_SWITCH;
                                                            sTERMINAL = taskR2.Result.TERMINAL;
                                                            sTYPE_TRN = taskR2.Result.TYPE_TRN;
                                                            VALOR_TOTAL = taskR2.Result.VALOR_TOTAL;
                                                            sXML_ADD_OUT = taskR2.Result.XML_ADD;
                                                            sXML_DATA_OUT = taskR2.Result.XML_DATA;
                                                            sXML_FACT = taskR2.Result.XML_FACT;
                                                            sXML_REPLY_CONSULTA = taskR2.Result.XML_REPLY_CONSULTA;
                                                            XML_REPLY_PAGOS = taskR2.Result.XML_REPLY_PAGOS;

                                                            sCODIGO_RESULTADO = sCODIGO_RESULTADO + "99";
                                                            sMENSAJE = sMENSAJE + "<br>" + "Reverso Autoamtico. Por favor realice la consulta...";
                                                        }
                                                        else
                                                        {
                                                            tokenSourceR2.Cancel();

                                                            if (ctR2.IsCancellationRequested)
                                                                throw new TaskCanceledException(taskR2);
                                                        }
                                                    }
                                                    catch (TaskCanceledException ex)
                                                    {
                                                        return;
                                                    }

                                                }
                                                else
                                                    return;
                                            }
                                            else
                                                return;
                                        }
                                    }
                                }
                                else
                                    return;
                            }
                            else
                            {
                                tokenSource2.Cancel();

                                if (ct.IsCancellationRequested)
                                    throw new TaskCanceledException(task);
                            }
                        }
                        catch (TaskCanceledException ex)
                        {
                            log.Info("|TIME OUT E:" + ex + " |REFERENCIA: " + sReferencia + " |PRODUCTO: " + sProducto + " |TRANSACCION: " + sCodigo_Transaccion.ToString() + " |SECUENCIA: " + sSecuencia_Adquiriente.ToString() + "|");
                            ConfirmacionPagoProduccion(sSecuencia_Adquiriente.ToString(), sFecha_Transaccion, sReferencia, sProducto, sCodigo_Transaccion.ToString(), sCodigo_Terminal,

                                    out sCEDULARUC, out sCODIGO_AUTORIZACION, out sCODIGO_RESULTADO, out sCOD_PAGO,
                                    out COMISION, out sDIRECCION, out sFECHA_COMPENSACION, out sFECHA_TRANSACCION,
                                    out sFECHORA_SWITCH, out sHORA_TRANSACCION, out sMENSAJE, out sNOMBRE, out sPRODUCTO,
                                    out sSECUENCIA_ADQUIRENTE, out sSECUENCIA_SWITCH, out sTERMINAL, out sTYPE_TRN, out VALOR_TOTAL,
                                    out sXML_ADD_OUT, out sXML_DATA_OUT, out sXML_FACT, out sXML_REPLY_CONSULTA, out XML_REPLY_PAGOS, out sExeptionWS);
                            log.Info("|TIME OUT S: CODIGO: " + sCODIGO_RESULTADO + " |MENSAJE: " + sMENSAJE + " |SECUENCIA: " + sSecuencia_Adquiriente + "|");
                            if (sCODIGO_RESULTADO == "000")
                                return;
                            else
                            {
                                if (sCODIGO_RESULTADO == "063")//--PAGO EN PROCESO
                                {
                                    ConfirmacionPagoProduccion(sSecuencia_Adquiriente.ToString(), sFecha_Transaccion, sReferencia, sProducto, sCodigo_Transaccion.ToString(), sCodigo_Terminal,

                                                    out sCEDULARUC, out sCODIGO_AUTORIZACION, out sCODIGO_RESULTADO, out sCOD_PAGO,
                                                    out COMISION, out sDIRECCION, out sFECHA_COMPENSACION, out sFECHA_TRANSACCION,
                                                    out sFECHORA_SWITCH, out sHORA_TRANSACCION, out sMENSAJE, out sNOMBRE, out sPRODUCTO,
                                                    out sSECUENCIA_ADQUIRENTE, out sSECUENCIA_SWITCH, out sTERMINAL, out sTYPE_TRN, out VALOR_TOTAL,
                                                    out sXML_ADD_OUT, out sXML_DATA_OUT, out sXML_FACT, out sXML_REPLY_CONSULTA, out XML_REPLY_PAGOS, out sExeptionWS);

                                    if (sCODIGO_RESULTADO == "000")
                                        return;
                                    else
                                    {
                                        if (sCODIGO_RESULTADO == "063")
                                        {
                                            if (sCodigoTransaccionRev.ToString().Length != 0)//---Cuando existe el codigo de reverso debido a que no todos los productos se pueden hacer el revserso.
                                            {
                                                //--Reverso---
                                                sRequestStructura.TRACE_SW = sTraceSW;
                                                sRequestStructura.TokenData = sTokenData;
                                                sRequestStructura.XML_ADD = sXML_ADD;
                                                sRequestStructura.XML_DATA = sXML_DATA;
                                                sRequestStructura.aba_adquirente = sAbaAdquiriente;
                                                sRequestStructura.codigo_autorizacion = sCodigo_Autorizacion;
                                                sRequestStructura.codigo_terminal = sCodigo_Terminal;
                                                sRequestStructura.codigo_transaccion = sCodigoTransaccionRev;
                                                sRequestStructura.dato_factura = sDato_Factura;
                                                sRequestStructura.datos_transaccion_original = sDatos_Transaccion_Original;
                                                sRequestStructura.fecha_hora_switch = sFecha_Hora_Switch;
                                                sRequestStructura.fecha_transaccion = sFecha_Transaccion;
                                                sRequestStructura.hora_transaccion = sHora_Transccion;
                                                sRequestStructura.impuestos = sImpuestos;
                                                sRequestStructura.indicador_reverso = 7;//--reverso automatico
                                                sRequestStructura.moneda = sMoneda;
                                                sRequestStructura.nombres = sNombres;
                                                sRequestStructura.numero_contrato = sNumero_Contrato;
                                                sRequestStructura.numero_factura = sNumero_Factura;
                                                sRequestStructura.operador = sOperador;
                                                sRequestStructura.producto = sProducto;
                                                sRequestStructura.referencia = sReferencia;
                                                sRequestStructura.sbd_password = sSbd_Password;
                                                sRequestStructura.sbd_usuario = sSbd_Usuario;
                                                sRequestStructura.secuencia_adquirente = sSecuencia_Adquiriente;
                                                sRequestStructura.secuencia_switch = sSecuencia_Switch;
                                                sRequestStructura.seguridad = sSeguridad;
                                                sRequestStructura.servicio_bancario = sServicio_Bancario;
                                                sRequestStructura.valor_pagado = sValorPagado;
                                                sRequestStructura.valor_subtotal = sValorSubtotal;
                                                sRequestStructura.valor_total = sValorTotal;

                                                var tokenSourceR3 = new CancellationTokenSource();
                                                CancellationToken ctR3 = tokenSourceR3.Token;

                                                try
                                                {
                                                    var taskR3 = Task.Run(() => WS.ExecuteWebServiceSolutionAsync(sRequestStructura), ctR3);
                                                    if (taskR3.Wait(TimeSpan.FromSeconds(sTimeOUT)))
                                                    {
                                                        tokenSourceR3.Cancel();

                                                        sCEDULARUC = taskR3.Result.CEDULARUC;
                                                        sCODIGO_AUTORIZACION = taskR3.Result.CODIGO_AUTORIZACION;
                                                        sCODIGO_RESULTADO = taskR3.Result.CODIGO_RESULTADO;
                                                        sCOD_PAGO = taskR3.Result.COD_PAGO;
                                                        COMISION = taskR3.Result.COMISION;
                                                        sDIRECCION = taskR3.Result.DIRECCION;
                                                        sFECHA_COMPENSACION = taskR3.Result.FECHA_COMPENSACION;
                                                        sFECHA_TRANSACCION = taskR3.Result.FECHA_TRANSACCION;
                                                        sFECHORA_SWITCH = taskR3.Result.FECHORA_SWITCH;
                                                        sHORA_TRANSACCION = taskR3.Result.HORA_TRANSACCION;
                                                        sMENSAJE = taskR3.Result.MENSAJE;
                                                        sNOMBRE = taskR3.Result.NOMBRE;
                                                        sPRODUCTO = taskR3.Result.PRODUCTO;
                                                        sSECUENCIA_ADQUIRENTE = taskR3.Result.SECUENCIA_ADQUIRENTE;
                                                        sSECUENCIA_SWITCH = taskR3.Result.SECUENCIA_SWITCH;
                                                        sTERMINAL = taskR3.Result.TERMINAL;
                                                        sTYPE_TRN = taskR3.Result.TYPE_TRN;
                                                        VALOR_TOTAL = taskR3.Result.VALOR_TOTAL;
                                                        sXML_ADD_OUT = taskR3.Result.XML_ADD;
                                                        sXML_DATA_OUT = taskR3.Result.XML_DATA;
                                                        sXML_FACT = taskR3.Result.XML_FACT;
                                                        sXML_REPLY_CONSULTA = taskR3.Result.XML_REPLY_CONSULTA;
                                                        XML_REPLY_PAGOS = taskR3.Result.XML_REPLY_PAGOS;

                                                        sCODIGO_RESULTADO = sCODIGO_RESULTADO + "999";
                                                        sMENSAJE = sMENSAJE + "<br>" + "3 Reverso Autoamtico. Por favor realice la consulta...";
                                                    }
                                                    else
                                                    {
                                                        tokenSourceR3.Cancel();

                                                        if (ctR3.IsCancellationRequested)
                                                            throw new TaskCanceledException(taskR3);
                                                    }
                                                }
                                                catch (TaskCanceledException ex1)
                                                {
                                                    return;
                                                }
                                            }
                                            else
                                                return;

                                        }
                                        else
                                            return;
                                    }
                                }
                                else
                                {
                                    if (sCODIGO_RESULTADO == "091" || sCODIGO_RESULTADO == "093" || sCODIGO_RESULTADO == "096")
                                    {
                                        if (sCodigoTransaccionRev.ToString().Length != 0)//---Cuando existe el codigo de reverso debido a que no todos los productos se pueden hacer el revserso.
                                        {
                                            //--Reverso---
                                            sRequestStructura.TRACE_SW = sTraceSW;
                                            sRequestStructura.TokenData = sTokenData;
                                            sRequestStructura.XML_ADD = sXML_ADD;
                                            sRequestStructura.XML_DATA = sXML_DATA;
                                            sRequestStructura.aba_adquirente = sAbaAdquiriente;
                                            sRequestStructura.codigo_autorizacion = sCodigo_Autorizacion;
                                            sRequestStructura.codigo_terminal = sCodigo_Terminal;
                                            sRequestStructura.codigo_transaccion = sCodigoTransaccionRev;
                                            sRequestStructura.dato_factura = sDato_Factura;
                                            sRequestStructura.datos_transaccion_original = sDatos_Transaccion_Original;
                                            sRequestStructura.fecha_hora_switch = sFecha_Hora_Switch;
                                            sRequestStructura.fecha_transaccion = sFecha_Transaccion;
                                            sRequestStructura.hora_transaccion = sHora_Transccion;
                                            sRequestStructura.impuestos = sImpuestos;
                                            sRequestStructura.indicador_reverso = 7;//--reverso automatico
                                            sRequestStructura.moneda = sMoneda;
                                            sRequestStructura.nombres = sNombres;
                                            sRequestStructura.numero_contrato = sNumero_Contrato;
                                            sRequestStructura.numero_factura = sNumero_Factura;
                                            sRequestStructura.operador = sOperador;
                                            sRequestStructura.producto = sProducto;
                                            sRequestStructura.referencia = sReferencia;
                                            sRequestStructura.sbd_password = sSbd_Password;
                                            sRequestStructura.sbd_usuario = sSbd_Usuario;
                                            sRequestStructura.secuencia_adquirente = sSecuencia_Adquiriente;
                                            sRequestStructura.secuencia_switch = sSecuencia_Switch;
                                            sRequestStructura.seguridad = sSeguridad;
                                            sRequestStructura.servicio_bancario = sServicio_Bancario;
                                            sRequestStructura.valor_pagado = sValorPagado;
                                            sRequestStructura.valor_subtotal = sValorSubtotal;
                                            sRequestStructura.valor_total = sValorTotal;

                                            var tokenSourceR4 = new CancellationTokenSource();
                                            CancellationToken ctR4 = tokenSourceR4.Token;

                                            try
                                            {
                                                var taskR4 = Task.Run(() => WS.ExecuteWebServiceSolutionAsync(sRequestStructura), ctR4);
                                                if (taskR4.Wait(TimeSpan.FromSeconds(sTimeOUT)))
                                                {
                                                    tokenSourceR4.Cancel();

                                                    sCEDULARUC = taskR4.Result.CEDULARUC;
                                                    sCODIGO_AUTORIZACION = taskR4.Result.CODIGO_AUTORIZACION;
                                                    sCODIGO_RESULTADO = taskR4.Result.CODIGO_RESULTADO;
                                                    sCOD_PAGO = taskR4.Result.COD_PAGO;
                                                    COMISION = taskR4.Result.COMISION;
                                                    sDIRECCION = taskR4.Result.DIRECCION;
                                                    sFECHA_COMPENSACION = taskR4.Result.FECHA_COMPENSACION;
                                                    sFECHA_TRANSACCION = taskR4.Result.FECHA_TRANSACCION;
                                                    sFECHORA_SWITCH = taskR4.Result.FECHORA_SWITCH;
                                                    sHORA_TRANSACCION = taskR4.Result.HORA_TRANSACCION;
                                                    sMENSAJE = taskR4.Result.MENSAJE;
                                                    sNOMBRE = taskR4.Result.NOMBRE;
                                                    sPRODUCTO = taskR4.Result.PRODUCTO;
                                                    sSECUENCIA_ADQUIRENTE = taskR4.Result.SECUENCIA_ADQUIRENTE;
                                                    sSECUENCIA_SWITCH = taskR4.Result.SECUENCIA_SWITCH;
                                                    sTERMINAL = taskR4.Result.TERMINAL;
                                                    sTYPE_TRN = taskR4.Result.TYPE_TRN;
                                                    VALOR_TOTAL = taskR4.Result.VALOR_TOTAL;
                                                    sXML_ADD_OUT = taskR4.Result.XML_ADD;
                                                    sXML_DATA_OUT = taskR4.Result.XML_DATA;
                                                    sXML_FACT = taskR4.Result.XML_FACT;
                                                    sXML_REPLY_CONSULTA = taskR4.Result.XML_REPLY_CONSULTA;
                                                    XML_REPLY_PAGOS = taskR4.Result.XML_REPLY_PAGOS;

                                                    sCODIGO_RESULTADO = sCODIGO_RESULTADO + "99";
                                                    sMENSAJE = sMENSAJE + "<br>" + "4 Reverso Autoamtico. Por favor realice la consulta...";
                                                }
                                                else
                                                {
                                                    tokenSourceR4.Cancel();

                                                    if (ctR4.IsCancellationRequested)
                                                        throw new TaskCanceledException(taskR4);
                                                }
                                            }
                                            catch (TaskCanceledException ex1)
                                            {
                                                return;
                                            }

                                        }
                                        else
                                            return;
                                    }
                                    else
                                        return;
                                }
                            }
                        }
                    }

                    if (sTipoTrama == "R")
                    {
                        var tokenSourceR5 = new CancellationTokenSource();
                        CancellationToken ctR5 = tokenSourceR5.Token;

                        try
                        {
                            var taskR5 = Task.Run(() => WS.ExecuteWebServiceSolutionAsync(sRequestStructura), ctR5);
                            if (taskR5.Wait(TimeSpan.FromSeconds(sTimeOUT)))
                            {
                                tokenSourceR5.Cancel();

                                sCEDULARUC = taskR5.Result.CEDULARUC;
                                sCODIGO_AUTORIZACION = taskR5.Result.CODIGO_AUTORIZACION;
                                sCODIGO_RESULTADO = taskR5.Result.CODIGO_RESULTADO;
                                sCOD_PAGO = taskR5.Result.COD_PAGO;
                                COMISION = taskR5.Result.COMISION;
                                sDIRECCION = taskR5.Result.DIRECCION;
                                sFECHA_COMPENSACION = taskR5.Result.FECHA_COMPENSACION;
                                sFECHA_TRANSACCION = taskR5.Result.FECHA_TRANSACCION;
                                sFECHORA_SWITCH = taskR5.Result.FECHORA_SWITCH;
                                sHORA_TRANSACCION = taskR5.Result.HORA_TRANSACCION;
                                sMENSAJE = taskR5.Result.MENSAJE;
                                sNOMBRE = taskR5.Result.NOMBRE;
                                sPRODUCTO = taskR5.Result.PRODUCTO;
                                sSECUENCIA_ADQUIRENTE = taskR5.Result.SECUENCIA_ADQUIRENTE;
                                sSECUENCIA_SWITCH = taskR5.Result.SECUENCIA_SWITCH;
                                sTERMINAL = taskR5.Result.TERMINAL;
                                sTYPE_TRN = taskR5.Result.TYPE_TRN;
                                VALOR_TOTAL = taskR5.Result.VALOR_TOTAL;
                                sXML_ADD_OUT = taskR5.Result.XML_ADD;
                                sXML_DATA_OUT = taskR5.Result.XML_DATA;
                                sXML_FACT = taskR5.Result.XML_FACT;
                                sXML_REPLY_CONSULTA = taskR5.Result.XML_REPLY_CONSULTA;
                                XML_REPLY_PAGOS = taskR5.Result.XML_REPLY_PAGOS;

                                //--- 091 Autorizador OFFLINE
                                //--- 093 Timeout
                                //--- 096 Error interno

                                if (sCODIGO_RESULTADO == "091" || sCODIGO_RESULTADO == "093" || sCODIGO_RESULTADO == "096")
                                {
                                    ConfirmacionPagoProduccion(sSecuencia_Adquiriente.ToString(), sFecha_Transaccion, sReferencia, sProducto, sCodigo_Transaccion.ToString(), sCodigo_Terminal,

                                                                out sCEDULARUC, out sCODIGO_AUTORIZACION, out sCODIGO_RESULTADO, out sCOD_PAGO,
                                                                out COMISION, out sDIRECCION, out sFECHA_COMPENSACION, out sFECHA_TRANSACCION,
                                                                out sFECHORA_SWITCH, out sHORA_TRANSACCION, out sMENSAJE, out sNOMBRE, out sPRODUCTO,
                                                                out sSECUENCIA_ADQUIRENTE, out sSECUENCIA_SWITCH, out sTERMINAL, out sTYPE_TRN, out VALOR_TOTAL,
                                                                out sXML_ADD_OUT, out sXML_DATA_OUT, out sXML_FACT, out sXML_REPLY_CONSULTA, out XML_REPLY_PAGOS, out sExeptionWS);

                                    if (sCODIGO_RESULTADO == "062")
                                        return;
                                    else
                                    {
                                        //--Reverso---
                                        sRequestStructura.TRACE_SW = sTraceSW;
                                        sRequestStructura.TokenData = sTokenData;
                                        sRequestStructura.XML_ADD = sXML_ADD;
                                        sRequestStructura.XML_DATA = sXML_DATA;
                                        sRequestStructura.aba_adquirente = sAbaAdquiriente;
                                        sRequestStructura.codigo_autorizacion = sCodigo_Autorizacion;
                                        sRequestStructura.codigo_terminal = sCodigo_Terminal;
                                        sRequestStructura.codigo_transaccion = sCodigoTransaccionRev;
                                        sRequestStructura.dato_factura = sDato_Factura;
                                        sRequestStructura.datos_transaccion_original = sDatos_Transaccion_Original;
                                        sRequestStructura.fecha_hora_switch = sFecha_Hora_Switch;
                                        sRequestStructura.fecha_transaccion = sFecha_Transaccion;
                                        sRequestStructura.hora_transaccion = sHora_Transccion;
                                        sRequestStructura.impuestos = sImpuestos;
                                        sRequestStructura.indicador_reverso = 7;//--reverso automatico
                                        sRequestStructura.moneda = sMoneda;
                                        sRequestStructura.nombres = sNombres;
                                        sRequestStructura.numero_contrato = sNumero_Contrato;
                                        sRequestStructura.numero_factura = sNumero_Factura;
                                        sRequestStructura.operador = sOperador;
                                        sRequestStructura.producto = sProducto;
                                        sRequestStructura.referencia = sReferencia;
                                        sRequestStructura.sbd_password = sSbd_Password;
                                        sRequestStructura.sbd_usuario = sSbd_Usuario;
                                        sRequestStructura.secuencia_adquirente = sSecuencia_Adquiriente;
                                        sRequestStructura.secuencia_switch = sSecuencia_Switch;
                                        sRequestStructura.seguridad = sSeguridad;
                                        sRequestStructura.servicio_bancario = sServicio_Bancario;
                                        sRequestStructura.valor_pagado = sValorPagado;
                                        sRequestStructura.valor_subtotal = sValorSubtotal;
                                        sRequestStructura.valor_total = sValorTotal;

                                        var tokenSourceR6 = new CancellationTokenSource();
                                        CancellationToken ctR6 = tokenSourceR6.Token;

                                        for (int i = 0; i < 3; i++)
                                        {
                                            try
                                            {
                                                var taskR6 = Task.Run(() => WS.ExecuteWebServiceSolutionAsync(sRequestStructura), ctR6);
                                                if (taskR6.Wait(TimeSpan.FromSeconds(sTimeOUT)))
                                                {
                                                    tokenSourceR6.Cancel();

                                                    sCEDULARUC = taskR6.Result.CEDULARUC;
                                                    sCODIGO_AUTORIZACION = taskR6.Result.CODIGO_AUTORIZACION;
                                                    sCODIGO_RESULTADO = taskR6.Result.CODIGO_RESULTADO;
                                                    sCOD_PAGO = taskR6.Result.COD_PAGO;
                                                    COMISION = taskR6.Result.COMISION;
                                                    sDIRECCION = taskR6.Result.DIRECCION;
                                                    sFECHA_COMPENSACION = taskR6.Result.FECHA_COMPENSACION;
                                                    sFECHA_TRANSACCION = taskR6.Result.FECHA_TRANSACCION;
                                                    sFECHORA_SWITCH = taskR6.Result.FECHORA_SWITCH;
                                                    sHORA_TRANSACCION = taskR6.Result.HORA_TRANSACCION;
                                                    sMENSAJE = taskR6.Result.MENSAJE;
                                                    sNOMBRE = taskR6.Result.NOMBRE;
                                                    sPRODUCTO = taskR6.Result.PRODUCTO;
                                                    sSECUENCIA_ADQUIRENTE = taskR6.Result.SECUENCIA_ADQUIRENTE;
                                                    sSECUENCIA_SWITCH = taskR6.Result.SECUENCIA_SWITCH;
                                                    sTERMINAL = taskR6.Result.TERMINAL;
                                                    sTYPE_TRN = taskR6.Result.TYPE_TRN;
                                                    VALOR_TOTAL = taskR6.Result.VALOR_TOTAL;
                                                    sXML_ADD_OUT = taskR6.Result.XML_ADD;
                                                    sXML_DATA_OUT = taskR6.Result.XML_DATA;
                                                    sXML_FACT = taskR6.Result.XML_FACT;
                                                    sXML_REPLY_CONSULTA = taskR6.Result.XML_REPLY_CONSULTA;
                                                    XML_REPLY_PAGOS = taskR6.Result.XML_REPLY_PAGOS;

                                                    sCODIGO_RESULTADO = sCODIGO_RESULTADO + "999";
                                                    sMENSAJE = sMENSAJE + "<br>" + "6 Reverso Autoamtico. Por favor realice la consulta...";
                                                }
                                                else
                                                {
                                                    tokenSourceR6.Cancel();

                                                    if (ctR6.IsCancellationRequested)
                                                        throw new TaskCanceledException(taskR6);
                                                }
                                            }
                                            catch (TaskCanceledException ex1)
                                            {
                                                return;
                                            }
                                        }
                                    }
                                }
                                else
                                    return;
                            }
                            else
                            {
                                tokenSourceR5.Cancel();

                                if (ctR5.IsCancellationRequested)
                                    throw new TaskCanceledException(taskR5);
                            }
                        }
                        catch (TaskCanceledException ex1)
                        {
                            return;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                log.Info("|Exception WS: " + ex + "|");
                if (sTipoTrama == "P")
                {
                    log.Info("|Exception WS E:" + ex + " |REFERENCIA: " + sReferencia + " |PRODUCTO: " + sProducto + " |TRANSACCION: " + sCodigo_Transaccion.ToString() + " |SECUENCIA: " + sSecuencia_Adquiriente.ToString() + " |TERMINAL: " + sCodigo_Terminal + "|");
                    ConfirmacionPagoProduccion(sSecuencia_Adquiriente.ToString(), sFecha_Transaccion, sReferencia, sProducto, sCodigo_Transaccion.ToString(), sCodigo_Terminal,
                                    out sCEDULARUC, out sCODIGO_AUTORIZACION, out sCODIGO_RESULTADO, out sCOD_PAGO,
                                    out COMISION, out sDIRECCION, out sFECHA_COMPENSACION, out sFECHA_TRANSACCION,
                                    out sFECHORA_SWITCH, out sHORA_TRANSACCION, out sMENSAJE, out sNOMBRE, out sPRODUCTO,
                                    out sSECUENCIA_ADQUIRENTE, out sSECUENCIA_SWITCH, out sTERMINAL, out sTYPE_TRN, out VALOR_TOTAL,
                                    out sXML_ADD_OUT, out sXML_DATA_OUT, out sXML_FACT, out sXML_REPLY_CONSULTA, out XML_REPLY_PAGOS, out sExeptionWS);
                    log.Info("|Exception WS S: CODIGO: " + sCODIGO_RESULTADO + " |MENSAJE: " + sMENSAJE + " |SECUENCIA: " + sSecuencia_Adquiriente + "|");
                    if (sCODIGO_RESULTADO == "000")
                        return;
                    else
                    {
                        if (sCODIGO_RESULTADO == "063")//--PAGO EN PROCESO
                        {
                            ConfirmacionPagoProduccion(sSecuencia_Adquiriente.ToString(), sFecha_Transaccion, sReferencia, sProducto, sCodigo_Transaccion.ToString(), sCodigo_Terminal,

                                            out sCEDULARUC, out sCODIGO_AUTORIZACION, out sCODIGO_RESULTADO, out sCOD_PAGO,
                                            out COMISION, out sDIRECCION, out sFECHA_COMPENSACION, out sFECHA_TRANSACCION,
                                            out sFECHORA_SWITCH, out sHORA_TRANSACCION, out sMENSAJE, out sNOMBRE, out sPRODUCTO,
                                            out sSECUENCIA_ADQUIRENTE, out sSECUENCIA_SWITCH, out sTERMINAL, out sTYPE_TRN, out VALOR_TOTAL,
                                            out sXML_ADD_OUT, out sXML_DATA_OUT, out sXML_FACT, out sXML_REPLY_CONSULTA, out XML_REPLY_PAGOS, out sExeptionWS);

                            if (sCODIGO_RESULTADO == "000")
                                return;

                        }
                    }
                }

                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                sExeptionWS = "Exception : " + ex + "Número de Línea: " + linea;
            }
        }

        public void ConfirmacionPagoProduccion(string sSecuencia_Adquirente, string sFecha, string sReferencia, string sProducto, string sType_Trn, string sTerminal,

                                     out string sCEDULARUC, out string sCODIGO_AUTORIZACION, out string sCODIGO_RESULTADO, out string sCOD_PAGO, out Decimal sCOMISION,
                                     out string sDIRECCION, out string sFECHA_COMPENSACION, out string sFECHA_TRANSACCION, out string sFECHORA_SWITCH,
                                     out string sHORA_TRANSACCION, out string sMENSAJE, out string sNOMBRE, out string sPRODUCTO, out string sSECUENCIA_ADQUIRENTE,
                                     out string sSECUENCIA_SWITCH, out string sTERMINAL, out string sTYPE_TRN, out Decimal sVALOR_TOTAL, out string sXML_ADD,
                                     out string sXML_DATA, out string sXML_FACT, out string sXML_REPLY_CONSULTA, out string sXML_REPLY_PAGOS, out string sExeptionWS)
        {
            sCEDULARUC = ""; sCODIGO_AUTORIZACION = ""; sCODIGO_RESULTADO = ""; sCOD_PAGO = ""; sCOMISION = 0;
            sDIRECCION = ""; sFECHA_COMPENSACION = ""; sFECHA_TRANSACCION = ""; sFECHORA_SWITCH = "";
            sHORA_TRANSACCION = ""; sMENSAJE = ""; sNOMBRE = ""; sPRODUCTO = ""; sSECUENCIA_ADQUIRENTE = "";
            sSECUENCIA_SWITCH = ""; sTERMINAL = ""; sTYPE_TRN = ""; sVALOR_TOTAL = 0; sXML_ADD = "";
            sXML_DATA = ""; sXML_FACT = ""; sXML_REPLY_CONSULTA = ""; sXML_REPLY_PAGOS = ""; sExeptionWS = "";

            try
            {
                ServicesConfirmacionPago.ConfirmaTransaccionClient WS = new ServicesConfirmacionPago.ConfirmaTransaccionClient();

                ServicesConfirmacionPago.DatosConfirmacion sRequestStructura = new ServicesConfirmacionPago.DatosConfirmacion();
                ServicesConfirmacionPago.Reply_SW sReplyStructure = new ServicesConfirmacionPago.Reply_SW();
                
                sRequestStructura.Secuencia_Adquirente = sSecuencia_Adquirente.PadLeft(6, '0');
                sRequestStructura.Fecha = sFecha;
                sRequestStructura.Referencia = sReferencia;
                sRequestStructura.Producto = sProducto;
                sRequestStructura.Type_Trn = sType_Trn.PadLeft(6, '0');
                sRequestStructura.Terminal = sTerminal;

                log.Info("|CONFIRMACION TRX:" + " |SECUENCIA: " + sSecuencia_Adquirente.PadLeft(6, '0') + " |FECHA:" + sFecha +
                         " |REFERENCIA:" + sReferencia + " |PRODUCTO: " + sType_Trn.PadLeft(6, '0') + " |TERMINAL: " + sTerminal + "|");

                for (int i = 0; i < 6; i++)
                {
                    sReplyStructure = WS.ConfirmacionTransaccion(sRequestStructura);

                    sCEDULARUC = sReplyStructure.CEDULARUC;
                    sCODIGO_AUTORIZACION = sReplyStructure.CODIGO_AUTORIZACION;
                    sCODIGO_RESULTADO = sReplyStructure.CODIGO_RESULTADO;
                    sCOD_PAGO = sReplyStructure.COD_PAGO;
                    sCOMISION = sReplyStructure.COMISION;
                    sDIRECCION = sReplyStructure.DIRECCION;
                    sFECHA_COMPENSACION = sReplyStructure.FECHA_COMPENSACION;
                    sFECHA_TRANSACCION = sReplyStructure.FECHA_TRANSACCION;
                    sFECHORA_SWITCH = sReplyStructure.FECHORA_SWITCH;
                    sHORA_TRANSACCION = sReplyStructure.HORA_TRANSACCION;
                    sMENSAJE = sReplyStructure.MENSAJE;
                    sNOMBRE = sReplyStructure.NOMBRE;
                    sPRODUCTO = sReplyStructure.PRODUCTO;
                    sSECUENCIA_ADQUIRENTE = sReplyStructure.SECUENCIA_ADQUIRENTE;
                    sSECUENCIA_SWITCH = sReplyStructure.SECUENCIA_SWITCH;
                    sTERMINAL = sReplyStructure.TERMINAL;
                    sTYPE_TRN = sReplyStructure.TYPE_TRN;
                    sVALOR_TOTAL = sReplyStructure.VALOR_TOTAL;
                    sXML_ADD = sReplyStructure.XML_ADD;
                    sXML_DATA = sReplyStructure.XML_DATA;
                    sXML_FACT = sReplyStructure.XML_FACT;
                    sXML_REPLY_CONSULTA = sReplyStructure.XML_REPLY_CONSULTA;
                    sXML_REPLY_PAGOS = sReplyStructure.XML_REPLY_PAGOS;

                    if (sCODIGO_RESULTADO == "000")
                    {
                        log.Info("|CONFIRMACION TRX: CODIGO: " + sCODIGO_RESULTADO + " |MENSAJE: " + sMENSAJE + " |SECUENCIA: " + sSECUENCIA_ADQUIRENTE + "|");
                        break;
                    }
                    else
                    {
                        log.Info("|CONFIRMACION TRX: CODIGO: " + sCODIGO_RESULTADO + " |MENSAJE: " + sMENSAJE + " |SECUENCIA: " + sSECUENCIA_ADQUIRENTE + "|");
                        if (sCODIGO_RESULTADO.Trim() == "091" || sCODIGO_RESULTADO.Trim() == "093" || sCODIGO_RESULTADO.Trim() == "096" || sCODIGO_RESULTADO.Trim() == "063")
                            Thread.Sleep(20000);
                        else
                            break;
                    }
                }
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

                sExeptionWS = "Exception : " + ex + "Número de Línea: " + linea;
            }
        }
    }
}
