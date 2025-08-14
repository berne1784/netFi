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

public partial class configuraciones_ConfigPantallasTransaOT : System.Web.UI.Page
{
    string sError, sPVError;
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);
        if (!IsPostBack)
        {
            CargarMoneda();
            ListProductos();
            ListOtrasTransacc();

            chkSelecTodoCamDis.Visible = false;
            chkSelecTodoCampELe.Visible = false;
            chkSelectTodoCamDisOT.Visible = false;
            chkSelecTodoCamELeOT.Visible = false;

            lblCodigoOpcion.Text = "G11_B14";
            lblDescripcionOpcion.Text = "Definición de Pantallas para Transac y Otras Transacc.";

            TabContainer1.ActiveTabIndex = 0;
        }
    }

    //*****************************TRANSACCIONES**********************************************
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
                OKMessageBox1.ShowMessage(sError, "ERROR : CARGAR MONEDA");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : CARGAR MONEDA");
        }
    }

    void ListProductos()
    {
        string sPv_Error;
        try
        {
            if (ddlMoneda.SelectedValue.Length != 0)
            {
                DataSet dt = (new clsSeguridad((objGeneral)Session["servidor"])).ListarProductos(ddlMoneda.SelectedValue, out sPv_Error, out sError);
                if (sPv_Error.Length == 0)
                {
                    if (sError.Length == 0)
                    {
                        grdProductos.DataSource = dt.Tables[0];
                        grdProductos.DataBind();
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sError, "ERROR : CARGAR PRODUCTOS");
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPv_Error, "MENSAJE BD : CARGAR PRODUCTOS");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Verificar el Código de la Moneda...");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : CARGAR PRODUCTOS");
        }
    }

    void ListTransa()
    {
        try
        {
            if (ddlMoneda.SelectedValue.Length != 0 && lblCodProducto.Text.Length != 0)
            {
                DataSet dt = (new clsSeguridad((objGeneral)Session["servidor"])).ListarTrancciones(ddlMoneda.SelectedValue, "1", lblCodProducto.Text, out sPVError, out sError);
                if (sPVError.Length == 0)
                {
                    if (sError.Length == 0)
                    {
                        grdTransacciones.DataSource = dt.Tables[0];
                        grdTransacciones.DataBind();
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sError, "ERROR : CARGAR TRANSACCIONES");
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPVError, "MENSAJE BD : CARGAR TRANSACCIONES");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Verificar el Código de la Moneda y el Producto...");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : LISTAR TRANSACCIONES");
        }
    }

    void ListConceptos()
    {
        try
        {
            if (ddlMoneda.SelectedValue.Length != 0)
            {
                if (lblCodProducto.Text.Length != 0)
                {
                    if (lblCodTransa.Text.Length != 0)
                    {
                        objGeneral objGen = (objGeneral)Session["servidor"];
                        DataSet dt = (new clsConfTransacciones(objGen)).CargarDatosP_SELECCIONA_CONCEPTOSTRANSAC(((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue.ToString(),
                                                                                                                 lblCodProducto.Text, lblCodTransa.Text, "", "0", out sError);
                        if (sError.Length == 0)
                        {
                            grdConcepto.DataSource = dt.Tables[0];
                            grdConcepto.DataBind();
                            grdConcepto.Visible = true;
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sError, "ERROR : LISTAR CONCEPTOS");
                            grdConcepto.Visible = false;
                        }
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage("Verficar el Código de la Transacción...");
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage("Vaerifivar el Código del Producto...");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Verificar el Código de la Moneda...");
            }

        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : LISTAR CONCEPTOS");
        }
    }

    void ListCamposDis()
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt = (new clsConfTransacciones(objGen)).ListaCampoTransa(lblCodTransa.Text, lblCodProducto.Text, lblCodConcepto.Text, out sError, out sPVError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdCamposDisponibles.DataSource = dt.Tables[0];
                    grdCamposDisponibles.DataBind();
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPVError, "MENSAJE BD : CARGAR CAMPOS DISPONIBLES");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : CARGAR CAMPOS DISPONIBLES");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : CARGAR CAMPOS DISPONIBLES");
        }
    }

    void ListCamposElegidos()
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt = (new clsConfTransacciones(objGen)).ListPantallaTransa(((objUsario)Session["usuarios"]).SCodigoEmp, lblCodTransa.Text, lblCodProducto.Text, lblCodConcepto.Text, out sError, out sPVError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdCamposElegidos.DataSource = dt.Tables[0];
                    grdCamposElegidos.DataBind();

                    for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
                    {
                        ((DropDownList)grdCamposElegidos.Rows[i].FindControl("ddlCodDesgloseGRDCAMPELE")).SelectedValue = dt.Tables[0].Rows[i]["DESGLOCE"].ToString();
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPVError, "MENSAJE BD : CARGAR CAMPOS ELEGIDOS");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : CARGAR CAMPOS ELEGIDOS");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : CARGAR CAMPOS ELEGIDOS");
        }
    }

    public void GuardarConfigPantallaTransa(out string sMensaje, out string MensajeError)
    {
        MensajeError = "";
        try
        {
            string Mensaje = "";
            sMensaje = "";
            objGeneral objGen = (objGeneral)Session["servidor"];
            for (int i = 0; i < grdCamposDisponibles.Rows.Count; i++)
            {
                if (((CheckBox)grdCamposDisponibles.Rows[i].FindControl("chkSelecciona")).Checked)
                {
                    if ((new clsConfTransacciones(objGen)).GrabarConfigPantTransa(lblAccion.Text, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, lblCodTransa.Text, lblCodProducto.Text,
                                                                                 ((Label)grdCamposDisponibles.Rows[i].FindControl("lblCodCampoGRDCAMPDIS")).Text,
                                                                                 ((Label)grdCamposDisponibles.Rows[i].FindControl("lblNomCampoGRDCAMPDIS")).Text,
                                                                                 ((DropDownList)grdCamposDisponibles.Rows[i].FindControl("ddlCodDesgloseGRDCAMPDIS")).Text,
                                                                                 ddlMoneda.SelectedValue, "1", lblCodConcepto.Text, out Mensaje, out sPVError, out sError))
                    {
                        if (sPVError.Length != 0)
                        {
                            MensajeError = "MENSAJE BD : GUARDAR CONFIG. PANTALLA <br>" + sPVError + "<br>" +
                                                  "Código Campo: " + ((Label)grdCamposDisponibles.Rows[i].FindControl("lblCodCampoGRDCAMPDIS")).Text + "<br>" +
                                                  "Desc. Campo: " + ((Label)grdCamposDisponibles.Rows[i].FindControl("lblNomCampoGRDCAMPDIS")).Text;
                            return;
                        }
                    }
                    else
                    {
                        MensajeError = "ERROR : GUARDAR CONFIG. PANTALLA <br>" + sError + "<br>" +
                                                 "Código Campo: " + ((Label)grdCamposDisponibles.Rows[i].FindControl("lblCodCampoGRDCAMPDIS")).Text + "<br>" +
                                                  "Desc. Campo: " + ((Label)grdCamposDisponibles.Rows[i].FindControl("lblNomCampoGRDCAMPDIS")).Text;
                        return;
                    }
                }
            }
            sMensaje = Mensaje;
            return;
        }
        catch (Exception ex)
        {
            sMensaje = "";
            MensajeError = "Exception : GUARDAR CONFIG. PANTALLA" + ex;
            return;
        }
    }

    public void EliminaConfigPantallaTransa(out string sMensaje, out string MensajeError)
    {
        MensajeError = "";
        try
        {
            string Mensaje = "";
            sMensaje = "";
            objGeneral objGen = (objGeneral)Session["servidor"];
            if (lblAccion.Text == "ELIMINAR")
            {
                for (int i = 0; i < grdCamposElegidos.Rows.Count; i++)
                {
                    if (((CheckBox)grdCamposElegidos.Rows[i].FindControl("chkSeleccionaCampEle")).Checked)
                    {
                        if ((new clsConfTransacciones(objGen)).GrabarConfigPantTransa(lblAccion.Text, ((objUsario)Session["usuarios"]).SCodigoUser, ((Label)grdCamposElegidos.Rows[i].FindControl("lblCodEmpresaGRDCAMPELE")).Text,
                                                                                     ((Label)grdCamposElegidos.Rows[i].FindControl("lblCodTransaGRDCAMPELE")).Text,
                                                                                     ((Label)grdCamposElegidos.Rows[i].FindControl("lblCodProdGRDCAMPELE")).Text,
                                                                                     ((Label)grdCamposElegidos.Rows[i].FindControl("lblCodCampoGRDCAMPELE")).Text,
                                                                                     ((Label)grdCamposElegidos.Rows[i].FindControl("lblNomCampoGRDCAMPELE")).Text,
                                                                                     ((DropDownList)grdCamposElegidos.Rows[i].FindControl("ddlCodDesgloseGRDCAMPELE")).Text,
                                                                                     ((Label)grdCamposElegidos.Rows[i].FindControl("lblCodMonedaGRDCAMPELE")).Text, "1",
                                                                                     ((Label)grdCamposElegidos.Rows[i].FindControl("lblCodConceptoGRDCAMPELE")).Text, out Mensaje, out sPVError, out sError))
                        {
                            if (sPVError.Length != 0)
                            {
                                MensajeError = "MENSAJE BD : ELIMINAR CONFIG. PANTALLA <br>" + sPVError + "<br>" +
                                                      "Código Campo: " + ((Label)grdCamposElegidos.Rows[i].FindControl("lblCodCampoGRDCAMPELE")).Text + "<br>" +
                                                      "Desc. Campo: " + ((Label)grdCamposElegidos.Rows[i].FindControl("lblNomCampoGRDCAMPELE")).Text;
                                return;
                            }
                        }
                        else
                        {
                            MensajeError = "ERROR : ELIMINAR CONFIG. PANTALLA <br>" + sError + "<br>" +
                                                     "Código Campo: " + ((Label)grdCamposElegidos.Rows[i].FindControl("lblCodCampoGRDCAMPELE")).Text + "<br>" +
                                                      "Desc. Campo: " + ((Label)grdCamposElegidos.Rows[i].FindControl("lblNomCampoGRDCAMPELE")).Text;
                            return;
                        }
                    }
                }
                sMensaje = Mensaje;
                return;
            }
            else
            {
                for (int i = 0; i < grdCamposElegidos.Rows.Count; i++)
                {
                    if ((new clsConfTransacciones(objGen)).GrabarConfigPantTransa(lblAccion.Text, ((objUsario)Session["usuarios"]).SCodigoUser, ((Label)grdCamposElegidos.Rows[i].FindControl("lblCodEmpresaGRDCAMPELE")).Text,
                                                                                 ((Label)grdCamposElegidos.Rows[i].FindControl("lblCodTransaGRDCAMPELE")).Text,
                                                                                 ((Label)grdCamposElegidos.Rows[i].FindControl("lblCodProdGRDCAMPELE")).Text,
                                                                                 ((Label)grdCamposElegidos.Rows[i].FindControl("lblCodCampoGRDCAMPELE")).Text,
                                                                                 ((Label)grdCamposElegidos.Rows[i].FindControl("lblNomCampoGRDCAMPELE")).Text,
                                                                                 ((DropDownList)grdCamposElegidos.Rows[i].FindControl("ddlCodDesgloseGRDCAMPELE")).Text,
                                                                                 ((Label)grdCamposElegidos.Rows[i].FindControl("lblCodMonedaGRDCAMPELE")).Text, "1",
                                                                                 ((Label)grdCamposElegidos.Rows[i].FindControl("lblCodConceptoGRDCAMPELE")).Text, out Mensaje, out sPVError, out sError))
                    {
                        if (sPVError.Length != 0)
                        {
                            MensajeError = "MENSAJE BD : ACTUALIZAR CONFIG. PANTALLA <br>" + sPVError + "<br>" +
                                                  "Código Campo: " + ((Label)grdCamposElegidos.Rows[i].FindControl("lblCodCampoGRDCAMPELE")).Text + "<br>" +
                                                  "Desc. Campo: " + ((Label)grdCamposElegidos.Rows[i].FindControl("lblNomCampoGRDCAMPELE")).Text;
                            return;
                        }
                    }
                    else
                    {
                        MensajeError = "ERROR : ACTUALIZAR CONFIG. PANTALLA <br>" + sError + "<br>" +
                                                 "Código Campo: " + ((Label)grdCamposElegidos.Rows[i].FindControl("lblCodCampoGRDCAMPELE")).Text + "<br>" +
                                                  "Desc. Campo: " + ((Label)grdCamposElegidos.Rows[i].FindControl("lblNomCampoGRDCAMPELE")).Text;
                        return;
                    }

                }
                sMensaje = Mensaje;
                return;
            }

        }
        catch (Exception ex)
        {
            sMensaje = "";
            MensajeError = "Exception : ELIMINAR , ACTUALIZAR CONFIG. PANTALLA" + ex;
            return;
        }
    }


    //*****************************OTRAS TRANSACCIONES**********************************************
    void ListOtrasTransacc()
    {
        try
        {
            if (ddlMoneda.SelectedValue.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que Selccionar la **Moneda**...");
                return;
            }
            DataSet dt = (new clsSeguridad((objGeneral)Session["servidor"])).ListarOtrasTranacc(ddlMoneda.SelectedValue, out sPVError, out sError);
            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    grdOtrasTransacciones.DataSource = dt.Tables[0];
                    grdOtrasTransacciones.DataBind();
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : CARGAR OTRAS TRANSACCIONES");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sPVError, "MENSAJE BD : CARGAR OTRAS TRANSACCIONES");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : LISTAR OTRAS TRANSACCIONES");
        }
    }

    void ListConceptosOTRTransa()
    {
        try
        {
            if (ddlMoneda.SelectedValue.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que Selccionar la **Moneda**...");
                return;
            }

            if (lblCodOtrTransa.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que Selccionar una **Transacción**...");
                return;
            }
            DataSet dt = (new clsProductosColocaciones((objGeneral)Session["servidor"])).ListaConceptosOT(((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue, lblCodOtrTransa.Text, out sPVError, out sError);
            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    grdOtrasTransaConceptos.DataSource = dt.Tables[0];
                    grdOtrasTransaConceptos.DataBind();
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : CARGAR CONCEPTOS OTR. TRANSACCIONES");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sPVError, "MENSAJE BD : CARGAR CONCEPTOS OTR. TRANSACCIONES");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : LISTAR CONCEPTOS OTR. TRANSACCIONES");
        }
    }

    void ListCamposDisOT()
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt = (new clsConfTransacciones(objGen)).ListaCampoTransa_OT(lblCodOtrTransa.Text, lblConceptoOT.Text, out sError, out sPVError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdCamposDisOTR.DataSource = dt.Tables[0];
                    grdCamposDisOTR.DataBind();
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPVError, "MENSAJE BD : CARGAR CAMPOS DISPONIBLES OT");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : CARGAR CAMPOS DISPONIBLES OT");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : CARGAR CAMPOS DISPONIBLES OT");
        }
    }

    void ListCamposElegidosOT()
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt = (new clsConfTransacciones(objGen)).ListPantallaTransa_OT(((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue, lblCodOtrTransa.Text, lblConceptoOT.Text, out sError, out sPVError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdCamposELegOT.DataSource = dt.Tables[0];
                    grdCamposELegOT.DataBind();

                    for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
                    {
                        ((DropDownList)grdCamposELegOT.Rows[i].FindControl("ddlCodDesgloseGRDCAMPELEOT")).SelectedValue = dt.Tables[0].Rows[i]["TIENE_DESGLOSE"].ToString();
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPVError, "MENSAJE BD : CARGAR CAMPOS ELEGIDOS");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : CARGAR CAMPOS ELEGIDOS");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : CARGAR CAMPOS ELEGIDOS");
        }
    }

    public void GuardarConfigPantallaTransaOT(out string sMensaje, out string MensajeError)
    {
        MensajeError = "";
        try
        {
            string Mensaje = "";
            sMensaje = "";
            objGeneral objGen = (objGeneral)Session["servidor"];
            for (int i = 0; i < grdCamposDisOTR.Rows.Count; i++)
            {
                if (((CheckBox)grdCamposDisOTR.Rows[i].FindControl("chkSeleccionaOT")).Checked)
                {
                    if ((new clsConfTransacciones(objGen)).GrabarConfigPantTransa_OT(lblAccionOT.Text, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue, lblCodOtrTransa.Text, lblConceptoOT.Text,
                                                                                 ((Label)grdCamposDisOTR.Rows[i].FindControl("lblCodCampoGRDCAMPDISOT")).Text,
                                                                                 ((Label)grdCamposDisOTR.Rows[i].FindControl("lblNomCampoGRDCAMPDISOT")).Text,
                                                                                 ((DropDownList)grdCamposDisOTR.Rows[i].FindControl("ddlCodDesgloseGRDCAMPDISOT")).Text,
                                                                                  out Mensaje, out sPVError, out sError))
                    {
                        if (sPVError.Length != 0)
                        {
                            MensajeError = "MENSAJE BD : GUARDAR CONFIG. PANTALLA OT <br>" + sPVError + "<br>" +
                                                  "Código Campo: " + ((Label)grdCamposDisOTR.Rows[i].FindControl("lblCodCampoGRDCAMPDISOT")).Text + "<br>" +
                                                  "Desc. Campo: " + ((Label)grdCamposDisOTR.Rows[i].FindControl("lblNomCampoGRDCAMPDISOT")).Text;
                            return;
                        }
                    }
                    else
                    {
                        MensajeError = "ERROR : GUARDAR CONFIG. PANTALLA OT<br>" + sError + "<br>" +
                                                 "Código Campo: " + ((Label)grdCamposDisOTR.Rows[i].FindControl("lblCodCampoGRDCAMPDISOT")).Text + "<br>" +
                                                  "Desc. Campo: " + ((Label)grdCamposDisOTR.Rows[i].FindControl("lblNomCampoGRDCAMPDISOT")).Text;
                        return;
                    }
                }
            }
            sMensaje = Mensaje;
            return;
        }
        catch (Exception ex)
        {
            sMensaje = "";
            MensajeError = "Exception : GUARDAR CONFIG. PANTALLA OT" + ex;
            return;
        }
    }

    public void EliminaConfigPantallaTransaOT(out string sMensaje, out string MensajeError)
    {
        MensajeError = "";
        try
        {
            string Mensaje = "";
            sMensaje = "";
            objGeneral objGen = (objGeneral)Session["servidor"];
            if (lblAccionOT.Text == "ELIMINAR")
            {
                for (int i = 0; i < grdCamposELegOT.Rows.Count; i++)
                {
                    if (((CheckBox)grdCamposELegOT.Rows[i].FindControl("chkSeleccionaCampEleOT")).Checked)
                    {
                        if ((new clsConfTransacciones(objGen)).GrabarConfigPantTransa_OT(lblAccionOT.Text, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                        ((Label)grdCamposELegOT.Rows[i].FindControl("lblCodEmpresaGRDCAMPELEOT")).Text,
                                                                                        ((Label)grdCamposELegOT.Rows[i].FindControl("lblCodMonedaGRDCAMPELEOT")).Text,
                                                                                        ((Label)grdCamposELegOT.Rows[i].FindControl("lblCodTransaGRDCAMPELEOT")).Text,
                                                                                        ((Label)grdCamposELegOT.Rows[i].FindControl("lblCodConceptoGRDCAMPELEOT")).Text,
                                                                                        ((Label)grdCamposELegOT.Rows[i].FindControl("lblCodCampoGRDCAMPELEOT")).Text,
                                                                                        ((Label)grdCamposELegOT.Rows[i].FindControl("lblNomCampoGRDCAMPELEOT")).Text,
                                                                                        ((DropDownList)grdCamposELegOT.Rows[i].FindControl("ddlCodDesgloseGRDCAMPELEOT")).Text,
                                                                                        out Mensaje, out sPVError, out sError))
                        {
                            if (sPVError.Length != 0)
                            {
                                MensajeError = "MENSAJE BD : ELIMINAR CONFIG. PANTALLA <br>" + sPVError + "<br>" +
                                                      "Código Campo: " + ((Label)grdCamposELegOT.Rows[i].FindControl("lblCodCampoGRDCAMPELEOT")).Text + "<br>" +
                                                      "Desc. Campo: " + ((Label)grdCamposELegOT.Rows[i].FindControl("lblNomCampoGRDCAMPELEOT")).Text;
                                return;
                            }
                        }
                        else
                        {
                            MensajeError = "ERROR : ELIMINAR CONFIG. PANTALLA <br>" + sError + "<br>" +
                                                     "Código Campo: " + ((Label)grdCamposELegOT.Rows[i].FindControl("lblCodCampoGRDCAMPELEOT")).Text + "<br>" +
                                                      "Desc. Campo: " + ((Label)grdCamposELegOT.Rows[i].FindControl("lblNomCampoGRDCAMPELEOT")).Text;
                            return;
                        }
                    }
                }
                sMensaje = Mensaje;
                return;
            }
            else
            {
                for (int i = 0; i < grdCamposELegOT.Rows.Count; i++)
                {
                    if ((new clsConfTransacciones(objGen)).GrabarConfigPantTransa_OT(lblAccionOT.Text, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                         ((Label)grdCamposELegOT.Rows[i].FindControl("lblCodEmpresaGRDCAMPELEOT")).Text,
                                                                                         ((Label)grdCamposELegOT.Rows[i].FindControl("lblCodMonedaGRDCAMPELEOT")).Text,
                                                                                         ((Label)grdCamposELegOT.Rows[i].FindControl("lblCodTransaGRDCAMPELEOT")).Text,
                                                                                         ((Label)grdCamposELegOT.Rows[i].FindControl("lblCodConceptoGRDCAMPELEOT")).Text,
                                                                                         ((Label)grdCamposELegOT.Rows[i].FindControl("lblCodCampoGRDCAMPELEOT")).Text,
                                                                                         ((Label)grdCamposELegOT.Rows[i].FindControl("lblNomCampoGRDCAMPELEOT")).Text,
                                                                                         ((DropDownList)grdCamposELegOT.Rows[i].FindControl("ddlCodDesgloseGRDCAMPELEOT")).Text,
                                                                                         out Mensaje, out sPVError, out sError))
                    {
                        if (sPVError.Length != 0)
                        {
                            MensajeError = "MENSAJE BD : ACTUALIZAR CONFIG. PANTALLA OT<br>" + sPVError + "<br>" +
                                                  "Código Campo: " + ((Label)grdCamposELegOT.Rows[i].FindControl("lblCodCampoGRDCAMPELEOT")).Text + "<br>" +
                                                  "Desc. Campo: " + ((Label)grdCamposELegOT.Rows[i].FindControl("lblNomCampoGRDCAMPELEOT")).Text;
                            return;
                        }
                    }
                    else
                    {
                        MensajeError = "ERROR : ACTUALIZAR CONFIG. PANTALLA OT<br>" + sError + "<br>" +
                                                 "Código Campo: " + ((Label)grdCamposELegOT.Rows[i].FindControl("lblCodCampoGRDCAMPELEOT")).Text + "<br>" +
                                                  "Desc. Campo: " + ((Label)grdCamposELegOT.Rows[i].FindControl("lblNomCampoGRDCAMPELEOT")).Text;
                        return;
                    }

                }
                sMensaje = Mensaje;
                return;
            }

        }
        catch (Exception ex)
        {
            sMensaje = "";
            MensajeError = "Exception : ELIMINAR , ACTUALIZAR CONFIG. PANTALLA OT" + ex;
            return;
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
                    OKMessageBox1.ShowMessage(sPVError, "MENSAJE BD : AUDITORIA");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : AUDITORIA");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : AUDITORIA");
        }
    }

    public void selectOpcion(GridView grd, string schk, System.Drawing.Color c, out string Error)
    {
        try
        {
            Error = "";
            for (int i = 0; i < grd.Rows.Count; i++)
            {
                if (((CheckBox)grd.Rows[i].FindControl("" + schk + "")).Checked)
                {
                    grd.Rows[i].BackColor = c;

                }
                else
                {
                    grd.Rows[i].BackColor = System.Drawing.Color.White;
                }
            }
        }
        catch (Exception ex)
        {
            Error = "Exception : SELCCIONAR OPCIONES <br>" + ex;
            return;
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

    public void ValidaOpcionesSeleccionados(GridView grd, string schk, out string val, out string error)
    {
        val = "";
        error = "";
        try
        {
            for (int i = 0; i < grd.Rows.Count; i++)
            {
                if (((CheckBox)grd.Rows[i].FindControl("" + schk + "")).Checked)
                {
                    val = "1";
                }
            }
            return;
        }
        catch (Exception ex)
        {
            error = "Exception : VALIDAR OPCIONES<br>" + ex;
            return;
        }
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        string val, Error1, Error2, Mensaje;
        lblAccion.Text = "ELIMINAR";
        ValidaOpcionesSeleccionados(grdCamposElegidos, "chkSeleccionaCampEle", out val, out Error1);
        if (Error1.Length == 0)
        {
            if (val == "1")
            {
                EliminaConfigPantallaTransa(out Mensaje, out Error2);
                if (Error2.Length == 0)
                {
                    Auditoria(lblCodigoOpcion.Text,lblDescripcionOpcion.Text, "ELIMINAR_TRANSACC_NORMALES");
                    OKMessageBox1.ShowMessage(Mensaje);
                    ListCamposDis();
                    ListCamposElegidos();
                }
                else
                {
                    OKMessageBox1.ShowMessage(Error2);
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("No se ha seleccionado ninguna Campo para la Eliminación...", "TRANSACCIONES");
            }
        }
        else
        {
            OKMessageBox1.ShowMessage(Error1);
        }
    }

    void omb_SI2ButtonPressed(object sender, EventArgs args)
    {
        string val, Error1, Error2, Mensaje;
        lblAccionOT.Text = "ELIMINAR";
        ValidaOpcionesSeleccionados(grdCamposELegOT, "chkSeleccionaCampEleOT", out val, out Error1);
        if (Error1.Length == 0)
        {
            if (val == "1")
            {
                EliminaConfigPantallaTransaOT(out Mensaje, out Error2);
                if (Error2.Length == 0)
                {
                    Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "ELIMINAR_OTRAS_TRANSACC");
                    OKMessageBox1.ShowMessage(Mensaje);
                    ListCamposDisOT();
                    ListCamposElegidosOT();
                }
                else
                {
                    OKMessageBox1.ShowMessage(Error2);
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("No se ha seleccionado ninguna Campo para la Eliminación...", "TRANSACCIONES OT");
            }
        }
        else
        {
            OKMessageBox1.ShowMessage(Error1);
        }
    }

    protected void grdProductos_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            grdProductos.SelectedRowStyle.BackColor = System.Drawing.Color.Yellow;

            lblCodProducto.Text = ((Label)grdProductos.SelectedRow.FindControl("lblCodProGRD")).Text;
            ListTransa();

            grdConcepto.DataSource = null;
            grdConcepto.DataBind();

            chkSelecTodoCamDis.Visible = false;
            chkSelecTodoCampELe.Visible = false;

            grdCamposDisponibles.DataSource = null;
            grdCamposDisponibles.DataBind();

            grdCamposElegidos.DataSource = null;
            grdCamposElegidos.DataBind();
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : SELECCIONAR PRODUCTO");
        }
    }
    protected void grdTransacciones_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            grdTransacciones.SelectedRowStyle.BackColor = System.Drawing.Color.Yellow;

            lblCodTransa.Text = ((Label)grdTransacciones.SelectedRow.FindControl("lblCodTransaGRD")).Text;

            ListConceptos();

            chkSelecTodoCamDis.Visible = false;
            chkSelecTodoCampELe.Visible = false;

            grdCamposDisponibles.DataSource = null;
            grdCamposDisponibles.DataBind();

            grdCamposElegidos.DataSource = null;
            grdCamposElegidos.DataBind();
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : SELECCIONAR TRANSACCIONES");
        }
    }
    protected void grdConcepto_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            lblCodConcepto.Text = ((Label)grdConcepto.SelectedRow.FindControl("lblCodConceptoGRDCON")).Text;

            ListCamposDis();
            ListCamposElegidos();

            chkSelecTodoCamDis.Visible = true;
            chkSelecTodoCampELe.Visible = true;
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : SELECCIONAR CONCEPTOS");
        }
    }
    protected void chkSelecciona_CheckedChanged(object sender, EventArgs e)
    {
        string Error;
        System.Drawing.Color c = new System.Drawing.Color();
        c = System.Drawing.Color.Yellow;
        selectOpcion(grdCamposDisponibles, "chkSelecciona", c, out Error);
        if (Error.Length != 0)
        {
            OKMessageBox1.ShowMessage(Error, "SELCCIONAR CAMPOS ELEGIDOS");
        }
    }
    protected void chkSeleccionaCampEle_CheckedChanged(object sender, EventArgs e)
    {
        string Error;
        System.Drawing.Color c = new System.Drawing.Color();
        c = System.Drawing.Color.Red;
        selectOpcion(grdCamposElegidos, "chkSeleccionaCampEle", c, out Error);
        if (Error.Length != 0)
        {
            OKMessageBox1.ShowMessage(Error, "SELCCIONAR CAMPOS ELEGIDOS");
        }
    }

    protected void grdOtrasTransacciones_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            lblCodOtrTransa.Text = ((Label)grdOtrasTransacciones.SelectedRow.FindControl("lblCodOtrTransaGRD")).Text;
            ListConceptosOTRTransa();

            chkSelectTodoCamDisOT.Visible = false;
            chkSelecTodoCamELeOT.Visible = false;

            grdCamposDisOTR.DataSource = null;
            grdCamposDisOTR.DataBind();

            grdCamposELegOT.DataSource = null;
            grdCamposELegOT.DataBind();
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : SELECCIONAR OT. TRANSACCIONES");
        }
    }
    protected void grdOtrasTransaConceptos_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            lblConceptoOT.Text = ((Label)grdOtrasTransaConceptos.SelectedRow.FindControl("lblCodOtrTransacConceptoGRD")).Text;
            ListCamposDisOT();
            ListCamposElegidosOT();

            chkSelectTodoCamDisOT.Visible = true;
            chkSelecTodoCamELeOT.Visible = true;
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : SELECCIONAR CONCEPTO OT");
        }
    }

    protected void chkSeleccionaOT_CheckedChanged(object sender, EventArgs e)
    {
        string Error;
        System.Drawing.Color c = new System.Drawing.Color();
        c = System.Drawing.Color.Yellow;
        selectOpcion(grdCamposDisOTR, "chkSeleccionaOT", c, out Error);
        if (Error.Length != 0)
        {
            OKMessageBox1.ShowMessage(Error, "SELCCIONAR CAMPOS DISPONIBLES");
        }
    }
    protected void chkSeleccionaCampEleOT_CheckedChanged(object sender, EventArgs e)
    {
        string Error;
        System.Drawing.Color c = new System.Drawing.Color();
        c = System.Drawing.Color.Red;
        selectOpcion(grdCamposELegOT, "chkSeleccionaCampEleOT", c, out Error);
        if (Error.Length != 0)
        {
            OKMessageBox1.ShowMessage(Error, "SELCCIONAR CAMPOS ELEGIDOS");
        }
    }
    
    protected void chkSelecTodoCamDis_CheckedChanged(object sender, EventArgs e)
    {
        string Error2;
        System.Drawing.Color c = new System.Drawing.Color();
        c = System.Drawing.Color.Yellow;
        Seleccionar(grdCamposDisponibles, "chkSelecciona", chkSelecTodoCamDis, c, out Error2);
        if (Error2.Length != 0)
        {
            OKMessageBox1.ShowMessage(Error2, "SELECCIONAR CAMPOS DISPONIBLES");
        }
    }
    protected void chkSelecTodoCampELe_CheckedChanged(object sender, EventArgs e)
    {
        string Error2;
        System.Drawing.Color c = new System.Drawing.Color();
        c = System.Drawing.Color.Red;
        Seleccionar(grdCamposElegidos, "chkSeleccionaCampEle", chkSelecTodoCampELe, c, out Error2);
        if (Error2.Length != 0)
        {
            OKMessageBox1.ShowMessage(Error2, "SELECCIONAR CAMPOS ELEGIDOS");
        }
    }
    protected void chkSelectTodoCamDisOT_CheckedChanged(object sender, EventArgs e)
    {
        string Error2;
        System.Drawing.Color c = new System.Drawing.Color();
        c = System.Drawing.Color.Yellow;
        Seleccionar(grdCamposDisOTR, "chkSeleccionaOT", chkSelectTodoCamDisOT, c, out Error2);
        if (Error2.Length != 0)
        {
            OKMessageBox1.ShowMessage(Error2, "SELECCIONAR CAMPOS DISPONIBLES OT");
        }
    }
    protected void chkSelecTodoCamELeOT_CheckedChanged(object sender, EventArgs e)
    {
        string Error2;
        System.Drawing.Color c = new System.Drawing.Color();
        c = System.Drawing.Color.Red;
        Seleccionar(grdCamposELegOT, "chkSeleccionaCampEleOT", chkSelecTodoCamELeOT, c, out Error2);
        if (Error2.Length != 0)
        {
            OKMessageBox1.ShowMessage(Error2, "SELECCIONAR CAMPOS DISPONIBLES OT");
        }
    }

    protected void btnAgregar_Click(object sender, EventArgs e)
    {
        string val, Error1, Mensaje, Error2;
        if (lblCodProducto.Text.Length != 0)
        {
            if (lblCodTransa.Text.Length != 0)
            {
                if (lblCodConcepto.Text.Length != 0)
                {
                    ValidaOpcionesSeleccionados(grdCamposDisponibles, "chkSelecciona", out val, out Error1);
                    if (Error1.Length == 0)
                    {
                        if (val == "1")
                        {
                            lblAccion.Text = "GRABAR";
                            GuardarConfigPantallaTransa(out Mensaje, out Error2);
                            if (Error2.Length == 0)
                            {
                                Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "AGREGAR_TRANSACC_NORMALES");
                                OKMessageBox1.ShowMessage(Mensaje);
                                ListCamposDis();
                                ListCamposElegidos();
                            }
                            else
                            {
                                OKMessageBox1.ShowMessage(Error2, "TRANSACCIONES");
                            }
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage("No se ha seleccionado ningun Campo...", "TRANSACCIONES");
                        }
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(Error1, "TRANSACCIONES");
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage("Tiene que Seleccionar un Concepto...");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Tiene que Seleccionar una Transacción...");
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Seleccionar un Producto...");
        }
    }

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        SINOMessageBox1.ShowMessage("¿Esta Seguro de Eliminar los Campos seleccionados...?");
    }

    protected void btnActualizar_Click(object sender, EventArgs e)
    {
        string Mensaje, Error2;
        lblAccion.Text = "GRABAR";
        EliminaConfigPantallaTransa(out Mensaje, out Error2);
        if (Error2.Length == 0)
        {
            Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "ACTUALIZAR_TRANSACC_NORMALES");
            OKMessageBox1.ShowMessage(Mensaje);
            ListCamposDis();
            ListCamposElegidos();
        }
        else
        {
            OKMessageBox1.ShowMessage(Error2);
        }
    }

    protected void btnAgregarOT_Click(object sender, EventArgs e)
    {
        string val, Error1, Mensaje, Error2;
        if (lblCodOtrTransa.Text.Length != 0)
        {
            if (lblConceptoOT.Text.Length != 0)
            {
                ValidaOpcionesSeleccionados(grdCamposDisOTR, "chkSeleccionaOT", out val, out Error1);
                if (Error1.Length == 0)
                {
                    if (val == "1")
                    {
                        lblAccionOT.Text = "GRABAR";
                        GuardarConfigPantallaTransaOT(out Mensaje, out Error2);
                        if (Error2.Length == 0)
                        {
                            Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "AGREGAR_OTRAS_TRANSACC");
                            OKMessageBox1.ShowMessage(Mensaje);
                            ListCamposDisOT();
                            ListCamposElegidosOT();
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(Error2, "TRANSACCIONES OT");
                        }
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage("No se ha seleccionado ningun Campo...", "TRANSACCIONES OT");
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage(Error1, "TRANSACCIONES OT");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Tiene que Seleccionar un Concepto...");
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Seleccionar una Transacción...");
        }
    }

    protected void btnEliminarOT_Click(object sender, EventArgs e)
    {
        SINOMessageBox2.ShowMessage("¿Esta seguro de Eliminar el Registro Seleccionado?");
    }

    protected void btnActualizarOT_Click(object sender, EventArgs e)
    {
        string Mensaje, Error2;
        lblAccionOT.Text = "GRABAR";
        EliminaConfigPantallaTransaOT(out Mensaje, out Error2);
        if (Error2.Length == 0)
        {
            Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "ACTUALIZAR_OTRAS_TRANSACC");
            OKMessageBox1.ShowMessage(Mensaje);
            ListCamposDisOT();
            ListCamposElegidosOT();
        }
        else
        {
            OKMessageBox1.ShowMessage(Error2);
        }
    }
}