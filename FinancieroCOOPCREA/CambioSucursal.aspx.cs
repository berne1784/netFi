using System;
using System.Collections.Generic;
using System.Collections;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatos;
using System.Data;
using System.Collections.Specialized;
using CapaDeValidacion;
//using Microsoft.Reporting.WebForms;

public partial class Default3 : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "B16_F_PAR_CAMBIA_OFICINA";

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
            try
            {
                objUsario objUse = (objUsario)Session["usuarios"];
                objGeneral objGen = (objGeneral)Session["servidor"];
                DataSet dti = (new clsInformacion(objGen)).CargarMonedaTipo(objUse.SCodigoEmp, out sError);
                if (sError.Length == 0)
                {
                    cmbMoneda.DataSource = dti.Tables[0];
                    cmbMoneda.DataTextField = "descripcion_moneda";
                    cmbMoneda.DataValueField = "CODIGO_MONEDA";
                    cmbMoneda.DataBind();
                    cmbMoneda_TextChanged(null, null);

                    cmbMoneda.DataBind();
                    txtMoneda0.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR TIPO MONEDA",sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR TIPO MONEDA");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR TIPO MONEDA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR TIPO MONEDA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            divCuenAho.Visible = false;
            divCredConSocio.Visible = false;
            divInversiones.Visible = false;
            divGarantiasSocio.Visible = false;

            CargarSucursales();
        }

        /*///////////////////////////////////////////////////////////////////////////
         //////////////////////////CODIGO AGREGADO/////////////////////////////////////////
         /////////////////////////////////////////////////////////////////////////*/
        lblCU.Text = Request.QueryString["valor1"];
        if (Page.Request.QueryString["valor1"] != null && !Page.IsPostBack)
        {
            try
            {
                txtCodigoSocio.Text = Request.QueryString["valor2"];
                CargarDatos();
                CargarSucursales();
            }
            catch (Exception)
            {
            }


        }
        /*//////////////////////////////////////////////////////////////////////////////////
         ///////////////////////////////////////////////////////////////////////////////////
         ///////////////////////////////////////////////////////////////////////////////////*/

    }

    void CargarSucursales()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            //string sCodigo = cmbEmpresa.SelectedValue.ToString();
            DataSet dt = (new clsAccesos((objGeneral)Session["servidor"])).CargarDatosSucursal(objUse.SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                ddlSucursales.DataTextField = "descripcion";
                ddlSucursales.DataValueField = "codigo_sucursal";
                ddlSucursales.DataSource = dt.Tables[0];
                ddlSucursales.DataBind();

                ddlSucursales_SelectedIndexChanged(null, null);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR SUCURSALES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR SUCURSALES");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR SUCURSALES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR SUCURSALES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    /*///////////////////////////////////////////////////////////////////////////
         //////////////////////////CODIGO AGREGADO/////////////////////////////////////////
         //////////////////////////PERMITE CARGAR LOS DATOS////////////////////////////////*/
    private void CargarDatos()
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];
        try
        {
            r2d2 rd = new r2d2();
            List<string> L = rd.sith(txtCodigoSocio.Text);
            txtCodigoSocio.Text = L[0].ToString();

            string sCodSucPer, sNomSucPer, sCodAgenPer, sNomAgenPer, sNumID, sCamSucur, sMenCamSucur, NombreSocio, sMensajeria;
            DataSet dt2 = (new clsInformacion(objGen)).devuelveEstadoEconomicoSocio(objUse.SCodigoEmp, txtCodigoSocio.Text, out sCodSucPer, out sNomSucPer, out sCodAgenPer, out sNomAgenPer, out sNumID, out sCamSucur, out sMenCamSucur, out NombreSocio, out sMensajeria, out sError);

            if (sError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DEVUELVE ESTADO ECONOMICO SOCIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DEVUELVE ESTADO ECONOMICO SOCIO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            if (sMensajeria.Trim().Length > 0 && sMensajeria.Trim() != "null")
                OKMessageBox1.ShowMessage(sMensajeria);

            try
            {
                gbPrueba.DataSource = dt2.Tables[0];
                gbPrueba.DataBind();
                txtCodSucursal.Text = sCodSucPer;
                txtNomSucursal.Text = sNomSucPer;
                txtCodAgencia.Text = sCodAgenPer;
                txtNomAgencia.Text = sNomAgenPer;
                txtCedula.Text = sNumID;
                lblCamSucur.Text = sCamSucur;
                lblMenCamSucur.Text = sMenCamSucur;
                txtNombreCuenta.Text = NombreSocio;

                if (dt2.Tables[0].Rows.Count != 0)
                {
                    divCuenAho.Visible = true;
                }
                else { divCuenAho.Visible = false; }
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR  DATOS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            try
            {
                gvCreConSocio.DataSource = dt2.Tables[1];
                gvCreConSocio.DataBind();
                if (dt2.Tables[1].Rows.Count != 0)
                {
                    divCredConSocio.Visible = true;
                }
                else { divCredConSocio.Visible = false; }
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR  DATOS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            try
            {
                grdInversiones.DataSource = dt2.Tables[2];
                grdInversiones.DataBind();
                if (dt2.Tables[2].Rows.Count != 0)
                {
                    divInversiones.Visible = true;
                }
                else { divInversiones.Visible = false; }
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR  DATOS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            try
            {
                grdGarantias.DataSource = dt2.Tables[3];
                grdGarantias.DataBind();
                if (dt2.Tables[3].Rows.Count != 0)
                {
                    divGarantiasSocio.Visible = true;
                }
                else { divGarantiasSocio.Visible = false; }
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR  DATOS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DEVUELVE ESTADO ECONOMICO SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DEVUELVE ESTADO ECONOMICO SOCIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    /*//////////////////////////////////////////////////////////////////////////////////
         ///////////////////////////////////////////////////////////////////////////////////
         ///////////////////////////////////////////////////////////////////////////////////*/


    void GuardarCambioSucursal()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];

            if ((new clsInformacion((objGeneral)Session["servidor"])).Guardar_Cambio_Sucursal(objUse.SCodigoEmp, txtCodigoSocio.Text, objUse.SCodigoUser, txtCodSucursal.Text, txtCodCamSurculsa.Text, out sError))
            {
                if (sError.Length == 0)
                {
                    OKMessageBox1.ShowMessage("El Cambio de Sucursal se Realizo Correctamente...");
                    CargarDatos();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR CAMBIO SUCURSAL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR CAMBIO SUCURSAL");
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
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR CAMBIO SUCURSAL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR CAMBIO SUCURSAL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void cmbMoneda_TextChanged(object sender, EventArgs e)
    {
        try
        {
            txtMoneda0.Text = cmbMoneda.SelectedValue.ToString();
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : COMBO CAMBIA MONEDA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : COMBO CAMBIA MONEDA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void txtMoneda0_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbMoneda.SelectedValue = txtMoneda0.Text;
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : TEXTO CAMBIA MONEDA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : TEXTO CAMBIA MONEDA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void Button1_Click(object sender, EventArgs e)
    {//carga todo luego de busqueda
        CargarDatos();
    }

    /*/////////////////////////////////////////////////////////////////////////////////////
     /////////////////////////////CARGAR DATOS EN LAS GRILLAS/////////////////////////////
     ///////////////////////////SELECCIONAR DATOS Y CONSULTAR///////////////////////////////*/
    protected void gbPrueba_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            lblCU.Text = "" + 2;

            lblCuentaSo.Text = ((Label)gbPrueba.SelectedRow.FindControl("lblCuentaGRD")).Text;
            lblProductoCod.Text = ((Label)gbPrueba.SelectedRow.FindControl("lblProCodigopGRD")).Text;

            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "ESTADO DE CUENTA", "NuevaPestanaEstadoCuenta('" + lblProductoCod.Text + "','" + lblCuentaSo.Text + "','" + lblCU.Text + "','" + txtCodigoSocio.Text + "');", true);
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR PRUEBAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR PRUEBAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }

    protected void grdInversiones_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            lblCU.Text = "" + 2;
            lblCodcer.Text = grdInversiones.SelectedRow.Cells[0].Text;

            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "INVERSIONES DEL SOCIO", "NuevaPestanaInversiones('" + lblCU.Text + "','" + txtCodigoSocio.Text + "','" + lblCodcer.Text + "');", true);
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR INVERSIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR INVERSIONES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }

    /*/////////////////////////////////////////////////////////////////////////////////////
     ////////////////////////////////////////////////////////////////////////////////////*/
    protected void gvCreConSocio_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "PC")
        {
            try
            {
                lblCU.Text = "" + 2;
                int rowNum = int.Parse(e.CommandArgument.ToString());
                string NC = ((Label)gvCreConSocio.Rows[rowNum].FindControl("lblNumCre1")).Text;
                lblNumCre.Text = NC;

                ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "PAGOS DE CREDITO", "NuevaPestanaPagosCredito('" + txtCodigoSocio.Text + "','" + lblCU.Text + "','" + lblNumCre.Text + "');", true);
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : PAGOS CREDITO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : PAGOS CREDITO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

        }
        if (e.CommandName == "SC")
        {
            try
            {
                lblCU.Text = "CS";
                int rowNum = int.Parse(e.CommandArgument.ToString());
                string NC = ((Label)gvCreConSocio.Rows[rowNum].FindControl("lblNumCre1")).Text;
                string CP = ((Label)gvCreConSocio.Rows[rowNum].FindControl("lblCodPro")).Text;
                lblNumCre.Text = NC;
                lblCP.Text = CP;

                ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "SOLICITUD DE CREDITO", "NuevaPestanaSoliCredito('" + lblCU.Text + "','" + txtCodigoSocio.Text + "','" + lblCP.Text + "','" + lblNumCre.Text + "');", true);
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SOLICITUD CREDITO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SOLICITUD CREDITO");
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
    protected void ddlSucursales_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            txtCodCamSurculsa.Text = ddlSucursales.SelectedValue.ToString();
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTA SUCURSALES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTA SUCURSALES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void btnGrabar_Click(object sender, EventArgs e)
    {
        if (lblCamSucur.Text == "S")
        {
            GuardarCambioSucursal();
        }
        else
        {
            OKMessageBox1.ShowMessage(lblMenCamSucur.Text);
        }
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("CambioSucursal.aspx");
    }

    protected void txtCodigoSocio_TextChanged(object sender, EventArgs e)
    {
        Button1_Click(null, null);
    }
}