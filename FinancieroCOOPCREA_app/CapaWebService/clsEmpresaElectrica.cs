using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CapaWebService;
using System.Data;
using System.Threading;
using System.Net;
using System.Security.Cryptography.X509Certificates;
using System.Net.Security;
using System.Threading.Tasks;

namespace CapaWebService
{
    //******Autor: Walter Acevedo

    public class clsEmpresaElectrica
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        //*******************FUNCION PARA OBTEBER EL MONTO TOTAL(VENCIDAS O NO VENCIDAS)**************************+
        public void ConsultPatidasAbiertas(string sUsuario, string sContraseña, string sID, DateTime sFecha, string sCodCajera, string sCodEmpresa, string sContractAccID, int sTimeOUT, out string sConAccID,
                                            out string sPartyReference, out string sPartyFormatName, out string sCompanyCode, out string sBusinessArea,
                                            out string sAmountTotOpen, out string sAmountTotOverdue, out string sErrorType, out string sErrorID, out string sErrorNumber,
                                            out string sErrorMessge, out string sErrorLogNo, out string sErrorLogMsgNo, out string sErrorMessageV1,
                                            out string sErrorMessageV2, out string sErrorMessageV3, out string sErrorMessageV4, out string sErrorParameter,
                                            out int sErrorRow, out string sErrorField, out string sErrorSystem,out string sExceptionWS)
        {

            System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            var tokenSource2 = new CancellationTokenSource();
            CancellationToken ct = tokenSource2.Token;

            sConAccID = ""; sPartyReference = ""; sPartyFormatName = ""; sCompanyCode = ""; sBusinessArea = ""; sAmountTotOpen = ""; sAmountTotOverdue = "";
            sErrorType = ""; sErrorID = ""; sErrorNumber = ""; sErrorMessge = ""; sErrorLogNo = ""; sErrorLogMsgNo = ""; sErrorMessageV1 = ""; sErrorMessageV2 = "";
            sErrorMessageV3 = ""; sErrorMessageV4 = ""; sErrorParameter = ""; sErrorRow = 0; sErrorField = ""; sErrorSystem = ""; sExceptionWS = "";

            try
            {
                string[] Datos = new string[20];

                string guid = Guid.NewGuid().ToString();
                ConsultaPartidasAbiertas.SI_OpenSummary_Sync_OutService WS = new ConsultaPartidasAbiertas.SI_OpenSummary_Sync_OutService(sUsuario, sContraseña, guid);
                WS.PreAuthenticate = true;
                log.Info(guid + " -- " + WS.Url);
                //WS.Credentials = new System.Net.NetworkCredential(sUsuario, sContraseña);

                ConsultaPartidasAbiertas.BusinessDocumentMessageID Id = new ConsultaPartidasAbiertas.BusinessDocumentMessageID();
                ConsultaPartidasAbiertas.BusinessDocumentMessageHeader DatosCab = new ConsultaPartidasAbiertas.BusinessDocumentMessageHeader();
                ConsultaPartidasAbiertas.BusinessTransactionDocumentID CPId = new ConsultaPartidasAbiertas.BusinessTransactionDocumentID();
                ConsultaPartidasAbiertas.BusinessTransactionDocumentID CPRef = new ConsultaPartidasAbiertas.BusinessTransactionDocumentID();
                ConsultaPartidasAbiertas.CashPointOpenItemSummaryByElementsQueryMessage Send = new ConsultaPartidasAbiertas.CashPointOpenItemSummaryByElementsQueryMessage();
                ConsultaPartidasAbiertas.CashPointOpenItemSummaryByElementsQuery Param = new ConsultaPartidasAbiertas.CashPointOpenItemSummaryByElementsQuery();

                Id.Value = sID;

                DatosCab.ID = Id;
                DatosCab.CreationDateTime = sFecha;//fecha actual

                CPId.Value = sCodCajera;//"CAEX-C02-PR-1002";//codigo de la cajera
                CPRef.Value = sCodEmpresa;//"OFEX-C02-1002-CENTROSUR";//codigo de la empresa electrica
                string[] ConAccId = new string[1];
                ConAccId[0] = sContractAccID;//"200000114690";//codigo de contrato

                string[] IdLegacy = new string[1];
                IdLegacy[0] = "";

                Send.MessageHeader = DatosCab;

                Param.CashPointReferenceID = CPId;
                Param.CashPointOfficeReferenceID = CPRef;
                Param.SelectionCAorLegacy = ConAccId;
                Param.SelectionContractAccountIDLegacy = IdLegacy;

                ServicePointManager.ServerCertificateValidationCallback = delegate (object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { return true; };

                Send.CashPointOpenItemSummaryByElementsQuery = Param;

                try
                {
                    //ConsultaPartidasAbiertas.DT_opensummary_In Consulta = WS.SI_OpenSummary_Sync_Out(Send);

                    log.Info("C_REQUEST |USUARIO: " + sUsuario + " |CONTRASENA: " + sContraseña + "| CUENTA_CONTRATO: " + sContractAccID + " |FECHA_HORA:" + System.DateTime.Now);
                    var task = Task.Run(() => WS.SI_OpenSummary_Sync_Out(Send), ct);
                    if (task.Wait(TimeSpan.FromSeconds(sTimeOUT)))
                    {
                        ConsultaPartidasAbiertas.DT_opensummary_InReturn[] RetornaError = task.Result.Return;
                        ConsultaPartidasAbiertas.DT_opensummary_InOpen_Summary[] RetornaValores = task.Result.Open_Summary;

                        if (RetornaError == null)
                        {
                            sConAccID = RetornaValores[0].Contract_AccountID.ToString();
                            sPartyReference = RetornaValores[0].Party_Reference.ToString();
                            sPartyFormatName = RetornaValores[0].Party_Formatted_Name;
                            sCompanyCode = RetornaValores[0].Company_Code;
                            sBusinessArea = RetornaValores[0].Business_Area.ToString();
                            sAmountTotOpen = RetornaValores[0].Amount_Total_Open.ToString();
                            sAmountTotOverdue = RetornaValores[0].Amount_Total_Overdue.ToString();

                            log.Info("C_RESPONSE |USUARIO: " + sUsuario + " |CONTRASENA: " + sContraseña + "|CUENTA_CONTRATO: " + sConAccID + "|NOMBRE: " + sPartyFormatName + "|VALOR: " + sAmountTotOpen + " |VALOROVERDUCE: " + sAmountTotOverdue + " |FECHA_HORA:" + System.DateTime.Now);
                            return;
                        }
                        else
                        {
                            sErrorType = RetornaError[0].Type;
                            sErrorID = RetornaError[0].Id;
                            sErrorNumber = RetornaError[0].Number;
                            sErrorMessge = RetornaError[0].Message;
                            sErrorLogNo = RetornaError[0].Log_No;
                            sErrorLogMsgNo = RetornaError[0].Log_Msg_No;
                            sErrorMessageV1 = RetornaError[0].Message_V1;
                            sErrorMessageV2 = RetornaError[0].Message_V2;
                            sErrorMessageV3 = RetornaError[0].Message_V3;
                            sErrorMessageV4 = RetornaError[0].Message_V4;
                            sErrorParameter = RetornaError[0].Parameter;
                            sErrorRow = RetornaError[0].Row;
                            sErrorField = RetornaError[0].Field;
                            sErrorSystem = RetornaError[0].SYSTEM;

                            log.Info("C_RESPONSE |USUARIO: " + sUsuario + " |CONTRASENA: " + sContraseña + "|CUENTA_CONTRATO: " + sContractAccID + "|MENSAJE_ERROR: " + sErrorType + " - " + sErrorMessge + " |FECHA_HORA:" + System.DateTime.Now);
                        }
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
                    sExceptionWS = "Exception TIMEOUT CONSULTA: " + ex;

                    log.Info("C_RESPONSE |USUARIO: " + sUsuario + " |CONTRASENA: " + sContraseña + "|CUENTA_CONTRATO: " + sContractAccID + "|MENSAJE_ERROR: " + sExceptionWS + " |FECHA_HORA:" + System.DateTime.Now);
                }
            }
            catch (Exception ex)
            {
                sExceptionWS = "Exception WS: CONSULTA: " + ex;

                log.Info("C_RESPONSE |USUARIO: " + sUsuario + " |CONTRASENA: " + sContraseña + "|CUENTA_CONTRATO: " + sContractAccID + "|MENSAJE_ERROR: " + sExceptionWS + " |FECHA_HORA:" + System.DateTime.Now);
            }
        }

        //*******************FUNCION CONSULTA MULTIPLE**************************+
        public void ConsultMultiple(string sUsuario, string sContraseña, string sID, DateTime sFecha, string sCodCajera, string sCodEmpresa, string sContractAccID, DataSet dsDatos, out string sConAccID,
                                     out string sPartyReference, out string sPartyFormatName, out string sCompanyCode, out string sBusinessArea,
                                     out string sAmountTotOpen, out string sAmountTotOverdue, out string sErrorType, out string sErrorID, out string sErrorNumber,
                                     out string sErrorMessge, out string sErrorLogNo, out string sErrorLogMsgNo, out string sErrorMessageV1,
                                     out string sErrorMessageV2, out string sErrorMessageV3, out string sErrorMessageV4, out string sErrorParameter,
                                     out int sErrorRow, out string sErrorField, out string sErrorSystem)
        {
            sConAccID = ""; sPartyReference = ""; sPartyFormatName = ""; sCompanyCode = ""; sBusinessArea = ""; sAmountTotOpen = ""; sAmountTotOverdue = "";
            sErrorType = ""; sErrorID = ""; sErrorNumber = ""; sErrorMessge = ""; sErrorLogNo = ""; sErrorLogMsgNo = ""; sErrorMessageV1 = ""; sErrorMessageV2 = "";
            sErrorMessageV3 = ""; sErrorMessageV4 = ""; sErrorParameter = ""; sErrorRow = 0; sErrorField = ""; sErrorSystem = "";

            System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            string[] Datos = new string[20];
            string guid = Guid.NewGuid().ToString();
            ConsultaMultiple.SI_OpenSummary_Sync_OutService WS = new ConsultaMultiple.SI_OpenSummary_Sync_OutService(sUsuario, sContraseña, guid);
            WS.PreAuthenticate = true;
            log.Info(guid + " -- " + WS.Url);
            //WS.Credentials = new System.Net.NetworkCredential(sUsuario, sContraseña);

            ConsultaMultiple.BusinessDocumentMessageID Id = new ConsultaMultiple.BusinessDocumentMessageID();
            ConsultaMultiple.BusinessDocumentMessageHeader DatosCab = new ConsultaMultiple.BusinessDocumentMessageHeader();
            ConsultaMultiple.BusinessTransactionDocumentID CPId = new ConsultaMultiple.BusinessTransactionDocumentID();
            ConsultaMultiple.BusinessTransactionDocumentID CPRef = new ConsultaMultiple.BusinessTransactionDocumentID();
            ConsultaMultiple.CashPointOpenItemSummaryByElementsQueryMessage Send = new ConsultaMultiple.CashPointOpenItemSummaryByElementsQueryMessage();
            ConsultaMultiple.CashPointOpenItemSummaryByElementsQuery Param = new ConsultaMultiple.CashPointOpenItemSummaryByElementsQuery();

            Id.Value = sID;

            DatosCab.ID = Id;
            DatosCab.CreationDateTime = System.DateTime.Now;//sFecha;//fecha actual

            CPId.Value = sCodCajera;//"CAEX-C02-PR-1002";//codigo de la cajera
            CPRef.Value = sCodEmpresa;//"OFEX-C02-1002-CENTROSUR";//codigo de la empresa electrica
            int dsNumReg;
            dsNumReg = dsDatos.Tables[0].Rows.Count;
            string[] ConAccId = new string[dsNumReg];

            for (int i = 0; i < dsNumReg; i++)
            {
                ConAccId[i] = dsDatos.Tables[0].Rows[i]["CUENTA"].ToString();//sContractAccID;//"200000114690";//codigo de contrato
            }
            string[] IdLegacy = new string[1];
            IdLegacy[0] = "";

            Send.MessageHeader = DatosCab;

            Param.CashPointReferenceID = CPId;
            Param.CashPointOfficeReferenceID = CPRef;
            Param.SelectionCAorLegacy = ConAccId;
            Param.SelectionContractAccountIDLegacy = IdLegacy;

            Send.CashPointOpenItemSummaryByElementsQuery = Param;

            //ConsultaMultiple.DT_opensummary_InOpen_Summary[] RetornaValores = WS.SI_OpenSummary_Sync_Out(Send);

            DataSet dsInfo = new DataSet();

            DataTable dt = new DataTable("DATOS");
            DataColumn columds1 = dt.Columns.Add("NUMERO_CONTRATO", typeof(string));
            DataColumn columds2 = dt.Columns.Add("PARTY_REFERENCE", typeof(string));
            DataColumn columds3 = dt.Columns.Add("NOMBRES", typeof(string));
            DataColumn columds4 = dt.Columns.Add("CODE_COMPANY", typeof(string));
            DataColumn columds5 = dt.Columns.Add("BUSINESS_AREA", typeof(string));
            DataColumn columds6 = dt.Columns.Add("AMOUNT_TOTAL_OPEN", typeof(string));

            DataRow rowds = dt.NewRow();

            dt.Rows.Add(rowds);

            //if (RetornaError == null)
            //{
            /*for (int j = 0; j < RetornaValores.Length; j++)
            {
                dt.Rows[j]["NUMERO_CONTRATO"] = RetornaValores[j].Contract_AccountID.ToString();
                dt.Rows[j]["PARTY_REFERENCE"] = RetornaValores[j].Party_Reference.ToString();
                dt.Rows[j]["NOMBRES"] = RetornaValores[j].Party_Formatted_Name;
                dt.Rows[j]["CODE_COMPANY"] = RetornaValores[j].Company_Code;
                dt.Rows[j]["BUSINESS_AREA"] = RetornaValores[j].Business_Area.ToString();
                dt.Rows[j]["AMOUNT_TOTAL_OPEN"] = RetornaValores[j].Amount_Total_Open.ToString();

                return;
            }*/
            dsInfo.Tables.Add(dt);
            //}
            //else
            //{
            /*sErrorType = RetornaError[0].Type;
            sErrorID = RetornaError[0].Id;
            sErrorNumber = RetornaError[0].Number;
            sErrorMessge = RetornaError[0].Message;
            sErrorLogNo = RetornaError[0].Log_No;
            sErrorLogMsgNo = RetornaError[0].Log_Msg_No;
            sErrorMessageV1 = RetornaError[0].Message_V1;
            sErrorMessageV2 = RetornaError[0].Message_V2;
            sErrorMessageV3 = RetornaError[0].Message_V3;
            sErrorMessageV4 = RetornaError[0].Message_V4;
            sErrorParameter = RetornaError[0].Parameter;
            sErrorRow = RetornaError[0].Row;
            sErrorField = RetornaError[0].Field;
            sErrorSystem = RetornaError[0].SYSTEM;*/
            //}
        }


        //*************************FUNCION PARA REALIZAR LOS PAGOS EN EFECTIVO**********************
        public void PagoEfectivo(string sUsuario, string sContraseña, string sID, DateTime sFecha, string sCahsPointRefeID, string sCahsPointRefeIDOffi, string sCahsPointRefeIDGroup,
                                 string sTransaID, Decimal sMonto, string sMoneda, DateTime sFechaValueDate, string sItemText, string sContracAcountID, int sTimeOUT, out string sType,
                                 out string sIden, out string sNumber, out string sMensaje, out string sLog_no, out string sLog_Msg_no, out string sMensaje_v1,
                                 out string sMensaje_v2, out string sMensaje_v3, out string sMensaje_v4, out string sParametro, out string sRow, out string sFiel,
                                 out string sSystem, out string sExceptionWS)
        {
            sType = ""; sIden = ""; sNumber = ""; sMensaje = ""; sLog_no = ""; sLog_Msg_no = ""; sMensaje_v1 = ""; sMensaje_v2 = ""; sMensaje_v3 = "";
            sMensaje_v4 = ""; sParametro = ""; sRow = ""; sFiel = ""; sSystem = ""; sExceptionWS = "";
            string sErrorAnulacion;

            System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            try
            {
                var tokenSource2 = new CancellationTokenSource();
                CancellationToken ct = tokenSource2.Token;
                string guid = Guid.NewGuid().ToString();
                Pago.CashPointPaymentCreateNotification_OutService WS = new Pago.CashPointPaymentCreateNotification_OutService(sUsuario, sContraseña, guid);
                WS.PreAuthenticate = true;
                log.Info(guid + " -- " + WS.Url);
                //WS.Credentials = new System.Net.NetworkCredential(sUsuario, sContraseña);

                Pago.CashPointPaymentCreateNotificationMessage send = new Pago.CashPointPaymentCreateNotificationMessage();
                Pago.CashPointPayment Param = new Pago.CashPointPayment();
                Pago.CashPointPayment[] Param1 = new Pago.CashPointPayment[1];
                Pago.BusinessDocumentMessageID Id = new Pago.BusinessDocumentMessageID();
                Pago.BusinessDocumentMessageHeader DatosCab = new Pago.BusinessDocumentMessageHeader();

                Pago.BusinessTransactionDocumentID RefID = new Pago.BusinessTransactionDocumentID();
                Pago.BusinessTransactionDocumentID OfiID = new Pago.BusinessTransactionDocumentID();
                Pago.BusinessTransactionDocumentID TransIden = new Pago.BusinessTransactionDocumentID();
                Pago.Amount PagoMonto = new Pago.Amount();

                string[] Val = new string[1];
                Id.Value = sID;
                DatosCab.ID = Id;
                DatosCab.CreationDateTime = sFecha;
                RefID.Value = sCahsPointRefeID;
                OfiID.Value = sCahsPointRefeIDOffi;
                TransIden.Value = sTransaID;
                PagoMonto.Value = sMonto;

                send.MessageHeader = DatosCab;
                Param.CashPointReferenceID = RefID;
                Param.CashPointOfficeReferenceID = OfiID;
                Param.CashPointPaymentGroupReferenceID = sCahsPointRefeIDGroup;
                Param.PaymentTransactionID = TransIden;
                Param.PaymentAmount = PagoMonto;
                Param.PaymentAmount.currencyCode = sMoneda;
                Param.ValueDate = sFechaValueDate;
                Param.ItemText = sItemText;
                Param.PayerContractAccountID = sContracAcountID;//PayerContractAccountID

                ServicePointManager.ServerCertificateValidationCallback = delegate (object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { return true; };

                Param1[0] = Param;
                send.CashPointPayment = Param1;

                try
                {
                    log.Info("P_REQUEST |USUARIO: " + sUsuario + " |CONTRASENA: " + sContraseña + "|CUENTA_CONTRATO: " + sContracAcountID + "|CODIGO_IP: " + sTransaID +"|MONTO: " + sMonto + " |FECHA_HORA:" + System.DateTime.Now);
                    //Pago.DT_CreatePaymnet_InRETURN[] RetornoValores = WS.CashPointPaymentCreateNotification_Out(send);
                    var task = Task.Run(() => WS.CashPointPaymentCreateNotification_Out(send), ct);
                    if (task.Wait(TimeSpan.FromSeconds(sTimeOUT)))
                    {
                        Pago.DT_CreatePaymnet_InRETURN[] RetornoValores = task.Result;
                        for (int i = 0; i < RetornoValores.Length; i++)
                        {
                            sType += "<br>" + RetornoValores[i].TYPE;
                            sIden += "<br>" + RetornoValores[i].ID;
                            sNumber += "<br>" + RetornoValores[i].NUMBER;
                            sMensaje += "<br>" + RetornoValores[i].MESSAGE;

                            sLog_no += "<br>" + RetornoValores[i].LOG_NO;
                            sLog_Msg_no += "<br>" + RetornoValores[i].LOG_MSG_NO;
                            sMensaje_v1 += "<br>" + RetornoValores[i].MESSAGE_V1;
                            sMensaje_v2 += "<br>" + RetornoValores[i].MESSAGE_V2;
                            sMensaje_v3 += "<br>" + RetornoValores[i].MESSAGE_V3;
                            sMensaje_v4 += "<br>" + RetornoValores[i].MESSAGE_V4;
                            sParametro += "<br>" + RetornoValores[i].PARAMETER;
                            sRow += "<br>" + RetornoValores[i].ROW;
                            sFiel += "<br>" + RetornoValores[i].FIELD;
                            sSystem += "<br>" + RetornoValores[i].SYSTEM;

                            log.Info("P_RESPONSE |USUARIO: " + sUsuario + " |CONTRASENA: " + sContraseña + "|CUENTA_CONTRATO: " + sContracAcountID + "|CODIGO_IP: " + sTransaID + "|MONTO: " + sMonto + "|TYPE: " + sType + "|MENSAJE: " + "OK" + " |FECHA_HORA:" + System.DateTime.Now);
                        }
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
                    log.Info("P_TIMEOUT |USUARIO: " + sUsuario + " |CONTRASENA: " + sContraseña + "|CUENTA_CONTRATO: " + sContracAcountID + "|CODIGO_IP: " + sTransaID + "|MONTO: " + sMonto + "|TYPE: " + sType + "|MENSAJE: " + "Exception : TIMEOUT" + ex + " |FECHA_HORA:" + System.DateTime.Now);

                    AnulacionAutomatica(sUsuario, sContraseña, sID, sFecha, sCahsPointRefeID, sCahsPointRefeIDOffi,
                                        sTransaID, sFecha, 5, out sType, out sIden, out sNumber, out sMensaje,
                                        out sLog_no, out sLog_Msg_no, out sMensaje_v1, out sMensaje_v2, out sMensaje_v3,
                                        out sMensaje_v4, out sParametro, out sRow, out sFiel, out sSystem, out sErrorAnulacion);
                    log.Info("P_RESPONSE_ANULACION_AUTOMATICA |USUARIO: " + sUsuario + " |CONTRASENA: " + sContraseña + "|CUENTA_CONTRATO: " + sContracAcountID + "|CODIGO_IP: " + sTransaID + "|MONTO: " + sMonto + "|TYPE: " + sType + "|MENSAJE: " + sMensaje + " - " + sErrorAnulacion + " |FECHA_HORA:" + System.DateTime.Now);
                    sExceptionWS = "TIMEOUT";
                }
            }
            catch (Exception ex)
            {
                sExceptionWS = "Exception PAGO: " + ex;

                log.Info("P_RESPONSE |USUARIO: " + sUsuario + " |CONTRASENA: " + sContraseña + "|CUENTA_CONTRATO: " + sContracAcountID + "|CODIGO_IP: " + sTransaID + "|MONTO: " + sMonto + "|TYPE: " + sType + "|MENSAJE: " + sExceptionWS + " |FECHA_HORA:" + System.DateTime.Now);
            }
        }



        //*********************FUNCION PARA REALIZAR LOS PAGOS CON CHEQUE******************************+
        public void PagoCheque(string sUsuario, string sContraseña, string sID, DateTime sFecha, string sCahsPointRefeID, string sCahsPointRefeIDOffi,
                               string sCahsPointRefeIDGroup, string sTransaID, Decimal sMonto, string sMoneda, DateTime sFechaValueDate, string sItemText, string sContracAcountID,
                               string sIdCheque, string sBankID, string sBanCuentaInt, string sBancoPais, out string sType, out string sIden, out string sNumber,
                               out string sMensaje, out string sLog_no, out string sLog_Msg_no, out string sMensaje_v1, out string sMensaje_v2, out string sMensaje_v3,
                               out string sMensaje_v4, out string sParametro, out string sRow, out string sFiel, out string sSystem)
        {
            sType = ""; sIden = ""; sNumber = ""; sMensaje = ""; sLog_no = ""; sLog_Msg_no = ""; sMensaje_v1 = ""; sMensaje_v2 = ""; sMensaje_v3 = "";
            sMensaje_v4 = ""; sParametro = ""; sRow = ""; sFiel = ""; sSystem = "";

            System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            string guid = Guid.NewGuid().ToString();
            Pago.CashPointPaymentCreateNotification_OutService WS = new Pago.CashPointPaymentCreateNotification_OutService(sUsuario, sContraseña, guid);
            WS.PreAuthenticate = true;
            log.Info(guid + " -- " + WS.Url);
            //WS.Credentials = new System.Net.NetworkCredential(sUsuario, sContraseña);

            Pago.CashPointPaymentCreateNotificationMessage send = new Pago.CashPointPaymentCreateNotificationMessage();
            Pago.CashPointPayment Param = new Pago.CashPointPayment();
            Pago.CashPointPayment[] Param1 = new Pago.CashPointPayment[1];

            Pago.CashPointChequePayment ParamCheque = new Pago.CashPointChequePayment();
            Pago.BankInternalID IdenBanco = new Pago.BankInternalID();
            Pago.BankAccountInternalID IntCuenBanco = new Pago.BankAccountInternalID();

            Pago.BusinessDocumentMessageID Id = new Pago.BusinessDocumentMessageID();
            Pago.BusinessDocumentMessageHeader DatosCab = new Pago.BusinessDocumentMessageHeader();

            Pago.BusinessTransactionDocumentID RefID = new Pago.BusinessTransactionDocumentID();
            Pago.BusinessTransactionDocumentID OfiID = new Pago.BusinessTransactionDocumentID();
            Pago.BusinessTransactionDocumentID TransIden = new Pago.BusinessTransactionDocumentID();


            Pago.Amount PagoMonto = new Pago.Amount();

            string[] Val = new string[1];
            Id.Value = sID;
            DatosCab.ID = Id;
            DatosCab.CreationDateTime = sFecha;
            RefID.Value = sCahsPointRefeID;
            OfiID.Value = sCahsPointRefeIDOffi;
            TransIden.Value = sTransaID;
            PagoMonto.Value = sMonto;

            send.MessageHeader = DatosCab;
            Param.CashPointReferenceID = RefID;
            Param.CashPointOfficeReferenceID = OfiID;
            Param.CashPointPaymentGroupReferenceID = sCahsPointRefeIDGroup;
            Param.PaymentTransactionID = TransIden;
            Param.PaymentAmount = PagoMonto;
            Param.PaymentAmount.currencyCode = sMoneda;
            Param.ValueDate = sFechaValueDate;
            Param.ItemText = sItemText;
            Param.PayerContractAccountID = sContracAcountID;

            IdenBanco.Value = sBankID;
            IntCuenBanco.Value = sBanCuentaInt;

            ParamCheque.ChequeID = sIdCheque;
            ParamCheque.HouseBankID = IdenBanco;
            ParamCheque.HouseBankCountryCode = sBancoPais;
            ParamCheque.HouseBankAccountInternalID = IntCuenBanco;

            Param.ChequePayment = ParamCheque;

            Param1[0] = Param;

            send.CashPointPayment = Param1;

            Pago.DT_CreatePaymnet_InRETURN[] RetornoValores = WS.CashPointPaymentCreateNotification_Out(send);

            for (int i = 0; i < RetornoValores.Length; i++)
            {
                sType += "<br>" + RetornoValores[i].TYPE;
                sIden += "<br>" + RetornoValores[i].ID;
                sNumber += "<br>" + RetornoValores[i].NUMBER;
                sMensaje += "<br>" + RetornoValores[i].MESSAGE;

                sLog_no += "<br>" + RetornoValores[i].LOG_NO;
                sLog_Msg_no += "<br>" + RetornoValores[i].LOG_MSG_NO;
                sMensaje_v1 += "<br>" + RetornoValores[i].MESSAGE_V1;
                sMensaje_v2 += "<br>" + RetornoValores[i].MESSAGE_V2;
                sMensaje_v3 += "<br>" + RetornoValores[i].MESSAGE_V3;
                sMensaje_v4 += "<br>" + RetornoValores[i].MESSAGE_V4;
                sParametro += "<br>" + RetornoValores[i].PARAMETER;
                sRow += "<br>" + RetornoValores[i].ROW;
                sFiel += "<br>" + RetornoValores[i].FIELD;
                sSystem += "<br>" + RetornoValores[i].SYSTEM;
            }
            return;
        }


        //*******************************FUNCION PARA REALIZAR LA ANULACION DE UN PAGO********************************
        public void AnulaPago(string sUsuario, string sContraseña, string sID, DateTime dFecha, string sCashPointRefID, string sCashPointOffiRefID,
                              string sTransaID, DateTime sFechaReversal, out string sType, out string sIden, out string sNumber, out string sMensaje,
                              out string sLog_no, out string sLog_Msg_no, out string sMensaje_v1, out string sMensaje_v2, out string sMensaje_v3,
                              out string sMensaje_v4, out string sParametro, out string sRow, out string sFiel, out string sSystem)
        {
            sType = ""; sIden = ""; sNumber = ""; sMensaje = ""; sLog_no = ""; sLog_Msg_no = ""; sMensaje_v1 = ""; sMensaje_v2 = ""; sMensaje_v3 = "";
            sMensaje_v4 = ""; sParametro = ""; sRow = ""; sFiel = ""; sSystem = "";

            System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            string guid = Guid.NewGuid().ToString();
            AnulacionPago.CashPointPaymentReverseNotification_OutService WS = new AnulacionPago.CashPointPaymentReverseNotification_OutService(sUsuario, sContraseña, guid);
            WS.PreAuthenticate = true;
            log.Info(guid + " -- " + WS.Url);
            //WS.Credentials = new System.Net.NetworkCredential(sUsuario, sContraseña);

            AnulacionPago.BusinessDocumentMessageID Id = new AnulacionPago.BusinessDocumentMessageID();
            AnulacionPago.BusinessDocumentMessageHeader CabDatos = new AnulacionPago.BusinessDocumentMessageHeader();

            AnulacionPago.BusinessTransactionDocumentID RefID = new AnulacionPago.BusinessTransactionDocumentID();
            AnulacionPago.BusinessTransactionDocumentID OfiID = new AnulacionPago.BusinessTransactionDocumentID();
            AnulacionPago.BusinessTransactionDocumentID TransIden = new AnulacionPago.BusinessTransactionDocumentID();

            AnulacionPago.CashPointPaymentReverseNotificationMessage send = new AnulacionPago.CashPointPaymentReverseNotificationMessage();
            AnulacionPago.CashPointPaymentReverse Param = new AnulacionPago.CashPointPaymentReverse();
            AnulacionPago.CashPointPaymentReverse[] Param1 = new AnulacionPago.CashPointPaymentReverse[1];

            Id.Value = sID;
            CabDatos.ID = Id;
            CabDatos.CreationDateTime = dFecha;

            RefID.Value = sCashPointRefID;
            OfiID.Value = sCashPointOffiRefID;
            TransIden.Value = sTransaID;

            send.MessageHeader = CabDatos;
            Param.CashPointReferenceID = RefID;
            Param.CashPointOfficeReferenceID = OfiID;
            Param.PaymentTransactionID = TransIden;
            Param.ReversalValueDate = sFechaReversal;

            ServicePointManager.ServerCertificateValidationCallback = delegate (object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { return true; };

            Param1[0] = Param;

            send.CashPointPaymentReverse = Param1;

            AnulacionPago.DT_PaymentReverse_InRETURN[] RetornoValores = WS.CashPointPaymentReverseNotification_Out(send);

            for (int i = 0; i < RetornoValores.Length; i++)
            {
                sType += "<br>" + RetornoValores[i].TYPE;
                sIden += "<br>" + RetornoValores[i].ID;
                sNumber += "<br>" + RetornoValores[i].NUMBER;
                sMensaje += "<br>" + RetornoValores[i].MESSAGE;

                sLog_no += "<br>" + RetornoValores[i].LOG_NO;
                sLog_Msg_no += "<br>" + RetornoValores[i].LOG_MSG_NO;
                sMensaje_v1 += "<br>" + RetornoValores[i].MESSAGE_V1;
                sMensaje_v2 += "<br>" + RetornoValores[i].MESSAGE_V2;
                sMensaje_v3 += "<br>" + RetornoValores[i].MESSAGE_V3;
                sMensaje_v4 += "<br>" + RetornoValores[i].MESSAGE_V4;
                sParametro += "<br>" + RetornoValores[i].PARAMETER;
                sRow += "<br>" + RetornoValores[i].ROW;
                sFiel += "<br>" + RetornoValores[i].FIELD;
                sSystem += "<br>" + RetornoValores[i].SYSTEM;
            }

            return;
        }


        //**********************FUNCIO PARA REALIZAR EL CIERRE DE CAJA******************************
        public void CerrarCaja(string sUsuario, string sContraseña, string sID, DateTime sFecha, string sCashPointRefID, string sCashPointOffiRefID, string sCashPointGrupRefID, Decimal sMonto,
                               string sMoneda, DateTime FechaValue, out string sType, out string sIden, out string sNumber, out string sMensaje,
                               out string sLog_no, out string sLog_Msg_no, out string sMensaje_v1, out string sMensaje_v2, out string sMensaje_v3,
                               out string sMensaje_v4, out string sParametro, out string sRow, out string sFiel, out string sSystem,

                               out string sMonTotRecaudado, out string sMonTotRecauEspe, out string sNumTotPagos, out string sNumTotPagEspe)
        {
            sType = ""; sIden = ""; sNumber = ""; sMensaje = ""; sLog_no = ""; sLog_Msg_no = ""; sMensaje_v1 = ""; sMensaje_v2 = ""; sMensaje_v3 = "";
            sMensaje_v4 = ""; sParametro = ""; sRow = ""; sFiel = ""; sSystem = "";

            sMonTotRecaudado = ""; sMonTotRecauEspe = ""; sNumTotPagos = ""; sNumTotPagEspe = "";

            System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            string guid = Guid.NewGuid().ToString();
            CierreCaja.CashPointClosingDocumentNotification_OutService WS = new CierreCaja.CashPointClosingDocumentNotification_OutService(sUsuario, sContraseña, guid);
            WS.PreAuthenticate = true;
            log.Info(guid + " -- " + WS.Url);
            //WS.Credentials = new System.Net.NetworkCredential(sUsuario, sContraseña);

            CierreCaja.BusinessDocumentMessageID Id = new CierreCaja.BusinessDocumentMessageID();
            CierreCaja.BusinessDocumentMessageID Identificacion = new CierreCaja.BusinessDocumentMessageID();
            CierreCaja.BusinessDocumentMessageHeader DatosCab = new CierreCaja.BusinessDocumentMessageHeader();

            CierreCaja.BusinessTransactionDocumentID RefID = new CierreCaja.BusinessTransactionDocumentID();
            CierreCaja.BusinessTransactionDocumentID OfiID = new CierreCaja.BusinessTransactionDocumentID();

            CierreCaja.Amount PagoMonto = new CierreCaja.Amount();

            CierreCaja.CashPointClosingDocumentNotificationMessage send = new CierreCaja.CashPointClosingDocumentNotificationMessage();
            CierreCaja.CashPointClosingDocument Param = new CierreCaja.CashPointClosingDocument();
            CierreCaja.CashPointClosingDocument[] Param1 = new CierreCaja.CashPointClosingDocument[1];

            Id.Value = sID;
            DatosCab.ID = Id;
            DatosCab.CreationDateTime = sFecha;

            RefID.Value = sCashPointRefID;
            OfiID.Value = sCashPointOffiRefID;
            PagoMonto.Value = sMonto;
            PagoMonto.currencyCode = sMoneda;

            send.MessageHeader = DatosCab;

            Param.CashPointReferenceID = RefID;
            Param.CashPointOfficeReferenceID = OfiID;
            Param.CashPointPaymentGroupReferenceID = sCashPointGrupRefID;
            Param.ClosingDocumentAmount = PagoMonto;
            Param.ValueDate = FechaValue;

            ServicePointManager.ServerCertificateValidationCallback = delegate (object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { return true; };

            Param1[0] = Param;

            send.CashPointClosingDocument = Param1;


            CierreCaja.DT_CashPointClosingDocument_In Consulta = WS.CashPointClosingDocumentNotification_Out(send);

            CierreCaja.DT_CashPointClosingDocument_InRETURN[] RetornaError = Consulta.RETURN;

            CierreCaja.DT_CashPointClosingDocument_InTOTAL[] RetornaTotal = Consulta.TOTAL;

            if (RetornaError == null)
            {
                sMonTotRecaudado = RetornaTotal[0].MontoTotalRecaudado.ToString();
                sMonTotRecauEspe = RetornaTotal[0].MontoTotalRecaudadoSpecified.ToString();
                sNumTotPagos = RetornaTotal[0].NumTotalPagos.ToString();
                sNumTotPagEspe = RetornaTotal[0].NumTotalPagosSpecified.ToString();
            }
            else
            {
                if (RetornaTotal != null)
                {
                    sMonTotRecaudado = RetornaTotal[0].MontoTotalRecaudado.ToString();
                    sMonTotRecauEspe = RetornaTotal[0].MontoTotalRecaudadoSpecified.ToString();
                    sNumTotPagos = RetornaTotal[0].NumTotalPagos.ToString();
                    sNumTotPagEspe = RetornaTotal[0].NumTotalPagosSpecified.ToString();
                }

                for (int i = 0; i < RetornaError.Length; i++)
                {
                    sType += "<br>" + RetornaError[i].TYPE;
                    sIden += "<br>" + RetornaError[i].ID;
                    sNumber += "<br>" + RetornaError[i].NUMBER;
                    sMensaje += "<br>" + RetornaError[i].MESSAGE;

                    sLog_no += "<br>" + RetornaError[i].LOG_NO;
                    sLog_Msg_no += "<br>" + RetornaError[i].LOG_MSG_NO;
                    sMensaje_v1 += "<br>" + RetornaError[i].MESSAGE_V1;
                    sMensaje_v2 += "<br>" + RetornaError[i].MESSAGE_V2;
                    sMensaje_v3 += "<br>" + RetornaError[i].MESSAGE_V3;
                    sMensaje_v4 += "<br>" + RetornaError[i].MESSAGE_V4;
                    sParametro += "<br>" + RetornaError[i].PARAMETER;
                    sRow += "<br>" + RetornaError[i].ROW;
                    sFiel += "<br>" + RetornaError[i].FIELD;
                    sSystem += "<br>" + RetornaError[i].SYSTEM;
                }
            }
        }



        //**********************************FUNCION PARA REALIZAR LA ANULACION DEL CIERRE DE CAJA***************************+++++
        public void CierreCajaAnulacion(string sUsuario, string sContraseña, string sID, DateTime sFecha, string sCashPointRefID, string sCashPointOffiRefID, string sCashPointGrupRefID, Decimal sMonto,
                                        string sMoneda, out string sType, out string sIden, out string sNumber, out string sMensaje, out string sLog_no,
                                        out string sLog_Msg_no, out string sMensaje_v1, out string sMensaje_v2, out string sMensaje_v3, out string sMensaje_v4,
                                        out string sParametro, out string sRow, out string sFiel, out string sSystem)
        {
            sType = ""; sIden = ""; sNumber = ""; sMensaje = ""; sLog_no = ""; sLog_Msg_no = ""; sMensaje_v1 = ""; sMensaje_v2 = ""; sMensaje_v3 = "";
            sMensaje_v4 = ""; sParametro = ""; sRow = ""; sFiel = ""; sSystem = "";

            System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            string guid = Guid.NewGuid().ToString();
            AnulacionCierreCaja.CashPointClosingDocumentERPCancelNotification_OutService WS = new AnulacionCierreCaja.CashPointClosingDocumentERPCancelNotification_OutService(sUsuario, sContraseña, guid);
            WS.PreAuthenticate = true;
            log.Info(guid + " -- " + WS.Url);
            //WS.Credentials = new System.Net.NetworkCredential(sUsuario, sContraseña);

            AnulacionCierreCaja.BusinessDocumentMessageID Identificacion = new AnulacionCierreCaja.BusinessDocumentMessageID();
            AnulacionCierreCaja.BusinessDocumentMessageHeader DatosCab = new AnulacionCierreCaja.BusinessDocumentMessageHeader();

            AnulacionCierreCaja.BusinessTransactionDocumentID RefID = new AnulacionCierreCaja.BusinessTransactionDocumentID();
            AnulacionCierreCaja.BusinessTransactionDocumentID OfiID = new AnulacionCierreCaja.BusinessTransactionDocumentID();
            AnulacionCierreCaja.BusinessTransactionDocumentID TransIden = new AnulacionCierreCaja.BusinessTransactionDocumentID();

            AnulacionCierreCaja.Amount PagoMonto = new AnulacionCierreCaja.Amount();

            AnulacionCierreCaja.CashPtClsgDcmntERPCancNotifMsg sen = new AnulacionCierreCaja.CashPtClsgDcmntERPCancNotifMsg();
            AnulacionCierreCaja.CashPtClsgDcmntCancNotif Param = new AnulacionCierreCaja.CashPtClsgDcmntCancNotif();

            Identificacion.Value = sID;
            DatosCab.ID = Identificacion;
            DatosCab.CreationDateTime = sFecha;
            RefID.Value = sCashPointRefID;
            OfiID.Value = sCashPointOffiRefID;
            PagoMonto.Value = sMonto;

            sen.MessageHeader = DatosCab;

            Param.CashPointReferenceID = RefID;
            Param.CashPointOfficeReferenceID = OfiID;
            Param.CashPointPaymentGroupReferenceID = sCashPointGrupRefID;
            Param.ClosingDocumentAmount = PagoMonto;
            Param.ClosingDocumentAmount.currencyCode = sMoneda;

            ServicePointManager.ServerCertificateValidationCallback = delegate (object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { return true; };

            sen.CashPointClosingDocument = Param;

            AnulacionCierreCaja.DT_CashPtClsgDcmntERPCancNotifMsg_InRETURN[] RetornoValores = WS.CashPointClosingDocumentERPCancelNotification_Out(sen);

            for (int i = 0; i < RetornoValores.Length; i++)
            {
                sType += "<br>" + RetornoValores[i].TYPE;
                sIden += "<br>" + RetornoValores[i].ID;
                sNumber += "<br>" + RetornoValores[i].NUMBER;
                sMensaje += "<br>" + RetornoValores[i].MESSAGE;

                sLog_no += "<br>" + RetornoValores[i].LOG_NO;
                sLog_Msg_no += "<br>" + RetornoValores[i].LOG_MSG_NO;
                sMensaje_v1 += "<br>" + RetornoValores[i].MESSAGE_V1;
                sMensaje_v2 += "<br>" + RetornoValores[i].MESSAGE_V2;
                sMensaje_v3 += "<br>" + RetornoValores[i].MESSAGE_V3;
                sMensaje_v4 += "<br>" + RetornoValores[i].MESSAGE_V4;
                sParametro += "<br>" + RetornoValores[i].PARAMETER;
                sRow += "<br>" + RetornoValores[i].ROW;
                sFiel += "<br>" + RetornoValores[i].FIELD;
                sSystem += "<br>" + RetornoValores[i].SYSTEM;
            }

            return;
        }




        public void DetalleUltFactura(string sUsuario, string sContraseña, string sID, DateTime sFecha, string sCodCajera, string sCodEmpresa, string sContractAccID,
                                      out string sErrorType, out string sErrorID, out string sNumError, out string sMessageError, out string sLog_No, out string sLog_Msg_NO,
                                      out string sMessage_v1, out string sMessage_v2, out string sMessage_v3, out string sMessage_v4, out string sParameter, out int sRow,
                                      out string sField, out string sSystem,
                                      out string sCuentaActiva, out string sNumMedidor, out string sDirServicio, out string sDirDistrCant, out decimal dValComsumoKWH,
                                      out decimal dLecActual, out string sClienteHorario, out int intMesesPedientes, out decimal dMontoEnergia, out decimal dMontoSubsidios,
                                      out decimal dMontoComerci, out decimal dMontoAlumbrado, out decimal dTotSerElecyAlumPub, out decimal dTotPendientes, out decimal dMontoBomberos,
                                      out decimal dMontoBasura, out decimal dTotTerceros, out decimal dTotElectricidad, out decimal dTotPagar, out decimal dMontoCoccionElec,
                                      out decimal dMontoCalenAgua, out decimal dMontoTarifaElec, out decimal dMontoTariDignidad)
        {
            sErrorType = ""; sErrorID = ""; sNumError = ""; sMessageError = ""; sLog_No = ""; sLog_Msg_NO = ""; sMessage_v1 = "";
            sMessage_v2 = ""; sMessage_v3 = ""; sMessage_v4 = ""; sParameter = ""; sRow = 0; sField = ""; sSystem = "";

            sCuentaActiva = ""; sNumMedidor = ""; sDirServicio = ""; sDirDistrCant = ""; dValComsumoKWH = 0; dLecActual = 0; sClienteHorario = "";
            intMesesPedientes = 0; dMontoEnergia = 0; dMontoSubsidios = 0; dMontoComerci = 0; dMontoAlumbrado = 0; dTotSerElecyAlumPub = 0; dTotPendientes = 0; dMontoBomberos = 0;
            dMontoBasura = 0; dTotTerceros = 0; dTotElectricidad = 0; dTotPagar = 0; dMontoCoccionElec = 0; dMontoCalenAgua = 0; dMontoTarifaElec = 0; dMontoTariDignidad = 0;

            System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            string guid = Guid.NewGuid().ToString();
            DetalleUltimaFactura.SI_DetailLastInvoice_Sync_OutService WS = new DetalleUltimaFactura.SI_DetailLastInvoice_Sync_OutService(sUsuario, sContraseña, guid);
            WS.PreAuthenticate = true;
            log.Info(guid + " -- " + WS.Url);
            //WS.Credentials = new System.Net.NetworkCredential(sUsuario, sContraseña);

            DetalleUltimaFactura.BusinessDocumentMessageHeader DatosCab = new DetalleUltimaFactura.BusinessDocumentMessageHeader();
            DetalleUltimaFactura.BusinessDocumentMessageID Id = new DetalleUltimaFactura.BusinessDocumentMessageID();

            DetalleUltimaFactura.BusinessTransactionDocumentID CodCaja = new DetalleUltimaFactura.BusinessTransactionDocumentID();
            DetalleUltimaFactura.BusinessTransactionDocumentID CodEmpresa = new DetalleUltimaFactura.BusinessTransactionDocumentID();

            DetalleUltimaFactura.DT_detaillastinvoice_Out Send = new DetalleUltimaFactura.DT_detaillastinvoice_Out();

            DetalleUltimaFactura.DT_detaillastinvoice_OutCashPointDetailLastInvoice Param = new DetalleUltimaFactura.DT_detaillastinvoice_OutCashPointDetailLastInvoice();
            //****DATOS CABECERA*****
            Id.Value = sID;
            DatosCab.ID = Id;
            DatosCab.CreationDateTime = sFecha;
            //********************************

            //***********DATOS DE LA EMPRESA Y SOCIO*********
            CodCaja.Value = sCodCajera;
            CodEmpresa.Value = sCodEmpresa;
            //************************************************

            //*************ASIGNACION DE DATOS PARA EL ENVIO**************
            Send.MessageHeader = DatosCab;

            Param.CashPointReferenceID = CodCaja;
            Param.CashPointOfficeReferenceID = CodEmpresa;
            Param.SelectionCAorLegacy = sContractAccID;

            Send.CashPointDetailLastInvoice = Param;
            //****************************************************

            //**************ENVIO Y RECEPCIÓN DE DATOS**********************************
            DetalleUltimaFactura.DT_detaillastinvoice_In Consulta = WS.SI_DetailLastInvoice_Sync_Out(Send);
            DetalleUltimaFactura.DT_detaillastinvoice_InReturn RetornaError = Consulta.Return;
            DetalleUltimaFactura.DT_detaillastinvoice_InDetail_Last_Invoice RetornaValores = Consulta.Detail_Last_Invoice;
            //**************************************************************************

            ServicePointManager.ServerCertificateValidationCallback = delegate (object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { return true; };

            if (RetornaError == null)
            {
                sCuentaActiva = RetornaValores.CuentaActiva;
                sNumMedidor = RetornaValores.NumeroMedidor;
                sDirServicio = RetornaValores.DireccionServicio;
                sDirDistrCant = RetornaValores.DirDistrCant;
                dValComsumoKWH = RetornaValores.ValConsumoKWh;
                dLecActual = RetornaValores.LecturaActual;
                sClienteHorario = RetornaValores.ClienteHorario;
                intMesesPedientes = RetornaValores.MesesPendientes;
                dMontoEnergia = RetornaValores.MontoEnergia;
                dMontoSubsidios = RetornaValores.MontoSubsidios;
                dMontoComerci = RetornaValores.MontoComerc;
                dMontoAlumbrado = RetornaValores.MontoAlumbrado;
                dTotSerElecyAlumPub = RetornaValores.TotalSEyAP;
                dTotPendientes = RetornaValores.TotalPendientes;
                dMontoBomberos = RetornaValores.MontoBomberos;
                dMontoBasura = RetornaValores.MontoBasura;
                dTotTerceros = RetornaValores.TotalTerceros;
                dTotElectricidad = RetornaValores.TotalElectricidad;
                dTotPagar = RetornaValores.TotalPagar;
                dMontoCoccionElec = RetornaValores.MontoCoccionElect;
                dMontoCalenAgua = RetornaValores.MontoCalentAgua;
                dMontoTarifaElec = RetornaValores.MontoTarifaElectrica;
                dMontoTariDignidad = RetornaValores.MontoTarifaDignidad;
            }
            else
            {
                sErrorType = RetornaError.Type;
                sErrorID = RetornaError.Id;
                sNumError = RetornaError.Number;
                sMessageError = RetornaError.Message;
                sLog_No = RetornaError.Log_No;
                sLog_Msg_NO = RetornaError.Log_Msg_No;
                sMessage_v1 = RetornaError.Message_V1;
                sMessage_v2 = RetornaError.Message_V2;
                sMessage_v3 = RetornaError.Message_V3;
                sMessage_v4 = RetornaError.Message_V4;
                sParameter = RetornaError.Parameter;
                sRow = RetornaError.Row;
                sField = RetornaError.Field;
                sSystem = RetornaError.SYSTEM;
            }
        }

        public void AnulacionAutomatica(string sUsuario, string sContraseña, string sID, DateTime dFecha, string sCashPointRefID, string sCashPointOffiRefID,
                                        string sTransaID, DateTime sFechaReversal, int sTimeOUT, out string sType, out string sIden, out string sNumber, out string sMensaje,
                                        out string sLog_no, out string sLog_Msg_no, out string sMensaje_v1, out string sMensaje_v2, out string sMensaje_v3,
                                        out string sMensaje_v4, out string sParametro, out string sRow, out string sFiel, out string sSystem, out string sExceptionWS)
        {

            System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            var tokenSource2 = new CancellationTokenSource();
            CancellationToken ct = tokenSource2.Token;

            sType = ""; sIden = ""; sNumber = ""; sMensaje = ""; sLog_no = ""; sLog_Msg_no = ""; sMensaje_v1 = ""; sMensaje_v2 = ""; sMensaje_v3 = "";
            sMensaje_v4 = ""; sParametro = ""; sRow = ""; sFiel = ""; sSystem = ""; sExceptionWS = "";
            try
            {
                string guid = Guid.NewGuid().ToString();
                AnulacionPago.CashPointPaymentReverseNotification_OutService WS = new AnulacionPago.CashPointPaymentReverseNotification_OutService(sUsuario, sContraseña, guid);
                WS.PreAuthenticate = true;
                log.Info(guid + " -- " + WS.Url);
                //WS.Credentials = new System.Net.NetworkCredential(sUsuario, sContraseña);

                AnulacionPago.BusinessDocumentMessageID Id = new AnulacionPago.BusinessDocumentMessageID();
                AnulacionPago.BusinessDocumentMessageHeader CabDatos = new AnulacionPago.BusinessDocumentMessageHeader();

                AnulacionPago.BusinessTransactionDocumentID RefID = new AnulacionPago.BusinessTransactionDocumentID();
                AnulacionPago.BusinessTransactionDocumentID OfiID = new AnulacionPago.BusinessTransactionDocumentID();
                AnulacionPago.BusinessTransactionDocumentID TransIden = new AnulacionPago.BusinessTransactionDocumentID();

                AnulacionPago.CashPointPaymentReverseNotificationMessage send = new AnulacionPago.CashPointPaymentReverseNotificationMessage();
                AnulacionPago.CashPointPaymentReverse Param = new AnulacionPago.CashPointPaymentReverse();
                AnulacionPago.CashPointPaymentReverse[] Param1 = new AnulacionPago.CashPointPaymentReverse[1];

                Id.Value = sID;
                CabDatos.ID = Id;
                CabDatos.CreationDateTime = dFecha;

                RefID.Value = sCashPointRefID;
                OfiID.Value = sCashPointOffiRefID;
                TransIden.Value = sTransaID;

                send.MessageHeader = CabDatos;
                Param.CashPointReferenceID = RefID;
                Param.CashPointOfficeReferenceID = OfiID;
                Param.PaymentTransactionID = TransIden;
                Param.ReversalValueDate = sFechaReversal;

                ServicePointManager.ServerCertificateValidationCallback = delegate (object s, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors) { return true; };

                Param1[0] = Param;

                send.CashPointPaymentReverse = Param1;

                //AnulacionPago.DT_PaymentReverse_InRETURN[] RetornoValores = WS.CashPointPaymentReverseNotification_Out(send);

                try
                {
                    var task = Task.Run(() => WS.CashPointPaymentReverseNotification_Out(send), ct);
                    if (task.Wait(TimeSpan.FromSeconds(sTimeOUT)))
                    {
                        AnulacionPago.DT_PaymentReverse_InRETURN[] RetornoValores = task.Result;
                        for (int i = 0; i < RetornoValores.Length; i++)
                        {
                            sType += "<br>" + RetornoValores[i].TYPE;
                            sIden += "<br>" + RetornoValores[i].ID;
                            sNumber += "<br>" + RetornoValores[i].NUMBER;
                            sMensaje += "<br>" + RetornoValores[i].MESSAGE;

                            sLog_no += "<br>" + RetornoValores[i].LOG_NO;
                            sLog_Msg_no += "<br>" + RetornoValores[i].LOG_MSG_NO;
                            sMensaje_v1 += "<br>" + RetornoValores[i].MESSAGE_V1;
                            sMensaje_v2 += "<br>" + RetornoValores[i].MESSAGE_V2;
                            sMensaje_v3 += "<br>" + RetornoValores[i].MESSAGE_V3;
                            sMensaje_v4 += "<br>" + RetornoValores[i].MESSAGE_V4;
                            sParametro += "<br>" + RetornoValores[i].PARAMETER;
                            sRow += "<br>" + RetornoValores[i].ROW;
                            sFiel += "<br>" + RetornoValores[i].FIELD;
                            sSystem += "<br>" + RetornoValores[i].SYSTEM;
                        }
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
                    sType = "<br>S";
                }
            }
            catch (Exception ex)
            {
                sType = "<br>S";
            }
        }

    }
}