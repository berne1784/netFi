using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatos;
using System.Data;
using CapaDeValidacion;


//using Oracle.DataAccess.Client;

public partial class Mensajeria : System.Web.UI.Page
{
    string Pverror;
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "B18_F_CAJ_MENSAJES";

    protected void CargarDatos()
    {
        try
        {
            if (txtCodigo.Text.Length != 0)
            {
                divMensajes.Visible = true;
                btnIngNueMen.Enabled = true;
                lblTitMenSocios.Visible = true;

                Image5.Visible = false;
                txtDesMen.Visible = false;
                txtFecVigencia.Visible = false;
                lblDesMen.Visible = false;
                lblFecVigencia.Visible = false;
                btnNuevo.Visible = false;
                btnGuardar.Visible = false;

                objUsario objUse = (objUsario)Session["usuarios"];
                objGeneral objGen = (objGeneral)Session["servidor"];


                r2d2 rd = new r2d2();
                List<string> L = rd.sith(txtCodigo.Text);
                txtCodigo.Text = L[0].ToString();

                DataSet dt1 = (new clsInformacion(objGen)).Mensajeria(txtCodigo.Text, objUse.SCodigoEmp, out Pverror);
                txtNombre.Text = dt1.Tables[1].Rows[0]["NOMBRES"].ToString();
                gvMensajes.DataSource = dt1.Tables[0];
                gvMensajes.DataBind();

                gvMensajes.Visible = true;
            }
            else
            {
                txtNombre.Text = "Cuenta Invalida...";
                btnIngNueMen.Enabled = false;
                lblTitMenSocios.Visible = false;
                lblDesMen.Visible = false;
                lblFecVigencia.Visible = false;
                txtDesMen.Visible = false;
                txtFecVigencia.Visible = false;
                Image5.Visible = false;
                btnNuevo.Visible = false;
                btnGuardar.Visible = false;
                gvMensajes.Visible = false;
            }
        }
        catch (Exception)
        {
            txtNombre.Text = "Cuenta Invalida...";
            btnIngNueMen.Enabled = false;
            lblTitMenSocios.Visible = false;
            lblDesMen.Visible = false;
            lblFecVigencia.Visible = false;
            txtDesMen.Visible = false;
            txtFecVigencia.Visible = false;
            Image5.Visible = false;
            btnNuevo.Visible = false;
            btnGuardar.Visible = false;
            gvMensajes.Visible = false;
        }
    }
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            txtCodigo.Focus();
            divMensajes.Visible = false;
        }

    }
    protected void rblBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
    protected void BtnBuscaSocio_Click(object sender, EventArgs e)
    {
        CargarDatos();
    }
    protected void txtCodigo_TextChanged(object sender, EventArgs e)
    {

        CargarDatos();
    }
    protected void txtCodigo_Click(object sender, EventArgs e)
    {
        txtNombre.Text = null;
        Image5.Visible = true;

    }
    protected void gvMensajes_SelectedIndexChanged(object sender, EventArgs e)
    {
        Image5.Visible = true;
        txtDesMen.Visible = true;
        txtFecVigencia.Visible = true;
        lblDesMen.Visible = true;
        lblFecVigencia.Visible = true;
        btnNuevo.Visible = true;
        btnGuardar.Visible = true;
        btnIngNueMen.Enabled = false;
        btnGuardar.Enabled = true;
        divIngreMensajes.Visible = true;
        lblCoMenSocio.Text = ((Label)gvMensajes.SelectedRow.FindControl("lblCodigoMensajeGRD")).Text;
        txtDesMen.Text = ((Label)gvMensajes.SelectedRow.FindControl("lblDescripcionMensajeGRD")).Text;
        txtFecVigencia.Text = ((Label)gvMensajes.SelectedRow.FindControl("lblFechaVigenciaGRD")).Text;
    }
    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        lblCoMenSocio.Text = "" + 0;
        txtDesMen.Text = null;
        txtFecVigencia.Text = null;
        btnGuardar.Enabled = true;

    }
    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        if (txtDesMen.Text.Length > 0 && txtFecVigencia.Text.Length > 0)
        {
            btnGuardar.Enabled = false;

            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];



            bool dt = (new clsInformacion(objGen)).MensajeriaInsertar(objUse.SCodigoUser, txtCodigo.Text, objUse.SCodigoEmp, objUse.SCodSuc, txtDesMen.Text, txtFecVigencia.Text, lblCoMenSocio.Text, out sError);
            if (dt && sError.Trim().Length == 0)
            {
                OKMessageBox1.ShowMessage("Los Datos se Guardaron Correctamente...");

                DataSet dt1 = (new clsInformacion(objGen)).Mensajeria(txtCodigo.Text, objUse.SCodigoEmp, out Pverror);
                txtNombre.Text = dt1.Tables[1].Rows[0]["NOMBRES"].ToString();
                gvMensajes.DataSource = dt1.Tables[0];
                gvMensajes.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR MENSAJERIA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR MENSAJERIA");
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
            OKMessageBox1.ShowMessage("Los Datos No estan Completos...");

            btnGuardar.Enabled = true;
        }
    }
    protected void btnIngNueMen_Click(object sender, EventArgs e)
    {
        lblCoMenSocio.Text = "" + 0;
        Image5.Visible = true;
        txtDesMen.Visible = true;
        txtFecVigencia.Visible = true;
        lblDesMen.Visible = true;
        lblFecVigencia.Visible = true;
        btnNuevo.Visible = true;
        btnGuardar.Visible = true;
        btnIngNueMen.Enabled = false;

        txtDesMen.Text = null;
        txtFecVigencia.Text = null;

        btnGuardar.Enabled = true;
    }
    protected void ibBuscar_Click(object sender, ImageClickEventArgs e)
    {

    }
    protected void gvMensajes_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        gvMensajes.PageIndex = e.NewPageIndex;
        CargarDatos();
    }
}