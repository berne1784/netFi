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

public partial class ActivosFijos_MantenimientoCargos : System.Web.UI.Page
{
    string sError, sPVError;
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);

        if (!IsPostBack)
        {
            //txtConcepto.Enabled = false;            
            txtCodMoneda.Enabled = false;    
            ListaMonedas();
            CargarProcContables();
            ListarGrupos();
            ListarProcesosCartera(txtCodMoneda.Text);

            lblCodigoOpcion.Text = "H13_RELA_PRO_CONTA_CAR";
            lblDescripcionOpcion.Text = "Relación de Procesos Contables para Cartera";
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
                    txtCodMoneda.Text = ddlMoneda.SelectedValue;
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
        //objUsario objUse = (objUsario)Session["usuarios"];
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
                txtCodGrupo.Text = ddlCodGrupo.SelectedValue;

                ddlFiltroGrupo.DataSource = dt.Tables[0];
                ddlFiltroGrupo.DataTextField = "descripcion_grupo";
                ddlFiltroGrupo.DataValueField = "codigo_grupo";
                ddlFiltroGrupo.DataBind();
                ddlFiltroGrupo_SelectedIndexChanged(null, null);
                txtFiltroGrupo.Text = ddlFiltroGrupo.SelectedValue;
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
    void ListarProcesosCartera(string moneda)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];
        try
        {

                DataSet dt = (new clsConfTransacciones(objGen)).ListarProcesosCartera(txtCodMoneda.Text, out sError);
                if (sError.Length == 0)
                {
                    grdRelacionCartera.DataSource = dt.Tables[0];
                    grdRelacionCartera.DataBind();
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : LISTAR RELACION PROCESOS CARTERA");
                }

        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : LISTAR RELACION PROCESOS CARTERA");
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
                dt = (new clsConfTransacciones(objGen)).ListarDetalleProcesosContables(objUse.SCodigoEmp, txtCodMoneda.Text, lblCodProceso.Text, out sError);
            }

            if (sError.Length == 0)
            {
                //if (sPVError.Length == 0)
                //{
                dtConfiguraciones.detallesProcesosDataTable dtDetalle = new dtConfiguraciones.detallesProcesosDataTable();
                dtDetalle.Merge(dt.Tables[0], true, MissingSchemaAction.Ignore);
                ViewState.Add("detalle", dtDetalle);
                grdDetProCont.DataSource = dtDetalle;
                grdDetProCont.DataBind();



                //}
                //else
                //{
                //    OKMessageBox1.ShowMessage(sPVError);
                //}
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

            bool r = (new clsConfTransacciones(objGen)).GrabarEliminarRelCartera(txtCodRelPadre.Text,((objUsario)Session["usuarios"]).SCodigoUser, txtCodRel.Text, txtDescRelacion.Text, txtDescProceso.Text,
                txtCodProcesoContable.Text, txtCodMoneda.Text, txtCodGrupo.Text, txtCodTransaccion.Text, lblSolicitud.Text, out sPVError, out sError);
            if (r)
            {
                if (sPVError.Length == 0)
                {
                    if (sError.Length == 0)
                    {
                        if (lblSolicitud.Text == "GRABAR")
                        {
                            Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "GRABAR");
                            OKMessageBox1.ShowMessage("Se Grabo Exitosamente...");
                            ListarProcesosCartera(txtCodMoneda.Text);
                        }
                        else
                        {
                            Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "ELIMINAR");
                            OKMessageBox1.ShowMessage("Se Elimino Exitosamente...");
                            ListarProcesosCartera(txtCodMoneda.Text);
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
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : GRABAR/ELIMINAR RELACION PROCESOS CARTERA");
        }
    }

void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        lblSolicitud.Text = "ELIMINAR";
        GrabarEliminarRelacion();
        Response.Redirect("RelacionProcesosCartera.aspx");
    }

    void omb_NO1ButtonPressed(object sender, EventArgs args)
    {
        ibNuevo_Click(null, null);
    }

    protected void ibNuevo_Click(object sender, ImageClickEventArgs e)
    {
        Response.Redirect("RelacionProcesosCartera.aspx");
    }
    
    protected void ibGuarda_Click(object sender, ImageClickEventArgs e)
    {
        lblSolicitud.Text = "GRABAR";
        GrabarEliminarRelacion();
        ////limpiarCamposCabecera();
        //ListaProcesosContables(txtCodMoneda.Text);
    }    

    protected void ddlMoneda_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodMoneda.Text = ddlMoneda.SelectedValue;
        ListarProcesosCartera(txtCodMoneda.Text);
    }

    protected void ddlEstadoConcepto_SelectedIndexChanged(object sender, EventArgs e)
    {
        //txtCodRelPadre.Text = ddlEstadoConcepto.SelectedValue;
    }

    protected void grdRelacionCartera_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdRelacionCartera.Rows.Count; i++)
                    grdRelacionCartera.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdRelacionCartera.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                txtDescRelacion.Text = ((Label)grdRelacionCartera.Rows[rowNum].FindControl("lblDescRelGRD")).Text;
                txtCodRelPadre.Text = ((Label)grdRelacionCartera.Rows[rowNum].FindControl("lblCodRelPadreGRD")).Text;
                txtCodRel.Text = ((Label)grdRelacionCartera.Rows[rowNum].FindControl("lblCodRelGRD")).Text;
                ddlDescProcContable.SelectedValue = ((Label)grdRelacionCartera.Rows[rowNum].FindControl("lblCodProcContGRD")).Text;
                ddlDescProcContable_SelectedIndexChanged(null, null);
                txtDescProceso.Text = ((Label)grdRelacionCartera.Rows[rowNum].FindControl("lblDescProcGRD")).Text;
                txtCodGrupo.Text = ((Label)grdRelacionCartera.Rows[rowNum].FindControl("lblCodGrupoGRD")).Text;
                txtCodTransaccion.Text = ((Label)grdRelacionCartera.Rows[rowNum].FindControl("lblCodTransGRD")).Text;
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : SELECCIONAR RELACION CARTERA");
            }
        }
        else if (e.CommandName == "EliminarCab")
        {
            try
            {
                for (int i = 0; i < grdRelacionCartera.Rows.Count; i++)
                    grdRelacionCartera.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdRelacionCartera.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                txtDescRelacion.Text = ((Label)grdRelacionCartera.Rows[rowNum].FindControl("lblDescRelGRD")).Text;
                txtCodRelPadre.Text = ((Label)grdRelacionCartera.Rows[rowNum].FindControl("lblCodRelPadreGRD")).Text;
                txtCodRel.Text = ((Label)grdRelacionCartera.Rows[rowNum].FindControl("lblCodRelGRD")).Text;
                txtCodProcesoContable.Text = ((Label)grdRelacionCartera.Rows[rowNum].FindControl("lblCodProcContGRD")).Text;
                txtDescProceso.Text = ((Label)grdRelacionCartera.Rows[rowNum].FindControl("lblDescProcGRD")).Text;
                txtCodGrupo.Text = ((Label)grdRelacionCartera.Rows[rowNum].FindControl("lblCodGrupoGRD")).Text;
                txtCodTransaccion.Text = ((Label)grdRelacionCartera.Rows[rowNum].FindControl("lblCodTransGRD")).Text;

                SINOMessageBox1.ShowMessage("Esta Seguro de Eliminar este registro?");

            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : ELIMINAR RELACION CARTERA");
            }
        }
    }

    protected void ddlCodGrupo_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodGrupo.Text = ddlCodGrupo.SelectedValue;
    }

    protected void txtCodGrupo_TextChanged(object sender, EventArgs e)
    {

    }

    protected void ImageButton2_Click(object sender, ImageClickEventArgs e)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        string padre = txtFiltroPadre.Text;
        string relacion = txtFiltroRelacion.Text;
        string grupo = txtFiltroGrupo.Text;
        int result1 = 0;
        int result2 = 0;

        if (padre != "" && padre != null && relacion != "" && relacion != null)
        {
            if(int.TryParse(padre, out result1) && int.TryParse(relacion, out result2))
            {
                decimal cod_padre = Convert.ToDecimal(padre);
                decimal cod_rel = Convert.ToDecimal(relacion);
                decimal cod_grupo = Convert.ToDecimal(grupo);

                DataSet ds = (new clsConfTransacciones(objGen)).BuscarRelCartera(txtCodMoneda.Text, cod_padre, cod_rel, cod_grupo, out sError);

                grdRelacionCartera.DataSource = ds.Tables[0];
                grdRelacionCartera.DataBind();

                lblMensaje.ForeColor = System.Drawing.Color.Green;
                lblMensaje.Text = ds.Tables[0].Rows.Count.ToString() + " registro(s) encontrado(s)";

            }
            else
            {
                OKMessageBox1.ShowMessage("Error: Ingrese Valores Numericos!");
                padre = "";
                relacion = "";
                txtFiltroPadre.Focus();
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Error: Los Campos de Busqueda son Obligatorios...");
            padre = "";
            relacion = "";
            txtFiltroPadre.Focus();
        }        
    }

    protected void ddlFiltroGrupo_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtFiltroGrupo.Text = ddlFiltroGrupo.SelectedValue;
    }
    protected void ddlDescProcContable_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodProcesoContable.Text = ddlDescProcContable.SelectedValue;
        ListarDetalleProcCont();
    }    
}