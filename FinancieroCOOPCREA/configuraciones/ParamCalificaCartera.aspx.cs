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
            ListarGrupos();
            ListarParametrosCartera();

            lblCodigoOpcion.Text = "H16_PARAM_CALI_CARTERA";
            lblDescripcionOpcion.Text = "Parámetros para Calificación de Cartera";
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
                ddlCodGrupo0.DataSource = dt.Tables[0];
                ddlCodGrupo0.DataTextField = "descripcion_grupo";
                ddlCodGrupo0.DataValueField = "codigo_grupo";
                ddlCodGrupo0.DataBind();
                ddlCodGrupo_SelectedIndexChanged(null, null);
                txtCodGrupo0.Text = ddlCodGrupo0.SelectedValue;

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

    void ListarParametrosCartera()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        try
        {            
            DataSet dt = (new clsConfTransacciones(objGen)).ListarParamCartera(objUse.SCodigoEmp, out sError);

            if (sError.Length == 0)
            {
                grdParamCalCartera.DataSource = dt.Tables[0];
                grdParamCalCartera.DataBind();
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : LISTAR Parametros Cartera");
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex, "Exception : LISTAR Parametros Cartera");

        }
    }
    void GrabarEliminarCartera()
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        try
        {

            bool r = (new clsConfTransacciones(objGen)).GrabarEliminarCartera(objUse.SCodigoEmp, objUse.SCodigoUser, txtCodGrupo0.Text, txtCalificacion.Text, txtDiaMinimo.Text, txtDiaMaximo.Text,
                txtPorcMinimo.Text, txtPorcMaximo.Text, lblSolicitud.Text, out sPVError, out sError);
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
                            ListarParametrosCartera();
                        }
                        else
                        {
                            Auditoria(lblCodigoOpcion.Text, lblDescripcionOpcion.Text, "ELIMINAR");
                            OKMessageBox1.ShowMessage("Se Elimino Exitosamente...");
                            ListarParametrosCartera();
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
            OKMessageBox1.ShowMessage("" + ex, "Exception : GRABAR/ELIMINAR PARAMETRO CALIFICACION CARTERA");
        }
    }
    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        lblSolicitud.Text = "ELIMINAR";
        GrabarEliminarCartera();
        Response.Redirect("ParamCalificaCartera.aspx");
    }

    void omb_NO1ButtonPressed(object sender, EventArgs args)
    {
        ibNuevo_Click(null, null);
    }

    protected void ibNuevo_Click(object sender, ImageClickEventArgs e)
    {
        Response.Redirect("ParamCalificaCartera.aspx");
    }
    
    protected void ibGuarda_Click(object sender, ImageClickEventArgs e)
    {
        lblSolicitud.Text = "GRABAR";
        GrabarEliminarCartera();
        ////limpiarCamposCabecera();
        //ListaProcesosContables(txtCodMoneda.Text);
    }        

    protected void grdRelacionCartera_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdParamCalCartera.Rows.Count; i++)
                    grdParamCalCartera.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdParamCalCartera.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                txtCalificacion.Enabled = false;

                txtCalificacion.Text = ((Label)grdParamCalCartera.Rows[rowNum].FindControl("lblCalificacionGRD")).Text;
                txtDiaMinimo.Text = ((Label)grdParamCalCartera.Rows[rowNum].FindControl("lblDiasMinGRD")).Text;
                txtDiaMaximo.Text = ((Label)grdParamCalCartera.Rows[rowNum].FindControl("lblDiaMaxGRD")).Text;
                txtPorcMinimo.Text = ((Label)grdParamCalCartera.Rows[rowNum].FindControl("lblPorcMinGRD")).Text;
                txtPorcMaximo.Text = ((Label)grdParamCalCartera.Rows[rowNum].FindControl("lblPorcMaxGRD")).Text;
                txtCodGrupo0.Text = ((Label)grdParamCalCartera.Rows[rowNum].FindControl("lblCodGrupoGRD")).Text;               
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage("" + ex, "Exception : SELECCIONAR RELACION CARTERA");
            }
        }
        else if (e.CommandName == "Eliminar")
        {
            try
            {
                for (int i = 0; i < grdParamCalCartera.Rows.Count; i++)
                    grdParamCalCartera.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdParamCalCartera.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                txtCalificacion.Enabled = false;

                txtCalificacion.Text = ((Label)grdParamCalCartera.Rows[rowNum].FindControl("lblCalificacionGRD")).Text;
                txtDiaMinimo.Text = ((Label)grdParamCalCartera.Rows[rowNum].FindControl("lblDiasMinGRD")).Text;
                txtDiaMaximo.Text = ((Label)grdParamCalCartera.Rows[rowNum].FindControl("lblDiaMaxGRD")).Text;
                txtPorcMinimo.Text = ((Label)grdParamCalCartera.Rows[rowNum].FindControl("lblPorcMinGRD")).Text;
                txtPorcMaximo.Text = ((Label)grdParamCalCartera.Rows[rowNum].FindControl("lblPorcMaxGRD")).Text;
                txtCodGrupo0.Text = ((Label)grdParamCalCartera.Rows[rowNum].FindControl("lblCodGrupoGRD")).Text;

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
        txtCodGrupo0.Text = ddlCodGrupo0.SelectedValue;
    }

    protected void ImageButton2_Click(object sender, ImageClickEventArgs e)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        string grupo = txtFiltroGrupo.Text;
        int result = 0;

        if (grupo != "" && grupo != null)
        {
            if(int.TryParse(grupo, out result))
            {
                decimal cod_grupo = Convert.ToDecimal(grupo);

                DataSet ds = (new clsConfTransacciones(objGen)).BuscarParamCartera(cod_grupo, objUse.SCodigoEmp, out sError);

                grdParamCalCartera.DataSource = ds.Tables[0];
                grdParamCalCartera.DataBind();

                lblMensaje.ForeColor = System.Drawing.Color.Green;
                lblMensaje.Text = ds.Tables[0].Rows.Count.ToString() + " registro(s) encontrado(s)";
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Lo Sentimos, Hemos Encontrado un Error..." + sError);            
        }        
    }

    protected void ddlFiltroGrupo_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtFiltroGrupo.Text = ddlFiltroGrupo.SelectedValue;
    }

}