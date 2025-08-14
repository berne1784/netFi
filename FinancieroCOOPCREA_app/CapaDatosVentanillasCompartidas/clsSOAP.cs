using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace CapaDatosVentanillasCompartidas
{
    public class clsSOAP
    {
        public HttpWebRequest CreateSOAPWebRequest()
        {
            HttpWebRequest Req = (HttpWebRequest)WebRequest.Create(@"https://pagorapidowscert.bce.fin.ec/VentanillaCompartidaSRRWS/VentanillaCompartidaSRRWSPort.asmx");
            Req.Headers.Add(@"SOAPAction:");
            Req.ContentType = "text/xml;charset=UTF-8";
            Req.Accept = "text/xml";
            Req.Method = "POST";

            string p12Path = @"C:\BCE\Ventanillas\coopcrea.p12";

            X509Certificate2 certificadop12 = new X509Certificate2(p12Path, "crea2010*+");

            Req.ClientCertificates.Add(certificadop12);

            System.Net.ServicePointManager.ServerCertificateValidationCallback = delegate
            (object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
            { return true; };

            return Req;
        }

        public void DepositoVentanilla(string MsgId, string CreDtTm, string NbOfTxs, string CtrlSum, string SttlmMtd, string CdBCE, string BICFI1,
                                        string Id1, string BICFI2, string EndToEndId, string TxId, string Ccy, string IntrBkSttlmAmt, string IntrBkSttlmDt,
                                        string ChrgBr, string Nm, string Id2, string Cd_TXID, string BICFI3, string Id3, string Id4, string Prtry,
                                        string BICFI4, string Id5, string Nm1, string Id6, string Cd_TXID1, string Id7, string Prtry1, string InstrInf, string ip, string usuario,
                                        out string MsgIdReq, out string CreDtTmReq, out string BICFIReq, out string BICFIReq1, out string OrgnlMsgId,
                                        out string OrgnlMsgNmId, out string GrpSts, out string TxSts, out string AnyBIC, out string Cd, out string AddtlInf,
                                        out string ClrSysRef)
        {
            Cd = "";
            AddtlInf = "";
            TxSts = "";
            GrpSts = "";
            ClrSysRef = "";

            HttpWebRequest request = CreateSOAPWebRequest();

            XmlDocument SOAPReqBody = new XmlDocument();

            SOAPReqBody.LoadXml(@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:ven=""http://www.bce.fin.ec/wsdl/srr/VentanillaCompartidaSRRWS"" xmlns:urn=""urn:iso:std:iso:20022:tech:xsd:pacs.008.001.04"">
                                    <soapenv:Header/>
                                       <soapenv:Body>
                                          <ven:depositarDineroVC>
                                             <documentoDeposito>
                                                <urn:FIToFICstmrCdtTrf>
                                                   <urn:GrpHdr>
                                                      <urn:MsgId>" + MsgId + @"</urn:MsgId>
                                                      <urn:CreDtTm>" + CreDtTm + @"</urn:CreDtTm>
                                                      <urn:NbOfTxs>" + NbOfTxs + @"</urn:NbOfTxs>
                                                      <urn:CtrlSum>" + CtrlSum + @"</urn:CtrlSum>
                                                      <urn:SttlmInf>
                                                         <urn:SttlmMtd>" + SttlmMtd + @"</urn:SttlmMtd>
                                                         <urn:ClrSys>
                                                            <urn:Cd>" + CdBCE + @"</urn:Cd>
                                                         </urn:ClrSys>
                                                      </urn:SttlmInf>
                                                      <urn:InstgAgt>
                                                         <urn:FinInstnId>
                                                            <urn:BICFI>" + BICFI1 + @"</urn:BICFI>
                                                         </urn:FinInstnId>
                                                         <urn:BrnchId>
                                                            <urn:Id>" + Id1 + @"</urn:Id>
                                                         </urn:BrnchId>
                                                      </urn:InstgAgt>
                                                      <urn:InstdAgt>
                                                         <urn:FinInstnId>
                                                            <urn:BICFI>" + BICFI2 + @"</urn:BICFI>
                                                         </urn:FinInstnId>
                                                      </urn:InstdAgt>
                                                   </urn:GrpHdr>
                                                   <urn:CdtTrfTxInf>
                                                      <urn:PmtId>
                                                         <urn:EndToEndId>" + EndToEndId + @"</urn:EndToEndId>
                                                         <urn:TxId>" + TxId + @"</urn:TxId>
                                                      </urn:PmtId>
                                                      <urn:IntrBkSttlmAmt Ccy=""USD"">" + IntrBkSttlmAmt + @"</urn:IntrBkSttlmAmt>
                                                      <urn:IntrBkSttlmDt>" + IntrBkSttlmDt + @"</urn:IntrBkSttlmDt>
                                                      <urn:ChrgBr>" + ChrgBr + @"</urn:ChrgBr>
                                                      <urn:Dbtr>
                                                         <urn:Nm>" + Nm + @"</urn:Nm>
                                                         <urn:Id>
                                                            <urn:PrvtId>
                                                               <urn:Othr>
                                                                  <urn:Id>" + Id2 + @"</urn:Id>
                                                                  <urn:SchmeNm>
                                                                     <urn:Cd>" + Cd_TXID + @"</urn:Cd>
                                                                  </urn:SchmeNm>
                                                               </urn:Othr>
                                                            </urn:PrvtId>
                                                         </urn:Id>
                                                      </urn:Dbtr>
                                                      <urn:DbtrAgt>
                                                         <urn:FinInstnId>
                                                            <urn:BICFI>" + BICFI3 + @"</urn:BICFI>
                                                         </urn:FinInstnId>
                                                         <urn:BrnchId>
                                                            <urn:Id>" + Id3 + @"</urn:Id>
                                                         </urn:BrnchId>
                                                      </urn:DbtrAgt>
                                                      <urn:DbtrAgtAcct>
                                                         <urn:Id>
                                                            <urn:Othr>
                                                               <urn:Id>" + Id4 + @"</urn:Id> <!-- Cuenta corriente COAC CREA -->
                                                            </urn:Othr>
                                                         </urn:Id>
                                                         <urn:Tp>
                                                            <urn:Prtry>" + Prtry + @"</urn:Prtry>
                                                         </urn:Tp>
                                                         <urn:Ccy>" + Ccy + @"</urn:Ccy>
                                                      </urn:DbtrAgtAcct>
                                                      <urn:CdtrAgt>
                                                         <urn:FinInstnId>
                                                            <urn:BICFI>" + BICFI4 + @"</urn:BICFI>
                                                         </urn:FinInstnId>
                                                         <urn:BrnchId>
                                                            <urn:Id>" + Id5 + @"</urn:Id>
                                                         </urn:BrnchId>
                                                      </urn:CdtrAgt>
                                                      <urn:Cdtr>
                                                         <urn:Nm>" + Nm1 + @"</urn:Nm>
                                                         <urn:Id>
                                                            <urn:OrgId>
                                                               <urn:Othr>
                                                                  <urn:Id>" + Id6 + @"</urn:Id>
                                                                  <urn:SchmeNm>
                                                                     <urn:Cd>" + Cd_TXID1 + @"</urn:Cd>
                                                                  </urn:SchmeNm>
                                                               </urn:Othr>
                                                            </urn:OrgId>
                                                         </urn:Id>
                                                      </urn:Cdtr>
                                                      <urn:CdtrAcct>
                                                         <urn:Id>
                                                            <urn:Othr>
                                                               <urn:Id>" + Id7 + @"</urn:Id>
                                                            </urn:Othr>
                                                         </urn:Id>
                                                         <urn:Tp>
                                                            <urn:Prtry>" + Prtry1 + @"</urn:Prtry>
                                                         </urn:Tp>
                                                         <urn:Ccy>" + Ccy + @"</urn:Ccy>
                                                      </urn:CdtrAcct>
                                                      <urn:InstrForNxtAgt>
                                                         <urn:InstrInf>" + InstrInf + @"</urn:InstrInf>
                                                      </urn:InstrForNxtAgt>
                                                   </urn:CdtTrfTxInf>
                                                </urn:FIToFICstmrCdtTrf>
                                             </documentoDeposito>
                                             <ip>" + ip + @"</ip>
                                             <usuario>" + usuario + @"</usuario>
                                          </ven:depositarDineroVC>
                                       </soapenv:Body>
                                    </soapenv:Envelope>");

            using (Stream stream = request.GetRequestStream())
            {
                SOAPReqBody.Save(stream);
            }

            using (WebResponse Serviceres = request.GetResponse())
            {
                using (StreamReader rd = new StreamReader(Serviceres.GetResponseStream()))
                {
                    var ServiceResult = rd.ReadToEnd();

                    ServiceResult = ServiceResult.Replace("< ", "<");
                    ServiceResult = ServiceResult.Replace(" >", ">");
                    ServiceResult = ServiceResult.Replace("</ ", "</");

                    int posY = 0;
                    int posX = 0;

                    posX = ServiceResult.IndexOf("<urn:MsgId>") + 11;
                    posY = ServiceResult.IndexOf("</urn:MsgId>");
                    MsgIdReq = ServiceResult.Substring(posX, posY - posX);

                    posX = ServiceResult.IndexOf("<urn:CreDtTm>") + 13;
                    posY = ServiceResult.IndexOf("</urn:CreDtTm>");
                    CreDtTmReq = ServiceResult.Substring(posX, posY - posX);

                    posX = ServiceResult.IndexOf("<urn:BICFI>") + 11;
                    posY = ServiceResult.IndexOf("</urn:BICFI>");
                    BICFIReq = ServiceResult.Substring(posX, posY - posX);

                    posX = ServiceResult.IndexOf("<urn:InstdAgt><urn:FinInstnId><urn:BICFI>") + 41;
                    posY = ServiceResult.IndexOf("</urn:BICFI></urn:FinInstnId></urn:InstdAgt>");
                    BICFIReq1 = ServiceResult.Substring(posX, posY - posX);

                    posX = ServiceResult.IndexOf("<urn:OrgnlMsgId>") + 16;
                    posY = ServiceResult.IndexOf("</urn:OrgnlMsgId>");
                    OrgnlMsgId = ServiceResult.Substring(posX, posY - posX);

                    posX = ServiceResult.IndexOf("<urn:OrgnlMsgNmId>") + 18;
                    posY = ServiceResult.IndexOf("</urn:OrgnlMsgNmId>");
                    OrgnlMsgNmId = ServiceResult.Substring(posX, posY - posX);

                    posX = ServiceResult.IndexOf("<urn:GrpSts>") + 12;
                    posY = ServiceResult.IndexOf("</urn:GrpSts>");

                    if (posY != -1)
                        GrpSts = ServiceResult.Substring(posX, posY - posX);


                    posX = ServiceResult.IndexOf("<urn:TxSts>") + 11;
                    posY = ServiceResult.IndexOf("</urn:TxSts>");

                    if (posY != -1)
                        TxSts = ServiceResult.Substring(posX, posY - posX);

                    posX = ServiceResult.IndexOf("<urn:AnyBIC>") + 12;
                    posY = ServiceResult.IndexOf("</urn:AnyBIC>");
                    AnyBIC = ServiceResult.Substring(posX, posY - posX);


                    posX = ServiceResult.IndexOf("<urn:Cd>") + 8;
                    posY = ServiceResult.IndexOf("</urn:Cd>");

                    if (posY != -1)
                        Cd = ServiceResult.Substring(posX, posY - posX);

                    posX = ServiceResult.IndexOf("<urn:AddtlInf>") + 14;
                    posY = ServiceResult.IndexOf("</urn:AddtlInf>");

                    if (posY != -1)
                        AddtlInf = ServiceResult.Substring(posX, posY - posX);


                    posX = ServiceResult.IndexOf("<urn:ClrSysRef>") + 15;
                    posY = ServiceResult.IndexOf("</urn:ClrSysRef>");

                    if (posY != -1)
                        ClrSysRef = ServiceResult.Substring(posX, posY - posX);
                }
            }
        }

        public void RetiroVentanilla(string sMsgId, string sCreDtTm, string sAuthstn_Prtry1, string sAuthstn_Prtry2, string sNbOfTxs, string sCtrlSum,
                                     string sIntrBkSttlmDt, string sSttlmMtd, string sClrSys_Cd, string sInstgAgt_FinInstnId_BICFI, string sInstgAgt_BrnchId_Id,
                                     string sInstdAgt_FinInstnId_BICFI, string sInstrId, string sEndToEndId, string sTxId, string sIntrBkSttlmAmt,
                                     string sChrgBr, string sCdtr_Nm, string sCdtr_Id, string sCdtr_Cd, string sCdtr_MobNb, string sCdtrAgt_FinInstnId_BICFI,
                                     string sCdtrAgt_Id, string sCdtrAgtAcct_Othr_Id, string sCdtrAgtAcct_Prtry, string sCcy, string sDbtr_Nm,
                                     string sDbtr_Id, string sDbtr_Cd, string sDbtr_MobNb, string sDbtrAcct_Id, string sDbtrAcct_Prtry, string sDbtrAgt_FinInstnId_BICFI,
                                     string sIp, string sUsuario)
        {
            HttpWebRequest request = CreateSOAPWebRequest();

            XmlDocument SOAPReqBody = new XmlDocument();

            SOAPReqBody.LoadXml(@"<soapenv:Envelope xmlns:soapenv=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:ven=""http://www.bce.fin.ec/wsdl/srr/VentanillaCompartidaSRRWS"" xmlns:urn=""urn:iso:std:iso:20022:tech:xsd:pacs.003.001.04"">
                                   <soapenv:Header/>
                                       <soapenv:Body>
                                          <ven:retirarDineroVC>
                                             <documentoRetiro>
                                                <urn:FIToFICstmrDrctDbt>
                                                   <urn:GrpHdr>
                                                      <urn:MsgId>"+ sMsgId + @"</urn:MsgId>
                                                      <urn:CreDtTm>"+ sCreDtTm + @"</urn:CreDtTm>
                                                      <urn:Authstn>
                                                         <urn:Prtry>"+ sAuthstn_Prtry1 + @"</urn:Prtry>
                                                      </urn:Authstn>
                                                      <urn:Authstn>
                                                         <urn:Prtry>"+ sAuthstn_Prtry2 + @"</urn:Prtry>
                                                      </urn:Authstn>
                                                      <urn:NbOfTxs>"+ sNbOfTxs + @"</urn:NbOfTxs>
                                                      <urn:CtrlSum>"+ sCtrlSum + @"</urn:CtrlSum>
                                                      <urn:IntrBkSttlmDt>"+ sIntrBkSttlmDt + @"</urn:IntrBkSttlmDt>
                                                      <urn:SttlmInf>
                                                         <urn:SttlmMtd>"+ sSttlmMtd + @"</urn:SttlmMtd>
                                                         <urn:ClrSys>
                                                            <urn:Cd>"+ sClrSys_Cd + @"</urn:Cd>
                                                         </urn:ClrSys>
                                                      </urn:SttlmInf>
                                                      <urn:InstgAgt>
                                                         <urn:FinInstnId>
                                                            <urn:BICFI>"+ sInstgAgt_FinInstnId_BICFI + @"</urn:BICFI>
                                                         </urn:FinInstnId>
                                                         <urn:BrnchId>
                                                            <urn:Id>"+ sInstgAgt_BrnchId_Id + @"</urn:Id>
                                                         </urn:BrnchId>
                                                      </urn:InstgAgt>
                                                      <urn:InstdAgt>
                                                         <urn:FinInstnId>
                                                            <urn:BICFI>"+ sInstdAgt_FinInstnId_BICFI + @"</urn:BICFI>
                                                         </urn:FinInstnId>
                                                      </urn:InstdAgt>
                                                   </urn:GrpHdr>
                                                   <urn:DrctDbtTxInf>
                                                      <urn:PmtId>
                                                         <urn:InstrId>"+ sInstrId + @"</urn:InstrId>
                                                         <urn:EndToEndId>"+ sEndToEndId + @"</urn:EndToEndId>
                                                         <urn:TxId>"+ sTxId + @"</urn:TxId>
                                                      </urn:PmtId>
                                                      <urn:IntrBkSttlmAmt Ccy=""USD"">"+ sIntrBkSttlmAmt + @"</urn:IntrBkSttlmAmt>
                                                      <urn:ChrgBr>"+ sChrgBr + @"</urn:ChrgBr>
                                                        <urn:Cdtr>
                                                            <urn:Nm>"+ sCdtr_Nm + @"</urn:Nm>
                                                            <urn:Id>
                                                            <urn:PrvtId>
                                                                <urn:Othr>
                                                                    <urn:Id>"+ sCdtr_Id + @"</urn:Id>
                                                                    <urn:SchmeNm>
                                                                        <urn:Cd>"+ sCdtr_Cd + @"</urn:Cd>
                                                                    </urn:SchmeNm>
                                                                </urn:Othr>
                                                            </urn:PrvtId>
                                                            </urn:Id>
                                                            <urn:CtctDtls>
                                                            <urn:MobNb>"+ sCdtr_MobNb + @"</urn:MobNb>
                                                            </urn:CtctDtls>
                                                        </urn:Cdtr>
                                                        <urn:CdtrAgt>
                                                            <urn:FinInstnId>
                                                            <urn:BICFI>"+ sCdtrAgt_FinInstnId_BICFI + @"</urn:BICFI>
                                                            </urn:FinInstnId>
                                                            <urn:BrnchId>
                                                            <urn:Id>"+ sCdtrAgt_Id + @"</urn:Id>
                                                            </urn:BrnchId>
                                                        </urn:CdtrAgt>
                                                        <urn:CdtrAgtAcct>
                                                            <urn:Id>
                                                            <urn:Othr>
                                                                <urn:Id>"+ sCdtrAgtAcct_Othr_Id + @"</urn:Id>
                                                            </urn:Othr>
                                                            </urn:Id>
                                                            <urn:Tp>
                                                            <urn:Prtry>"+ sCdtrAgtAcct_Prtry + @"</urn:Prtry>
                                                            </urn:Tp>
                                                            <urn:Ccy>"+ sCcy + @"</urn:Ccy>
                                                        </urn:CdtrAgtAcct>
                                                        <urn:Dbtr>
                                                            <urn:Nm>"+ sDbtr_Nm + @"</urn:Nm>
                                                            <urn:Id>
                                                            <urn:PrvtId>
                                                                <urn:Othr>
                                                                    <urn:Id>"+ sDbtr_Id + @"</urn:Id>
                                                                    <urn:SchmeNm>
                                                                        <urn:Cd>"+ sDbtr_Cd + @"</urn:Cd>
                                                                    </urn:SchmeNm>
                                                                </urn:Othr>
                                                            </urn:PrvtId>
                                                            </urn:Id>
                                                            <urn:CtctDtls>
                                                            <urn:MobNb>"+ sDbtr_MobNb + @"</urn:MobNb>
                                                            </urn:CtctDtls>
                                                        </urn:Dbtr>
                                                        <urn:DbtrAcct>
                                                            <urn:Id>
                                                            <urn:Othr>
                                                                <urn:Id>"+ sDbtrAcct_Id + @"</urn:Id>
                                                            </urn:Othr>
                                                            </urn:Id>
                                                            <urn:Tp>
                                                            <urn:Prtry>"+ sDbtrAcct_Prtry + @"</urn:Prtry>
                                                            </urn:Tp>
                                                            <urn:Ccy>" + sCcy + @"</urn:Ccy>
                                                        </urn:DbtrAcct>
                                                        <urn:DbtrAgt>
                                                            <urn:FinInstnId>
                                                            <urn:BICFI>"+ sDbtrAgt_FinInstnId_BICFI + @"</urn:BICFI>
                                                            </urn:FinInstnId>
                                                        </urn:DbtrAgt>
                                                    </urn:DrctDbtTxInf>
                                                </urn:FIToFICstmrDrctDbt>
                                                </documentoRetiro>
                                                <ip>"+ sIp + @"</ip>
                                                <usuario>" + sUsuario + @"</usuario>
                                            </ven:retirarDineroVC>
                                        </soapenv:Body>
                                    </soapenv:Envelope>");

            using (Stream stream = request.GetRequestStream())
            {
                SOAPReqBody.Save(stream);
            }

            using (WebResponse Serviceres = request.GetResponse())
            {
                using (StreamReader rd = new StreamReader(Serviceres.GetResponseStream()))
                {
                    var ServiceResult = rd.ReadToEnd();

                    ServiceResult = ServiceResult.Replace("< ", "<");
                    ServiceResult = ServiceResult.Replace(" >", ">");
                    ServiceResult = ServiceResult.Replace("</ ", "</");

                    //int posY = 0;
                    //int posX = 0;

                    /*posX = ServiceResult.IndexOf("<urn:MsgId>") + 11;
                    posY = ServiceResult.IndexOf("</urn:MsgId>");
                    MsgIdReq = ServiceResult.Substring(posX, posY - posX);

                    posX = ServiceResult.IndexOf("<urn:CreDtTm>") + 13;
                    posY = ServiceResult.IndexOf("</urn:CreDtTm>");
                    CreDtTmReq = ServiceResult.Substring(posX, posY - posX);

                    posX = ServiceResult.IndexOf("<urn:BICFI>") + 11;
                    posY = ServiceResult.IndexOf("</urn:BICFI>");
                    BICFIReq = ServiceResult.Substring(posX, posY - posX);

                    posX = ServiceResult.IndexOf("<urn:InstdAgt><urn:FinInstnId><urn:BICFI>") + 41;
                    posY = ServiceResult.IndexOf("</urn:BICFI></urn:FinInstnId></urn:InstdAgt>");
                    BICFIReq1 = ServiceResult.Substring(posX, posY - posX);

                    posX = ServiceResult.IndexOf("<urn:OrgnlMsgId>") + 16;
                    posY = ServiceResult.IndexOf("</urn:OrgnlMsgId>");
                    OrgnlMsgId = ServiceResult.Substring(posX, posY - posX);

                    posX = ServiceResult.IndexOf("<urn:OrgnlMsgNmId>") + 18;
                    posY = ServiceResult.IndexOf("</urn:OrgnlMsgNmId>");
                    OrgnlMsgNmId = ServiceResult.Substring(posX, posY - posX);

                    posX = ServiceResult.IndexOf("<urn:GrpSts>") + 12;
                    posY = ServiceResult.IndexOf("</urn:GrpSts>");
                    GrpSts = ServiceResult.Substring(posX, posY - posX);

                    posX = ServiceResult.IndexOf("<urn:AnyBIC>") + 12;
                    posY = ServiceResult.IndexOf("</urn:AnyBIC>");
                    AnyBIC = ServiceResult.Substring(posX, posY - posX);

                    posX = ServiceResult.IndexOf("<urn:Cd>") + 8;
                    posY = ServiceResult.IndexOf("</urn:Cd>");
                    Cd = ServiceResult.Substring(posX, posY - posX);

                    posX = ServiceResult.IndexOf("<urn:AddtlInf>") + 14;
                    posY = ServiceResult.IndexOf("</urn:AddtlInf>");
                    AddtlInf = ServiceResult.Substring(posX, posY - posX);*/
                }
            }
        }
    }
}
