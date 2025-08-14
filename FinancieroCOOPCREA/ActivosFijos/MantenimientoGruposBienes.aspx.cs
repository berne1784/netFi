using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatos;
using CapaDatosObjetos;
using CapaDeDatosActivosFijos;
using CapaDeValidacion;

public partial class ActivosFijos_MantenimientoCargos : System.Web.UI.Page
{
    string sError, sPVError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ACTFIJO_MAN_GRUPO_BIENES";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);


        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            lblNew.Visible = true;
            txtGBCod.Enabled = true;
            txtGBCod.Focus();
            ListGruposBienes();
        }
    }

    void ListGruposBienes()
    {
        try
        {
            DataSet dt = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaGruposBienes(((objUsario)Session["usuarios"]).SCodigoEmp,"0", out sError);
            if (sError.Length == 0)
            {
                grdGB.DataSource = dt.Tables[0];
                grdGB.DataBind();
            }
            else
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR BIENES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR BIENES");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR BIENES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR BIENES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void GrabarEliminar()
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];

            if ((new clsActivosFijos((objGeneral)Session["servidor"])).MantGruposBienes(objUse.SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, txtGBCod.Text, txtDesGB.Text, txtCueCont.Text, txtVidaUtil.Text, lblSolicitud.Text,ddlTipoVidaUtil.SelectedValue, out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    if (lblSolicitud.Text == "GRABAR")
                    {
                        OKMessageBox1.ShowMessage("Los Datos se Guardaron Exitosamente...");
                        ListGruposBienes();
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage("La Eliminación del BIEN se Realizo Exitosamente...");
                        txtGBCod.Text = null;
                        txtDesGB.Text = null;
                        txtCueCont.Text = null;
                        txtVidaUtil.Text = null;
                        lblSolicitud.Text = null;
                        ListGruposBienes();
                    }
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE BD : GUARDAR BIENES", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE BD : GUARDAR BIENES");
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
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR BIENES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR BIENES");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR BIENES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR BIENES");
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
        lblSolicitud.Text = null;
        if (txtGBCod.Text.Length != 0)
        {
            lblSolicitud.Text = "ELIMINAR";
            GrabarEliminar();
        }
        else
        {
            OKMessageBox1.ShowMessage("No se Encuentra el Codigo del BIEN para la Eliminación...");
        }
    }

    void omb_NO1ButtonPressed(object sender, EventArgs args)
    {
        btnNuevo_Click(null, null);
    }

    protected void grdGB_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdGB.Rows.Count; i++)
                    grdGB.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdGB.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                txtGBCod.Enabled = false;
                lblNew.Visible = false;

                txtGBCod.Text = ((Label)grdGB.Rows[rowNum].FindControl("lblGbCodigoGRD")).Text;
                txtDesGB.Text = ((Label)grdGB.Rows[rowNum].FindControl("lblGbDescripcionGRD")).Text;
                txtCueCont.Text = ((Label)grdGB.Rows[rowNum].FindControl("lblGbCtaContableGRD")).Text;
                txtVidaUtil.Text = ((Label)grdGB.Rows[rowNum].FindControl("lblGbVidaGRD")).Text;
                ddlTipoVidaUtil.SelectedValue = ((Label)grdGB.Rows[rowNum].FindControl("lblTipoVidaUtilGRD")).Text;
            }
            catch (Exception ex)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR GRUPO BIEN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR GRUPO BIEN");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }

            }
        }
        if (e.CommandName == "eliminar")
        {
            try
            {
                for (int i = 0; i < grdGB.Rows.Count; i++)
                    grdGB.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdGB.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                txtGBCod.Text = ((Label)grdGB.Rows[rowNum].FindControl("lblGbCodigoGRD")).Text;
                txtDesGB.Text = ((Label)grdGB.Rows[rowNum].FindControl("lblGbDescripcionGRD")).Text;
                txtCueCont.Text = ((Label)grdGB.Rows[rowNum].FindControl("lblGbCtaContableGRD")).Text;
                txtVidaUtil.Text = ((Label)grdGB.Rows[rowNum].FindControl("lblGbVidaGRD")).Text;

                SINOMessageBox1.ShowMessage("¿Esta seguro de **ELIMINAR** el Bien? <br> <br>" +
                        "<table border=" + "1px" + ">" +
                        "<tr>" +
                            "<th>" +
                                "Codigo" +
                            "</th>" +
                            "<th>" +
                                "Descripción" +
                            "</th>" +
                            "<th>" +
                                "Cuenta" +
                            "</th>" +
                            "<th>" +
                                "Vida Util" +
                            "</td>" +
                        "</tr>" +

                        "<tr>" +
                            "<td>" +
                                txtGBCod.Text +
                            "</td>" +
                            "<td>" +
                                txtDesGB.Text +
                            "</td>" +
                            "<td>" +
                                txtCueCont.Text +
                            "</td>" +
                            "<td>" +
                                txtVidaUtil.Text +
                            "</td>" +
                        "</tr>" +
                        "</table>");
            }
            catch (Exception ex)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception  : ELIMINAR BIEN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception  : ELIMINAR BIEN");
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

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/ActivosFijos/MantenimientoGruposBienes.aspx");
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        lblSolicitud.Text = null;
        if (txtDesGB.Text.Length != 0)
        {
            lblSolicitud.Text = "GRABAR";
            GrabarEliminar();
        }
        else
        {
            OKMessageBox1.ShowMessage("Todos los Campos son Obligatorios...");
        }
    }
}