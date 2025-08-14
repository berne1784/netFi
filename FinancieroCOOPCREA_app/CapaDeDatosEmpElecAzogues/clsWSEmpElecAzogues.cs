using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosEmpElecAzogues
{
    //-- Walter Acevedo
    //--12/07/2021
    public class clsWSEmpElecAzogues
    {
        public void ConsultPatidasAbiertas(string sUsuario, string sContraseña, string sID, DateTime sFecha, string sCodCajera, string sCodEmpresa, string sContractAccID, out string sConAccID,
                                            out string sPartyReference, out string sPartyFormatName, out string sCompanyCode, out string sBusinessArea,
                                            out string sAmountTotOpen, out string sAmountTotOverdue, out string sErrorType, out string sErrorID, out string sErrorNumber,
                                            out string sErrorMessge, out string sErrorLogNo, out string sErrorLogMsgNo, out string sErrorMessageV1,
                                            out string sErrorMessageV2, out string sErrorMessageV3, out string sErrorMessageV4, out string sErrorParameter,
                                            out int sErrorRow, out string sErrorField, out string sErrorSystem)
        {
            sConAccID = ""; sPartyReference = ""; sPartyFormatName = ""; sCompanyCode = ""; sBusinessArea = ""; sAmountTotOpen = ""; sAmountTotOverdue = "";
            sErrorType = ""; sErrorID = ""; sErrorNumber = ""; sErrorMessge = ""; sErrorLogNo = ""; sErrorLogMsgNo = ""; sErrorMessageV1 = ""; sErrorMessageV2 = "";
            sErrorMessageV3 = ""; sErrorMessageV4 = ""; sErrorParameter = ""; sErrorRow = 0; sErrorField = ""; sErrorSystem = "";

            string[] Datos = new string[20];
            string guid = Guid.NewGuid().ToString();
            ConsultaPartidasAbiertas.SI_OpenSummary_Sync_OutService WS = new ConsultaPartidasAbiertas.SI_OpenSummary_Sync_OutService(sUsuario, sContraseña, guid);
            WS.PreAuthenticate = true;

            ConsultaPartidasAbiertas.BusinessDocumentMessageID Id = new ConsultaPartidasAbiertas.BusinessDocumentMessageID();
            ConsultaPartidasAbiertas.BusinessDocumentMessageHeader DatosCab = new ConsultaPartidasAbiertas.BusinessDocumentMessageHeader();
            ConsultaPartidasAbiertas.BusinessTransactionDocumentID CPId = new ConsultaPartidasAbiertas.BusinessTransactionDocumentID();
            ConsultaPartidasAbiertas.BusinessTransactionDocumentID CPRef = new ConsultaPartidasAbiertas.BusinessTransactionDocumentID();
            ConsultaPartidasAbiertas.CashPointOpenItemSummaryByElementsQueryMessage Send = new ConsultaPartidasAbiertas.CashPointOpenItemSummaryByElementsQueryMessage();
            ConsultaPartidasAbiertas.CashPointOpenItemSummaryByElementsQuery Param = new ConsultaPartidasAbiertas.CashPointOpenItemSummaryByElementsQuery();

            System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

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

            ConsultaPartidasAbiertas.DT_opensummary_In Consulta = WS.SI_OpenSummary_Sync_Out(Send);

            ConsultaPartidasAbiertas.DT_opensummary_InReturn[] RetornaError = Consulta.Return;

            ConsultaPartidasAbiertas.DT_opensummary_InOpen_Summary[] RetornaValores = Consulta.Open_Summary;

            if (RetornaError == null)
            {
                sConAccID = RetornaValores[0].Contract_AccountID.ToString();
                sPartyReference = RetornaValores[0].Party_Reference.ToString();
                sPartyFormatName = RetornaValores[0].Party_Formatted_Name;
                sCompanyCode = RetornaValores[0].Company_Code;
                sBusinessArea = RetornaValores[0].Business_Area.ToString();
                sAmountTotOpen = RetornaValores[0].Amount_Total_Open.ToString();
                sAmountTotOverdue = RetornaValores[0].Amount_Total_Overdue.ToString();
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
            }
        }

        public void PagoEfectivo(string sUsuario, string sContraseña, string sID, DateTime sFecha, string sCahsPointRefeID, string sCahsPointRefeIDOffi, string sCahsPointRefeIDGroup,
                                 string sTransaID, Decimal sMonto, string sMoneda, DateTime sFechaValueDate, string sItemText, string sContracAcountID, out string sType,
                                 out string sIden, out string sNumber, out string sMensaje, out string sLog_no, out string sLog_Msg_no, out string sMensaje_v1,
                                 out string sMensaje_v2, out string sMensaje_v3, out string sMensaje_v4, out string sParametro, out string sRow, out string sFiel,
                                 out string sSystem)
        {
            sType = ""; sIden = ""; sNumber = ""; sMensaje = ""; sLog_no = ""; sLog_Msg_no = ""; sMensaje_v1 = ""; sMensaje_v2 = ""; sMensaje_v3 = "";
            sMensaje_v4 = ""; sParametro = ""; sRow = ""; sFiel = ""; sSystem = "";

            string guid = Guid.NewGuid().ToString();
            Pago.CashPointPaymentCreateNotification_OutService WS = new Pago.CashPointPaymentCreateNotification_OutService(sUsuario, sContraseña, guid);
            WS.PreAuthenticate = true;

            Pago.CashPointPaymentCreateNotificationMessage send = new Pago.CashPointPaymentCreateNotificationMessage();
            Pago.CashPointPayment Param = new Pago.CashPointPayment();
            Pago.CashPointPayment[] Param1 = new Pago.CashPointPayment[1];
            Pago.BusinessDocumentMessageID Id = new Pago.BusinessDocumentMessageID();
            Pago.BusinessDocumentMessageHeader DatosCab = new Pago.BusinessDocumentMessageHeader();

            Pago.BusinessTransactionDocumentID RefID = new Pago.BusinessTransactionDocumentID();
            Pago.BusinessTransactionDocumentID OfiID = new Pago.BusinessTransactionDocumentID();
            Pago.BusinessTransactionDocumentID TransIden = new Pago.BusinessTransactionDocumentID();
            Pago.Amount PagoMonto = new Pago.Amount();

            System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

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

        public void PagoCheque(string sUsuario, string sContraseña, string sID, DateTime sFecha, string sCahsPointRefeID, string sCahsPointRefeIDOffi,
                               string sCahsPointRefeIDGroup, string sTransaID, Decimal sMonto, string sMoneda, DateTime sFechaValueDate, string sItemText, string sContracAcountID,
                               string sIdCheque, string sBankID, string sBanCuentaInt, string sBancoPais, out string sType, out string sIden, out string sNumber,
                               out string sMensaje, out string sLog_no, out string sLog_Msg_no, out string sMensaje_v1, out string sMensaje_v2, out string sMensaje_v3,
                               out string sMensaje_v4, out string sParametro, out string sRow, out string sFiel, out string sSystem)
        {
            sType = ""; sIden = ""; sNumber = ""; sMensaje = ""; sLog_no = ""; sLog_Msg_no = ""; sMensaje_v1 = ""; sMensaje_v2 = ""; sMensaje_v3 = "";
            sMensaje_v4 = ""; sParametro = ""; sRow = ""; sFiel = ""; sSystem = "";

            Pago.CashPointPaymentCreateNotification_OutService WS = new Pago.CashPointPaymentCreateNotification_OutService();
            WS.Credentials = new System.Net.NetworkCredential(sUsuario, sContraseña);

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

        public void AnulaPago(string sUsuario, string sContraseña, string sID, DateTime dFecha, string sCashPointRefID, string sCashPointOffiRefID,
                              string sTransaID, DateTime sFechaReversal, out string sType, out string sIden, out string sNumber, out string sMensaje,
                              out string sLog_no, out string sLog_Msg_no, out string sMensaje_v1, out string sMensaje_v2, out string sMensaje_v3,
                              out string sMensaje_v4, out string sParametro, out string sRow, out string sFiel, out string sSystem)
        {
            sType = ""; sIden = ""; sNumber = ""; sMensaje = ""; sLog_no = ""; sLog_Msg_no = ""; sMensaje_v1 = ""; sMensaje_v2 = ""; sMensaje_v3 = "";
            sMensaje_v4 = ""; sParametro = ""; sRow = ""; sFiel = ""; sSystem = "";

            string guid = Guid.NewGuid().ToString();
            AnulacionPago.CashPointPaymentReverseNotification_OutService WS = new AnulacionPago.CashPointPaymentReverseNotification_OutService(sUsuario, sContraseña, guid);
            WS.PreAuthenticate = true;

            AnulacionPago.BusinessDocumentMessageID Id = new AnulacionPago.BusinessDocumentMessageID();
            AnulacionPago.BusinessDocumentMessageHeader CabDatos = new AnulacionPago.BusinessDocumentMessageHeader();

            AnulacionPago.BusinessTransactionDocumentID RefID = new AnulacionPago.BusinessTransactionDocumentID();
            AnulacionPago.BusinessTransactionDocumentID OfiID = new AnulacionPago.BusinessTransactionDocumentID();
            AnulacionPago.BusinessTransactionDocumentID TransIden = new AnulacionPago.BusinessTransactionDocumentID();

            AnulacionPago.CashPointPaymentReverseNotificationMessage send = new AnulacionPago.CashPointPaymentReverseNotificationMessage();
            AnulacionPago.CashPointPaymentReverse Param = new AnulacionPago.CashPointPaymentReverse();
            AnulacionPago.CashPointPaymentReverse[] Param1 = new AnulacionPago.CashPointPaymentReverse[1];

            System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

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

        public void CerrarCaja(string sUsuario, string sContraseña, string sID, DateTime sFecha, string sCashPointRefID, string sCashPointOffiRefID, string sCashPointGrupRefID, Decimal sMonto,
                               string sMoneda, DateTime FechaValue, out string sType, out string sIden, out string sNumber, out string sMensaje,
                               out string sLog_no, out string sLog_Msg_no, out string sMensaje_v1, out string sMensaje_v2, out string sMensaje_v3,
                               out string sMensaje_v4, out string sParametro, out string sRow, out string sFiel, out string sSystem,

                               out string sMonTotRecaudado, out string sMonTotRecauEspe, out string sNumTotPagos, out string sNumTotPagEspe)
        {
            sType = ""; sIden = ""; sNumber = ""; sMensaje = ""; sLog_no = ""; sLog_Msg_no = ""; sMensaje_v1 = ""; sMensaje_v2 = ""; sMensaje_v3 = "";
            sMensaje_v4 = ""; sParametro = ""; sRow = ""; sFiel = ""; sSystem = "";

            sMonTotRecaudado = ""; sMonTotRecauEspe = ""; sNumTotPagos = ""; sNumTotPagEspe = "";

            string guid = Guid.NewGuid().ToString();
            CierreCaja.CashPointClosingDocumentNotification_OutService WS = new CierreCaja.CashPointClosingDocumentNotification_OutService(sUsuario, sContraseña, guid);
            WS.PreAuthenticate = true;

            CierreCaja.BusinessDocumentMessageID Id = new CierreCaja.BusinessDocumentMessageID();
            CierreCaja.BusinessDocumentMessageID Identificacion = new CierreCaja.BusinessDocumentMessageID();
            CierreCaja.BusinessDocumentMessageHeader DatosCab = new CierreCaja.BusinessDocumentMessageHeader();

            CierreCaja.BusinessTransactionDocumentID RefID = new CierreCaja.BusinessTransactionDocumentID();
            CierreCaja.BusinessTransactionDocumentID OfiID = new CierreCaja.BusinessTransactionDocumentID();

            CierreCaja.Amount PagoMonto = new CierreCaja.Amount();

            CierreCaja.CashPointClosingDocumentNotificationMessage send = new CierreCaja.CashPointClosingDocumentNotificationMessage();
            CierreCaja.CashPointClosingDocument Param = new CierreCaja.CashPointClosingDocument();
            CierreCaja.CashPointClosingDocument[] Param1 = new CierreCaja.CashPointClosingDocument[1];

            System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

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

        public void CierreCajaAnulacion(string sUsuario, string sContraseña, string sID, DateTime sFecha, string sCashPointRefID, string sCashPointOffiRefID, string sCashPointGrupRefID, Decimal sMonto,
                                        string sMoneda, out string sType, out string sIden, out string sNumber, out string sMensaje, out string sLog_no,
                                        out string sLog_Msg_no, out string sMensaje_v1, out string sMensaje_v2, out string sMensaje_v3, out string sMensaje_v4,
                                        out string sParametro, out string sRow, out string sFiel, out string sSystem)
        {
            sType = ""; sIden = ""; sNumber = ""; sMensaje = ""; sLog_no = ""; sLog_Msg_no = ""; sMensaje_v1 = ""; sMensaje_v2 = ""; sMensaje_v3 = "";
            sMensaje_v4 = ""; sParametro = ""; sRow = ""; sFiel = ""; sSystem = "";

            string guid = Guid.NewGuid().ToString();
            AnulacionCierreCaja.CashPointClosingDocumentERPCancelNotification_OutService WS = new AnulacionCierreCaja.CashPointClosingDocumentERPCancelNotification_OutService(sUsuario, sContraseña, guid);
            WS.PreAuthenticate = true;

            AnulacionCierreCaja.BusinessDocumentMessageID Identificacion = new AnulacionCierreCaja.BusinessDocumentMessageID();
            AnulacionCierreCaja.BusinessDocumentMessageHeader DatosCab = new AnulacionCierreCaja.BusinessDocumentMessageHeader();

            AnulacionCierreCaja.BusinessTransactionDocumentID RefID = new AnulacionCierreCaja.BusinessTransactionDocumentID();
            AnulacionCierreCaja.BusinessTransactionDocumentID OfiID = new AnulacionCierreCaja.BusinessTransactionDocumentID();
            AnulacionCierreCaja.BusinessTransactionDocumentID TransIden = new AnulacionCierreCaja.BusinessTransactionDocumentID();

            AnulacionCierreCaja.Amount PagoMonto = new AnulacionCierreCaja.Amount();

            AnulacionCierreCaja.CashPtClsgDcmntERPCancNotifMsg sen = new AnulacionCierreCaja.CashPtClsgDcmntERPCancNotifMsg();
            AnulacionCierreCaja.CashPtClsgDcmntCancNotif Param = new AnulacionCierreCaja.CashPtClsgDcmntCancNotif();

            System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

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

            string guid = Guid.NewGuid().ToString();
            DetalleUltimaFactura.SI_DetailLastInvoice_Sync_OutService WS = new DetalleUltimaFactura.SI_DetailLastInvoice_Sync_OutService(sUsuario, sContraseña, guid);
            WS.PreAuthenticate = true;

            DetalleUltimaFactura.BusinessDocumentMessageHeader DatosCab = new DetalleUltimaFactura.BusinessDocumentMessageHeader();
            DetalleUltimaFactura.BusinessDocumentMessageID Id = new DetalleUltimaFactura.BusinessDocumentMessageID();

            DetalleUltimaFactura.BusinessTransactionDocumentID CodCaja = new DetalleUltimaFactura.BusinessTransactionDocumentID();
            DetalleUltimaFactura.BusinessTransactionDocumentID CodEmpresa = new DetalleUltimaFactura.BusinessTransactionDocumentID();

            DetalleUltimaFactura.DT_detaillastinvoice_Out Send = new DetalleUltimaFactura.DT_detaillastinvoice_Out();

            DetalleUltimaFactura.DT_detaillastinvoice_OutCashPointDetailLastInvoice Param = new DetalleUltimaFactura.DT_detaillastinvoice_OutCashPointDetailLastInvoice();

            System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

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
    }
}
