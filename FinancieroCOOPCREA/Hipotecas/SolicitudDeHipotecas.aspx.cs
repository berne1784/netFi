using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosHipotecas;
using CapaDeValidacion;
using System;
using System.Data;
using System.Web.UI.WebControls;

public partial class Hipotecas_SolicitudDeHipotecas : System.Web.UI.Page
{
    string sError, sPVError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "SOLI_HIPOTECAS";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (!IsPostBack)
        {
            CargarMinutas();
        }
    }

    void CargarMinutas()
    {

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUser = (objUsario)Session["usuarios"];

            DataSet ds = (new clsSolicitudHipotecas(objGen)).ListaMinutas(out sPVError, out sError);
            ddlTipoMinuta.DataTextField = "descripcion";
            ddlTipoMinuta.DataValueField = "codigo_minuta";

            if(ds.Tables.Count > 0)
            {
                ddlTipoMinuta.DataSource = ds.Tables[0];
                ddlTipoMinuta.DataBind();
                ddlTipoMinuta_SelectedIndexChanged(null, null);
            } 
            else
            {
                OKMessageBox1.ShowMessage("No hay minutas disponibles.");
            }         
        }
        catch(Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ERROR CARGA MINUTAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ERROR CARGA MINUTAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlTipoMinuta_SelectedIndexChanged(object sender, EventArgs e)
    {
        especificacion.Visible = ddlTipoMinuta.SelectedValue == "32";
        // Compraventa
        precio.Visible = ddlTipoMinuta.SelectedValue == "30" || ddlTipoMinuta.SelectedValue == "31";
    }

    protected void btnAbrirModal_Click(object sender, EventArgs e)
    {
        Panel1.Visible = true;
        LimpiarBusqueda();
    }

    protected void btnCerrarModal_Click(object sender, EventArgs e)
    {
        Panel1.Visible = false;
        LimpiarCampos();
    }

    protected void grdCreditos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        int rowNum = int.Parse(e.CommandArgument.ToString());
        string sProducto = ((Label)grdCreditos.Rows[rowNum].FindControl("txtProductoGrid")).Text;
        string sMonto = ((Label)grdCreditos.Rows[rowNum].FindControl("txtCantSoli")).Text;
        string sNumCred = ((Label)grdCreditos.Rows[rowNum].FindControl("txtNumCredGrd")).Text;

        txtTipoCredito.Text = sProducto;
        txtMonto.Text = sMonto;
        txtNoCredito.Text = sNumCred;
        Panel1.Visible = false;
    }

    protected void btnBuscarSocio_Click(object sender, EventArgs e)
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUser = (objUsario)Session["usuarios"];
            DataSet dt1 = null;

            ResetGridView(grdCreditos);
            ResetGridView(GridView1);
            lblListadoCred.Visible = false;

            if (rnom.Checked)
            {

                dt1 = (new clsInformacion(objGen)).CargarP_Certificados_Socios(objUser.SCodigoEmp, txtFiltro.Text, "","", out sError);             
            }
            if (rced.Checked)
            {
                dt1 = (new clsInformacion(objGen)).
                            CargarP_Certificados_Socios(objUser.SCodigoEmp, "", txtFiltro.Text,"", out sError);
            }

            if (rcod.Checked)
            {
                dt1 = (new clsInformacion(objGen)).
                            CargarP_Certificados_Socios(objUser.SCodigoEmp, "", "", txtFiltro.Text, out sError);
            }

            if (sError.Length == 0)
            {

                if(dt1.Tables.Count == 0 || dt1.Tables[0].Rows.Count == 0)
                {
                    return;
                }

                GridView1.DataSource = dt1.Tables[0];
                GridView1.DataBind();
            }            
        }
        catch(Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ERROR CARGA SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ERROR CARGA SOCIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUser = (objUsario)Session["usuarios"];

        if (e.CommandName == "seleccionar")
        {
            try
            {
                ResetGridView(grdCreditos);                
                lblListadoCred.Visible = true;
                

                string sMensajeria = "";
                int rowNum = int.Parse(e.CommandArgument.ToString());
                PaintRowGrid(GridView1, rowNum);
                string sCodigo = ((TextBox)GridView1.Rows[rowNum].FindControl("txtNumCuenta")).Text;
                string sNombre = ((Label)GridView1.Rows[rowNum].FindControl("txtNombresSocio")).Text;

                txtNombreSocio.Text = sNombre;
                txtCodSocio.Text = sCodigo;

                DataSet dt2 = (new clsSolicitudHipotecas(objGen)).devuelveCreditos(objUser.SCodigoEmp, "1", sCodigo, "N", out sMensajeria, out sPVError, out sError);

                if (sMensajeria.Trim().Length > 0 && sMensajeria.Trim() != "null")
                    OKMessageBox1.ShowMessage(sMensajeria);
                if (sPVError.Trim().Length > 0 && sPVError.Trim() != "null")
                {
                  
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DEVUELVE CREDITOS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DEVUELVE CREDITOS");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }

                if (dt2.Tables.Count > 0)
                {
                    if (dt2.Tables[0].Rows.Count > 0)
                    {
                        grdCreditos.DataSource = dt2.Tables[0];
                        grdCreditos.DataBind();
                    }
                    else
                    {
                        ResetGridView(grdCreditos);
                        OKMessageBox1.ShowMessage("No hay creditos disponibles", "Cargar Creditos");
                    }
                }                
                else
                {
                    OKMessageBox1.ShowMessage("No existen tablas disponibles", "Cargar Creditos");
                }
            }
            catch(Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ERROR CARGAR CREDITO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ERROR CARGAR CREDITO");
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

    void LimpiarBusqueda()
    {
        lblListadoCred.Visible = false;
        ResetGridView(grdCreditos);

        ResetGridView(GridView1);

        txtFiltro.Text = null;
    }

    void LimpiarCampos()
    {
        txtCodSocio.Text = null;
        txtNombreSocio.Text = null;
        txtNoCredito.Text = null;
        txtTipoCredito.Text = null;
        txtMonto.Text = null;
        txtObservaciones.Text = null;
        txtPrecioCompraVenta.Text = null;
        txtOtro.Text = null;
        btnEnviarSolicitud.Enabled = true;
    }

    void ResetGridView(GridView grd)
    {
        grd.DataSource = null;
        grd.DataBind();
    }

    void PaintRowGrid(GridView grd, int rowNum)
    {
        for (int i = 0; i < grd.Rows.Count; i++)
            grd.Rows[i].BackColor = System.Drawing.Color.White;

        grd.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;
    }

    private void GrabarSolicitud(out string sMensaje, out string sEtiqueta)
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUser = (objUsario)Session["usuarios"];

            bool grabar = (new clsSolicitudHipotecas(objGen)).GrabarSolicitudHipoteca(txtNoCredito.Text,
                ddlTipoMinuta.SelectedValue, objUser.SCodigoEmp, objUser.SCodigoUser, objUser.SCodSuc, objUser.SNombreMaquina,
                txtOtro.Text, txtObservaciones.Text, txtPrecioCompraVenta.Text, out sPVError, out sError);

            if(grabar && sError.Length == 0)
            {
                if(sPVError.Length == 0)
                {
                    btnEnviarSolicitud.Enabled = false;
                    sMensaje = "SOLICITUD GRABADA EXITOSAMENTE";
                    sEtiqueta = "";
                }
                else
                {
                    sMensaje = sPVError;
                    sEtiqueta = "MENSAJE_BD: GRABAR SOLICITUD HIPOTECA";
                }
            }
            else
            {
                sMensaje = sError;
                sEtiqueta = "ERROR: GRABAR SOLICITUD HIPOTECA";
            }
        }
        catch(Exception ex)
        {
            sMensaje = ex + "";
            sEtiqueta = "EXCEPCION: GRABAR SOLICITUD HIPOTECA";
        }
    }

    protected void btnEnviarSolicitud_Click(object sender, EventArgs e)
    {
        string sMensaje, sEtiqueta;
        if(ValidarFormulario(out sMensaje, out sEtiqueta))
        {
            GrabarSolicitud(out sMensaje, out sEtiqueta);
        }    
        
        OKMessageBox1.ShowMessage(sMensaje, sEtiqueta);
    }

    bool ValidarFormulario(out string sMensaje, out string sEtiqueta)
    {
        sMensaje = ""; sEtiqueta = "Validacion Formulario";

        // Validar Cabecera
        if(
               txtCodSocio.Text.Length == 0
            || txtNombreSocio.Text.Length == 0
            || txtNoCredito.Text.Length == 0
            || txtTipoCredito.Text.Length == 0
            || txtMonto.Text.Length == 0
            )
        {
            sMensaje = "Debe seleccionar un socio y un credito.";
            return false;
        }

        // Otro tipo de minuta
        if(ddlTipoMinuta.SelectedValue == "32" && txtOtro.Text.Trim().Length == 0)
        {
            sMensaje = "Debe especificar el tipo de minuta";
            return false;
        }

        // Compraventa
        if((ddlTipoMinuta.SelectedValue == "30" || ddlTipoMinuta.SelectedValue == "31") && txtPrecioCompraVenta.Text.Trim().Length == 0)
        {
            sMensaje = "Debe ingresar el Precio Compraventa";
            return false;
        }
        if ((ddlTipoMinuta.SelectedValue == "30" || ddlTipoMinuta.SelectedValue == "31") && !ValidarMayorCero(txtPrecioCompraVenta.Text))
        {
            sMensaje = "El precio de compraventa debe ser mayor a cero";
            return false;
        }

        if (txtObservaciones.Text.Trim().Length == 0)
        {
            sMensaje = "Debe ingresar unas observaciones.";
            return false;
        }

        return true;
    }

    private bool ValidarMayorCero(string sNumero)
    {
        try
        {
            decimal n = Convert.ToDecimal(sNumero);
            return n > 0;
        }
        catch
        {
            return false;
        }
    }

    protected void btnDigitalizar_Click(object sender, EventArgs e)
    {
        const string sCodigoOpcion = "GEST_HIPOTECAS";
        const string sSubCodigo = "SOLI_HIPOTECAS";
        if (txtCodSocio.Text.Length != 0 || txtNombreSocio.Text.Length != 0)
        {
            string sActiva = "A", sElimina = "S";
            if (txtNoCredito.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se puede cargar la documentación porque no existe el código del Crédito.");
                return;
            }

            // Estado del credito
            /*if (cmbEstado.SelectedValue == "N")//cmbEstado.SelectedValue == "L" || 
                sActiva = "I";
            else
                sActiva = "A";


            if (cmbEstado.SelectedValue == "L" || cmbEstado.SelectedValue == "A" || cmbEstado.SelectedValue == "C")
                sElimina = "N"; //--S = Puede Eliminar los documentos N = No puede eliminar
            else
                sElimina = "S";*/

            IframeDOCUFIN.Attributes["src"] = "../Documentologia/Documentacion.aspx?CODIGO=" + sCodigoOpcion + "&SUBCODIGO=" + sSubCodigo + "&CODIGO_SOCIO=" + txtCodSocio.Text + "&NUMERO_OPERACION=" + txtNoCredito.Text + "&ACTIVA=" + sActiva + "&CODIGO_ALTERNO=" + "0" + "&ELIMINA=" + sElimina + "&CODIGO_GRUPO=" + ddlTipoMinuta.SelectedValue;
            ModalPopupExtender_DOCUFIN.Show();
        }
        else
        {
            OKMessageBox1.ShowMessage("No se puede cargar la documentación porque no existe el código del socio.");
        }
    }

    protected void btnLimpiar_Click(object sender, EventArgs e)
    {
        LimpiarCampos();
    }
    
}