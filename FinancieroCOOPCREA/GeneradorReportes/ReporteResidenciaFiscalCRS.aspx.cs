using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDatosObjetos;
using CapaDatosGeneradorReportes;
using CapaDatosDAL;
using Ionic.Zip;
using System.IO;
using System.Xml;
using System.Text;
using System.Xml.Linq;
using ClosedXML.Excel;
using CapaDeValidacion;

public partial class GeneradorReportes_ReporteResidenciaFiscalCRS : System.Web.UI.Page
{
    string sError, sPvError, sPvMensaje, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ReporteResidenciaFiscalCRS";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
    }

    void GenerarXML()
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        try
        {
            lblDia.Text = txtFechaFinal.Text.Substring(0, 2);
            lblMes.Text = txtFechaFinal.Text.Substring(3, 2);
            lblAnio.Text = txtFechaFinal.Text.Substring(6);
            ddlIdTipoMenssg_SelectedIndexChanged(null, null);

            DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).ReportefCRS(txtFechaInicial.Text, txtFechaFinal.Text, ddlIdTipoMenssg.SelectedItem.Text, objUse.SCodigoUser, out sPvMensaje, out sPvError, out sError);

            if (sError.Length == 0)
            {
                if (sPvError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GENERAR DATOS ReporteCRS", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GENERAR DATOS ReporteCRS");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR ReporteCRS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR ReporteCRS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            if (sPvMensaje.Length != 0)
            {
                //SINOMessageBox1.ShowMessage("Revisar Mensaje : " + sPvMensaje + "¿ Desea Generar el XML?", "CRS");
                OKMessageBox1.ShowMessage("Revisar Mensaje : " + sPvMensaje + "", "CRS");
                return;
                //mtdgenerarxml();
            }
            else
            {
                mtdgenerarxml();
                //SINOMessageBox1.ShowMessage("¿ Desea Generar el XML?", "CRS");
            }

            #region xml 

            #endregion
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERARA XML", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERARA XML");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }


    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        mtdgenerarxml();
    }

    void mtdgenerarxml()
    {
        string RUC;

        DataSet dtN1 = new DataSet();
        DataSet dtN2 = new DataSet();
        DataSet dtN3 = new DataSet();


        //string sSendingcompanyin, sTransmittingcountry, sReceivingcountry, sMessagetype, sWarning, sContact, sMessagerefid, sMessagetypeindic, sCorrmessagerefid, sReportingperiod, sCodigo_socio;
        string sSendingcompanyin, sTransmittingcountry, sReceivingcountry, sMessagetype, sMessagerefid, sMessagetypeindic, sReportingperiod;
        string sRescountrycode, sRin, sIssuedby, sIntype, sSucursal, sNametype, sLegaladdresstype, sCountrycode, sAddressfree, sDoctypeindic, sDocrefid, sDoctypeindic2, sDocrefid3;
        string sWarning, sContact, sCorrmessagerefid; // campos opcionales
        dtN1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select * FROM TEMP_CRS_DATOS_COOPERATIVA", out sError));
        if (sError.Length != 0)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
        if (dtN1.Tables[0].Rows.Count != 0)
        {

            RUC = dtN1.Tables[0].Rows[0]["sendingcompanyin"].ToString();

            //MessageSpec
            sSendingcompanyin = dtN1.Tables[0].Rows[0]["sendingcompanyin"].ToString();
            sTransmittingcountry = dtN1.Tables[0].Rows[0]["transmittingcountry"].ToString();
            sReceivingcountry = dtN1.Tables[0].Rows[0]["receivingcountry"].ToString();
            sMessagetype = dtN1.Tables[0].Rows[0]["messagetype"].ToString();
            sWarning = "";//dtN1.Tables[0].Rows[0]["warning"].ToString(); campo opcional
            sContact = "";//dtN1.Tables[0].Rows[0]["contact"].ToString(); campo opcional
            sMessagerefid = dtN1.Tables[0].Rows[0]["messagerefid"].ToString();
            sCorrmessagerefid = ""; //dtN1.Tables[0].Rows[0]["corrmessagerefid"].ToString(); opcional en la crs1 obligatorio en la CRs2
            sMessagetypeindic = dtN1.Tables[0].Rows[0]["messagetypeindic"].ToString();
            sReportingperiod = dtN1.Tables[0].Rows[0]["reportingperiod"].ToString();

            // ReportingFI
            sRescountrycode = dtN1.Tables[0].Rows[0]["rescountrycode"].ToString();
            sRin = dtN1.Tables[0].Rows[0]["rin"].ToString();
            sIssuedby = dtN1.Tables[0].Rows[0]["Issuedby"].ToString();
            sIntype = dtN1.Tables[0].Rows[0]["intype"].ToString();
            sDocrefid = dtN1.Tables[0].Rows[0]["docrefid"].ToString();
            sSucursal = dtN1.Tables[0].Rows[0]["sucursal"].ToString();
            sNametype = dtN1.Tables[0].Rows[0]["nametype"].ToString();
            sLegaladdresstype = dtN1.Tables[0].Rows[0]["Legaladdresstype"].ToString();
            sCountrycode = dtN1.Tables[0].Rows[0]["Countrycode"].ToString();
            sAddressfree = dtN1.Tables[0].Rows[0]["Addressfree"].ToString();
            sDoctypeindic = dtN1.Tables[0].Rows[0]["Doctypeindic"].ToString();
            sDocrefid = dtN1.Tables[0].Rows[0]["Docrefid"].ToString();

        }
        else
        {
            OKMessageBox1.ShowMessage("No hay Datos para Generar el Archivo XML...", "CARGAR DATOS");
            return;
        }



        #region ReportingGroup
        //string sAccountnumber, sAcctnumbertype, sClosedaccount, sPreexistingaccount, sDormantaccount, sRescountrycodeP_nat, sIin, sIssuedby5, sIntype6, sNametype7, sFirtsname, sXnlnametype, sMiddlename, sXnlnametype8, sLastname, sXnlnametype9, 
        //    sLegaladdresstype10, sCountrycode11, sAddressfree12, sBirthdate, sCountrycode13, sAccountbalance, sCurrcode, sType, sPaymentamnt, sCurrcode14;

        dtN3 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select doctypeindic2, docrefid3, accountnumber, acctnumbertype, closedaccount, preexistingaccount, dormantaccount, " +
                                                                                  " rescountrycode, tin, issuedby5, intype6, nametype7, firtsname, xnlnametype, middlename, xnlnametype8, lastname, " +
                                                                                  " xnlnametype9, legaladdresstype10, countrycode11, addressfree12, birthdate, " +
                                                                                  " countrycode13, accountbalance, currcode, type, paymentamnt, currcode14 " +
                                                                                  " from temp_crs_datos_persona_natural ", out sError));

        if (sError.Length != 0)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS crs_datos_persona_natural", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS crs_datos_persona_natural");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }



        #endregion




        //sMessagetypeindic = ddlIdTipoMenssg.SelectedItem.Text;


        string ruta, rutaPrin, rutazip, md5;
        //lblNumIns.Text = RUC;

        ZipFile zip = new ZipFile();

        rutaPrin = @"C:\ResidenciaFiscal-CRS_SRI";
        Directory.CreateDirectory(rutaPrin);

        //ruta = @"" + rutaPrin + "\\RTF";
        ruta = @"" + rutaPrin + "\\CRS" + lblAnio.Text;
        Directory.CreateDirectory(ruta);

        rutazip = ruta + "\\" + "CRS" + lblAnio.Text + ".xml";
        //md5 = @"" + ruta + "\\" + "D01_" + lblNumIns.Text + "_" + lblDia.Text + "-" + lblMes.Text + "-" + lblAnio.Text + "-hash" + ".txt"; ;//Nombre de archivo txt en cual se escribe el codigo hash del archivo XML
        //FileStream myFileStream = new FileStream(ruta + "\\" + "CRS" + lblAnio.Text + ".xml", FileMode.Create);
        FileStream myFileStream = new FileStream(ruta + "\\" + "CRS" + lblAnio.Text + ".xml", FileMode.Create);
        XmlTextWriter writerxml = new XmlTextWriter(myFileStream, Encoding.UTF8);

        writerxml.WriteStartDocument();

        XNamespace n1 = "http://www.w3.org/2001/XMLSchema-instance";
        XElement cabecera = new XElement("CRS_OECD", new XAttribute("id", "anexocrs"));

        XElement MessageSpec = new XElement("MessageSpec",
            new XElement("SendingCompanyIN", sSendingcompanyin),
            new XElement("TransmittingCountry", sTransmittingcountry),
            new XElement("ReceivingCountry", sReceivingcountry),
            new XElement("MessageType", sMessagetype),
            //new XElement("Warning", sWarning), // campo opcional
            //new XElement("Contact", sContact),// campo opcional
            new XElement("MessageRefId", sMessagerefid),
            new XElement("MessageTypeIndic", sMessagetypeindic),
            new XElement("ReportingPeriod", sReportingperiod));

        XElement CrsBody = new XElement("CrsBody");
        XElement ReportingFI = new XElement("ReportingFI",
            new XElement("ResCountryCode", sRescountrycode),
            new XElement("IN", new XAttribute("issuedBy", sIssuedby), new XAttribute("INType", sIntype), sRin),
            new XElement("Name", new XAttribute("nameType", sNametype), sSucursal.ToUpper()));

        XElement Address = new XElement("Address", new XAttribute("legalAddressType", sLegaladdresstype),
            new XElement("CountryCode", sCountrycode),
            new XElement("AddressFree", sAddressfree));

        XElement DocSpec = new XElement("DocSpec",
            new XElement("DocTypeIndic", lblDocTypeIndic.Text),
            new XElement("DocRefId", sDocrefid));

        XElement ReportingGroup = new XElement("ReportingGroup");
        for (int i = 0; i < dtN3.Tables[0].Rows.Count; i++)
        {
            XElement AccountReport = new XElement("AccountReport"/*
                                              new XElement("ValDebito", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALDEBITO"].ToString()).ToString("#####0.00")),
                                              new XElement("ValCredito", Convert.ToDecimal(dtN1.Tables[0].Rows[i]["VALCREDITO"].ToString()).ToString("#####0.00"))*/);

            XElement RGDocSpec = new XElement("DocSpec",
            new XElement("DocTypeIndic", dtN3.Tables[0].Rows[i]["doctypeindic2"].ToString()),
            new XElement("DocRefId", dtN3.Tables[0].Rows[i]["docrefid3"].ToString()));

            XElement RGAccountNumber = new XElement("AccountNumber", new XAttribute("AcctNumberType", dtN3.Tables[0].Rows[i]["acctnumbertype"].ToString()),
                                                                     //new XAttribute("UndocumentedAccount", dtN3.Tables[0].Rows[i]["UNDOCUMENTEDACCOUNT"].ToString()), //opcional
                                                                     new XAttribute("ClosedAccount", dtN3.Tables[0].Rows[i]["CLOSEDACCOUNT"].ToString()),
                                                                     new XAttribute("PreexistingAccount", dtN3.Tables[0].Rows[i]["PREEXISTINGACCOUNT"].ToString()),
                                                                     new XAttribute("DormantAccount", dtN3.Tables[0].Rows[i]["DORMANTACCOUNT"].ToString()), dtN3.Tables[0].Rows[i]["ACCOUNTNUMBER"].ToString());

            XElement RGAccountHolder = new XElement("AccountHolder");
            XElement RGIndividual = new XElement("Individual",
                                    new XElement("ResCountryCode", dtN3.Tables[0].Rows[i]["RESCOUNTRYCODE"].ToString()),
                                    new XElement("TIN", new XAttribute("issuedBy", dtN3.Tables[0].Rows[i]["issuedby5"].ToString()),
                                                        //new XAttribute("INType", dtN3.Tables[0].Rows[i]["intype6"].ToString()), 
                                                        dtN3.Tables[0].Rows[i]["TIN"].ToString()));

            XElement RGName = new XElement("Name", new XAttribute("nameType", dtN3.Tables[0].Rows[i]["NAMETYPE7"].ToString()),
                              //new XElement("PrecedingTitle", dtN3.Tables[0].Rows[i]["PRECEDINGTITLE"].ToString()), //opcional
                              //new XElement("Title", dtN3.Tables[0].Rows[i]["TITLE"].ToString()), //opcional
                              new XElement("FirstName", new XAttribute("xnlNameType", dtN3.Tables[0].Rows[i]["xnlnametype"]), dtN3.Tables[0].Rows[i]["firtsname"].ToString()), //obligatorio
                              new XElement("MiddleName", new XAttribute("xnlNameType", dtN3.Tables[0].Rows[i]["xnlnametype8"]), dtN3.Tables[0].Rows[i]["MIDDLENAME"].ToString()), //opcional
                                                                                                                                                                                  //new XElement("NamePrefix", new XAttribute("xnlNameType", "Conexion Nombre"), dtN3.Tables[0].Rows[i]["NAMEPREFIX"].ToString()),  // opcional
                              new XElement("LastName", new XAttribute("xnlNameType", dtN3.Tables[0].Rows[i]["xnlnametype9"]), dtN3.Tables[0].Rows[i]["LASTNAME"].ToString())  //obligatorio
                                                                                                                                                                              //new XElement("GenerationIdentifier", dtN3.Tables[0].Rows[i]["GENERATIONIDENTIFIER"].ToString()),// opcional
                                                                                                                                                                              //new XElement("Suffix", dtN3.Tables[0].Rows[i]["SUFFIX"].ToString()),// opcional
                                                                                                                                                                              //new XElement("GeneralSuffix", dtN3.Tables[0].Rows[i]["GENERALSUFFIX"].ToString()) // opcional
                );

            IEnumerable<XElement> lista = from elimina in RGName.Elements("MiddleName")  // campo opcionarl si esta vacio no genere el tag
                                          where (string)elimina == ""
                                          select elimina;
            lista.Remove();

            XElement RGAddress = new XElement("Address", new XAttribute("legalAddressType", dtN3.Tables[0].Rows[i]["legaladdresstype10"].ToString()),
            new XElement("CountryCode", dtN3.Tables[0].Rows[i]["COUNTRYCODE11"].ToString()));
            /*
            XElement RGAddressFix = new XElement("AddressFix",
            new XElement("Street", "Calle del Sujeto reportable (Individual)"),
            new XElement("BuildingIdentifier", "Nombre de Casa/Edificio del Sujeto reportable (Individual)"),
            new XElement("SuiteIdentifier", "Número de oficina del Sujeto reportable (Individual)"),
            new XElement("FloorIdentifier", "Número de piso del Sujeto reportable Individual"),
            new XElement("DistrictName", "Nombre del distrito o barrio del Sujeto reportable (Individual)"),
            new XElement("POB", "Número de oficina postal del Sujeto reportable Individual"),
            new XElement("PostCode", "Código postal del Sujeto reportable (Individual)"),
            new XElement("City", "Ciudad del Sujeto reportable (Individual)"),
            new XElement("CountrySubentity", "Provincia/Estado/Departamento del Sujeto reportable (Individual)"));*/ //Opcional reeemplaza al AddressFree solo de ir uno de los dos

            XElement RGAddressFree = new XElement("AddressFree", dtN3.Tables[0].Rows[i]["ADDRESSFREE12"].ToString());


            XElement RGBirthInfo = new XElement("BirthInfo",
            new XElement("BirthDate", dtN3.Tables[0].Rows[i]["birthdate"].ToString())//,
                                                                                     //new XElement("City", dtN3.Tables[0].Rows[i]["countrycode13"].ToString())//,
                                                                                     //new XElement("CitySubentity", "Distrito o barrio de nacimiento del Sujeto reportable (Individual)")
            );

            XElement RGCountryInfo = new XElement("CountryInfo",
            new XElement("CountryCode", dtN3.Tables[0].Rows[i]["COUNTRYCODE13"].ToString()));

            XElement RGAccountBalance = new XElement("AccountBalance", new XAttribute("currCode", dtN3.Tables[0].Rows[i]["CURRCODE"].ToString()), dtN3.Tables[0].Rows[i]["ACCOUNTBALANCE"].ToString());


            ReportingGroup.Add(AccountReport);
            AccountReport.Add(RGDocSpec);
            AccountReport.Add(RGAccountNumber);
            AccountReport.Add(RGAccountHolder);
            RGAccountHolder.Add(RGIndividual);





            RGIndividual.Add(RGName);
            RGIndividual.Add(RGAddress);
            RGIndividual.Add(RGBirthInfo);    //Opcional
            RGBirthInfo.Add(RGCountryInfo);   //Opcional

            AccountReport.Add(RGAccountBalance);
            //RGAddress.Add(RGAddressFix);       //Opcional
            RGAddress.Add(RGAddressFree);


            //for (int j = 0; j < dtN1.Tables[0].Rows.Count; j++)
            //{
            XElement RGPayment = new XElement("Payment",
            new XElement("Type", dtN3.Tables[0].Rows[i]["type"].ToString()),
            new XElement("PaymentAmnt", new XAttribute("currCode", dtN3.Tables[0].Rows[i]["currcode14"].ToString()), dtN3.Tables[0].Rows[i]["paymentamnt"].ToString())); // campo obligatorio

            AccountReport.Add(RGPayment);
            //}

        }

        cabecera.Add(MessageSpec);
        CrsBody.Add(ReportingFI);
        ReportingFI.Add(Address);
        ReportingFI.Add(DocSpec);
        CrsBody.Add(ReportingGroup);

        cabecera.Add(CrsBody);
        cabecera.WriteTo(writerxml);
        writerxml.Close();

        zip.AddFile(rutazip, "");
        //zip.AddFile(md5, "");
        zip.Save(ruta + ".zip");

        if (Directory.Exists(ruta))
        {
            Directory.Delete(ruta, true);
        }


        Response.Redirect("~/printxls.aspx?archivo=" + ruta + ".zip");
    }
    void ArchivoExcel()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            try
            {
                DataSet ds = (new clsReportes((objGeneral)Session["servidor"])).ReportefCRS(txtFechaInicial.Text, txtFechaFinal.Text,ddlIdTipoMenssg.SelectedItem.Text, objUse.SCodigoUser, out sPvMensaje, out sPvError, out sError);

                if (sError.Length == 0)
                {
                    if (sPvError.Length != 0)
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GENERAR DATOS ReporteCRS", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GENERAR DATOS ReporteCRS");
                            return;
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                            return;
                        }
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR DATOSReporteCRS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR DATOSReporteCRS");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }


            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR EXTRUCTURA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR EXTRUCTURA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            DataSet dtN_con = new DataSet();
            DataSet dtN1 = new DataSet();
            //DataTable dtN1 = new DataTable();
            DataSet dtN2 = new DataSet();
            DataSet dtN3 = new DataSet();
            DataSet dtN4 = new DataSet();
            DataSet dtN5 = new DataSet();
            DataSet dtdatos = new DataSet();
            string sconsulta = "";

            try
            {
                dtN_con = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("SELECT COUNT(*) LN_EXISTE  from  TEMP_CRS_DATOS_PERSONA_NATURAL ", out sError));

                if (Convert.ToDecimal(dtN_con.Tables[0].Rows[0]["LN_EXISTE"].ToString()) > 0)

                {
                    sconsulta = "select * from TEMP_CRS_DATOS_COOPERATIVA,TEMP_CRS_DATOS_PERSONA_NATURAL";
                }
                else
                {
                    sconsulta = "select * from TEMP_CRS_DATOS_COOPERATIVA";
                }


                dtN1 = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql(sconsulta, out sError));

                if (sError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS EXCEL  - CRS_DATOS_COOPERATIVA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS EXCEL  - CRS_DATOS_COOPERATIVA");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }

            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS EXCEL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS EXCEL");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }


            ZipFile zipArchivos = new ZipFile();
            string a1, a2, a3, a4, a5;
            string rutaPrin = @"C:\CRS";
            Directory.CreateDirectory(rutaPrin);

            string subruta = @"" + rutaPrin + "\\ArchivosExcel";
            Directory.CreateDirectory(subruta);

            var wba1 = new XLWorkbook();
            wba1.Worksheets.Add(dtN1.Tables[0]);

            a1 = subruta + "\\CRS_V_2.xlsx";
            wba1.SaveAs(subruta + "\\CRS_V_2.xlsx");



            zipArchivos.AddFile(a1, "");


            zipArchivos.Save(subruta + ".zip");


            if (Directory.Exists(subruta))
            {
                Directory.Delete(subruta, true);
            }
            Response.Redirect("~/printxls.aspx?archivo=" + subruta + ".zip");
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR ARCHIVO EXCEL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR ARCHIVO EXCEL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnGenerarZip_Click(object sender, EventArgs e)
    {
        DateTime date;
        if (txtFechaInicial.Text.Length != 0 && txtFechaFinal.Text.Length != 0)
        {
            if (DateTime.TryParseExact(txtFechaInicial.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
            System.Globalization.DateTimeStyles.None, out date) && DateTime.TryParseExact(txtFechaFinal.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
            System.Globalization.DateTimeStyles.None, out date))
            {
                GenerarXML();
            }
            else
            {
                OKMessageBox1.ShowMessage("Una de las Fechas no Tiene el Formato Correcto...(dd/MM/yyyy)");
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar la Fecha Inicial y la Fecha Final...", "Estructura de Datos");
        }

    }

    protected void btnGenerarExcel_Click(object sender, EventArgs e)
    {
        DateTime date;
        if (txtFechaInicial.Text.Length != 0 && txtFechaFinal.Text.Length != 0)
        {
            if (DateTime.TryParseExact(txtFechaInicial.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
            System.Globalization.DateTimeStyles.None, out date) && DateTime.TryParseExact(txtFechaFinal.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
            System.Globalization.DateTimeStyles.None, out date))
            {
                ArchivoExcel();
            }
            else
            {
                OKMessageBox1.ShowMessage("Una de las Fechas no Tiene el Formato Correcto...(dd/MM/yyyy)");
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar la Fecha Inicial y la Fecha Final...", "Estructura de Datos");
        }
    }


    protected void ddlIdTipoMenssg_SelectedIndexChanged(object sender, EventArgs e)
    {
        //Value = "1" > CRS701 </ asp:ListItem >

        //< asp:ListItem Value = "2" > CRS702 </ asp:ListItem >

        //< asp:ListItem Value = "3" > CRS703 </ asp:ListItem >

        //< asp:ListItem Value = "4" > CRS708 </ asp:ListItem >
        if (ddlIdTipoMenssg.SelectedItem.Text == "CRS701" || ddlIdTipoMenssg.SelectedItem.Text == "CRS708")
        {
            lblDocTypeIndic.Text = "OECD1";
        }

        if (ddlIdTipoMenssg.SelectedItem.Text == "CRS702")
        {
            lblDocTypeIndic.Text = "OECD2";
        }

    }
}