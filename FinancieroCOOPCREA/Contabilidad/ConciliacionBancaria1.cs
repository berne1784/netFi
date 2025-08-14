using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatosContabilidad;
using CapaDatosObjetos;
using System.IO;
using System.Web.UI.HtmlControls;
using System.Text;
using SmartXLS;
using CapaDeValidacion;
using iTextSharp.text;
using iTextSharp.text.pdf;
using CapaDeDatos;
using System.Net;
using ClosedXML.Excel;
using System.Diagnostics;

public partial class Contabilidad_ConciliacionBancaria : System.Web.UI.Page
{
    string sError;
    r2d2 r = new r2d2();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            txtFechaI.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFechaF.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

            lblInsertCabecera.Text = "S";

            btnImprimir.Enabled = false;
            btnImpConciliacion.Enabled = false;

            TabContainer2.ActiveTabIndex = 0;

            DtsContabilidad dtDetalle = new DtsContabilidad();
            ViewState.Add("detalle", dtDetalle);


            lblNewIngreso.Text = "NEW";

            rblDC_SelectedIndexChanged(null, null);

            SucursalContabilidad(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }
        }
    }

    private void SucursalContabilidad(out string sMensajeError, out string sEtiqueta)
    {
        string sParTexto, sPV_Error, sSucursalConta;
        
        sEtiqueta = "";
        sMensajeError = "";


        try
        {
            DataSet dtprcl = (new clsConciliacionBancaria((objGeneral)Session["servidor"])).CargarParametrosModulo(out sSucursalConta, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                lblCodigoSucursalConta.Text = sSucursalConta;
            }
            else
            {
                sEtiqueta = "ERROR : CARGAR PARAMETRO DE SUCURSAL DE CONTABILIDAD";
                sMensajeError = sError;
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

            sEtiqueta = "Exception : SUCURSAL CONTABILIDAD";
            sMensajeError = "Ha ocurrido un error al momento de recuperar la información de la sucursal." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }


    void ListaDatos()
    {
        string sMensajeValida;
        try
        {
            string sValidaFecha = (new clsValidacion()).ValidaFecha("2", txtFechaI.Text, txtFechaF.Text, out sMensajeValida);
            {
                if (sMensajeValida.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeValida);
                    return;
                }
            }

            if (txtCodigoCuenta.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que Ingresar la Cuenta de Banco...");
                return;
            }

            DataSet ds = (new CapaDeDatosContabilidad.clsReportes((objGeneral)Session["servidor"])).CargarDatosEstadoCuenta(((objUsario)Session["usuarios"]).SCodigoEmp, lblCodigoSucursalConta.Text,
                                                        ((objUsario)Session["usuarios"]).SCodigoUser, txtCodigoCuenta.Text, txtCodigoCuenta.Text, "T",
                                                        txtFechaI.Text, txtFechaF.Text, ((objUsario)Session["usuarios"]).SCodigoPer,
                                                        "S", out sError);
            if (sError.Length == 0)
            {
                grdConciliacionBancaria.DataSource = ds.Tables[1];
                grdConciliacionBancaria.DataBind();

                lblSaldoIncial.Text = "0.00";
                txtSaldoFinReg.Text = "0.00";

                if (ds.Tables[1].Rows.Count != 0)
                {
                    lblSaldoIncial.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["saldo_anterior"].ToString()).ToString("######,##0.00");

                    txtSaldoFinReg.Text = Convert.ToDecimal(ds.Tables[1].Rows[ds.Tables[1].Rows.Count - 1]["saldo"].ToString().Trim()).ToString("######,##0.00");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : LISTA DATOS");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex + "ERROR : <br>" + sError, "Exception : LISTA DATOS");
            return;
        }
    }

    void ConciliacionNoRegistrada()
    {
        try
        {
            DataSet ds = (new clsConciliacionBancaria((objGeneral)Session["servidor"])).ListaConciliacionNoReg(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[1].Rows[0][0].ToString() == "ok")
                {
                    grdConciliacionIngreso.DataSource = ds.Tables[0];
                    grdConciliacionIngreso.DataBind();

                    CalcularDebitoCredito();
                }
                else
                {
                    OKMessageBox1.ShowMessage(ds.Tables[0].Rows[0][0].ToString(), "MENSAJE BD : CONCILIACIÓN NO REGISTRADA");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : CONCILIACIÓN NO REGISTRADA");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex + "ERROR : <br> " + sError, "Exceptio : CONCILIACIÓN NO REGISTRADA");
        }
    }

    public void Seleccionar(GridView grd, string schk, CheckBox chk, System.Drawing.Color c, out string Error2)
    {
        try
        {
            Error2 = "";
            for (int i = 0; i < grd.Rows.Count; i++)
            {
                if (chk.Checked)
                {
                    ((CheckBox)grd.Rows[i].FindControl("" + schk + "")).Checked = true;
                    grd.Rows[i].BackColor = c;
                }
                else
                {
                    ((CheckBox)grd.Rows[i].FindControl("" + schk + "")).Checked = false;
                    grd.Rows[i].BackColor = System.Drawing.Color.White;
                }
            }
        }
        catch (Exception ex)
        {
            Error2 = "Exception : SELECCIONAR TODAS LAS OPCIONES <br>" + ex;
            return;
        }
    }

    void Guardar()
    {
        string sMensaje, sPVError, sOutNumeroConciliacionBan, sMensajeValida;
        try
        {
            DataTable dt = new DataTable("dtDetalleConciliacion");

            dt.Columns.Add("pd_fecha_comprobante");
            dt.Columns.Add("pv_com_numero");
            dt.Columns.Add("pn_mes");
            dt.Columns.Add("pv_beneficiario");
            dt.Columns.Add("pv_com_concepto");
            dt.Columns.Add("pv_numero_cheque");
            dt.Columns.Add("pn_debito");
            dt.Columns.Add("pn_credito");
            dt.Columns.Add("pn_saldo");
            dt.Columns.Add("pv_registrado");

            for (int i = 0; i < grdConciliacionBancaria.Rows.Count; i++)
            {
                DataRow dw = dt.NewRow();

                dw["pd_fecha_comprobante"] = ((Label)grdConciliacionBancaria.Rows[i].FindControl("lblFechaGRDCONBANC")).Text;
                dw["pv_com_numero"] = ((Label)grdConciliacionBancaria.Rows[i].FindControl("lblNumeroComprobanteGRDCONBANC")).Text;
                dw["pn_mes"] = Convert.ToDateTime(((Label)grdConciliacionBancaria.Rows[i].FindControl("lblFechaGRDCONBANC")).Text).ToString("MM");
                dw["pv_beneficiario"] = ((Label)grdConciliacionBancaria.Rows[i].FindControl("lblBeneficiarioGRDCONBANC")).Text;
                dw["pv_com_concepto"] = ((Label)grdConciliacionBancaria.Rows[i].FindControl("lblConceptoGRDCONBANC")).Text;
                dw["pv_numero_cheque"] = ((Label)grdConciliacionBancaria.Rows[i].FindControl("lblChequesGRDCONBANC")).Text;
                dw["pn_debito"] = ((Label)grdConciliacionBancaria.Rows[i].FindControl("lblDebitoGRDCONBANC")).Text;
                dw["pn_credito"] = ((Label)grdConciliacionBancaria.Rows[i].FindControl("lblCreditoGRDCONBANC")).Text;
                dw["pn_saldo"] = ((Label)grdConciliacionBancaria.Rows[i].FindControl("lblSaldoGRDCONBANC")).Text;
                dw["pv_registrado"] = ((CheckBox)grdConciliacionBancaria.Rows[i].FindControl("chkSelecciona")).Checked ? "S" : "N";

                dt.Rows.Add(dw);
            }

            for (int j = 0; j < grdConciliacionIngreso.Rows.Count; j++)
            {
                DataRow dw = dt.NewRow();

                dw["pd_fecha_comprobante"] = ((Label)grdConciliacionIngreso.Rows[j].FindControl("lblFechaGRDCONINGRE")).Text;
                dw["pv_com_numero"] = ((Label)grdConciliacionIngreso.Rows[j].FindControl("lblNumeroComprobanteGRDCONINGRE")).Text;
                dw["pn_mes"] = Convert.ToDateTime(((Label)grdConciliacionIngreso.Rows[j].FindControl("lblFechaGRDCONINGRE")).Text).ToString("MM");
                dw["pv_beneficiario"] = ((Label)grdConciliacionIngreso.Rows[j].FindControl("lblBeneficiarioGRDCONINGRE")).Text;
                dw["pv_com_concepto"] = ((Label)grdConciliacionIngreso.Rows[j].FindControl("lblConceptoGRDCONINGRE")).Text;
                dw["pv_numero_cheque"] = ((Label)grdConciliacionIngreso.Rows[j].FindControl("lblChequesGRDCONINGRE")).Text;
                dw["pn_debito"] = ((Label)grdConciliacionIngreso.Rows[j].FindControl("lblDebitoGRDCONINGRE")).Text;
                dw["pn_credito"] = ((Label)grdConciliacionIngreso.Rows[j].FindControl("lblCreditoGRDCONINGRE")).Text;
                dw["pn_saldo"] = "0.00";
                dw["pv_registrado"] = ((CheckBox)grdConciliacionIngreso.Rows[j].FindControl("chkSeleccionaREG")).Checked ? "S" : "N";

                dt.Rows.Add(dw);
            }

            if (dt.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No Existe el Detalle de la Conciliación...");
                return;
            }

            string sValidaFecha = (new clsValidacion()).ValidaFecha("2", txtFechaI.Text, txtFechaF.Text, out sMensajeValida);
            {
                if (sMensajeValida.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeValida, "FECHAS INICIAL Y FINAL");
                    return;
                }
            }


            if ((new clsConciliacionBancaria((objGeneral)Session["servidor"])).GrabarDatosConciliacion(lblInsertCabecera.Text, txtFechaI.Text, txtFechaF.Text, txtCodigoCuenta.Text, lblNombreCuenta.Text,
                                                                               lblSaldoIncial.Text, txtSaldoFinalAntEstCuenta.Text, txtTotChequesMesAntNoCo.Text, txtTotDepMesAntNoRegis.Text,
                                                                               txtDepRegEC.Text, txtChequesCobrados.Text, txtDepNoRegEC.Text, txtChequesNoCobrados.Text, txtSaldoFinReg.Text,
                                                                               txtValorConciliado.Text, txtObservaciones.Text, lblDiferecia.Text,((objUsario)Session["usuarios"]).SCodigoUser,
                                                                               ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                               ((objUsario)Session["usuarios"]).SCodigoEmp, txtNumeroConciliacion.Text, dt,
                                                                               out sOutNumeroConciliacionBan, out sMensaje, out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    txtNumeroConciliacion.Text = sOutNumeroConciliacionBan;
                    BuscarConciliacion();
                    OKMessageBox1.ShowMessage("La Información se Guardo Exitosamente...");
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPVError, "MENSAJE BD : GUARDAR CONCILIACIÓN");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : GUARDAR CONCILIACIÓN");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex + "ERROR : <br>" + sError, "Exception : GUARDAR CONCILIACIÓN");
        }
    }

    void BuscarConciliacion()
    {
        try
        {
            DataSet ds = (new clsConciliacionBancaria((objGeneral)Session["servidor"])).ListaConciliacionBancaria("CD", txtNumeroConciliacion.Text, "", "",
                                                                                        "01/01/1900", "01/01/1900", ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                        ((objUsario)Session["usuarios"]).SCodSuc, out sError);
            if (sError.Length == 0)
            {
                lblFechaConciliacion.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["fecha_hora"].ToString()).ToString("dd/MM/yyyy");
                txtObservaciones.Text = ds.Tables[0].Rows[0]["observaciones"].ToString();
                txtFechaI.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["fecha_inicial"].ToString()).ToString("dd/MM/yyyy");
                txtFechaF.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["fecha_final"].ToString()).ToString("dd/MM/yyyy");
                txtCodigoCuenta.Text = ds.Tables[0].Rows[0]["cue_codigo"].ToString();
                lblNombreCuenta.Text = ds.Tables[0].Rows[0]["cue_descripcion"].ToString();
                lblSaldoIncial.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["saldo_inicial"].ToString()).ToString("######,##0.00");

                txtSaldoFinalAntEstCuenta.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["saldo_fin_est_cue"].ToString()).ToString("######,##0.00");
                txtTotChequesMesAntNoCo.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["tot_cheq_mes_no_cob"].ToString()).ToString("######,##0.00");
                txtTotDepMesAntNoRegis.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["tot_dep_mes_no_reg"].ToString()).ToString("######,##0.00");

                txtDepRegEC.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["depositos_reg"].ToString()).ToString("######,##0.00");
                txtChequesCobrados.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["cheques_cob"].ToString()).ToString("######,##0.00");
                txtSaldoFinReg.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["saldo_fin_reg"].ToString()).ToString("######,##0.00");
                txtDepNoRegEC.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["depositos_no_reg"].ToString()).ToString("######,##0.00");
                txtChequesNoCobrados.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["cheques_no_cob"].ToString()).ToString("######,##0.00");
                txtValorConciliado.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["valor_conciliado"].ToString()).ToString("######,##0.00");

                lblDiferecia.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["diferencia"].ToString()).ToString("###,##0.00");

                grdConciliacionBancaria.DataSource = ds.Tables[1];
                grdConciliacionBancaria.DataBind();

                DtsContabilidad dtDetalle = new DtsContabilidad();
                dtDetalle.dtConciliacionIngreso.Merge(ds.Tables[2], true, MissingSchemaAction.Ignore);

                grdConciliacionIngreso.DataSource = dtDetalle.dtConciliacionIngreso;
                grdConciliacionIngreso.DataBind();

                ViewState.Add("detalle", dtDetalle);


                for (int i = 0; i < grdConciliacionBancaria.Rows.Count; i++)
                {
                    if (((CheckBox)grdConciliacionBancaria.Rows[i].FindControl("chkSelecciona")).Checked == true)
                    {
                        grdConciliacionBancaria.Rows[i].BackColor = System.Drawing.ColorTranslator.FromHtml("#F7FE2E");
                    }
                    else
                    {
                        grdConciliacionBancaria.Rows[i].BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
                    }
                }


                for (int i = 0; i < grdConciliacionIngreso.Rows.Count; i++)
                {
                    if (((CheckBox)grdConciliacionIngreso.Rows[i].FindControl("chkSeleccionaREG")).Checked == true)
                    {
                        grdConciliacionIngreso.Rows[i].BackColor = System.Drawing.ColorTranslator.FromHtml("#F7FE2E");
                    }
                    else
                    {
                        grdConciliacionIngreso.Rows[i].BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
                    }
                }

                btnImprimir.Enabled = true;
                btnImpConciliacion.Enabled = true;
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : BUSCAR CONCILIACIÓN");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex + "ERROR : <br> " + sError, "Exception : BUSCAR CONCILIACIÓN");
        }
    }

    /*
     * deposito + = debitos      numero Comprobante concepto
     * 
     * cheques -
     * 
     * saldo final = saldo incial contables + deposito - cheques
     * 
     * 
     * ---------------------------------------------
     * SALDO SEGUN LIBROS + deposito - cheques saldo incial
     * 
     * CHEQUES GIRADOS Y NO COBRADOS
     * DETALLE 
     * 
     * DEPOSITOS NO REGISTRADOS
     * DETALLE
     * 
     * SALDO CONCILIADO = (SALDO EN LIBROS + CHEQUES - DEPOSITOS) los que estan senalados
     * 
     * DIFERENCIA = SALDO EN BANCOS - SALDO CONCILIADO 
     */

    void ImprimirConciliacion()
    {
        try
        {
            clsTexto t = new clsTexto();
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\ConciliacionInfo_" + ((objUsario)Session["usuarios"]).SCodigoUser + "_" + sIP + ".pdf";

            //********INICIO PDF*******
            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            string pdfpath = Server.MapPath("PDFs");

            Document Doc = new Document(iTextSharp.text.PageSize.LETTER);
            Doc.AddAuthor("Walter Acevedo");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");


            Doc.SetMargins(10.0f, 10.0f, 10.0f, 10f);

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            DataSet ds;
            try
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                objUsario objUse = (objUsario)Session["usuarios"];

                ds = ((new clsInformacion(objGen)).CargarDatosSql("select * from sifv_empresas", out sError));
                if (sError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : INFORMACIÓN DE LA EMPRESA");
                    return;
                }
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : INFORMACIÓN DE LA EMPRESA");
                return;
            }
            Doc.Open();

            PdfContentByte cb = writer.DirectContent;


            //*****************DATOS DE LA EMPRESA**********************
            try
            {
                Font TituloNomEmpresa = FontFactory.GetFont(FontFactory.TIMES, 15, Font.BOLD);
                Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);

                PdfPTable tcab = new PdfPTable(2);
                tcab.WidthPercentage = 100;
                tcab.TotalWidth = page.Width - 120;
                //tcab.LockedWidth = true;
                tcab.HorizontalAlignment = 0;
                float[] widthstcab = new float[] { .3f, .3f };
                tcab.SetWidths(widthstcab);
                tcab.SpacingBefore = 10f;


                PdfPCell celd = new PdfPCell(new Phrase(((objUsario)Session["usuarios"]).SNomEmp, TituloNomEmpresa));
                celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd.HorizontalAlignment = Element.ALIGN_LEFT;
                //celd.Colspan = 3;

                PdfPCell celd1 = new PdfPCell(new Phrase("RUC: " + ds.Tables[0].Rows[0]["RUC"].ToString(), TituloNomEmpresa));
                celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1.HorizontalAlignment = Element.ALIGN_RIGHT;

                PdfPCell celd2 = new PdfPCell(new Phrase("Dirección: " + ds.Tables[0].Rows[0]["DIRECCION"].ToString(), letravalor));
                celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                celd2.Colspan = 2;

                PdfPCell celd3 = new PdfPCell(new Phrase("Teléfono: " + ds.Tables[0].Rows[0]["TELEFONO"].ToString(), letravalor));
                celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd3.HorizontalAlignment = Element.ALIGN_LEFT;
                celd3.Colspan = 2;

                tcab.AddCell(celd);
                tcab.AddCell(celd1);
                tcab.AddCell(celd2);
                tcab.AddCell(celd3);

                Doc.Add(tcab);

            }
            catch (Exception ex)
            {
                Doc.Close();
                OKMessageBox1.ShowMessage("" + ex, "Exception : DATOS DE LA EMRPESA");
                return;
            }
            //*********************FIN DATOS DEL LA EMPRESA***********************************


            //*********************DATOS CABECERA CONCILIACION********************
            try
            {
                Font TituloCabecera = FontFactory.GetFont(FontFactory.TIMES, 13, Font.BOLD);
                Font SubtitulosProv = FontFactory.GetFont(FontFactory.TIMES, 12, Font.BOLD);
                Font Subtitulos = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);

                PdfPTable tCabComp = new PdfPTable(6);
                tCabComp.WidthPercentage = 100;
                tCabComp.TotalWidth = page.Width - 90;
                tCabComp.HorizontalAlignment = 0;
                float[] widthstcabComp = new float[] { .2f, .1f, .2f, .2f, .1f, .1f };
                tCabComp.SetWidths(widthstcabComp);
                tCabComp.SpacingBefore = 10f;

                PdfPCell celd1Cab = new PdfPCell(new Phrase("CONCILIACIÓN BANCARIA" + "\n\n", TituloCabecera));
                celd1Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1Cab.HorizontalAlignment = Element.ALIGN_CENTER;
                celd1Cab.Colspan = 6;
                tCabComp.AddCell(celd1Cab);

                //----------------------------------------

                PdfPCell celd2Cab = new PdfPCell(new Phrase("Nro. Conciliación:", Subtitulos));
                celd2Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                tCabComp.AddCell(celd2Cab);

                PdfPCell celd3Cab = new PdfPCell(new Phrase(txtNumeroConciliacion.Text, Subtitulos));
                celd3Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd3Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                tCabComp.AddCell(celd3Cab);

                PdfPCell celd4Cab = new PdfPCell(new Phrase("Cuenta:", Subtitulos));
                celd4Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd4Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                tCabComp.AddCell(celd4Cab);

                PdfPCell celd5Cab = new PdfPCell(new Phrase(txtCodigoCuenta.Text, Subtitulos));
                celd5Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd5Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                tCabComp.AddCell(celd5Cab);

                PdfPCell celFecIni = new PdfPCell(new Phrase("Fecha Inicial: ", Subtitulos));
                celFecIni.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celFecIni.HorizontalAlignment = Element.ALIGN_LEFT;
                tCabComp.AddCell(celFecIni);

                PdfPCell celFecIni1 = new PdfPCell(new Phrase(txtFechaI.Text, Subtitulos));
                celFecIni1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celFecIni1.HorizontalAlignment = Element.ALIGN_LEFT;
                tCabComp.AddCell(celFecIni1);

                //----------------------------------------------

                PdfPCell celd6Cab = new PdfPCell(new Phrase("Fecha de Conciliación:", Subtitulos));
                celd6Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd6Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                tCabComp.AddCell(celd6Cab);

                PdfPCell celd7Cab = new PdfPCell(new Phrase(lblFechaConciliacion.Text, Subtitulos));
                celd7Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd7Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                tCabComp.AddCell(celd7Cab);

                PdfPCell celd8Cab = new PdfPCell(new Phrase("Nombre Cuenta:", Subtitulos));
                celd8Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd8Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                tCabComp.AddCell(celd8Cab);

                PdfPCell celd9Cab = new PdfPCell(new Phrase(lblNombreCuenta.Text, Subtitulos));
                celd9Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                tCabComp.AddCell(celd9Cab);

                PdfPCell celFecFin1 = new PdfPCell(new Phrase("Fecha Final:", Subtitulos));
                celFecFin1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celFecFin1.HorizontalAlignment = Element.ALIGN_LEFT;
                tCabComp.AddCell(celFecFin1);

                PdfPCell celFecFin2 = new PdfPCell(new Phrase(txtFechaF.Text + "\n\n", Subtitulos));
                celFecFin2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celFecFin2.HorizontalAlignment = Element.ALIGN_LEFT;
                tCabComp.AddCell(celFecFin2);

                Doc.Add(tCabComp);
            }
            catch (Exception ex)
            {
                Doc.Close();
                OKMessageBox1.ShowMessage("" + ex, "Exception : DATOS CABECERA CONCILIACION");
                return;
            }
            //*********************FIN DATOS CABECERA CONCILIACION********************


            //***********************************DETALLE ETIQUETAS**********************************
            try
            {

                Font TituloCabDet = FontFactory.GetFont(FontFactory.TIMES, 13, Font.BOLD);
                Font SubtitulosCabDet = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);

                PdfPTable tDetComp = new PdfPTable(8);
                tDetComp.WidthPercentage = 100;
                tDetComp.TotalWidth = page.Width - 90;
                tDetComp.HorizontalAlignment = 0;
                float[] widthstDetComp = new float[] { .2f, .2f, .2f, .4f, .1f, .1f, .1f, .2f };
                tDetComp.SetWidths(widthstDetComp);


                PdfPCell celd1Det = new PdfPCell(new Phrase("Fecha" + "\n", SubtitulosCabDet));
                celd1Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd1Det.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetComp.AddCell(celd1Det);

                PdfPCell celd2Det = new PdfPCell(new Phrase("Comprobante" + "\n", SubtitulosCabDet));
                celd2Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd2Det.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetComp.AddCell(celd2Det);

                PdfPCell celd3Det = new PdfPCell(new Phrase("Beneficiario" + "\n", SubtitulosCabDet));
                celd3Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd3Det.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetComp.AddCell(celd3Det);

                PdfPCell celd3DetB = new PdfPCell(new Phrase("Concepto" + "\n", SubtitulosCabDet));
                celd3DetB.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd3DetB.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetComp.AddCell(celd3DetB);

                PdfPCell celd4Det = new PdfPCell(new Phrase("Cheques" + "\n", SubtitulosCabDet));
                celd4Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd4Det.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetComp.AddCell(celd4Det);

                PdfPCell celd5Det = new PdfPCell(new Phrase("Débitos" + "\n", SubtitulosCabDet));
                celd5Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd5Det.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetComp.AddCell(celd5Det);

                PdfPCell celd6Det = new PdfPCell(new Phrase("Créditos" + "\n", SubtitulosCabDet));
                celd6Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd6Det.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetComp.AddCell(celd6Det);

                PdfPCell celd7Det = new PdfPCell(new Phrase("SALDO" + "\n", SubtitulosCabDet));
                celd7Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd7Det.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetComp.AddCell(celd7Det);

                Doc.Add(tDetComp);

            }
            catch (Exception ex)
            {
                Doc.Close();
                OKMessageBox1.ShowMessage("" + ex, "Exception : DETALLE ETIQUETAS");
                return;
            }
            //***********************************FIN DETALLE ETIQUETAS**********************************


            PdfPTable tRecuadro = new PdfPTable(3);
            tRecuadro.WidthPercentage = 100;
            tRecuadro.TotalWidth = page.Width - 90;
            float[] widthstRecuadro = new float[] { .4f, .1f, .1f };
            tRecuadro.SetWidths(widthstRecuadro);

            //**********************************DETALLE****************************
            try
            {
                Font LetraContenido = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL);
                Font LetraTitulos = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);

                PdfPTable tDetInfComp = new PdfPTable(8);
                tDetInfComp.WidthPercentage = 100;
                tDetInfComp.TotalWidth = page.Width - 90;
                //tDetInfComp.LockedWidth = true;
                tDetInfComp.HorizontalAlignment = 0;
                float[] widthstDetInfComp = new float[] { .2f, .2f, .2f, .4f, .1f, .1f, .1f, .2f };
                tDetInfComp.SetWidths(widthstDetInfComp);
                //tDetInfComp.SpacingBefore = 10f;
                string sDebitoCredit = "lblDebitoGRDCONBANC", sTitulo="Depósitos no Registrados";
                decimal sTotalDebCred = 0;
                int sColSpan = 5;
                for(int j=0;j<2;j++)
                {
                    sTotalDebCred = 0;

                    PdfPCell celdTitulo = new PdfPCell(new Phrase("\n" + sTitulo + "\n\n", LetraTitulos));
                    celdTitulo.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdTitulo.HorizontalAlignment = Element.ALIGN_CENTER;
                    celdTitulo.Colspan = 8;
                    tDetInfComp.AddCell(celdTitulo);

                    for (int i = 0; i < grdConciliacionBancaria.Rows.Count; i++)
                    {
                        if (((CheckBox)grdConciliacionBancaria.Rows[i].FindControl("chkSelecciona")).Checked == false)
                        {
                            if (Convert.ToDecimal(((Label)grdConciliacionBancaria.Rows[i].FindControl(""+ sDebitoCredit + "")).Text) != 0)
                            {
                                PdfPCell celd1Det = new PdfPCell(new Phrase(((Label)grdConciliacionBancaria.Rows[i].FindControl("lblFechaGRDCONBANC")).Text, LetraContenido));
                                celd1Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celd1Det.HorizontalAlignment = Element.ALIGN_LEFT;
                                tDetInfComp.AddCell(celd1Det);

                                PdfPCell celd2Det = new PdfPCell(new Phrase(((Label)grdConciliacionBancaria.Rows[i].FindControl("lblNumeroComprobanteGRDCONBANC")).Text, LetraContenido));
                                celd2Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celd2Det.HorizontalAlignment = Element.ALIGN_LEFT;
                                tDetInfComp.AddCell(celd2Det);

                                PdfPCell celd3Det = new PdfPCell(new Phrase(((Label)grdConciliacionBancaria.Rows[i].FindControl("lblBeneficiarioGRDCONBANC")).Text, LetraContenido));
                                celd3Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celd3Det.HorizontalAlignment = Element.ALIGN_LEFT;
                                tDetInfComp.AddCell(celd3Det);

                                PdfPCell celd3DetB = new PdfPCell(new Phrase(((Label)grdConciliacionBancaria.Rows[i].FindControl("lblConceptoGRDCONBANC")).Text, LetraContenido));
                                celd3DetB.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celd3DetB.HorizontalAlignment = Element.ALIGN_LEFT;
                                tDetInfComp.AddCell(celd3DetB);

                                PdfPCell celd4Det = new PdfPCell(new Phrase(((Label)grdConciliacionBancaria.Rows[i].FindControl("lblChequesGRDCONBANC")).Text, LetraContenido));
                                celd4Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celd4Det.HorizontalAlignment = Element.ALIGN_RIGHT;
                                tDetInfComp.AddCell(celd4Det);

                                PdfPCell celd5Det = new PdfPCell(new Phrase(((Label)grdConciliacionBancaria.Rows[i].FindControl("lblDebitoGRDCONBANC")).Text, LetraContenido));
                                celd5Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celd5Det.HorizontalAlignment = Element.ALIGN_RIGHT;
                                tDetInfComp.AddCell(celd5Det);

                                PdfPCell celd6Det = new PdfPCell(new Phrase(((Label)grdConciliacionBancaria.Rows[i].FindControl("lblCreditoGRDCONBANC")).Text, LetraContenido));
                                celd6Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celd6Det.HorizontalAlignment = Element.ALIGN_RIGHT;
                                tDetInfComp.AddCell(celd6Det);

                                PdfPCell celd7Det = new PdfPCell(new Phrase(((Label)grdConciliacionBancaria.Rows[i].FindControl("lblSaldoGRDCONBANC")).Text, LetraContenido));
                                celd7Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celd7Det.HorizontalAlignment = Element.ALIGN_RIGHT;
                                tDetInfComp.AddCell(celd7Det);

                                sTotalDebCred += Convert.ToDecimal(((Label)grdConciliacionBancaria.Rows[i].FindControl(""+ sDebitoCredit + "")).Text);
                            }
                        }
                    }

                    PdfPCell celdTot1DebCred = new PdfPCell(new Phrase("TOTAL: ", LetraTitulos));
                    celdTot1DebCred.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdTot1DebCred.HorizontalAlignment = Element.ALIGN_RIGHT;
                    celdTot1DebCred.Colspan = sColSpan;
                    tDetInfComp.AddCell(celdTot1DebCred);


                    PdfPCell celdTotDebCred = new PdfPCell(new Phrase(Convert.ToDecimal(sTotalDebCred).ToString("######,##0.00"), LetraTitulos));
                    celdTotDebCred.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdTotDebCred.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetInfComp.AddCell(celdTotDebCred);

                    PdfPCell celdTot2DebCred = new PdfPCell(new Phrase("", LetraContenido));
                    celdTot2DebCred.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdTot2DebCred.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetInfComp.AddCell(celdTot2DebCred);

                    if (sDebitoCredit == "lblDebitoGRDCONBANC")
                    {
                        PdfPCell celdTot3DebCred = new PdfPCell(new Phrase("", LetraContenido));
                        celdTot3DebCred.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdTot3DebCred.HorizontalAlignment = Element.ALIGN_LEFT;
                        tDetInfComp.AddCell(celdTot3DebCred);
                    }

                    sDebitoCredit = "lblCreditoGRDCONBANC";
                    sColSpan = 6;
                    sTitulo = "Cheques Girados y no Cobrados";
                }

                PdfPCell celda = new PdfPCell((tDetInfComp));
                celda.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celda.HorizontalAlignment = Element.ALIGN_CENTER;
                celda.BorderWidth = 1f;
                celda.Colspan = 3;
                tRecuadro.AddCell(celda);

                Doc.Add(tRecuadro);


                //*************************TOTALES DE CONCILIACION**************************************
                try
                {
                    decimal sOperacion1 = 0, sOperacion2=0;

                    sOperacion1 = Convert.ToDecimal(lblSaldoIncial.Text) + Convert.ToDecimal(txtChequesCobrados.Text);
                    sOperacion2 = sOperacion1 - Convert.ToDecimal(txtDepRegEC.Text);

                    Font Totales = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                    Font LetraFirmas = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);

                    PdfPTable tTotComp = new PdfPTable(2);
                    tTotComp.WidthPercentage = 100;
                    tTotComp.TotalWidth = page.Width - 120;
                    //tTotComp.LockedWidth = true;
                    tTotComp.HorizontalAlignment = 0;
                    float[] widthstTotComp = new float[] { .2f, .1f };
                    tTotComp.SetWidths(widthstTotComp);
                    tTotComp.SpacingBefore = 10f;

                    //-----------------------------------------------

                    PdfPCell celd1TotComp = new PdfPCell(new Phrase("SALDO CONCILIADO: ", Totales));
                    celd1TotComp.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd1TotComp.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tTotComp.AddCell(celd1TotComp);

                    PdfPCell celd2TotComp = new PdfPCell(new Phrase(Convert.ToDecimal(txtValorConciliado.Text).ToString("######,##0.00"), Totales));
                    celd2TotComp.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd2TotComp.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tTotComp.AddCell(celd2TotComp);

                    //------------------------------------------------

                    PdfPCell celd3TotComp = new PdfPCell(new Phrase("DIFERENCIA: ", Totales));
                    celd3TotComp.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd3TotComp.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tTotComp.AddCell(celd3TotComp);

                    PdfPCell celd4TotComp = new PdfPCell(new Phrase(Convert.ToDecimal(lblDiferecia.Text).ToString("######,##0.00"), Totales));
                    celd4TotComp.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd4TotComp.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tTotComp.AddCell(celd4TotComp);
                    
                    Doc.Add(tTotComp);
                }
                catch (Exception ex)
                {
                    Doc.Close();
                    OKMessageBox1.ShowMessage("" + ex, "Exception : TOTALES FACTURA");
                    return;
                }
                //*************************FIN TOTALES CONCILIACION**************************************+


                //***************************FIRMAS***********************************
                try
                {
                    Font LetraFirmas = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                    Font LetraFechas = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);

                    PdfPTable tFirmasComp = new PdfPTable(1);
                    tFirmasComp.WidthPercentage = 100;
                    tFirmasComp.TotalWidth = page.Width - 120;
                    tFirmasComp.HorizontalAlignment = 0;
                    float[] widthstFirmasComp = new float[] { .2f, };
                    tFirmasComp.SetWidths(widthstFirmasComp);
                    tFirmasComp.SpacingBefore = 10f;

                    PdfPCell celd1FirComp = new PdfPCell(new Phrase("\n\n" + "______________________________" + "\n\n"
                                                                           + "Elaborado por: " + ((objUsario)Session["usuarios"]).SNomApe, LetraFirmas));
                    celd1FirComp.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd1FirComp.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFirmasComp.AddCell(celd1FirComp);

                    PdfPCell celd1FirCompFec = new PdfPCell(new Phrase("Fecha de Impresión: " + System.DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"), LetraFechas));
                    celd1FirCompFec.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd1FirCompFec.HorizontalAlignment = Element.ALIGN_LEFT;
                    tFirmasComp.AddCell(celd1FirCompFec);

                    Doc.Add(tFirmasComp);
                }
                catch (Exception ex)
                {
                    Doc.Close();
                    OKMessageBox1.ShowMessage("" + ex, "Exception : FIRMAS");
                    return;
                }
                //***************************FIN FIRMAS***********************************

            }
            catch (Exception ex)
            {
                Doc.Close();
                OKMessageBox1.ShowMessage("" + ex, "Exception : DETALLE CONCILIACION");
                return;
            }
            //**********************************FIN DETALLE****************************



            System.Xml.XmlTextReader xmlReader = new System.Xml.XmlTextReader(new StringReader(html));

            Doc.Close();
            string path = fic;
            WebClient client = new WebClient();
            Byte[] buffer = client.DownloadData(path);

            if (buffer != null)
            {
                Response.ContentType = "application/pdf";

                Response.AddHeader("Content-Disposition", "attachment;filename=" + path);

                Response.TransmitFile(path);
            }

        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : IMPRIMIR CONCILIACIÓN");
        }
    }

    void Imprimir()
    {
        try
        {
            clsTexto t = new clsTexto();
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\Conciliacion_" + ((objUsario)Session["usuarios"]).SCodigoUser + "_" + sIP + ".pdf";

            //********INICIO PDF*******
            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            string pdfpath = Server.MapPath("PDFs");

            Document Doc = new Document(iTextSharp.text.PageSize.LETTER);
            Doc.AddAuthor("Walter Acevedo");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");


            Doc.SetMargins(10.0f, 10.0f, 10.0f, 10f);

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            DataSet ds;
            try
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                objUsario objUse = (objUsario)Session["usuarios"];

                ds = ((new clsInformacion(objGen)).CargarDatosSql("select * from sifv_empresas", out sError));
                if (sError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : INFORMACIÓN DE LA EMPRESA");
                    return;
                }
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : INFORMACIÓN DE LA EMPRESA");
                return;
            }
            Doc.Open();

            PdfContentByte cb = writer.DirectContent;


            //*****************DATOS DE LA EMPRESA**********************
            try
            {
                Font TituloNomEmpresa = FontFactory.GetFont(FontFactory.TIMES, 15, Font.BOLD);
                Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);

                PdfPTable tcab = new PdfPTable(2);
                tcab.WidthPercentage = 100;
                tcab.TotalWidth = page.Width - 120;
                //tcab.LockedWidth = true;
                tcab.HorizontalAlignment = 0;
                float[] widthstcab = new float[] { .3f, .3f };
                tcab.SetWidths(widthstcab);
                tcab.SpacingBefore = 10f;


                PdfPCell celd = new PdfPCell(new Phrase(((objUsario)Session["usuarios"]).SNomEmp, TituloNomEmpresa));
                celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd.HorizontalAlignment = Element.ALIGN_LEFT;
                //celd.Colspan = 3;

                PdfPCell celd1 = new PdfPCell(new Phrase("RUC: " + ds.Tables[0].Rows[0]["RUC"].ToString(), TituloNomEmpresa));
                celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1.HorizontalAlignment = Element.ALIGN_RIGHT;

                PdfPCell celd2 = new PdfPCell(new Phrase("Dirección: " + ds.Tables[0].Rows[0]["DIRECCION"].ToString(), letravalor));
                celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                celd2.Colspan = 2;

                PdfPCell celd3 = new PdfPCell(new Phrase("Teléfono: " + ds.Tables[0].Rows[0]["TELEFONO"].ToString(), letravalor));
                celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd3.HorizontalAlignment = Element.ALIGN_LEFT;
                celd3.Colspan = 2;

                tcab.AddCell(celd);
                tcab.AddCell(celd1);
                tcab.AddCell(celd2);
                tcab.AddCell(celd3);

                Doc.Add(tcab);

            }
            catch (Exception ex)
            {
                Doc.Close();
                OKMessageBox1.ShowMessage("" + ex, "Exception : DATOS DE LA EMRPESA");
                return;
            }
            //*********************FIN DATOS DEL LA EMPRESA***********************************


            //*********************DATOS CABECERA CONCILIACION********************
            try
            {
                Font TituloCabecera = FontFactory.GetFont(FontFactory.TIMES, 13, Font.BOLD);
                Font SubtitulosProv = FontFactory.GetFont(FontFactory.TIMES, 12, Font.BOLD);
                Font Subtitulos = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);

                PdfPTable tCabComp = new PdfPTable(6);
                tCabComp.WidthPercentage = 100;
                tCabComp.TotalWidth = page.Width - 90;
                tCabComp.HorizontalAlignment = 0;
                float[] widthstcabComp = new float[] { .2f, .1f, .2f, .2f, .1f, .1f };
                tCabComp.SetWidths(widthstcabComp);
                tCabComp.SpacingBefore = 10f;

                PdfPCell celd1Cab = new PdfPCell(new Phrase("CONCILIACIÓN BANCARIA" + "\n\n", TituloCabecera));
                celd1Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1Cab.HorizontalAlignment = Element.ALIGN_CENTER;
                celd1Cab.Colspan = 6;
                tCabComp.AddCell(celd1Cab);

                //----------------------------------------

                PdfPCell celd2Cab = new PdfPCell(new Phrase("Nro. Conciliación:", Subtitulos));
                celd2Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                tCabComp.AddCell(celd2Cab);

                PdfPCell celd3Cab = new PdfPCell(new Phrase(txtNumeroConciliacion.Text, Subtitulos));
                celd3Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd3Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                tCabComp.AddCell(celd3Cab);

                PdfPCell celd4Cab = new PdfPCell(new Phrase("Cuenta:", Subtitulos));
                celd4Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd4Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                tCabComp.AddCell(celd4Cab);

                PdfPCell celd5Cab = new PdfPCell(new Phrase(txtCodigoCuenta.Text, Subtitulos));
                celd5Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd5Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                tCabComp.AddCell(celd5Cab);

                PdfPCell celFecIni = new PdfPCell(new Phrase("Fecha Inicial: ", Subtitulos));
                celFecIni.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celFecIni.HorizontalAlignment = Element.ALIGN_LEFT;
                tCabComp.AddCell(celFecIni);

                PdfPCell celFecIni1 = new PdfPCell(new Phrase(txtFechaI.Text, Subtitulos));
                celFecIni1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celFecIni1.HorizontalAlignment = Element.ALIGN_LEFT;
                tCabComp.AddCell(celFecIni1);

                //----------------------------------------------

                PdfPCell celd6Cab = new PdfPCell(new Phrase("Fecha de Conciliación:", Subtitulos));
                celd6Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd6Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                tCabComp.AddCell(celd6Cab);

                PdfPCell celd7Cab = new PdfPCell(new Phrase(lblFechaConciliacion.Text, Subtitulos));
                celd7Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd7Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                tCabComp.AddCell(celd7Cab);

                PdfPCell celd8Cab = new PdfPCell(new Phrase("Nombre Cuenta:", Subtitulos));
                celd8Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd8Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                tCabComp.AddCell(celd8Cab);

                PdfPCell celd9Cab = new PdfPCell(new Phrase(lblNombreCuenta.Text, Subtitulos));
                celd9Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                tCabComp.AddCell(celd9Cab);

                PdfPCell celFecFin1 = new PdfPCell(new Phrase("Fecha Final:", Subtitulos));
                celFecFin1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celFecFin1.HorizontalAlignment = Element.ALIGN_LEFT;
                tCabComp.AddCell(celFecFin1);

                PdfPCell celFecFin2 = new PdfPCell(new Phrase(txtFechaF.Text, Subtitulos));
                celFecFin2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celFecFin2.HorizontalAlignment = Element.ALIGN_LEFT;
                tCabComp.AddCell(celFecFin2);

                Doc.Add(tCabComp);
            }
            catch (Exception ex)
            {
                Doc.Close();
                OKMessageBox1.ShowMessage("" + ex, "Exception : DATOS CABECERA CONCILIACION");
                return;
            }
            //*********************FIN DATOS CABECERA CONCILIACION********************


            //*********************DATOS CABECERA CONCILIACION DATOS INFORMACION********************
            try
            {
                Font TituloCabecera = FontFactory.GetFont(FontFactory.TIMES, 13, Font.BOLD);
                Font SubtitulosProv = FontFactory.GetFont(FontFactory.TIMES, 12, Font.BOLD);
                Font Subtitulos = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);

                PdfPTable tCabComp = new PdfPTable(4);
                tCabComp.WidthPercentage = 100;
                tCabComp.TotalWidth = page.Width - 120;
                tCabComp.HorizontalAlignment = 0;
                float[] widthstcabComp = new float[] { .2f, .2f, .2f, .2f };
                tCabComp.SetWidths(widthstcabComp);
                tCabComp.SpacingBefore = 10f;

                PdfPCell celd2Cab = new PdfPCell(new Phrase("Saldo Final Estado Cuenta", Subtitulos));
                celd2Cab.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd2Cab.HorizontalAlignment = Element.ALIGN_CENTER;
                tCabComp.AddCell(celd2Cab);

                PdfPCell celd3Cab = new PdfPCell(new Phrase("Total Cheques Mes Ant. NO Cobrados", Subtitulos));
                celd3Cab.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd3Cab.HorizontalAlignment = Element.ALIGN_CENTER;
                tCabComp.AddCell(celd3Cab);

                PdfPCell celd4Cab = new PdfPCell(new Phrase("Total Dep Mes Ant. NO Registrados", Subtitulos));
                celd4Cab.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd4Cab.HorizontalAlignment = Element.ALIGN_CENTER;
                tCabComp.AddCell(celd4Cab);

                PdfPCell celd5Cab = new PdfPCell(new Phrase("Saldo Inicial", Subtitulos));
                celd5Cab.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd5Cab.HorizontalAlignment = Element.ALIGN_CENTER;
                tCabComp.AddCell(celd5Cab);

                //----------------------------------------------

                PdfPCell celd6Cab = new PdfPCell(new Phrase(txtSaldoFinalAntEstCuenta.Text, Subtitulos));
                celd6Cab.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd6Cab.HorizontalAlignment = Element.ALIGN_CENTER;
                tCabComp.AddCell(celd6Cab);

                PdfPCell celd7Cab = new PdfPCell(new Phrase(txtTotChequesMesAntNoCo.Text, Subtitulos));
                celd7Cab.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd7Cab.HorizontalAlignment = Element.ALIGN_CENTER;
                tCabComp.AddCell(celd7Cab);

                PdfPCell celd8Cab = new PdfPCell(new Phrase(txtTotDepMesAntNoRegis.Text, Subtitulos));
                celd8Cab.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd8Cab.HorizontalAlignment = Element.ALIGN_CENTER;
                tCabComp.AddCell(celd8Cab);

                PdfPCell celd9Cab = new PdfPCell(new Phrase(lblSaldoIncial.Text, Subtitulos));
                celd9Cab.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd9Cab.HorizontalAlignment = Element.ALIGN_CENTER;
                tCabComp.AddCell(celd9Cab);

                Doc.Add(tCabComp);
            }
            catch (Exception ex)
            {
                Doc.Close();
                OKMessageBox1.ShowMessage("" + ex, "Exception : DATOS CABECERA INFORMACION");
                return;
            }
            //*********************FIN DATOS CABECERA CONCILIACION INFORMACION********************

            Chunk cOfi2 = new Chunk("\n", FontFactory.GetFont("Verdana", 9, Font.NORMAL));
            Paragraph pOfi2 = new Paragraph();
            pOfi2.Alignment = Element.ALIGN_CENTER;
            pOfi2.Add(cOfi2);
            Doc.Add(pOfi2);

            //***********************************DETALLE ETIQUETAS**********************************
            try
            {

                Font TituloCabDet = FontFactory.GetFont(FontFactory.TIMES, 13, Font.BOLD);
                Font SubtitulosCabDet = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);

                PdfPTable tDetComp = new PdfPTable(9);
                tDetComp.WidthPercentage = 100;
                tDetComp.TotalWidth = page.Width - 90;
                tDetComp.HorizontalAlignment = 0;
                float[] widthstDetComp = new float[] { .2f, .2f, .2f, .4f, .1f, .1f, .1f, .2f, .05f };
                tDetComp.SetWidths(widthstDetComp);


                PdfPCell celd1Det = new PdfPCell(new Phrase("Fecha" + "\n", SubtitulosCabDet));
                celd1Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd1Det.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetComp.AddCell(celd1Det);

                PdfPCell celd2Det = new PdfPCell(new Phrase("Comprobante" + "\n", SubtitulosCabDet));
                celd2Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd2Det.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetComp.AddCell(celd2Det);

                PdfPCell celd3Det = new PdfPCell(new Phrase("Beneficiario" + "\n", SubtitulosCabDet));
                celd3Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd3Det.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetComp.AddCell(celd3Det);

                PdfPCell celd3DetB = new PdfPCell(new Phrase("Concepto" + "\n", SubtitulosCabDet));
                celd3DetB.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd3DetB.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetComp.AddCell(celd3DetB);

                PdfPCell celd4Det = new PdfPCell(new Phrase("Cheques" + "\n", SubtitulosCabDet));
                celd4Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd4Det.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetComp.AddCell(celd4Det);

                PdfPCell celd5Det = new PdfPCell(new Phrase("Débitos" + "\n", SubtitulosCabDet));
                celd5Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd5Det.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetComp.AddCell(celd5Det);

                PdfPCell celd6Det = new PdfPCell(new Phrase("Créditos" + "\n", SubtitulosCabDet));
                celd6Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd6Det.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetComp.AddCell(celd6Det);

                PdfPCell celd7Det = new PdfPCell(new Phrase("SALDO" + "\n", SubtitulosCabDet));
                celd7Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd7Det.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetComp.AddCell(celd7Det);

                PdfPCell celd8Det = new PdfPCell(new Phrase("C" + "\n", SubtitulosCabDet));
                celd8Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd8Det.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetComp.AddCell(celd8Det);

                Doc.Add(tDetComp);

            }
            catch (Exception ex)
            {
                Doc.Close();
                OKMessageBox1.ShowMessage("" + ex, "Exception : DETALLE ETIQUETAS");
                return;
            }
            //***********************************FIN DETALLE ETIQUETAS**********************************


            PdfPTable tRecuadro = new PdfPTable(3);
            tRecuadro.WidthPercentage = 100;
            tRecuadro.TotalWidth = page.Width - 90;
            float[] widthstRecuadro = new float[] { .4f, .1f, .1f };
            tRecuadro.SetWidths(widthstRecuadro);

            //**********************************DETALLE****************************
            try
            {
                Font LetraContenido = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL);
                Font LetraCon = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);

                PdfPTable tDetInfComp = new PdfPTable(9);
                tDetInfComp.WidthPercentage = 100;
                tDetInfComp.TotalWidth = page.Width - 90;
                //tDetInfComp.LockedWidth = true;
                tDetInfComp.HorizontalAlignment = 0;
                float[] widthstDetInfComp = new float[] { .2f, .2f, .2f, .4f, .1f, .1f, .1f, .2f, .05f };
                tDetInfComp.SetWidths(widthstDetInfComp);
                //tDetInfComp.SpacingBefore = 10f;

                for (int i = 0; i < grdConciliacionBancaria.Rows.Count; i++)
                {
                    PdfPCell celd1Det = new PdfPCell(new Phrase(((Label)grdConciliacionBancaria.Rows[i].FindControl("lblFechaGRDCONBANC")).Text, LetraContenido));
                    celd1Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd1Det.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetInfComp.AddCell(celd1Det);

                    PdfPCell celd2Det = new PdfPCell(new Phrase(((Label)grdConciliacionBancaria.Rows[i].FindControl("lblNumeroComprobanteGRDCONBANC")).Text, LetraContenido));
                    celd2Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd2Det.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetInfComp.AddCell(celd2Det);

                    PdfPCell celd3Det = new PdfPCell(new Phrase(((Label)grdConciliacionBancaria.Rows[i].FindControl("lblBeneficiarioGRDCONBANC")).Text, LetraContenido));
                    celd3Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd3Det.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetInfComp.AddCell(celd3Det);

                    PdfPCell celd3DetB = new PdfPCell(new Phrase(((Label)grdConciliacionBancaria.Rows[i].FindControl("lblConceptoGRDCONBANC")).Text, LetraContenido));
                    celd3DetB.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd3DetB.HorizontalAlignment = Element.ALIGN_LEFT;
                    tDetInfComp.AddCell(celd3DetB);

                    PdfPCell celd4Det = new PdfPCell(new Phrase(((Label)grdConciliacionBancaria.Rows[i].FindControl("lblChequesGRDCONBANC")).Text, LetraContenido));
                    celd4Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd4Det.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetInfComp.AddCell(celd4Det);

                    PdfPCell celd5Det = new PdfPCell(new Phrase(((Label)grdConciliacionBancaria.Rows[i].FindControl("lblDebitoGRDCONBANC")).Text, LetraContenido));
                    celd5Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd5Det.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetInfComp.AddCell(celd5Det);

                    PdfPCell celd6Det = new PdfPCell(new Phrase(((Label)grdConciliacionBancaria.Rows[i].FindControl("lblCreditoGRDCONBANC")).Text, LetraContenido));
                    celd6Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd6Det.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetInfComp.AddCell(celd6Det);

                    PdfPCell celd7Det = new PdfPCell(new Phrase(((Label)grdConciliacionBancaria.Rows[i].FindControl("lblSaldoGRDCONBANC")).Text, LetraContenido));
                    celd7Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd7Det.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetInfComp.AddCell(celd7Det);

                    if (((CheckBox)grdConciliacionBancaria.Rows[i].FindControl("chkSelecciona")).Checked == true)
                    {
                        PdfPCell celd8Det = new PdfPCell(new Phrase("S", LetraCon));
                        celd8Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd8Det.HorizontalAlignment = Element.ALIGN_CENTER;
                        tDetInfComp.AddCell(celd8Det);
                    }
                    else
                    {
                        PdfPCell celd8Det = new PdfPCell(new Phrase("N", LetraCon));
                        celd8Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd8Det.HorizontalAlignment = Element.ALIGN_CENTER;
                        tDetInfComp.AddCell(celd8Det);
                    }

                }

                PdfPCell celda = new PdfPCell((tDetInfComp));
                celda.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celda.HorizontalAlignment = Element.ALIGN_CENTER;
                celda.BorderWidth = 1f;
                celda.Colspan = 3;
                tRecuadro.AddCell(celda);

                Doc.Add(tRecuadro);

            }
            catch (Exception ex)
            {
                Doc.Close();
                OKMessageBox1.ShowMessage("" + ex, "Exception : DETALLE CONCILIACION");
                return;
            }
            //**********************************FIN DETALLE****************************


            //*************************TOTALES DE CONCILIACION**************************************
            try
            {
                Font LetraContenido = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);

                Font Totales = FontFactory.GetFont(FontFactory.TIMES, 12, Font.BOLD);
                Font LetraFirmas = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);

                PdfPTable tTotComp = new PdfPTable(4);
                tTotComp.WidthPercentage = 100;
                tTotComp.TotalWidth = page.Width - 120;
                //tTotComp.LockedWidth = true;
                tTotComp.HorizontalAlignment = 0;
                float[] widthstTotComp = new float[] { .2f, .1f, .2F, .1f };
                tTotComp.SetWidths(widthstTotComp);
                tTotComp.SpacingBefore = 10f;

                //-----------------------------------------------

                PdfPCell celd1TotComp = new PdfPCell(new Phrase("Depósitos Reg: ", LetraContenido));
                celd1TotComp.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1TotComp.HorizontalAlignment = Element.ALIGN_RIGHT;
                tTotComp.AddCell(celd1TotComp);

                PdfPCell celd2TotComp = new PdfPCell(new Phrase(txtDepRegEC.Text, LetraContenido));
                celd2TotComp.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2TotComp.HorizontalAlignment = Element.ALIGN_RIGHT;
                tTotComp.AddCell(celd2TotComp);

                PdfPCell celd3TotComp = new PdfPCell(new Phrase("Depósitos No Reg.(E.C): ", LetraContenido));
                celd3TotComp.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd3TotComp.HorizontalAlignment = Element.ALIGN_RIGHT;
                tTotComp.AddCell(celd3TotComp);

                PdfPCell celd4TotComp = new PdfPCell(new Phrase(txtDepNoRegEC.Text, LetraContenido));
                celd4TotComp.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd4TotComp.HorizontalAlignment = Element.ALIGN_RIGHT;
                tTotComp.AddCell(celd4TotComp);


                //---------------------------------------

                PdfPCell celd5TotComp = new PdfPCell(new Phrase("Cheques Cobrados: ", LetraContenido));
                celd5TotComp.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd5TotComp.HorizontalAlignment = Element.ALIGN_RIGHT;
                tTotComp.AddCell(celd5TotComp);

                PdfPCell celd6TotComp = new PdfPCell(new Phrase(txtChequesCobrados.Text, LetraContenido));
                celd6TotComp.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd6TotComp.HorizontalAlignment = Element.ALIGN_RIGHT;
                tTotComp.AddCell(celd6TotComp);

                PdfPCell celd7TotComp = new PdfPCell(new Phrase("Cheques No Cobrados: ", LetraContenido));
                celd7TotComp.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd7TotComp.HorizontalAlignment = Element.ALIGN_RIGHT;
                tTotComp.AddCell(celd7TotComp);

                PdfPCell celd8TotComp = new PdfPCell(new Phrase(txtChequesNoCobrados.Text, LetraContenido));
                celd8TotComp.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd8TotComp.HorizontalAlignment = Element.ALIGN_RIGHT;
                tTotComp.AddCell(celd8TotComp);

                //------------------------------------------------------------------

                PdfPCell celdetCon1 = new PdfPCell(new Phrase("Saldo Final Registro: ", LetraContenido));
                celdetCon1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdetCon1.HorizontalAlignment = Element.ALIGN_RIGHT;
                tTotComp.AddCell(celdetCon1);

                PdfPCell celdetCon2 = new PdfPCell(new Phrase(txtSaldoFinReg.Text, LetraContenido));
                celdetCon2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdetCon2.HorizontalAlignment = Element.ALIGN_RIGHT;
                tTotComp.AddCell(celdetCon2);

                PdfPCell celdetCon3 = new PdfPCell(new Phrase("VALOR CONCILIADO: ", Totales));
                celdetCon3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdetCon3.HorizontalAlignment = Element.ALIGN_RIGHT;
                tTotComp.AddCell(celdetCon3);

                PdfPCell celdetCon4 = new PdfPCell(new Phrase(txtValorConciliado.Text, Totales));
                celdetCon4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdetCon4.HorizontalAlignment = Element.ALIGN_RIGHT;
                tTotComp.AddCell(celdetCon4);

                Doc.Add(tTotComp);
            }
            catch (Exception ex)
            {
                Doc.Close();
                OKMessageBox1.ShowMessage("" + ex, "Exception : TOTALES FACTURA");
                return;
            }
            //*************************FIN TOTALES CONCILIACION**************************************+


            //***************************FIRMAS***********************************
            try
            {
                Font LetraFirmas = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font LetraFechas = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);

                PdfPTable tFirmasComp = new PdfPTable(1);
                tFirmasComp.WidthPercentage = 100;
                tFirmasComp.TotalWidth = page.Width - 120;
                tFirmasComp.HorizontalAlignment = 0;
                float[] widthstFirmasComp = new float[] { .2f, };
                tFirmasComp.SetWidths(widthstFirmasComp);
                tFirmasComp.SpacingBefore = 10f;

                PdfPCell celd1FirComp = new PdfPCell(new Phrase("\n\n" + "______________________________" + "\n\n"
                                                                       + "Elaborado por: " + ((objUsario)Session["usuarios"]).SNomApe, LetraFirmas));
                celd1FirComp.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1FirComp.HorizontalAlignment = Element.ALIGN_LEFT;
                tFirmasComp.AddCell(celd1FirComp);

                PdfPCell celd1FirCompFec = new PdfPCell(new Phrase("Fecha de Impresión: " + System.DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"), LetraFechas));
                celd1FirCompFec.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1FirCompFec.HorizontalAlignment = Element.ALIGN_LEFT;
                tFirmasComp.AddCell(celd1FirCompFec);

                Doc.Add(tFirmasComp);
            }
            catch (Exception ex)
            {
                Doc.Close();
                OKMessageBox1.ShowMessage("" + ex, "Exception : FIRMAS");
                return;
            }
            //***************************FIN FIRMAS***********************************

            System.Xml.XmlTextReader xmlReader = new System.Xml.XmlTextReader(new StringReader(html));

            Doc.Close();
            string path = fic;
            WebClient client = new WebClient();
            Byte[] buffer = client.DownloadData(path);

            if (buffer != null)
            {
                Response.ContentType = "application/pdf";

                Response.AddHeader("Content-Disposition", "attachment;filename=" + path);

                Response.TransmitFile(path);
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : IMPRIMIR");
        }
    }

    private string RetornaColumnName(int columnNumber)
    {
        int dividend = columnNumber;
        string columnName = String.Empty;
        int modulo;
        while (dividend > 0)
        {
            modulo = (dividend - 1) % 26;
            columnName = Convert.ToChar(65 + modulo).ToString() + columnName;
            dividend = (int)((dividend - modulo) / 26);
        }
        return columnName;

    }

    void Excel()
    {
        try
        {
            string ruta = @"C:\Conciliacion_Bancaria";
            DataSet ds = null;
            string sFile = "";
            int aux1 = 1;

            string sMensajeValida;
            try
            {
                string sValidaFecha = (new clsValidacion()).ValidaFecha("2", txtFechaI.Text, txtFechaF.Text, out sMensajeValida);
                {
                    if (sMensajeValida.Length != 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeValida);
                        return;
                    }
                }

                if (txtCodigoCuenta.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que Ingresar la Cuenta de Banco...");
                    return;
                }

                if (lblNombreCuenta.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No se ha recuperado ninguna cuenta...");
                    return;
                }

                ds = (new CapaDeDatosContabilidad.clsReportes((objGeneral)Session["servidor"])).CargarDatosEstadoCuenta(((objUsario)Session["usuarios"]).SCodigoEmp, lblCodigoSucursalConta.Text,
                                                            ((objUsario)Session["usuarios"]).SCodigoUser, txtCodigoCuenta.Text, txtCodigoCuenta.Text, "M",
                                                            txtFechaI.Text, txtFechaF.Text, ((objUsario)Session["usuarios"]).SCodigoPer,
                                                            "S", out sError);
                if (sError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : LISTA DATOS EXCEL");
                    return;
                }
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex + "ERROR : <br>" + sError, "Exception : LISTA DATOS EXCEL");
                return;
            }

            Directory.CreateDirectory(ruta);

            var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Conciliacion Bancaria");

            string ColumnWidth;
            int CW = 0;
            int cab = 0;
            int Columnas1 = ds.Tables[1].Columns.Count;
            for (int k = 0; k < ds.Tables[1].Columns.Count; k++)
            {
                CW = k + 1;
                ColumnWidth = RetornaColumnName(CW);
                var Columnas = worksheet.Column(ColumnWidth).Width = ds.Tables[1].Columns[k].ToString().Length + 5;
                worksheet.Cell(aux1, 1 + k).SetValue(ds.Tables[1].Columns[k]).Style.Font.SetBold(true).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center).Alignment.SetVertical(XLAlignmentVerticalValues.Center).
                Border.SetOutsideBorder(XLBorderStyleValues.Thin).Fill.SetBackgroundColor(XLColor.Yellow).Font.FontName = "Cambria"; //FromHtml("#FFFF99")
                cab++;
            }

            //***********************INSERTA LOS DATOS*************************************
            worksheet.Cell("A" + (aux1 + 1)).Value = ds.Tables[1].AsEnumerable();
            //*****************************************************************************

            workbook.SaveAs(@"" + ruta + "\\Conciliacion_Bancaria_" + ((objUsario)Session["usuarios"]).SCodigoUser + ".xlsx");
            Response.Redirect("~/printxls.aspx?archivo=" + ruta + "\\Conciliacion_Bancaria_" + ((objUsario)Session["usuarios"]).SCodigoUser + ".xlsx", false);
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exeption : EXCEL");
        }
    }

    void CalcularDebitoCredito()
    {
        try
        {
            txtTotChequesMesAntNoCo.Text = "0.00";
            txtTotDepMesAntNoRegis.Text = "0.00";

            decimal sDebitos = 0, sCredito = 0;
            for (int i = 0; i < grdConciliacionIngreso.Rows.Count; i++)
            {
                sDebitos += Convert.ToDecimal(((Label)grdConciliacionIngreso.Rows[i].FindControl("lblDebitoGRDCONINGRE")).Text);
                sCredito += Convert.ToDecimal(((Label)grdConciliacionIngreso.Rows[i].FindControl("lblCreditoGRDCONINGRE")).Text);
            }

            txtTotDepMesAntNoRegis.Text = Convert.ToDecimal(sDebitos).ToString("########0.00");
            txtTotChequesMesAntNoCo.Text = Convert.ToDecimal(sCredito).ToString("########0.00");
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception  : CALCULAR DÉBITOS CRÉDITOS");
        }
    }

    void NuevoIngreso()
    {
        txtFechaIngre.Text = null;
        txtComprobanteIngre.Text = null;
        txtBeneficiarioIngre.Text = null;
        txtConceptoIngre.Text = null;
        txtChequeIngre.Text = null;
        txtDebitoIngre.Text = "0.00";
        txtCreditoIngre.Text = "0.00";
        lblNewIngreso.Text = "NEW";
    }

    protected void chkSelecciona_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            decimal sDebitosReg = 0, sCreditosReg = 0, sDebitosNoReg = 0, sCreditosNoReg = 0;
            for (int i = 0; i < grdConciliacionBancaria.Rows.Count; i++)
            {
                if (((CheckBox)grdConciliacionBancaria.Rows[i].FindControl("chkSelecciona")).Checked == true)
                {
                    sDebitosReg += Convert.ToDecimal(((Label)grdConciliacionBancaria.Rows[i].FindControl("lblDebitoGRDCONBANC")).Text);
                    sCreditosReg += Convert.ToDecimal(((Label)grdConciliacionBancaria.Rows[i].FindControl("lblCreditoGRDCONBANC")).Text);

                    grdConciliacionBancaria.Rows[i].BackColor = System.Drawing.ColorTranslator.FromHtml("#F7FE2E");
                }
                else
                {
                    sDebitosNoReg += Convert.ToDecimal(((Label)grdConciliacionBancaria.Rows[i].FindControl("lblDebitoGRDCONBANC")).Text);
                    sCreditosNoReg += Convert.ToDecimal(((Label)grdConciliacionBancaria.Rows[i].FindControl("lblCreditoGRDCONBANC")).Text);

                    grdConciliacionBancaria.Rows[i].BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
                }
            }

            txtDepRegEC.Text = Convert.ToDecimal(sDebitosReg).ToString("########0.00");
            txtChequesCobrados.Text = Convert.ToDecimal(sCreditosReg).ToString("########0.00");

            txtDepNoRegEC.Text = Convert.ToDecimal(sDebitosNoReg).ToString("########0.00");
            txtChequesNoCobrados.Text = Convert.ToDecimal(sCreditosNoReg).ToString("########0.00");

            btnCalcular_Click(null, null);

        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : CALCULAR");
        }
    }

    protected void chkSeleccionaREG_CheckedChanged(object sender, EventArgs e)
    {
        for (int i = 0; i < grdConciliacionIngreso.Rows.Count; i++)
        {
            if (((CheckBox)grdConciliacionIngreso.Rows[i].FindControl("chkSeleccionaREG")).Checked == true)
            {
                grdConciliacionIngreso.Rows[i].BackColor = System.Drawing.ColorTranslator.FromHtml("#F7FE2E");
            }
            else
            {
                grdConciliacionIngreso.Rows[i].BackColor = System.Drawing.ColorTranslator.FromHtml("#FFFFFF");
            }
        }
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Contabilidad/ConciliacionBancaria.aspx");
    }

    protected void btnGenerar_Click(object sender, EventArgs e)
    {
        ListaDatos();
        ConciliacionNoRegistrada();

        string Error2;
        System.Drawing.Color c = new System.Drawing.Color();
        c = System.Drawing.Color.Yellow;
        CheckBox chk = new CheckBox();
        chk.Checked = true;
        Seleccionar(grdConciliacionBancaria, "chkSelecciona", chk, c, out Error2);
        if (Error2.Length != 0)
        {
            OKMessageBox1.ShowMessage(Error2, "SELECCIONAR OPCIONES ASIGNAR");
        }

        chkSelecciona_CheckedChanged(null, null);
    }

    protected void btnCuentas_Click(object sender, EventArgs e)
    {
        Iframe2.Attributes["src"] = "listadoPlanCuentas.aspx?tipoCuenta=3&codigomoneda=" + "1" + "&textoretorno=hdI";
        ModalPopupExtender1.OnOkScript = "NewExpanseOkay()";
        ModalPopupExtender1.OnCancelScript = "Cancelar()";
        ModalPopupExtender1.Show();
    }

    protected void cmdCTAI_Click(object sender, EventArgs e)
    {
        try
        {
            btnGenerar.Enabled = true;
            if (txtCodigoCuenta.Text.Length == 0)
            {
                lblNombreCuenta.Text = "Cuenta En Blanco";
                return;
            }
            DataSet dt = (new clsPlanCuentas((objGeneral)Session["servidor"])).CargarDatosPlancuentasNormal(((objUsario)Session["usuarios"]).SCodigoUser,((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                            lblCodigoSucursalConta.Text, "1", "3",
                                                                                                            txtCodigoCuenta.Text, "", "C", out sError);
            lblNombreCuenta.Text = dt.Tables[0].Rows[0]["cue_descripcion"].ToString();
        }
        catch
        {
            lblNombreCuenta.Text = "Cuenta No Existe";
            btnGenerar.Enabled = false;
        }
    }

    protected void txtCodigoCuenta_TextChanged(object sender, EventArgs e)
    {
        cmdCTAI_Click(null, null);
    }

    protected void btnCalcular_Click(object sender, EventArgs e)
    {
        try
        {
            txtValorConciliado.Text = "0.00";
            lblDiferecia.Text = "0.00";
            decimal sSuma1 = 0, sSuma2 = 0, sSuma3, sDiferencia=0;
            sSuma1 = Convert.ToDecimal(txtSaldoFinalAntEstCuenta.Text) - Convert.ToDecimal(txtTotChequesMesAntNoCo.Text) + Convert.ToDecimal(txtTotDepMesAntNoRegis.Text);
            sSuma2 = sSuma1 + Convert.ToDecimal(txtDepNoRegEC.Text);
            sSuma3 = sSuma2 - Convert.ToDecimal(txtChequesNoCobrados.Text);

            txtValorConciliado.Text = Convert.ToDecimal(sSuma3).ToString("######,##0.00");
            sDiferencia = Convert.ToDecimal(txtSaldoFinalAntEstCuenta.Text) - Convert.ToDecimal(txtValorConciliado.Text);
            lblDiferecia.Text = Convert.ToDecimal(Convert.ToDecimal(txtSaldoFinalAntEstCuenta.Text) - Convert.ToDecimal(txtValorConciliado.Text)).ToString("######,##0.00");

        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : CALCULAR CONCILIACIÓN");
        }
    }

    protected void btnImprimir_Click(object sender, EventArgs e)
    {
        Imprimir();
    }

    protected void btnGrabar_Click(object sender, EventArgs e)
    {
        Guardar();
    }

    protected void btnBuscarConciliacion_Click(object sender, EventArgs e)
    {
        Iframe2.Attributes.Add("src", "BusquedaConciliacion.aspx");
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayf()";
        ModalPopupExtender1.OnCancelScript = "Cancelari()";
        ModalPopupExtender1.Show();
    }

    protected void txtNumeroConciliacion_TextChanged(object sender, EventArgs e)
    {
        BuscarConciliacion();
    }

    protected void btnExcel_Click(object sender, EventArgs e)
    {
        Excel();
    }

    protected void btnAgregar_Click(object sender, EventArgs e)
    {
        try
        {
            string sMensajeError;

            DtsContabilidad dtDetalle = (DtsContabilidad)ViewState["detalle"];

            if (txtFechaIngre.Text.Length == 0 || txtComprobanteIngre.Text.Length == 0 || txtBeneficiarioIngre.Text.Length == 0 ||
                txtConceptoIngre.Text.Length == 0 || txtChequeIngre.Text.Length == 0 || txtDebitoIngre.Text.Length == 0 ||
                txtCreditoIngre.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Revise la Información antes de Agregar...");
                return;
            }

            string sValidaFecha = (new clsValidacion()).ValidaFecha("1", txtFechaIngre.Text, "", out sMensajeError);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError);
                return;
            }

            if (Convert.ToDateTime(txtFechaIngre.Text) > Convert.ToDateTime(txtFechaI.Text))
            {
                OKMessageBox1.ShowMessage("La Fecha de Ingreso no puede ser mayor a la Fecha Incial...");
                return;
            }

            if (lblNewIngreso.Text == "NEW")
            {
                dtDetalle.dtConciliacionIngreso.Rows.Add(txtFechaIngre.Text,
                                                         txtComprobanteIngre.Text,
                                                         txtBeneficiarioIngre.Text,
                                                         txtConceptoIngre.Text,
                                                         txtChequeIngre.Text,
                                                         txtDebitoIngre.Text,
                                                         txtCreditoIngre.Text,
                                                         "N"
                                                          );
            }
            else
            {
                int rowNum = Convert.ToInt32(lblNewIngreso.Text);

                dtDetalle.dtConciliacionIngreso.Rows[rowNum]["com_fecha"] = txtFechaIngre.Text;
                dtDetalle.dtConciliacionIngreso.Rows[rowNum]["com_numero"] = txtComprobanteIngre.Text;
                dtDetalle.dtConciliacionIngreso.Rows[rowNum]["com_beneficiario"] = txtBeneficiarioIngre.Text;
                dtDetalle.dtConciliacionIngreso.Rows[rowNum]["com_concepto"] = txtConceptoIngre.Text;
                dtDetalle.dtConciliacionIngreso.Rows[rowNum]["com_cheque"] = txtChequeIngre.Text;
                dtDetalle.dtConciliacionIngreso.Rows[rowNum]["debito"] = txtDebitoIngre.Text;
                dtDetalle.dtConciliacionIngreso.Rows[rowNum]["credito"] = txtCreditoIngre.Text;
                dtDetalle.dtConciliacionIngreso.Rows[rowNum]["registrado"] = "N";
            }

            ViewState["detalle"] = dtDetalle;
            grdConciliacionIngreso.DataSource = dtDetalle;
            grdConciliacionIngreso.DataBind();

            CalcularDebitoCredito();

            btnCalcular_Click(null, null);

            NuevoIngreso();
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : AGREGAR DATOS");
        }
    }

    protected void grdConciliacionIngreso_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdConciliacionIngreso.Rows.Count; i++)
                    grdConciliacionIngreso.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                lblNewIngreso.Text = rowNum.ToString();

                txtFechaIngre.Text = ((Label)grdConciliacionIngreso.Rows[rowNum].FindControl("lblFechaGRDCONINGRE")).Text;
                txtComprobanteIngre.Text = ((Label)grdConciliacionIngreso.Rows[rowNum].FindControl("lblNumeroComprobanteGRDCONINGRE")).Text;
                txtBeneficiarioIngre.Text = ((Label)grdConciliacionIngreso.Rows[rowNum].FindControl("lblBeneficiarioGRDCONINGRE")).Text;
                txtConceptoIngre.Text = ((Label)grdConciliacionIngreso.Rows[rowNum].FindControl("lblConceptoGRDCONINGRE")).Text;
                txtChequeIngre.Text = ((Label)grdConciliacionIngreso.Rows[rowNum].FindControl("lblChequesGRDCONINGRE")).Text;
                if (Convert.ToDecimal(((Label)grdConciliacionIngreso.Rows[rowNum].FindControl("lblDebitoGRDCONINGRE")).Text) != 0)
                {
                    rblDC.SelectedValue = "D";
                    rblDC_SelectedIndexChanged(null, null);
                }
                else
                {
                    rblDC.SelectedValue = "C";
                    rblDC_SelectedIndexChanged(null, null);
                }

                txtDebitoIngre.Text = ((Label)grdConciliacionIngreso.Rows[rowNum].FindControl("lblDebitoGRDCONINGRE")).Text;
                txtCreditoIngre.Text = ((Label)grdConciliacionIngreso.Rows[rowNum].FindControl("lblCreditoGRDCONINGRE")).Text;

                grdConciliacionIngreso.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception: SELECCIONAR");
            }
        }

        if (e.CommandName == "eliminar")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                DtsContabilidad dtDetalle = (DtsContabilidad)ViewState["detalle"];

                dtDetalle.dtConciliacionIngreso.Rows.RemoveAt(rowNum);
                ViewState["detalle"] = dtDetalle;
                
                grdConciliacionIngreso.DataSource = dtDetalle;
                grdConciliacionIngreso.DataBind();

                CalcularDebitoCredito();

                btnCalcular_Click(null, null);

                NuevoIngreso();
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : ELIMINAR REGISTRO");
            }
        }
    }

    protected void rblDC_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCreditoIngre.Text = "0.00";
        txtCreditoIngre.Enabled = false;
        txtDebitoIngre.Text = "0.00";
        txtDebitoIngre.Enabled = false;

        if (rblDC.SelectedValue == "D")
        {
            txtDebitoIngre.Text = "0.00";
            txtDebitoIngre.Enabled = true;
        }

        if (rblDC.SelectedValue == "C")
        {
            txtCreditoIngre.Text = "0.00";
            txtCreditoIngre.Enabled = true;
        }
    }

    protected void btnImpConciliacion_Click(object sender, EventArgs e)
    {
        ImprimirConciliacion();
    }
}