using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatosCredito;
using CapaDatosObjetos;
using System.Data;

public partial class Default3 : System.Web.UI.Page
{
    string sError;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");
        if (!IsPostBack)
        {
            ibNuevo_Click(null, null);
        }
    }
    protected void cmdBuscar_Click(object sender, EventArgs e)
    {
        try
        {
            DataSet dt = (new clsInstitucion((objGeneral)Session["servidor"])).CargaP_Institucion("", txtNomBus.Text, out sError);
            grdInstitucion.DataSource = dt.Tables[0];
            grdInstitucion.DataBind();
        }
        catch (Exception ee)
        {
            lblMensaje.Text = ee.Message + "   " + sError;
        }
    }

    protected void grdInstitucion_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            string sCodigo = ((Label)grdInstitucion.Rows[rowNum].FindControl("lblCodigo")).Text;
            DataSet dt = (new clsInstitucion((objGeneral)Session["servidor"])).CargaP_Institucion(sCodigo, "", out sError);
            txtCodigo.Text = dt.Tables[0].Rows[0]["codigo_inst"].ToString();
            txtRazon.Text = dt.Tables[0].Rows[0]["razon_social"].ToString();
            txtDireccion.Text = dt.Tables[0].Rows[0]["direccion"].ToString();
            txtTelefono.Text = dt.Tables[0].Rows[0]["telefonos"].ToString();
            txtRepresentante.Text = dt.Tables[0].Rows[0]["representa_legal"].ToString();
            txtObservaciones.Text = dt.Tables[0].Rows[0]["observaciones"].ToString();
        }
    }

    protected void ibNuevo_Click(object sender, ImageClickEventArgs e)
    {
        txtCodigo.Text = "NEW";
        txtRazon.Text = "";
        txtDireccion.Text = "";
        txtTelefono.Text = "";
        txtRepresentante.Text = "";
        txtObservaciones.Text = "";
    }
    protected void ibGuarda_Click(object sender, ImageClickEventArgs e)
    {
        string sMensaje, sCodDev;
        if ((new clsInstitucion((objGeneral)Session["servidor"])).GrabarP_Institucion(txtCodigo.Text, txtRazon.Text, txtDireccion.Text, txtTelefono.Text,
                                                                                        txtRepresentante.Text,txtObservaciones.Text,"GRABAR", out sCodDev, out sMensaje, out sError))
        {
            lblMensaje.Text = sMensaje;
            txtCodigo.Text = sCodDev;
        }
        else
        {
            lblMensaje.Text = sError;
        }
    }
    protected void ibBorra_Click(object sender, ImageClickEventArgs e)
    {
        string sMensaje, sCodDev;
        if ((new clsInstitucion((objGeneral)Session["servidor"])).GrabarP_Institucion(txtCodigo.Text, txtRazon.Text, txtDireccion.Text, txtTelefono.Text,
                                                                                        txtRepresentante.Text, txtObservaciones.Text, "ELIMINAR", out sCodDev, out sMensaje, out sError))
        {
            lblMensaje.Text = sMensaje;
            txtCodigo.Text = sCodDev;
        }
        else
        {
            lblMensaje.Text = sError;
        }
    }

}