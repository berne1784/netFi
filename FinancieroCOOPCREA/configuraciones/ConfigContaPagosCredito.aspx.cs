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

public partial class configuraciones_MantenimientoPagosCredito : System.Web.UI.Page
{
    string sError, sPVError;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            ListMoneda();
            ListarGruposSegementos();
            ListarEstadoCartera();
            CargarProcContables();

            btnBuscar_Click(null, null);
        }
    }

    void ListMoneda()
    {
        try
        {
            DataSet dt = (new clsSeguridad((objGeneral)Session["servidor"])).ListarMonedas(out sPVError, out sError);
            if (sPVError.Length == 0)
            {
                if (sError.Length == 0)
                {
                    ddlMoneda.DataValueField = "CODIGO_MONEDA";
                    ddlMoneda.DataTextField = "DESCRIPCION_MONEDA";

                    ddlMoneda.DataSource = dt.Tables[0];
                    ddlMoneda.DataBind();

                    ddlMoneda_SelectedIndexChanged(null, null);
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : CARGAR MONEDA");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sPVError, "MENSAJE BD : CARGAR MONEDA");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : CARGAR MONEDA");
        }
    }

    void CargarProcContables()
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt = (new clsConfTransacciones(objGen)).CargarProcesoContables(((objUsario)Session["usuarios"]).SCodigoEmp, ddlMoneda.SelectedValue, out sError);
            if (sError.Length == 0)
            {
                ddlDescProcContable.DataTextField = "DESCRIPCION";
                ddlDescProcContable.DataValueField = "CODIGO_PROC_CONTABLE";
                ddlDescProcContable.DataSource = dt.Tables[0];
                ddlDescProcContable.DataBind();

                ddlDescProcContable_SelectedIndexChanged(null, null);
            }
            else
            {
                OKMessageBox1.ShowMessage("ERROR : CARGAR PROCESOS CONTABLES " + sError);
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("Exception : CARGAR PROCESOS CONTABLES " + ex);
        }

    }

    void ListarDetalleProcCont()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];
        try
        {
            DataSet dt;
            if (txtCodProRecla.Text != "")
            {
                dt = (new clsConfTransacciones(objGen)).ListarDetalleProcesosContables(objUse.SCodigoEmp, txtCodMoneda.Text, txtCodProRecla.Text, out sError);
            }
            else
            {
                dt = (new clsConfTransacciones(objGen)).ListarDetalleProcesosContables(objUse.SCodigoEmp, txtCodMoneda.Text, txtCodProRecla.Text, out sError);
            }

            if (sError.Length == 0)
            {
                dtConfiguraciones.detallesProcesosDataTable dtDetalle = new dtConfiguraciones.detallesProcesosDataTable();
                dtDetalle.Merge(dt.Tables[0], true, MissingSchemaAction.Ignore);
                ViewState.Add("detalle", dtDetalle);
                grdDetProCont.DataSource = dtDetalle;
                grdDetProCont.DataBind();
            }
            else
            {
                OKMessageBox1.ShowMessage("ERROR : LISTAR DETALLE PROCESOS CONTABLES..." + sError);
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("Exception : LISTAR DETALLE PROCESOS CONTABLES " + ex);
        }
    }

    void ListarGruposSegementos()
    {
        try
        {
            DataSet ds = (new clsProductosColocaciones((objGeneral)Session["servidor"])).CargarListaGrupSeg(out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    ddlGrupSegmentos.DataValueField = "CODIGO_GRUPO";
                    ddlGrupSegmentos.DataTextField = "DESCRIPCION_GRUPO";

                    ddlGrupSegmentos.DataSource = ds.Tables[0];
                    ddlGrupSegmentos.DataBind();

                    ddlGrupSegmentos_SelectedIndexChanged(null, null);
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPVError, "MENSAJE BD : LISTAR GRUPOS SEGMENTOS");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : LISTA GRUPOS SEGMENTOS");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : LISTA GRUPOS SEGMENTOS");
        }
    }

    void ListarEstadoCartera()
    {
        try
        {
            DataSet ds = (new clsProductosColocaciones((objGeneral)Session["servidor"])).ListaEstCartera(out sError);
            if (sError.Length == 0)
            {
                ddlEstadoCartera.DataValueField = "CODIGO";
                ddlEstadoCartera.DataTextField = "DESCRIPCION";

                ddlEstadoCartera.DataSource = ds.Tables[0];
                ddlEstadoCartera.DataBind();

                ddlEstadoCartera_SelectedIndexChanged(null, null);
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : LISTA ESTADO CARTERA");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : LISTA ESTADO CARTERA");
        }
    }

    void ListarPagosCredito()
    {
        try
        {
            DataSet ds = (new clsProductosColocaciones((objGeneral)Session["servidor"])).ListaContaPagosCred(txtCodGrupo.Text, txtCodEstCartera.Text, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdPagosCred.DataSource = ds.Tables[0];
                    grdPagosCred.DataBind();
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPVError, "MENSAJE BD : LISTA PAGOS CREDITO");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : LISTA PAGOS CREDITO");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : LISTA PAGOS CREDITO");
        }
    }

    void Actualizar()
    {
        try
        {
            string Mensaje;
            if ((new clsProductosColocaciones((objGeneral)Session["servidor"])).ActualizarPagosCred(((objUsario)Session["usuarios"]).SCodigoUser,txtConcepto.Text, txtCodTransa.Text, txtCuentaConta.Text,
                                                                                                    ddlDebitoCredito.SelectedValue, txtNumLinea.Text, txtCodProRecla.Text,
                                                                                                    txtCodGrupo.Text, txtCodEstCartera.Text, txtCodMoneda.Text,
                                                                                                    lblCodCampo.Text, out Mensaje, out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    Auditoria("H11_CONFIG_CONTA_PAG_CRED", "Configuración Contable para Pagos de Crédito","ACTUALIZAR");
                    OKMessageBox1.ShowMessage(Mensaje);
                    ListarPagosCredito();

                    Seleccionar();
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPVError, "MENSAJE BD : GUARDAR ROLES DEL USUARIO");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : GUARDAR ROLES DEL USUARIO");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : ACTUALIZAR DATOS");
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
            OKMessageBox1.ShowMessage(""+ex,"Exception : AUDITORIA");
        }
    }

    void CargarNomCuenta()
    {
        try
        {
            lblMenCuenta.Text = null;
            lblNomCuenta.Text = null;
            DataSet dt = (new clsConfTransacciones((objGeneral)Session["servidor"])).CargarCuentasNombre(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                               ((objUsario)Session["usuarios"]).SCodSuc, ddlMoneda.SelectedValue, "3",
                                                                                               txtCuentaConta.Text, "", "C", out sError);
            if (dt.Tables[0].Rows.Count != 0)
            {
                if (dt.Tables[0].Rows[0]["cue_descripcion"].ToString().Length != 0)
                {
                    lblNomCuenta.ForeColor = System.Drawing.Color.Green;
                    lblNomCuenta.Text = dt.Tables[0].Rows[0]["cue_descripcion"].ToString();

                    btnActualizar.Enabled = true;
                }
                else
                {
                    lblMenCuenta.ForeColor = System.Drawing.Color.Red;
                    lblMenCuenta.Text = "No Existe Cuenta...";

                    btnActualizar.Enabled = false;
                }
            }
            else
            {
                lblMenCuenta.ForeColor = System.Drawing.Color.Red;
                lblMenCuenta.Text = "No Existe Cuenta...";

                btnActualizar.Enabled = false;
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : CARGAR NOMBRE CUENTA");

            btnActualizar.Enabled = false;
        }
    }

    void Seleccionar()
    {
        for (int i = 0; i < grdPagosCred.Rows.Count; i++)
        {
            if (((Label)grdPagosCred.Rows[i].FindControl("lblCodCampoGRDPAGCRED")).Text == lblCodCampo.Text)
            {
                grdPagosCred.Rows[i].BackColor = System.Drawing.Color.Yellow;
                return;
            }
        }
    }

    protected void ddlMoneda_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodMoneda.Text = ddlMoneda.SelectedValue;
    }
    protected void ddlGrupSegmentos_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodGrupo.Text = ddlGrupSegmentos.SelectedValue;
    }
    protected void ddlEstadoCartera_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodEstCartera.Text = ddlEstadoCartera.SelectedValue;
    }
    
    protected void grdPagosCred_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdPagosCred.Rows.Count; i++)
                    grdPagosCred.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdPagosCred.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                txtConcepto.Text = ((Label)grdPagosCred.Rows[rowNum].FindControl("lblConceptoGRDPAGCRED")).Text;
                txtCodTransa.Text = ((Label)grdPagosCred.Rows[rowNum].FindControl("lblCodTransaGRDPAGCRED")).Text;
                lblCodCampo.Text = ((Label)grdPagosCred.Rows[rowNum].FindControl("lblCodCampoGRDPAGCRED")).Text;
                txtCuentaConta.Text = ((Label)grdPagosCred.Rows[rowNum].FindControl("lblCuentaContaGRDPAGCRED")).Text;
                txtCuentaConta_TextChanged(null, null);
                ddlDebitoCredito.SelectedValue = ((Label)grdPagosCred.Rows[rowNum].FindControl("lblDebCredGRDPAGCRED")).Text;
                txtNumLinea.Text = ((Label)grdPagosCred.Rows[rowNum].FindControl("lblNumLineaGRDPAGCRED")).Text;
                ddlDescProcContable.SelectedValue = ((Label)grdPagosCred.Rows[rowNum].FindControl("lblCodProReclaGRDPAGCRED")).Text;
                ddlDescProcContable_SelectedIndexChanged(null, null);
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex,"Exception : SELECCIONAR");
            }
        }

    }

    protected void cmdCargarCuenta_Click(object sender, EventArgs e)
    {
        CargarNomCuenta();
    }
    protected void btnCargaCuentas_Click(object sender, EventArgs e)
    {

    }
    protected void txtCuentaConta_TextChanged(object sender, EventArgs e)
    {
        cmdCargarCuenta_Click(null, null);
    }
    protected void ddlDescProcContable_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodProRecla.Text = ddlDescProcContable.SelectedValue;
        ListarDetalleProcCont();
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        if (txtCodGrupo.Text.Length != 0)
        {
            if (txtCodEstCartera.Text.Length != 0)
            {
                ListarPagosCredito();
            }
            else
            {
                OKMessageBox1.ShowMessage("Tiene que seleccinar el Estado de la Cartera...");
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Selecciona un Grupo...");
        }
    }

    protected void btnActualizar_Click(object sender, EventArgs e)
    {
        if (lblCodCampo.Text.Length != 0)
        {
            if (txtConcepto.Text.Length != 0 && txtCodTransa.Text.Length != 0 && lblCodCampo.Text.Length != 0 && txtCuentaConta.Text.Length != 0 &&
                ddlDebitoCredito.SelectedValue.Length != 0 && txtNumLinea.Text.Length != 0 && txtCodProRecla.Text.Length != 0)
            {

                Actualizar();

            }
            else
            {
                OKMessageBox1.ShowMessage("Tiene que Completar los Datos para la Actualización...");
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que seleccionar un Registro para la Actualización...");
        }
    }
}