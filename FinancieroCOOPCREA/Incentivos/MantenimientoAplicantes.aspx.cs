using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatos;
using CapaDatosObjetos;
using CapaDeDatosIncentivos;
using CapaDeValidacion;

public partial class Incentivos_MantenimientoAplicantes : System.Web.UI.Page
{
    string sPVError, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "I1_MAN_APLICANTES";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);

        if (!IsPostBack)
        {
            txtCodAplicantes.Focus();
            ListarAplicantes();
        }
    }

    void ListarAplicantes()
    {
        try
        {
            DataSet dt = (new clsIncentivos((objGeneral)Session["servidor"])).CargarListadoAplicantes(out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdAplicantes.DataSource = dt.Tables[0];
                    grdAplicantes.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTAR APLICANTES", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTAR APLICANTES");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR APLICANTES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR APLICANTES");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR APLICANTES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR APLICANTES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void GrabarAplicantes()
    {
        try
        {
            string Mensaje;
            if ((new clsIncentivos((objGeneral)Session["servidor"])).GrabarAplicantes(lblAccion.Text, ((objUsario)Session["usuarios"]).SCodigoUser, txtCodAplicantes.Text, txtDesAplicante.Text, out Mensaje, out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    OKMessageBox1.ShowMessage(Mensaje);
                    ListarAplicantes();
                    txtCodAplicantes.Enabled = false;
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR APLICANTES", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR APLICANTES");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR APLICANTES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR APLICANTES");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR APLICANTES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR APLICANTES");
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
        lblAccion.Text = null;
        lblAccion.Text = "ELIMINAR";
        GrabarAplicantes();
        txtCodAplicantes.Enabled = true;
        txtCodAplicantes.Text = null;
        txtDesAplicante.Text = null;
    }

    void omb_NO1ButtonPressed(object sender, EventArgs args)
    {
        txtCodAplicantes.Text = null;
        txtDesAplicante.Text = null;
        txtCodAplicantes.Focus();
        txtCodAplicantes.Enabled = true;
    }

    protected void grdAplicantes_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdAplicantes.Rows.Count; i++)
                    grdAplicantes.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdAplicantes.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                txtCodAplicantes.Enabled = false;

                txtCodAplicantes.Text = ((Label)grdAplicantes.Rows[rowNum].FindControl("lblCodAplicanteGRD")).Text;
                txtDesAplicante.Text = ((Label)grdAplicantes.Rows[rowNum].FindControl("lblDesAplicanteGRD")).Text;
            }
            catch (Exception ex)
            {
        
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR APLICANTES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR APLICANTES");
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
                for (int i = 0; i < grdAplicantes.Rows.Count; i++)
                    grdAplicantes.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdAplicantes.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                txtCodAplicantes.Text = ((Label)grdAplicantes.Rows[rowNum].FindControl("lblCodAplicanteGRD")).Text;
                txtDesAplicante.Text = ((Label)grdAplicantes.Rows[rowNum].FindControl("lblDesAplicanteGRD")).Text;

                SINOMessageBox1.ShowMessage("Esta Seguro de Eliminar al Aplicante? <br> <br>" +
                        "<table border=" + "1px" + ">" +
                        "<tr>" +
                            "<td>" +
                                "Codigo Aplicante" +
                            "</td>" +
                            "<td>" +
                                "Descripción" +
                            "</td>" +
                        "</tr>" +

                        "<tr>" +
                            "<td>" +
                                txtCodAplicantes.Text +
                            "</td>" +
                            "<td>" +
                                txtDesAplicante.Text +
                            "</td>" +
                        "</tr>" +
                        "</table>");
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELMINAR APLICANTES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELMINAR APLICANTES");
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
        Response.Redirect("~/Incentivos/MantenimientoAplicantes.aspx");
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        if (txtCodAplicantes.Text.Length != 0 && txtDesAplicante.Text.Length != 0)
        {
            lblAccion.Text = "GRABAR";
            GrabarAplicantes();
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar el Código y Descripción del Aplicantes");
        }
    }
}