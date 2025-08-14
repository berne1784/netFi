using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatos;
using System.Data;
using Neodynamic.SDK.Web;
using CapaDeDatosCredito;
using CapaDeDatosCaja;
using CapaDeValidacion;
using AjaxControlToolkit;
using CapaDeDatosCompras;
using System.Diagnostics;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Spreadsheet;
using System.Data.SqlClient;
using System.Activities.Expressions;



public partial class BandejaPrecancelacionPolizas : System.Web.UI.Page
{
    
    string sNumeroCredi;
    string sPVError, sPv_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "";
    string sCodigoOpcion = "C_BDJA_PRECANCELA_POLIZA";
    const string CLASE_POLIZA = "N";

    const string PRINTER_COMMANDS = "-PrinterCommands";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);
        OKMessageBox2.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb_okButtonPressed);

        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);
        SINOMessageBox2.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO2ButtonPressed);

        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");
        if (!IsPostBack)
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            //if ((((objUsario)Session["usuarios"]).SCodigoRol == "DIR_NEG") || (((objUsario)Session["usuarios"]).SCodigoRol == "ASIS_NEG") || (((objUsario)Session["usuarios"]).SCodigoRol == "COOR_NEG"))
            //{
            //    TabPanel2.Visible = true;
            //    TabPanel1.Visible = false;
            //}
            //else
            //{
            //    TabPanel2.Visible = false;
            //}

        }

    }

    private void omb_okButtonPressed(object sender, EventArgs args)
    {
        Response.Redirect("~/Caja/BandejaPrecancelacionPolizas.aspx"); 
    }

    private void omb_SI1ButtonPressed(object sender, EventArgs args)
    {

        string sPV_Error, mensajeAlerta, codigoPrecancelacion;
        try
        {

            DataSet dsCreditosPoliza = new clsCaja((objGeneral)Session["servidor"]).ObtenerCreditosVigentesPoliza(lblCodSocioPrecancela.Text, lblCodPolizaPrecancela.Text, out sError);
            if (!string.IsNullOrWhiteSpace(sError))
            {
                OKMessageBox1.ShowMessage(sError, "MENSAJE_BD : GUARDAR PRECANCELACIÓN");
                return;
            }

            if (dsCreditosPoliza.Tables.Count == 1 && dsCreditosPoliza.Tables[0].Rows.Count > 0)
            {
                string html = "La póliza <b>#" + txtSecuencial.Text + "</b> no puede ser precancelada porque se encuentra ligada a los créditos:<br><br><table class=\"table\" style='margin:0 auto;'><tr class='table-header tableHeader color-white bg-high-blue color-white bg-high-blue'><th>Nro. Crédito</th><th>Socio</th></tr>";
                foreach (DataRow row in dsCreditosPoliza.Tables[0].Rows)
                {
                    html += "<tr><td>" + row["NUMERO_CREDITO"].ToString() + "</td><td>" + row["CODIGO_SOCIO"].ToString() + " - " + row["NOMBRES_SOCIO"].ToString().ToUpper() + "</td></tr>";
                }
                html += "</table>";

                OKMessageBox1.ShowMessage(html, "VALIDACIÓN GARANTÍAS PÓLIZAS");
                return;
            }

            //if (Convert.ToDateTime(lblFechaPrecancela.Text).ToString("dd/MM/yyyy") == System.DateTime.Now.ToShortDateString())
            //{
            //    DateTime sFechaPrecancela = Convert.ToDateTime(lblFechaPrecancela.Text).AddDays(1);
            //    lblFechaPrecancela.Text = Convert.ToString(sFechaPrecancela).ToString;
            //}

            #region Validar fechas de precancelacion
            //DateTime fecha = new DateTime();
            //if (DateTime.TryParseExact(lblFechaPrecancela.Text, "dd/MM/yyyy",
            //               System.Globalization.CultureInfo.InvariantCulture,
            //               System.Globalization.DateTimeStyles.None,
            //               out fecha))
            //{

            //    fecha = fecha.AddDays(1);

            //    if (fecha.DayOfWeek == DayOfWeek.Saturday || fecha.DayOfWeek == DayOfWeek.Sunday)
            //    {
            //        OKMessageBox1.ShowMessage("PRECANCELACIÓN ES UN DÍA SABADO O DOMINGO NO PROCEDE", "ERROR EN FECHA DE PRECANCELACION");
            //        return;
            //    }

            //    if (fecha.Day >= 25)
            //    {
            //        OKMessageBox1.ShowMessage("PRECANCELACIÓN ENTRE EL 25 Y 31 NO PROCEDE", "ERROR EN FECHA DE PRECANCELACION");
            //        return;
            //    }

            //}
            //else
            //{
            //    OKMessageBox1.ShowMessage("El formato de la fecha es invalido", "Atención");
            //    return;
            //}
            #endregion

            if (lblObservacionPrecancela.Text.Trim().Length <= 1)
            {
                OKMessageBox1.ShowMessage("Es necesario que ingrese la Obsevación para Negar o Aprobar la Precancelación.", "Atención");
                return;
            }

            if (lblEstadoBandejaPrecancela.Text.Trim() =="A")
            {
                if ((new clsCaja((objGeneral)Session["servidor"])).PrecancelacionCerDep(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                   ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodigoUser, lblCodPolizaPrecancela.Text, lblCodSocioPrecancela.Text,
                                                                   lblFechaPrecancela.Text, lblMotivoPrecancela.Text, lblClasePolizaPrecancela.Text, lblObservacionPrecancela.Text, lblEstadoBandejaPrecancela.Text,
                                                                    out codigoPrecancelacion, out mensajeAlerta, out sPV_Error, out sError))
                {
                    if (sPV_Error.Length == 0)
                    {
                        solicitudesPrecancelaPoliza();
                        OKMessageBox1.ShowMessage("Estimado (a) le notificamos que se ha procedido con la precancelación N° 1 socio " + lblNombSocioPrecancela.Text + "." + "<br>  Digitalizar los documentos de sporte.");
                    }
                    else
                    {

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR PRECANCELACIÓN", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR PRECANCELACIÓN");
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

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR PRECANCELACIÓN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR PRECANCELACIÓN");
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
                if ((new clsCaja((objGeneral)Session["servidor"])).solicitudPrecancelacion(((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                           lblCodPolizaPrecancela.Text, lblCodSocioPrecancela.Text, lblFechaPrecancela.Text, lblMotivoPrecancela.Text,
                                                                                           lblClasePolizaPrecancela.Text, lblObservacionPrecancela.Text, lblEstadoBandejaPrecancela.Text, 
                                                                                           out codigoPrecancelacion, out mensajeAlerta, out sPV_Error, out sError))
                {

                    if (mensajeAlerta.Trim().Length > 0)
                    {
                        OKMessageBox1.ShowMessage(mensajeAlerta, "Atención");
                        return;
                    }

                    if (sPV_Error.Length == 0)
                    {
                        solicitudesPrecancelaPoliza();
                        OKMessageBox1.ShowMessage("Negación de Precancelacion se ha realizado exitosamente...");
                    }
                    else
                    {

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR PRECANCELACIÓN", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR SOLICITUD PRECANCELACIÓN");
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

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR PRECANCELACIÓN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR SOLICITUD PRECANCELACIÓN");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }

            }
        }
        catch (Exception ex)
        {

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR PRECANCELACIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR PRECANCELACIÓN");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }



    r2d2 r = new r2d2();

   
    protected void Button1_Click(object sender, EventArgs e)
    {
        /*CARGAR LOS DATOS*/
    }

    protected string formatea(string n)
    {
        try
        {
            decimal f = decimal.Parse(n);
            f = f * 100;
            f = Math.Floor(f);
            f = f / 100;

            if (f.ToString().IndexOf(".") < 0)
                return f.ToString() + ".00";
            else
                return f.ToString();
        }
        catch { }
        return "0.00";
    }

    


    private string chr(int n)
    {
        char character = (char)n;
        string text = character.ToString();
        return text;
    }

    void omb_NO1ButtonPressed(object sender, EventArgs args)
    {
        //DESEA EFECTUAR OTRA OPERACIÓN?
        solicitudesPrecancelaPoliza();
        lblCodSocioPrecancela.Text = "";
        lblCodPolizaPrecancela.Text = "";
        lblFechaPrecancela.Text = "";
        lblMotivoPrecancela.Text = "";
        lblClasePolizaPrecancela.Text = "";
    }

    void omb_SI2ButtonPressed(object sender, EventArgs args)
    {//confirma pago parcial
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        string sEstadoBandeja = "";
    }

    void omb_NO2ButtonPressed(object sender, EventArgs args)
    {
        //DESEA EFECTUAR OTRA OPERACIÓN?
        //limpia();
    }


    protected void cmbTipoPago_SelectedIndexChanged(object sender, EventArgs e)
    {
        DataTable dt = (DataTable)ViewState["pagoscredito"];
    }


    protected void Buttoni_Click(object sender, EventArgs e)
    {

    }


    void calculosVRealInfo()
    {
        decimal dTotalVRealInfo = 0;
        //dTotalVRealInfo = decimal.Round(Convert.ToDecimal(lblCapitalInfo.Text) + Convert.ToDecimal(lblinteresInfo.Text) + Convert.ToDecimal(lblmoraInfo.Text) + Convert.ToDecimal(lblrubrosInfo.Text) + Convert.ToDecimal(lblgestionMoraInfo.Text), 2);
        //lbltotalVRealInfo.Text = Convert.ToString(dTotalVRealInfo);
    }

    void calculosValorPagarInfo()
    {
        decimal dTotalValorPagarInfo = 0;
        //dTotalValorPagarInfo = decimal.Round(Convert.ToDecimal(lblCapitalInfo.Text) + Convert.ToDecimal(lblinteresPagarInfo.Text) + Convert.ToDecimal(lblmoraPagarInfo.Text) + Convert.ToDecimal(lblrubrosPagarInfo.Text), 2);
        //lbltotalValorPagarInfo.Text = Convert.ToString(dTotalValorPagarInfo);
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        solicitudesPrecancelaPoliza();
    }

    private void solicitudesPrecancelaPoliza()
    {
        string sPVError = "";
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        try
        {
            DataSet ds = (new clsCaja((objGeneral)Session["servidor"])).devuelveSolicitudesPrecancelPoliza(rblTipoBusqueda.SelectedValue, objUse.SCodigoEmp, objUse.SCodSuc, TxtFechaInicial.Text, txtFechaFinal.Text, out sPVError, out sError);
            if (sError.Length == 0)
            {
                grdBjaPolizaPrecancela.DataSource = ds.Tables[0];
                grdBjaPolizaPrecancela.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR DOCUMENTOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : PRECANCELACION POLIZAS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR DOCUMENTOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : PRECANCELACION POLIZAS ");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void cargaRestosInfo(string sNumeroCreditoInfo, string sCodigoSocioInfo)
    {
        //sNumeroCreditoInfo = "";
        //sCodigoSocioInfo = "";
        string sPv_Error;
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        DataSet dt2 = (new clsSolicitudCredito(objGen)).devuelveCreditosCondonacion(objUse.SCodigoEmp, "1", sCodigoSocioInfo, out sPv_Error, out sError);

        //lblmonbresocioInfo.Text = dt2.Tables[1].Rows[0]["NOMBRE_SOCIO"].ToString().Trim();
        //lblCodSocioInfo.Text = sCodigoSocioInfo;
        //lblNumCreditoInfo.Text = sNumeroCreditoInfo;
        //lblagenciaInfo.Text = objUse.SNomAge;
        //lblFechaCreditoInfo.Text = dt2.Tables[1].Rows[0]["FECHA_CONDONACION"].ToString().Trim();

        //lbldiasMoraInfo.Text = dt2.Tables[0].Rows[0]["NRO_DIAS_VENCIDOS"].ToString().Trim();
        //lblprovProyectInfo.Text = dt2.Tables[0].Rows[0]["PROVISION_PROYECTADA"].ToString().Trim();
        //lblprovInicialInfo.Text = dt2.Tables[0].Rows[0]["PROVISION_INICIAL"].ToString().Trim();
        //lblprovActualInfo.Text = dt2.Tables[0].Rows[0]["PROVISION_ACTUAL"].ToString().Trim();

        DataSet dt2Info = (new clsSolicitudCredito(objGen)).devuelveCuotasCondonacion(sNumeroCreditoInfo, out sPv_Error, out sError);
        try
        {
            //lblCapitalInfo.Text = formatea(dt2Info.Tables[0].Rows[0]["CAPITALCAL"].ToString().Trim());
            //lblinteresInfo.Text = formatea(dt2Info.Tables[0].Rows[0]["INTERESCAL"].ToString().Trim());
            //txtPorcentInteresInfo.Text = formatea(dt2.Tables[1].Rows[0]["PORC_INTERES_CONDONAR"].ToString().Trim());
            //lblinteresPagarInfo.Text = formatea(dt2.Tables[1].Rows[0]["VALOR_INTERES_CONDONAR"].ToString().Trim());
            //lblmoraPagarInfo.Text = formatea(dt2.Tables[1].Rows[0]["VALOR_MORA_CONDONAR"].ToString().Trim());
            //lblmoraInfo.Text = formatea(dt2Info.Tables[0].Rows[0]["MORACAL"].ToString().Trim());
            //txtPorcentMoraInfo.Text = formatea(dt2.Tables[1].Rows[0]["PORC_MORA_CONDONAR"].ToString().Trim());
            //lblrubrosInfo.Text = formatea(dt2Info.Tables[0].Rows[0]["RUBROSCAL"].ToString().Trim());
            //lblrubrosPagarInfo.Text = "0.00";
            //lblgestionMoraInfo.Text = formatea(dt2.Tables[0].Rows[0]["GESTION_COBRO"].ToString().Trim());
            //lblgestionMoraPagarInfo.Text = formatea(dt2.Tables[0].Rows[0]["GESTION_COBRO"].ToString().Trim());
            //lbltotalVRealInfo.Text = "";
            //lbltotalValorPagarInfo.Text = "";
        }
        catch { }

        calculosVRealInfo();
        calculosValorPagarInfo();
    }


    protected void rblTipoBusqueda_SelectedIndexChanged1(object sender, EventArgs e)
    {
        pnlFechas.Enabled = false;
        TxtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

        if (rblTipoBusqueda.SelectedValue == "F")
            pnlFechas.Enabled = true;

        if (rblTipoBusqueda.SelectedValue == "T")
            pnlFechas.Enabled = false;
    }

    protected void ddlEstadosGRD_SelectedIndexChanged(object sender, EventArgs e)
    {
        for (int i = 0; i < grdBjaPolizaPrecancela.Rows.Count; i++)
        {
            if (((DropDownList)grdBjaPolizaPrecancela.Rows[i].FindControl("ddlEstadosGRD")).SelectedValue == "N" ||
                ((DropDownList)grdBjaPolizaPrecancela.Rows[i].FindControl("ddlEstadosGRD")).SelectedValue == "A")
            {
                ((TextBox)grdBjaPolizaPrecancela.Rows[i].FindControl("txtObservacionesPoliza")).Enabled = true;
                ((TextBox)grdBjaPolizaPrecancela.Rows[i].FindControl("txtObservacionesPoliza")).Focus();
            }
            else
            {
                ((TextBox)grdBjaPolizaPrecancela.Rows[i].FindControl("txtObservacionesPoliza")).Enabled = false;
            }
        }
    }

    private void AceptarCondonacion(string sNumeroCredito, string sCodigoSocio, string sEstadoBandeja, string sPorcValorInteres, string sValInteresPagar, 
                                    string sValorMoraPagar, string sPorcMoraPagar, string sObservaciones, out string mensajeError, out string etiqueta)
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        etiqueta = "";
        mensajeError = "";

        //try
        //{
        //    if ((new clsSolicitudCredito(objGen)).guardarCondonacion(objUse.SCodigoEmp, sNumeroCredito, sCodigoSocio, sEstadoBandeja, sPorcValorInteres, sValInteresPagar,
        //                                                              sPorcMoraPagar, sValorMoraPagar, objUse.SCodigoUser, sObservaciones, objUse.SCodSuc, out sPVError, out sError))
        //    {
        //        if (sPVError.Length != 0)
        //        {
        //            etiqueta = "MENSAJE_BD: ACEPTAR CONDONACIÓN";
        //            mensajeError = sPVError;
        //        }
        //    }
        //    else
        //    {
        //        etiqueta = "ERROR: ACEPTAR CONDONACIÓN";
        //        mensajeError = sError;
        //    }
        //}
        //catch (Exception ex)
        //{
        //    etiqueta = "Exception: ACEPTAR CONDONACIÓN";
        //    mensajeError = "" + ex;
        //}

 

    }


    protected void grdBjaPolizaPrecancela_RowCommand1(object sender, GridViewCommandEventArgs e)
    {
        string mensajeError, etiqueta;

        if (e.CommandName == "guardar")
        {
            try
            {
                for (int i = 0; i < grdBjaPolizaPrecancela.Rows.Count; i++)
                    grdBjaPolizaPrecancela.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdBjaPolizaPrecancela.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                if (((DropDownList)grdBjaPolizaPrecancela.Rows[rowNum].FindControl("ddlEstadosGRD")).SelectedValue == "-1")
                {
                    OKMessageBox1.ShowMessage("Tiene que seleccionar el estado del registro.");
                    return;
                }

                #region Captura de variables antes de Precancelar poliza

                lblCodSocioPrecancela.Text = ((Label)grdBjaPolizaPrecancela.Rows[rowNum].FindControl("lblCodSocio")).Text;
                lblCodPolizaPrecancela.Text = ((LinkButton)grdBjaPolizaPrecancela.Rows[rowNum].FindControl("lblNumCertificado")).Text;
                lblNombSocioPrecancela.Text = ((Label)grdBjaPolizaPrecancela.Rows[rowNum].FindControl("lblNombSocio")).Text;
                lblFechaPrecancela.Text = ((Label)grdBjaPolizaPrecancela.Rows[rowNum].FindControl("lblFechaSolicitud")).Text;
                lblMotivoPrecancela.Text = ((Label)grdBjaPolizaPrecancela.Rows[rowNum].FindControl("lblMotivoPrecancela")).Text;
                lblClasePolizaPrecancela.Text = ((Label)grdBjaPolizaPrecancela.Rows[rowNum].FindControl("lblClasePoliza")).Text;
                lblEstadoBandejaPrecancela.Text = ((DropDownList)grdBjaPolizaPrecancela.Rows[rowNum].FindControl("ddlEstadosGRD")).SelectedValue;
                lblObservacionPrecancela.Text = ((TextBox)grdBjaPolizaPrecancela.Rows[rowNum].FindControl("txtObservacionesPoliza")).Text;
                #endregion

                if (lblEstadoBandejaPrecancela.Text.Trim() == "N")
                    SINOMessageBox1.ShowMessage("Esta seguro que va a realizar la negación de esta Precancelación.");
                else
                    SINOMessageBox1.ShowMessage("Esta seguro que va a realizar esta Precancelación.");


            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR REGISTRO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR REGISTRO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "NumPrecancelacion")
        {
            GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
            string sNumeroPolizaInfo = ((LinkButton)row.FindControl("lblNumCertificado")).Text;
            string sCodigoSocioInfo = ((Label)row.FindControl("lblCodSocio")).Text;
            cargarInfoPoliza(sNumeroPolizaInfo, sCodigoSocioInfo);
            ModalPopupExtender2.Show();
        }
    }

    private void cargarInfoPoliza(string sNumeroPolizaInfo, string sCodigoSocioInfo)
    {
        string mensajeError, etiqueta;
        try
        {

            //pnlConfigTasas.Enabled = true;
            lnkEstadoAtoriza.Text = "";
            lblEstadAutorizaAux.Text = "";

            decimal sTasaParametriza = 0;

            //int rowNum = int.Parse(e.CommandArgument.ToString());
            string sCodigo = sNumeroPolizaInfo;
            //string sEstado = ((TextBox)grdBusqueda.Rows[rowNum].FindControl("txtEstado")).Text;

            (new clsValidacion()).guardaInfoSistema((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], "0", "0", sCodigoSocioInfo, CODIGO_OPCION, sCodigo, "BUSQUEDA_DPF", out mensajeError, out etiqueta);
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

            //if (!sEstado.Equals("PENDIENTE"))
            //{
            //    cmdCesionCertificado.Style.Add("display", "none");
            //}

            //if (lblEstadAutorizaAux.Text == "V")
            //{
            //    lnkEstadoAtoriza.Text = "AUTORIZADO";
            //    cmdGrabarCertificado.Style.Add("display", "");
            //}
            //else
            //{
            //    cmdGrabarCertificado.Style.Add("display", "none");
            //}



            //if (sEstado == "EXCEPCION")
            //{
            //    //grdBeneficiario.Enabled = true;
            //    grdCuentas.Enabled = true;
            //    pnlConfigTasas.Enabled = false;
            //}
            //else
            //{
            //    //grdBeneficiario.Enabled = false;
            //    grdCuentas.Enabled = false;
            //}



            txtCapital.Style.Add("readonly", "readonly");
            txtDiasPlazo.Style.Add("readonly", "readonly");


            txtTazaInteres.Attributes.Add("readonly", "readonly");
            txtMoneda.Attributes.Add("readonly", "readonly");
            lstMoneda.Enabled = false;
            cmbTipo.Attributes.Add("display", "");
            lbltipo.Visible = true;
            cmbTipo.Enabled = false;

          

            DataSet dt = (new clsCertificados((objGeneral)Session["servidor"])).CargarCertificado(((objUsario)Session["usuarios"]).SCodigoEmp, sCodigo, CLASE_POLIZA, out sError);
            if (sError.Length == 0)
            {
                txtSecuencial.Text = dt.Tables[0].Rows[0]["codigo_plazo"].ToString();
                txtCodigoCertificado.Text = dt.Tables[0].Rows[0]["numero_certificado"].ToString();
                txtMoneda.Text = dt.Tables[0].Rows[0]["codigo_moneda"].ToString();
                txtMoneda_TextChanged(null, null);
                txtSocio.Text = dt.Tables[0].Rows[0]["codigo_socio"].ToString();
                TipoPersona();
                CargaAsesoresPolizas();
                try
                {
                    cmbUsuarios.SelectedValue = dt.Tables[0].Rows[0]["codigo_usuario_asesor"].ToString();
                    cmbUsuarios_TextChanged(null, null);
                }
                catch (Exception ex)
                {
                    cmbUsuarios.SelectedIndex = 0;
                }

                //necesario para nueva condicion de valor certificados de aportacion solo es modificaion en pantalla
                decimal dValCertAportacion = Convert.ToDecimal(dt.Tables[0].Rows[0]["total"].ToString()) - Convert.ToDecimal(dt.Tables[0].Rows[0]["valor_capitaliza"].ToString());

                txtNombreSocio.Text = dt.Tables[0].Rows[0]["nombres"].ToString();
                txtNumeroID.Text = dt.Tables[0].Rows[0]["identificacion"].ToString();
                txtCapital.Text = dt.Tables[0].Rows[0]["capital"].ToString();
                txtDiasPlazo.Text = dt.Tables[0].Rows[0]["diasplazo"].ToString();
                lblEstadoPoliza.Text = dt.Tables[0].Rows[0]["estado"].ToString();
                CargarFormaPago();
                cmbTipo.SelectedValue = dt.Tables[0].Rows[0]["forma_pago_interes"].ToString();
                txtTazaInteres.Text = dt.Tables[0].Rows[0]["tasa_interes"].ToString();
                chkRetencion.Checked = dt.Tables[0].Rows[0]["tiene_retencion"].ToString().Equals("N") ? false : true;
                chkRenovacion.Checked = dt.Tables[0].Rows[0]["renovacion"].ToString().Equals("N") ? false : true;
                txtTotalInteres.Text = dt.Tables[0].Rows[0]["interes"].ToString();
                txtTotalRetImpPagoInt.Text = dt.Tables[0].Rows[0]["retencion_imp_renta"].ToString();
                //necesario para nueva condicion de valor certificados de aportacion solo es modificaion en pantalla
                txtTotalTotal.Text = Convert.ToString(dValCertAportacion);
                txtTotalIntMensual.Text = dt.Tables[0].Rows[0]["interes_mensual"].ToString();
                txtFechaCaptacion.Text = dt.Tables[0].Rows[0]["fecha_captacion"].ToString();
                txtFechaVencimiento.Text = Convert.ToDateTime(dt.Tables[0].Rows[0]["fecha_vencimiento"].ToString()).ToShortDateString();
                txtCodPorcentaje.Text = dt.Tables[0].Rows[0]["PORCENTAJE_IMPUESTO_RENTA"].ToString();
                //necesario para nueva condicion de valor certificados de aportacion 
                //txtCertAportacion.BorderColor = System.Drawing.Color.FromArgb(69, 170, 242);
                //txtCertAportacion.BackColor = System.Drawing.Color.FromArgb(255, 255, 102);
                txtCertAportacion.Text = dt.Tables[0].Rows[0]["valor_capitaliza"].ToString();
                TipoPoliza();
                ddlTpoPoliza.SelectedValue = dt.Tables[0].Rows[0]["TIPO_POLIZA"].ToString();
                ddlTpoPoliza_SelectedIndexChanged(null, null);
                txtCodigoPolizaCancelada.Text = dt.Tables[0].Rows[0]["poliza_renovada"].ToString();
                grdCuentas.DataSource = dt.Tables[1];
                grdCuentas.DataBind();


                dtInfoSocio.PlazoFijoBeneficiariosDataTable dtDetalle = new dtInfoSocio.PlazoFijoBeneficiariosDataTable();
                dtDetalle.Merge(dt.Tables[2], true, MissingSchemaAction.Ignore);
                ViewState.Add("detalle", dtDetalle);


                grdbeneficiarios.DataSource = dtDetalle;
                grdbeneficiarios.DataBind();


                //try
                //{
                //    ddlTipoBeneficiario.SelectedValue = dt.Tables[0].Rows[0]["tipo_beneficiario"].ToString();
                //    ddlTipoBeneficiario_SelectedIndexChanged(null, null);
                //}
                //catch
                //{
                //    ddlTipoBeneficiario.SelectedValue = "99";
                //}

                grdParametros.DataSource = dt.Tables[3];
                grdParametros.DataBind();
                try
                {
                    ((RadioButton)grdCuentas.Rows[0].FindControl("optSeleccionar")).Checked = true;
                }
                catch
                { }

                //for (int i = 0; i < grdParametros.Rows.Count; i++)
                //{
                //    if (grdParametros.Rows[i].Cells[0].Text == "1")
                //    {
                //        sTasaParametriza = Convert.ToDecimal(grdParametros.Rows[i].Cells[2].Text);
                //    }
                //}

                divObsTasa.Visible = false;
                div_Exception.Visible = false;
                txtObservacionesCambioTasa.Text = null;
                if (dt.Tables[4].Rows.Count != 0)
                {
                    txtObservacionesCambioTasa.Text = dt.Tables[4].Rows[0]["observac_excepcion"].ToString();
                }
            }
            else
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : RECUPERAR CERTIFICADO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : RECUPERAR CERTIFICADO");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR CERTIFICADO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR CERTIFICADO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdBjaPolizaPrecancela_RowDataBound1(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            try
            {
                DropDownList DropDownList1 = (DropDownList)e.Row.FindControl("ddlEstadosGRD");
                DropDownList1.SelectedValue = ((Label)e.Row.FindControl("lblEstadoBandejaGRD")).Text;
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


                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  ESTADOS VISUALIZACCIÓN BANDEJA AUTORIZA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  ESTADOS VISUALIZACCIÓN BANDEJA PRECANCELACIÓN POLIZAS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

        }
    }

    #region Info de Poliza para (Modal) 
    protected void txtMoneda_TextChanged(object sender, EventArgs e)
    {
        try
        {
            lstMoneda.SelectedValue = txtMoneda.Text;
            lstMoneda_SelectedIndexChanged(null, null);
        }
        catch
        {
            txtMoneda.Text = "";
        }
    }

    protected void lstMoneda_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            txtMoneda.Text = lstMoneda.SelectedValue;

            DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarActividadProductoEmpresa(
                                ((objUsario)Session["usuarios"]).SCodigoEmp, txtMoneda.Text, out sError);
            txtActividad.Text = dt.Tables[0].Rows[0]["codigo_act_financiera"].ToString();
            txtNombreActividad.Text = dt.Tables[0].Rows[0]["descripcion"].ToString();
            txtProducto.Text = dt.Tables[0].Rows[0]["codigo_producto"].ToString();
            txtNombreProducto.Text = dt.Tables[0].Rows[0]["descripcion_producto"].ToString();
            cmbTipo.DataValueField = "CODIGO";
            cmbTipo.DataTextField = "DESCRIPCION";
            cmbTipo.DataSource = dt.Tables[1];
            cmbTipo.DataBind();
            txtSocio.Focus();
        }
        catch
        {
            txtNombreActividad.Text = "No encontrado";
            txtActividad.Text = "";
            txtNombreProducto.Text = "No encontrado";
            txtProducto.Text = "";
            limpia();

        }
    }

    private void limpia()
    {
        txtSocio.Text = "";
        txtNombreSocio.Text = "";
        txtNumeroID.Text = "";
        grdCuentas.DataSource = null;
        grdCuentas.DataBind();
        //Panel2.Style.Add("display", "none");
    }
    
    protected void cmbUsuarios_TextChanged(object sender, EventArgs e)
    {
        txtCodRef.Text = cmbUsuarios.SelectedValue.ToString();
    }

    protected void ddlTpoPoliza_SelectedIndexChanged(object sender, EventArgs e)
    {
        divDatosPolizaCancelada.Visible = false;
        divCapitalPoliza.Visible = false;

        txtCodigoPolizaCancelada.Text = null;

        txtCoditoTipoPoliza.Text = ddlTpoPoliza.SelectedValue;


        if (txtCoditoTipoPoliza.Text != "1")
        {
            divDatosPolizaCancelada.Visible = true;
            divCapitalPoliza.Visible = true;
        }
    }

    //protected void ddlTipoBeneficiario_SelectedIndexChanged(object sender, EventArgs e)
    //{
    //    if (ddlTipoBeneficiario.SelectedValue.Equals("99"))
    //    {
    //        lblCedula.Visible = false;
    //        lblBeneficiario.Visible = false;
    //        lblParentesco.Visible = false;
    //        txtCedulaRucRC.Visible = false;
    //        ddlParentesco.Visible = false;
    //        grdbeneficiarios.DataSource = null;
    //    }
    //    else
    //    {
    //        if (ddlTipoBeneficiario.SelectedValue.Equals("1"))
    //        {
    //            lblCedula.Visible = true;
    //            lblBeneficiario.Visible = true;
    //            lblNombresBeneficiario.Visible = true;
    //            lblParentesco.Visible = true;

    //            txtCedulaRucRC.Visible = true;
    //            ddlParentesco.Visible = true;

    //            txtCedulaRucRC.Enabled = true;
    //            ddlParentesco.Enabled = true;

    //            txtCedulaRucRC.Focus();
    //        }
    //        else
    //        {
    //            txtCedulaRucRC.Visible = true;
    //            ddlParentesco.Visible = true;

    //            txtCedulaRucRC.Enabled = false;
    //            ddlParentesco.Enabled = false;
    //            grdbeneficiarios.DataSource = null;
    //        }
    //    }
    //}

    protected void btnCapiltal_Click(object sender, EventArgs e)
    {
        txtDiasPlazo.Enabled = true;

        try
        {
            //---Se valida que el valor minimo es $300
            if (ddlTpoPoliza.SelectedValue == "1")
            {
                if (txtCapital.Text.Length != 0)
                {
                    if (Convert.ToDecimal(txtCapital.Text) < 300)
                    {
                        OKMessageBox1.ShowMessage("El valor minimo para la poliza es de $300.00", "Información");
                        txtDiasPlazo.Enabled = false;
                        return;
                    }
                }
            }

            if (ddlTpoPoliza.SelectedValue != "1")
            {
                if (lblCapitalPolizaANT.Text.Length != 0)
                {
                    if (txtCapital.Text.Length != 0)
                    {
                        if (Convert.ToDecimal(txtCapital.Text) < Convert.ToDecimal(lblCapitalPolizaANT.Text))
                        {
                            ddlTpoPoliza.SelectedValue = "4";
                            txtCoditoTipoPoliza.Text = ddlTpoPoliza.SelectedValue;
                        }

                        if (Convert.ToDecimal(txtCapital.Text) > Convert.ToDecimal(lblCapitalPolizaANT.Text))
                        {
                            ddlTpoPoliza.SelectedValue = "3";
                            txtCoditoTipoPoliza.Text = ddlTpoPoliza.SelectedValue;
                        }

                        if (Convert.ToDecimal(txtCapital.Text) == Convert.ToDecimal(lblCapitalPolizaANT.Text))
                        {
                            ddlTpoPoliza.SelectedValue = "2";
                            txtCoditoTipoPoliza.Text = ddlTpoPoliza.SelectedValue;
                        }
                    }
                }
                else
                {
                    txtCapital.Text = null;
                    OKMessageBox1.ShowMessage("Tiene que seleccionar un Poliza cancelada....");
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


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VALIDA TIPO POLIZA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VALIDA TIPO POLIZA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void txtTazaInteres_TextChanged(object sender, EventArgs e)
    {
        txtCertAportacion.Text = "0.00";
        if (txtTipoPersona.Text.Trim().Equals("1"))
        {
            txtCodPorcentaje.Text = "2";
        }
        else
        {
            txtCodPorcentaje.Text = lblInsFinan.Text;
        }

        if (txtCapital.Text.Trim().Length == 0)
        {
            return;
        }
        if (txtDiasPlazo.Text.Trim().Length == 0)
        {
            txtDiasPlazo.Focus();
            cmbTipo.Style.Add("display", "none");
            return;
        }
        try
        {
            if (lblCambiaTasa.Text.Equals("0"))
            {
                for (int i = 0; i < grdParametros.Rows.Count; i++)
                {
                    if (grdParametros.Rows[i].Cells[0].Text == "1")
                    {
                        if (Convert.ToDecimal(txtTazaInteres.Text) > Convert.ToDecimal(grdParametros.Rows[i].Cells[2].Text))
                        {
                            txtTazaInteres.Text = "";
                            OKMessageBox1.ShowMessage("La Tasa ingresada no pude ser superior a la tasa parametrizada.");
                            return;
                        }
                    }
                }
            }

            cmbTipo.Enabled = true;
            System.Collections.ArrayList arr = new System.Collections.ArrayList();
            DataSet dt = (new clsCaja((objGeneral)Session["servidor"])).CargarP_Certificados_ParamCambiaTasaInt(txtMoneda.Text,
                                    txtActividad.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, txtProducto.Text, "1",
                                    ((objUsario)Session["usuarios"]).SCodigoUser, (txtCapital.Text), (txtDiasPlazo.Text),
                                    cmbTipo.SelectedValue.ToString(), txtCodPorcentaje.Text, txtTazaInteres.Text, txtSocio.Text, CLASE_POLIZA, out arr, out sError);
            if (arr[0].ToString().Equals("0"))
                txtTazaInteres.Attributes.Add("readonly", "readonly");
            else
                txtTazaInteres.Attributes.Remove("readonly");
            if (arr[0].ToString().Equals("S"))
                chkRetencion.Checked = true;
            else
                chkRetencion.Checked = false;


            txtTotalInteres.Text = arr[1].ToString();
            txtTotalIntMensual.Text = arr[2].ToString();
            txtTotalRetImpPagoInt.Text = arr[3].ToString();
            if (txtTotalIntMensual.Text.Trim().Equals("0"))
            {
                txtTotalIntMensual.Style.Add("display", "none");
                lblIntMensual.Style.Add("display", "none");
                lbltipo.Visible = false;
            }
            txtTotalTotal.Text = arr[4].ToString();
            txtFechaVencimiento.Text = arr[5].ToString();
            cmbTipo.Style.Add("display", "");
            lbltipo.Visible = true;

            txtCertAportacion.Text = arr[6].ToString();

            string sMensajeError, sEtiqueta;
            div_Exception.Visible = false;
            for (int i = 0; i < grdParametros.Rows.Count; i++)
            {
                if (grdParametros.Rows[i].Cells[0].Text == "1")
                {
                    if (Convert.ToDecimal(txtTazaInteres.Text) == Convert.ToDecimal(grdParametros.Rows[i].Cells[2].Text))
                    {
                        OKMessageBox1.ShowMessage("La Tasa ingresada no pude ser igual a la tasa parametrizada.");
                        return;
                    }

                    //if (Convert.ToDecimal(txtTazaInteres.Text) > Convert.ToDecimal(grdParametros.Rows[i].Cells[2].Text))
                    //{
                    //    //TipoExcepciones(out sMensajeError, out sEtiqueta);
                    //    if (sMensajeError.Length != 0)
                    //    {
                    //        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    //        if (sMensajeErrorAUDI.Length == 0)
                    //        {
                    //            OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                    //            return;
                    //        }
                    //        else
                    //        {
                    //            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    //            return;
                    //        }
                    //    }
                    //    else
                    //    {
                    //        ddlExcepciones.SelectedIndex = 0;
                    //        div_Exception.Visible = true;
                    //    }
                    //}
                }
            }


        }
        catch (Exception ee)
        {
            cmbTipo.Style.Add("display", "none");
            txtTazaInteres.Text = "";
            txtTotalInteres.Text = "";
            txtTotalRetImpPagoInt.Text = "";
            txtTotalTotal.Text = "";
            txtTotalIntMensual.Text = "";
            txtFechaVencimiento.Text = "";
            txtCertAportacion.Text = "";
        }
    }

    protected void cmbTipo_SelectedIndexChanged(object sender, EventArgs e)
    {
        chkRetencion.Enabled = false;
        if (cmbTipo.SelectedValue == "ME")
        {
            chkRetencion.Checked = true;
            chkRetencion_CheckedChanged(null, null);
        }

        if (cmbTipo.SelectedValue == "VC" && int.Parse(txtDiasPlazo.Text) > 180)
        {
            //chkRetencion.Checked = false;
            chkRetencion_CheckedChanged(null, null);
        }

        if (cmbTipo.SelectedValue == "VC" && int.Parse(txtDiasPlazo.Text) < 180)
        {
            //chkRetencion.Checked = true;
            chkRetencion_CheckedChanged(null, null);
        }
    }

    protected void chkRetencion_CheckedChanged(object sender, EventArgs e)
    {
        if (txtTipoPersona.Text.Trim().Equals("1"))
        {
            txtCodPorcentaje.Text = "2";

        }
        else
        {
            if (txtinstitucionfinanciera.Text == "S")
            {
                txtCodPorcentaje.Text = "1";
            }
            else
            {
                txtCodPorcentaje.Text = "2";
            }
        }



        if (txtCapital.Text.Trim().Length == 0)
            return;
        if (txtDiasPlazo.Text.Trim().Length == 0)
        {
            cmbTipo.Style.Add("display", "none");
            lbltipo.Visible = false;
            return;
        }

        string sRet = "";
        //busca si tiene retencion
        try
        {
            System.Collections.ArrayList arr1 = new System.Collections.ArrayList();
            DataSet dt = (new clsCaja((objGeneral)Session["servidor"])).CargarP_Certificados_ParamCambiaTasaInt(txtMoneda.Text,
                                    txtActividad.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, txtProducto.Text, "1",
                                    ((objUsario)Session["usuarios"]).SCodigoUser, (txtCapital.Text), (txtDiasPlazo.Text),
                                    cmbTipo.SelectedValue.ToString(), txtCodPorcentaje.Text, txtTazaInteres.Text, txtSocio.Text, CLASE_POLIZA, out arr1, out sError);

            if (arr1[0].ToString().Equals("S"))
                chkRetencion.Checked = true;

            else
                chkRetencion.Checked = false;

        }
        catch (Exception ex)
        {

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : RECUPERA RETENCION INTERES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : RECUPERA RETENCION INTERES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }



        if (chkRetencion.Checked)
            sRet = "S";
        else
            sRet = "N";
        System.Collections.ArrayList arr = new System.Collections.ArrayList();
        arr = (new clsCaja((objGeneral)Session["servidor"])).CargarCambio_Retencion(
                        txtActividad.Text, ((objUsario)Session["usuarios"]).SCodigoEmp, txtProducto.Text,
                        "1", txtCapital.Text, txtDiasPlazo.Text, txtTazaInteres.Text, sRet,
                        cmbTipo.SelectedValue.ToString(), txtCodPorcentaje.Text, txtSocio.Text, out sError);
        txtTotalInteres.Text = arr[0].ToString();
        txtTotalIntMensual.Text = arr[1].ToString();
        txtTotalRetImpPagoInt.Text = arr[2].ToString();
        if (txtTotalIntMensual.Text.Trim().Equals("0"))
        {
            txtTotalIntMensual.Style.Add("display", "none");
            lblIntMensual.Style.Add("display", "none");
        }
        else
        {
            txtTotalIntMensual.Style.Add("display", "display");
            lblIntMensual.Style.Add("display", "display");
        }
        txtTotalTotal.Text = arr[3].ToString();
    }

    protected void txtTipo_TextChanged(object sender, EventArgs e)
    {
        string vuelve = cmbPorcentajes.SelectedValue;

        try
        {
            cmbTipo.SelectedValue = txtTipo.Text;
        }
        catch
        {
            cmbTipo.SelectedValue = vuelve;
        }
    }

    protected void txtCodRef_TextChanged(object sender, EventArgs e)
    {
        string vuelve = cmbUsuarios.SelectedValue;

        try
        {
            cmbUsuarios.SelectedValue = txtCodRef.Text;
        }
        catch
        {
            cmbUsuarios.SelectedValue = vuelve;
        }
    }

    protected void txtCodPorcentaje_TextChanged(object sender, EventArgs e)
    {
        string vuelve = cmbPorcentajes.SelectedValue;

        try
        {
            cmbPorcentajes.SelectedValue = txtCodPorcentaje.Text;
        }
        catch
        {
            cmbPorcentajes.SelectedValue = vuelve;
        }

    }

    protected void cmbPorcentajes_SelectedIndexChanged(object sender, EventArgs e)
    {
        chkRetencion_CheckedChanged(null, null);
    }

    protected void cmbPorcentajes_TextChanged(object sender, EventArgs e)
    {
        txtCodPorcentaje.Text = cmbPorcentajes.SelectedValue.ToString();
    }

    private void TipoPoliza()
    {
        string sEtiqueta = "";
        string sMensajeError = "";

        try
        {
            DataSet ds = (new clsCaja((objGeneral)Session["servidor"])).ListaTipoPoliza(out sError);
            if (sError.Length == 0)
            {
                ddlTpoPoliza.DataValueField = "CODIGO";
                ddlTpoPoliza.DataTextField = "DESCRIPCION";

                ddlTpoPoliza.DataSource = ds.Tables[0];
                ddlTpoPoliza.DataBind();

                ddlTpoPoliza_SelectedIndexChanged(null, null);
            }
            else
            {
                sEtiqueta = "ERROR : LISTA EXCEPCIONES";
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

            sEtiqueta = "Exception : LISTA EXCEPCIONES";
            sMensajeError = "Ha ocurrido un error al momento de listar las excepciones..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    private void CargarFormaPago()
    {
        DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).CargarActividadProductoEmpresa(
                    ((objUsario)Session["usuarios"]).SCodigoEmp, "1", out sError);
        txtActividad.Text = dt.Tables[0].Rows[0]["codigo_act_financiera"].ToString();
        txtNombreActividad.Text = dt.Tables[0].Rows[0]["descripcion"].ToString();
        txtProducto.Text = dt.Tables[0].Rows[0]["codigo_producto"].ToString();
        txtNombreProducto.Text = dt.Tables[0].Rows[0]["descripcion_producto"].ToString();
        cmbTipo.DataValueField = "CODIGO";
        cmbTipo.DataTextField = "DESCRIPCION";
        cmbTipo.DataSource = dt.Tables[1];
        cmbTipo.DataBind();
    }
    
    private void CargaAsesoresPolizas()
    {
        string sError, sPvError;
        DataSet dt = (new clsCaja((objGeneral)Session["servidor"])).ListaAsesoresPoliza(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, out sPvError, out sError);
        if (sError.Length == 0)
        {
            if (sPvError.Length == 0)
            {
                cmbUsuarios.DataTextField = "nombres";
                cmbUsuarios.DataValueField = "codigo_usuario";
                cmbUsuarios.DataSource = dt.Tables[0];
                cmbUsuarios.DataBind();

                txtCodRef.Text = cmbUsuarios.SelectedValue.ToString();
            }
            else
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTA ASESORES", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTA ASESORES");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTA ASESORES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTA ASESORES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void TipoPersona()
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        DataSet dt1 = ((new clsInformacion(objGen)).CargarDatosSql("SELECT sing_tipopersona FROM v_datos_socios WHERE CODIGO_SOCIO=" + txtSocio.Text, out sError));
        try
        {
            txtTipoPersona.Text = dt1.Tables[0].Rows[0]["sing_tipopersona"].ToString().Trim();
        }
        catch { }
    }
    #endregion
}