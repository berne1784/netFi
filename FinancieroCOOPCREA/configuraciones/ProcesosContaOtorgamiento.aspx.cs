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

public partial class configuraciones_ProcesosContaOtorgamiento : System.Web.UI.Page
{
    string sError, sPVError;
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);
        if (!IsPostBack)
        {
            ListaMonedas();
            CargarProcContables();
            ListarGrupos();
            ListaProcContablesOtor();

            lblCodigoOpcion.Text = "H14_ASIG_PRO_OTOR_CRED";
            lblDescripcionOpcion.Text = "Asignación de Procesos para Otorgamiento de Creditos";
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

    void ListaMonedas()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];
        try
        {
            DataSet dt = (new clsConfTransacciones(objGen)).CargarDatosMoneda(objUse.SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                ddlMoneda.DataSource = dt.Tables[0];
                ddlMoneda.DataTextField = "descripcion_moneda";
                ddlMoneda.DataValueField = "codigo_moneda";
                ddlMoneda.DataBind();
                ddlMoneda_SelectedIndexChanged(null, null);
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : LISTAR MONEDA");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : LISTAR MONEDA");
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

    void ListarGrupos()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];        
        try
        {
            DataSet dt = (new clsConfTransacciones(objGen)).ListarGrupos(out sPVError, out sError);
            if (sError.Length == 0)
            {
                ddlCodGrupo.DataSource = dt.Tables[0];
                ddlCodGrupo.DataTextField = "descripcion_grupo";
                ddlCodGrupo.DataValueField = "codigo_grupo";
                ddlCodGrupo.DataBind();
                ddlCodGrupo_SelectedIndexChanged(null, null);
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : LISTAR GRUPO");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : LISTAR GRUPO");
        }
    }

    void ListaProcContablesOtor()
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt = (new clsProductosColocaciones(objGen)).ListaProcesosOtor(out sError);
            if (sError.Length == 0)
            {
                grdListaProConOtor.DataSource = dt.Tables[0];
                grdListaProConOtor.DataBind();
            }
            else
            {
                OKMessageBox1.ShowMessage("ERROR : CARGAR PROCESOS CONTABLES OTOR. " + sError);
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("Exception : CARGAR PROCESOS CONTABLES OTOR." + ex);
        }

    }

    void ListarDetalleProcCont()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];
        try
        {
            DataSet dt;
            if (txtCodProcesoContable.Text != "")
            {
                dt = (new clsConfTransacciones(objGen)).ListarDetalleProcesosContables(objUse.SCodigoEmp, txtCodMoneda.Text, txtCodProcesoContable.Text, out sError);
            }
            else
            {
                dt = (new clsConfTransacciones(objGen)).ListarDetalleProcesosContables(objUse.SCodigoEmp, txtCodMoneda.Text, txtCodProcesoContable.Text, out sError);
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

    void GrabarEliminarRelacion()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        try
        {
            if (txtCodMoneda.Text.Length!=0 && txtCodProcesoContable.Text.Length != 0 && txtCodGrupo.Text.Length != 0 && txtObservaciones.Text.Length != 0 && txtCodTransa.Text.Length != 0)
            {
                bool r = (new clsProductosColocaciones(objGen)).GuardarProcOtor(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, txtCodProcesoContable.Text,
                                                                                txtCodGrupo.Text, txtObservaciones.Text, txtCodTransa.Text, lblAccion.Text,
                                                                                out sPVError, out sError);
                if (r)
                {
                    if (sPVError.Length == 0)
                    {
                        if (sError.Length == 0)
                        {
                            if (lblAccion.Text == "GRABAR")
                            {
                                Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "GRABAR");
                                OKMessageBox1.ShowMessage("Se Grabo Exitosamente...");
                                ListaProcContablesOtor();
                                SeleccionarROL();
                            }
                            else
                            {
                                Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "ELIMINAR");
                                OKMessageBox1.ShowMessage("Se Elimino Exitosamente...");
                                ListaProcContablesOtor();
                                omb_NO1ButtonPressed(null, null);
                            }
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sError);
                        }
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sPVError);
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError);
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Tiene que Llenar todos los Campo...");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : GRABAR/ELIMINAR RELACION PROCESOS CARTERA");
        }
    }

    void SeleccionarROL()
    {
        for (int i = 0; i < grdListaProConOtor.Rows.Count; i++)
        {
            if (((Label)grdListaProConOtor.Rows[i].FindControl("lblCodGrupoGRDPROCONOTOR")).Text == txtCodGrupo.Text &&
                ((Label)grdListaProConOtor.Rows[i].FindControl("lblCodProContaGRDPROCONOTOR")).Text == txtCodProcesoContable.Text &&
                ((Label)grdListaProConOtor.Rows[i].FindControl("lblCodTransaGRDPROCONOTOR")).Text == txtCodTransa.Text)
            {
                grdListaProConOtor.Rows[i].BackColor = System.Drawing.Color.Yellow;
                return;
            }
        }
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        lblAccion.Text = null;
        lblAccion.Text = "ELIMINAR";
        GrabarEliminarRelacion();
    }
    void omb_NO1ButtonPressed(object sender, EventArgs args)
    {
        ddlMoneda.SelectedIndex = 0;
        ddlMoneda_SelectedIndexChanged(null, null);

        ddlCodGrupo.SelectedIndex = 0;
        ddlCodGrupo_SelectedIndexChanged(null, null);

        ddlDescProcContable.SelectedIndex = 0;
        ddlDescProcContable_SelectedIndexChanged(null, null);

        txtCodTransa.Text = null;
        txtObservaciones.Text = null;
    }
    protected void imgbtnNuevo_Click(object sender, ImageClickEventArgs e)
    {
        Response.Redirect("~/Configuraciones/ProcesosContaOtorgamiento.aspx");
    }
    protected void imgbtnGrabar_Click(object sender, ImageClickEventArgs e)
    {
        lblAccion.Text = null;
        lblAccion.Text = "GRABAR";
        GrabarEliminarRelacion();
    }
    protected void ddlDescProcContable_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodProcesoContable.Text = ddlDescProcContable.SelectedValue;
        ListarDetalleProcCont();
    }
    protected void ddlCodGrupo_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodGrupo.Text = ddlCodGrupo.SelectedValue;
    }
    protected void ddlMoneda_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodMoneda.Text = ddlMoneda.SelectedValue;
    }
    protected void grdListaProConOtor_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdListaProConOtor.Rows.Count; i++)
                    grdListaProConOtor.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdListaProConOtor.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                ddlCodGrupo.SelectedValue = ((Label)grdListaProConOtor.Rows[rowNum].FindControl("lblCodGrupoGRDPROCONOTOR")).Text;
                ddlCodGrupo_SelectedIndexChanged(null, null);

                ddlDescProcContable.SelectedValue = ((Label)grdListaProConOtor.Rows[rowNum].FindControl("lblCodProContaGRDPROCONOTOR")).Text;
                ddlDescProcContable_SelectedIndexChanged(null, null);

                txtCodTransa.Text = ((Label)grdListaProConOtor.Rows[rowNum].FindControl("lblCodTransaGRDPROCONOTOR")).Text;

                txtObservaciones.Text = ((Label)grdListaProConOtor.Rows[rowNum].FindControl("lblObsGRDPROCONOTOR")).Text;
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : SELECCIONAR PROCESO OTORGAMIENTO");
            }
        }
        if (e.CommandName == "eliminar")
        {
            try
            {
                for (int i = 0; i < grdListaProConOtor.Rows.Count; i++)
                    grdListaProConOtor.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdListaProConOtor.Rows[rowNum].BackColor = System.Drawing.Color.Red;

                ddlCodGrupo.SelectedValue = ((Label)grdListaProConOtor.Rows[rowNum].FindControl("lblCodGrupoGRDPROCONOTOR")).Text;
                ddlCodGrupo_SelectedIndexChanged(null, null);

                ddlDescProcContable.SelectedValue = ((Label)grdListaProConOtor.Rows[rowNum].FindControl("lblCodProContaGRDPROCONOTOR")).Text;
                ddlDescProcContable_SelectedIndexChanged(null, null);

                txtCodTransa.Text = ((Label)grdListaProConOtor.Rows[rowNum].FindControl("lblCodTransaGRDPROCONOTOR")).Text;

                txtObservaciones.Text = ((Label)grdListaProConOtor.Rows[rowNum].FindControl("lblObsGRDPROCONOTOR")).Text;

                SINOMessageBox1.ShowMessage("¿Esta seguro de Eliminar el Registro?");
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : ELIMINAR PROCESO OTORGAMIENTO");
            }
        }
    }
}