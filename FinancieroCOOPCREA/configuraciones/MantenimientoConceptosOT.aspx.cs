using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatos;
using CapaDatosObjetos;
using CapaDatosDAL;
using CapaDeDatosSeguridades;


public partial class configuraciones_MantenimientoOTConceptos : System.Web.UI.Page
{
    string sError, sPVError;
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBoxPopup1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        if (!IsPostBack)
        {
            CargarMoneda();
            ListaOTTransa();
            ListaTransaDatos();
            ListaConceptos();

            lblCodigoOpcion.Text = "G10_B27";
            lblDescripcionOpcion.Text = "Definición de Contabilizacion de Otras Transac.";
        }
    }

    public void Auditoria(string sCodOpcion, string sDescripOpcioc, string sAccion)
    {
        try
        {
            if ((new clsAuditoria((objGeneral)Session["servidor"])).GuardarAuditoria(((objUsario)Session["usuarios"]).SCodigoUser, sCodOpcion, sDescripOpcioc,
                                                                                                        sAccion, ((objUsario)Session["usuarios"]).SNombreMaquina, out sPVError, out sError))
            {
                if (sPVError.Length != 0)
                {
                    OKMessageBoxPopup1.ShowMessage(sPVError, "MENSAJE BD : AUDITORIA");
                }
            }
            else
            {
                OKMessageBoxPopup1.ShowMessage(sError, "ERROR : AUDITORIA");
            }
        }
        catch (Exception ex)
        {
            OKMessageBoxPopup1.ShowMessage("" + ex, "Exception : AUDITORIA");
        }
    }

    void CargarMoneda()
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt = (new clsConfTransacciones(objGen)).CargarDatosMoneda(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                ddlMoneda.DataValueField = "codigo_moneda";
                ddlMoneda.DataTextField = "descripcion_moneda";
                ddlMoneda.DataSource = dt.Tables[0];
                ddlMoneda.DataBind();
            }
            else
            {
                OKMessageBoxPopup1.ShowMessage(sError, "ERROR : CARGAR MONEDA");
            }
        }
        catch (Exception ex)
        {
            OKMessageBoxPopup1.ShowMessage("" + ex, "Exception : CARGAR MONEDA");
        }
    }

    void ListaOTTransa()
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt = (new clsConfTransacciones(objGen)).CargarDatosP_SELECCIONA_OTRAS_TRANSAC(((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue, "", out sError);
            if (sError.Length == 0)
            {
                ddlTransaOT.DataValueField = "CODIGO_OT_TRANSACCION";
                ddlTransaOT.DataTextField = "DESCRIPCION";
                ddlTransaOT.DataSource = dt.Tables[0];
                ddlTransaOT.DataBind();

                ddlTransaOT_SelectedIndexChanged(null, null);
            }
            else
            {
                OKMessageBoxPopup1.ShowMessage(sError, "ERROR : OT. TRANSACCIONES");
            }
        }
        catch (Exception ex)
        {
            OKMessageBoxPopup1.ShowMessage("" + ex, "Exception : OT. TRANSACCIONES");
        }
    }

    void ListaTransaDatos()
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt = (new clsConfTransacciones(objGen)).CargarDatosTransa(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                ddlIdTransa.DataValueField = "ID_TRANSA";
                ddlIdTransa.DataTextField = "DESCRIPCION";
                ddlIdTransa.DataSource = dt.Tables[0];
                ddlIdTransa.DataBind();

                ddlIdTransa_SelectedIndexChanged(null, null);
            }
            else
            {
                OKMessageBoxPopup1.ShowMessage(sError, "ERROR : OT. TRANSACCIONES");
            }
        }
        catch (Exception ex)
        {
            OKMessageBoxPopup1.ShowMessage("" + ex, "Exception : OT. TRANSACCIONES");
        }
    }

    void ListaConceptos()
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt = (new clsConfTransacciones(objGen)).CargarDatosP_SELECCIONA_CONCEPTRANSA_OT(((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue, txtCodTransaOT.Text, "", out sError);
            if (sError.Length == 0)
            {
                grdListaConceptos.DataSource = dt.Tables[0];
                grdListaConceptos.DataBind();
            }
            else
            {
                OKMessageBoxPopup1.ShowMessage(sError, "ERROR : OT. CONCEPTOS");
            }
        }
        catch (Exception ex)
        {
            OKMessageBoxPopup1.ShowMessage("" + ex, "Exception : OT. CONCEPTOS");
        }
    }

    void GuardarOTConcepto()
    {
        try
        {
            if (ddlMoneda.SelectedValue.Length != 0 && txtCodTransaOT.Text.Length != 0 && txtCodConceptoOT.Text.Length != 0 && txtDescrip.Text.Length != 0 &&
                txtAbreviado.Text.Length != 0 && ddlVisualiza.SelectedValue.Length != 0 && ddlAfectaCaja.SelectedValue.Length != 0 &&
                ddlContabiliza.SelectedValue.Length != 0 && txtIdTransa.Text.Length != 0)
            {

                objGeneral objGen = (objGeneral)Session["servidor"];
                if ((new clsConfTransacciones(objGen)).GrabarDatosP_INSERT_CONCEPTOSTRANSAC_OT(lblAccion.Text, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue,
                                                                                              txtCodTransaOT.Text, txtCodConceptoOT.Text, txtDescrip.Text,
                                                                                              txtAbreviado.Text, ddlVisualiza.SelectedValue, ddlAfectaCaja.SelectedValue,
                                                                                              ddlContabiliza.SelectedValue, txtIdTransa.Text, out sPVError, out sError))
                {
                    if (sPVError.Length == 0)
                    {
                        if (lblAccion.Text == "GRABAR")
                        {
                            Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "GRABAR_MANT_CONCEPTOS_OT");
                            OKMessageBoxPopup1.ShowMessage("Los Datos se Guardaron Exitosamente...");
                            ListaConceptos();
                        }
                        else
                        {
                            Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "ELIMINAR_MANT_CONCEPTOS_OT");
                            OKMessageBoxPopup1.ShowMessage("Los Datos se Eliminaron Exitosamente...");
                            ListaConceptos();
                            btnNuevoOtConcep_Click(null, null);

                        }
                    }
                    else
                    {
                        OKMessageBoxPopup1.ShowMessage(sPVError, "MENSAJE BD : GUARDAR OT. CONCEPTOS");
                    }
                }
                else
                {
                    OKMessageBoxPopup1.ShowMessage(sError, "ERROR : GUARDAR OT. CONCEPTOS");
                }
            }
            else
            {
                OKMessageBoxPopup1.ShowMessage("Tiene que Ingresar todos los Datos...");
            }
        }
        catch (Exception ex)
        {
            OKMessageBoxPopup1.ShowMessage("" + ex, "Exception : GUARDAR OT. CONCEPTOS");
        }
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        if (lblElimina.Text == "1")
        {
            lblAccion.Text = null;
            lblAccion.Text = "ELIMINAR";
            GuardarOTConcepto();
        }
        else
        {
            OKMessageBoxPopup1.ShowMessage("Tiene que Seleccionar un Concepto para la Eliminación...");
        }
    }

    protected void grdListaConceptos_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            ddlTransaOT.SelectedValue = ((Label)grdListaConceptos.SelectedRow.FindControl("lblCodTransaOTGRDOTCONCEP")).Text;
            ddlTransaOT_SelectedIndexChanged(null, null);
            txtCodConceptoOT.Text = ((Label)grdListaConceptos.SelectedRow.FindControl("lblCodConOTGRDOTCONCEP")).Text;
            txtDescrip.Text = ((Label)grdListaConceptos.SelectedRow.FindControl("lblDescripOTGRDOTCONCEP")).Text;
            txtAbreviado.Text = ((Label)grdListaConceptos.SelectedRow.FindControl("lblAbreviadoOTGRDOTCONCEP")).Text;
            ddlVisualiza.SelectedValue = ((Label)grdListaConceptos.SelectedRow.FindControl("lblVisualizaOTGRDOTCONCEP")).Text;
            ddlAfectaCaja.SelectedValue = ((Label)grdListaConceptos.SelectedRow.FindControl("lblAfecCajaOTGRDOTCONCEP")).Text;
            ddlContabiliza.SelectedValue = ((Label)grdListaConceptos.SelectedRow.FindControl("lblContaOTGRDOTCONCEP")).Text;
            ddlIdTransa.SelectedValue = ((Label)grdListaConceptos.SelectedRow.FindControl("lblIdTransaOTGRDOTCONCEP")).Text;
            ddlIdTransa_SelectedIndexChanged(null, null);

            lblElimina.Text = "1";
        }
        catch (Exception ex)
        {
            OKMessageBoxPopup1.ShowMessage("" + ex, "Exception : SELECCIONAR OT. CONCEPTOS");
        }
    }
    protected void ddlTransaOT_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodTransaOT.Text = ddlTransaOT.SelectedValue;
        ListaConceptos();
    }
    protected void ddlIdTransa_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtIdTransa.Text = ddlIdTransa.SelectedValue;
    }

    protected void btnNuevoOtConcep_Click(object sender, EventArgs e)
    {
        if (lblElimina.Text != "1")
        {
            ddlTransaOT.SelectedIndex = 0;
            ddlTransaOT_SelectedIndexChanged(null, null);
        }
        txtCodConceptoOT.Text = null;
        txtDescrip.Text = null;
        txtAbreviado.Text = null;

        ddlVisualiza.SelectedIndex = 0;
        ddlAfectaCaja.SelectedIndex = 0;
        ddlContabiliza.SelectedIndex = 0;

        ddlIdTransa.SelectedIndex = 0;
        ddlIdTransa_SelectedIndexChanged(null, null);

    }



    protected void btnSaveOTConcep_Click(object sender, EventArgs e)
    {
        lblAccion.Text = null;
        lblAccion.Text = "GRABAR";
        GuardarOTConcepto();
    }


    protected void btnEliOTConce_Click(object sender, EventArgs e)
    {
        SINOMessageBoxPopup1.ShowMessage("¿Esta Seguro de ***ELIMINAR*** la Concepto?" +
                                             "<table border=" + "1px" + ">" +
                                                     "<tr>" +
                                                         "<td>" +
                                                             "Código" +
                                                         "</td>" +
                                                         "<td>" +
                                                             "Descripción" +
                                                         "</td>" +
                                                     "</tr>" +

                                                     "<tr>" +
                                                         "<td>" +
                                                             txtCodConceptoOT.Text +
                                                         "</td>" +
                                                         "<td>" +
                                                             txtDescrip.Text +
                                                         "</td>" +
                                                     "</tr>" +
                                                     "</table>");
    }
}
