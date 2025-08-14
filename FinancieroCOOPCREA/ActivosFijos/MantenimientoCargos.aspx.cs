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
    const string CODIGO_OPCION = "ACTFIJO_MAN_CARGO";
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
            txtDesCargo.Focus();
            ListCargos();
        }

        divbtnRegresar.Visible = false;
        if (!IsPostBack && Page.Request.QueryString["Activa"] != null)
        {
            divbtnRegresar.Visible = true;
            btnRegresar.Visible = true;
            btnRegresar.Visible = true;
        }
    }

    void ListCargos()
    {
        try
        {
            DataSet dt = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaCargos(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                grdCargos.DataSource = dt.Tables[0];
                grdCargos.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: LISTAR CARGOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: LISTAR CARGOS");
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
            

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: LISTAR CARGOS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: LISTAR CARGOS");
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
            string Codigo;
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];

            if (txtDesCargo.Text.Length < 4)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar la descripción del cargo");
                return;
            }

            if (drTipoCargo.SelectedValue.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que seleccionar el tipo de cargo.");
                return;
            }

            if (drTipoCargo.SelectedValue == "F")
            {

                if (txtRemuneracion.Text.Trim().Length == 0)
                {
                    OKMessageBox1.ShowMessage("Debe ingresar un valor en la remuneracion", "Atención");
                    return;
                }

                try
                {
                    decimal conversion = Convert.ToDecimal(txtRemuneracion.Text);
                }
                catch (Exception ex)
                {
                    OKMessageBox1.ShowMessage("El valor de la remuneracion es incorrecto", "Atencion");
                    return;
                }

            }

            

            if ((new clsActivosFijos((objGeneral)Session["servidor"])).GuardarCargos(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, lblCodCargo.Text, txtDesCargo.Text,
                                                                                      lblSolicitud.Text, txtRemuneracion.Text,chkEsVinculado.Checked?"S":"N",drTipoCargo.SelectedValue, out Codigo, out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    if (lblSolicitud.Text == "GRABAR")
                    {
                        OKMessageBox1.ShowMessage("Los Datos se Guardaron Exitosamente...");
                        lblCodCargo.Text = Codigo;
                        ListCargos();
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage("La Eliminación del Cargo se Realizo Exitosamente...");
                        lblCodCargo.Text = null;
                        txtDesCargo.Text = null;
                        lblSolicitud.Text = null;
                        txtRemuneracion.Text = "";
                        txtRemuneracion.Enabled = true;
                        drTipoCargo.SelectedIndex = 0;
                        chkEsVinculado.Checked = false;
                        txtDesCargo.Focus();
                        ListCargos();
                    }
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR CARGOS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR CARGOS");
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
              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR CARGOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR CARGOS");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR CARGOS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR CARGOS");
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
        if (lblCodCargo.Text.Length != 0)
        {
            lblSolicitud.Text = "ELIMINAR";
            GrabarEliminar();
        }
        else
        {
            OKMessageBox1.ShowMessage("No se Encuentra de Codigo del Cargo para la Eliminación...");
        }
    }

    void omb_NO1ButtonPressed(object sender, EventArgs args)
    {
        btnNuevo_Click(null, null);
    }

    protected void grdCargos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdCargos.Rows.Count; i++)
                    grdCargos.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdCargos.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblCodCargo.Text = ((Label)grdCargos.Rows[rowNum].FindControl("lblCodCargoGRD")).Text;
                txtDesCargo.Text = ((Label)grdCargos.Rows[rowNum].FindControl("lblDesCargoGRD")).Text;
                chkEsVinculado.Checked = ((Label)grdCargos.Rows[rowNum].FindControl("lblVinculadoGRD")).Text=="S"?true:false;
                drTipoCargo.SelectedValue = ((Label)grdCargos.Rows[rowNum].FindControl("lblTipoCargo")).Text != "" ? (((Label)grdCargos.Rows[rowNum].FindControl("lblTipoCargo")).Text =="Administrador"?"A":"F"):"";
                drTipoCargo_SelectedIndexChanged(null, null);
                txtRemuneracion.Text = ((Label)grdCargos.Rows[rowNum].FindControl("lblRemuneracionGRD")).Text;
            }
            catch (Exception ex)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR CARGO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR CARGO");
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
                for (int i = 0; i < grdCargos.Rows.Count; i++)
                    grdCargos.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdCargos.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblCodCargo.Text = ((Label)grdCargos.Rows[rowNum].FindControl("lblCodCargoGRD")).Text;
                txtDesCargo.Text = ((Label)grdCargos.Rows[rowNum].FindControl("lblDesCargoGRD")).Text;

                SINOMessageBox1.ShowMessage("¿Esta seguro de **ELIMINAR** el Cargo? <br> <br>" +
                        "<table border=" + "1px" + ">" +
                        "<tr>" +
                            "<td>" +
                                "Codigo" +
                            "</td>" +
                            "<td>" +
                                "Descripción" +
                            "</td>" +
                        "</tr>" +

                        "<tr>" +
                            "<td>" +
                                lblCodCargo.Text +
                            "</td>" +
                            "<td>" +
                                txtDesCargo.Text +
                            "</td>" +
                        "</tr>" +
                        "</table>");
            }
            catch (Exception ex)
            {
              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception  : ELIMINAR CARGO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception  : ELIMINAR CARGO");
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
        Response.Redirect("~/ActivosFijos/MantenimientoCargos.aspx");
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        lblSolicitud.Text = null;
        if (txtDesCargo.Text.Length != 0)
        {
            lblSolicitud.Text = "GRABAR";
            GrabarEliminar();
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar la Descripción del Cargo...");
        }
    }

    protected void btnRegresar_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Seguridades/UsuariosSistema.aspx");
    }

    protected void drTipoCargo_SelectedIndexChanged(object sender, EventArgs e)
    {
        if(drTipoCargo.SelectedValue == "A")
        {
            txtRemuneracion.Text = "0";
            txtRemuneracion.Enabled = false;
        }
        else
        {
            txtRemuneracion.Text = "";
            txtRemuneracion.Enabled = true;
        }
    }
}