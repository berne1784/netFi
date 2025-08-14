using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosSRP;

public partial class SRP_MantenimientoIP : System.Web.UI.Page
{
    string sError, sPVError;
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBoxPopup1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        if (!IsPostBack)
        {
            ListarIP();
            TabControl.Visible = true;
        }
    }

    void ListarIP()
    {
        try
        {
            DataSet ds = (new clsSRP((objGeneral)Session["servidor"])).ListarIp(out sError);
            if (sError.Length == 0)
            {
                grdIP.DataSource = ds.Tables[0];
                grdIP.DataBind();
            }
            else
            {
                OKMessageBoxPopup1.ShowMessage(sError, "ERROR : LISTAR INSTITUCIONES");
                TabControl.Visible = false;
            }
        }
        catch (Exception ex)
        {
            OKMessageBoxPopup1.ShowMessage("" + ex, "Exception : LISTAR INSTITUCIONES");
            TabControl.Visible = false;
        }
    }

    void GuardarIP()
    {
        try
        {
            if (txtCodigo.Text.Length != 0 && txtDescripcion.Text.Length != 0)
            {
                objGeneral objGen = (objGeneral)Session["servidor"];

                if ((new clsSRP(objGen)).GrabarEliminarIp(((objUsario)Session["usuarios"]).SCodigoUser,txtCodigo.Text,txtDescripcion.Text, lblAccion.Text,out sPVError, out sError))
                {
                    if (sPVError.Length == 0)
                    {
                        if (lblAccion.Text == "GRABAR")
                        {
                            OKMessageBoxPopup1.ShowMessage("La Institución se Guardo Exitosamente...");
                            ListarIP();
                        }
                        else
                        {
                            OKMessageBoxPopup1.ShowMessage("La Institución se Elimino Exitosamente...");
                            ListarIP();
                        }
                    }
                    else
                    {
                        OKMessageBoxPopup1.ShowMessage(sPVError, "MENSAJE BD : GUARDAR INSITUCIONES PÚBLICAS");
                    }
                }
                else
                {
                    OKMessageBoxPopup1.ShowMessage(sError, "ERROR : GUARDAR INSITUCIONES PÚBLICAS");
                }
            }
            else
            {
                OKMessageBoxPopup1.ShowMessage("Tiene que Completar los Datos para el Ingreso de la Institución Pública...");
            }
        }
        catch (Exception ex)
        {
            OKMessageBoxPopup1.ShowMessage("" + ex, "Exception : GUARDAR INSITUCIONES PÚBLICAS");
        }
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        if (lblElimina.Text == "1" && txtCodigo.Text.Length != 0 && txtDescripcion.Text.Length != 0)
        {
            lblAccion.Text = null;
            lblAccion.Text = "ELIMINAR";
            GuardarIP();
        }
        else
        {
            OKMessageBoxPopup1.ShowMessage("Tiene que Seleccionar una de las Instituciones Públicas para la Eliminación...");
        }
    }
    protected void grdIP_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            txtCodigo.Text = ((Label)grdIP.SelectedRow.FindControl("lblCodigoIPGRD")).Text;
            txtDescripcion.Text = ((Label)grdIP.SelectedRow.FindControl("lblDesIPGRD")).Text;
            lblElimina.Text = "1";
        }
        catch (Exception ex)
        {
            OKMessageBoxPopup1.ShowMessage("" + ex, "Exception : SELCCIONAR INSTITUCIONES PÚBLICAS");
        }
    }
    
    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        txtCodigo.Text = null;
        txtDescripcion.Text = null;
        lblAccion.Text = null;
        lblElimina.Text = null;
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        lblElimina.Text = null;
        lblAccion.Text = null;
        lblAccion.Text = "GRABAR";
        GuardarIP();
    }

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        SINOMessageBoxPopup1.ShowMessage("¿Esta Seguro de ***ELIMINAR*** la Insitución Pública?" +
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
                            txtCodigo.Text +
                        "</td>" +
                        "<td>" +
                            txtDescripcion.Text +
                        "</td>" +
                    "</tr>" +
                    "</table>");
    }
}