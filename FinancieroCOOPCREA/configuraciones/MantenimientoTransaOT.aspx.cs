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

public partial class configuraciones_MantenimientoTransaOT : System.Web.UI.Page
{
    string sError, sPVError;
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBoxPopup1.SIButtonPressed += new UserControls_SINOMessageBoxPopup.SIButtonPressedHandler(omb_SI1ButtonPressed);

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            CargarMoneda();
            ListaOTTransa();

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
                grdOTTransacciones.DataSource = dt.Tables[0];
                grdOTTransacciones.DataBind();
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

    void GuardarOTRansa()
    {
        try
        {
            if (ddlMoneda.SelectedValue.Length != 0)
            {
                if (txtCodOtTransa.Text.Length != 0)
                {
                    if (txtDesOtTransa.Text.Length != 0)
                    {
                        if (ddlDebCred.SelectedValue.Length != 0)
                        {
                            objGeneral objGen = (objGeneral)Session["servidor"];
                            if ((new clsConfTransacciones(objGen)).GrabarDatosP_INSERT_TRANSACCIONES_OT(lblAccion.Text, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue,
                                                                                                          txtCodOtTransa.Text, txtDesOtTransa.Text, ddlDebCred.SelectedValue,
                                                                                                          out sPVError, out sError))
                            {
                                if (sPVError.Length == 0)
                                {
                                    if (lblAccion.Text == "GRABAR")
                                    {
                                        Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "GRABAR_MANT_OTRAS_TRANSA");
                                        OKMessageBoxPopup1.ShowMessage("Los Datos se Guardaron Exitosamente...");
                                        ListaOTTransa();
                                    }
                                    else
                                    {
                                        Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "ELIMINAR_MANT_OTRAS_TRANSA");
                                        OKMessageBoxPopup1.ShowMessage("Los Datos se Eliminaron Exitosamente...");
                                        ListaOTTransa();
                                        lblElimina.Text = "0";
                                        btnNuevo_Click(null, null);
                                    }
                                }
                                else
                                {
                                    OKMessageBoxPopup1.ShowMessage(sPVError, "MENSAJE BD : GUARDAR OTRAS TRANSACCIONES");
                                }
                            }
                            else
                            {
                                OKMessageBoxPopup1.ShowMessage(sError, "ERROR : GUARDAR OTRAS TRANSACCIONES");
                            }
                        }
                        else
                        {
                            OKMessageBoxPopup1.ShowMessage("Verficar el Código del Débito y Crédito...");
                        }
                    }
                    else
                    {
                        OKMessageBoxPopup1.ShowMessage("Tiene que Ingresar la Descripción...");
                    }
                }
                else
                {
                    OKMessageBoxPopup1.ShowMessage("Tiene que Ingresar el Código de la Trasancción...");
                }
            }
            else
            {
                OKMessageBoxPopup1.ShowMessage("Verificar el Código de la Moneda...");
            }
        }
        catch (Exception ex)
        {
            OKMessageBoxPopup1.ShowMessage("" + ex, "Exception : GUARDAR OTRAS TRANSACCIONES");
        }
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        if (lblElimina.Text == "1")
        {
            lblAccion.Text = null;
            lblAccion.Text = "ELIMINAR";
            GuardarOTRansa();
        }
        else
        {
            OKMessageBoxPopup1.ShowMessage("Tiene que Seleccionar una Trasancción para la Eliminación...");
        }
    }
    protected void grdOTTransacciones_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            txtCodOtTransa.Text = ((Label)grdOTTransacciones.SelectedRow.FindControl("lblCodOTTransaGRDOTTRANSA")).Text;
            txtDesOtTransa.Text = ((Label)grdOTTransacciones.SelectedRow.FindControl("lblDesOTTransaGRDOTTRANSA")).Text;
            ddlDebCred.SelectedValue = ((Label)grdOTTransacciones.SelectedRow.FindControl("lblDebCredOTTransaGRDOTTRANSA")).Text;

            lblElimina.Text = "1";
        }
        catch (Exception ex)
        {
            OKMessageBoxPopup1.ShowMessage("" + ex, "Exception : SELECCIONAR OT TRANSACCIÓN");
        }
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        txtCodOtTransa.Text = null;
        txtDesOtTransa.Text = null;
        ddlDebCred.SelectedIndex = 0;
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        lblAccion.Text = null;
        lblAccion.Text = "GRABAR";
        GuardarOTRansa();
    }

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        SINOMessageBoxPopup1.ShowMessage("¿Esta Seguro de ***ELIMINAR*** la Trasacción?" +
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
                             txtCodOtTransa.Text +
                         "</td>" +
                         "<td>" +
                             txtDesOtTransa.Text +
                         "</td>" +
                     "</tr>" +
                     "</table>");
    }
}