using CapaDatosObjetos;
using CapaDeDatosCredito;
using CapaDeValidacion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Credito_EncuestaCreditos : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ENCUESTA_CRED";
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
            ListaTipoEncuentas();
            txtFechaIniLiq.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFechaFinalLiq.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFechaBusquedaEnc.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFechaFinBusquedaEnc.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

            lblIP.Text = HttpContext.Current.Request.ServerVariables["REMOTE_ADDR"];

            ListarEncuestas(txtFechaBusquedaEnc.Text, txtFechaFinBusquedaEnc.Text);
            btnBuscarCredLiq_Click(null, null);
        }
    }

    public bool isEnabledSavingInquery()
    {
        int counter = 0;

        /**
         * Pregunta 1
         */
        for (int i = 0; i < grdPregunta1.Rows.Count; i++)
        {
            if (!((CheckBox)grdPregunta1.Rows[i].FindControl("chkPreg1")).Checked)
                counter++;
        }
        if (counter == grdPregunta1.Rows.Count) return false;

        /**
         * Pregunta 2
         */
        counter = 0;
        for (int i = 0; i < grdPregunta2.Rows.Count; i++)
        {
            if (!((CheckBox)grdPregunta2.Rows[i].FindControl("chkPreg2")).Checked)
                counter++;
        }
        if (counter == grdPregunta2.Rows.Count) return false;

        /**
         * Pregunta 3
         */
        counter = 0;
        for (int i = 0; i < grdPregunta3.Rows.Count; i++)
        {
            if (!((CheckBox)grdPregunta3.Rows[i].FindControl("chkPreg3")).Checked)
                counter++;
        }
        if (counter == grdPregunta3.Rows.Count) return false;

        /**
         * Pregunta 4
         */
        counter = 0;
        for (int i = 0; i < grdPregunta4.Rows.Count; i++)
        {
            if (!((CheckBox)grdPregunta4.Rows[i].FindControl("chkPreg4")).Checked)
                counter++;
        }
        if (counter == grdPregunta4.Rows.Count) return false;

        /**
         * Pregunta 5
         */
        counter = 0;
        for (int i = 0; i < grdPregunta5.Rows.Count; i++)
        {
            if (!((CheckBox)grdPregunta5.Rows[i].FindControl("chkPreg5")).Checked)
                counter++;
        }
        if (counter == grdPregunta5.Rows.Count) return false;

        /**
         * Pregunta 6
         */
        counter = 0;
        for (int i = 0; i < grdPregunta6.Rows.Count; i++)
        {
            if (!((CheckBox)grdPregunta6.Rows[i].FindControl("chkPreg6")).Checked)
                counter++;
        }
        if (counter == grdPregunta6.Rows.Count) return false;

        /**
         * Pregunta 7
         */
        counter = 0;
        for (int i = 0; i < grdPregunta7.Rows.Count; i++)
        {
            if (!((CheckBox)grdPregunta7.Rows[i].FindControl("chkPreg7")).Checked)
                counter++;
        }
        if (counter == grdPregunta7.Rows.Count) return false;

        /**
         * Pregunta 8
         */
        counter = 0;
        for (int i = 0; i < grdPregunta8.Rows.Count; i++)
        {
            if (!((CheckBox)grdPregunta8.Rows[i].FindControl("chkPreg8")).Checked)
                counter++;
        }
        if (counter == grdPregunta8.Rows.Count) return false;

        /**
         * Pregunta 9
         */
        counter = 0;
        for (int i = 0; i < grdPregunta9.Rows.Count; i++)
        {
            if (!((CheckBox)grdPregunta9.Rows[i].FindControl("chkPreg9")).Checked)
                counter++;
        }
        if (counter == grdPregunta9.Rows.Count) return false;

        /**
         * Pregunta 10
         */
        counter = 0;
        for (int i = 0; i < grdPregunta10.Rows.Count; i++)
        {
            if (!((CheckBox)grdPregunta10.Rows[i].FindControl("chkPreg10")).Checked)
                counter++;
        }
        if (counter == grdPregunta10.Rows.Count) return false;


        return true;
    }

    public void limpiarCamposEncuesta()
    {
        txtObservaciones.Text = "";
        chkCierraEncuesta.Checked = false;
        btnEnviar.Enabled = true;
        lblNumEncuesta.Text = "";
        lblCodSocio.Text = "";
        lblAuxP1.Text = "";
        lblAuxP2.Text = "";
        lblAuxP3.Text = "";
        lblAuxP4.Text = "";
        lblAuxP5.Text = "";
        lblAuxP6.Text = "";
        lblAuxP7.Text = "";
        lblAuxP8.Text = "";
        lblAuxP9.Text = "";
        lblAuxP10.Text = "";

        /*
         * Pregunta 1
         */
        for (int i = 0; i < grdPregunta1.Rows.Count; i++)
        {
            ((CheckBox)grdPregunta1.Rows[i].FindControl("chkPreg1")).Checked = false;
        }

        /*
         * Pregunta 2
         */
        for (int i = 0; i < grdPregunta2.Rows.Count; i++)
        {
            ((CheckBox)grdPregunta2.Rows[i].FindControl("chkPreg2")).Checked = false;
        }

        /*
         * Pregunta 3
         */
        for (int i = 0; i < grdPregunta3.Rows.Count; i++)
        {
            ((CheckBox)grdPregunta3.Rows[i].FindControl("chkPreg3")).Checked = false;
        }

        /*
         * Pregunta 4
         */
        for (int i = 0; i < grdPregunta4.Rows.Count; i++)
        {
            ((CheckBox)grdPregunta4.Rows[i].FindControl("chkPreg4")).Checked = false;
        }
    }

    public void ListaCreditos(string sEstadoVisualiza, string sFechaInicial, string sFechaFinal, out DataSet dsOUT, out string sMensajeError, out string sEtiqueta)
    {
        string sMensajeErrorFechas;
        sEtiqueta = "";
        sMensajeError = "";
        dsOUT = null;

        if (sFechaInicial.Length != 0 && sFechaFinal.Length != 0)
        {
            string sValidaFechas = (new clsValidacion()).ValidaFecha("2", sFechaInicial, sFechaFinal, out sMensajeErrorFechas);
            if (sMensajeErrorFechas.Length != 0)
            {
                sEtiqueta = "VALIDA FECHAS";
                sMensajeError = sMensajeErrorFechas;
                return;
            }
        }
        else
        {
            sMensajeError = "Tiene que Ingresar la Fecha Incial y la Fecha Final...";
            return;
        }


        try
        {
            DataSet ds = (new clsEncuestaCredito((objGeneral)Session["servidor"])).ListaBandejasCreditoLiq(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, sEstadoVisualiza, sFechaInicial, sFechaFinal, out sError);
            if (sError.Length == 0)
            {
                dsOUT = ds;
            }
            else
            {
                sEtiqueta = "ERROR : LISTA BANDEJAS DE CREDITO";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : LISTA BANDEJAS DE CREDITO";
            sMensajeError = "" + ex;
        }
    }


    protected void btnBuscarCredLiq_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        DataSet ds = null;
        ListaCreditos("L", txtFechaIniLiq.Text, txtFechaFinalLiq.Text, out ds, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            grdCreditosLiquidados.DataSource = ds.Tables[0];
            grdCreditosLiquidados.DataBind();
        }
        else
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdCreditosLiquidados_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "encuesta")
        {
            int index = int.Parse(e.CommandArgument.ToString());
            GridViewRow row = grdCreditosLiquidados.Rows[index];
            modalEncuesta.Visible = true;
            lblNumCred.Text = ((Label)row.FindControl("lnkNumCreditoGRDCREDALIQ")).Text;
            lblCodSocio.Text = ((Label)row.FindControl("lnkCodigoSocioGRDCREDALIQ")).Text;
            lblNomSucModal.Text = ((Label)row.FindControl("lblNombreSucursalGRDCREDALIQ")).Text;
            lblNomSocioModal.Text = ((Label)row.FindControl("lblNombreSocioGRDCREDALIQ")).Text;
            lblNomOficialModal.Text = ((Label)row.FindControl("lblNomOficialCreditoGRDCREDALIQ")).Text;

            CargarNumerosTelefonicos(lblCodSocio.Text);
            btnEnviar.Enabled = true;

            ddTipoEncuenta_SelectedIndexChanged(null, null);
        }

    }

    public void ListaTipoEncuentas()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        DataSet ds = null;

        string sPVError;

        try
        {
            ds = (new clsEncuestaCredito(objGen)).ListaTipoEncuentas(out sPVError, out sError);
            if (sError.Trim().Length == 0)
            {
                if (sPVError.Trim().Length == 0)
                {
                    ddTipoEncuenta.DataValueField = "CODIGO_PARAM_ENCUESTA";
                    ddTipoEncuenta.DataTextField = "DESCRIPCION";
                    ddTipoEncuenta.DataSource = ds.Tables[0];
                    ddTipoEncuenta.DataBind();
                    ddTipoEncuenta_SelectedIndexChanged(null, null);
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTAR TIPO ENCUESTA", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTAR TIPO ENCUESTA");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR TIPO ENCUESTA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR TIPO ENCUESTA");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR TIPO ENCUESTA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR TIPO ENCUESTA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void ListarPreguntas(string sCodParam, string sCodPregunta, out DataSet ds)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        ds = null;

        string sPVError;

        try
        {
            ds = (new clsEncuestaCredito(objGen)).ListadoPreguntas(sCodParam, sCodPregunta, out sPVError, out sError);
            if (sError.Trim().Length == 0)
            {
                if (sPVError.Trim().Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTAR PREGUNTAS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTAR PREGUNTAS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR PREGUNTAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR PREGUNTAS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR PREGUNTAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR PREGUNTAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void BuscaNumPreguntas(string sCodPregunta, out DataSet ds)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        ds = null;

        string sPVError;

        try
        {
            ds = (new clsEncuestaCredito(objGen)).BuscaNumeroPreguntas(sCodPregunta, out sPVError, out sError);
            if (sError.Trim().Length == 0)
            {
                if (sPVError.Trim().Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTAR PREGUNTAS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTAR PREGUNTAS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR PREGUNTAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR PREGUNTAS");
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
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR PREGUNTAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR PREGUNTAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void cargarDatosEncuesta()
    {
        DataSet p1, p2, p3, p4, p5, p6, p7, p8, p9, p10, dsNumPreguntas;
        int aux1 = 1, sNumPreguntas;

        divP1.Visible = false;
        divP2.Visible = false;
        divP3.Visible = false;
        divP4.Visible = false;
        divP5.Visible = false;
        divP6.Visible = false;
        divP7.Visible = false;
        divP8.Visible = false;
        divP9.Visible = false;
        divP10.Visible = false;

        BuscaNumPreguntas(txtCodigoTipoEncuenta.Text, out dsNumPreguntas);
        sNumPreguntas = int.Parse(dsNumPreguntas.Tables[0].Rows[0]["NUMERO_PREGUNTAS"].ToString());

        for (int i = 0; i < sNumPreguntas; i++)
        {
            if (aux1 == 1)
                divP1.Visible = true;

            if (aux1 == 2)
                divP2.Visible = true;

            if (aux1 == 3)
                divP3.Visible = true;

            if (aux1 == 4)
                divP4.Visible = true;

            if (aux1 == 5)
                divP5.Visible = true;

            if (aux1 == 6)
                divP6.Visible = true;

            if (aux1 == 7)
                divP7.Visible = true;

            if (aux1 == 8)
                divP8.Visible = true;

            if (aux1 == 9)
                divP9.Visible = true;

            if (aux1 == 10)
                divP10.Visible = true;

            aux1++;
        }


        //Pregunta 1
        try
        {
            if (divP1.Visible == true)
            {
                ListarPreguntas(txtCodigoTipoEncuenta.Text, "1", out p1);
                lblCodPregunta1.Text = p1.Tables[0].Rows[0]["CODIGO_PREGUNTA"].ToString();
                lblPregunta1.Text = p1.Tables[0].Rows[0]["DESCRIPCION_PREGUNTA"].ToString();
                grdPregunta1.DataSource = p1.Tables[0];
                grdPregunta1.DataBind();
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR PREGUNTA 1", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR PREGUNTA 1");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

        //Pregunta 2
        try
        {
            if (divP2.Visible == true)
            {
                ListarPreguntas(txtCodigoTipoEncuenta.Text, "2", out p2);
                lblCodPregunta2.Text = p2.Tables[0].Rows[0]["CODIGO_PREGUNTA"].ToString();
                lblPregunta2.Text = p2.Tables[0].Rows[0]["DESCRIPCION_PREGUNTA"].ToString();
                grdPregunta2.DataSource = p2.Tables[0];
                grdPregunta2.DataBind();
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR PREGUNTA 2", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR PREGUNTA 2");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

        //Pregunta 3
        try
        {
            if (divP3.Visible == true)
            {
                ListarPreguntas(txtCodigoTipoEncuenta.Text, "3", out p3);
                lblCodPregunta3.Text = p3.Tables[0].Rows[0]["CODIGO_PREGUNTA"].ToString();
                lblPregunta3.Text = p3.Tables[0].Rows[0]["DESCRIPCION_PREGUNTA"].ToString();
                grdPregunta3.DataSource = p3.Tables[0];
                grdPregunta3.DataBind();
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR PREGUNTA 3", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR PREGUNTA 3");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

        //Pregunta 4
        try
        {
            if (divP4.Visible == true)
            {
                ListarPreguntas(txtCodigoTipoEncuenta.Text, "4", out p4);
                lblCodPregunta4.Text = p4.Tables[0].Rows[0]["CODIGO_PREGUNTA"].ToString();
                lblPregunta4.Text = p4.Tables[0].Rows[0]["DESCRIPCION_PREGUNTA"].ToString();
                grdPregunta4.DataSource = p4.Tables[0];
                grdPregunta4.DataBind();
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR PREGUNTA 4", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR PREGUNTA 4");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

        //Pregunta 5
        try
        {
            if (divP5.Visible == true)
            {
                ListarPreguntas(txtCodigoTipoEncuenta.Text, "5", out p5);
                lblCodigoPregunta5.Text = p5.Tables[0].Rows[0]["CODIGO_PREGUNTA"].ToString();
                lblPregunta5.Text = p5.Tables[0].Rows[0]["DESCRIPCION_PREGUNTA"].ToString();
                grdPregunta5.DataSource = p5.Tables[0];
                grdPregunta5.DataBind();
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR PREGUNTA 5", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR PREGUNTA 5");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

        //Pregunta 6
        try
        {
            if (divP6.Visible == true)
            {
                ListarPreguntas(txtCodigoTipoEncuenta.Text, "6", out p6);
                lblCodigoPregunta6.Text = p6.Tables[0].Rows[0]["CODIGO_PREGUNTA"].ToString();
                lblPregunta6.Text = p6.Tables[0].Rows[0]["DESCRIPCION_PREGUNTA"].ToString();
                grdPregunta6.DataSource = p6.Tables[0];
                grdPregunta6.DataBind();
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR PREGUNTA 6", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR PREGUNTA 6");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

        //Pregunta 7
        try
        {
            if (divP7.Visible == true)
            {
                ListarPreguntas(txtCodigoTipoEncuenta.Text, "7", out p7);
                lblCodigoPregunta7.Text = p7.Tables[0].Rows[0]["CODIGO_PREGUNTA"].ToString();
                lblPregunta7.Text = p7.Tables[0].Rows[0]["DESCRIPCION_PREGUNTA"].ToString();
                grdPregunta7.DataSource = p7.Tables[0];
                grdPregunta7.DataBind();
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR PREGUNTA 7", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR PREGUNTA 7");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

        //Pregunta 8
        try
        {
            if (divP8.Visible == true)
            {
                ListarPreguntas(txtCodigoTipoEncuenta.Text, "8", out p8);
                lblCodigoPregunta8.Text = p8.Tables[0].Rows[0]["CODIGO_PREGUNTA"].ToString();
                lblPregunta8.Text = p8.Tables[0].Rows[0]["DESCRIPCION_PREGUNTA"].ToString();
                grdPregunta8.DataSource = p8.Tables[0];
                grdPregunta8.DataBind();
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR PREGUNTA 8", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR PREGUNTA 8");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

        //Pregunta 9
        try
        {
            if (divP9.Visible == true)
            {
                ListarPreguntas(txtCodigoTipoEncuenta.Text, "9", out p9);
                lblCodigoPregunta9.Text = p9.Tables[0].Rows[0]["CODIGO_PREGUNTA"].ToString();
                lblPregunta9.Text = p9.Tables[0].Rows[0]["DESCRIPCION_PREGUNTA"].ToString();
                grdPregunta9.DataSource = p9.Tables[0];
                grdPregunta9.DataBind();
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR PREGUNTA 9", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR PREGUNTA 9");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

        //Pregunta 10
        try
        {
            if (divP10.Visible == true)
            {
                ListarPreguntas(txtCodigoTipoEncuenta.Text, "10", out p10);
                lblCodigoPregunta10.Text = p10.Tables[0].Rows[0]["CODIGO_PREGUNTA"].ToString();
                lblPregunta10.Text = p10.Tables[0].Rows[0]["DESCRIPCION_PREGUNTA"].ToString();
                grdPregunta10.DataSource = p10.Tables[0];
                grdPregunta10.DataBind();
            }
        }
        catch (Exception ex)
        {
          
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR PREGUNTA 10", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR PREGUNTA 10");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnCancelar_Click(object sender, EventArgs e)
    {
        modalEncuesta.Visible = false;
        limpiarCamposEncuesta();
    }

    protected void btnEnviar_Click(object sender, EventArgs e)
    {
        string numEncuesta = "";
        string estado = "";
        string sPVError = "";

        bool grabar = true;

        if (chkCierraEncuesta.Checked)
        {
            // Valida que se ingresen todos los datos
            if (isEnabledSavingInquery())
            {
                estado = "C";
                GrabarEncuesta("S", "0", out numEncuesta, lblNumCred.Text, txtCodigoTipoEncuenta.Text, "1", "1", txtObservaciones.Text, lblCodSocio.Text, "", estado, out sPVError, out sError);
                if (sError.Trim().Length == 0)
                {
                    if (sPVError.Trim().Length == 0)
                    {
                        lblNumEncuesta.Text = numEncuesta;
                        for (int i = 0; i < grdPregunta1.Rows.Count; i++)
                        {
                            if (((CheckBox)grdPregunta1.Rows[i].FindControl("chkPreg1")).Checked == true)
                            {
                                GrabarEncuesta("N", lblNumEncuesta.Text, out numEncuesta, lblNumCred.Text, txtCodigoTipoEncuenta.Text, lblCodPregunta1.Text, ((Label)grdPregunta1.Rows[i].FindControl("lblValueGP1")).Text, "",
                                lblCodSocio.Text, "", estado, out sPVError, out sError);
                                if (sError.Trim().Length == 0)
                                {
                                    if (sPVError.Trim().Length != 0)
                                    {
                                        
                                        grabar = false;
                                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GRABAR DETALLE ENCUESTA", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                        if (sMensajeErrorAUDI.Length == 0)
                                        {
                                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GRABAR DETALLE ENCUESTA");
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
                                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GRABAR DETALLE ENCUESTA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                    if (sMensajeErrorAUDI.Length == 0)
                                    {
                                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GRABAR DETALLE ENCUESTA");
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

                        if (grabar)
                        {
                            for (int i = 0; i < grdPregunta2.Rows.Count; i++)
                            {
                                if (((CheckBox)grdPregunta2.Rows[i].FindControl("chkPreg2")).Checked == true)
                                {
                                    GrabarEncuesta("N", lblNumEncuesta.Text, out numEncuesta, lblNumCred.Text, txtCodigoTipoEncuenta.Text, lblCodPregunta2.Text, ((Label)grdPregunta2.Rows[i].FindControl("lblValueGP2")).Text, "",
                                    lblCodSocio.Text, ((TextBox)grdPregunta2.Rows[i].FindControl("txtObservacionesP2")).Text, estado, out sPVError, out sError);
                                    if (sError.Trim().Length == 0)
                                    {
                                        if (sPVError.Trim().Length != 0)
                                        {
                                            
                                            grabar = false;
                                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GRABAR DETALLE ENCUESTA", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                            if (sMensajeErrorAUDI.Length == 0)
                                            {
                                                OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GRABAR DETALLE ENCUESTA");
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
                                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GRABAR DETALLE ENCUESTA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                        if (sMensajeErrorAUDI.Length == 0)
                                        {
                                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GRABAR DETALLE ENCUESTA");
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
                        }

                        if (grabar)
                        {
                            for (int i = 0; i < grdPregunta3.Rows.Count; i++)
                            {
                                if (((CheckBox)grdPregunta3.Rows[i].FindControl("chkPreg3")).Checked)
                                {
                                    GrabarEncuesta("N", lblNumEncuesta.Text, out numEncuesta, lblNumCred.Text, txtCodigoTipoEncuenta.Text, lblCodPregunta3.Text, ((Label)grdPregunta3.Rows[i].FindControl("lblValueGP3")).Text, "",
                                    lblCodSocio.Text, "", estado, out sPVError, out sError);
                                    if (sError.Trim().Length == 0)
                                    {
                                        if (sPVError.Trim().Length != 0)
                                        {
                                            
                                            grabar = false;
                                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GRABAR DETALLE ENCUESTA", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                            if (sMensajeErrorAUDI.Length == 0)
                                            {
                                                OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GRABAR DETALLE ENCUESTA");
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
                                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GRABAR DETALLE ENCUESTA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                        if (sMensajeErrorAUDI.Length == 0)
                                        {
                                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GRABAR DETALLE ENCUESTA");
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
                        }

                        if (grabar)
                        {
                            for (int i = 0; i < grdPregunta4.Rows.Count; i++)
                            {
                                if (((CheckBox)grdPregunta4.Rows[i].FindControl("chkPreg4")).Checked)
                                {
                                    GrabarEncuesta("N", lblNumEncuesta.Text, out numEncuesta, lblNumCred.Text, txtCodigoTipoEncuenta.Text, lblCodPregunta4.Text, ((Label)grdPregunta4.Rows[i].FindControl("lblValueGP4")).Text, "",
                                    lblCodSocio.Text, ((TextBox)grdPregunta4.Rows[i].FindControl("txtObservacionesP4")).Text, estado, out sPVError, out sError);
                                    if (sError.Trim().Length == 0)
                                    {
                                        if (sPVError.Trim().Length != 0)
                                        {
                                            
                                            grabar = false;
                                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GRABAR DETALLE ENCUESTA", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                            if (sMensajeErrorAUDI.Length == 0)
                                            {
                                                OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GRABAR DETALLE ENCUESTA");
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
                                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GRABAR DETALLE ENCUESTA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                        if (sMensajeErrorAUDI.Length == 0)
                                        {
                                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GRABAR DETALLE ENCUESTA");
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
                        }

                        if (grabar)
                        {
                            for (int i = 0; i < grdPregunta5.Rows.Count; i++)
                            {
                                if (((CheckBox)grdPregunta5.Rows[i].FindControl("chkPreg5")).Checked)
                                {
                                    GrabarEncuesta("N", lblNumEncuesta.Text, out numEncuesta, lblNumCred.Text, txtCodigoTipoEncuenta.Text, lblCodigoPregunta5.Text, ((Label)grdPregunta5.Rows[i].FindControl("lblValueGP5")).Text, "",
                                    lblCodSocio.Text, ((TextBox)grdPregunta5.Rows[i].FindControl("txtObservacionesP5")).Text, estado, out sPVError, out sError);
                                    if (sError.Trim().Length == 0)
                                    {
                                        if (sPVError.Trim().Length != 0)
                                        {
                                            
                                            grabar = false;
                                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GRABAR DETALLE ENCUESTA", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                            if (sMensajeErrorAUDI.Length == 0)
                                            {
                                                OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GRABAR DETALLE ENCUESTA");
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
                                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GRABAR DETALLE ENCUESTA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                        if (sMensajeErrorAUDI.Length == 0)
                                        {
                                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GRABAR DETALLE ENCUESTA");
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
                        }

                        if (grabar)
                        {
                            for (int i = 0; i < grdPregunta6.Rows.Count; i++)
                            {
                                if (((CheckBox)grdPregunta6.Rows[i].FindControl("chkPreg6")).Checked)
                                {
                                    GrabarEncuesta("N", lblNumEncuesta.Text, out numEncuesta, lblNumCred.Text, txtCodigoTipoEncuenta.Text, lblCodigoPregunta6.Text, ((Label)grdPregunta6.Rows[i].FindControl("lblValueGP6")).Text, "",
                                    lblCodSocio.Text, ((TextBox)grdPregunta6.Rows[i].FindControl("txtObservacionesP6")).Text, estado, out sPVError, out sError);
                                    if (sError.Trim().Length == 0)
                                    {
                                        if (sPVError.Trim().Length != 0)
                                        {
                                            
                                            grabar = false;
                                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GRABAR DETALLE ENCUESTA", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                            if (sMensajeErrorAUDI.Length == 0)
                                            {
                                                OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GRABAR DETALLE ENCUESTA");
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
                                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GRABAR DETALLE ENCUESTA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                        if (sMensajeErrorAUDI.Length == 0)
                                        {
                                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GRABAR DETALLE ENCUESTA");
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
                        }

                        if (grabar)
                        {
                            for (int i = 0; i < grdPregunta7.Rows.Count; i++)
                            {
                                if (((CheckBox)grdPregunta7.Rows[i].FindControl("chkPreg7")).Checked)
                                {
                                    GrabarEncuesta("N", lblNumEncuesta.Text, out numEncuesta, lblNumCred.Text, txtCodigoTipoEncuenta.Text, lblCodigoPregunta7.Text, ((Label)grdPregunta7.Rows[i].FindControl("lblValueGP7")).Text, "",
                                    lblCodSocio.Text, ((TextBox)grdPregunta7.Rows[i].FindControl("txtObservacionesP7")).Text, estado, out sPVError, out sError);
                                    if (sError.Trim().Length == 0)
                                    {
                                        if (sPVError.Trim().Length != 0)
                                        {
                                            
                                            grabar = false;
                                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GRABAR DETALLE ENCUESTA", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                            if (sMensajeErrorAUDI.Length == 0)
                                            {
                                                OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GRABAR DETALLE ENCUESTA");
                                                return;
                                            }
                                            else
                                            {
                                                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                                                return;
                                            }



                                            // break;
                                        }
                                    }
                                    else
                                    {
                                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GRABAR DETALLE ENCUESTA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                        if (sMensajeErrorAUDI.Length == 0)
                                        {
                                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GRABAR DETALLE ENCUESTA");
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
                        }

                        if (grabar)
                        {
                            for (int i = 0; i < grdPregunta8.Rows.Count; i++)
                            {
                                if (((CheckBox)grdPregunta8.Rows[i].FindControl("chkPreg8")).Checked)
                                {
                                    GrabarEncuesta("N", lblNumEncuesta.Text, out numEncuesta, lblNumCred.Text, txtCodigoTipoEncuenta.Text, lblCodigoPregunta8.Text, ((Label)grdPregunta8.Rows[i].FindControl("lblValueGP8")).Text, "",
                                    lblCodSocio.Text, ((TextBox)grdPregunta8.Rows[i].FindControl("txtObservacionesP8")).Text, estado, out sPVError, out sError);
                                    if (sError.Trim().Length == 0)
                                    {
                                        if (sPVError.Trim().Length != 0)
                                        {
                                            
                                            grabar = false;
                                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GRABAR DETALLE ENCUESTA", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                            if (sMensajeErrorAUDI.Length == 0)
                                            {
                                                OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GRABAR DETALLE ENCUESTA");
                                                return;
                                            }
                                            else
                                            {
                                                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                                                return;
                                            }

                                            // break;
                                        }
                                    }
                                    else
                                    {
                                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GRABAR DETALLE ENCUESTA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                        if (sMensajeErrorAUDI.Length == 0)
                                        {
                                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GRABAR DETALLE ENCUESTA");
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
                        }

                        if (grabar)
                        {
                            for (int i = 0; i < grdPregunta9.Rows.Count; i++)
                            {
                                if (((CheckBox)grdPregunta9.Rows[i].FindControl("chkPreg9")).Checked)
                                {
                                    GrabarEncuesta("N", lblNumEncuesta.Text, out numEncuesta, lblNumCred.Text, txtCodigoTipoEncuenta.Text, lblCodigoPregunta9.Text, ((Label)grdPregunta9.Rows[i].FindControl("lblValueGP9")).Text, "",
                                    lblCodSocio.Text, ((TextBox)grdPregunta9.Rows[i].FindControl("txtObservacionesP9")).Text, estado, out sPVError, out sError);
                                    if (sError.Trim().Length == 0)
                                    {
                                        grabar = false;
                                        if (sPVError.Trim().Length != 0)
                                        {
                                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GRABAR DETALLE ENCUESTA", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                            if (sMensajeErrorAUDI.Length == 0)
                                            {
                                                OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GRABAR DETALLE ENCUESTA");
                                                return;
                                            }
                                            else
                                            {
                                                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                                                return;
                                            }
                                            
                                            //break;
                                        }
                                    }
                                    else
                                    {
                                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GRABAR DETALLE ENCUESTA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                        if (sMensajeErrorAUDI.Length == 0)
                                        {
                                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GRABAR DETALLE ENCUESTA");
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
                        }

                        if (grabar)
                        {
                            for (int i = 0; i < grdPregunta10.Rows.Count; i++)
                            {
                                if (((CheckBox)grdPregunta10.Rows[i].FindControl("chkPreg10")).Checked)
                                {
                                    GrabarEncuesta("N", lblNumEncuesta.Text, out numEncuesta, lblNumCred.Text, txtCodigoTipoEncuenta.Text, lblCodigoPregunta10.Text, ((Label)grdPregunta10.Rows[i].FindControl("lblValueGP10")).Text, "",
                                    lblCodSocio.Text, ((TextBox)grdPregunta10.Rows[i].FindControl("txtObservacionesP10")).Text, estado, out sPVError, out sError);
                                    if (sError.Trim().Length == 0)
                                    {
                                        grabar = false;
                                        if (sPVError.Trim().Length != 0)
                                        {
                                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GRABAR DETALLE ENCUESTA", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                            if (sMensajeErrorAUDI.Length == 0)
                                            {
                                                OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GRABAR DETALLE ENCUESTA");
                                                return;
                                            }
                                            else
                                            {
                                                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                                                return;
                                            }
                                           
                                           // break;
                                        }
                                    }
                                    else
                                    {
                                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GRABAR DETALLE ENCUESTA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                        if (sMensajeErrorAUDI.Length == 0)
                                        {
                                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GRABAR DETALLE ENCUESTA");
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
                        }

                        if (grabar)
                        {
                            OKMessageBox1.ShowMessage("Encuesta grabada satisfactoriamente.");
                        }
                        btnBuscarCredLiq_Click(null, null);
                        btnEnviar.Enabled = false;

                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GRABAR CABECERA ENCUESTA", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GRABAR CABECERA ENCUESTA");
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
                   
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GRABAR CABECERA ENCUESTA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GRABAR CABECERA ENCUESTA");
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
                OKMessageBox1.ShowMessage("Para poder grabar la encuesta es necesario responder todas las preguntas!");
                return;
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Debe cerrar la encuesta para poder grabar!");
            return;
        }
    }

    public void ListarEncuestas(string sFechaInicial, string sFechaFinal)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];
        string sPVError = "";

        try
        {
            DataSet ds = (new clsEncuestaCredito(objGen)).ListarEncuestas(sFechaInicial, sFechaFinal, out sPVError, out sError);

            if (sError.Trim().Length == 0)
            {
                if (sPVError.Trim().Length == 0)
                {
                    grdEncuestas.DataSource = ds.Tables[0];
                    grdEncuestas.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTAR ENCUESTA", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTAR ENCUESTA");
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
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR ENCUESTA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR ENCUESTA");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR ENCUESTA", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR ENCUESTA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }

    }

    public void ListarDetEncuestas(string sParam, string sNumEncuesta)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];
        string sPVError = "";

        try
        {
            DataSet ds = (new clsEncuestaCredito(objGen)).ListarDetalleEncuestas(sParam, sNumEncuesta, out sPVError, out sError);

            if (sError.Trim().Length == 0)
            {
                if (sPVError.Trim().Length == 0)
                {
                    grdDetEncuesta.DataSource = ds.Tables[0];
                    grdDetEncuesta.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTAR DETALLE ENCUESTA", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTAR DETALLE ENCUESTA");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR DETALLE ENCUESTA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR DETALLE ENCUESTA");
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
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR DETALLE ENCUESTA", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR DETALLE ENCUESTA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void CargarNumerosTelefonicos(string sCodSocio)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        string sPVError = "";
        DataSet dt = (new clsEncuestaCredito(objGen)).ListarTelefonos(sCodSocio, out sPVError, out sError);
        if (sError.Length == 0)
        {
            if (sPVError.Length == 0)
            {
                grdNumTelSocioGaran.DataSource = dt.Tables[0];
                grdNumTelSocioGaran.DataBind();
            }
            else
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTAR TELEFONOS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTAR TELEFONOS");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR TELEFONOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR TELEFONOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnBuscarEncuesta_Click(object sender, EventArgs e)
    {
        ListarEncuestas(txtFechaBusquedaEnc.Text, txtFechaFinBusquedaEnc.Text);
    }

    #region CHK GRIDS
    protected void chkPreg1_CheckedChanged1(object sender, EventArgs e)
    {
        int aux = 0, aux1 = 0;
        try
        {
            if (lblAuxP1.Text.Length != 0)
                ((CheckBox)grdPregunta1.Rows[int.Parse(lblAuxP1.Text)].FindControl("chkPreg1")).Checked = false;


            for (int i = 0; i < grdPregunta1.Rows.Count; i++)
            {
                if (((CheckBox)grdPregunta1.Rows[i].FindControl("chkPreg1")).Checked == true)
                {
                    lblAuxP1.Text = i.ToString();
                    aux++;

                    if (((Label)grdPregunta1.Rows[i].FindControl("lblTieneOBSPG1")).Text == "S")
                        ((TextBox)grdPregunta1.Rows[i].FindControl("txtObservacionesP1")).Visible = true;
                    else
                        ((TextBox)grdPregunta1.Rows[i].FindControl("txtObservacionesP1")).Visible = false;
                }
                else
                {
                    aux1++;
                    ((TextBox)grdPregunta1.Rows[i].FindControl("txtObservacionesP1")).Text = "";
                }
            }

            if (aux == 0)
                ((CheckBox)grdPregunta1.Rows[int.Parse(lblAuxP1.Text)].FindControl("chkPreg1")).Checked = true;

            if (aux1 == grdPregunta1.Rows.Count)
            {
                ((CheckBox)grdPregunta1.Rows[int.Parse(lblAuxP1.Text)].FindControl("chkPreg1")).Checked = false;
                lblAuxP1.Text = "";
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception: Evento OnCheckedChanged Pregunta1");
        }
    }

    protected void chkPreg2_CheckedChanged(object sender, EventArgs e)
    {
        int aux = 0, aux1 = 0;

        try
        {
            if (lblAuxP2.Text.Length != 0)
                ((CheckBox)grdPregunta2.Rows[int.Parse(lblAuxP2.Text)].FindControl("chkPreg2")).Checked = false;

            for (int i = 0; i < grdPregunta2.Rows.Count; i++)
            {
                if (((CheckBox)grdPregunta2.Rows[i].FindControl("chkPreg2")).Checked)
                {
                    lblAuxP2.Text = i.ToString();
                    aux++;
                    if (((Label)grdPregunta2.Rows[i].FindControl("lblTieneOBSPG2")).Text == "S")
                        ((TextBox)grdPregunta2.Rows[i].FindControl("txtObservacionesP2")).Visible = true;
                    else
                        ((TextBox)grdPregunta2.Rows[i].FindControl("txtObservacionesP2")).Visible = false;
                }
                else
                {
                    aux1++;
                    ((TextBox)grdPregunta2.Rows[i].FindControl("txtObservacionesP2")).Text = "";
                }
            }

            if (aux == 0)
                ((CheckBox)grdPregunta2.Rows[int.Parse(lblAuxP2.Text)].FindControl("chkPreg2")).Checked = true;

            if (aux1 == grdPregunta2.Rows.Count)
            {
                ((CheckBox)grdPregunta2.Rows[int.Parse(lblAuxP2.Text)].FindControl("chkPreg2")).Checked = false;
                lblAuxP2.Text = "";
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception: Evento OnCheckedChanged Pregunta2");
        }
    }

    protected void chkPreg3_CheckedChanged(object sender, EventArgs e)
    {
        int aux = 0, aux1 = 0;

        try
        {
            if (lblAuxP3.Text.Length != 0)
                ((CheckBox)grdPregunta3.Rows[int.Parse(lblAuxP3.Text)].FindControl("chkPreg3")).Checked = false;

            for (int i = 0; i < grdPregunta3.Rows.Count; i++)
            {
                if (((CheckBox)grdPregunta3.Rows[i].FindControl("chkPreg3")).Checked)
                {
                    lblAuxP3.Text = i.ToString();
                    aux++;
                    if (((Label)grdPregunta3.Rows[i].FindControl("lblTieneOBSPG3")).Text == "S")
                        ((TextBox)grdPregunta3.Rows[i].FindControl("txtObservacionesP3")).Visible = true;
                    else
                        ((TextBox)grdPregunta3.Rows[i].FindControl("txtObservacionesP3")).Visible = false;
                }
                else
                {
                    aux1++;
                    ((TextBox)grdPregunta3.Rows[i].FindControl("txtObservacionesP3")).Text = "";
                }
            }

            if (aux == 0)
                ((CheckBox)grdPregunta3.Rows[int.Parse(lblAuxP3.Text)].FindControl("chkPreg3")).Checked = true;

            if (aux1 == grdPregunta3.Rows.Count)
            {
                ((CheckBox)grdPregunta3.Rows[int.Parse(lblAuxP3.Text)].FindControl("chkPreg3")).Checked = false;
                lblAuxP3.Text = "";
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception: Evento OnCheckedChanged Pregunta3");
        }
    }

    protected void chkPreg4_CheckedChanged(object sender, EventArgs e)
    {
        int aux = 0, aux1 = 0;

        try
        {
            if (lblAuxP4.Text.Length != 0)
                ((CheckBox)grdPregunta4.Rows[int.Parse(lblAuxP4.Text)].FindControl("chkPreg4")).Checked = false;

            for (int i = 0; i < grdPregunta4.Rows.Count; i++)
            {
                if (((CheckBox)grdPregunta4.Rows[i].FindControl("chkPreg4")).Checked)
                {
                    lblAuxP4.Text = i.ToString();
                    aux++;
                    if (((Label)grdPregunta4.Rows[i].FindControl("lblTieneOBSPG4")).Text == "S")
                        ((TextBox)grdPregunta4.Rows[i].FindControl("txtObservacionesP4")).Visible = true;
                    else
                        ((TextBox)grdPregunta4.Rows[i].FindControl("txtObservacionesP4")).Visible = false;
                }
                else
                {
                    aux1++;
                    ((TextBox)grdPregunta4.Rows[i].FindControl("txtObservacionesP4")).Text = "";
                }
            }

            if (aux == 0)
                ((CheckBox)grdPregunta4.Rows[int.Parse(lblAuxP4.Text)].FindControl("chkPreg4")).Checked = true;

            if (aux1 == grdPregunta4.Rows.Count)
            {
                ((CheckBox)grdPregunta4.Rows[int.Parse(lblAuxP4.Text)].FindControl("chkPreg4")).Checked = false;
                lblAuxP4.Text = "";
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception: Evento OnCheckedChanged Pregunta4");
        }
    }

    protected void chkPreg5_CheckedChanged(object sender, EventArgs e)
    {
        int aux = 0, aux1 = 0;

        try
        {
            if (lblAuxP5.Text.Length != 0)
                ((CheckBox)grdPregunta5.Rows[int.Parse(lblAuxP5.Text)].FindControl("chkPreg5")).Checked = false;

            for (int i = 0; i < grdPregunta5.Rows.Count; i++)
            {
                if (((CheckBox)grdPregunta5.Rows[i].FindControl("chkPreg5")).Checked)
                {
                    lblAuxP5.Text = i.ToString();
                    aux++;
                    if (((Label)grdPregunta5.Rows[i].FindControl("lblTieneOBSPG5")).Text == "S")
                        ((TextBox)grdPregunta5.Rows[i].FindControl("txtObservacionesP5")).Visible = true;
                    else
                        ((TextBox)grdPregunta5.Rows[i].FindControl("txtObservacionesP5")).Visible = false;
                }
                else
                {
                    aux1++;
                    ((TextBox)grdPregunta5.Rows[i].FindControl("txtObservacionesP5")).Text = "";
                }
            }

            if (aux == 0)
                ((CheckBox)grdPregunta5.Rows[int.Parse(lblAuxP5.Text)].FindControl("chkPreg5")).Checked = true;

            if (aux1 == grdPregunta5.Rows.Count)
            {
                ((CheckBox)grdPregunta5.Rows[int.Parse(lblAuxP5.Text)].FindControl("chkPreg5")).Checked = false;
                lblAuxP5.Text = "";
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception: Evento OnCheckedChanged Pregunta5");
        }
    }

    protected void chkPreg6_CheckedChanged(object sender, EventArgs e)
    {
        int aux = 0, aux1 = 0;

        try
        {
            if (lblAuxP6.Text.Length != 0)
                ((CheckBox)grdPregunta6.Rows[int.Parse(lblAuxP6.Text)].FindControl("chkPreg6")).Checked = false;

      
            for (int i = 0; i < grdPregunta6.Rows.Count; i++)
            {
                if (((CheckBox)grdPregunta6.Rows[i].FindControl("chkPreg6")).Checked)
                {
                    lblAuxP6.Text = i.ToString();
                    aux++;
                    if (((Label)grdPregunta6.Rows[i].FindControl("lblTieneOBSPG6")).Text == "S")
                        ((TextBox)grdPregunta6.Rows[i].FindControl("txtObservacionesP6")).Visible = true;
                    else
                        ((TextBox)grdPregunta6.Rows[i].FindControl("txtObservacionesP6")).Visible = false;
                }
                else
                {
                    aux1++;
                    ((TextBox)grdPregunta6.Rows[i].FindControl("txtObservacionesP6")).Text = "";
                }
            }

            if (aux == 0)
                ((CheckBox)grdPregunta6.Rows[int.Parse(lblAuxP6.Text)].FindControl("chkPreg6")).Checked = true;

            if (aux1 == grdPregunta6.Rows.Count)
            {
                ((CheckBox)grdPregunta6.Rows[int.Parse(lblAuxP6.Text)].FindControl("chkPreg6")).Checked = false;
                lblAuxP6.Text = "";
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception: Evento OnCheckedChanged Pregunta6");
        }
    }

    protected void chkPreg7_CheckedChanged(object sender, EventArgs e)
    {
        int aux = 0, aux1 = 0;

        try
        {
            if (lblAuxP7.Text.Length != 0)
                ((CheckBox)grdPregunta7.Rows[int.Parse(lblAuxP7.Text)].FindControl("chkPreg7")).Checked = false;

            for (int i = 0; i < grdPregunta7.Rows.Count; i++)
            {
                if (((CheckBox)grdPregunta7.Rows[i].FindControl("chkPreg7")).Checked)
                {
                    lblAuxP7.Text = i.ToString();
                    aux++;
                    if (((Label)grdPregunta7.Rows[i].FindControl("lblTieneOBSPG7")).Text == "S")
                        ((TextBox)grdPregunta7.Rows[i].FindControl("txtObservacionesP7")).Visible = true;
                    else
                        ((TextBox)grdPregunta7.Rows[i].FindControl("txtObservacionesP7")).Visible = false;
                }
                else
                {
                    aux1++;
                    ((TextBox)grdPregunta7.Rows[i].FindControl("txtObservacionesP7")).Text = "";
                }
            }

            if (aux == 0)
                ((CheckBox)grdPregunta7.Rows[int.Parse(lblAuxP7.Text)].FindControl("chkPreg7")).Checked = true;

            if (aux1 == grdPregunta6.Rows.Count)
            {
                ((CheckBox)grdPregunta7.Rows[int.Parse(lblAuxP7.Text)].FindControl("chkPreg7")).Checked = false;
                lblAuxP7.Text = "";
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception: Evento OnCheckedChanged Pregunta7");
        }
    }

    protected void chkPreg8_CheckedChanged(object sender, EventArgs e)
    {
        int aux = 0, aux1 = 0;

        try
        {
            if (lblAuxP8.Text.Length != 0)
                ((CheckBox)grdPregunta8.Rows[int.Parse(lblAuxP8.Text)].FindControl("chkPreg8")).Checked = false;

            for (int i = 0; i < grdPregunta8.Rows.Count; i++)
            {
                if (((CheckBox)grdPregunta8.Rows[i].FindControl("chkPreg8")).Checked)
                {
                    lblAuxP8.Text = i.ToString();
                    aux++;
                    if (((Label)grdPregunta8.Rows[i].FindControl("lblTieneOBSPG8")).Text == "S")
                        ((TextBox)grdPregunta8.Rows[i].FindControl("txtObservacionesP8")).Visible = true;
                    else
                        ((TextBox)grdPregunta8.Rows[i].FindControl("txtObservacionesP8")).Visible = false;
                }
                else
                {
                    aux1++;
                    ((TextBox)grdPregunta8.Rows[i].FindControl("txtObservacionesP8")).Text = "";
                }
            }

            if (aux == 0)
                ((CheckBox)grdPregunta8.Rows[int.Parse(lblAuxP8.Text)].FindControl("chkPreg8")).Checked = true;

            if (aux1 == grdPregunta8.Rows.Count)
            {
                ((CheckBox)grdPregunta8.Rows[int.Parse(lblAuxP8.Text)].FindControl("chkPreg8")).Checked = false;
                lblAuxP8.Text = "";
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception: Evento OnCheckedChanged Pregunta8");
        }
    }

    protected void chkPreg9_CheckedChanged(object sender, EventArgs e)
    {
        int aux = 0, aux1 = 0;

        try
        {
            if (lblAuxP9.Text.Length != 0)
                ((CheckBox)grdPregunta9.Rows[int.Parse(lblAuxP9.Text)].FindControl("chkPreg9")).Checked = false;

            for (int i = 0; i < grdPregunta9.Rows.Count; i++)
            {
                if (((CheckBox)grdPregunta9.Rows[i].FindControl("chkPreg9")).Checked)
                {
                    lblAuxP9.Text = i.ToString();
                    aux++;
                    if (((Label)grdPregunta9.Rows[i].FindControl("lblTieneOBSPG9")).Text == "S")
                        ((TextBox)grdPregunta9.Rows[i].FindControl("txtObservacionesP9")).Visible = true;
                    else
                        ((TextBox)grdPregunta9.Rows[i].FindControl("txtObservacionesP9")).Visible = false;
                }
                else
                {
                    aux1++;
                    ((TextBox)grdPregunta9.Rows[i].FindControl("txtObservacionesP9")).Text = "";
                }
            }

            if (aux == 0)
                ((CheckBox)grdPregunta9.Rows[int.Parse(lblAuxP9.Text)].FindControl("chkPreg9")).Checked = true;

            if (aux1 == grdPregunta9.Rows.Count)
            {
                ((CheckBox)grdPregunta9.Rows[int.Parse(lblAuxP9.Text)].FindControl("chkPreg9")).Checked = false;
                lblAuxP9.Text = "";
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception: Evento OnCheckedChanged Pregunta9");
        }
    }

    protected void chkPreg10_CheckedChanged(object sender, EventArgs e)
    {
        int aux = 0, aux1 = 0;

        try
        {
            if (lblAuxP10.Text.Length != 0)
                ((CheckBox)grdPregunta10.Rows[int.Parse(lblAuxP10.Text)].FindControl("chkPreg10")).Checked = false;

            for (int i = 0; i < grdPregunta10.Rows.Count; i++)
            {
                if (((CheckBox)grdPregunta10.Rows[i].FindControl("chkPreg10")).Checked)
                {
                    lblAuxP10.Text = i.ToString();
                    aux++;
                    if (((Label)grdPregunta10.Rows[i].FindControl("lblTieneOBSPG10")).Text == "S")
                        ((TextBox)grdPregunta10.Rows[i].FindControl("txtObservacionesP10")).Visible = true;
                    else
                        ((TextBox)grdPregunta10.Rows[i].FindControl("txtObservacionesP10")).Visible = false;
                }
                else
                {
                    aux1++;
                    ((TextBox)grdPregunta10.Rows[i].FindControl("txtObservacionesP10")).Text = "";
                }
            }

            if (aux == 0)
                ((CheckBox)grdPregunta10.Rows[int.Parse(lblAuxP10.Text)].FindControl("chkPreg10")).Checked = true;

            if (aux1 == grdPregunta10.Rows.Count)
            {
                ((CheckBox)grdPregunta10.Rows[int.Parse(lblAuxP10.Text)].FindControl("chkPreg10")).Checked = false;
                lblAuxP10.Text = "";
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception: Evento OnCheckedChanged Pregunta10");
        }
    }
    #endregion

    protected void chkCierraEncuesta_CheckedChanged(object sender, EventArgs e)
    {

    }

    public void GrabarEncuesta(string sPrimeraVez, string sInNumEncuesta, out string sNumEncuesta, string sNumCred, string sParam, string sCodPregunta,
                                string sCodElemento, string sObservaciones, string sCodSocio, string sInfoAdicional, string sEstado,
                                out string sPVError, out string sError)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];
        sPVError = "";
        sError = "";
        sNumEncuesta = "0";

        try
        {
            bool r = (new clsEncuestaCredito(objGen)).GrabarEncuesta("GRABAR", sPrimeraVez, sInNumEncuesta, out sNumEncuesta, sNumCred,
                                                        sParam, sCodPregunta, sCodElemento, objUse.SCodigoUser, "1", objUse.SCodSuc, objUse.SCodAge,
                                                        objUse.SNombreMaquina, sObservaciones, sCodSocio, sInfoAdicional, sEstado, out sPVError, out sError);
        }
        catch (Exception ex)
        {
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GRABAR ENCUESTA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GRABAR ENCUESTA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdEncuestas_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            int index = int.Parse(e.CommandArgument.ToString());
            GridViewRow row = grdEncuestas.Rows[index];

            for (int i = 0; i < grdEncuestas.Rows.Count; i++)
            {
                grdEncuestas.Rows[i].BackColor = System.Drawing.Color.White;
            }

            row.BackColor = System.Drawing.Color.Yellow;

            string sParam = ((Label)row.FindControl("lblGRDBusParamEncuesta")).Text;
            string sNumEncuesta = ((Label)row.FindControl("lblGRDBusNumEncuesta")).Text;

            ListarDetEncuestas(sParam, sNumEncuesta);
        }
    }

    protected void ddTipoEncuenta_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoTipoEncuenta.Text = ddTipoEncuenta.SelectedValue;
        cargarDatosEncuesta();
    }
}