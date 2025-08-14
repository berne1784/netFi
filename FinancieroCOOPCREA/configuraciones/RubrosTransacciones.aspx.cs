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

public partial class configuraciones_RubrosTransacciones : System.Web.UI.Page
{
    string sError, sPVError;
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);
        if (!IsPostBack)
        {
            CargarMoneda();
            ListProductos();
            ListaProdTransa();

            lblCodigoOpcion.Text = "G6_B38";
            lblDescripcionOpcion.Text = "Definición de Rubros para Transacciones";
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

                btnGuardar.Enabled = true;
                btnNuevo.Enabled = true;
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : CARGAR MONEDA");

                btnGuardar.Enabled = false;
                btnNuevo.Enabled = false;
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : CARGAR MONEDA");
            btnGuardar.Enabled = false;
            btnNuevo.Enabled = false;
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

                        btnGuardar.Enabled = true;
                        btnNuevo.Enabled = true;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sError, "ERROR : CARGAR PRODUCTOS");

                        btnGuardar.Enabled = false;
                        btnNuevo.Enabled = false;
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPv_Error, "MENSAJE BD : CARGAR PRODUCTOS");

                    btnGuardar.Enabled = false;
                    btnNuevo.Enabled = false;
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Verificar el Código de la Moneda...");

                btnGuardar.Enabled = false;
                btnNuevo.Enabled = false;
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : CARGAR PRODUCTOS");

            btnGuardar.Enabled = false;
            btnNuevo.Enabled = false;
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

                        btnGuardar.Enabled = true;
                        btnNuevo.Enabled = true;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sError, "ERROR : CARGAR TRANSACCIONES");

                        btnGuardar.Enabled = false;
                        btnNuevo.Enabled = false;
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPVError, "MENSAJE BD : CARGAR TRANSACCIONES");

                    btnGuardar.Enabled = false;
                    btnNuevo.Enabled = false;
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Verificar el Código de la Moneda y el Producto...");

                btnGuardar.Enabled = false;
                btnNuevo.Enabled = false;
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : LISTAR TRANSACCIONES");

            btnGuardar.Enabled = false;
            btnNuevo.Enabled = false;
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

                            btnGuardar.Enabled = true;
                            btnNuevo.Enabled = true;
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sError, "ERROR : LISTAR CONCEPTOS");
                            grdConcepto.Visible = false;

                            btnGuardar.Enabled = false;
                            btnNuevo.Enabled = false;
                        }
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage("Verficar el Código de la Transacción...");

                        btnGuardar.Enabled = false;
                        btnNuevo.Enabled = false;
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage("Vaerifivar el Código del Producto...");
                    btnGuardar.Enabled = false;
                    btnNuevo.Enabled = false;
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Verificar el Código de la Moneda...");

                btnGuardar.Enabled = false;
                btnNuevo.Enabled = false;
            }

        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : LISTAR CONCEPTOS");

            btnGuardar.Enabled = false;
            btnNuevo.Enabled = false;
        }
    }

    void ListaRubrosTransa()
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt = (new clsConfTransacciones(objGen)).ListaRubTransa(((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue,
                                                                            lblCodProducto.Text, lblCodTransa.Text, lblCodConcepto.Text, out sError);
            if (sError.Length == 0)
            {
                grdRubrosTransa.DataSource = dt.Tables[0];
                grdRubrosTransa.DataBind();
                grdRubrosTransa.Visible = true;

                btnGuardar.Enabled = true;
                btnNuevo.Enabled = true;                
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : LISTAR RUBROS TRANSACCIONES");
                grdRubrosTransa.Visible = false;

                btnGuardar.Enabled = false;
                btnNuevo.Enabled = false;                
            }

        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : LISTAR RUBROS TRANSACCIONES");

            btnGuardar.Enabled = false;
            btnNuevo.Enabled = false;
        }
    }

    void ListaProdTransa()
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = (new clsProductosColocaciones(objGen)).ListaProdTransa(((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue.ToString(), out sError);
            if (sError.Length == 0)
            {
                ddlProducto.DataValueField = "CODIGO_PRODUCTO";
                ddlProducto.DataTextField = "producto";

                ddlProducto.DataSource = ds.Tables[0];
                ddlProducto.DataBind();

                ddlProducto_SelectedIndexChanged(null, null);

                btnGuardar.Enabled = true;
                btnNuevo.Enabled = true;
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : LISTA DE PRODUCTOS TRANSA.");

                btnGuardar.Enabled = false;
                btnNuevo.Enabled = false;
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : LISTA DE PROCUTOS TRANSA.");

            btnGuardar.Enabled = false;
            btnNuevo.Enabled = false;
        }
    }

    void ListaTransacciones()
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = (new clsProductosColocaciones(objGen)).ListaTransacciones(((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue.ToString(), txtCodProdTransa.Text, out sError);
            if (sError.Length == 0)
            {
                ddlTransacciones.DataValueField = "codigo_transaccion";
                ddlTransacciones.DataTextField = "descripcion";

                ddlTransacciones.DataSource = ds.Tables[0];
                ddlTransacciones.DataBind();

                ddlTransacciones_SelectedIndexChanged(null, null);

                btnGuardar.Enabled = true;
                btnNuevo.Enabled = true;
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : LISTAR TRANSACCIONES");

                btnGuardar.Enabled = false;
                btnNuevo.Enabled = false;
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exeption : LISTAR TRANSACCIONES");

            btnGuardar.Enabled = false;
            btnNuevo.Enabled = false;
        }
    }

    void ListaConceptos()
    {
        try
        {
            if (txtCodProdTransa.Text.Length != 0 && txtCodTransa.Text.Length != 0)
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                DataSet ds = (new clsProductosColocaciones(objGen)).ListaConceptos(((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue.ToString(), txtCodProdTransa.Text, txtCodTransa.Text, "", "0", out sError);
                if (sError.Length == 0)
                {
                    ddlConceptos.DataValueField = "codigo_concepto";
                    ddlConceptos.DataTextField = "descripcion";

                    ddlConceptos.DataSource = ds.Tables[0];
                    ddlConceptos.DataBind();

                    ddlConceptos_SelectedIndexChanged(null, null);

                    btnGuardar.Enabled = true;
                    btnNuevo.Enabled = true;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : LISTAR CONCEPTOS");

                    btnGuardar.Enabled = false;
                    btnNuevo.Enabled = false;
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Verificar el Código de Producto y Transacción...");

                btnGuardar.Enabled = false;
                btnNuevo.Enabled = false;
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : LISTAR CONCEPTOS");

            btnGuardar.Enabled = false;
            btnNuevo.Enabled = false;
        }
    }

    void Guardar()
    {
        try
        {
            if (ddlMoneda.SelectedValue.Length != 0)
            {
                if (lblCodProducto.Text.Length != 0)
                {
                    if (lblCodTransa.Text.Length != 0)
                    {
                        if (lblCodConcepto.Text.Length != 0)
                        {
                            if (txtDescRubro.Text.Length != 0 && txtValRubro.Text.Length != 0 && ddlValPorc.SelectedValue.Length != 0 &&
                                txtCodProdTransa.Text.Length != 0 && txtCodTransa.Text.Length != 0 && txtCodConcepto.Text.Length != 0 && ddlTipoIngEgre.SelectedValue.Length != 0 &&
                                ddlSocioConta.SelectedValue.Length != 0)
                            {
                                string CodRubro;
                                objGeneral objGen = (objGeneral)Session["servidor"];
                                if ((new clsConfTransacciones(objGen)).GrabarRubrosTransa(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, ddlMoneda.SelectedValue, lblCodProducto.Text,
                                                                                          lblCodTransa.Text, lblCodConcepto.Text, lblCodRubro.Text, txtDescRubro.Text,txtValRubro.Text, ddlValPorc.SelectedValue,
                                                                                          ddlTipoIngEgre.SelectedValue, ddlSocioConta.SelectedValue, "N", txtCodProdTransa.Text,
                                                                                          txtCodTransa.Text, txtCodConcepto.Text, lblSolicitud.Text, out CodRubro, out sPVError, out sError))
                                {
                                    if (sPVError.Length == 0)
                                    {
                                        if (lblSolicitud.Text == "GRABAR")
                                        {
                                            Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "GRABAR");
                                            OKMessageBox1.ShowMessage("Datos guardados Satisfactoriamente...");
                                            lblCodRubro.Text = CodRubro;
                                            ListaRubrosTransa();
                                        }
                                        else
                                        {
                                            Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "ELIMINAR");
                                            OKMessageBox1.ShowMessage("Registro Eliminado Satisfactoriamente...");
                                            ListaRubrosTransa();
                                            btnNuevo_Click(null, null);
                                        }
                                    }
                                    else
                                    {
                                        OKMessageBox1.ShowMessage(sPVError, "MENSAJE BD : GUARDAR RUBROS TRANSACCIONES");
                                    }
                                }
                                else
                                {
                                    OKMessageBox1.ShowMessage(sError, "ERROR : GUARDAR RUBROS TRANSACCIONES");
                                }
                            }
                            else
                            {
                                OKMessageBox1.ShowMessage("Tiene que Completar los Datos...");
                            }
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage("Verificar el Código de Concepto...");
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
            OKMessageBox1.ShowMessage("" + ex, "Exception : GUARDAR RUBROS TRANSACCCIONES");
        }
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        lblSolicitud.Text = null;
        lblSolicitud.Text = "ELIMINAR";
        Guardar();
    }

    void omb_NO1ButtonPressed(object sender, EventArgs args)
    {
        btnNuevo_Click(null, null);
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

            grdRubrosTransa.DataSource = null;
            grdRubrosTransa.DataBind();

            btnNuevo_Click(null, null);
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

            grdRubrosTransa.DataSource = null;
            grdRubrosTransa.DataBind();

            btnNuevo_Click(null, null);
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
            ListaRubrosTransa();

            btnNuevo_Click(null, null);
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : SELECCIONAR CONCEPTOS");
        }
    }

    protected void grdRubrosTransa_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdRubrosTransa.Rows.Count; i++)
                    grdRubrosTransa.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdRubrosTransa.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblCodRubro.Text = ((Label)grdRubrosTransa.Rows[rowNum].FindControl("lblCodRubroGRDRUBTRANSA")).Text;
                txtDescRubro.Text = ((Label)grdRubrosTransa.Rows[rowNum].FindControl("lblDesRubroGRDRUBTRANSA")).Text;
                txtValRubro.Text = ((Label)grdRubrosTransa.Rows[rowNum].FindControl("lblValorRubroGRDRUBTRANSA")).Text;
                ddlValPorc.SelectedValue = ((Label)grdRubrosTransa.Rows[rowNum].FindControl("lblValPorRubroGRDRUBTRANSA")).Text;
                ddlProducto.SelectedValue = ((Label)grdRubrosTransa.Rows[rowNum].FindControl("lblCodigoProdRubroGRDRUBTRANSA")).Text;
                ddlProducto_SelectedIndexChanged(null, null);
                ddlTransacciones.SelectedValue = ((Label)grdRubrosTransa.Rows[rowNum].FindControl("lblCodTransaRubroGRDRUBTRANSA")).Text;
                ddlTransacciones_SelectedIndexChanged(null, null);
                ddlConceptos.SelectedValue = ((Label)grdRubrosTransa.Rows[rowNum].FindControl("lblCodConcepTransaRubroGRDRUBTRANSA")).Text;
                ddlConceptos_SelectedIndexChanged(null, null);
                ddlTipoIngEgre.SelectedValue = ((Label)grdRubrosTransa.Rows[rowNum].FindControl("lblTipIngreRubroGRDRUBTRANSA")).Text;
                ddlSocioConta.SelectedValue = ((Label)grdRubrosTransa.Rows[rowNum].FindControl("lblCliContRubroGRDRUBTRANSA")).Text;
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : SELECCIONAR RUBROS");
            }
        }

        if (e.CommandName == "eliminar")
        {
            try
            {
                for (int i = 0; i < grdRubrosTransa.Rows.Count; i++)
                    grdRubrosTransa.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdRubrosTransa.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblCodRubro.Text = ((Label)grdRubrosTransa.Rows[rowNum].FindControl("lblCodRubroGRDRUBTRANSA")).Text;
                txtDescRubro.Text = ((Label)grdRubrosTransa.Rows[rowNum].FindControl("lblDesRubroGRDRUBTRANSA")).Text;
                lblCodProducto.Text = ((Label)grdRubrosTransa.Rows[rowNum].FindControl("lblCodProdRubroGRDRUBTRANSA")).Text;
                lblCodTransa.Text = ((Label)grdRubrosTransa.Rows[rowNum].FindControl("lblCodTransaGRDRUBTRANSA")).Text;
                lblCodConcepto.Text = ((Label)grdRubrosTransa.Rows[rowNum].FindControl("lblCodConceptoRubroGRDRUBTRANSA")).Text;
                txtValRubro.Text = ((Label)grdRubrosTransa.Rows[rowNum].FindControl("lblValorRubroGRDRUBTRANSA")).Text;
                ddlValPorc.SelectedValue = ((Label)grdRubrosTransa.Rows[rowNum].FindControl("lblValPorRubroGRDRUBTRANSA")).Text;
                ddlProducto.SelectedValue = ((Label)grdRubrosTransa.Rows[rowNum].FindControl("lblCodigoProdRubroGRDRUBTRANSA")).Text;
                ddlProducto_SelectedIndexChanged(null, null);
                ddlTransacciones.SelectedValue = ((Label)grdRubrosTransa.Rows[rowNum].FindControl("lblCodTransaRubroGRDRUBTRANSA")).Text;
                ddlTransacciones_SelectedIndexChanged(null, null);
                ddlConceptos.SelectedValue = ((Label)grdRubrosTransa.Rows[rowNum].FindControl("lblCodConcepTransaRubroGRDRUBTRANSA")).Text;
                ddlConceptos_SelectedIndexChanged(null, null);
                ddlTipoIngEgre.SelectedValue = ((Label)grdRubrosTransa.Rows[rowNum].FindControl("lblTipIngreRubroGRDRUBTRANSA")).Text;
                ddlSocioConta.SelectedValue = ((Label)grdRubrosTransa.Rows[rowNum].FindControl("lblCliContRubroGRDRUBTRANSA")).Text;

                SINOMessageBox1.ShowMessage("¿Esta seguro de Eliminar el Rubro Seleccionado?");
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : SELECT. ELIMINAR RUBROS");
            }
        }
    }

    protected void ddlProducto_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodProdTransa.Text = ddlProducto.SelectedValue;
        ListaTransacciones();
    }
    protected void ddlTransacciones_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodTransa.Text = ddlTransacciones.SelectedValue;
        ListaConceptos();
    }
    protected void ddlConceptos_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodConcepto.Text = ddlConceptos.SelectedValue;
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        lblCodRubro.Text = null;
        txtDescRubro.Text = null;
        txtValRubro.Text = null;
        ddlValPorc.SelectedIndex = 0;
        ddlProducto.SelectedIndex = 0;
        ddlProducto_SelectedIndexChanged(null, null);
        ddlTransacciones.SelectedIndex = 0;
        ddlTransacciones_SelectedIndexChanged(null, null);
        ddlConceptos.SelectedIndex = 0;
        ddlConceptos_SelectedIndexChanged(null, null);
        ddlTipoIngEgre.SelectedIndex = 0;
        ddlSocioConta.SelectedIndex = 0;
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        lblSolicitud.Text = null;
        lblSolicitud.Text = "GRABAR";
        Guardar();
    }
}