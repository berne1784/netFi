using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosRiesgos;
using System.Data;
using System.Collections.Specialized;
using System.Diagnostics;
using CapaDeDatosActivosFijos;
using CapaDeValidacion;

public partial class Riesgos_AdmUsuariosRiesgo : System.Web.UI.Page
{
    string Pverror;
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    string sMensaje;
    const string CODIGO_OPCION = "ADM_USUARIOS_RIESGO";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");
        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            txtCodigoTipoCargo.Enabled = false;

            dtDatos.DetalleVinculadosUsrDataTable dtDetalle = new dtDatos.DetalleVinculadosUsrDataTable();
            ViewState.Add("detalle", dtDetalle);
            grdDetalleVinculados.DataSource = dtDetalle;
            grdDetalleVinculados.DataBind();

            try
            {
                objUsario objUse = (objUsario)Session["usuarios"];
                objGeneral objGen = (objGeneral)Session["servidor"];



                DataSet dti = (new clsInformacion(objGen)).CargarDatosSql("select codigo_usuario||'^'||usu_cedula codigo_usuario , usu_apellidos || ' ' || usu_nombres as usuario "
                                                                          + "from sifv_usuarios_sistema "
                                                                          + "where estado='A' "
                                                                          + "and trunc(usu_fecha_expiracion)>trunc(sysdate) "
                                                                          + "order by usuario asc ", out sError);
                if (sError.Length == 0)
                {
                    ddlUsuariosSistema.DataSource = dti.Tables[0];
                    ddlUsuariosSistema.DataTextField = "usuario";
                    ddlUsuariosSistema.DataValueField = "codigo_usuario";
                    ddlUsuariosSistema.DataBind();
                    //ddlUsuariosSistema_SelectedIndexChanged(null, null);

                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            TiposCargos(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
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

    r2d2 r = new r2d2();

    public void TiposCargos(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaPrioridades("13", out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    ddlTipoCargo.DataSource = ds.Tables[0];
                    ddlTipoCargo.DataTextField = "DESCRIPCION_CAMPO";
                    ddlTipoCargo.DataValueField = "CODIGO_CAMPO";
                    ddlTipoCargo.DataBind();

                    ddlTipoCargo_SelectedIndexChanged(null, null);
                }
            }
            else
            {
                sEtiqueta = "ERROR : CARGAR TIPOS CARGOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiqueta = "Exception :  CARGAR TIPOS CARGOS";
            sMensajeError = "Ha ocurrido un error al momento de cargar los tipos de cargo." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Numero Linea: " + linea;
        }
    }
    protected void cmdAgregar_Click(object sender, EventArgs e)
    {
        if (lblGrillaEstado.Text.Equals("MODIFICA"))
        {
            int rowNum = Convert.ToInt32(lblGrilla.Text);
            DataTable dtdetalle = (DataTable)ViewState["detalle"];
            dtdetalle.Rows[rowNum]["codigo_socio"] = txtCodUser.Text;
            dtdetalle.Rows[rowNum]["mcli_numero_id"] = txtCedulaUser.Text;
            dtdetalle.Rows[rowNum]["codigo_usuario"] = "0";
            dtdetalle.Rows[rowNum]["nombre_usuario"] = txtNombUser.Text;

            dtdetalle.Rows[rowNum]["tipo_cargo"] = txtCodigoTipoCargo.Text;
            dtdetalle.Rows[rowNum]["descripcion_cargo"] = ddlTipoCargo.SelectedItem;

            ViewState["detalle"] = dtdetalle;

            grdDetalleVinculados.DataSource = dtdetalle;
            grdDetalleVinculados.DataBind();

            txtCodUser.Text = "";
            txtCedulaUser.Text = "";
            txtCodSocio.Text = "";
            //txtCedulaFamiliarUser.Text = "";
            //txtParentescoUser.Text = "";
            txtNombUser.Text = "";
            lblGrillaEstado.Text = "NUEVO";
            //cmdConsultaVinculados.Visible = false;
        }
        else
        {
            if (txtNombUser.Text.Trim().Length > 0 && txtCedulaUser.Text.Trim().Length > 0 && txtCodSocio.Text.Trim().Length > 0)
            {
                DataTable dtDetalle = (DataTable)ViewState["detalle"];
                int iCot = dtDetalle.Rows.Count + 1;
                dtDetalle.Rows.Add(/*txtCodSocio.Text, */txtCodSocio.Text, txtCedulaUser.Text, txtCodUser.Text, txtNombUser.Text, txtCodigoTipoCargo.Text,ddlTipoCargo.SelectedItem);
                ViewState["detalle"] = dtDetalle;
                grdDetalleVinculados.DataSource = dtDetalle;
                grdDetalleVinculados.DataBind();
                txtCodSocio.Text = "";
                //txtCedulaFamiliarUser.Text = "";
                //txtParentescoUser.Text = "";
                //txtCodigoSocio.Text = "";
                // cmdConsultaVinculados.Visible = false;
                txtCodSocio.Focus();
            }

            else
                OKMessageBox1.ShowMessage("Verificar, Datos Mal Ingresados");
        }

        txtCodSocio.Focus();
    }

    protected void cmdBuscaSocio_Click(object sender, EventArgs e)
    {
        r2d2 rd = new r2d2();
        List<string> L = rd.sith(txtCodigoSocio.Text);
        txtCodigoSocio.Text = L[0].ToString();

        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        DataSet dti;

        dti = (new clsInformacion(objGen)).p_bsolingre_natural(txtCodigoSocio.Text, objUse.SCodigoEmp, out sError);
        txtCodUser.Text = "0";
        txtCodSocio.Text = txtCodigoSocio.Text;
        txtNombUser.Text = dti.Tables[0].Rows[0]["SING_APELLIDO_PAT"].ToString() + " " + dti.Tables[0].Rows[0]["SING_APELLIDO_MAT"].ToString() + " " + dti.Tables[0].Rows[0]["SING_NOMBRES"].ToString();
        txtCedulaUser.Text = dti.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString();
    }


    protected void grdDetalleVinculados_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        grdDetalleVinculados.EditIndex = -1;
        grdDetalleVinculados.DataSource = (DataTable)ViewState["detalle"];
        grdDetalleVinculados.DataBind();
    }

    protected void grdDetalleVinculados_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            //DataTable dtDetalle = (DataTable)ViewState["detalle"];
            lblGrilla.Text = rowNum.ToString();

            lblGrillaEstado.Text = "MODIFICA";
            txtCodUser.Text = ((Label)grdDetalleVinculados.Rows[rowNum].FindControl("lblCodigoUser")).Text; 
            txtCedulaUser.Text = ((Label)grdDetalleVinculados.Rows[rowNum].FindControl("lblCedulaSocio")).Text;
            txtNombUser.Text = ((Label)grdDetalleVinculados.Rows[rowNum].FindControl("lblNombreUser")).Text;
            txtCodSocio.Text = ((Label)grdDetalleVinculados.Rows[rowNum].FindControl("lblCodigoSocio")).Text;
            ddlTipoCargo.SelectedValue = ((Label)grdDetalleVinculados.Rows[rowNum].FindControl("lblCodigoCargoGRD")).Text;
            ddlTipoCargo_SelectedIndexChanged(null, null);
            //txtCedulaFamiliarUser.Text = ((Label)grdDetalleVinculados.Rows[rowNum].FindControl("codigo_usuario")).Text;
            //txtParentescoUser.Text = ((Label)grdDetalleVinculados.Rows[rowNum].FindControl("lblParentesco")).Text;


            //ViewState["detalle"] = dtDetalle;
            // cmdConsultaVinculados.Visible = true;
        }

    }

    protected void grdDetalleVinculados_RowDeleting(object sender, GridViewDeleteEventArgs e)
    {
        int rowNum = e.RowIndex;
        lblCodSocio.Text = ((Label)grdDetalleVinculados.Rows[rowNum].FindControl("lblCodigoSocio")).Text;
        DataTable dtDetalle = (DataTable)ViewState["detalle"];
        dtDetalle.Rows.RemoveAt(rowNum);
        ViewState["detalle"] = dtDetalle;
        grdDetalleVinculados.DataSource = dtDetalle;
        grdDetalleVinculados.DataBind();
        lblGrillaEstado.Text = "";

        string sAccion = "ELIMINAR";
        string sPvError;
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];


        if ((new clsRiesgos((objGeneral)Session["servidor"])).EliminaUsuariosVinculados(sAccion, ((objUsario)Session["usuarios"]).SCodigoUser,lblCodSocio.Text, "", "","0", out sPvError, out sError))
        {
            OKMessageBox1.ShowMessage("Registro Eliminado...");
            CargarVinculados();
        }
        else
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ELIMINAR USUARIOS VINCULADOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ELIMINAR USUARIOS VINCULADOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }

    protected void grdDetalleVinculados_RowEditing(object sender, GridViewEditEventArgs e)
    {
        grdDetalleVinculados.EditIndex = e.NewEditIndex;
        grdDetalleVinculados.DataSource = (DataTable)ViewState["detalle"];
        grdDetalleVinculados.DataBind();
    }

    protected void grdDetalleVinculados_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        DataTable dt = (DataTable)Session["TaskTable"];

        //Update the values.
        GridViewRow row = grdDetalleVinculados.Rows[e.RowIndex];
        dt.Rows[row.DataItemIndex]["cantidad"] = ((TextBox)(row.Cells[2].Controls[0])).Text;
        dt.Rows[row.DataItemIndex]["precio"] = ((TextBox)(row.Cells[4].Controls[0])).Text;
        dt.Rows[row.DataItemIndex]["descuento"] = ((CheckBox)(row.Cells[5].Controls[0])).Checked;

        //Reset the edit index.
        grdDetalleVinculados.EditIndex = -1;

        DataTable dtDetalle = (DataTable)ViewState["detalle"];
    }

    protected void txtCodigoSocio_TextChanged(object sender, EventArgs e)
    {
        cmdBuscaSocio_Click(null, null);
        CargarVinculados();
        txtCodSocio.Focus();

    }

    private void CargarVinculados()
    {
            if (txtCodSocio.Text.Length != 0)
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt1 = (new clsRiesgos(objGen)).ConsultaVinculadosUser("C", txtCodSocio.Text, out Pverror, out sError);
            DataTable dtdetalle = (DataTable)ViewState["detalle"];
            dtdetalle = dt1.Tables[0];
            ViewState["detalle"] = dtdetalle;
            grdDetalleVinculados.DataSource = dtdetalle;
            grdDetalleVinculados.DataBind();
        }
        else
        {
            OKMessageBox1.ShowMessage("No existe datos para busqueda.." + Pverror);
            // cmdConsultaVinculados.Visible = false;
            txtCodSocio.Focus();
        }
    }

    protected void cmdRegistraSocioVinculado_Click(object sender, EventArgs e)
    {
        string sAccion = "GRABAR";
        string sPvError;
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        try
        {
            if ((new clsRiesgos((objGeneral)Session["servidor"])).GuardarUsuariosVinculados(sAccion, ((objUsario)Session["usuarios"]).SCodigoUser, (DataTable)ViewState["detalle"], out sPvError, out sError))
            {
                if (sPvError.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Cargado Exitosamente...");
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR");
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
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void cmdConsultaVinculados_Click(object sender, EventArgs e)
    {
        if (txtCedulaUser.Text.Length != 0)
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt1 = (new clsRiesgos(objGen)).ConsultaVinculadosEmpl("C", txtCedulaUser.Text, out Pverror, out sError);
            DataTable dtdetalle = (DataTable)ViewState["detalle"];
            dtdetalle = dt1.Tables[0];
            ViewState["detalle"] = dtdetalle;
            grdDetalleVinculados.DataSource = dtdetalle;
            grdDetalleVinculados.DataBind();
        }
        else
        {
            OKMessageBox1.ShowMessage("No existe datos para busqueda..");
            //cmdConsultaVinculados.Visible = false;

            txtCodSocio.Focus();
        }
    }




    protected void cmdNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Riesgos/AdmUsuariosRiesgo.aspx");
    }

    protected void ddlUsuariosSistema_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            txtCodUser.Text = ddlUsuariosSistema.SelectedValue;
            txtNombUser.Text = ddlUsuariosSistema.SelectedItem.Text;
            cmdBuscaSocio_Click(null, null);
            CargarVinculados();
            txtCodSocio.Focus();

        }
        catch (Exception ex)
        {
        
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR USUARIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR USUARIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }

    protected void ddlTipoCargo_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoTipoCargo.Text = ddlTipoCargo.SelectedValue;
    }
}