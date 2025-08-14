using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatos;
using System.Data;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System.IO;
using System.Net;
using CapaDeDatosMantenimiento;
using CapaDeValidacion;
using System.Diagnostics;
using ClosedXML.Excel;
using Ionic.Zip;
using Document = iTextSharp.text.Document;
using Font = iTextSharp.text.Font;
using System.Web.Script.Serialization;

public partial class Default3 : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "B35_F_CAJ_ESTADO_ECO";

    r2d2 r = new r2d2();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");


        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            try
            {
                objUsario objUse = (objUsario)Session["usuarios"];
                objGeneral objGen = (objGeneral)Session["servidor"];
                DataSet dti = (new clsInformacion(objGen)).CargarMonedaTipo(objUse.SCodigoEmp, out sError);
                if (sError.Length == 0)
                {
                    cmbMoneda.DataSource = dti.Tables[0];
                    cmbMoneda.DataTextField = "descripcion_moneda";
                    cmbMoneda.DataValueField = "CODIGO_MONEDA";
                    cmbMoneda.DataBind();
                    cmbMoneda_TextChanged(null, null);

                    cmbMoneda.DataBind();
                    txtMoneda0.DataBind();
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError);
                    return;
                }
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex);
            }

            divCuentaAhoSocio.Visible = false;
            divCredConceSocio.Visible = false;
            divInversiones.Visible = false;
            divGarantiasSocio.Visible = false;
            divAhorroSmart.Visible = false;

            TabContainer1.ActiveTabIndex = 0;
            TabContainer1.Tabs[1].Visible = false;
            TabContainer1.Tabs[2].Visible = false;
        }

        lblCU.Text = Request.QueryString["valor1"];
        if (Page.Request.QueryString["valor1"] != null && !Page.IsPostBack)
        {
            try
            {
                txtCodigoSocio.Text = Request.QueryString["valor2"];
                CargarDatos();
            }
            catch (Exception)
            {
            }
        }
    }

    #region PAGE LOAD
    protected void cmbMoneda_TextChanged(object sender, EventArgs e)
    {
        try
        {
            txtMoneda0.Text = cmbMoneda.SelectedValue.ToString();
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex);
        }
    }
    #endregion

    #region ESTADO ECONOMICO DEL SOCIO
    private void _nuevo()
    {
        grdCtaAhorros.DataSource = null;
        grdCtaAhorros.DataBind();

        lblEdadSocio.Text = "";

        grdCreditoSocio.DataSource = null;
        grdCreditoSocio.DataBind();

        grdInversionesSocio.DataSource = null;
        grdInversionesSocio.DataBind();

        grdGarantiasSocio.DataSource = null;
        grdGarantiasSocio.DataBind();

        grdAhorroSmart.DataSource = null;
        grdAhorroSmart.DataBind();

        grdCuentasConyuge.DataSource = null;
        grdCuentasConyuge.DataBind();

        grdCreditosConyuge.DataSource = null;
        grdCreditosConyuge.DataBind();

        grdInversionesConyuge.DataSource = null;
        grdInversionesConyuge.DataBind();

        grdGarantiasConyuge.DataSource = null;
        grdGarantiasConyuge.DataBind();

        grdAhorroSmartConyuge.DataSource = null;
        grdAhorroSmartConyuge.DataBind();

        txtFechaFallecimiento.Text = null;

        TabContainer1.ActiveTabIndex = 0;
    }


    private void CargarDatos()
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        string mensajeError, etiqueta;
        try
        {
            _nuevo();

            r2d2 rd = new r2d2();
            List<string> L = rd.sith(txtCodigoSocio.Text);
            txtCodigoSocio.Text = L[0].ToString();

            (new clsValidacion()).guardaInfoSistema((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], "0", "0", txtCodigoSocio.Text, CODIGO_OPCION, "0", "BUSQUEDA", out mensajeError, out etiqueta);
            if (mensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", etiqueta, mensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, etiqueta);
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            string sCodSucPer, sNomSucPer, sCodAgenPer, sNomAgenPer, sNumID, sCamSucur, sMenCamSucur, NombreSocio, sMensajeria;
            DataSet dt2 = (new clsInformacion(objGen)).devuelveEstadoEconomicoSocio(objUse.SCodigoEmp, txtCodigoSocio.Text, out sCodSucPer, out sNomSucPer, out sCodAgenPer, out sNomAgenPer, out sNumID, out sCamSucur, out sMenCamSucur, out NombreSocio, out sMensajeria, out sError);

            if (sError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sError);
                return;
            }

            if (sMensajeria.Trim().Length > 0 && sMensajeria.Trim() != "null")
                OKMessageBox1.ShowMessage(sMensajeria);

            try
            {
                gbPrueba.DataSource = dt2.Tables[0];
                gbPrueba.DataBind();

                txtCodSucursal.Text = sCodSucPer;
                txtNomSucursal.Text = sNomSucPer;
                txtCodAgencia.Text = sCodAgenPer;
                txtNomAgencia.Text = sNomAgenPer;
                txtCedula.Text = sNumID;
                txtNombreCuenta.Text = NombreSocio;

                if (dt2.Tables[0].Rows.Count != 0)
                {
                    divCuentaAhoSocio.Visible = true;
                }
                else { divCuentaAhoSocio.Visible = false; }
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex);
            }
            try
            {
                gvCreConSocio.DataSource = dt2.Tables[1];
                gvCreConSocio.DataBind();
                if (dt2.Tables[1].Rows.Count != 0)
                {
                    divCredConceSocio.Visible = true;
                }
                else { divCredConceSocio.Visible = false; }
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex);
            }
            try
            {
                grdInversiones.DataSource = dt2.Tables[2];
                grdInversiones.DataBind();
                if (dt2.Tables[2].Rows.Count != 0)
                {
                    divInversiones.Visible = true;
                }
                else { divInversiones.Visible = false; }
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex);
            }

            try
            {
                grdGarantias.DataSource = dt2.Tables[3];
                grdGarantias.DataBind();
                if (dt2.Tables[3].Rows.Count != 0)
                {
                    divGarantiasSocio.Visible = true;
                }
                else { divGarantiasSocio.Visible = false; }
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex);
            }

            try
            {
                grdAhorroMovil.DataSource = dt2.Tables[4];
                grdAhorroMovil.DataBind();
                if (dt2.Tables[4].Rows.Count != 0)
                {
                    divAhorroSmart.Visible = true;
                }
                else { divAhorroSmart.Visible = false; }
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex);
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex);
        }
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        CargarDatos();
    }

    //protected void gbPrueba_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        lblCU.Text = "" + 1;

    //        lblCuentaSo.Text =  gbPrueba.SelectedRow.Cells[2].Text;
    //        lblProductoCod.Text = gbPrueba.SelectedRow.Cells[6].Text;

    //        ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "ESTADO DE CUENTA", "NuevaPestanaEstadoCuenta('" + lblProductoCod.Text + "','" + lblCuentaSo.Text + "','" + lblCU.Text + "','" + txtCodigoSocio.Text + "');", true);
    //    }
    //    catch (Exception ex)
    //    {
    //        OKMessageBox1.ShowMessage("" + ex);
    //    }

    //}

    protected void grdInversiones_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            lblCU.Text = "" + 1;
            lblCodcer.Text = grdInversiones.SelectedRow.Cells[0].Text;

            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "INVERSIONES DEL SOCIO", "NuevaPestanaInversiones('" + lblCU.Text + "','" + txtCodigoSocio.Text + "','" + lblCodcer.Text + "');", true);
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex);
        }

    }

    protected void gvCreConSocio_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "PC")
        {
            lblCU.Text = "" + 1;
            int rowNum = int.Parse(e.CommandArgument.ToString());
            string NC = ((Label)gvCreConSocio.Rows[rowNum].FindControl("lblNumeroCreditoGRDCRED")).Text;
            lblNumCre.Text = NC;

            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "PAGOS DE CREDITO", "NuevaPestanaPagosCredito('" + txtCodigoSocio.Text + "','" + lblCU.Text + "','" + lblNumCre.Text + "');", true);

        }
        if (e.CommandName == "SC")
        {
            lblCU.Text = "" + 1;
            int rowNum = int.Parse(e.CommandArgument.ToString());
            string NC = ((Label)gvCreConSocio.Rows[rowNum].FindControl("lblNumeroCreditoGRDCRED")).Text;
            string CP = ((Label)gvCreConSocio.Rows[rowNum].FindControl("lblCodigoProductoGRDCRED")).Text;

            lblNumCre.Text = NC;
            lblCP.Text = CP;

            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "SOLICITUD DE CREDITO", "NuevaPestanaSoliCredito('" + lblCU.Text + "','" + txtCodigoSocio.Text + "','" + lblCP.Text + "','" + lblNumCre.Text + "');", true);
        }
    }
    #endregion

    #region INFORMACION GENERAL DEL SOCIO
    private void DatosSiniestroSocio()
    {
        string sCodSucPer, sNomSucPer, sCodAgenPer, sNomAgenPer, sNumID, sCamSucur, sMenCamSucur, NombreSocio, sCodigoSocioConyuge, sMensajeria, sMensajeError, sEtiqueta;
        try
        {
            DataSet ds = (new clsMantenimiento((objGeneral)Session["servidor"])).devuelveEstadoEconomicoSiniestro(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                  txtCodigoSocio.Text, txtFechaFallecimiento.Text, out sCodSucPer, out sNomSucPer,
                                                                                  out sCodAgenPer, out sNomAgenPer, out sNumID, out sCamSucur, out sMenCamSucur,
                                                                                  out NombreSocio, out sCodigoSocioConyuge, out sMensajeria, out sError);
            if (sError.Length == 0)
            {
                grdCtaAhorros.DataSource = ds.Tables[0];
                grdCtaAhorros.DataBind();

                lblEdadSocio.Text = ds.Tables[0].Rows[0]["EDAD"].ToString();

                grdCreditoSocio.DataSource = ds.Tables[1];
                grdCreditoSocio.DataBind();

                grdInversionesSocio.DataSource = ds.Tables[2];
                grdInversionesSocio.DataBind();

                grdGarantiasSocio.DataSource = ds.Tables[3];
                grdGarantiasSocio.DataBind();

                grdAhorroSmart.DataSource = ds.Tables[4];
                grdAhorroSmart.DataBind();

                sCodigoSocioConyuge = sCodigoSocioConyuge.Length == 0 ? "0" : sCodigoSocioConyuge;
                lblCodigoSocioConyuge.Text = sCodigoSocioConyuge;

                grdCuentasConyuge.DataSource = null;
                grdCuentasConyuge.DataBind();

                grdCreditosConyuge.DataSource = null;
                grdCreditosConyuge.DataBind();

                grdInversionesConyuge.DataSource = null;
                grdInversionesConyuge.DataBind();

                grdGarantiasConyuge.DataSource = null;
                grdGarantiasConyuge.DataBind();

                grdAhorroSmartConyuge.DataSource = null;
                grdAhorroSmartConyuge.DataBind();

                if (int.Parse(sCodigoSocioConyuge) != 0)
                {
                    //TabContainer1.Tabs[2].Visible = true;
                    DatosSiniestroConyuge(sCodigoSocioConyuge, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length != 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                    }
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : DATOS SOCIO");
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

            OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de procesar la información" + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea, "Exception : DATOS SOCIO");
        }
    }

    protected void grdCtaAhorros_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "movimientos")
        {
            try
            {
                for (int i = 0; i < grdCtaAhorros.Rows.Count; i++)
                    grdCtaAhorros.Rows[i].BackColor = System.Drawing.Color.White;

                int sNUMROW = int.Parse(e.CommandArgument.ToString());

                grdCtaAhorros.Rows[sNUMROW].BackColor = System.Drawing.Color.Yellow;

                string sCodigoProducto = ((Label)grdCtaAhorros.Rows[sNUMROW].FindControl("lblCodigoProductoGRDCTASOCIO")).Text;
                string sNumeroCuenta = ((Label)grdCtaAhorros.Rows[sNUMROW].FindControl("lblCuentaGRDCTASOCIO")).Text;
                

                IframeESTECO.Attributes["src"] = "~/FormasPopup/PopupEstadoCuenta.aspx?sCodigoProducto=" + sCodigoProducto + "&sNumeroCuentas=" + sNumeroCuenta + "&sFechaFallece="+ txtFechaFallecimiento.Text; ;
                ModalPopupExtenderESTECO.Show();
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : MOVIMIENTOS");
            }
        }
    }

    protected void gvCreConSocio_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes.Add("onclick", "myButton_onclick(" + e.Row.RowIndex + ")");
        }
    }

    protected void grdCreditoSocio_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "PC")
        {
            lblCU.Text = "" + 1;
            int rowNum = int.Parse(e.CommandArgument.ToString());
            string NC = ((Label)grdCreditoSocio.Rows[rowNum].FindControl("lblNumeroCreditoGRDSC")).Text;
            lblNumCre.Text = NC;

            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "PAGOS DE CREDITO", "NuevaPestanaPagosCredito('" + txtCodigoSocio.Text + "','" + lblCU.Text + "','" + lblNumCre.Text + "');", true);

        }

        if (e.CommandName == "documentologia")
        {
            lblCU.Text = "" + 1;
            int rowNum = int.Parse(e.CommandArgument.ToString());
            string NC = ((Label)grdCreditoSocio.Rows[rowNum].FindControl("lblNumeroCreditoGRDSC")).Text;
            string CP = ((Label)grdCreditoSocio.Rows[rowNum].FindControl("lblCodigoProductoGRDSC")).Text;

            string sCodigoOpcion = "D1_F_CRE_SOL";
            string sSubCodigo = "SOLICITUD_CREDITO";
            string sActiva = "I", sElimina = "N";

            lblNumCre.Text = NC;
            lblCP.Text = CP;

            IframeDOCUFIN.Attributes["src"] = "~/Documentologia/Documentacion.aspx?CODIGO=" + sCodigoOpcion + "&SUBCODIGO=" + sSubCodigo + "&CODIGO_SOCIO=" + txtCodigoSocio.Text + "&NUMERO_OPERACION=" + NC + "&ACTIVA=" + sActiva + "&CODIGO_ALTERNO=" + "0" + "&ELIMINA=" + sElimina;
            ModalPopupExtender_DOCUFIN.Show();
        }

        if (e.CommandName == "impPDF")
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "IMP TABLA DE AMORTIZACION", "ImprimePDF();", true);
        }
    }

    protected void grdCreditoSocio_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes.Add("onclick", "myButton_onclick(" + e.Row.RowIndex + ")");
        }
    }

    protected void btnImpPDFTab_Click(object sender, EventArgs e)
    {
        try
        {
            string pCuotaPend, pCuotaPendTotal, pFecCuotaPend, pCapitalPend, pTotalPendiente;

            int rowNum = int.Parse(txtNumeroRegistro.Text);
            string NC = ((Label)grdCreditoSocio.Rows[rowNum].FindControl("lblNumeroCreditoGRDSC")).Text;

            DataSet ds = (new clsInformacion((objGeneral)Session["servidor"])).devuelvePagosCuotasCreditos(((objUsario)Session["usuarios"]).SCodigoEmp, "1", txtCodigoSocio.Text, NC,
            out pCuotaPend, out pCuotaPendTotal, out pFecCuotaPend, out pCapitalPend, out pTotalPendiente, out sError);
            if (sError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : DATOS TABLA DE AMORTIZACIÓN");
                return;

            }
            clsTexto t = new clsTexto();
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\TabCal_" + sIP + ".pdf";

            //********INICIO PDF*******
            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            Document Doc = new Document(iTextSharp.text.PageSize.LETTER);
            Doc.AddAuthor("Juancar Barrera");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            //Doc.SetMargins(10.0f, 10.0f, 10.0f, 10f);
            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            Doc.Open();

            Font letraTabla = FontFactory.GetFont(FontFactory.HELVETICA, 8, Font.BOLDITALIC);
            Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);
            Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
            Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD);
            Font letraestado = FontFactory.GetFont(FontFactory.TIMES, 7, Font.NORMAL);

            PdfPTable tcab = new PdfPTable(3);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
            tcab.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
            tcab.TotalWidth = page.Width - 120;                 //Le damos el tamaño de la tabla
            tcab.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
            tcab.HorizontalAlignment = 0;
            float[] widthstcab = new float[] { .2f, .3f, .1f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
            tcab.SetWidths(widthstcab);                            //Agregamos los anchos a nuestra tabla
            tcab.SpacingBefore = 10f;
            //tfinf.SpacingAfter = 30f;

            PdfPTable tCabCal = new PdfPTable(11);
            tCabCal.WidthPercentage = 100;
            tCabCal.TotalWidth = page.Width - 90;
            tCabCal.LockedWidth = true;
            tCabCal.HorizontalAlignment = 0;
            float[] widths = new float[] { .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f };
            tCabCal.SetWidths(widths);

            PdfPTable tDetCal = new PdfPTable(11);
            tDetCal.WidthPercentage = 100;
            tDetCal.TotalWidth = page.Width - 90;
            tDetCal.LockedWidth = true;
            tDetCal.HorizontalAlignment = 0;
            float[] widthstDetCal = new float[] { .1f, .1f, .1f, .08f, .1f, .1f, .1f, .1f, .1f, .1f, .1f };
            tDetCal.SetWidths(widthstDetCal);
            tDetCal.SpacingBefore = 1f;

            PdfPTable ttotales = new PdfPTable(11);
            ttotales.WidthPercentage = 100;
            ttotales.TotalWidth = page.Width - 90;
            ttotales.LockedWidth = true;
            ttotales.HorizontalAlignment = 0;
            float[] widthsttotales = new float[] { .1f, .1f, .1f, .09f, .1f, .1f, .1f, .1f, .1f, .1f, .1f };
            ttotales.SetWidths(widthsttotales);
            tDetCal.SpacingAfter = 3f;

            PdfPTable tpie = new PdfPTable(3);
            tpie.WidthPercentage = 100;
            tpie.TotalWidth = page.Width - 120;
            tpie.LockedWidth = true;
            tpie.HorizontalAlignment = 0;
            float[] widthstpie = new float[] { .2f, .3f, .1f };
            tpie.SetWidths(widthstpie);
            tpie.SpacingBefore = 10f;
            //tfinf.SpacingAfter = 30f;


            PdfPCell celd = new PdfPCell(new Phrase(((objUsario)Session["usuarios"]).SNomEmp, letravalorPat));
            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd.HorizontalAlignment = Element.ALIGN_CENTER;
            celd.Colspan = 3;

            PdfPCell celd1 = new PdfPCell(new Phrase("TABLA DE AMORTIZACIÓN CALCULADA \n", letravalorPat));
            celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1.HorizontalAlignment = Element.ALIGN_CENTER;
            celd1.Colspan = 3;

            PdfPCell celd2 = new PdfPCell(new Phrase("Socio :                              "
            + txtNombreCuenta.Text + "                   Codigo Socio: " + txtCodigoSocio.Text, letravalor));
            celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2.HorizontalAlignment = Element.ALIGN_LEFT;
            celd2.Colspan = 3;

            PdfPCell celd3 = new PdfPCell(new Phrase("Número de Credito:          "
            + Label2.Text
            + "                   Tasa de Interes: " + ((Label)grdCreditoSocio.Rows[rowNum].FindControl("lblTasaInteresGRDSC")).Text + "%", letravalor));
            celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd3.HorizontalAlignment = Element.ALIGN_LEFT;
            celd3.Colspan = 3;

            PdfPCell celd4 = new PdfPCell(new Phrase("Fecha de Otorgamiento:   "
            + ((Label)grdCreditoSocio.Rows[rowNum].FindControl("lblFechaCreditoGRDSC")).Text, letravalor));
            celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd4.HorizontalAlignment = Element.ALIGN_LEFT;
            celd4.Colspan = 3;

            PdfPCell celd5 = new PdfPCell(new Phrase("Fecha de Impresión:         "
            + System.DateTime.Now.ToShortDateString() + "\n\n", letravalor));
            celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd5.HorizontalAlignment = Element.ALIGN_LEFT;
            celd5.Colspan = 3;

            tcab.AddCell(celd);
            tcab.AddCell(celd1);
            tcab.AddCell(celd2);
            //tcab.AddCell(celd3);
            //tcab.AddCell(celd4);
            tcab.AddCell(celd5);
            Doc.Add(tcab);
            //************************FIN CABECERA***********************

            //********************INICIO DETALLE*****************************

            PdfPCell celd6 = new PdfPCell(new Phrase("Orden", letravalor));
            celd6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd6.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd7 = new PdfPCell(new Phrase("F.Pago", letravalor));
            celd7.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd7.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd8 = new PdfPCell(new Phrase("Saldo", letravalor));
            celd8.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd8.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd9 = new PdfPCell(new Phrase("Capital", letravalor));
            celd9.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd9.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd10 = new PdfPCell(new Phrase("Días", letravalor));
            celd10.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd10.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd11 = new PdfPCell(new Phrase("Interés", letravalor));
            celd11.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd11.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd12 = new PdfPCell(new Phrase("Mora", letravalor));
            celd12.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd12.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd13 = new PdfPCell(new Phrase("Rubros", letravalor));
            celd13.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd13.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celdGC = new PdfPCell(new Phrase("Gest.Cobro", letravalor));
            celdGC.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celdGC.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd14 = new PdfPCell(new Phrase("Total", letravalor));
            celd14.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd14.HorizontalAlignment = Element.ALIGN_CENTER;
            PdfPCell celd15 = new PdfPCell(new Phrase("Estado", letravalor));
            celd15.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd15.HorizontalAlignment = Element.ALIGN_CENTER;

            tCabCal.AddCell(celd6);
            tCabCal.AddCell(celd7);
            tCabCal.AddCell(celd8);
            tCabCal.AddCell(celd9);
            tCabCal.AddCell(celd10);
            tCabCal.AddCell(celd11);
            tCabCal.AddCell(celd12);
            tCabCal.AddCell(celd13);
            tCabCal.AddCell(celdGC);
            tCabCal.AddCell(celd14);
            tCabCal.AddCell(celd15);
            Doc.Add(tCabCal);

            decimal sCapital = 0, sInteres = 0, sMoraCal = 0, sRubrosCal = 0, sGestionCob = 0, sTotal = 0;
            string Estado = "";
            for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
            {
                if (ds.Tables[1].Rows[i]["ESTADOCAL"].ToString() == "C")//--ESTADOCAL
                {
                    Estado = "CANCELADO";
                }
                if (ds.Tables[1].Rows[i]["ESTADOCAL"].ToString() == "R")//--Estado
                {
                    Estado = "RECALCULADO";
                }
                if (ds.Tables[1].Rows[i]["ESTADOCAL"].ToString() == "P")//--Estado
                {
                    Estado = "PENDIENTE";
                }

                PdfPCell celd16 = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["ORDENCAL"].ToString(), letravalor));//--ORDENCAL
                celd16.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd16.HorizontalAlignment = Element.ALIGN_CENTER;

                PdfPCell celd17 = new PdfPCell(new Phrase(Convert.ToDateTime(ds.Tables[1].Rows[i]["FECFINCAL"].ToString()).ToShortDateString(), letravalor));//--FECFINCAL
                celd17.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd17.HorizontalAlignment = Element.ALIGN_LEFT;

                PdfPCell celd18 = new PdfPCell(new Phrase(Convert.ToDecimal(ds.Tables[1].Rows[i]["SALDOCAL"].ToString()).ToString("###,##0.00").PadLeft(6, ' '), letravalor));//--SALDOCAL
                celd18.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd18.HorizontalAlignment = Element.ALIGN_RIGHT;

                //--SUMA
                sCapital = sCapital + Convert.ToDecimal(ds.Tables[1].Rows[i]["CAPITALCAL"].ToString());
                PdfPCell celd19 = new PdfPCell(new Phrase(Convert.ToDecimal(ds.Tables[1].Rows[i]["CAPITALCAL"].ToString()).ToString("###,##0.00").PadLeft(9, ' '), letravalor));//--CAPITALCAL
                celd19.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd19.HorizontalAlignment = Element.ALIGN_RIGHT;

                PdfPCell celd20 = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["DIASINTCAL"].ToString().PadLeft(8, ' '), letravalor));//--DIASINTCAL
                celd20.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd20.HorizontalAlignment = Element.ALIGN_CENTER;

                //--SUMA
                sInteres = sInteres + Convert.ToDecimal(ds.Tables[1].Rows[i]["INTERESCAL"].ToString());
                PdfPCell celd21 = new PdfPCell(new Phrase(Convert.ToDecimal(ds.Tables[1].Rows[i]["INTERESCAL"].ToString()).ToString("###,##0.00"), letravalor));//--INTERESCAL
                celd21.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd21.HorizontalAlignment = Element.ALIGN_RIGHT;

                //--SUMA
                sMoraCal = sMoraCal + Convert.ToDecimal(ds.Tables[1].Rows[i]["MORACAL"].ToString());
                PdfPCell celd22 = new PdfPCell(new Phrase(Convert.ToDecimal(ds.Tables[1].Rows[i]["MORACAL"].ToString()).ToString("###,##0.00"), letravalor));//--MORACAL
                celd22.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd22.HorizontalAlignment = Element.ALIGN_RIGHT;

                //--SUMA
                sRubrosCal = sRubrosCal + Convert.ToDecimal(ds.Tables[1].Rows[i]["RUBROSCAL"].ToString());
                PdfPCell celd23 = new PdfPCell(new Phrase(Convert.ToDecimal(ds.Tables[1].Rows[i]["RUBROSCAL"].ToString()).ToString("###,##0.00"), letravalor));//--RUBROSCAL
                celd23.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd23.HorizontalAlignment = Element.ALIGN_RIGHT;

                //--SUMA
                sGestionCob = sGestionCob + Convert.ToDecimal(ds.Tables[1].Rows[i]["GESTION_COBRO"].ToString());
                PdfPCell celdGCD = new PdfPCell(new Phrase(Convert.ToDecimal(ds.Tables[1].Rows[i]["GESTION_COBRO"].ToString()).ToString("###,##0.00"), letravalor));//--GESTION_COBRO
                celdGCD.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celdGCD.HorizontalAlignment = Element.ALIGN_RIGHT;

                //--SUMA
                sTotal = sTotal + Convert.ToDecimal(ds.Tables[1].Rows[i]["TOTAL"].ToString());
                PdfPCell celd24 = new PdfPCell(new Phrase(Convert.ToDecimal(ds.Tables[1].Rows[i]["TOTAL"].ToString()).ToString("###,##0.00"), letravalor));//--TOTAL
                celd24.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd24.HorizontalAlignment = Element.ALIGN_RIGHT;

                PdfPCell celd25 = new PdfPCell(new Phrase(Estado, letraestado));
                celd25.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd25.HorizontalAlignment = Element.ALIGN_RIGHT;

                tDetCal.AddCell(celd16);
                tDetCal.AddCell(celd17);
                tDetCal.AddCell(celd18);
                tDetCal.AddCell(celd19);
                tDetCal.AddCell(celd20);
                tDetCal.AddCell(celd21);
                tDetCal.AddCell(celd22);
                tDetCal.AddCell(celd23);
                tDetCal.AddCell(celdGCD);
                tDetCal.AddCell(celd24);
                tDetCal.AddCell(celd25);

                try
                {
                }
                catch (Exception ex)
                {

                }
            }
            Doc.Add(tDetCal);

            //********************FIN DETALLE*****************************

            //**********************INICIO PIE DE PAGINA********************
            PdfPCell celd26 = new PdfPCell(new Phrase(" ", letravalorTot));
            celd26.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd26.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd27 = new PdfPCell(new Phrase(" ", letravalorTot));
            celd27.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd27.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd28 = new PdfPCell(new Phrase("TOTALES:", letraestado));
            celd28.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd28.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd29 = new PdfPCell(new Phrase(Convert.ToDecimal(pCapitalPend).ToString("###,##0.00"), letravalorTot));
            celd29.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd29.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd30 = new PdfPCell(new Phrase(" ", letravalorTot));
            celd30.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd30.HorizontalAlignment = Element.ALIGN_RIGHT;



            PdfPCell celd31 = new PdfPCell(new Phrase(Convert.ToDecimal(sInteres).ToString("###,##0.00"), letravalorTot));
            celd31.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd31.HorizontalAlignment = Element.ALIGN_RIGHT;


            PdfPCell celd32 = new PdfPCell(new Phrase(Convert.ToDecimal(sMoraCal).ToString("###,##0.00"), letravalorTot));
            celd32.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd32.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd33 = new PdfPCell(new Phrase(Convert.ToDecimal(sRubrosCal).ToString("###,##0.00"), letravalorTot));
            celd33.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd33.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celdGCT = new PdfPCell(new Phrase(Convert.ToDecimal(sGestionCob).ToString("###,##0.00"), letravalorTot));
            celdGCT.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celdGCT.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd34 = new PdfPCell(new Phrase(Convert.ToDecimal(sTotal).ToString("###,##0.00"), letravalorTot));
            celd34.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd34.HorizontalAlignment = Element.ALIGN_RIGHT;

            PdfPCell celd35 = new PdfPCell(new Phrase(" ", letravalorTot));
            celd35.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
            celd35.HorizontalAlignment = Element.ALIGN_RIGHT;

            ttotales.AddCell(celd26);
            ttotales.AddCell(celd27);
            ttotales.AddCell(celd28);
            ttotales.AddCell(celd29);
            ttotales.AddCell(celd30);
            ttotales.AddCell(celd31);
            ttotales.AddCell(celd32);
            ttotales.AddCell(celd33);
            ttotales.AddCell(celdGCT);
            ttotales.AddCell(celd34);
            ttotales.AddCell(celd35);
            Doc.Add(ttotales);


            PdfPCell celd36 = new PdfPCell(new Phrase("\n\n\n\n" + "______________________________\n\n"
                + "Por la Cooperativa\n"
                + ((objUsario)Session["usuarios"]).SNomApe, letraTabla));
            celd36.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd36.HorizontalAlignment = Element.ALIGN_LEFT;
            celd36.Colspan = 3;

            PdfPCell celd37 = new PdfPCell(new Phrase("\n\n\n\n"
                + "\n Nota: Los Valores Calculados en esta Tabla son Generados hasta la Fecha de Impresión de este Documento", letraTabla));
            celd37.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd37.HorizontalAlignment = Element.ALIGN_LEFT;
            celd37.Colspan = 3;

            PdfPCell celd38 = new PdfPCell(new Phrase(((objUsario)Session["usuarios"]).SNomApe, letraTabla));
            celd38.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd38.HorizontalAlignment = Element.ALIGN_LEFT;
            celd38.Colspan = 3;

            tpie.AddCell(celd36);
            tpie.AddCell(celd37);
            // tpie.AddCell(celd38);
            Doc.Add(tpie);

            //**********************FIN PIE DE PAGINA********************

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
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de imprimir la tabla de amortización" + "<br>" +
                                      "Mensaje de Error: " + ex.Message + "<br>" +
                                      "Número Línea: " + linea, "Exception : IMPRIMIR TABLA DE AMORTOZACIÓN");
        }
    }
    #endregion

    #region INFORMACION GENERAL CONYUGE
    private void DatosSiniestroConyuge(string sCodigoConyuge, out string sMensajeError, out string sEtiqueta)
    {
        string sCodSucPer, sNomSucPer, sCodAgenPer, sNomAgenPer, sNumID, sCamSucur, sMenCamSucur, NombreSocio, sCodigoSocioConyuge, sMensajeria;
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsMantenimiento((objGeneral)Session["servidor"])).devuelveEstadoEconomicoSiniestro(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                  sCodigoConyuge, txtFechaFallecimiento.Text, out sCodSucPer, out sNomSucPer,
                                                                                  out sCodAgenPer, out sNomAgenPer, out sNumID, out sCamSucur, out sMenCamSucur,
                                                                                  out NombreSocio, out sCodigoSocioConyuge, out sMensajeria, out sError);
            if (sError.Length == 0)
            {
                grdCuentasConyuge.DataSource = ds.Tables[0];
                grdCuentasConyuge.DataBind();

                grdCreditosConyuge.DataSource = ds.Tables[1];
                grdCreditosConyuge.DataBind();

                grdInversionesConyuge.DataSource = ds.Tables[2];
                grdInversionesConyuge.DataBind();

                grdGarantiasConyuge.DataSource = ds.Tables[3];
                grdGarantiasConyuge.DataBind();

                grdAhorroSmartConyuge.DataSource = ds.Tables[4];
                grdAhorroSmartConyuge.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : DATOS CONYUGE";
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

            sEtiqueta = "Exception : DATOS CONYUGE";
            sMensajeError = "Ha ocurrido un error al momento de procesar la información" + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    protected void btnProcesar_Click(object sender, EventArgs e)
    {
        string sMensajeError;

        if (txtCodigoSocio.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que ingresar el código del socio.");
            return;
        }

    (new clsValidacion()).ValidaFecha("1", txtFechaFallecimiento.Text, "", out sMensajeError);
        if (sMensajeError.Length != 0)
        {
            OKMessageBox1.ShowMessage(sMensajeError, "VALIDA FECHA");
            return;
        }

        DatosSiniestroSocio();
    }

    #endregion


    #region AVISO DE SINIESTRO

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

    private void WordDocViewer(string fileName)
    {
        try
        {
            System.Diagnostics.Process.Start(fileName);
            Response.ContentType = "Application/msword";
            //string fic = fileName;
            //Response.Redirect(fic);
            Response.Redirect(fileName, true);
        }
        catch (Exception ex)
        { }
    }

    protected void btnImprimirDOC_Click(object sender, EventArgs e)
    {
		#region Impresion de DocumentoWord con Plantilla
		//try
		//{
		//	string sMensajeError, sMensajeUrl, sCiudadSocio = " ", sProvinciaSocio = " ", sTipoCed = "", sTipoRuc = "", sTipoPass = "", sCodigoError, sfecha="";

		//	objUsario objUse = (objUsario)Session["usuarios"];
		//	objGeneral objGen = (objGeneral)Session["servidor"];
		//sfecha = System.DateTime.Now.ToShortDateString();

		//DataSet d1 = ((new clsInformacion(objGen)).CargarDatosSql("select ciudad from sifv_sucursales WHERE codigo_sucursal =" + objUse.SCodSuc, out sError));
		//string sCiudad = d1.Tables[0].Rows[0]["ciudad"].ToString();

		//DataSet dt = ((new clsInformacion(objGen)).CargarDatosSql("select * from v_datos_socios where codigo_socio=" + txtCodigoSocio.Text, out sError));
		//	if (sError.Length != 0)
		//	{
		//		OKMessageBox1.ShowMessage(sError);
		//	}

		//	if (dt.Tables[0].Rows[0]["codigo_identificacion"].ToString() == "C")
		//	{
		//		sTipoCed = "x";
		//		sTipoRuc = "o";
		//		sTipoPass = "o";
		//	}
		//	else
		//	{
		//		if (dt.Tables[0].Rows[0]["codigo_identificacion"].ToString() == "R")
		//		{
		//			sTipoCed = "o";
		//			sTipoRuc = "x";
		//			sTipoPass = "o";
		//		}
		//		else
		//		{
		//			sTipoCed = "o";
		//			sTipoRuc = "o";
		//			sTipoPass = "x";
		//		}
		//	}


		//	try
		//	{
		//		r2d2 rd = new r2d2();
		//		List<string> L = rd.sith3(dt.Tables[0].Rows[0]["nombre_lugar_dir"].ToString());
		//		sCiudadSocio = L[2].ToString();
		//		sProvinciaSocio = L[1].ToString();
		//	}
		//	catch { }


		//	Root sVariablesRoot = new Root();
		//Data4 clsDatos = new Data4();

		////ARMADO DE ESTRUCTURA JSON
		//sVariablesRoot.path = "C:/serverPruebas/APIPlantillas/templates";
		//sVariablesRoot.fileName = "plantilla-seguro.docx";
		//sVariablesRoot.mimeType = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";

		//clsDatos.NOMBRE = dt.Tables[0].Rows[0]["nombres_socio"].ToString();
		//clsDatos.DIRECCION = dt.Tables[0].Rows[0]["mcli_calle_prin"].ToString() + " " + dt.Tables[0].Rows[0]["mcli_calle_prin"].ToString() + " " + dt.Tables[0].Rows[0]["mcli_calle_secu"].ToString();
		//clsDatos.CIUDAD = sCiudadSocio;
		//clsDatos.TELEFONO = dt.Tables[0].Rows[0]["mcli_telef_dir"].ToString();
		//clsDatos.EMAIL = dt.Tables[0].Rows[0]["email"].ToString();
		//clsDatos.IDENTIFICACION = dt.Tables[0].Rows[0]["mcli_numero_id"].ToString();
		//clsDatos.PROVINCIA = sProvinciaSocio;
		//clsDatos.CELULAR = dt.Tables[0].Rows[0]["numero_celular_socio"].ToString();
		//clsDatos.CI = sTipoCed;
		//clsDatos.PA = sTipoPass;
		//clsDatos.RUC = sTipoRuc;
		//clsDatos.FECHA = sCiudad + ", " + sfecha;

		//sVariablesRoot.data = clsDatos;

		//var sDatosRequest = new JavaScriptSerializer().Serialize(sVariablesRoot);

		////*****CONSUMO DEL WEB SERVICES
		//(new clsWsImpDocWord()).WSConsumoDocWord("http://10.1.198.107/ApiPlantillas/fill", sDatosRequest, out sCodigoError, out sMensajeError, out sMensajeUrl);
		//if (sMensajeError.Length != 0)
		//{
		//OKMessageBox1.ShowMessage(sMensajeError, "Error en Plantilla Documento");
		//return;
		//}

		//Response.Redirect(sMensajeUrl);
		//}
		//catch(Exception ex)
		//{ }
		#endregion
		#region Impresion de DocumentoExcel

		//      string sIP = Request.UserHostAddress;
		//string fic = r.pathTemp + @"\temp\AvisoSinestro_" + sIP + ".doc";


		////Create word document    
		//Spire.Doc.Document document = new Spire.Doc.Document();
		////load a document    
		//document.LoadFromFile(fic);
		////Get a paragraph    
		//Spire.Doc.Documents.Paragraph paragraph = document.Sections[0].AddParagraph();

		//paragraph.AppendPicture(System.Drawing.Image.FromFile(r.pathTemp + @"\imagenes\CreaLogo.png"));
		////Append Text    
		//paragraph.AppendText("This is to certify that Mr / Ms._____________________,has successfully completed his ______________________________ study with specialisation in _____________at XYZ University.");

		//Spire.Doc.Documents.Paragraph paragraph1 = new Spire.Doc.Documents.Paragraph(document);
		//paragraph.AppendText("This is an image.");
		////Insert an image.
		//paragraph.AppendPicture(System.Drawing.Image.FromFile(r.pathTemp + @"\imagenes\CreaLogo.png"));

		////Save doc file.    
		//document.SaveToFile(fic, FileFormat.Doc);

		////Launching the MS Word file.    
		//WordDocViewer(fic);

		////using (var document = DocumentFormat.OpenXml.Packaging.WordprocessingDocument.Open(fic, true))
		////{

		////    var doc = document.MainDocumentPart.Document;

		////    System.Web.UI.WebControls.Table table = new System.Web.UI.WebControls.Table();

		////    TableProperties props = new TableProperties(
		////        new TableBorders(
		////        new TopBorder
		////        {
		////            Val = new EnumValue<BorderValues>(BorderValues.Single),
		////            Size = 12
		////        },
		////        new BottomBorder
		////        {
		////            Val = new EnumValue<BorderValues>(BorderValues.Single),
		////            Size = 12
		////        },
		////        new LeftBorder
		////        {
		////            Val = new EnumValue<BorderValues>(BorderValues.Single),
		////            Size = 12
		////        },
		////        new RightBorder
		////        {
		////            Val = new EnumValue<BorderValues>(BorderValues.Single),
		////            Size = 12
		////        },
		////        new InsideHorizontalBorder
		////        {
		////            Val = new EnumValue<BorderValues>(BorderValues.Single),
		////            Size = 12
		////        },
		////        new InsideVerticalBorder
		////        {
		////            Val = new EnumValue<BorderValues>(BorderValues.Single),
		////            Size = 12
		////        }));


		////    doc.Save();
		////}

		//try
		//{
		//	//-----------OBTENER LOS DATOS DE LA MATRIZ---
		//	string sMensajeError, sEtiqueta, sCiudadSocio = " ", sProvinciaSocio = " ";
		//	DataSet ds;

		//	objUsario objUse = (objUsario)Session["usuarios"];
		//	objGeneral objGen = (objGeneral)Session["servidor"];

		//	DataSet dt = ((new clsInformacion(objGen)).CargarDatosSql("select * from v_datos_socios where codigo_socio=" + txtCodigoSocio.Text, out sError));
		//	if (sError.Length != 0)
		//	{
		//		OKMessageBox1.ShowMessage(sError);
		//	}
		//	//-----------INICION EXCEL-----
		//	try
		//	{
		//		r2d2 rd = new r2d2();
		//		List<string> L = rd.sith3(dt.Tables[0].Rows[0]["nombre_lugar_dir"].ToString());
		//		sCiudadSocio = L[2].ToString();
		//		sProvinciaSocio = L[1].ToString();
		//	}
		//	catch { }

		//	string ruta = @"C:\AvisoSiniestro";
		//	Directory.CreateDirectory(ruta);

		//	//ZipFile zipArchivos = new ZipFile();
		//	string sFile = "";

		//	Directory.CreateDirectory(ruta);

		//	var workbook = new XLWorkbook(XLEventTracking.Disabled);
		//	var worksheet = workbook.Worksheets.Add("SINIESTRO");

		//	int aux1 = 4;


		//	worksheet.Cell("A" + aux1).SetValue("CONTRATANTE").Style.Font.SetFontSize(10).Font.SetBold(true).Font.SetFontColor(XLColor.White).Font.FontName = "Arial";
		//	worksheet.Range("A" + aux1, "L" + aux1).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Border.SetOutsideBorder(XLBorderStyleValues.Medium).Fill.BackgroundColor = XLColor.Gray;
		//	var sRow8 = worksheet.Row(1).Height = 22;
		//	aux1++;

		//	worksheet.Cell("A" + aux1).SetValue("Nombre : COOPERATIVA DE AHORRO Y CRÉDITO “CREA” LTDA.").Style.Font.SetFontSize(10).Font.FontName = "Arial";
		//	worksheet.Range("A" + aux1, "L" + aux1).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Border.SetOutsideBorder(XLBorderStyleValues.Medium);
		//	aux1++;

		//	worksheet.Cell("A" + aux1).SetValue("Tipo de identificación:  C. I. [   ]     Pasaporte [  ]   	  RUC [  ]").Style.Font.SetFontSize(10).Font.FontName = "Arial";
		//	worksheet.Range("A" + aux1, "F" + aux1).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Border.SetOutsideBorder(XLBorderStyleValues.Medium);

		//	worksheet.Cell("G" + aux1).SetValue("Número de identificación: 0190158977001").Style.Font.SetFontSize(10).Font.FontName = "Arial";
		//	worksheet.Range("G" + aux1, "L" + aux1).Merge().Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
		//	aux1++;

		//	worksheet.Cell("A" + aux1).SetValue("Dirección: FRANCISCO MOSCOSO 2-56 Y LUIS MORENO MORA").Style.Font.SetFontSize(10).Font.FontName = "Arial";
		//	worksheet.Range("A" + aux1, "L" + aux1).Merge().Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
		//	aux1++;

		//	worksheet.Cell("A" + aux1).SetValue("Ciudad:  CUENCA").Style.Font.SetFontSize(10).Font.FontName = "Arial";
		//	worksheet.Range("A" + aux1, "F" + aux1).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Border.SetOutsideBorder(XLBorderStyleValues.Medium);

		//	worksheet.Cell("G" + aux1).SetValue("Provincia: AZUAY").Style.Font.SetFontSize(10).Font.FontName = "Arial";
		//	worksheet.Range("G" + aux1, "L" + aux1).Merge().Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
		//	aux1++;

		//	worksheet.Cell("A" + aux1).SetValue("Teléfono: (07) 5005500").Style.Font.SetFontSize(10).Font.FontName = "Arial";
		//	worksheet.Range("A" + aux1, "F" + aux1).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Border.SetOutsideBorder(XLBorderStyleValues.Medium);

		//	worksheet.Cell("G" + aux1).SetValue("Celular: ").Style.Font.SetFontSize(10).Font.FontName = "Arial";
		//	worksheet.Range("G" + aux1, "L" + aux1).Merge().Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
		//	aux1++;

		//	worksheet.Cell("A" + aux1).SetValue("Email: lalvear@crea.fin.ec - cyandun@crea.fin.ec").Style.Font.SetFontSize(10).Font.FontName = "Arial";
		//	worksheet.Range("A" + aux1, "L" + aux1).Merge().Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
		//	aux1++;
		//	aux1++;


		//	worksheet.Cell("A" + aux1).SetValue("ASEGURADO").Style.Font.SetFontSize(10).Font.SetBold(true).Font.SetFontColor(XLColor.White).Font.FontName = "Arial";
		//	worksheet.Range("A" + aux1, "L" + aux1).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Border.SetOutsideBorder(XLBorderStyleValues.Medium).Fill.BackgroundColor = XLColor.Gray;
		//	var sRow9 = worksheet.Row(9).Height = 22;
		//	aux1++;

		//	worksheet.Cell("A" + aux1).SetValue("Nombre : " + dt.Tables[0].Rows[0]["nombres_socio"].ToString()).Style.Font.SetFontSize(10).Font.FontName = "Arial";
		//	worksheet.Range("A" + aux1, "L" + aux1).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Border.SetOutsideBorder(XLBorderStyleValues.Medium);
		//	aux1++;

		//	if (dt.Tables[0].Rows[0]["codigo_identificacion"].ToString() == "C")
		//	{
		//		worksheet.Cell("A" + aux1).SetValue("Tipo de identificación:  C. I. [ X ]     Pasaporte [  ]   	  RUC [  ]").Style.Font.SetFontSize(10).Font.FontName = "Arial";
		//		worksheet.Range("A" + aux1, "F" + aux1).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Border.SetOutsideBorder(XLBorderStyleValues.Medium);
		//	}
		//	else
		//	{
		//		if (dt.Tables[0].Rows[0]["codigo_identificacion"].ToString() == "R")
		//		{
		//			worksheet.Cell("A" + aux1).SetValue("Tipo de identificación:  C. I. [   ]     Pasaporte [  ]   	  RUC [ X ]").Style.Font.SetFontSize(10).Font.FontName = "Arial";
		//			worksheet.Range("A" + aux1, "F" + aux1).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Border.SetOutsideBorder(XLBorderStyleValues.Medium);
		//		}
		//		else
		//		{
		//			worksheet.Cell("A" + aux1).SetValue("Tipo de identificación:  C. I. [   ]     Pasaporte [ X ]   	  RUC [  ]").Style.Font.SetFontSize(10).Font.FontName = "Arial";
		//			worksheet.Range("A" + aux1, "F" + aux1).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Border.SetOutsideBorder(XLBorderStyleValues.Medium);
		//		}
		//	}
		//	worksheet.Cell("G" + aux1).SetValue("Número de identificación: " + dt.Tables[0].Rows[0]["mcli_numero_id"].ToString()).Style.Font.SetFontSize(10).Font.FontName = "Arial";
		//	worksheet.Range("G" + aux1, "L" + aux1).Merge().Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
		//	aux1++;

		//	worksheet.Cell("A" + aux1).SetValue("Dirección : " + dt.Tables[0].Rows[0]["mcli_calle_prin"].ToString() + " " + dt.Tables[0].Rows[0]["mcli_calle_prin"].ToString() + " " + dt.Tables[0].Rows[0]["mcli_calle_secu"].ToString()).Style.Font.SetFontSize(10).Font.FontName = "Arial";
		//	worksheet.Range("A" + aux1, "L" + aux1).Merge().Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
		//	aux1++;

		//	worksheet.Cell("A" + aux1).SetValue("Ciudad:  " + sCiudadSocio).Style.Font.SetFontSize(10).Font.FontName = "Arial";
		//	worksheet.Range("A" + aux1, "F" + aux1).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Border.SetOutsideBorder(XLBorderStyleValues.Medium);

		//	worksheet.Cell("G" + aux1).SetValue("Provincia: " + sProvinciaSocio).Style.Font.SetFontSize(10).Font.FontName = "Arial";
		//	worksheet.Range("G" + aux1, "L" + aux1).Merge().Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
		//	aux1++;

		//	worksheet.Cell("A" + aux1).SetValue("Teléfono: " + dt.Tables[0].Rows[0]["mcli_telef_dir"].ToString()).Style.Font.SetFontSize(10).Font.FontName = "Arial";
		//	worksheet.Range("A" + aux1, "F" + aux1).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Border.SetOutsideBorder(XLBorderStyleValues.Medium);

		//	worksheet.Cell("G" + aux1).SetValue("Celular: ").Style.Font.SetFontSize(10).Font.FontName = "Arial";
		//	worksheet.Range("G" + aux1, "L" + aux1).Merge().Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
		//	aux1++;

		//	worksheet.Cell("A" + aux1).SetValue("Email: " + dt.Tables[0].Rows[0]["email"].ToString()).Style.Font.SetFontSize(10).Font.FontName = "Arial";
		//	worksheet.Range("A" + aux1, "L" + aux1).Merge().Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
		//	aux1++;
		//	aux1++;


		//	worksheet.Cell("A" + aux1).SetValue("INFORMACIÓN DEL BENEFICIARIO QUE NOTIFICA EL SINIESTRO").Style.Font.SetFontSize(10).Font.SetBold(true).Font.SetFontColor(XLColor.White).Font.FontName = "Arial";
		//	worksheet.Range("A" + aux1, "L" + aux1).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Border.SetOutsideBorder(XLBorderStyleValues.Medium).Fill.BackgroundColor = XLColor.Gray;
		//	var sRow10 = worksheet.Row(17).Height = 22;
		//	aux1++;

		//	worksheet.Cell("A" + aux1).SetValue("Nombre : COOPERATIVA DE AHORRO Y CRÉDITO “CREA” LTDA.").Style.Font.SetFontSize(10).Font.FontName = "Arial";
		//	worksheet.Range("A" + aux1, "L" + aux1).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Border.SetOutsideBorder(XLBorderStyleValues.Medium);
		//	aux1++;

		//	worksheet.Cell("A" + aux1).SetValue("Tipo de identificación:  C. I. [   ]     Pasaporte [  ]   	  RUC [ X ]").Style.Font.SetFontSize(10).Font.FontName = "Arial";
		//	worksheet.Range("A" + aux1, "F" + aux1).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Border.SetOutsideBorder(XLBorderStyleValues.Medium);

		//	worksheet.Cell("G" + aux1).SetValue("Número de identificación: 0190158977001").Style.Font.SetFontSize(10).Font.FontName = "Arial";
		//	worksheet.Range("G" + aux1, "L" + aux1).Merge().Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
		//	aux1++;

		//	worksheet.Cell("A" + aux1).SetValue("Dirección: FRANCISCO MOSCOSO 2-56 Y LUIS MORENO MORA").Style.Font.SetFontSize(10).Font.FontName = "Arial";
		//	worksheet.Range("A" + aux1, "L" + aux1).Merge().Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
		//	aux1++;

		//	worksheet.Cell("A" + aux1).SetValue("Ciudad:  CUENCA").Style.Font.SetFontSize(10).Font.FontName = "Arial";
		//	worksheet.Range("A" + aux1, "F" + aux1).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Border.SetOutsideBorder(XLBorderStyleValues.Medium);

		//	worksheet.Cell("G" + aux1).SetValue("Provincia: AZUAY").Style.Font.SetFontSize(10).Font.FontName = "Arial";
		//	worksheet.Range("G" + aux1, "L" + aux1).Merge().Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
		//	aux1++;

		//	worksheet.Cell("A" + aux1).SetValue("Teléfono: (07) 5005500").Style.Font.SetFontSize(10).Font.FontName = "Arial";
		//	worksheet.Range("A" + aux1, "F" + aux1).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Border.SetOutsideBorder(XLBorderStyleValues.Medium);

		//	worksheet.Cell("G" + aux1).SetValue("Celular: ").Style.Font.SetFontSize(10).Font.FontName = "Arial";
		//	worksheet.Range("G" + aux1, "L" + aux1).Merge().Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
		//	aux1++;

		//	worksheet.Cell("A" + aux1).SetValue("Email: lalvear@crea.fin.ec - cyandun@crea.fin.ec").Style.Font.SetFontSize(10).Font.FontName = "Arial";
		//	worksheet.Range("A" + aux1, "L" + aux1).Merge().Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
		//	aux1++;

		//	worksheet.Cell("A" + aux1).SetValue("Relación con el asegurado:  SOCIO").Style.Font.SetFontSize(10).Font.FontName = "Arial";
		//	worksheet.Range("A" + aux1, "L" + aux1).Merge().Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
		//	aux1++;
		//	aux1++;


		//	worksheet.Cell("A" + aux1).SetValue("INFORMACIÓN DEL SINIESTRO").Style.Font.SetFontSize(10).Font.SetBold(true).Font.SetFontColor(XLColor.White).Font.FontName = "Arial";
		//	worksheet.Range("A" + aux1, "L" + aux1).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Border.SetOutsideBorder(XLBorderStyleValues.Medium).Fill.BackgroundColor = XLColor.Gray;
		//	var sRow11 = worksheet.Row(26).Height = 22;
		//	aux1++;

		//	worksheet.Cell("A" + aux1).SetValue("Póliza: ").Style.Font.SetFontSize(10).Font.FontName = "Arial";
		//	worksheet.Range("A" + aux1, "F" + aux1).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Border.SetOutsideBorder(XLBorderStyleValues.Medium);

		//	worksheet.Cell("G" + aux1).SetValue("Endoso : ").Style.Font.SetFontSize(10).Font.FontName = "Arial";
		//	worksheet.Range("G" + aux1, "L" + aux1).Merge().Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
		//	aux1++;

		//	worksheet.Cell("A" + aux1).SetValue("Causa : ").Style.Font.SetFontSize(10).Font.FontName = "Arial";
		//	worksheet.Range("A" + aux1, "L" + aux1).Merge().Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
		//	aux1++;

		//	worksheet.Cell("A" + aux1).SetValue("Lugar : ").Style.Font.SetFontSize(10).Font.FontName = "Arial";
		//	worksheet.Range("A" + aux1, "L" + aux1).Merge().Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
		//	aux1++;

		//	worksheet.Cell("A" + aux1).SetValue("Ciudad:  ").Style.Font.SetFontSize(10).Font.FontName = "Arial";
		//	worksheet.Range("A" + aux1, "F" + aux1).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Border.SetOutsideBorder(XLBorderStyleValues.Medium);

		//	worksheet.Cell("G" + aux1).SetValue("Provincia: ").Style.Font.SetFontSize(10).Font.FontName = "Arial";
		//	worksheet.Range("G" + aux1, "L" + aux1).Merge().Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
		//	aux1++;

		//	worksheet.Cell("A" + aux1).SetValue("Fecha : ").Style.Font.SetFontSize(10).Font.FontName = "Arial";
		//	worksheet.Range("A" + aux1, "F" + aux1).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Border.SetOutsideBorder(XLBorderStyleValues.Medium);

		//	worksheet.Cell("G" + aux1).SetValue("Hora : ").Style.Font.SetFontSize(10).Font.FontName = "Arial";
		//	worksheet.Range("G" + aux1, "L" + aux1).Merge().Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
		//	aux1++;
		//	aux1++;

		//	worksheet.Cell("A" + aux1).SetValue("INFORMACIÓN DEL SINIESTRO ").Style.Font.SetFontSize(10).Font.SetBold(true).Font.SetFontColor(XLColor.White).Font.FontName = "Arial";
		//	worksheet.Range("A" + aux1, "L" + aux1).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Border.SetOutsideBorder(XLBorderStyleValues.Medium).Fill.BackgroundColor = XLColor.Gray;
		//	var sRow12 = worksheet.Row(33).Height = 22;
		//	aux1++;

		//	worksheet.Cell("A" + aux1).SetValue("1. En caso de haberse producido el fallecimiento por un accidente, favor detalle el evento:").Style.Alignment.SetVertical(XLAlignmentVerticalValues.Top).Font.SetFontSize(10).Font.FontName = "Arial";
		//	worksheet.Range("A" + aux1, "L" + aux1).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Fill).Border.SetOutsideBorder(XLBorderStyleValues.Medium).
		//												Border.SetInsideBorder(XLBorderStyleValues.Medium);
		//	var sRow1 = worksheet.Row(34).Height = 70;
		//	aux1++;

		//	worksheet.Cell("A" + aux1).SetValue("2. En el momento del fallecimiento ¿el asegurado estaba recibiendo atención médica en algún centro médico, hospital o clínica? \n"
		//		+ "En caso de ser afirmativa su respuesta dar detalles:                          SI [ ]       NO [ ]").Style.Alignment.SetVertical(XLAlignmentVerticalValues.Top).Font.SetFontSize(10).Font.FontName = "Arial";
		//	worksheet.Range("A" + aux1, "L" + aux1).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Fill).Border.SetOutsideBorder(XLBorderStyleValues.Medium).
		//												Border.SetInsideBorder(XLBorderStyleValues.Medium);
		//	var sRow2 = worksheet.Row(35).Height = 70;
		//	aux1++;

		//	worksheet.Cell("A" + aux1).SetValue("3. ¿Intervino alguna autoridad? En caso de ser afirmativa su respuesta dar detalles: "
		//	+ "                        SI [ ]       NO [ ]").Style.Alignment.SetVertical(XLAlignmentVerticalValues.Top).Font.SetFontSize(10).Font.FontName = "Arial";
		//	worksheet.Range("A" + aux1, "L" + aux1).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Fill).Border.SetOutsideBorder(XLBorderStyleValues.Medium).
		//												Border.SetInsideBorder(XLBorderStyleValues.Medium);
		//	var sRow3 = worksheet.Row(36).Height = 70;
		//	aux1++;


		//	worksheet.Cell("A" + aux1).SetValue("4. ¿Tenía el asegurado seguros de vida en otra compañía? En caso de ser afirmativa su respuesta especificar nombre \n "
		//	+ "y monto del seguro:                        SI [ ]       NO [ ]").Style.Alignment.SetVertical(XLAlignmentVerticalValues.Top).Font.SetFontSize(10).Font.FontName = "Arial";
		//	worksheet.Range("A" + aux1, "L" + aux1).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Fill).Border.SetOutsideBorder(XLBorderStyleValues.Medium).
		//												Border.SetInsideBorder(XLBorderStyleValues.Medium);
		//	var sRow4 = worksheet.Row(37).Height = 70;
		//	aux1++;

		//	worksheet.Cell("A" + aux1).SetValue("Compañía :  ").Style.Font.SetFontSize(10).Font.FontName = "Arial";
		//	worksheet.Range("A" + aux1, "I" + aux1).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Border.SetOutsideBorder(XLBorderStyleValues.Medium);

		//	worksheet.Cell("J" + aux1).SetValue("Monto :").Style.Font.SetFontSize(10).Font.FontName = "Arial";
		//	worksheet.Range("J" + aux1, "L" + aux1).Merge().Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
		//	aux1++;

		//	worksheet.Cell("A" + aux1).SetValue("Compañía :  ").Style.Font.SetFontSize(10).Font.FontName = "Arial";
		//	worksheet.Range("A" + aux1, "I" + aux1).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Border.SetOutsideBorder(XLBorderStyleValues.Medium);

		//	worksheet.Cell("J" + aux1).SetValue("Monto :").Style.Font.SetFontSize(10).Font.FontName = "Arial";
		//	worksheet.Range("J" + aux1, "L" + aux1).Merge().Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
		//	aux1++;

		//	worksheet.Cell("A" + aux1).SetValue("Compañía :  ").Style.Font.SetFontSize(10).Font.FontName = "Arial";
		//	worksheet.Range("A" + aux1, "I" + aux1).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left).Border.SetOutsideBorder(XLBorderStyleValues.Medium);

		//	worksheet.Cell("J" + aux1).SetValue("Monto :").Style.Font.SetFontSize(10).Font.FontName = "Arial";
		//	worksheet.Range("J" + aux1, "L" + aux1).Merge().Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium).Alignment.SetHorizontal(XLAlignmentHorizontalValues.Left);
		//	aux1++;
		//	aux1++;

		//	worksheet.Cell("A" + aux1).SetValue("Autorizo a SEGUROS ALIANZA S.A. a verificar y solicitar toda la documentación que tenga relación con este siniestro reportado."
		//	+ "Declaro que la información antes expresada es exacta en todos sus detalles y que estoy listo a presentar a la Compañía toda la asistencia y "
		//	+ "apoyo para la liquidación de este siniestro. La falsedad en cualquier información proporcionada conllevará a la pérdida de derecho a la "
		//	+ "indemnización según las condiciones de la Póliza.").Style.Font.SetFontSize(10).Font.FontName = "Arial";
		//	worksheet.Range("A" + aux1, "L" + aux1).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Justify);
		//	var sRow5 = worksheet.Row(42).Height = 60;
		//	aux1++;
		//	aux1++;

		//	worksheet.Cell("A" + aux1).SetValue("Lugar y fecha: ").Style.Alignment.SetVertical(XLAlignmentVerticalValues.Top).Font.SetFontSize(10).Font.FontName = "Arial";
		//	worksheet.Range("A" + aux1, "L" + aux1).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.General);
		//	var sRow6 = worksheet.Row(44).Height = 150;
		//	aux1++;

		//	worksheet.Cell("A" + aux1).SetValue("____________________________________").Style.Font.SetFontSize(10).Font.FontName = "Arial";
		//	worksheet.Range("A" + aux1, "L" + aux1).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
		//	aux1++;
		//	worksheet.Cell("A" + aux1).SetValue("Firma del beneficiario").Style.Font.SetFontSize(10).Font.FontName = "Arial";
		//	worksheet.Range("A" + aux1, "L" + aux1).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
		//	aux1++;
		//	aux1++;

		//	worksheet.Cell("A" + aux1).SetValue("El Asegurado, podrá solicitar a la Superintendencia de Compañías, Valores y Seguros, la verificación de este texto.").Style.Font.SetFontSize(08).Font.FontName = "Arial";
		//	worksheet.Range("A" + aux1, "L" + aux1).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Justify);
		//	aux1++;
		//	aux1++;

		//	worksheet.Cell("A" + aux1).SetValue("Nota: La Superintendencia de Compañías, Valores y Seguros para efectos de control asignó al presente formulario el registro No. 52111 con "
		//	+ "oficio No. SCVS-IRQ-DRS-SCTSR-2019-00066585-O de 17 de Septiembre de 2019.").Style.Font.SetFontSize(08).Font.FontName = "Arial";
		//	worksheet.Range("A" + aux1, "L" + aux1).Merge().Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Justify);
		//	var sRow7 = worksheet.Row(50).Height = 30;
		//	aux1++;
		//	aux1++;

		//	workbook.SaveAs(@"" + ruta + "\\AvisoSiniestro.xlsx");
		//	sFile = @"" + ruta + "\\AvisoSiniestro.xlsx";
		//	Response.Redirect("~/printxls.aspx?archivo=" + ruta + "\\AvisoSiniestro.xlsx", true);

		//}
		//catch (Exception ex)
		//{
		//	StackTrace st = new StackTrace(ex, true);
		//	StackFrame frame = st.GetFrame(st.FrameCount - 1);

		//	string fileName = frame.GetFileName();
		//	string nombreMetodo = frame.GetMethod().DeclaringType.Name;
		//	int linea = frame.GetFileLineNumber();
		//	int columna = frame.GetFileColumnNumber();
		//	int codigo = frame.GetHashCode();

		//	OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de generar archivo excel." + "<br>" +
		//							  "Mensaje de Error: " + ex + "<br>" +
		//							  "Número Línea: " + linea + "<br>" +
		//							  "Nombre del Archivo: " + fileName, "Exception : GENERAR ACHIVO EXCEL");
		//	return;
		//}
		#endregion

		#region Uso Plantilla para Documento PDF Editable 
		try
		{
			string sMensajeError, sMensajeUrl, sCiudadSocio = "", sProvinciaSocio = "", sBarrio = "", sTipoCed = "", sTipoRuc = "", sTipoPass = "", sCodigoError, sfecha = "";
			objUsario objUse = (objUsario)Session["usuarios"];
			objGeneral objGen = (objGeneral)Session["servidor"];


			string pdfTemplate = r.pathTemp + @"pdfEstEco\FRM_SINIESTROS.pdf";

			string sIP = Request.UserHostAddress;
			string fic = r.pathTemp + @"temp\FORMULARIO_SINIESTROS_" + sIP + ".pdf";

			sfecha = System.DateTime.Now.ToShortDateString();

			DataSet d1 = ((new clsInformacion(objGen)).CargarDatosSql("select ciudad from sifv_sucursales WHERE codigo_sucursal =" + objUse.SCodSuc, out sError));
			string sCiudad = d1.Tables[0].Rows[0]["ciudad"].ToString();

			DataSet dt = ((new clsInformacion(objGen)).CargarDatosSql("select * from v_datos_socios where codigo_socio=" + txtCodigoSocio.Text, out sError));
			if (sError.Length != 0)
			{
				OKMessageBox1.ShowMessage(sError);
			}

			try
			{
				r2d2 rd = new r2d2();
				List<string> L = rd.sith2(dt.Tables[0].Rows[0]["nombre_lugar_dir"].ToString());
				sProvinciaSocio = L[1].ToString();
				sCiudadSocio = L[2].ToString();
				sBarrio = L[3].ToString();
			}
			catch { }


			Font letravalor = FontFactory.GetFont(FontFactory.HELVETICA, 15, Font.BOLDITALIC);

			PdfReader pdfReader = new PdfReader(pdfTemplate);
			PdfStamper pdfStamper = new PdfStamper(pdfReader, new FileStream(fic, FileMode.Create));
			AcroFields pdfFormFields = pdfStamper.AcroFields;
			// set form pdfFormFields  
			// DATOS DEL CONTRATANTE 
			pdfFormFields.SetField("untitled2", "X");
			pdfFormFields.SetField("untitled7", "0190158977001");
			pdfFormFields.SetField("untitled8", "COOPERATIVA DE AHORRO Y CREDITO “CREA” LTDA.");
			pdfFormFields.SetField("untitled9", "AV. UNIDAD NACIONAL");
			pdfFormFields.SetField("untitled10", " S/N");
			pdfFormFields.SetField("untitled11", " AV. MEXICO");
			pdfFormFields.SetField("untitled12", " AZUAY");
			pdfFormFields.SetField("untitled13", " CUENCA");
			pdfFormFields.SetField("untitled14", " CUENCA");
			pdfFormFields.SetField("untitled15", " BATAN");
			pdfFormFields.SetField("untitled17", " (07) 5005500");

			// DATOS DEL ASEGURADO
			pdfFormFields.SetField("untitled19", dt.Tables[0].Rows[0]["nombres_socio"].ToString());

			if (dt.Tables[0].Rows[0]["codigo_identificacion"].ToString() == "C")
			{
				pdfFormFields.SetField("untitled20", "X");

			}
			else
			{
				if (dt.Tables[0].Rows[0]["codigo_identificacion"].ToString() != "R")
				{
					pdfFormFields.SetField("untitled21", "X");
				}
				else
				{
					pdfFormFields.SetField("untitled20", " ");
					pdfFormFields.SetField("untitled21", " ");

				}
			}
			pdfFormFields.SetField("untitled22", dt.Tables[0].Rows[0]["mcli_numero_id"].ToString());

			pdfFormFields.SetField("untitled23", Convert.ToDateTime(dt.Tables[0].Rows[0]["mcli_fecnaci"]).ToString("dd"));
			pdfFormFields.SetField("untitled24", Convert.ToDateTime(dt.Tables[0].Rows[0]["mcli_fecnaci"]).ToString("MM"));
			pdfFormFields.SetField("untitled25", Convert.ToDateTime(dt.Tables[0].Rows[0]["mcli_fecnaci"]).ToString("yyyy"));

			if (dt.Tables[0].Rows[0]["mcli_sexo"].ToString().Trim().Equals("MASCULINO"))
			{
				pdfFormFields.SetField("untitled26", "X");
			}
			else
			{
				pdfFormFields.SetField("untitled27", "X");
			}

			pdfFormFields.SetField("untitled28", dt.Tables[0].Rows[0]["nombre_profesion"].ToString());

			if (dt.Tables[0].Rows[0]["codigo_estado_civil"].ToString().Trim().Equals("1"))
            {
                pdfFormFields.SetField("untitled30", "X");//"CASADO(A)";
            }
            
            if (dt.Tables[0].Rows[0]["codigo_estado_civil"].ToString().Trim().Equals("2"))
			{
				pdfFormFields.SetField("untitled29", "X"); //"SOLTERO(A)";
			}

            if (dt.Tables[0].Rows[0]["codigo_estado_civil"].ToString().Trim().Equals("3"))
            {
                pdfFormFields.SetField("untitled31", "X"); //"DIVORCIADO(A)";
            }

            if (dt.Tables[0].Rows[0]["codigo_estado_civil"].ToString().Trim().Equals("4"))
			{
				pdfFormFields.SetField("untitled32", "X"); //"VIUDO(A)";
			}

			if (dt.Tables[0].Rows[0]["codigo_estado_civil"].ToString().Trim().Equals("5"))
			{
				pdfFormFields.SetField("untitled33", "X"); //"UNIÓN LIBRE";
			}

			pdfFormFields.SetField("untitled35", dt.Tables[0].Rows[0]["mcli_calle_prin"].ToString());
			pdfFormFields.SetField("untitled36", dt.Tables[0].Rows[0]["mcli_numerocasa"].ToString());
			pdfFormFields.SetField("untitled37", dt.Tables[0].Rows[0]["mcli_calle_secu"].ToString());

			pdfFormFields.SetField("untitled38", sProvinciaSocio);
			pdfFormFields.SetField("untitled39", sCiudadSocio);
			pdfFormFields.SetField("untitled40", sCiudadSocio);
			pdfFormFields.SetField("untitled41", sBarrio);

			pdfFormFields.SetField("untitled42", dt.Tables[0].Rows[0]["email"].ToString()); 
			pdfFormFields.SetField("untitled43", dt.Tables[0].Rows[0]["numero_celular_socio"].ToString());
			pdfFormFields.SetField("untitled44", dt.Tables[0].Rows[0]["mcli_telef_dir"].ToString());

            // DATOS DEL RECLAMANTE O BENEFICIARIO 
            pdfFormFields.SetField("untitled45", "COOPERATIVA DE AHORRO Y CREDITO “CREA” LTDA.");
			pdfFormFields.SetField("untitled46", "0190158977001");
			pdfFormFields.SetField("untitled49", "SOCIO");
			pdfFormFields.SetField("untitled50", " 31");
			pdfFormFields.SetField("untitled51", " 12");
			pdfFormFields.SetField("untitled52", " 1964");

			pdfFormFields.SetField("untitled55", " AV. UNIDAD NACIONAL");
			pdfFormFields.SetField("untitled65", " S/N");
			pdfFormFields.SetField("untitled66", " AV. MEXICO");

			pdfFormFields.SetField("untitled62", "AZUAY");
			pdfFormFields.SetField("untitled63", "CUENCA");
			pdfFormFields.SetField("untitled64", "CUENCA");
			pdfFormFields.SetField("untitled67", "BATAN");
			pdfFormFields.SetField("untitled70", "(07) 5005500");

			// flatten the form to remove editting options, set it to false  
			// to leave the form open to subsequent manual edits  
			pdfStamper.FormFlattening = false;
			// close the pdf  
			pdfStamper.Close();

			///PROCESO DE DESCARGA DE DOCUMENTO PDF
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
		{ }
		#endregion

	}

	private void agregarTexto(List<string> L, bool q)
    {
        string sIP = Request.UserHostAddress;
        string fic = r.pathTemp + @"\temp\socr_" + sIP + ".doc";

        try
        {
            System.IO.File.Delete(fic);
        }
        catch { }

        string texto = "";

        System.IO.StreamWriter sw = new System.IO.StreamWriter(fic, true);
        for (int i = 0; i < L.Count; i++)
        {
            texto = L[i];
            sw.WriteLine(texto);
        }

        sw.Close();

        if (q)
        {
            ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page)
            , "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());</script>", false);
        }
        else
        {
            try
            {
                Response.ContentType = "Application/msword";
                fic = "temp/" + "socr_" + sIP + ".doc";
                Response.Redirect(fic);
            }
            catch { }
        }
    }
    #endregion

    private void ImprimePDF()
    {
        DataSet ds = null;
        try
        {
            string FechaVence = System.DateTime.Now.ToString("dd/MM/yyyy"); ;
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\InfEstadoEco_" + sIP + ".pdf";

            string sCodSucPer, sNomSucPer, sCodAgenPer, sNomAgenPer, sNumID, sCamSucur, sMenCamSucur, NombreSocio, sMensajeria;
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];


            DataSet dt2 = (new clsInformacion(objGen)).devuelveEstadoEconomicoSocio(objUse.SCodigoEmp, txtCodigoSocio.Text, out sCodSucPer, out sNomSucPer, out sCodAgenPer, out sNomAgenPer, out sNumID, out sCamSucur, out sMenCamSucur, out NombreSocio, out sMensajeria, out sError);

            if (sError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sError);
                return;
            }

            string sCodigoSocioConyuge;
            DataSet dsiniestro = (new clsMantenimiento((objGeneral)Session["servidor"])).devuelveEstadoEconomicoSiniestro(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                      txtCodigoSocio.Text, txtFechaFallecimiento.Text, out sCodSucPer, out sNomSucPer,
                                                                                      out sCodAgenPer, out sNomAgenPer, out sNumID, out sCamSucur, out sMenCamSucur,
                                                                                      out NombreSocio, out sCodigoSocioConyuge, out sMensajeria, out sError);


            clsTexto t = new clsTexto();

            //--------------INICIO PDF----------------

            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            //iTextSharp.text.Document Doc = new iTextSharp.text.Document();
            Document Doc = new Document(iTextSharp.text.PageSize.A4);
            Doc.AddAuthor("Juancar Barrera");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            Doc.SetMargins(25, 20, 25, 10);

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            Doc.Open();

            FontFactory.Register("C:\\windows\\fonts\\arial.ttf");
            Font letraArialBold = FontFactory.GetFont("Arial", 10, Font.BOLD);
            Font letraTabla = FontFactory.GetFont("Arial", 10, Font.BOLD);

            Font letraFirmas = FontFactory.GetFont(FontFactory.HELVETICA, 08, Font.BOLD);
            Font letravalor = FontFactory.GetFont(FontFactory.HELVETICA, 10, Font.NORMAL);

            Font LetSubCabeceras = FontFactory.GetFont(FontFactory.TIMES, 07, Font.BOLD, BaseColor.BLACK);
            Font LetSubCabeceras1 = FontFactory.GetFont(FontFactory.TIMES, 07, Font.BOLD, BaseColor.WHITE);
            Font Letdatos = FontFactory.GetFont(FontFactory.TIMES, 07, Font.NORMAL, BaseColor.BLACK);

            PdfPTable tfinf = new PdfPTable(8);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
            tfinf.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
            tfinf.TotalWidth = page.Width - 90;                 //Le damos el tamaño de la tabla
            tfinf.LockedWidth = true;                           //Decimos que se bloque el tamaño de la tabla, esto para que no creesca dependiendo de la información
            tfinf.HorizontalAlignment = 0;
            float[] widths = new float[] { .1f, .2f, .1f, .1f, .1f, .1f, .1f, .1f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
            tfinf.SetWidths(widths);                            //Agregamos los anchos a nuestra tabla

            PdfPTable tcab = new PdfPTable(3);
            tcab.WidthPercentage = 100;
            tcab.TotalWidth = page.Width - 90;
            tcab.LockedWidth = true;
            tcab.HorizontalAlignment = 0;
            float[] widthsCab = new float[] { .1f, .3f, .3f };
            tcab.SetWidths(widthsCab);
            //tcab.SpacingBefore = 10f;

            PdfPTable tcab2 = new PdfPTable(3);
            tcab2.WidthPercentage = 100;
            tcab2.TotalWidth = page.Width - 90;
            tcab2.LockedWidth = true;
            tcab2.HorizontalAlignment = 0;
            float[] widthsCab2 = new float[] { .3f, .3f, .3f };
            tcab2.SetWidths(widthsCab2);

            PdfPTable tpag1 = new PdfPTable(4);
            tpag1.WidthPercentage = 100;
            tpag1.HorizontalAlignment = 0;
            float[] widthstpag1 = new float[] { .1f, .3f, .1f, .1f };
            tpag1.SetWidths(widthstpag1);

            PdfPTable tpag2 = new PdfPTable(3);
            tpag2.WidthPercentage = 100;
            tpag2.HorizontalAlignment = 0;
            float[] widthstpag2 = new float[] { .1f, .2f, .1f };
            tpag2.SetWidths(widthstpag2);

            PdfPTable tpag3 = new PdfPTable(3);
            tpag3.WidthPercentage = 100;
            tpag3.HorizontalAlignment = 0;
            float[] widthstpag3 = new float[] { .3f, .3f, .3f };
            tpag3.SetWidths(widthstpag3);

            PdfPTable tTitCert = new PdfPTable(6);
            tTitCert.WidthPercentage = 100;
            tTitCert.TotalWidth = page.Width - 90;
            tTitCert.HorizontalAlignment = 0;
            float[] widthstTitCert = new float[] { .2f, .2f, .2f, .2f, .2f, .2f};
            tTitCert.SetWidths(widthstTitCert);

            PdfPTable tDetCert = new PdfPTable(7);
            tDetCert.WidthPercentage = 100;
            tDetCert.TotalWidth = page.Width - 90;
            tDetCert.HorizontalAlignment = 0;
            float[] widthstDetCert = new float[] { .2f, .2f, .2f, .2f, .2f, .2f, .2f };
            tDetCert.SetWidths(widthstDetCert);

            PdfPTable tRecuadro1 = new PdfPTable(5);
            tRecuadro1.WidthPercentage = 100;
            tRecuadro1.TotalWidth = page.Width - 90;
            float[] widthstRecuadro1 = new float[] { .3f, .1f, .1f, .1f, .1f };

            PdfPTable tRecuadro2 = new PdfPTable(1);
            tRecuadro2.WidthPercentage = 100;
            tRecuadro2.TotalWidth = page.Width - 90;
            float[] widthstRecuadro2 = new float[] { .10f };
            tRecuadro2.SetWidths(widthstRecuadro2);
            tRecuadro2.SpacingAfter = 3;
            tRecuadro2.SpacingBefore = 3;

            PdfPTable tRecuadro3 = new PdfPTable(1);
            tRecuadro3.WidthPercentage = 100;
            tRecuadro3.TotalWidth = page.Width - 90;
            float[] widthstRecuadro3 = new float[] { .10f };
            tRecuadro3.SetWidths(widthstRecuadro3);
            tRecuadro3.SpacingAfter = 3;
            tRecuadro3.SpacingBefore = 3;

            PdfPCell celd = new PdfPCell(new Phrase("COOPERATIVA DE AHORRO Y CRÉDITO " + objUse.SNomEmp + "\n\nInformación Estado Económico\n\n", letraTabla));
            celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd.HorizontalAlignment = Element.ALIGN_CENTER;
            celd.Colspan = 3;
            tcab2.AddCell(celd);

            Doc.Add(tcab2);

            PdfPCell celd1 = new PdfPCell(new Phrase("Nombre : ", letraTabla));
            celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1.HorizontalAlignment = Element.ALIGN_LEFT;
            tcab.AddCell(celd1);

            PdfPCell celd1a = new PdfPCell(new Phrase(txtNombreCuenta.Text, letravalor));
            celd1a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd1a.HorizontalAlignment = Element.ALIGN_LEFT;
            celd1a.Colspan = 2;
            tcab.AddCell(celd1a);

            PdfPCell celd2 = new PdfPCell(new Phrase("C.I. : " , letraTabla));
            celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2.HorizontalAlignment = Element.ALIGN_LEFT;
            tcab.AddCell(celd2);

            PdfPCell celd2a = new PdfPCell(new Phrase(txtCedula.Text, letravalor));
            celd2a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2a.HorizontalAlignment = Element.ALIGN_LEFT;
            tcab.AddCell(celd2a);

            PdfPCell celd2b = new PdfPCell(new Phrase( lblEdadSocio.Text, letraTabla));
            celd2b.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd2b.HorizontalAlignment = Element.ALIGN_LEFT;
            tcab.AddCell(celd2b);

            PdfPCell celd3 = new PdfPCell(new Phrase("Suc-Agencia : " , letraTabla));
            celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd3.HorizontalAlignment = Element.ALIGN_LEFT;
            tcab.AddCell(celd3);

            PdfPCell celd3a = new PdfPCell(new Phrase(txtNomSucursal.Text + " - " + txtNomAgencia.Text, letravalor));
            celd3a.BorderColor = iTextSharp.text.BaseColor.WHITE;
            celd3a.HorizontalAlignment = Element.ALIGN_LEFT;
            celd3a.Colspan = 2;
            tcab.AddCell(celd3a);

            PdfPCell celdaVacia0 = new PdfPCell((tcab));
            celdaVacia0.BorderColor = new BaseColor(69, 170, 242);
            celdaVacia0.HorizontalAlignment = Element.ALIGN_CENTER;
            celdaVacia0.BorderWidth = 1f;
            celdaVacia0.Padding = 1;
            celdaVacia0.PaddingTop = 1;
            celdaVacia0.HorizontalAlignment = Element.ALIGN_CENTER;
            tRecuadro2.AddCell(celdaVacia0);

            Doc.Add(tRecuadro2);

            //Cuentas de ahorros
            
            if (dsiniestro.Tables[0].Rows.Count > 0)
            {

                PdfPCell celTit1 = new PdfPCell(new Phrase("\n\nCuentas de Ahorros del Socio", letraTabla));
                celTit1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celTit1.HorizontalAlignment = Element.ALIGN_LEFT;
                celTit1.Colspan = 6;
                tTitCert.AddCell(celTit1);

                PdfPCell celTitCert = new PdfPCell(new Phrase("Producto", LetSubCabeceras1));
                celTitCert.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celTitCert.BackgroundColor = new BaseColor(69, 170, 242);
                celTitCert.HorizontalAlignment = Element.ALIGN_CENTER;
                tTitCert.AddCell(celTitCert);

                //PdfPCell celCuentaCer = new PdfPCell(new Phrase("Moneda", LetSubCabeceras1));
                //celCuentaCer.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                //celCuentaCer.HorizontalAlignment = Element.ALIGN_CENTER;
                //celCuentaCer.BackgroundColor = new BaseColor(69, 170, 242);
                //tTitCert.AddCell(celCuentaCer);

                PdfPCell celTitCert1 = new PdfPCell(new Phrase("Cuenta", LetSubCabeceras1));
                celTitCert1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celTitCert1.HorizontalAlignment = Element.ALIGN_CENTER;
                celTitCert1.BackgroundColor = new BaseColor(69, 170, 242);
                tTitCert.AddCell(celTitCert1);

                PdfPCell celTitCert2 = new PdfPCell(new Phrase("Saldo Total", LetSubCabeceras1));
                celTitCert2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celTitCert2.HorizontalAlignment = Element.ALIGN_CENTER;
                celTitCert2.BackgroundColor = new BaseColor(69, 170, 242);
                tTitCert.AddCell(celTitCert2);

                PdfPCell celTitCert3 = new PdfPCell(new Phrase("Saldo Disp.", LetSubCabeceras1));
                celTitCert3.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celTitCert3.HorizontalAlignment = Element.ALIGN_CENTER;
                celTitCert3.BackgroundColor = new BaseColor(69, 170, 242);
                tTitCert.AddCell(celTitCert3);

                //PdfPCell celTitCert4 = new PdfPCell(new Phrase("Saldo Bloq.", LetSubCabeceras1));
                //celTitCert4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                //celTitCert4.HorizontalAlignment = Element.ALIGN_CENTER;
                //celTitCert4.BackgroundColor = new BaseColor(69, 170, 242);
                //tTitCert.AddCell(celTitCert4);

                PdfPCell celTitCert5 = new PdfPCell(new Phrase("Saldo Promedio", LetSubCabeceras1));
                celTitCert5.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celTitCert5.HorizontalAlignment = Element.ALIGN_CENTER;
                celTitCert5.BackgroundColor = new BaseColor(69, 170, 242);
                tTitCert.AddCell(celTitCert5);

                PdfPCell celTitCert6 = new PdfPCell(new Phrase("Fecha Apertura", LetSubCabeceras1));
                celTitCert6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celTitCert6.HorizontalAlignment = Element.ALIGN_CENTER;
                celTitCert6.BackgroundColor = new BaseColor(69, 170, 242);
                tTitCert.AddCell(celTitCert6);


                for (int i = 0; i < dsiniestro.Tables[0].Rows.Count; i++)
                {

                    PdfPCell celDetCert = new PdfPCell(new Phrase(dsiniestro.Tables[0].Rows[i]["DESCRIPCION"].ToString(), Letdatos));
                    celDetCert.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celDetCert.HorizontalAlignment = Element.ALIGN_LEFT;
                    tTitCert.AddCell(celDetCert);

                    //PdfPCell celDetCertCta = new PdfPCell(new Phrase(dsiniestro.Tables[0].Rows[i]["DESCRIPCION_MONEDA"].ToString(), Letdatos));
                    //celDetCertCta.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    //celDetCertCta.HorizontalAlignment = Element.ALIGN_LEFT;
                    //tTitCert.AddCell(celDetCertCta);

                    PdfPCell celDetCert1 = new PdfPCell(new Phrase(dsiniestro.Tables[0].Rows[i]["CUEN_NUMERO_CUENTA"].ToString(), Letdatos));
                    celDetCert1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celDetCert1.HorizontalAlignment = Element.ALIGN_CENTER;
                    tTitCert.AddCell(celDetCert1);

                    PdfPCell celDetCert2 = new PdfPCell(new Phrase(Convert.ToDecimal(dsiniestro.Tables[0].Rows[0]["CUEN_SALDO_TOTAL"].ToString()).ToString("#####0.00"), Letdatos));
                    celDetCert2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celDetCert2.HorizontalAlignment = Element.ALIGN_CENTER;
                    tTitCert.AddCell(celDetCert2);

                    PdfPCell celDetCert3 = new PdfPCell(new Phrase(Convert.ToDecimal(dsiniestro.Tables[0].Rows[i]["CUEN_SALDO_DISP"].ToString()).ToString("#####0.00"), Letdatos));
                    celDetCert3.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celDetCert3.HorizontalAlignment = Element.ALIGN_CENTER;
                    tTitCert.AddCell(celDetCert3);

                    //PdfPCell celDetCert4 = new PdfPCell(new Phrase(Convert.ToDecimal(dsiniestro.Tables[0].Rows[i]["CUEN_SALDO_BLOQUEADO"].ToString()).ToString("###.###,##"), Letdatos));
                    //celDetCert4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    //celDetCert4.HorizontalAlignment = Element.ALIGN_CENTER;
                    //tTitCert.AddCell(celDetCert4);
                    try
                    {
                        PdfPCell celDetCert5 = new PdfPCell(new Phrase(Convert.ToDecimal(dsiniestro.Tables[0].Rows[i]["SALDOPROM90"].ToString()).ToString("#####0.00"), Letdatos));
                        celDetCert5.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celDetCert5.HorizontalAlignment = Element.ALIGN_CENTER;
                        tTitCert.AddCell(celDetCert5);
                    }
                    catch { }

                    PdfPCell celDetCert6 = new PdfPCell(new Phrase(Convert.ToDateTime(dsiniestro.Tables[0].Rows[i]["FECHA_APERTURA"].ToString()).ToShortDateString(), Letdatos));
                    celDetCert6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celDetCert6.HorizontalAlignment = Element.ALIGN_CENTER;
                    tTitCert.AddCell(celDetCert6);
                }
                Doc.Add(tTitCert);
            }

            //Creditos concedidos a un socio
            PdfPTable tEstEco = new PdfPTable(13);
            tEstEco.WidthPercentage = 100;
            tEstEco.TotalWidth = page.Width - 90;
            tEstEco.HorizontalAlignment = 0;
            float[] widthstEstEco = new float[] { .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f };
            tEstEco.SetWidths(widthstEstEco);

            if (dsiniestro.Tables[1].Rows.Count > 0)
            {
                PdfPCell celECTit1 = new PdfPCell(new Phrase("\n\nCréditos Concedidos al Socio", letraTabla));
                celECTit1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celECTit1.HorizontalAlignment = Element.ALIGN_LEFT;
                celECTit1.Colspan = 13;
                tEstEco.AddCell(celECTit1);

                PdfPCell celEC = new PdfPCell(new Phrase("Producto", LetSubCabeceras1));
                celEC.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celEC.BackgroundColor = new BaseColor(69, 170, 242);
                celEC.HorizontalAlignment = Element.ALIGN_CENTER;
                tEstEco.AddCell(celEC);

                PdfPCell celEC1 = new PdfPCell(new Phrase("# Cred.", LetSubCabeceras1));
                celEC1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celEC1.HorizontalAlignment = Element.ALIGN_CENTER;
                celEC1.BackgroundColor = new BaseColor(69, 170, 242);
                tEstEco.AddCell(celEC1);

                PdfPCell celEC2 = new PdfPCell(new Phrase("Fec.Cred", LetSubCabeceras1));
                celEC2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celEC2.HorizontalAlignment = Element.ALIGN_CENTER;
                celEC2.BackgroundColor = new BaseColor(69, 170, 242);
                tEstEco.AddCell(celEC2);

                PdfPCell celEC3 = new PdfPCell(new Phrase("Val.Cred", LetSubCabeceras1));
                celEC3.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celEC3.HorizontalAlignment = Element.ALIGN_CENTER;
                celEC3.BackgroundColor = new BaseColor(69, 170, 242);
                tEstEco.AddCell(celEC3);

                PdfPCell celEC4 = new PdfPCell(new Phrase("Días Mora", LetSubCabeceras1));
                celEC4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celEC4.HorizontalAlignment = Element.ALIGN_CENTER;
                celEC4.BackgroundColor = new BaseColor(69, 170, 242);
                tEstEco.AddCell(celEC4);

                PdfPCell celEC5 = new PdfPCell(new Phrase("Est.Cred.", LetSubCabeceras1));
                celEC5.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celEC5.HorizontalAlignment = Element.ALIGN_CENTER;
                celEC5.BackgroundColor = new BaseColor(69, 170, 242);
                tEstEco.AddCell(celEC5);

                PdfPCell celEC6 = new PdfPCell(new Phrase("# Cuot", LetSubCabeceras1));
                celEC6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celEC6.HorizontalAlignment = Element.ALIGN_CENTER;
                celEC6.BackgroundColor = new BaseColor(69, 170, 242);
                tEstEco.AddCell(celEC6);

                PdfPCell celEC7 = new PdfPCell(new Phrase("Tasa Interes", LetSubCabeceras1));
                celEC7.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celEC7.HorizontalAlignment = Element.ALIGN_CENTER;
                celEC7.BackgroundColor = new BaseColor(69, 170, 242);
                tEstEco.AddCell(celEC7);

                PdfPCell celEC8 = new PdfPCell(new Phrase("Jud.", LetSubCabeceras1));
                celEC8.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celEC8.HorizontalAlignment = Element.ALIGN_CENTER;
                celEC8.BackgroundColor = new BaseColor(69, 170, 242);
                tEstEco.AddCell(celEC8);

                PdfPCell celEC9 = new PdfPCell(new Phrase("Costo Jud.", LetSubCabeceras1));
                celEC9.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celEC9.HorizontalAlignment = Element.ALIGN_CENTER;
                celEC9.BackgroundColor = new BaseColor(69, 170, 242);
                tEstEco.AddCell(celEC9);

                PdfPCell celEC10 = new PdfPCell(new Phrase("Notif.", LetSubCabeceras1));
                celEC10.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celEC10.HorizontalAlignment = Element.ALIGN_CENTER;
                celEC10.BackgroundColor = new BaseColor(69, 170, 242);
                tEstEco.AddCell(celEC10);

                PdfPCell celEC11 = new PdfPCell(new Phrase("Gest. Cob.", LetSubCabeceras1));
                celEC11.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celEC11.HorizontalAlignment = Element.ALIGN_CENTER;
                celEC11.BackgroundColor = new BaseColor(69, 170, 242);
                tEstEco.AddCell(celEC11);

                PdfPCell celEC12 = new PdfPCell(new Phrase("Capital x Pagar", LetSubCabeceras1));
                celEC12.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celEC12.HorizontalAlignment = Element.ALIGN_CENTER;
                celEC12.BackgroundColor = new BaseColor(69, 170, 242);
                tEstEco.AddCell(celEC12);


                for (int i = 0; i < dsiniestro.Tables[1].Rows.Count; i++)
                {
                    PdfPCell celDEC = new PdfPCell(new Phrase(dsiniestro.Tables[1].Rows[i]["DESCRIPCION"].ToString(), Letdatos));
                    celDEC.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celDEC.HorizontalAlignment = Element.ALIGN_LEFT;
                    tEstEco.AddCell(celDEC);

                    PdfPCell celDEC1 = new PdfPCell(new Phrase(dsiniestro.Tables[1].Rows[i]["NUMERO_CREDITO"].ToString(), Letdatos));
                    celDEC1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celDEC1.HorizontalAlignment = Element.ALIGN_LEFT;
                    tEstEco.AddCell(celDEC1);

                    PdfPCell celDEC2 = new PdfPCell(new Phrase(Convert.ToDateTime(dsiniestro.Tables[1].Rows[i]["FECHA_CREDITO"].ToString()).ToShortDateString(), Letdatos));
                    celDEC2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celDEC2.HorizontalAlignment = Element.ALIGN_CENTER;
                    tEstEco.AddCell(celDEC2);

                    PdfPCell celDEC3 = new PdfPCell(new Phrase(Convert.ToDecimal(dsiniestro.Tables[1].Rows[0]["MONTO_REAL"].ToString()).ToString("###.###,##"), Letdatos));
                    celDEC3.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celDEC3.HorizontalAlignment = Element.ALIGN_CENTER;
                    tEstEco.AddCell(celDEC3);

                    PdfPCell celDEC4 = new PdfPCell(new Phrase(dsiniestro.Tables[1].Rows[i]["TOT_DIAS_MORA"].ToString(), Letdatos));
                    celDEC4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celDEC4.HorizontalAlignment = Element.ALIGN_CENTER;
                    tEstEco.AddCell(celDEC4);

                    PdfPCell celDEC5 = new PdfPCell(new Phrase(dsiniestro.Tables[1].Rows[i]["ESTADO_CRED"].ToString(), Letdatos));
                    celDEC5.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celDEC5.HorizontalAlignment = Element.ALIGN_CENTER;
                    tEstEco.AddCell(celDEC5);

                    PdfPCell celDEC6 = new PdfPCell(new Phrase(dsiniestro.Tables[1].Rows[i]["NUM_CUOTAS"].ToString(), Letdatos));
                    celDEC6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celDEC6.HorizontalAlignment = Element.ALIGN_CENTER;
                    tEstEco.AddCell(celDEC6);

                    PdfPCell celDEC7 = new PdfPCell(new Phrase(Convert.ToDecimal(dsiniestro.Tables[1].Rows[i]["TASA_INTERES"].ToString()).ToString("#####0.00"), Letdatos));
                    celDEC7.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celDEC7.HorizontalAlignment = Element.ALIGN_CENTER;
                    tEstEco.AddCell(celDEC7);

                    PdfPCell celDEC8 = new PdfPCell(new Phrase(dsiniestro.Tables[1].Rows[i]["JUDICIAL"].ToString(), Letdatos));
                    celDEC8.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celDEC8.HorizontalAlignment = Element.ALIGN_CENTER;
                    tEstEco.AddCell(celDEC8);

                    PdfPCell celDEC9 = new PdfPCell(new Phrase(Convert.ToDecimal(dsiniestro.Tables[1].Rows[i]["COSTO_JUDICIAL"].ToString()).ToString("###,##0.00"), Letdatos));
                    celDEC9.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celDEC9.HorizontalAlignment = Element.ALIGN_CENTER;
                    tEstEco.AddCell(celDEC9);

                    PdfPCell celDEC10 = new PdfPCell(new Phrase(Convert.ToDecimal(dsiniestro.Tables[1].Rows[i]["NOTIFICACIONES"].ToString()).ToString("###,##0.00"), Letdatos));
                    celDEC10.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celDEC10.HorizontalAlignment = Element.ALIGN_CENTER;
                    tEstEco.AddCell(celDEC10);

                    PdfPCell celDEC11 = new PdfPCell(new Phrase(Convert.ToDecimal(dsiniestro.Tables[1].Rows[i]["GESTION_COBRO"].ToString()).ToString("###,##0.00"), Letdatos));
                    celDEC11.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celDEC11.HorizontalAlignment = Element.ALIGN_CENTER;
                    tEstEco.AddCell(celDEC11);

                    PdfPCell celDEC12 = new PdfPCell(new Phrase(Convert.ToDecimal(dsiniestro.Tables[1].Rows[i]["CAPITAL_PORPAG"].ToString()).ToString("###,##0.00"), Letdatos));
                    celDEC12.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celDEC12.HorizontalAlignment = Element.ALIGN_CENTER;
                    tEstEco.AddCell(celDEC12);

                }
                Doc.Add(tEstEco);
            }

            //Inversiones
            PdfPTable tEstEco1 = new PdfPTable(7);
            tEstEco1.WidthPercentage = 100;
            tEstEco1.TotalWidth = page.Width - 90;
            tEstEco1.HorizontalAlignment = 0;
            float[] widthstEstEco1 = new float[] { .2f, .2f, .2f, .2f, .2f, .2f, .2f };
            tEstEco1.SetWidths(widthstEstEco1);

            if (dsiniestro.Tables[2].Rows.Count > 0)
            {
                PdfPCell celECTit2 = new PdfPCell(new Phrase("\n\nInversiones", letraTabla));
                celECTit2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celECTit2.HorizontalAlignment = Element.ALIGN_LEFT;
                celECTit2.Colspan = 7;
                tEstEco1.AddCell(celECTit2);

                PdfPCell celECI = new PdfPCell(new Phrase("Cod. Cerdept", LetSubCabeceras1));
                celECI.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celECI.BackgroundColor = new BaseColor(69, 170, 242);
                celECI.HorizontalAlignment = Element.ALIGN_CENTER;
                tEstEco1.AddCell(celECI);

                PdfPCell celEC1I = new PdfPCell(new Phrase("Capital", LetSubCabeceras1));
                celEC1I.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celEC1I.HorizontalAlignment = Element.ALIGN_CENTER;
                celEC1I.BackgroundColor = new BaseColor(69, 170, 242);
                tEstEco1.AddCell(celEC1I);

                PdfPCell celEC2I = new PdfPCell(new Phrase("Interés", LetSubCabeceras1));
                celEC2I.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celEC2I.HorizontalAlignment = Element.ALIGN_CENTER;
                celEC2I.BackgroundColor = new BaseColor(69, 170, 242);
                tEstEco1.AddCell(celEC2I);

                PdfPCell celEC3I = new PdfPCell(new Phrase("Plazo Días", LetSubCabeceras1));
                celEC3I.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celEC3I.HorizontalAlignment = Element.ALIGN_CENTER;
                celEC3I.BackgroundColor = new BaseColor(69, 170, 242);
                tEstEco1.AddCell(celEC3I);

                PdfPCell celEC4I = new PdfPCell(new Phrase("Total", LetSubCabeceras1));
                celEC4I.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celEC4I.HorizontalAlignment = Element.ALIGN_CENTER;
                celEC4I.BackgroundColor = new BaseColor(69, 170, 242);
                tEstEco1.AddCell(celEC4I);

                PdfPCell celEC5I = new PdfPCell(new Phrase("Fec. Capta.", LetSubCabeceras1));
                celEC5I.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celEC5I.HorizontalAlignment = Element.ALIGN_CENTER;
                celEC5I.BackgroundColor = new BaseColor(69, 170, 242);
                tEstEco1.AddCell(celEC5I);

                PdfPCell celEC6I = new PdfPCell(new Phrase("Fec. Venc.", LetSubCabeceras1));
                celEC6I.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celEC6I.HorizontalAlignment = Element.ALIGN_CENTER;
                celEC6I.BackgroundColor = new BaseColor(69, 170, 242);
                tEstEco1.AddCell(celEC6I);


                for (int i = 0; i < dsiniestro.Tables[2].Rows.Count; i++)
                {
                    PdfPCell celDECI = new PdfPCell(new Phrase(dsiniestro.Tables[2].Rows[i]["CODIGO_PLAZO"].ToString(), Letdatos));
                    celDECI.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celDECI.HorizontalAlignment = Element.ALIGN_LEFT;
                    tEstEco1.AddCell(celDECI);

                    PdfPCell celDEC1I = new PdfPCell(new Phrase(Convert.ToDecimal(dsiniestro.Tables[2].Rows[i]["CAPITAL"].ToString()).ToString("###.###.##"), Letdatos));
                    celDEC1I.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celDEC1I.HorizontalAlignment = Element.ALIGN_LEFT;
                    tEstEco1.AddCell(celDEC1I);

                    PdfPCell celDEC2I = new PdfPCell(new Phrase(Convert.ToDecimal(dsiniestro.Tables[2].Rows[i]["INTERES"].ToString()).ToString("###.###.##"), Letdatos));
                    celDEC2I.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celDEC2I.HorizontalAlignment = Element.ALIGN_CENTER;
                    tEstEco1.AddCell(celDEC2I);

                    PdfPCell celDEC3I = new PdfPCell(new Phrase(dsiniestro.Tables[2].Rows[0]["DIASPLAZO"].ToString(), Letdatos));
                    celDEC3I.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celDEC3I.HorizontalAlignment = Element.ALIGN_CENTER;
                    tEstEco1.AddCell(celDEC3I);

                    PdfPCell celDEC4I = new PdfPCell(new Phrase(Convert.ToDecimal(dsiniestro.Tables[2].Rows[i]["TOTAL"].ToString()).ToString("###.###.##"), Letdatos));
                    celDEC4I.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celDEC4I.HorizontalAlignment = Element.ALIGN_CENTER;
                    tEstEco1.AddCell(celDEC4I);

                    PdfPCell celDEC5I = new PdfPCell(new Phrase(Convert.ToDateTime(dsiniestro.Tables[2].Rows[i]["FECHA_CAPTACION"].ToString()).ToShortDateString(), Letdatos));
                    celDEC5I.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celDEC5I.HorizontalAlignment = Element.ALIGN_CENTER;
                    tEstEco1.AddCell(celDEC5I);

                    PdfPCell celDEC6I = new PdfPCell(new Phrase(Convert.ToDateTime(dsiniestro.Tables[2].Rows[i]["FECHA_VENCIMIENTO"].ToString()).ToShortDateString(), Letdatos));
                    celDEC6I.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celDEC6I.HorizontalAlignment = Element.ALIGN_CENTER;
                    tEstEco1.AddCell(celDEC6I);

                }
                Doc.Add(tEstEco1);
            }

            //GARANTIAS DEL SOCIO
            PdfPTable tEstEco2 = new PdfPTable(10);
            tEstEco2.WidthPercentage = 100;
            tEstEco2.TotalWidth = page.Width - 90;
            tEstEco2.HorizontalAlignment = 0;
            float[] widthstEstEco2 = new float[] { .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f };
            tEstEco2.SetWidths(widthstEstEco2);

            if (dsiniestro.Tables[3].Rows.Count > 0)
            {
                PdfPCell celECTit3 = new PdfPCell(new Phrase("\n\nGarantias", letraTabla));
                celECTit3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celECTit3.HorizontalAlignment = Element.ALIGN_LEFT;
                celECTit3.Colspan = 10;
                tEstEco2.AddCell(celECTit3);

                PdfPCell celECG = new PdfPCell(new Phrase("# Crédito", LetSubCabeceras1));
                celECG.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celECG.BackgroundColor = new BaseColor(69, 170, 242);
                celECG.HorizontalAlignment = Element.ALIGN_CENTER;
                tEstEco2.AddCell(celECG);

                PdfPCell celEC1G = new PdfPCell(new Phrase("Fecha Cred.", LetSubCabeceras1));
                celEC1G.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celEC1G.HorizontalAlignment = Element.ALIGN_CENTER;
                celEC1G.BackgroundColor = new BaseColor(69, 170, 242);
                tEstEco2.AddCell(celEC1G);

                PdfPCell celEC2G = new PdfPCell(new Phrase("Deudor", LetSubCabeceras1));
                celEC2G.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celEC2G.HorizontalAlignment = Element.ALIGN_CENTER;
                celEC2G.BackgroundColor = new BaseColor(69, 170, 242);
                tEstEco2.AddCell(celEC2G);

                PdfPCell celEC3G = new PdfPCell(new Phrase("Monto Cred.", LetSubCabeceras1));
                celEC3G.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celEC3G.HorizontalAlignment = Element.ALIGN_CENTER;
                celEC3G.BackgroundColor = new BaseColor(69, 170, 242);
                tEstEco2.AddCell(celEC3G);

                PdfPCell celEC4G = new PdfPCell(new Phrase("Capital Pag.", LetSubCabeceras1));
                celEC4G.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celEC4G.HorizontalAlignment = Element.ALIGN_CENTER;
                celEC4G.BackgroundColor = new BaseColor(69, 170, 242);
                tEstEco2.AddCell(celEC4G);

                PdfPCell celEC5G = new PdfPCell(new Phrase("Capital Pend.", LetSubCabeceras1));
                celEC5G.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celEC5G.HorizontalAlignment = Element.ALIGN_CENTER;
                celEC5G.BackgroundColor = new BaseColor(69, 170, 242);
                tEstEco2.AddCell(celEC5G);

                PdfPCell celEC6G = new PdfPCell(new Phrase("Fec.Prim.Cuota", LetSubCabeceras1));
                celEC6G.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celEC6G.HorizontalAlignment = Element.ALIGN_CENTER;
                celEC6G.BackgroundColor = new BaseColor(69, 170, 242);
                tEstEco2.AddCell(celEC6G);

                PdfPCell celEC7G = new PdfPCell(new Phrase("Dias Mora", LetSubCabeceras1));
                celEC7G.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celEC7G.HorizontalAlignment = Element.ALIGN_CENTER;
                celEC7G.BackgroundColor = new BaseColor(69, 170, 242);
                tEstEco2.AddCell(celEC7G);

                PdfPCell celEC8G = new PdfPCell(new Phrase("Mora", LetSubCabeceras1));
                celEC8G.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celEC8G.HorizontalAlignment = Element.ALIGN_CENTER;
                celEC8G.BackgroundColor = new BaseColor(69, 170, 242);
                tEstEco2.AddCell(celEC8G);

                PdfPCell celEC9G = new PdfPCell(new Phrase("Est.Cred.", LetSubCabeceras1));
                celEC9G.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celEC9G.HorizontalAlignment = Element.ALIGN_CENTER;
                celEC9G.BackgroundColor = new BaseColor(69, 170, 242);
                tEstEco2.AddCell(celEC9G);


                for (int i = 0; i < dsiniestro.Tables[3].Rows.Count; i++)
                {
                    PdfPCell celDECG = new PdfPCell(new Phrase(dsiniestro.Tables[3].Rows[i]["NUMERO_CREDITO"].ToString(), Letdatos));
                    celDECG.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celDECG.HorizontalAlignment = Element.ALIGN_LEFT;
                    tEstEco2.AddCell(celDECG);

                    PdfPCell celDEC1G = new PdfPCell(new Phrase(Convert.ToDateTime(dsiniestro.Tables[3].Rows[i]["FECHA_CREDITO"].ToString()).ToShortDateString(), Letdatos));
                    celDEC1G.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celDEC1G.HorizontalAlignment = Element.ALIGN_LEFT;
                    tEstEco2.AddCell(celDEC1G);

                    PdfPCell celDEC2G = new PdfPCell(new Phrase(dsiniestro.Tables[3].Rows[i]["CODIGO_SOCIO_DEUDOR"].ToString(), Letdatos));
                    celDEC2G.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celDEC2G.HorizontalAlignment = Element.ALIGN_CENTER;
                    tEstEco2.AddCell(celDEC2G);

                    PdfPCell celDEC3G = new PdfPCell(new Phrase(Convert.ToDecimal(dsiniestro.Tables[3].Rows[0]["MONTO_REAL"].ToString()).ToString("###.###.##"), Letdatos));
                    celDEC3G.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celDEC3G.HorizontalAlignment = Element.ALIGN_CENTER;
                    tEstEco2.AddCell(celDEC3G);

                    PdfPCell celDEC4G = new PdfPCell(new Phrase(Convert.ToDecimal(dsiniestro.Tables[3].Rows[i]["CAPITAL_PAGADO"].ToString()).ToString("###.###.##"), Letdatos));
                    celDEC4G.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celDEC4G.HorizontalAlignment = Element.ALIGN_CENTER;
                    tEstEco2.AddCell(celDEC4G);

                    PdfPCell celDEC5G = new PdfPCell(new Phrase(Convert.ToDecimal(dsiniestro.Tables[3].Rows[i]["SALDO_CAPITAL"].ToString()).ToString("###.###.##"), Letdatos));
                    celDEC5G.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celDEC5G.HorizontalAlignment = Element.ALIGN_CENTER;
                    tEstEco2.AddCell(celDEC5G);

                    PdfPCell celDEC6G = new PdfPCell(new Phrase(Convert.ToDateTime(dsiniestro.Tables[3].Rows[i]["FECHA_PRIMERA_CUOTA"].ToString()).ToShortDateString(), Letdatos));
                    celDEC6G.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celDEC6G.HorizontalAlignment = Element.ALIGN_CENTER;
                    tEstEco2.AddCell(celDEC6G);

                    PdfPCell celDEC7G = new PdfPCell(new Phrase(dsiniestro.Tables[3].Rows[i]["DIAS_MORA"].ToString(), Letdatos));
                    celDEC7G.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celDEC7G.HorizontalAlignment = Element.ALIGN_CENTER;
                    tEstEco2.AddCell(celDEC7G);

                    PdfPCell celDEC8G = new PdfPCell(new Phrase(dsiniestro.Tables[3].Rows[i]["MORA"].ToString(), Letdatos));
                    celDEC8G.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celDEC8G.HorizontalAlignment = Element.ALIGN_CENTER;
                    tEstEco2.AddCell(celDEC8G);

                    PdfPCell celDEC9G = new PdfPCell(new Phrase(dsiniestro.Tables[3].Rows[i]["ESTADO_CRED"].ToString(), Letdatos));
                    celDEC9G.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celDEC9G.HorizontalAlignment = Element.ALIGN_CENTER;
                    tEstEco2.AddCell(celDEC9G);

                }
                Doc.Add(tEstEco2);
            }

            //Ahorro Smart
            PdfPTable tEstEco3 = new PdfPTable(8);
            tEstEco3.WidthPercentage = 100;
            tEstEco3.TotalWidth = page.Width - 90;
            tEstEco3.HorizontalAlignment = 0;
            float[] widthstEstEco3 = new float[] { .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f };
            tEstEco3.SetWidths(widthstEstEco3);

            if (dsiniestro.Tables[4].Rows.Count > 0)
            {
                PdfPCell celECTit4 = new PdfPCell(new Phrase("\n\nAhorro Smart", letraTabla));
                celECTit4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celECTit4.HorizontalAlignment = Element.ALIGN_LEFT;
                celECTit4.Colspan = 8;
                tEstEco3.AddCell(celECTit4);

                PdfPCell celECS = new PdfPCell(new Phrase("Código", LetSubCabeceras1));
                celECS.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celECS.BackgroundColor = new BaseColor(69, 170, 242);
                celECS.HorizontalAlignment = Element.ALIGN_CENTER;
                tEstEco3.AddCell(celECS);

                PdfPCell celEC1S = new PdfPCell(new Phrase("Capital", LetSubCabeceras1));
                celEC1S.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celEC1S.HorizontalAlignment = Element.ALIGN_CENTER;
                celEC1S.BackgroundColor = new BaseColor(69, 170, 242);
                tEstEco3.AddCell(celEC1S);

                PdfPCell celEC2S = new PdfPCell(new Phrase("Tasa Interés", LetSubCabeceras1));
                celEC2S.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celEC2S.HorizontalAlignment = Element.ALIGN_CENTER;
                celEC2S.BackgroundColor = new BaseColor(69, 170, 242);
                tEstEco3.AddCell(celEC2S);

                PdfPCell celEC3S = new PdfPCell(new Phrase("Interés al Día", LetSubCabeceras1));
                celEC3S.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celEC3S.HorizontalAlignment = Element.ALIGN_CENTER;
                celEC3S.BackgroundColor = new BaseColor(69, 170, 242);
                tEstEco3.AddCell(celEC3S);

                PdfPCell celEC4S = new PdfPCell(new Phrase("Interés Por Ganar", LetSubCabeceras1));
                celEC4S.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celEC4S.HorizontalAlignment = Element.ALIGN_CENTER;
                celEC4S.BackgroundColor = new BaseColor(69, 170, 242);
                tEstEco3.AddCell(celEC4S);

                PdfPCell celEC5S = new PdfPCell(new Phrase("Días Plazo", LetSubCabeceras1));
                celEC5S.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celEC5S.HorizontalAlignment = Element.ALIGN_CENTER;
                celEC5S.BackgroundColor = new BaseColor(69, 170, 242);
                tEstEco3.AddCell(celEC5S);

                PdfPCell celEC6S = new PdfPCell(new Phrase("Total", LetSubCabeceras1));
                celEC6S.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celEC6S.HorizontalAlignment = Element.ALIGN_CENTER;
                celEC6S.BackgroundColor = new BaseColor(69, 170, 242);
                tEstEco3.AddCell(celEC6S);

                PdfPCell celEC7S = new PdfPCell(new Phrase("Fec.Vencimiento", LetSubCabeceras1));
                celEC7S.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celEC7S.HorizontalAlignment = Element.ALIGN_CENTER;
                celEC7S.BackgroundColor = new BaseColor(69, 170, 242);
                tEstEco3.AddCell(celEC7S);

                for (int i = 0; i < dsiniestro.Tables[4].Rows.Count; i++)
                {
                    PdfPCell celDECS = new PdfPCell(new Phrase(dsiniestro.Tables[4].Rows[i]["CODIGO_AHORRO_MOVIL"].ToString(), Letdatos));
                    celDECS.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celDECS.HorizontalAlignment = Element.ALIGN_CENTER;
                    tEstEco3.AddCell(celDECS);

                    PdfPCell celDEC1S = new PdfPCell(new Phrase(Convert.ToDecimal(dsiniestro.Tables[4].Rows[0]["CAPITAL"].ToString()).ToString("###.###.##"), Letdatos));
                    celDEC1S.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celDEC1S.HorizontalAlignment = Element.ALIGN_CENTER;
                    tEstEco3.AddCell(celDEC1S);

                    PdfPCell celDEC2S = new PdfPCell(new Phrase(dsiniestro.Tables[4].Rows[i]["TASA_INTERES"].ToString(), Letdatos));
                    celDEC2S.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celDEC2S.HorizontalAlignment = Element.ALIGN_CENTER;
                    tEstEco3.AddCell(celDEC2S);

                    PdfPCell celDEC3S = new PdfPCell(new Phrase(dsiniestro.Tables[4].Rows[i]["INTERES"].ToString(), Letdatos));
                    celDEC3S.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celDEC3S.HorizontalAlignment = Element.ALIGN_CENTER;
                    tEstEco3.AddCell(celDEC3S);

                    PdfPCell celDEC4S = new PdfPCell(new Phrase(dsiniestro.Tables[4].Rows[i]["interes_por_ganar"].ToString(), Letdatos));
                    celDEC4S.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celDEC4S.HorizontalAlignment = Element.ALIGN_CENTER;
                    tEstEco3.AddCell(celDEC4S);

                    PdfPCell celDEC5S = new PdfPCell(new Phrase(dsiniestro.Tables[4].Rows[i]["DIAS_PLAZO"].ToString(), Letdatos));
                    celDEC5S.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celDEC5S.HorizontalAlignment = Element.ALIGN_CENTER;
                    tEstEco3.AddCell(celDEC5S);

                    PdfPCell celDEC6S = new PdfPCell(new Phrase(Convert.ToDecimal(dsiniestro.Tables[4].Rows[0]["TOTAL"].ToString()).ToString("###.###.##"), Letdatos));
                    celDEC6S.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celDEC6S.HorizontalAlignment = Element.ALIGN_CENTER;
                    tEstEco3.AddCell(celDEC6S);

                    PdfPCell celDEC7S = new PdfPCell(new Phrase(Convert.ToDateTime(dsiniestro.Tables[4].Rows[i]["FECHA_VENCIMIENTO"].ToString()).ToShortDateString(), Letdatos));
                    celDEC7S.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celDEC7S.HorizontalAlignment = Element.ALIGN_CENTER;
                    tEstEco3.AddCell(celDEC7S);

                }
                Doc.Add(tEstEco3);
            }

            #region Movimientos del socio 3 ultimos meses
           // Doc.NewPage();
            try
            {
                Font letravalor2 = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);
                Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD);
                Font letraDetalle = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);




                string sProductoAho = "", sProductoCert = "", sCtaAho = "", sCtaCert = "", sFechaIniTitCert="";

                DataSet dtAho = null;
                
                for (int i = 0; i < dsiniestro.Tables[0].Rows.Count; i++)
                {
                    PdfPTable tTitulos = new PdfPTable(4);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
                    tTitulos.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
                    tTitulos.HorizontalAlignment = 0;
                    float[] widthstTitulos = new float[] { .08f, .2f, .1f, .1f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
                    tTitulos.SetWidths(widthstTitulos);                            //Agregamos los anchos a nuestra tabla
                    tTitulos.SpacingBefore = 5f;
                    tTitulos.SpacingAfter = 5f;

                    PdfPTable tcabest = new PdfPTable(4);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
                    tcabest.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
                    tcabest.HorizontalAlignment = 0;
                    float[] widthstcabest = new float[] { .08f, .2f, .1f, .1f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
                    tcabest.SetWidths(widthstcabest);                            //Agregamos los anchos a nuestra tabla
                    tcabest.SpacingBefore = 05f;
                    //tfinf.SpacingAfter = 30f;

                    PdfPTable tcab1 = new PdfPTable(6);                 //Declaramos el objeto PdfPTable y especificamos el ancho de las columas a utilizar
                    tcab1.WidthPercentage = 100;                         //Le damos un tamaño a la tabla, esta tomara en porcierto el ancho que ucupara
                    tcab1.HorizontalAlignment = 0;
                    float[] widthstcab1 = new float[] { .08f, .08f, .08f, .08f, .08f, .08f };     //Declaramos un array con los tamaños de nuestras columnas deben de coincidir con el tamaño de columnas
                    tcab1.SetWidths(widthstcab1);                            //Agregamos los anchos a nuestra tabla
                    tcab1.SpacingBefore = 05f;
                    tcab1.SpacingAfter = 03f;

                    PdfPTable tCabCal = new PdfPTable(7);
                    tCabCal.WidthPercentage = 100;
                    tCabCal.TotalWidth = page.Width - 90;
                    //   tCabCal.LockedWidth = true;
                    tCabCal.HorizontalAlignment = 0;
                    float[] widthsa = new float[] { .05f, .08f, .1f, .3f, .1f, .09f, .1f };
                    tCabCal.SetWidths(widthsa);

                    PdfPTable tRecuadro = new PdfPTable(2);
                    tRecuadro.WidthPercentage = 100;
                    tRecuadro.TotalWidth = page.Width - 90;
                    float[] widthstRecuadro = new float[] { .4f, .1f };
                    tRecuadro.SetWidths(widthstRecuadro);


                    if (dsiniestro.Tables[0].Rows[i]["DESCRIPCION"].ToString() == "AHORROS A LA VISTA")
					{
						sProductoAho = dsiniestro.Tables[0].Rows[i]["DESCRIPCION"].ToString();
						sCtaAho = dsiniestro.Tables[0].Rows[i]["CUEN_NUMERO_CUENTA"].ToString();

                        dtAho = (new clsEstadoCuenta((objGeneral)Session["servidor"])).CargarDatosMovimientosSocios(
                        ((objUsario)Session["usuarios"]).SCodigoEmp, "1", "1", "1", sCtaAho,
                        Convert.ToDateTime(txtFechaFallecimiento.Text).AddDays(-90).ToString(clsVariables.SFormatoFecha),
                        Convert.ToDateTime(txtFechaFallecimiento.Text).ToString(clsVariables.SFormatoFecha), out sError);

						PdfPTable tDetCal = new PdfPTable(7);
                        tDetCal.WidthPercentage = 100;
                        tDetCal.TotalWidth = page.Width - 90;
                        //  tDetCal.LockedWidth = true;
                        tDetCal.HorizontalAlignment = 0;
                        float[] widthstDetCal = new float[] { .05f, .08f, .1f, .3f, .1f, .09f, .1f };
                        tDetCal.SetWidths(widthstDetCal);
                        tDetCal.SpacingBefore = 1f;

                        PdfPTable ttotales = new PdfPTable(7);
                        ttotales.WidthPercentage = 100;
                        ttotales.TotalWidth = page.Width - 90;
                        //  ttotales.LockedWidth = true;
                        ttotales.HorizontalAlignment = 0;
                        float[] widthsttotales = new float[] { .05f, .08f, .1f, .3f, .1f, .09f, .1f };
                        ttotales.SetWidths(widthsttotales);
                        tDetCal.SpacingAfter = 10f;
                        tDetCal.SpacingBefore = 10f;


						/////**************INICIO CABECERA******************************

						PdfPCell celd1est = new PdfPCell(new Phrase("ESTADO DE CUENTA \n", letravalorPat));
						celd1est.BorderColor = iTextSharp.text.BaseColor.WHITE;
						celd1est.HorizontalAlignment = Element.ALIGN_CENTER;
						celd1est.Colspan = 4;

						PdfPCell celd1aest = new PdfPCell(new Phrase("PRODUCTO: ", letravalorPat));
						celd1aest.BorderColor = iTextSharp.text.BaseColor.WHITE;
						celd1aest.HorizontalAlignment = Element.ALIGN_LEFT;

						PdfPCell celd1b = new PdfPCell(new Phrase(sProductoAho, letravalorPat));
						celd1b.BorderColor = iTextSharp.text.BaseColor.WHITE;
						celd1b.HorizontalAlignment = Element.ALIGN_LEFT;

						PdfPCell celd1c = new PdfPCell(new Phrase("CUENTA: ", letravalorPat));
						celd1c.BorderColor = iTextSharp.text.BaseColor.WHITE;
						celd1c.HorizontalAlignment = Element.ALIGN_LEFT;

						PdfPCell celd1d = new PdfPCell(new Phrase(sCtaAho, letravalorPat));
						celd1d.BorderColor = iTextSharp.text.BaseColor.WHITE;
						celd1d.HorizontalAlignment = Element.ALIGN_LEFT;

						PdfPCell celd2est = new PdfPCell(new Phrase("Socio(a) : ", letravalor2));
						celd2est.BorderColor = iTextSharp.text.BaseColor.WHITE;
						celd2est.HorizontalAlignment = Element.ALIGN_LEFT;
						//celd2.Colspan = 3;

						PdfPCell celd3est = new PdfPCell(new Phrase(txtCodigoSocio.Text + " - " + txtNombreCuenta.Text, letravalor2));
						celd3est.BorderColor = iTextSharp.text.BaseColor.WHITE;
						celd3est.HorizontalAlignment = Element.ALIGN_LEFT;
						// celd3.Colspan = 3;

						PdfPCell celd4 = new PdfPCell(new Phrase("C.I. / RUC: ", letravalor2));
						celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
						celd4.HorizontalAlignment = Element.ALIGN_LEFT;
						// celd4.Colspan = 3;

						PdfPCell celd5 = new PdfPCell(new Phrase(txtCedula.Text, letravalor2));
						celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
						celd5.HorizontalAlignment = Element.ALIGN_LEFT;
						//celd5.Colspan = 3;

						PdfPCell celd6 = new PdfPCell(new Phrase("Fecha desde: ", letravalor2));
						celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
						celd6.HorizontalAlignment = Element.ALIGN_LEFT;
						//celd2.Colspan = 3;

						PdfPCell celd7 = new PdfPCell(new Phrase(Convert.ToDateTime(txtFechaFallecimiento.Text).AddDays(-90).ToString(clsVariables.SFormatoFecha), letravalor2));
						celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
						celd7.HorizontalAlignment = Element.ALIGN_LEFT;
						// celd3.Colspan = 3;

						PdfPCell celd8 = new PdfPCell(new Phrase("Fecha hasta: ", letravalor2));
						celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
						celd8.HorizontalAlignment = Element.ALIGN_LEFT;

						PdfPCell celd9 = new PdfPCell(new Phrase(Convert.ToDateTime(txtFechaFallecimiento.Text).ToString(clsVariables.SFormatoFecha), letravalor2));
						celd9.BorderColor = iTextSharp.text.BaseColor.WHITE;
						celd9.HorizontalAlignment = Element.ALIGN_LEFT;
						//celd5.Colspan = 3;

						PdfPCell celd10 = new PdfPCell(new Phrase("Saldo Disponible: ", letravalor2));
						celd10.BorderColor = iTextSharp.text.BaseColor.WHITE;
						celd10.HorizontalAlignment = Element.ALIGN_LEFT;
						// celd4.Colspan = 3;

						PdfPCell celd11 = new PdfPCell(new Phrase(Convert.ToDecimal(dtAho.Tables[0].Rows[0]["SALDO_DISPONIBLE"].ToString()).ToString("###,##0.00"), letravalor2));
						celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
						celd11.HorizontalAlignment = Element.ALIGN_LEFT;
						//celd5.Colspan = 3;

						PdfPCell celd12 = new PdfPCell(new Phrase("Saldo Bloqueado: ", letravalor2));
						celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
						celd12.HorizontalAlignment = Element.ALIGN_LEFT;
						//celd12.Colspan = 4;

						PdfPCell celd13 = new PdfPCell(new Phrase(Convert.ToDecimal(dtAho.Tables[0].Rows[0]["SALDO_BLOQUEADO"].ToString()).ToString("###,##0.00"), letravalor2));
						celd13.BorderColor = iTextSharp.text.BaseColor.WHITE;
						celd13.HorizontalAlignment = Element.ALIGN_LEFT;
						//celd13.Colspan = 1;

						PdfPCell celd14 = new PdfPCell(new Phrase("Saldo Total:", letravalor2));
						celd14.BorderColor = iTextSharp.text.BaseColor.WHITE;
						celd14.HorizontalAlignment = Element.ALIGN_LEFT;
						//  celd14.Colspan = 4;

						PdfPCell celd14a = new PdfPCell(new Phrase(Convert.ToDecimal(dtAho.Tables[0].Rows[0]["SALDO_TOTAL"].ToString()).ToString("###,##0.00"), letravalor2));
						celd14a.BorderColor = iTextSharp.text.BaseColor.WHITE;
						celd14a.HorizontalAlignment = Element.ALIGN_LEFT;
						//celd14a.Colspan = 4;

						PdfPCell celd14b = new PdfPCell(new Phrase("Saldo Inicial:  " + Convert.ToDecimal(dtAho.Tables[0].Rows[0]["SALDOINCIAL"].ToString()).ToString("###,##0.00"), letravalorPat));
						celd14b.BorderColor = iTextSharp.text.BaseColor.WHITE;
						celd14b.HorizontalAlignment = Element.ALIGN_RIGHT;
						celd14b.Colspan = 6;

						PdfPCell celd14c = new PdfPCell(new Phrase("DETALLE DE MOVIMIENTOS", letraDetalle));
						celd14c.BorderColor = iTextSharp.text.BaseColor.WHITE;
						celd14c.HorizontalAlignment = Element.ALIGN_CENTER;
						celd14c.Colspan = 6;

						tTitulos.AddCell(celd1est);
						tTitulos.AddCell(celd1aest);
						tTitulos.AddCell(celd1b);
						tTitulos.AddCell(celd1c);
						tTitulos.AddCell(celd1d);
                        Doc.Add(tTitulos);


                        tcabest.AddCell(celd2est);
						tcabest.AddCell(celd3est);
						tcabest.AddCell(celd4);
						tcabest.AddCell(celd5);
						tcabest.AddCell(celd6);
						tcabest.AddCell(celd7);
						tcabest.AddCell(celd8);
						tcabest.AddCell(celd9);

                        PdfPCell celVacia = new PdfPCell((tcabest));
						celVacia.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celVacia.HorizontalAlignment = Element.ALIGN_CENTER;
						celVacia.BorderWidth = 1f;
						celVacia.Padding = 1;
						celVacia.PaddingTop = 1;
						celVacia.HorizontalAlignment = Element.ALIGN_CENTER;
						celVacia.Colspan = 2;
						tRecuadro.AddCell(celVacia);
                        Doc.Add(tRecuadro);

                        tcab1.AddCell(celd10);
						tcab1.AddCell(celd11);
						tcab1.AddCell(celd12);
						tcab1.AddCell(celd13);
						tcab1.AddCell(celd14);
						tcab1.AddCell(celd14a);
						tcab1.AddCell(celd14b);
						tcab1.AddCell(celd14c);
                        Doc.Add(tcab1);


                        /////************** FIN CABECERA ******************************

                        /////**************INICIO DETALLE ******************************
                        PdfPCell celd15 = new PdfPCell(new Phrase("Orden", letravalor2));
						celd15.BorderColor = iTextSharp.text.BaseColor.BLACK;
						celd15.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd15.HorizontalAlignment = Element.ALIGN_CENTER;
						PdfPCell celd16 = new PdfPCell(new Phrase("Fecha", letravalor2));
						celd16.BorderColor = iTextSharp.text.BaseColor.BLACK;
						celd16.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd16.HorizontalAlignment = Element.ALIGN_CENTER;
						PdfPCell celd17 = new PdfPCell(new Phrase("Nro.Doc", letravalor2));
						celd17.BorderColor = iTextSharp.text.BaseColor.BLACK;
						celd17.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd17.HorizontalAlignment = Element.ALIGN_CENTER;
						PdfPCell celd18 = new PdfPCell(new Phrase("Descripción", letravalor2));
						celd18.BorderColor = iTextSharp.text.BaseColor.BLACK;
						celd18.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd18.HorizontalAlignment = Element.ALIGN_CENTER;
						PdfPCell celd19 = new PdfPCell(new Phrase("Depósitos", letravalor2));
						celd19.BorderColor = iTextSharp.text.BaseColor.BLACK;
						celd19.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd19.HorizontalAlignment = Element.ALIGN_CENTER;
						PdfPCell celd20 = new PdfPCell(new Phrase("Retiros", letravalor2));
						celd20.BorderColor = iTextSharp.text.BaseColor.BLACK;
						celd20.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd20.HorizontalAlignment = Element.ALIGN_CENTER;
						PdfPCell celd21 = new PdfPCell(new Phrase("Saldos", letravalor2));
						celd21.BorderColor = iTextSharp.text.BaseColor.BLACK;
						celd21.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
						celd21.HorizontalAlignment = Element.ALIGN_CENTER;

						tCabCal.AddCell(celd15);
						tCabCal.AddCell(celd16);
						tCabCal.AddCell(celd17);
						tCabCal.AddCell(celd18);
						tCabCal.AddCell(celd19);
						tCabCal.AddCell(celd20);
						tCabCal.AddCell(celd21);
                        Doc.Add(tCabCal);

                        DataTable dt = (DataTable)ViewState["transacciones"];

						//********************INICIO DETALLE*****************************

						decimal v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0;
                        ///movimientos de ahorros
                        


                        for (int j = 0; j < dtAho.Tables[1].Rows.Count; j++)//for (int i = 0; i < dt.Rows.Count; i++)
                        {
                            PdfPCell celd22 = new PdfPCell(new Phrase((j + 1).ToString(), letravalor2));
                            celd22.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd22.HorizontalAlignment = Element.ALIGN_CENTER;

                            PdfPCell celd23 = new PdfPCell(new Phrase(Convert.ToDateTime(dtAho.Tables[1].Rows[j]["fecha_transa"].ToString()).ToShortDateString(), letravalor2));
                            celd23.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd23.HorizontalAlignment = Element.ALIGN_LEFT;

                            PdfPCell celd24 = new PdfPCell(new Phrase(dtAho.Tables[1].Rows[j]["num_movimiento"].ToString().PadLeft(3, ' '), letravalor2));
                            celd24.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd24.HorizontalAlignment = Element.ALIGN_LEFT;

                            PdfPCell celd28 = new PdfPCell(new Phrase(dtAho.Tables[1].Rows[j]["concepto"].ToString(), letravalor2));
                            celd28.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd28.HorizontalAlignment = Element.ALIGN_LEFT;

                            PdfPCell celd25 = new PdfPCell(new Phrase((Convert.ToDecimal(dtAho.Tables[1].Rows[j]["deposito"].ToString()).ToString("###,##0.00")).PadLeft(6, ' '), letravalor2));
                            celd25.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd25.HorizontalAlignment = Element.ALIGN_RIGHT;

                            PdfPCell celd26 = new PdfPCell(new Phrase((Convert.ToDecimal(dtAho.Tables[1].Rows[j]["retiro"].ToString()).ToString("###,##0.00")).PadLeft(6, ' '), letravalor2));
                            celd26.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd26.HorizontalAlignment = Element.ALIGN_RIGHT;

                            PdfPCell celd27 = new PdfPCell(new Phrase(Convert.ToDecimal(dtAho.Tables[1].Rows[j]["saldo"].ToString()).ToString("###,##0.00"), letravalor2));
                            celd27.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd27.HorizontalAlignment = Element.ALIGN_RIGHT;

                            tDetCal.AddCell(celd22);
                            tDetCal.AddCell(celd23);
                            tDetCal.AddCell(celd24);
                            tDetCal.AddCell(celd28);
                            tDetCal.AddCell(celd25);
                            tDetCal.AddCell(celd26);
                            tDetCal.AddCell(celd27);

                            try
                            {
                                v1 = v1 + Convert.ToDecimal(dtAho.Tables[1].Rows[j]["deposito"].ToString().Trim());//total depositos
                                v2 = v2 + Convert.ToDecimal(dtAho.Tables[1].Rows[j]["retiro"].ToString().Trim());//total retiros

                            }
                            catch { }
                        }

                        dtAho = null;

						PdfPTable tRecuadro1Est = new PdfPTable(2);
						tRecuadro1Est.WidthPercentage = 100;
						tRecuadro1Est.TotalWidth = page.Width - 90;
						float[] widthstRecuadro1Est = new float[] { .4f, .1f };
						tRecuadro1Est.SetWidths(widthstRecuadro1Est);

						PdfPCell celVacia1 = new PdfPCell((tDetCal));
						celVacia1.BorderColor = iTextSharp.text.BaseColor.BLACK;
						celVacia1.HorizontalAlignment = Element.ALIGN_CENTER;
						celVacia1.BorderWidth = 1;
						celVacia1.Padding = 1;
						celVacia1.PaddingTop = 1;
						celVacia1.HorizontalAlignment = Element.ALIGN_CENTER;
						celVacia1.Colspan = 2;
						tRecuadro1Est.AddCell(celVacia1);

						Doc.Add(tRecuadro1Est);

						//********************FIN DETALLE*****************************

						//**********************INICIO PIE DE PAGINA********************

						PdfPCell celd29 = new PdfPCell(new Phrase(" ", letravalorTot));
                            celd29.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd29.HorizontalAlignment = Element.ALIGN_RIGHT;
                            ttotales.AddCell(celd29);

                            PdfPCell celd30 = new PdfPCell(new Phrase(" ", letravalorTot));
                            celd30.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd30.HorizontalAlignment = Element.ALIGN_RIGHT;
                            ttotales.AddCell(celd30);

                            PdfPCell celd34 = new PdfPCell(new Phrase(" ", letravalorTot));
                            celd34.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd34.HorizontalAlignment = Element.ALIGN_RIGHT;
                            ttotales.AddCell(celd34);


                            PdfPCell celd31 = new PdfPCell(new Phrase("TOTALES: ", letravalorTot));
                            celd31.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd31.HorizontalAlignment = Element.ALIGN_RIGHT;
                            ttotales.AddCell(celd31);

                            PdfPCell celd32 = new PdfPCell(new Phrase(Convert.ToDecimal(v1).ToString("###,##0.00").PadLeft(10, ' '), letravalorTot));
                            celd32.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celd32.HorizontalAlignment = Element.ALIGN_RIGHT;
                            ttotales.AddCell(celd32);

                            PdfPCell celd33 = new PdfPCell(new Phrase(Convert.ToDecimal(v2).ToString("###,##0.00"), letravalorTot));
                            celd33.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celd33.HorizontalAlignment = Element.ALIGN_RIGHT;
                            ttotales.AddCell(celd33);

                            PdfPCell celd35 = new PdfPCell(new Phrase(" ", letravalorTot));
                            celd35.BorderColor = iTextSharp.text.BaseColor.BLACK;
                            celd35.HorizontalAlignment = Element.ALIGN_RIGHT;
                            ttotales.AddCell(celd35);


                        Doc.Add(ttotales);
                    }

                }


                ///movimientos de certificados de deposito Titular
                ///
                PdfPTable tCabCalCert = new PdfPTable(7);
                tCabCalCert.WidthPercentage = 100;
                tCabCalCert.TotalWidth = page.Width - 90;
                //   tCabCal.LockedWidth = true;
                tCabCalCert.HorizontalAlignment = 0;
                float[] widthsaCert = new float[] { .05f, .08f, .1f, .3f, .1f, .09f, .1f };
                tCabCalCert.SetWidths(widthsaCert);

                PdfPTable tDetCalCert = new PdfPTable(7);
                tDetCalCert.WidthPercentage = 100;
                tDetCalCert.TotalWidth = page.Width - 90;
                //  tDetCal.LockedWidth = true;
                tDetCalCert.HorizontalAlignment = 0;
                float[] widthstDetCalCert = new float[] { .05f, .08f, .1f, .3f, .1f, .09f, .1f };
                tDetCalCert.SetWidths(widthstDetCalCert);
                tDetCalCert.SpacingBefore = 1f;

                PdfPTable tRecuadroCert = new PdfPTable(2);
                tRecuadroCert.WidthPercentage = 100;
                tRecuadroCert.TotalWidth = page.Width - 90;
                float[] widthstRecuadroCert = new float[] { .4f, .1f };
                tRecuadroCert.SetWidths(widthstRecuadroCert);

                PdfPTable tRecuadro1Est2 = new PdfPTable(2);
                tRecuadro1Est2.WidthPercentage = 100;
                tRecuadro1Est2.TotalWidth = page.Width - 90;
                float[] widthstRecuadro1Est2 = new float[] { .4f, .1f };
                tRecuadro1Est2.SetWidths(widthstRecuadro1Est2);

                for (int i = 0; i < dsiniestro.Tables[0].Rows.Count; i++)
                {
                    if (dsiniestro.Tables[0].Rows[i]["DESCRIPCION"].ToString() == "CERTIFICADOS")
                    {
                        sProductoCert = dsiniestro.Tables[0].Rows[i]["DESCRIPCION"].ToString();
                        sCtaCert = dsiniestro.Tables[0].Rows[i]["CUEN_NUMERO_CUENTA"].ToString();
                        sFechaIniTitCert = dsiniestro.Tables[0].Rows[i]["FECHA_APERTURA"].ToString();

                    }
                }

                DataSet dtCert = (new clsEstadoCuenta((objGeneral)Session["servidor"])).CargarDatosMovimientosSocios(
                ((objUsario)Session["usuarios"]).SCodigoEmp, "1", "1", "2", sCtaCert,
                Convert.ToDateTime("10/01/1900").ToString(clsVariables.SFormatoFecha),
                Convert.ToDateTime(DateTime.Now).ToString(clsVariables.SFormatoFecha), out sError);

                PdfPTable tTitulosCert = new PdfPTable(4);
                tTitulosCert.WidthPercentage = 100;
                tTitulosCert.HorizontalAlignment = 0;
                float[] widthstTitulosCert = new float[] { .08f, .2f, .1f, .1f }; 
                tTitulosCert.SetWidths(widthstTitulosCert);
                tTitulosCert.SpacingBefore = 5f;
                tTitulosCert.SpacingAfter = 5f;

                PdfPTable tcabestCert = new PdfPTable(4);
                tcabestCert.WidthPercentage = 100;
                tcabestCert.HorizontalAlignment = 0;
                float[] widthstcabestCert = new float[] { .08f, .2f, .1f, .1f }; 
                tcabestCert.SetWidths(widthstcabestCert);
                tcabestCert.SpacingBefore = 05f;
                //tfinf.SpacingAfter = 30f;

                PdfPTable tcab1Cert = new PdfPTable(6);                 
                tcab1Cert.WidthPercentage = 100;
                tcab1Cert.HorizontalAlignment = 0;
                float[] widthstcab1Cert = new float[] { .08f, .08f, .08f, .08f, .08f, .08f };
                tcab1Cert.SetWidths(widthstcab1Cert);
                tcab1Cert.SpacingBefore = 05f;
                tcab1Cert.SpacingAfter = 03f;

                PdfPTable ttotalesCert = new PdfPTable(7);
                ttotalesCert.WidthPercentage = 100;
                ttotalesCert.TotalWidth = page.Width - 90;
                //  ttotales.LockedWidth = true;
                ttotalesCert.HorizontalAlignment = 0;
                float[] widthsttotalesCert = new float[] { .05f, .08f, .1f, .3f, .1f, .09f, .1f };
                ttotalesCert.SetWidths(widthsttotalesCert);
				tDetCalCert.SpacingAfter = 10f;
				tDetCalCert.SpacingBefore = 10f;

				PdfPCell celd1aestCert = new PdfPCell(new Phrase("PRODUCTO: ", letravalorPat));
                celd1aestCert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1aestCert.HorizontalAlignment = Element.ALIGN_LEFT;
                tTitulosCert.AddCell(celd1aestCert);

                PdfPCell celd1bCert = new PdfPCell(new Phrase(sProductoCert, letravalorPat));
                celd1bCert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1bCert.HorizontalAlignment = Element.ALIGN_LEFT;
                tTitulosCert.AddCell(celd1bCert);

                PdfPCell celd1cCert = new PdfPCell(new Phrase("CUENTA: ", letravalorPat));
                celd1cCert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1cCert.HorizontalAlignment = Element.ALIGN_LEFT;
                tTitulosCert.AddCell(celd1cCert);

                PdfPCell celd1dCert = new PdfPCell(new Phrase(sCtaCert, letravalorPat));
                celd1dCert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1dCert.HorizontalAlignment = Element.ALIGN_LEFT;
                tTitulosCert.AddCell(celd1dCert);
                
                Doc.Add(tTitulosCert);


                PdfPCell celd2estCert = new PdfPCell(new Phrase("Socio(a) : ", letravalor2));
                celd2estCert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2estCert.HorizontalAlignment = Element.ALIGN_LEFT;
                //celd2.Colspan = 3;
                tcabestCert.AddCell(celd2estCert);

                PdfPCell celd3estCert = new PdfPCell(new Phrase(txtCodigoSocio.Text + " - " + txtNombreCuenta.Text, letravalor2));
                celd3estCert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd3estCert.HorizontalAlignment = Element.ALIGN_LEFT;
				// celd3.Colspan = 3;
				tcabestCert.AddCell(celd3estCert);

				PdfPCell celd4Cert = new PdfPCell(new Phrase("C.I. / RUC: ", letravalor2));
                celd4Cert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd4Cert.HorizontalAlignment = Element.ALIGN_LEFT;
                // celd4.Colspan = 3;
                tcabestCert.AddCell(celd4Cert);
                

				PdfPCell celd5Cert = new PdfPCell(new Phrase(txtCedula.Text, letravalor2));
                celd5Cert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd5Cert.HorizontalAlignment = Element.ALIGN_LEFT;
                //celd5.Colspan = 3;
                tcabestCert.AddCell(celd5Cert);

                PdfPCell celd6Cert = new PdfPCell(new Phrase("Fecha desde: ", letravalor2));
                celd6Cert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd6Cert.HorizontalAlignment = Element.ALIGN_LEFT;
                //celd2.Colspan = 3;
                tcabestCert.AddCell(celd6Cert);

                PdfPCell celd7Cert = new PdfPCell(new Phrase(Convert.ToDateTime(sFechaIniTitCert).ToString(clsVariables.SFormatoFecha), letravalor2));
                celd7Cert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd7Cert.HorizontalAlignment = Element.ALIGN_LEFT;
                // celd3.Colspan = 3;
                tcabestCert.AddCell(celd7Cert);

                PdfPCell celd8Cert = new PdfPCell(new Phrase("Fecha hasta: ", letravalor2));
                celd8Cert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd8Cert.HorizontalAlignment = Element.ALIGN_LEFT;
                tcabestCert.AddCell(celd8Cert);

                PdfPCell celd9Cert = new PdfPCell(new Phrase(Convert.ToDateTime(sFechaIniTitCert).ToString(clsVariables.SFormatoFecha), letravalor2));
                celd9Cert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9Cert.HorizontalAlignment = Element.ALIGN_LEFT;
                //celd5.Colspan = 3;
                tcabestCert.AddCell(celd9Cert);

                PdfPCell celd10Cert = new PdfPCell(new Phrase("Saldo Disponible: ", letravalor2));
                celd10Cert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd10Cert.HorizontalAlignment = Element.ALIGN_LEFT;
                // celd4.Colspan = 3;
                tcab1Cert.AddCell(celd10Cert);

                PdfPCell celd11Cert = new PdfPCell(new Phrase(Convert.ToDecimal(dtCert.Tables[0].Rows[0]["SALDO_DISPONIBLE"].ToString()).ToString("###,##0.00"), letravalor2));
                celd11Cert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd11Cert.HorizontalAlignment = Element.ALIGN_LEFT;
                //celd5.Colspan = 3;
                tcab1Cert.AddCell(celd11Cert);

                PdfPCell celd12Cert = new PdfPCell(new Phrase("Saldo Bloqueado: ", letravalor2));
                celd12Cert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd12Cert.HorizontalAlignment = Element.ALIGN_LEFT;
                //celd12.Colspan = 4;
                tcab1Cert.AddCell(celd12Cert);

                PdfPCell celd13Cert = new PdfPCell(new Phrase(Convert.ToDecimal(dtCert.Tables[0].Rows[0]["SALDO_BLOQUEADO"].ToString()).ToString("###,##0.00"), letravalor2));
                celd13Cert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd13Cert.HorizontalAlignment = Element.ALIGN_LEFT;
                //celd13.Colspan = 1;
                tcab1Cert.AddCell(celd13Cert);

                PdfPCell celd14Cert = new PdfPCell(new Phrase("Saldo Total:", letravalor2));
                celd14Cert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd14Cert.HorizontalAlignment = Element.ALIGN_LEFT;
                //  celd14.Colspan = 4;
                tcab1Cert.AddCell(celd14Cert);

                PdfPCell celd14aCert = new PdfPCell(new Phrase(Convert.ToDecimal(dtCert.Tables[0].Rows[0]["SALDO_TOTAL"].ToString()).ToString("###,##0.00"), letravalor2));
                celd14aCert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd14aCert.HorizontalAlignment = Element.ALIGN_LEFT;
                //celd14a.Colspan = 4;
                tcab1Cert.AddCell(celd14aCert);

                PdfPCell celd14bCert = new PdfPCell(new Phrase("Saldo Inicial:  " + Convert.ToDecimal(dtCert.Tables[0].Rows[0]["SALDOINCIAL"].ToString()).ToString("###,##0.00"), letravalorPat));
                celd14bCert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd14bCert.HorizontalAlignment = Element.ALIGN_RIGHT;
                celd14bCert.Colspan = 6;
                tcab1Cert.AddCell(celd14bCert);

                PdfPCell celd14cCert = new PdfPCell(new Phrase("DETALLE DE MOVIMIENTOS", letraDetalle));
                celd14cCert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd14cCert.HorizontalAlignment = Element.ALIGN_CENTER;
                celd14cCert.Colspan = 6;
                tcab1Cert.AddCell(celd14cCert);

                PdfPCell celVacia2 = new PdfPCell((tcabestCert));
                celVacia2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celVacia2.HorizontalAlignment = Element.ALIGN_CENTER;
                celVacia2.BorderWidth = 1f;
                celVacia2.Padding = 1;
                celVacia2.PaddingTop = 1;
                celVacia2.HorizontalAlignment = Element.ALIGN_CENTER;
                celVacia2.Colspan = 2;
                tRecuadroCert.AddCell(celVacia2);

                Doc.Add(tRecuadroCert);
                Doc.Add(tcab1Cert);

                /////************** FIN CABECERA ******************************
                /////**************INICIO DETALLE ******************************

                PdfPCell celd15Cert = new PdfPCell(new Phrase("Orden", letravalor2));
                celd15Cert.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd15Cert.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd15Cert.HorizontalAlignment = Element.ALIGN_CENTER;
                PdfPCell celd16Cert = new PdfPCell(new Phrase("Fecha", letravalor2));
                celd16Cert.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd16Cert.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd16Cert.HorizontalAlignment = Element.ALIGN_CENTER;
                PdfPCell celd17Cert = new PdfPCell(new Phrase("Nro.Doc", letravalor2));
                celd17Cert.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd17Cert.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd17Cert.HorizontalAlignment = Element.ALIGN_CENTER;
                PdfPCell celd18Cert = new PdfPCell(new Phrase("Descripción", letravalor2));
                celd18Cert.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd18Cert.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd18Cert.HorizontalAlignment = Element.ALIGN_CENTER;
                PdfPCell celd19Cert = new PdfPCell(new Phrase("Depósitos", letravalor2));
                celd19Cert.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd19Cert.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd19Cert.HorizontalAlignment = Element.ALIGN_CENTER;
                PdfPCell celd20Cert = new PdfPCell(new Phrase("Retiros", letravalor2));
                celd20Cert.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd20Cert.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd20Cert.HorizontalAlignment = Element.ALIGN_CENTER;
                PdfPCell celd21Cert = new PdfPCell(new Phrase("Saldos", letravalor2));
                celd21Cert.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd21Cert.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd21Cert.HorizontalAlignment = Element.ALIGN_CENTER;

                tCabCalCert.AddCell(celd15Cert);
                tCabCalCert.AddCell(celd16Cert);
                tCabCalCert.AddCell(celd17Cert);
                tCabCalCert.AddCell(celd18Cert);
                tCabCalCert.AddCell(celd19Cert);
                tCabCalCert.AddCell(celd20Cert);
                tCabCalCert.AddCell(celd21Cert);
                Doc.Add(tCabCalCert);

                ///
                decimal v1Cert = 0;
                decimal v2Cert = 0;
                for (int i = 0; i < dtCert.Tables[1].Rows.Count; i++)//for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if (i == 0 || i == 50 || i == 100 || i == 150 || i == 200 || i == 250)
                    {
                        //if (i != 0)
                        //{
                        //    s = "";
                        //    L.Add(s);

                        //    s = @"" + chr(27) + @"" + chr(64);
                        //    L.Add(s);
                        //    s = @"" + chr(27) + @"" + chr(33) + @"" + chr(0);
                        //    L.Add(s);
                        //}
                        // Doc.NewPage();

                    }

                    PdfPCell celd22Cert = new PdfPCell(new Phrase((i + 1).ToString(), letravalor2));
                    celd22Cert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd22Cert.HorizontalAlignment = Element.ALIGN_CENTER;

                    PdfPCell celd23Cert = new PdfPCell(new Phrase(Convert.ToDateTime(dtCert.Tables[1].Rows[i]["fecha_transa"].ToString()).ToShortDateString(), letravalor2));
                    celd23Cert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd23Cert.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celd24Cert = new PdfPCell(new Phrase(dtCert.Tables[1].Rows[i]["num_movimiento"].ToString().PadLeft(3, ' '), letravalor2));
                    celd24Cert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd24Cert.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celd28Cert = new PdfPCell(new Phrase(dtCert.Tables[1].Rows[i]["concepto"].ToString(), letravalor2));
                    celd28Cert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd28Cert.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celd25Cert = new PdfPCell(new Phrase((Convert.ToDecimal(dtCert.Tables[1].Rows[i]["deposito"].ToString()).ToString("###,##0.00")).PadLeft(6, ' '), letravalor2));
                    celd25Cert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd25Cert.HorizontalAlignment = Element.ALIGN_RIGHT;

                    PdfPCell celd26Cert = new PdfPCell(new Phrase((Convert.ToDecimal(dtCert.Tables[1].Rows[i]["retiro"].ToString()).ToString("###,##0.00")).PadLeft(6, ' '), letravalor2));
                    celd26Cert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd26Cert.HorizontalAlignment = Element.ALIGN_RIGHT;

                    PdfPCell celd27Cert = new PdfPCell(new Phrase(Convert.ToDecimal(dtCert.Tables[1].Rows[i]["saldo"].ToString()).ToString("###,##0.00"), letravalor2));
                    celd27Cert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd27Cert.HorizontalAlignment = Element.ALIGN_RIGHT;

                    tDetCalCert.AddCell(celd22Cert);
                    tDetCalCert.AddCell(celd23Cert);
                    tDetCalCert.AddCell(celd24Cert);
                    tDetCalCert.AddCell(celd28Cert);
                    tDetCalCert.AddCell(celd25Cert);
                    tDetCalCert.AddCell(celd26Cert);
                    tDetCalCert.AddCell(celd27Cert);

                    try
                    {
                        v1Cert = v1Cert + Convert.ToDecimal(dtCert.Tables[1].Rows[i]["deposito"].ToString().Trim());//total depositos
                        v2Cert = v2Cert + Convert.ToDecimal(dtCert.Tables[1].Rows[i]["retiro"].ToString().Trim());//total retiros

                    }
                    catch { }
                }


                PdfPCell celVacia3 = new PdfPCell((tDetCalCert));
                celVacia3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celVacia3.HorizontalAlignment = Element.ALIGN_CENTER;
                celVacia3.BorderWidth = 1;
                celVacia3.Padding = 1;
                celVacia3.PaddingTop = 1;
                celVacia3.HorizontalAlignment = Element.ALIGN_CENTER;
                celVacia3.Colspan = 2;
                tRecuadro1Est2.AddCell(celVacia3);

                Doc.Add(tRecuadro1Est2);

                //  Doc.Add(tDetCal);
                //********************FIN DETALLE*****************************

                //**********************INICIO PIE DE PAGINA********************

                PdfPCell celd29Cert = new PdfPCell(new Phrase(" ", letravalorTot));
                celd29Cert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd29Cert.HorizontalAlignment = Element.ALIGN_RIGHT;

                PdfPCell celd30Cert = new PdfPCell(new Phrase(" ", letravalorTot));
                celd30Cert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd30Cert.HorizontalAlignment = Element.ALIGN_RIGHT;

                PdfPCell celd34Cert = new PdfPCell(new Phrase(" ", letravalorTot));
                celd34Cert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd34Cert.HorizontalAlignment = Element.ALIGN_RIGHT;


                PdfPCell celd31Cert = new PdfPCell(new Phrase("TOTALES: ", letravalorTot));
                celd31Cert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd31Cert.HorizontalAlignment = Element.ALIGN_RIGHT;

                PdfPCell celd32Cert = new PdfPCell(new Phrase(Convert.ToDecimal(v1Cert).ToString("###,##0.00").PadLeft(10, ' '), letravalorTot));
                celd32Cert.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd32Cert.HorizontalAlignment = Element.ALIGN_RIGHT;

                PdfPCell celd33Cert = new PdfPCell(new Phrase(Convert.ToDecimal(v2Cert).ToString("###,##0.00"), letravalorTot));
                celd33Cert.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd33Cert.HorizontalAlignment = Element.ALIGN_RIGHT;

                PdfPCell celd35Cert = new PdfPCell(new Phrase(" ", letravalorTot));
                celd35Cert.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd35Cert.HorizontalAlignment = Element.ALIGN_RIGHT;

                ttotalesCert.AddCell(celd29Cert);
                ttotalesCert.AddCell(celd30Cert);
                ttotalesCert.AddCell(celd34Cert);
                ttotalesCert.AddCell(celd31Cert);
                ttotalesCert.AddCell(celd32Cert);
                ttotalesCert.AddCell(celd33Cert);
                ttotalesCert.AddCell(celd35Cert);
                //ttotales.AddCell(celd36);
                //ttotales.AddCell(celd37);
                Doc.Add(ttotalesCert);
            }
            catch (Exception x)
            { }
            #endregion

            #region CONYUGE
            if (int.Parse(lblCodigoSocioConyuge.Text) != 0)
            {
                 
                try
                {
                    Doc.NewPage();

                    //DataSet dsCony = (new clsInformacion(objGen)).devuelveEstadoEconomicoSocio(objUse.SCodigoEmp, lblCodigoSocioConyuge.Text, out sCodSucPer, out sNomSucPer,
                    //                                              out sCodAgenPer, out sNomAgenPer, out sNumID, out sCamSucur, out sMenCamSucur, out NombreSocio,
                    //                                              out sMensajeria, out sError);

                    DataSet dsCony = (new clsMantenimiento((objGeneral)Session["servidor"])).devuelveEstadoEconomicoSiniestro(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                      lblCodigoSocioConyuge.Text, txtFechaFallecimiento.Text, out sCodSucPer, out sNomSucPer,
                                                                      out sCodAgenPer, out sNomAgenPer, out sNumID, out sCamSucur, out sMenCamSucur,
                                                                      out NombreSocio, out sCodigoSocioConyuge, out sMensajeria, out sError);

                    if (sError.Length != 0)
                    {
                        OKMessageBox1.ShowMessage(sError);
                        return;
                    }


                    //DataSet dtEdadCony = ((new clsInformacion(objGen)).CargarDatosSql("select F_CALCULA_EDAD_SOCIO(mcli_fecnaci,trunc(sysdate)) EDAD " 
                    //                                                                + "from socios where codigo_socio = " + lblCodigoSocioConyuge.Text, out sError));
                    DataSet dtEdadCony = ((new clsInformacion(objGen)).CargarDatosSql("select F_CALCULA_EDAD_SOCIO(mcli_fecnaci,trunc(sysdate)) EDAD " 
                                                                                    + "from v_datos_socios where codigo_socio = " + lblCodigoSocioConyuge.Text, out sError));
                    if (sError.Length != 0)
                    {
                        OKMessageBox1.ShowMessage(sError);
                    }

                    PdfPTable tcabCony = new PdfPTable(3);
                    tcabCony.WidthPercentage = 100;
                    tcabCony.TotalWidth = page.Width - 90;
                    tcabCony.LockedWidth = true;
                    tcabCony.HorizontalAlignment = 0;
                    float[] widthsCabCony = new float[] { .1f, .3f, .3f };
                    tcabCony.SetWidths(widthsCabCony);
                    tcabCony.SpacingBefore = 10f;

                    PdfPTable tcabCony0 = new PdfPTable(3);
                    tcabCony0.WidthPercentage = 100;
                    tcabCony0.TotalWidth = page.Width - 90;
                    tcabCony0.HorizontalAlignment = 0;
                    float[] widthsCabCony0 = new float[] { .3f, .3f, .3f };
                    
                    PdfPCell celdC1 = new PdfPCell(new Phrase("\n\nInformación Estado Económico del Conyuge\n\n", letraTabla));
                    celdC1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdC1.HorizontalAlignment = Element.ALIGN_CENTER;
                    celdC1.Colspan = 3;
                    tcabCony0.AddCell(celdC1);

                    Doc.Add(tcabCony0);

                    PdfPCell celdC2 = new PdfPCell(new Phrase("Nombre : " , letraTabla));
                    celdC2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdC2.HorizontalAlignment = Element.ALIGN_LEFT;
                    tcabCony.AddCell(celdC2);

                    PdfPCell celdC2a = new PdfPCell(new Phrase(NombreSocio, letravalor));
                    celdC2a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdC2a.HorizontalAlignment = Element.ALIGN_LEFT;
                    celdC2a.Colspan = 2;
                    tcabCony.AddCell(celdC2a);

                    PdfPCell celdC3 = new PdfPCell(new Phrase("C.I. : ", letraTabla));
                    celdC3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdC3.HorizontalAlignment = Element.ALIGN_LEFT;
                    tcabCony.AddCell(celdC3);

                    PdfPCell celdC3a = new PdfPCell(new Phrase(sNumID, letravalor));
                    celdC3a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdC3a.HorizontalAlignment = Element.ALIGN_LEFT;
                    tcabCony.AddCell(celdC3a);
                    try
                    {
                        PdfPCell celdC3b = new PdfPCell(new Phrase(dtEdadCony.Tables[0].Rows[0]["EDAD"].ToString(), letraTabla));
                        celdC3b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdC3b.HorizontalAlignment = Element.ALIGN_LEFT;
                        tcabCony.AddCell(celdC3b);
                    }
                    catch
                    { }
                    PdfPCell celdC4 = new PdfPCell(new Phrase("Suc-Agencia : " , letraTabla));
                    celdC4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdC4.HorizontalAlignment = Element.ALIGN_LEFT;
                    tcabCony.AddCell(celdC4);

                    PdfPCell celdC4a = new PdfPCell(new Phrase( sNomSucPer + " - " + sNomAgenPer, letravalor));
                    celdC4a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdC4a.HorizontalAlignment = Element.ALIGN_LEFT;
                    celdC4a.Colspan = 2;
                    tcabCony.AddCell(celdC4a);

                    PdfPCell celdaVaciaCony = new PdfPCell((tcabCony));
                    celdaVaciaCony.BorderColor = new BaseColor(69, 170, 242);
                    celdaVaciaCony.HorizontalAlignment = Element.ALIGN_CENTER;
                    celdaVaciaCony.BorderWidth = 1f;
                    celdaVaciaCony.Padding = 1;
                    celdaVaciaCony.PaddingTop = 1;
                    celdaVaciaCony.HorizontalAlignment = Element.ALIGN_CENTER;
                    tRecuadro3.AddCell(celdaVaciaCony);

                    Doc.Add(tRecuadro3);

                    //Cuentas de ahorros
                    PdfPTable tTitCertCony = new PdfPTable(6);
                    tTitCertCony.WidthPercentage = 100;
                    tTitCertCony.TotalWidth = page.Width - 90;
                    tTitCertCony.HorizontalAlignment = 0;
                    float[] widthstTitCertCony = new float[] { .2f, .2f, .2f, .2f, .2f, .2f};
                    tTitCertCony.SetWidths(widthstTitCertCony);

                    if (dsCony.Tables[0].Rows.Count > 0)
                    {

                        PdfPCell celTit1 = new PdfPCell(new Phrase("\n\nCuentas de Ahorros", letraTabla));
                        celTit1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celTit1.HorizontalAlignment = Element.ALIGN_LEFT;
                        celTit1.Colspan = 6;
                        tTitCertCony.AddCell(celTit1);

                        PdfPCell celTitCert = new PdfPCell(new Phrase("Producto", LetSubCabeceras1));
                        celTitCert.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celTitCert.BackgroundColor = new BaseColor(69, 170, 242);
                        celTitCert.HorizontalAlignment = Element.ALIGN_CENTER;
                        tTitCertCony.AddCell(celTitCert);

                        PdfPCell celCuentaCer = new PdfPCell(new Phrase("Cuenta", LetSubCabeceras1));
                        celCuentaCer.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celCuentaCer.HorizontalAlignment = Element.ALIGN_CENTER;
                        celCuentaCer.BackgroundColor = new BaseColor(69, 170, 242);
                        tTitCertCony.AddCell(celCuentaCer);

                        PdfPCell celTitCert1 = new PdfPCell(new Phrase("Saldo Total", LetSubCabeceras1));
                        celTitCert1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celTitCert1.HorizontalAlignment = Element.ALIGN_CENTER;
                        celTitCert1.BackgroundColor = new BaseColor(69, 170, 242);
                        tTitCertCony.AddCell(celTitCert1);

                        PdfPCell celTitCert2 = new PdfPCell(new Phrase("Saldo Disp.", LetSubCabeceras1));
                        celTitCert2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celTitCert2.HorizontalAlignment = Element.ALIGN_CENTER;
                        celTitCert2.BackgroundColor = new BaseColor(69, 170, 242);
                        tTitCertCony.AddCell(celTitCert2);

                        PdfPCell celTitCert3 = new PdfPCell(new Phrase("Saldo Prom.", LetSubCabeceras1));
                        celTitCert3.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celTitCert3.HorizontalAlignment = Element.ALIGN_CENTER;
                        celTitCert3.BackgroundColor = new BaseColor(69, 170, 242);
                        tTitCertCony.AddCell(celTitCert3);

                        PdfPCell celTitCert4 = new PdfPCell(new Phrase("F.Apertura", LetSubCabeceras1));
                        celTitCert4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celTitCert4.HorizontalAlignment = Element.ALIGN_CENTER;
                        celTitCert4.BackgroundColor = new BaseColor(69, 170, 242);
                        tTitCertCony.AddCell(celTitCert4);

                        for (int i = 0; i < dsCony.Tables[0].Rows.Count; i++)
                        {
                            PdfPCell celDetCert = new PdfPCell(new Phrase(dsCony.Tables[0].Rows[i]["DESCRIPCION"].ToString(), Letdatos));
                            celDetCert.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celDetCert.HorizontalAlignment = Element.ALIGN_LEFT;
                            tTitCertCony.AddCell(celDetCert);

                            PdfPCell celDetCertCta = new PdfPCell(new Phrase(dsCony.Tables[0].Rows[i]["CUEN_NUMERO_CUENTA"].ToString(), Letdatos));
                            celDetCertCta.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celDetCertCta.HorizontalAlignment = Element.ALIGN_LEFT;
                            tTitCertCony.AddCell(celDetCertCta);

                            PdfPCell celDetCert1 = new PdfPCell(new Phrase(Convert.ToDecimal(dsCony.Tables[0].Rows[0]["CUEN_SALDO_TOTAL"].ToString()).ToString("#####0.00"), Letdatos));
                            celDetCert1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celDetCert1.HorizontalAlignment = Element.ALIGN_CENTER;
                            tTitCertCony.AddCell(celDetCert1);

                            PdfPCell celDetCert2 = new PdfPCell(new Phrase(Convert.ToDecimal(dsCony.Tables[0].Rows[i]["CUEN_SALDO_DISP"].ToString()).ToString("#####0.00"), Letdatos));
                            celDetCert2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celDetCert2.HorizontalAlignment = Element.ALIGN_CENTER;
                            tTitCertCony.AddCell(celDetCert2);

                            try
                            {
                                PdfPCell celDetCert3 = new PdfPCell(new Phrase(Convert.ToDecimal(dsCony.Tables[0].Rows[i]["SALDOPROM90"].ToString()).ToString("#####0.00"), Letdatos));
                                celDetCert3.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                                celDetCert3.HorizontalAlignment = Element.ALIGN_CENTER;
                                tTitCertCony.AddCell(celDetCert3);
                            }
                            catch { }

                            PdfPCell celDetCert4 = new PdfPCell(new Phrase(Convert.ToDateTime(dsCony.Tables[0].Rows[i]["FECHA_APERTURA"].ToString()).ToString("dd/MM/yyyy"), Letdatos));
                            celDetCert4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celDetCert4.HorizontalAlignment = Element.ALIGN_CENTER;
                            tTitCertCony.AddCell(celDetCert4);

                        }
                        Doc.Add(tTitCertCony);
                    }

                    //Creditos concedidos a un socio
                    PdfPTable tEstEcoCony = new PdfPTable(13);
                    tEstEcoCony.WidthPercentage = 100;
                    tEstEcoCony.TotalWidth = page.Width - 90;
                    tEstEcoCony.HorizontalAlignment = 0;
                    float[] widthstEstEcoCony = new float[] { .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f };
                    tEstEco.SetWidths(widthstEstEcoCony);

                    if (dsCony.Tables[1].Rows.Count > 0)
                    {
                        PdfPCell celECTit1 = new PdfPCell(new Phrase("\n\nCréditos Concedidos", letraTabla));
                        celECTit1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celECTit1.HorizontalAlignment = Element.ALIGN_LEFT;
                        celECTit1.Colspan = 13;
                        tEstEcoCony.AddCell(celECTit1);

                        PdfPCell celEC = new PdfPCell(new Phrase("Producto", LetSubCabeceras1));
                        celEC.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celEC.BackgroundColor = new BaseColor(69, 170, 242);
                        celEC.HorizontalAlignment = Element.ALIGN_CENTER;
                        tEstEcoCony.AddCell(celEC);

                        PdfPCell celEC1 = new PdfPCell(new Phrase("# Cred.", LetSubCabeceras1));
                        celEC1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celEC1.HorizontalAlignment = Element.ALIGN_CENTER;
                        celEC1.BackgroundColor = new BaseColor(69, 170, 242);
                        tEstEcoCony.AddCell(celEC1);

                        PdfPCell celEC2 = new PdfPCell(new Phrase("Fec.Cred", LetSubCabeceras1));
                        celEC2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celEC2.HorizontalAlignment = Element.ALIGN_CENTER;
                        celEC2.BackgroundColor = new BaseColor(69, 170, 242);
                        tEstEcoCony.AddCell(celEC2);

                        PdfPCell celEC3 = new PdfPCell(new Phrase("Val.Cred", LetSubCabeceras1));
                        celEC3.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celEC3.HorizontalAlignment = Element.ALIGN_CENTER;
                        celEC3.BackgroundColor = new BaseColor(69, 170, 242);
                        tEstEcoCony.AddCell(celEC3);

                        PdfPCell celEC4 = new PdfPCell(new Phrase("Días Mora", LetSubCabeceras1));
                        celEC4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celEC4.HorizontalAlignment = Element.ALIGN_CENTER;
                        celEC4.BackgroundColor = new BaseColor(69, 170, 242);
                        tEstEcoCony.AddCell(celEC4);

                        PdfPCell celEC5 = new PdfPCell(new Phrase("Est.Cred", LetSubCabeceras1));
                        celEC5.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celEC5.HorizontalAlignment = Element.ALIGN_CENTER;
                        celEC5.BackgroundColor = new BaseColor(69, 170, 242);
                        tEstEcoCony.AddCell(celEC5);

                        PdfPCell celEC6 = new PdfPCell(new Phrase("# Cuot", LetSubCabeceras1));
                        celEC6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celEC6.HorizontalAlignment = Element.ALIGN_CENTER;
                        celEC6.BackgroundColor = new BaseColor(69, 170, 242);
                        tEstEcoCony.AddCell(celEC6);

                        PdfPCell celEC7 = new PdfPCell(new Phrase("Tasa Int.", LetSubCabeceras1));
                        celEC7.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celEC7.HorizontalAlignment = Element.ALIGN_CENTER;
                        celEC7.BackgroundColor = new BaseColor(69, 170, 242);
                        tEstEcoCony.AddCell(celEC7);

                        PdfPCell celEC8 = new PdfPCell(new Phrase("Jud", LetSubCabeceras1));
                        celEC8.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celEC8.HorizontalAlignment = Element.ALIGN_CENTER;
                        celEC8.BackgroundColor = new BaseColor(69, 170, 242);
                        tEstEcoCony.AddCell(celEC8);

                        PdfPCell celEC9 = new PdfPCell(new Phrase("Cos.Jud", LetSubCabeceras1));
                        celEC9.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celEC9.HorizontalAlignment = Element.ALIGN_CENTER;
                        celEC9.BackgroundColor = new BaseColor(69, 170, 242);
                        tEstEcoCony.AddCell(celEC9);

                        PdfPCell celEC10 = new PdfPCell(new Phrase("Notif", LetSubCabeceras1));
                        celEC10.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celEC10.HorizontalAlignment = Element.ALIGN_CENTER;
                        celEC10.BackgroundColor = new BaseColor(69, 170, 242);
                        tEstEcoCony.AddCell(celEC10);

                        PdfPCell celEC11 = new PdfPCell(new Phrase("Gest.Cob", LetSubCabeceras1));
                        celEC11.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celEC11.HorizontalAlignment = Element.ALIGN_CENTER;
                        celEC11.BackgroundColor = new BaseColor(69, 170, 242);
                        tEstEcoCony.AddCell(celEC11);

                        PdfPCell celEC12 = new PdfPCell(new Phrase("Cap. x Pagar", LetSubCabeceras1));
                        celEC12.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celEC12.HorizontalAlignment = Element.ALIGN_CENTER;
                        celEC12.BackgroundColor = new BaseColor(69, 170, 242);
                        tEstEcoCony.AddCell(celEC12);


                        for (int i = 0; i < dsCony.Tables[1].Rows.Count; i++)
                        {
                            PdfPCell celDEC = new PdfPCell(new Phrase(dsCony.Tables[1].Rows[i]["DESCRIPCION"].ToString(), Letdatos));
                            celDEC.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celDEC.HorizontalAlignment = Element.ALIGN_LEFT;
                            tEstEcoCony.AddCell(celDEC);

                            PdfPCell celDEC1 = new PdfPCell(new Phrase(dsCony.Tables[1].Rows[i]["NUMERO_CREDITO"].ToString(), Letdatos));
                            celDEC1.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celDEC1.HorizontalAlignment = Element.ALIGN_LEFT;
                            tEstEcoCony.AddCell(celDEC1);

                            PdfPCell celDEC2 = new PdfPCell(new Phrase(Convert.ToDateTime(dsCony.Tables[1].Rows[i]["FECHA_CREDITO"].ToString()).ToShortDateString(), Letdatos));
                            celDEC2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celDEC2.HorizontalAlignment = Element.ALIGN_CENTER;
                            tEstEcoCony.AddCell(celDEC2);

                            PdfPCell celDEC3 = new PdfPCell(new Phrase(Convert.ToDecimal(dsCony.Tables[1].Rows[0]["MONTO_REAL"].ToString()).ToString("###,##0.00"), Letdatos));
                            celDEC3.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celDEC3.HorizontalAlignment = Element.ALIGN_CENTER;
                            tEstEcoCony.AddCell(celDEC3);

                            PdfPCell celDEC4 = new PdfPCell(new Phrase(dsCony.Tables[1].Rows[i]["TOT_DIAS_MORA"].ToString(), Letdatos));
                            celDEC4.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celDEC4.HorizontalAlignment = Element.ALIGN_CENTER;
                            tEstEcoCony.AddCell(celDEC4);

                            PdfPCell celDEC5 = new PdfPCell(new Phrase(dsCony.Tables[1].Rows[i]["ESTADO_CRED"].ToString(), Letdatos));
                            celDEC5.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celDEC5.HorizontalAlignment = Element.ALIGN_CENTER;
                            tEstEcoCony.AddCell(celDEC5);

                            PdfPCell celDEC6 = new PdfPCell(new Phrase(dsCony.Tables[1].Rows[i]["NUM_CUOTAS"].ToString(), Letdatos));
                            celDEC6.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celDEC6.HorizontalAlignment = Element.ALIGN_CENTER;
                            tEstEcoCony.AddCell(celDEC6);

                            PdfPCell celDEC7 = new PdfPCell(new Phrase(dsCony.Tables[1].Rows[i]["TASA_INTERES"].ToString(), Letdatos));
                            celDEC7.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celDEC7.HorizontalAlignment = Element.ALIGN_CENTER;
                            tEstEcoCony.AddCell(celDEC7);

                            PdfPCell celDEC8 = new PdfPCell(new Phrase(dsCony.Tables[1].Rows[i]["JUDICIAL"].ToString(), Letdatos));
                            celDEC8.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celDEC8.HorizontalAlignment = Element.ALIGN_CENTER;
                            tEstEcoCony.AddCell(celDEC8);

                            PdfPCell celDEC9 = new PdfPCell(new Phrase(Convert.ToDecimal(dsCony.Tables[1].Rows[i]["COSTO_JUDICIAL"].ToString()).ToString("###,##0.00"), Letdatos));
                            celDEC9.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celDEC9.HorizontalAlignment = Element.ALIGN_CENTER;
                            tEstEcoCony.AddCell(celDEC9);

                            PdfPCell celDEC10 = new PdfPCell(new Phrase(Convert.ToDecimal(dsCony.Tables[1].Rows[i]["NOTIFICACIONES"].ToString()).ToString("###,##0.00"), Letdatos));
                            celDEC10.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celDEC10.HorizontalAlignment = Element.ALIGN_CENTER;
                            tEstEcoCony.AddCell(celDEC10);

                            PdfPCell celDEC11 = new PdfPCell(new Phrase(Convert.ToDecimal(dsCony.Tables[1].Rows[i]["GESTION_COBRO"].ToString()).ToString("###,##0.00"), Letdatos));
                            celDEC11.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celDEC11.HorizontalAlignment = Element.ALIGN_CENTER;
                            tEstEcoCony.AddCell(celDEC11);

                            PdfPCell celDEC12 = new PdfPCell(new Phrase(Convert.ToDecimal(dsCony.Tables[1].Rows[i]["CAPITAL_PORPAG"].ToString()).ToString("###,##0.00"), Letdatos));
                            celDEC12.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celDEC12.HorizontalAlignment = Element.ALIGN_CENTER;
                            tEstEcoCony.AddCell(celDEC12);

                        }
                        Doc.Add(tEstEcoCony);
                    }

                    //Inversiones
                    PdfPTable tEstEco1Cony = new PdfPTable(7);
                    tEstEco1Cony.WidthPercentage = 100;
                    tEstEco1Cony.TotalWidth = page.Width - 90;
                    tEstEco1Cony.HorizontalAlignment = 0;
                    float[] widthstEstEco1Cony = new float[] { .2f, .2f, .2f, .2f, .2f, .2f, .2f };
                    tEstEco1Cony.SetWidths(widthstEstEco1Cony);

                    if (dsCony.Tables[2].Rows.Count > 0)
                    {
                        PdfPCell celECTit2 = new PdfPCell(new Phrase("\n\nInversiones", letraTabla));
                        celECTit2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celECTit2.HorizontalAlignment = Element.ALIGN_LEFT;
                        celECTit2.Colspan = 7;
                        tEstEco1Cony.AddCell(celECTit2);

                        PdfPCell celECI = new PdfPCell(new Phrase("Cod. Cerdept.", LetSubCabeceras1));
                        celECI.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celECI.BackgroundColor = new BaseColor(69, 170, 242);
                        celECI.HorizontalAlignment = Element.ALIGN_CENTER;
                        tEstEco1Cony.AddCell(celECI);

                        PdfPCell celEC1I = new PdfPCell(new Phrase("Capital", LetSubCabeceras1));
                        celEC1I.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celEC1I.HorizontalAlignment = Element.ALIGN_CENTER;
                        celEC1I.BackgroundColor = new BaseColor(69, 170, 242);
                        tEstEco1Cony.AddCell(celEC1I);

                        PdfPCell celEC2I = new PdfPCell(new Phrase("Interés", LetSubCabeceras1));
                        celEC2I.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celEC2I.HorizontalAlignment = Element.ALIGN_CENTER;
                        celEC2I.BackgroundColor = new BaseColor(69, 170, 242);
                        tEstEco1Cony.AddCell(celEC2I);

                        PdfPCell celEC3I = new PdfPCell(new Phrase("Plazo Días", LetSubCabeceras1));
                        celEC3I.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celEC3I.HorizontalAlignment = Element.ALIGN_CENTER;
                        celEC3I.BackgroundColor = new BaseColor(69, 170, 242);
                        tEstEco1Cony.AddCell(celEC3I);

                        PdfPCell celEC4I = new PdfPCell(new Phrase("Total", LetSubCabeceras1));
                        celEC4I.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celEC4I.HorizontalAlignment = Element.ALIGN_CENTER;
                        celEC4I.BackgroundColor = new BaseColor(69, 170, 242);
                        tEstEco1Cony.AddCell(celEC4I);

                        PdfPCell celEC5I = new PdfPCell(new Phrase("Fec. Capta.", LetSubCabeceras1));
                        celEC5I.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celEC5I.HorizontalAlignment = Element.ALIGN_CENTER;
                        celEC5I.BackgroundColor = new BaseColor(69, 170, 242);
                        tEstEco1Cony.AddCell(celEC5I);

                        PdfPCell celEC6I = new PdfPCell(new Phrase("Fec. Venc.", LetSubCabeceras1));
                        celEC6I.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celEC6I.HorizontalAlignment = Element.ALIGN_CENTER;
                        celEC6I.BackgroundColor = new BaseColor(69, 170, 242);
                        tEstEco1Cony.AddCell(celEC6I);


                        for (int i = 0; i < dsCony.Tables[2].Rows.Count; i++)
                        {
                            PdfPCell celDECI = new PdfPCell(new Phrase(dsCony.Tables[2].Rows[i]["CODIGO_PLAZO"].ToString(), Letdatos));
                            celDECI.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celDECI.HorizontalAlignment = Element.ALIGN_LEFT;
                            tEstEco1Cony.AddCell(celDECI);

                            PdfPCell celDEC1I = new PdfPCell(new Phrase(Convert.ToDecimal(dsCony.Tables[2].Rows[i]["CAPITAL"].ToString()).ToString("###.###,##"), Letdatos));
                            celDEC1I.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celDEC1I.HorizontalAlignment = Element.ALIGN_LEFT;
                            tEstEco1Cony.AddCell(celDEC1I);

                            PdfPCell celDEC2I = new PdfPCell(new Phrase(Convert.ToDecimal(dsCony.Tables[2].Rows[i]["INTERES"].ToString()).ToString("###.###,##"), Letdatos));
                            celDEC2I.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celDEC2I.HorizontalAlignment = Element.ALIGN_CENTER;
                            tEstEco1Cony.AddCell(celDEC2I);

                            PdfPCell celDEC3I = new PdfPCell(new Phrase(dsCony.Tables[2].Rows[0]["DIASPLAZO"].ToString(), Letdatos));
                            celDEC3I.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celDEC3I.HorizontalAlignment = Element.ALIGN_CENTER;
                            tEstEco1Cony.AddCell(celDEC3I);

                            PdfPCell celDEC4I = new PdfPCell(new Phrase(Convert.ToDecimal(dsCony.Tables[2].Rows[i]["TOTAL"].ToString()).ToString("###.###,##"), Letdatos));
                            celDEC4I.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celDEC4I.HorizontalAlignment = Element.ALIGN_CENTER;
                            tEstEco1Cony.AddCell(celDEC4I);

                            PdfPCell celDEC5I = new PdfPCell(new Phrase(Convert.ToDateTime(dsCony.Tables[2].Rows[i]["FECHA_CAPTACION"].ToString()).ToShortDateString(), Letdatos));
                            celDEC5I.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celDEC5I.HorizontalAlignment = Element.ALIGN_CENTER;
                            tEstEco1Cony.AddCell(celDEC5I);

                            PdfPCell celDEC6I = new PdfPCell(new Phrase(Convert.ToDateTime(dsCony.Tables[2].Rows[i]["FECHA_VENCIMIENTO"].ToString()).ToShortDateString(), Letdatos));
                            celDEC6I.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celDEC6I.HorizontalAlignment = Element.ALIGN_CENTER;
                            tEstEco1Cony.AddCell(celDEC6I);

                        }
                        Doc.Add(tEstEco1Cony);
                    }

                    //GARANTIAS DEL SOCIO
                    PdfPTable tEstEco2Cony = new PdfPTable(10);
                    tEstEco2Cony.WidthPercentage = 100;
                    tEstEco2Cony.TotalWidth = page.Width - 90;
                    tEstEco2Cony.HorizontalAlignment = 0;
                    float[] widthstEstEco2Cony = new float[] { .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f };
                    tEstEco2Cony.SetWidths(widthstEstEco2Cony);

                    if (dsCony.Tables[3].Rows.Count > 0)
                    {
                        PdfPCell celECTit3 = new PdfPCell(new Phrase("\n\nGarantias", letraTabla));
                        celECTit3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celECTit3.HorizontalAlignment = Element.ALIGN_LEFT;
                        celECTit3.Colspan = 10;
                        tEstEco2Cony.AddCell(celECTit3);

                        PdfPCell celECG = new PdfPCell(new Phrase("# Crédito", LetSubCabeceras1));
                        celECG.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celECG.BackgroundColor = new BaseColor(69, 170, 242);
                        celECG.HorizontalAlignment = Element.ALIGN_CENTER;
                        tEstEco2Cony.AddCell(celECG);

                        PdfPCell celEC1G = new PdfPCell(new Phrase("Fecha Cred.", LetSubCabeceras1));
                        celEC1G.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celEC1G.HorizontalAlignment = Element.ALIGN_CENTER;
                        celEC1G.BackgroundColor = new BaseColor(69, 170, 242);
                        tEstEco2Cony.AddCell(celEC1G);

                        PdfPCell celEC2G = new PdfPCell(new Phrase("Deudor", LetSubCabeceras1));
                        celEC2G.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celEC2G.HorizontalAlignment = Element.ALIGN_CENTER;
                        celEC2G.BackgroundColor = new BaseColor(69, 170, 242);
                        tEstEco2Cony.AddCell(celEC2G);

                        PdfPCell celEC3G = new PdfPCell(new Phrase("Monto Cred.", LetSubCabeceras1));
                        celEC3G.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celEC3G.HorizontalAlignment = Element.ALIGN_CENTER;
                        celEC3G.BackgroundColor = new BaseColor(69, 170, 242);
                        tEstEco2Cony.AddCell(celEC3G);

                        PdfPCell celEC4G = new PdfPCell(new Phrase("Capital Pag.", LetSubCabeceras1));
                        celEC4G.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celEC4G.HorizontalAlignment = Element.ALIGN_CENTER;
                        celEC4G.BackgroundColor = new BaseColor(69, 170, 242);
                        tEstEco2Cony.AddCell(celEC4G);

                        PdfPCell celEC5G = new PdfPCell(new Phrase("Capital Pend.", LetSubCabeceras1));
                        celEC5G.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celEC5G.HorizontalAlignment = Element.ALIGN_CENTER;
                        celEC5G.BackgroundColor = new BaseColor(69, 170, 242);
                        tEstEco2Cony.AddCell(celEC5G);

                        PdfPCell celEC6G = new PdfPCell(new Phrase("Fec.Prim.Cuota", LetSubCabeceras1));
                        celEC6G.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celEC6G.HorizontalAlignment = Element.ALIGN_CENTER;
                        celEC6G.BackgroundColor = new BaseColor(69, 170, 242);
                        tEstEco2Cony.AddCell(celEC6G);

                        PdfPCell celEC7G = new PdfPCell(new Phrase("Dias Mora", LetSubCabeceras1));
                        celEC7G.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celEC7G.HorizontalAlignment = Element.ALIGN_CENTER;
                        celEC7G.BackgroundColor = new BaseColor(69, 170, 242);
                        tEstEco2Cony.AddCell(celEC7G);

                        PdfPCell celEC8G = new PdfPCell(new Phrase("Mora", LetSubCabeceras1));
                        celEC8G.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celEC8G.HorizontalAlignment = Element.ALIGN_CENTER;
                        celEC8G.BackgroundColor = new BaseColor(69, 170, 242);
                        tEstEco2Cony.AddCell(celEC8G);

                        PdfPCell celEC9G = new PdfPCell(new Phrase("Est.Cred.", LetSubCabeceras1));
                        celEC9G.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celEC9G.HorizontalAlignment = Element.ALIGN_CENTER;
                        celEC9G.BackgroundColor = new BaseColor(69, 170, 242);
                        tEstEco2Cony.AddCell(celEC9G);


                        for (int i = 0; i < dsCony.Tables[3].Rows.Count; i++)
                        {
                            PdfPCell celDECG = new PdfPCell(new Phrase(dsCony.Tables[3].Rows[i]["NUMERO_CREDITO"].ToString(), Letdatos));
                            celDECG.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celDECG.HorizontalAlignment = Element.ALIGN_LEFT;
                            tEstEco2Cony.AddCell(celDECG);

                            PdfPCell celDEC1G = new PdfPCell(new Phrase(Convert.ToDateTime(dsCony.Tables[3].Rows[i]["FECHA_CREDITO"].ToString()).ToShortDateString(), Letdatos));
                            celDEC1G.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celDEC1G.HorizontalAlignment = Element.ALIGN_LEFT;
                            tEstEco2Cony.AddCell(celDEC1G);

                            PdfPCell celDEC2G = new PdfPCell(new Phrase(dsCony.Tables[3].Rows[i]["CODIGO_SOCIO_DEUDOR"].ToString(), Letdatos));
                            celDEC2G.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celDEC2G.HorizontalAlignment = Element.ALIGN_CENTER;
                            tEstEco2Cony.AddCell(celDEC2G);

                            PdfPCell celDEC3G = new PdfPCell(new Phrase(Convert.ToDecimal(dsCony.Tables[3].Rows[0]["MONTO_REAL"].ToString()).ToString("###.###,##"), Letdatos));
                            celDEC3G.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celDEC3G.HorizontalAlignment = Element.ALIGN_CENTER;
                            tEstEco2Cony.AddCell(celDEC3G);

                            PdfPCell celDEC4G = new PdfPCell(new Phrase(Convert.ToDecimal(dsCony.Tables[3].Rows[i]["CAPITAL_PAGADO"].ToString()).ToString("###.###,##"), Letdatos));
                            celDEC4G.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celDEC4G.HorizontalAlignment = Element.ALIGN_CENTER;
                            tEstEco2Cony.AddCell(celDEC4G);

                            PdfPCell celDEC5G = new PdfPCell(new Phrase(Convert.ToDecimal(dsCony.Tables[3].Rows[i]["SALDO_CAPITAL"].ToString()).ToString("###.###,##"), Letdatos));
                            celDEC5G.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celDEC5G.HorizontalAlignment = Element.ALIGN_CENTER;
                            tEstEco2Cony.AddCell(celDEC5G);

                            PdfPCell celDEC6G = new PdfPCell(new Phrase(Convert.ToDateTime(dsCony.Tables[3].Rows[i]["FECHA_PRIMERA_CUOTA"].ToString()).ToShortDateString(), Letdatos));
                            celDEC6G.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celDEC6G.HorizontalAlignment = Element.ALIGN_CENTER;
                            tEstEco2Cony.AddCell(celDEC6G);

                            PdfPCell celDEC7G = new PdfPCell(new Phrase(dsCony.Tables[3].Rows[i]["DIAS_MORA"].ToString(), Letdatos));
                            celDEC7G.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celDEC7G.HorizontalAlignment = Element.ALIGN_CENTER;
                            tEstEco2Cony.AddCell(celDEC7G);

                            PdfPCell celDEC8G = new PdfPCell(new Phrase(dsCony.Tables[3].Rows[i]["MORA"].ToString(), Letdatos));
                            celDEC8G.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celDEC8G.HorizontalAlignment = Element.ALIGN_CENTER;
                            tEstEco2Cony.AddCell(celDEC8G);

                            PdfPCell celDEC9G = new PdfPCell(new Phrase(dsCony.Tables[3].Rows[i]["ESTADO_CRED"].ToString(), Letdatos));
                            celDEC9G.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celDEC9G.HorizontalAlignment = Element.ALIGN_CENTER;
                            tEstEco2Cony.AddCell(celDEC9G);

                        }
                        Doc.Add(tEstEco2Cony);
                    }

                    //Ahorro Smart
                    PdfPTable tEstEco3Cony = new PdfPTable(8);
                    tEstEco3Cony.WidthPercentage = 100;
                    tEstEco3Cony.TotalWidth = page.Width - 90;
                    tEstEco3Cony.HorizontalAlignment = 0;
                    float[] widthstEstEco3Cony = new float[] { .1f, .1f, .1f, .1f, .1f, .1f, .1f, .1f };
                    tEstEco3Cony.SetWidths(widthstEstEco3Cony);

                    if (dsCony.Tables[4].Rows.Count > 0)
                    {
                        PdfPCell celECTit4 = new PdfPCell(new Phrase("\n\nAhorro Smart", letraTabla));
                        celECTit4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celECTit4.HorizontalAlignment = Element.ALIGN_LEFT;
                        celECTit4.Colspan = 8;
                        tEstEco3Cony.AddCell(celECTit4);

                        PdfPCell celECS = new PdfPCell(new Phrase("Código", LetSubCabeceras1));
                        celECS.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celECS.BackgroundColor = new BaseColor(69, 170, 242);
                        celECS.HorizontalAlignment = Element.ALIGN_CENTER;
                        tEstEco3Cony.AddCell(celECS);

                        PdfPCell celEC1S = new PdfPCell(new Phrase("Capital", LetSubCabeceras1));
                        celEC1S.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celEC1S.HorizontalAlignment = Element.ALIGN_CENTER;
                        celEC1S.BackgroundColor = new BaseColor(69, 170, 242);
                        tEstEco3Cony.AddCell(celEC1S);

                        PdfPCell celEC2S = new PdfPCell(new Phrase("Tasa Interés", LetSubCabeceras1));
                        celEC2S.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celEC2S.HorizontalAlignment = Element.ALIGN_CENTER;
                        celEC2S.BackgroundColor = new BaseColor(69, 170, 242);
                        tEstEco3Cony.AddCell(celEC2S);

                        PdfPCell celEC3S = new PdfPCell(new Phrase("Interés al Día", LetSubCabeceras1));
                        celEC3S.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celEC3S.HorizontalAlignment = Element.ALIGN_CENTER;
                        celEC3S.BackgroundColor = new BaseColor(69, 170, 242);
                        tEstEco3Cony.AddCell(celEC3S);

                        PdfPCell celEC4S = new PdfPCell(new Phrase("Interés Por Ganar", LetSubCabeceras1));
                        celEC4S.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celEC4S.HorizontalAlignment = Element.ALIGN_CENTER;
                        celEC4S.BackgroundColor = new BaseColor(69, 170, 242);
                        tEstEco3Cony.AddCell(celEC4S);

                        PdfPCell celEC5S = new PdfPCell(new Phrase("Días Plazo", LetSubCabeceras1));
                        celEC5S.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celEC5S.HorizontalAlignment = Element.ALIGN_CENTER;
                        celEC5S.BackgroundColor = new BaseColor(69, 170, 242);
                        tEstEco3Cony.AddCell(celEC5S);

                        PdfPCell celEC6S = new PdfPCell(new Phrase("Total", LetSubCabeceras1));
                        celEC6S.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celEC6S.HorizontalAlignment = Element.ALIGN_CENTER;
                        celEC6S.BackgroundColor = new BaseColor(69, 170, 242);
                        tEstEco3Cony.AddCell(celEC6S);

                        PdfPCell celEC7S = new PdfPCell(new Phrase("Fec.Vencimiento", LetSubCabeceras1));
                        celEC7S.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celEC7S.HorizontalAlignment = Element.ALIGN_CENTER;
                        celEC7S.BackgroundColor = new BaseColor(69, 170, 242);
                        tEstEco3Cony.AddCell(celEC7S);

                        for (int i = 0; i < dsCony.Tables[4].Rows.Count; i++)
                        {
                            PdfPCell celDECS = new PdfPCell(new Phrase(dsCony.Tables[4].Rows[i]["CODIGO_AHORRO_MOVIL"].ToString(), Letdatos));
                            celDECS.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celDECS.HorizontalAlignment = Element.ALIGN_CENTER;
                            tEstEco3Cony.AddCell(celDECS);

                            PdfPCell celDEC1S = new PdfPCell(new Phrase(Convert.ToDecimal(dsCony.Tables[4].Rows[0]["CAPITAL"].ToString()).ToString("###.###,##"), Letdatos));
                            celDEC1S.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celDEC1S.HorizontalAlignment = Element.ALIGN_CENTER;
                            tEstEco3Cony.AddCell(celDEC1S);

                            PdfPCell celDEC2S = new PdfPCell(new Phrase(dsCony.Tables[4].Rows[i]["TASA_INTERES"].ToString(), Letdatos));
                            celDEC2S.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celDEC2S.HorizontalAlignment = Element.ALIGN_CENTER;
                            tEstEco3Cony.AddCell(celDEC2S);

                            PdfPCell celDEC3S = new PdfPCell(new Phrase(dsCony.Tables[4].Rows[i]["INTERES"].ToString(), Letdatos));
                            celDEC3S.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celDEC3S.HorizontalAlignment = Element.ALIGN_CENTER;
                            tEstEco3Cony.AddCell(celDEC3S);

                            PdfPCell celDEC4S = new PdfPCell(new Phrase(dsCony.Tables[4].Rows[i]["interes_por_ganar"].ToString(), Letdatos));
                            celDEC4S.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celDEC4S.HorizontalAlignment = Element.ALIGN_CENTER;
                            tEstEco3Cony.AddCell(celDEC4S);

                            PdfPCell celDEC5S = new PdfPCell(new Phrase(dsCony.Tables[4].Rows[i]["DIAS_PLAZO"].ToString(), Letdatos));
                            celDEC5S.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celDEC5S.HorizontalAlignment = Element.ALIGN_CENTER;
                            tEstEco3Cony.AddCell(celDEC5S);

                            PdfPCell celDEC6S = new PdfPCell(new Phrase(Convert.ToDecimal(dsCony.Tables[4].Rows[0]["TOTAL"].ToString()).ToString("###.###,##"), Letdatos));
                            celDEC6S.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celDEC6S.HorizontalAlignment = Element.ALIGN_CENTER;
                            tEstEco3Cony.AddCell(celDEC6S);

                            PdfPCell celDEC7S = new PdfPCell(new Phrase(Convert.ToDateTime(dsCony.Tables[4].Rows[i]["FECHA_VENCIMIENTO"].ToString()).ToShortDateString(), Letdatos));
                            celDEC7S.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                            celDEC7S.HorizontalAlignment = Element.ALIGN_CENTER;
                            tEstEco3Cony.AddCell(celDEC7S);

                        }
                        Doc.Add(tEstEco3Cony);
                    }




                }
                catch (Exception ex)
                { }
            }
            #endregion


            #region Movimientos del socio 3 ultimos meses Conyuge
           //Doc.NewPage();
            try
            {
                Font letravalor2 = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);
                Font letravalorTot = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                Font letravalorPat = FontFactory.GetFont(FontFactory.TIMES, 11, Font.BOLD);
                Font letraDetalle = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);
                

                DataSet dsConyCuentas = (new clsMantenimiento((objGeneral)Session["servidor"])).devuelveEstadoEconomicoSiniestro(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                  lblCodigoSocioConyuge.Text, txtFechaFallecimiento.Text, out sCodSucPer, out sNomSucPer,
                                                  out sCodAgenPer, out sNomAgenPer, out sNumID, out sCamSucur, out sMenCamSucur,
                                                  out NombreSocio, out sCodigoSocioConyuge, out sMensajeria, out sError);

                if (sError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sError);
                    return;
                }

                string sProductoAhoCy = "", sProductoCertCy = "", sCtaAhoCy = "", sCtaCertCy = "", sFechaIniConyCert="";
             
                for (int i = 0; i < dsConyCuentas.Tables[0].Rows.Count; i++)
                {
                    PdfPTable tTitulos = new PdfPTable(4);                 
                    tTitulos.WidthPercentage = 100;                        
                    tTitulos.HorizontalAlignment = 0;
                    float[] widthstTitulos = new float[] { .08f, .2f, .1f, .1f };     
                    tTitulos.SetWidths(widthstTitulos);                            
                    tTitulos.SpacingBefore = 5f;
                    tTitulos.SpacingAfter = 5f;

                    PdfPTable tcabest = new PdfPTable(4);
                    tcabest.WidthPercentage = 100; 
                    tcabest.HorizontalAlignment = 0;
                    float[] widthstcabest = new float[] { .08f, .2f, .1f, .1f }; 
                    tcabest.SetWidths(widthstcabest);
                    tcabest.SpacingBefore = 05f;

                    PdfPTable tcab1 = new PdfPTable(6);
                    tcab1.WidthPercentage = 100;       
                    tcab1.HorizontalAlignment = 0;
                    float[] widthstcab1 = new float[] { .08f, .08f, .08f, .08f, .08f, .08f };
                    tcab1.SetWidths(widthstcab1);
                    tcab1.SpacingBefore = 05f;
                    tcab1.SpacingAfter = 03f;

                    PdfPTable tCabCal = new PdfPTable(7);
                    tCabCal.WidthPercentage = 100;
                    tCabCal.TotalWidth = page.Width - 90;
                    tCabCal.HorizontalAlignment = 0;
                    float[] widthsa = new float[] { .05f, .08f, .1f, .3f, .1f, .09f, .1f };
                    tCabCal.SetWidths(widthsa);

                    PdfPTable tRecuadro = new PdfPTable(2);
                    tRecuadro.WidthPercentage = 100;
                    tRecuadro.TotalWidth = page.Width - 90;
                    float[] widthstRecuadro = new float[] { .4f, .1f };
                    tRecuadro.SetWidths(widthstRecuadro);

					if (dsConyCuentas.Tables[0].Rows[i]["DESCRIPCION"].ToString() == "AHORROS A LA VISTA")
                    {
                        PdfPTable tDetCal = new PdfPTable(7);
                        tDetCal.WidthPercentage = 100;
                        tDetCal.TotalWidth = page.Width - 90;
                        tDetCal.HorizontalAlignment = 0;
                        float[] widthstDetCal = new float[] { .05f, .08f, .1f, .3f, .1f, .09f, .1f };
                        tDetCal.SetWidths(widthstDetCal);
                        tDetCal.SpacingBefore = 1f;

                        PdfPTable ttotales = new PdfPTable(7);
                        ttotales.WidthPercentage = 100;
                        ttotales.TotalWidth = page.Width - 90;
                        ttotales.HorizontalAlignment = 0;
                        float[] widthsttotales = new float[] { .05f, .08f, .1f, .3f, .1f, .09f, .1f };
                        ttotales.SetWidths(widthsttotales);
                        tDetCal.SpacingAfter = 10f;
                        tDetCal.SpacingBefore = 10f;

                        sProductoAhoCy = dsConyCuentas.Tables[0].Rows[i]["DESCRIPCION"].ToString();
                        sCtaAhoCy = dsConyCuentas.Tables[0].Rows[i]["CUEN_NUMERO_CUENTA"].ToString();

                        DataSet dtAho = (new clsEstadoCuenta((objGeneral)Session["servidor"])).CargarDatosMovimientosSocios(
                        ((objUsario)Session["usuarios"]).SCodigoEmp, "1", "1", "1", sCtaAhoCy,
                        Convert.ToDateTime(txtFechaFallecimiento.Text).AddDays(-90).ToString(clsVariables.SFormatoFecha),
                        Convert.ToDateTime(txtFechaFallecimiento.Text).ToString(clsVariables.SFormatoFecha), out sError);

                        PdfPCell celd1est = new PdfPCell(new Phrase("ESTADO DE CUENTA \n", letravalorPat));
                        celd1est.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd1est.HorizontalAlignment = Element.ALIGN_CENTER;
                        celd1est.Colspan = 4;

                        PdfPCell celd1aest = new PdfPCell(new Phrase("PRODUCTO: ", letravalorPat));
                        celd1aest.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd1aest.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celd1b = new PdfPCell(new Phrase(sProductoAhoCy, letravalorPat));
                        celd1b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd1b.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celd1c = new PdfPCell(new Phrase("CUENTA: ", letravalorPat));
                        celd1c.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd1c.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celd1d = new PdfPCell(new Phrase(sCtaAhoCy, letravalorPat));
                        celd1d.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd1d.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celd2est = new PdfPCell(new Phrase("Socio(a) : ", letravalor2));
                        celd2est.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd2est.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celd2.Colspan = 3;

                        PdfPCell celd3est = new PdfPCell(new Phrase(NombreSocio, letravalor2));
                        celd3est.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd3est.HorizontalAlignment = Element.ALIGN_LEFT;
                        // celd3.Colspan = 3;

                        PdfPCell celd4 = new PdfPCell(new Phrase("C.I. / RUC: ", letravalor2));
                        celd4.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd4.HorizontalAlignment = Element.ALIGN_LEFT;
                        // celd4.Colspan = 3;

                        PdfPCell celd5 = new PdfPCell(new Phrase(sNumID, letravalor2));
                        celd5.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd5.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celd5.Colspan = 3;

                        PdfPCell celd6 = new PdfPCell(new Phrase("Fecha desde: ", letravalor2));
                        celd6.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd6.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celd2.Colspan = 3;

                        PdfPCell celd7 = new PdfPCell(new Phrase(Convert.ToDateTime(txtFechaFallecimiento.Text).AddDays(-90).ToString(clsVariables.SFormatoFecha), letravalor2));
                        celd7.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd7.HorizontalAlignment = Element.ALIGN_LEFT;
                        // celd3.Colspan = 3;

                        PdfPCell celd8 = new PdfPCell(new Phrase("Fecha hasta: ", letravalor2));
                        celd8.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd8.HorizontalAlignment = Element.ALIGN_LEFT;

                        PdfPCell celd9 = new PdfPCell(new Phrase(Convert.ToDateTime(txtFechaFallecimiento.Text).ToString(clsVariables.SFormatoFecha), letravalor2));
                        celd9.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd9.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celd5.Colspan = 3;


                        PdfPCell celd10 = new PdfPCell(new Phrase("Saldo Disponible: ", letravalor2));
                        celd10.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd10.HorizontalAlignment = Element.ALIGN_LEFT;
                        // celd4.Colspan = 3;

                        PdfPCell celd11 = new PdfPCell(new Phrase(dtAho.Tables[0].Rows[0]["SALDO_DISPONIBLE"].ToString(), letravalor2));
                        celd11.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd11.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celd5.Colspan = 3;

                        PdfPCell celd12 = new PdfPCell(new Phrase("Saldo Bloqueado: ", letravalor2));
                        celd12.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd12.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celd12.Colspan = 4;

                        PdfPCell celd13 = new PdfPCell(new Phrase(dtAho.Tables[0].Rows[0]["SALDO_BLOQUEADO"].ToString(), letravalor2));
                        celd13.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd13.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celd13.Colspan = 1;

                        PdfPCell celd14 = new PdfPCell(new Phrase("Saldo Total:", letravalor2));
                        celd14.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd14.HorizontalAlignment = Element.ALIGN_LEFT;
                        //  celd14.Colspan = 4;

                        PdfPCell celd14a = new PdfPCell(new Phrase(Convert.ToDecimal(dtAho.Tables[0].Rows[0]["SALDO_TOTAL"].ToString()).ToString("###,##0.00"), letravalor2));
                        celd14a.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd14a.HorizontalAlignment = Element.ALIGN_LEFT;
                        //celd14a.Colspan = 4;

                        PdfPCell celd14b = new PdfPCell(new Phrase("Saldo Inicial:  " + dtAho.Tables[0].Rows[0]["SALDOINCIAL"].ToString(), letravalorPat));
                        celd14b.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd14b.HorizontalAlignment = Element.ALIGN_RIGHT;
                        celd14b.Colspan = 6;

                        PdfPCell celd14c = new PdfPCell(new Phrase("DETALLE DE MOVIMIENTOS", letraDetalle));
                        celd14c.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd14c.HorizontalAlignment = Element.ALIGN_CENTER;
                        celd14c.Colspan = 6;

                        tTitulos.AddCell(celd1est);
                        tTitulos.AddCell(celd1aest);
                        tTitulos.AddCell(celd1b);
                        tTitulos.AddCell(celd1c);
                        tTitulos.AddCell(celd1d);

                        Doc.Add(tTitulos);

                        tcabest.AddCell(celd2est);
                        tcabest.AddCell(celd3est);
                        tcabest.AddCell(celd4);
                        tcabest.AddCell(celd5);
                        tcabest.AddCell(celd6);
                        tcabest.AddCell(celd7);
                        tcabest.AddCell(celd8);
                        tcabest.AddCell(celd9);


                        PdfPCell celVacia = new PdfPCell((tcabest));
                        celVacia.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celVacia.HorizontalAlignment = Element.ALIGN_CENTER;
                        celVacia.BorderWidth = 1f;
                        celVacia.Padding = 1;
                        celVacia.PaddingTop = 1;
                        celVacia.HorizontalAlignment = Element.ALIGN_CENTER;
                        celVacia.Colspan = 2;
                        tRecuadro.AddCell(celVacia);
                        Doc.Add(tRecuadro);

                        tcab1.AddCell(celd10);
                        tcab1.AddCell(celd11);
                        tcab1.AddCell(celd12);
                        tcab1.AddCell(celd13);
                        tcab1.AddCell(celd14);
                        tcab1.AddCell(celd14a);
                        tcab1.AddCell(celd14b);
                        tcab1.AddCell(celd14c);

                        Doc.Add(tcab1);
                        /////************** FIN CABECERA ******************************

                        /////**************INICIO DETALLE ******************************



                        PdfPCell celd15 = new PdfPCell(new Phrase("Orden", letravalor2));
                        celd15.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd15.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celd15.HorizontalAlignment = Element.ALIGN_CENTER;
                        PdfPCell celd16 = new PdfPCell(new Phrase("Fecha", letravalor2));
                        celd16.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd16.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celd16.HorizontalAlignment = Element.ALIGN_CENTER;
                        PdfPCell celd17 = new PdfPCell(new Phrase("Nro.Doc", letravalor2));
                        celd17.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd17.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celd17.HorizontalAlignment = Element.ALIGN_CENTER;
                        PdfPCell celd18 = new PdfPCell(new Phrase("Descripción", letravalor2));
                        celd18.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd18.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celd18.HorizontalAlignment = Element.ALIGN_CENTER;
                        PdfPCell celd19 = new PdfPCell(new Phrase("Depósitos", letravalor2));
                        celd19.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd19.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celd19.HorizontalAlignment = Element.ALIGN_CENTER;
                        PdfPCell celd20 = new PdfPCell(new Phrase("Retiros", letravalor2));
                        celd20.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd20.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celd20.HorizontalAlignment = Element.ALIGN_CENTER;
                        PdfPCell celd21 = new PdfPCell(new Phrase("Saldos", letravalor2));
                        celd21.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd21.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                        celd21.HorizontalAlignment = Element.ALIGN_CENTER;

                        tCabCal.AddCell(celd15);
                        tCabCal.AddCell(celd16);
                        tCabCal.AddCell(celd17);
                        tCabCal.AddCell(celd18);
                        tCabCal.AddCell(celd19);
                        tCabCal.AddCell(celd20);
                        tCabCal.AddCell(celd21);
                        Doc.Add(tCabCal);

                        DataTable dt = (DataTable)ViewState["transacciones"];

                        //********************INICIO DETALLE*****************************

                        decimal v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0;
                        ///movimientos de ahorros
                        ///

                        for (int j = 0; j < dtAho.Tables[1].Rows.Count; j++)//for (int i = 0; i < dt.Rows.Count; i++)
                        {

                            PdfPCell celd22 = new PdfPCell(new Phrase((j + 1).ToString(), letravalor2));
                            celd22.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd22.HorizontalAlignment = Element.ALIGN_CENTER;

                            PdfPCell celd23 = new PdfPCell(new Phrase(Convert.ToDateTime(dtAho.Tables[1].Rows[j]["fecha_transa"].ToString()).ToShortDateString(), letravalor2));
                            celd23.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd23.HorizontalAlignment = Element.ALIGN_LEFT;

                            PdfPCell celd24 = new PdfPCell(new Phrase(dtAho.Tables[1].Rows[j]["num_movimiento"].ToString().PadLeft(3, ' '), letravalor2));
                            celd24.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd24.HorizontalAlignment = Element.ALIGN_LEFT;

                            PdfPCell celd28 = new PdfPCell(new Phrase(dtAho.Tables[1].Rows[j]["concepto"].ToString(), letravalor2));
                            celd28.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd28.HorizontalAlignment = Element.ALIGN_LEFT;

                            PdfPCell celd25 = new PdfPCell(new Phrase((dtAho.Tables[1].Rows[j]["deposito"].ToString()).PadLeft(6, ' '), letravalor2));
                            celd25.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd25.HorizontalAlignment = Element.ALIGN_RIGHT;

                            PdfPCell celd26 = new PdfPCell(new Phrase((dtAho.Tables[1].Rows[j]["retiro"].ToString()).PadLeft(6, ' '), letravalor2));
                            celd26.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd26.HorizontalAlignment = Element.ALIGN_RIGHT;

                            PdfPCell celd27 = new PdfPCell(new Phrase(dtAho.Tables[1].Rows[j]["saldo"].ToString(), letravalor2));
                            celd27.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd27.HorizontalAlignment = Element.ALIGN_RIGHT;

                            tDetCal.AddCell(celd22);
                            tDetCal.AddCell(celd23);
                            tDetCal.AddCell(celd24);
                            tDetCal.AddCell(celd28);
                            tDetCal.AddCell(celd25);
                            tDetCal.AddCell(celd26);
                            tDetCal.AddCell(celd27);

                            try
                            {
                                v1 = v1 + Convert.ToDecimal(dtAho.Tables[1].Rows[j]["deposito"].ToString().Trim());//total depositos
                                v2 = v2 + Convert.ToDecimal(dtAho.Tables[1].Rows[j]["retiro"].ToString().Trim());//total retiros

                            }
                            catch { }

                        }

                        PdfPTable tRecuadro1Est = new PdfPTable(2);
                        tRecuadro1Est.WidthPercentage = 100;
                        tRecuadro1Est.TotalWidth = page.Width - 90;
                        float[] widthstRecuadro1Est = new float[] { .4f, .1f };
                        tRecuadro1Est.SetWidths(widthstRecuadro1Est);


                        PdfPCell celVacia1 = new PdfPCell((tDetCal));
                        celVacia1.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celVacia1.HorizontalAlignment = Element.ALIGN_CENTER;
                        celVacia1.BorderWidth = 1;
                        celVacia1.Padding = 1;
                        celVacia1.PaddingTop = 1;
                        celVacia1.HorizontalAlignment = Element.ALIGN_CENTER;
                        celVacia1.Colspan = 2;
                        tRecuadro1Est.AddCell(celVacia1);

                        Doc.Add(tRecuadro1Est);

                        //********************FIN DETALLE*****************************

                        //**********************INICIO PIE DE PAGINA********************

                        PdfPCell celd29 = new PdfPCell(new Phrase(" ", letravalorTot));
                        celd29.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd29.HorizontalAlignment = Element.ALIGN_RIGHT;

                        PdfPCell celd30 = new PdfPCell(new Phrase(" ", letravalorTot));
                        celd30.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd30.HorizontalAlignment = Element.ALIGN_RIGHT;

                        PdfPCell celd34 = new PdfPCell(new Phrase(" ", letravalorTot));
                        celd34.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd34.HorizontalAlignment = Element.ALIGN_RIGHT;


                        PdfPCell celd31 = new PdfPCell(new Phrase("TOTALES: ", letravalorTot));
                        celd31.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd31.HorizontalAlignment = Element.ALIGN_RIGHT;

                        PdfPCell celd32 = new PdfPCell(new Phrase(Convert.ToDecimal(v1).ToString("###,##0.00").PadLeft(10, ' '), letravalorTot));
                        celd32.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd32.HorizontalAlignment = Element.ALIGN_RIGHT;

                        PdfPCell celd33 = new PdfPCell(new Phrase(Convert.ToDecimal(v2).ToString("###,##0.00"), letravalorTot));
                        celd33.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd33.HorizontalAlignment = Element.ALIGN_RIGHT;

                        PdfPCell celd35 = new PdfPCell(new Phrase(" ", letravalorTot));
                        celd35.BorderColor = iTextSharp.text.BaseColor.BLACK;
                        celd35.HorizontalAlignment = Element.ALIGN_RIGHT;

                        ttotales.AddCell(celd29);
                        ttotales.AddCell(celd30);
                        ttotales.AddCell(celd34);
                        ttotales.AddCell(celd31);
                        ttotales.AddCell(celd32);
                        ttotales.AddCell(celd33);
                        ttotales.AddCell(celd35);
                        //ttotales.AddCell(celd36);
                        //ttotales.AddCell(celd37);
                        Doc.Add(ttotales);

                    }

                }


                ///movimientos de certificados de deposito Conyuge
                ///
                PdfPTable tDetCalCert = new PdfPTable(7);
                tDetCalCert.WidthPercentage = 100;
                tDetCalCert.TotalWidth = page.Width - 90;
                tDetCalCert.HorizontalAlignment = 0;
                float[] widthstDetCalCert = new float[] { .05f, .08f, .1f, .3f, .1f, .09f, .1f };
                tDetCalCert.SetWidths(widthstDetCalCert);
                tDetCalCert.SpacingBefore = 1f;

                PdfPTable ttotalesCert = new PdfPTable(7);
                ttotalesCert.WidthPercentage = 100;
                ttotalesCert.TotalWidth = page.Width - 90;
                ttotalesCert.HorizontalAlignment = 0;
                float[] widthsttotalesCert = new float[] { .05f, .08f, .1f, .3f, .1f, .09f, .1f };
                ttotalesCert.SetWidths(widthsttotalesCert);
                tDetCalCert.SpacingAfter = 10f;
                tDetCalCert.SpacingBefore = 10f;

                PdfPTable tpie = new PdfPTable(3);
                tpie.WidthPercentage = 100;
                tpie.TotalWidth = page.Width - 120;
                tpie.LockedWidth = true;
                tpie.HorizontalAlignment = 0;
                float[] widthstpie = new float[] { .2f, .3f, .1f };
                tpie.SetWidths(widthstpie);
                tpie.SpacingBefore = 10f;

                PdfPTable tRecuadroCert = new PdfPTable(2);
                tRecuadroCert.WidthPercentage = 100;
                tRecuadroCert.TotalWidth = page.Width - 90;
                float[] widthstRecuadroCert = new float[] { .4f, .1f };
                tRecuadroCert.SetWidths(widthstRecuadroCert);

                PdfPTable tRecuadro1Est2 = new PdfPTable(2);
                tRecuadro1Est2.WidthPercentage = 100;
                tRecuadro1Est2.TotalWidth = page.Width - 90;
                float[] widthstRecuadro1Est2 = new float[] { .4f, .1f };
                tRecuadro1Est2.SetWidths(widthstRecuadro1Est2);

                /////**************INICIO CABECERA******************************

                

                PdfPTable tTitulosCert = new PdfPTable(4);
                tTitulosCert.WidthPercentage = 100;
                tTitulosCert.HorizontalAlignment = 0;
                float[] widthstTitulosCert = new float[] { .08f, .2f, .1f, .1f };
                tTitulosCert.SetWidths(widthstTitulosCert);
                tTitulosCert.SpacingBefore = 5f;
                tTitulosCert.SpacingAfter = 5f;

                PdfPTable tcabestCert = new PdfPTable(4);
                tcabestCert.WidthPercentage = 100;
                tcabestCert.HorizontalAlignment = 0;
                float[] widthstcabestCert = new float[] { .08f, .2f, .1f, .1f };
                tcabestCert.SetWidths(widthstcabestCert);
                tcabestCert.SpacingBefore = 05f;
                //tfinf.SpacingAfter = 30f;

                PdfPTable tcab1Cert = new PdfPTable(6);
                tcab1Cert.WidthPercentage = 100;
                tcab1Cert.HorizontalAlignment = 0;
                float[] widthstcab1Cert = new float[] { .08f, .08f, .08f, .08f, .08f, .08f };
                tcab1Cert.SetWidths(widthstcab1Cert);
                tcab1Cert.SpacingBefore = 05f;
                tcab1Cert.SpacingAfter = 03f;

                PdfPTable tCabCalCert = new PdfPTable(7);
                tCabCalCert.WidthPercentage = 100;
                tCabCalCert.TotalWidth = page.Width - 90;
                tCabCalCert.HorizontalAlignment = 0;
                float[] widthsaCert = new float[] { .05f, .08f, .1f, .3f, .1f, .09f, .1f };
                tCabCalCert.SetWidths(widthsaCert);

                DataSet dtCert = null;

                for (int i = 0; i < dsConyCuentas.Tables[0].Rows.Count; i++)
                {
                    if (dsConyCuentas.Tables[0].Rows[i]["DESCRIPCION"].ToString() == "CERTIFICADOS")
                    {
                        sProductoCertCy = dsConyCuentas.Tables[0].Rows[i]["DESCRIPCION"].ToString();
                        sCtaCertCy = dsConyCuentas.Tables[0].Rows[i]["CUEN_NUMERO_CUENTA"].ToString();
                        sFechaIniConyCert = dsConyCuentas.Tables[0].Rows[i]["FECHA_APERTURA"].ToString();

                         dtCert = (new clsEstadoCuenta((objGeneral)Session["servidor"])).CargarDatosMovimientosSocios(
                        ((objUsario)Session["usuarios"]).SCodigoEmp, "1", "1", "2", sCtaCertCy,
                        Convert.ToDateTime("01/01/1900").ToString(clsVariables.SFormatoFecha),
                        Convert.ToDateTime(DateTime.Now).ToString(clsVariables.SFormatoFecha), out sError);
                    }
                }

				PdfPCell celd1aestCert = new PdfPCell(new Phrase("PRODUCTO: ", letravalorPat));
                celd1aestCert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1aestCert.HorizontalAlignment = Element.ALIGN_LEFT;
                tTitulosCert.AddCell(celd1aestCert);

                PdfPCell celd1bCert = new PdfPCell(new Phrase(sProductoCertCy, letravalorPat));
                celd1bCert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1bCert.HorizontalAlignment = Element.ALIGN_LEFT;
                tTitulosCert.AddCell(celd1bCert);

                PdfPCell celd1cCert = new PdfPCell(new Phrase("CUENTA: ", letravalorPat));
                celd1cCert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1cCert.HorizontalAlignment = Element.ALIGN_LEFT;
                tTitulosCert.AddCell(celd1cCert);

                PdfPCell celd1dCert = new PdfPCell(new Phrase(sCtaCertCy, letravalorPat));
                celd1dCert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1dCert.HorizontalAlignment = Element.ALIGN_LEFT;
                tTitulosCert.AddCell(celd1dCert);

                Doc.Add(tTitulosCert);


                PdfPCell celd2estCert = new PdfPCell(new Phrase("Socio(a) : ", letravalor2));
                celd2estCert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd2estCert.HorizontalAlignment = Element.ALIGN_LEFT;
                //celd2.Colspan = 3;
                tcabestCert.AddCell(celd2estCert);

                PdfPCell celd3estCert = new PdfPCell(new Phrase(NombreSocio, letravalor2));
                celd3estCert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd3estCert.HorizontalAlignment = Element.ALIGN_LEFT;
                // celd3.Colspan = 3;
                tcabestCert.AddCell(celd3estCert);

                PdfPCell celd4Cert = new PdfPCell(new Phrase("C.I. / RUC: ", letravalor2));
                celd4Cert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd4Cert.HorizontalAlignment = Element.ALIGN_LEFT;
                // celd4.Colspan = 3;
                tcabestCert.AddCell(celd4Cert);


                PdfPCell celd5Cert = new PdfPCell(new Phrase(sNumID, letravalor2));
                celd5Cert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd5Cert.HorizontalAlignment = Element.ALIGN_LEFT;
                //celd5.Colspan = 3;
                tcabestCert.AddCell(celd5Cert);

                PdfPCell celd6Cert = new PdfPCell(new Phrase("Fecha desde: ", letravalor2));
                celd6Cert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd6Cert.HorizontalAlignment = Element.ALIGN_LEFT;
                //celd2.Colspan = 3;
                tcabestCert.AddCell(celd6Cert);
                
                PdfPCell celd7Cert = new PdfPCell(new Phrase(Convert.ToDateTime(sFechaIniConyCert).ToString(clsVariables.SFormatoFecha), letravalor2));
                celd7Cert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd7Cert.HorizontalAlignment = Element.ALIGN_LEFT;
                // celd3.Colspan = 3;
                tcabestCert.AddCell(celd7Cert);

                PdfPCell celd8Cert = new PdfPCell(new Phrase("Fecha hasta: ", letravalor2));
                celd8Cert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd8Cert.HorizontalAlignment = Element.ALIGN_LEFT;
                tcabestCert.AddCell(celd8Cert);

                PdfPCell celd9Cert = new PdfPCell(new Phrase(Convert.ToDateTime(sFechaIniConyCert).ToString(clsVariables.SFormatoFecha), letravalor2));
                celd9Cert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd9Cert.HorizontalAlignment = Element.ALIGN_LEFT;
                //celd5.Colspan = 3;
                tcabestCert.AddCell(celd9Cert);

                PdfPCell celd10Cert = new PdfPCell(new Phrase("Saldo Disponible: ", letravalor2));
                celd10Cert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd10Cert.HorizontalAlignment = Element.ALIGN_LEFT;
                // celd4.Colspan = 3;
                tcab1Cert.AddCell(celd10Cert);

                PdfPCell celd11Cert = new PdfPCell(new Phrase(dtCert.Tables[0].Rows[0]["SALDO_DISPONIBLE"].ToString(), letravalor2));
                celd11Cert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd11Cert.HorizontalAlignment = Element.ALIGN_LEFT;
                //celd5.Colspan = 3;
                tcab1Cert.AddCell(celd11Cert);

                PdfPCell celd12Cert = new PdfPCell(new Phrase("Saldo Bloqueado: ", letravalor2));
                celd12Cert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd12Cert.HorizontalAlignment = Element.ALIGN_LEFT;
                //celd12.Colspan = 4;
                tcab1Cert.AddCell(celd12Cert);

                PdfPCell celd13Cert = new PdfPCell(new Phrase(dtCert.Tables[0].Rows[0]["SALDO_BLOQUEADO"].ToString(), letravalor2));
                celd13Cert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd13Cert.HorizontalAlignment = Element.ALIGN_LEFT;
                //celd13.Colspan = 1;
                tcab1Cert.AddCell(celd13Cert);

                PdfPCell celd14Cert = new PdfPCell(new Phrase("Saldo Total:", letravalor2));
                celd14Cert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd14Cert.HorizontalAlignment = Element.ALIGN_LEFT;
                //  celd14.Colspan = 4;
                tcab1Cert.AddCell(celd14Cert);

                PdfPCell celd14aCert = new PdfPCell(new Phrase(dtCert.Tables[0].Rows[0]["SALDO_TOTAL"].ToString(), letravalor2));
                celd14aCert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd14aCert.HorizontalAlignment = Element.ALIGN_LEFT;
                //celd14a.Colspan = 4;
                tcab1Cert.AddCell(celd14aCert);

                PdfPCell celd14bCert = new PdfPCell(new Phrase("Saldo Inicial:  " + dtCert.Tables[0].Rows[0]["SALDOINCIAL"].ToString(), letravalorPat));
                celd14bCert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd14bCert.HorizontalAlignment = Element.ALIGN_RIGHT;
                celd14bCert.Colspan = 6;
                tcab1Cert.AddCell(celd14bCert);

                PdfPCell celd14cCert = new PdfPCell(new Phrase("DETALLE DE MOVIMIENTOS", letraDetalle));
                celd14cCert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd14cCert.HorizontalAlignment = Element.ALIGN_CENTER;
                celd14cCert.Colspan = 6;
                tcab1Cert.AddCell(celd14cCert);

                PdfPCell celVacia2 = new PdfPCell((tcabestCert));
                celVacia2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celVacia2.HorizontalAlignment = Element.ALIGN_CENTER;
                celVacia2.BorderWidth = 1f;
                celVacia2.Padding = 1;
                celVacia2.PaddingTop = 1;
                celVacia2.HorizontalAlignment = Element.ALIGN_CENTER;
                celVacia2.Colspan = 2;
                tRecuadroCert.AddCell(celVacia2);

                Doc.Add(tRecuadroCert);
                Doc.Add(tcab1Cert);

                /////************** FIN CABECERA ******************************
                /////**************INICIO DETALLE ******************************

                PdfPCell celd15Cert = new PdfPCell(new Phrase("Orden", letravalor2));
                celd15Cert.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd15Cert.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd15Cert.HorizontalAlignment = Element.ALIGN_CENTER;
                PdfPCell celd16Cert = new PdfPCell(new Phrase("Fecha", letravalor2));
                celd16Cert.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd16Cert.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd16Cert.HorizontalAlignment = Element.ALIGN_CENTER;
                PdfPCell celd17Cert = new PdfPCell(new Phrase("Nro.Doc", letravalor2));
                celd17Cert.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd17Cert.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd17Cert.HorizontalAlignment = Element.ALIGN_CENTER;
                PdfPCell celd18Cert = new PdfPCell(new Phrase("Descripción", letravalor2));
                celd18Cert.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd18Cert.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd18Cert.HorizontalAlignment = Element.ALIGN_CENTER;
                PdfPCell celd19Cert = new PdfPCell(new Phrase("Depósitos", letravalor2));
                celd19Cert.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd19Cert.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd19Cert.HorizontalAlignment = Element.ALIGN_CENTER;
                PdfPCell celd20Cert = new PdfPCell(new Phrase("Retiros", letravalor2));
                celd20Cert.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd20Cert.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd20Cert.HorizontalAlignment = Element.ALIGN_CENTER;
                PdfPCell celd21Cert = new PdfPCell(new Phrase("Saldos", letravalor2));
                celd21Cert.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd21Cert.BackgroundColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd21Cert.HorizontalAlignment = Element.ALIGN_CENTER;

                tCabCalCert.AddCell(celd15Cert);
                tCabCalCert.AddCell(celd16Cert);
                tCabCalCert.AddCell(celd17Cert);
                tCabCalCert.AddCell(celd18Cert);
                tCabCalCert.AddCell(celd19Cert);
                tCabCalCert.AddCell(celd20Cert);
                tCabCalCert.AddCell(celd21Cert);
                Doc.Add(tCabCalCert);

                ///
                decimal v1Cert = 0;
                decimal v2Cert = 0;
                for (int i = 0; i < dtCert.Tables[1].Rows.Count; i++)
                {

                    PdfPCell celd22Cert = new PdfPCell(new Phrase((i + 1).ToString(), letravalor2));
                    celd22Cert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd22Cert.HorizontalAlignment = Element.ALIGN_CENTER;

                    PdfPCell celd23Cert = new PdfPCell(new Phrase(Convert.ToDateTime(dtCert.Tables[1].Rows[i]["fecha_transa"].ToString()).ToShortDateString(), letravalor2));
                    celd23Cert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd23Cert.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celd24Cert = new PdfPCell(new Phrase(dtCert.Tables[1].Rows[i]["num_movimiento"].ToString().PadLeft(3, ' '), letravalor2));
                    celd24Cert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd24Cert.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celd28Cert = new PdfPCell(new Phrase(dtCert.Tables[1].Rows[i]["concepto"].ToString(), letravalor2));
                    celd28Cert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd28Cert.HorizontalAlignment = Element.ALIGN_LEFT;

                    PdfPCell celd25Cert = new PdfPCell(new Phrase((dtCert.Tables[1].Rows[i]["deposito"].ToString()).PadLeft(6, ' '), letravalor2));
                    celd25Cert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd25Cert.HorizontalAlignment = Element.ALIGN_RIGHT;

                    PdfPCell celd26Cert = new PdfPCell(new Phrase((dtCert.Tables[1].Rows[i]["retiro"].ToString()).PadLeft(6, ' '), letravalor2));
                    celd26Cert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd26Cert.HorizontalAlignment = Element.ALIGN_RIGHT;

                    PdfPCell celd27Cert = new PdfPCell(new Phrase(dtCert.Tables[1].Rows[i]["saldo"].ToString(), letravalor2));
                    celd27Cert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd27Cert.HorizontalAlignment = Element.ALIGN_RIGHT;

                    tDetCalCert.AddCell(celd22Cert);
                    tDetCalCert.AddCell(celd23Cert);
                    tDetCalCert.AddCell(celd24Cert);
                    tDetCalCert.AddCell(celd28Cert);
                    tDetCalCert.AddCell(celd25Cert);
                    tDetCalCert.AddCell(celd26Cert);
                    tDetCalCert.AddCell(celd27Cert);

                    try
                    {
                        v1Cert = v1Cert + Convert.ToDecimal(dtCert.Tables[1].Rows[i]["deposito"].ToString().Trim());//total depositos
                        v2Cert = v2Cert + Convert.ToDecimal(dtCert.Tables[1].Rows[i]["retiro"].ToString().Trim());//total retiros

                    }
                    catch { }
                }


                PdfPCell celVacia3 = new PdfPCell((tDetCalCert));
                celVacia3.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celVacia3.HorizontalAlignment = Element.ALIGN_CENTER;
                celVacia3.BorderWidth = 1;
                celVacia3.Padding = 1;
                celVacia3.PaddingTop = 1;
                celVacia3.HorizontalAlignment = Element.ALIGN_CENTER;
                celVacia3.Colspan = 2;
                tRecuadro1Est2.AddCell(celVacia3);

                Doc.Add(tRecuadro1Est2);

                //  Doc.Add(tDetCal);
                //********************FIN DETALLE*****************************

                //**********************INICIO PIE DE PAGINA********************

                PdfPCell celd29Cert = new PdfPCell(new Phrase(" ", letravalorTot));
                celd29Cert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd29Cert.HorizontalAlignment = Element.ALIGN_RIGHT;

                PdfPCell celd30Cert = new PdfPCell(new Phrase(" ", letravalorTot));
                celd30Cert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd30Cert.HorizontalAlignment = Element.ALIGN_RIGHT;

                PdfPCell celd34Cert = new PdfPCell(new Phrase(" ", letravalorTot));
                celd34Cert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd34Cert.HorizontalAlignment = Element.ALIGN_RIGHT;


                PdfPCell celd31Cert = new PdfPCell(new Phrase("TOTALES: ", letravalorTot));
                celd31Cert.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd31Cert.HorizontalAlignment = Element.ALIGN_RIGHT;

                PdfPCell celd32Cert = new PdfPCell(new Phrase(Convert.ToDecimal(v1Cert).ToString("###,##0.00").PadLeft(10, ' '), letravalorTot));
                celd32Cert.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd32Cert.HorizontalAlignment = Element.ALIGN_RIGHT;

                PdfPCell celd33Cert = new PdfPCell(new Phrase(Convert.ToDecimal(v2Cert).ToString("###,##0.00"), letravalorTot));
                celd33Cert.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd33Cert.HorizontalAlignment = Element.ALIGN_RIGHT;

                PdfPCell celd35Cert = new PdfPCell(new Phrase(" ", letravalorTot));
                celd35Cert.BorderColor = iTextSharp.text.BaseColor.BLACK;
                celd35Cert.HorizontalAlignment = Element.ALIGN_RIGHT;

                ttotalesCert.AddCell(celd29Cert);
                ttotalesCert.AddCell(celd30Cert);
                ttotalesCert.AddCell(celd34Cert);
                ttotalesCert.AddCell(celd31Cert);
                ttotalesCert.AddCell(celd32Cert);
                ttotalesCert.AddCell(celd33Cert);
                ttotalesCert.AddCell(celd35Cert);
                //ttotales.AddCell(celd36);
                //ttotales.AddCell(celd37);
                Doc.Add(ttotalesCert);
            }
            catch (Exception x)
            { }
            #endregion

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

            //Response.Redirect("~/CertificadoSocios.aspx");
        }

        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("No se puede ejecutar la impresión de este CERTIFICADO, revise los datos ingresados. " + ex);
        }

    }

    protected void btnImpEstadoEco_Click(object sender, EventArgs e)
    {
        ImprimePDF();
    }

	protected void grdInversionesSocio_SelectedIndexChanged(object sender, EventArgs e)
	{
        try
        {
            lblCU.Text = "" + 1;
            lblCodcer.Text = grdInversionesSocio.SelectedRow.Cells[0].Text;

            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "INVERSIONES DEL SOCIO", "NuevaPestanaInversiones('" + lblCU.Text + "','" + txtCodigoSocio.Text + "','" + lblCodcer.Text + "');", true);
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex);
        }
    }

	protected void gbPrueba_RowCommand(object sender, GridViewCommandEventArgs e)
	{
        try
        {

            if (e.CommandName == "Seleccionar")
            {
                lblCU.Text = "" + 1;
                int rowNum = int.Parse(e.CommandArgument.ToString());

                lblCuentaSo.Text = ((Label)gbPrueba.Rows[rowNum].FindControl("lblCtagbPrueba")).Text;// gbPrueba.SelectedRow.Cells[2].Text;
                lblProductoCod.Text = ((Label)gbPrueba.Rows[rowNum].FindControl("lblCodProdgbPrueba")).Text; //gbPrueba.SelectedRow.Cells[6].Text;

                ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "ESTADO DE CUENTA", "NuevaPestanaEstadoCuenta('" + lblProductoCod.Text + "','" + lblCuentaSo.Text + "','" + lblCU.Text + "','" + txtCodigoSocio.Text + "');", true);

            }

        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex);
        }
    }
}