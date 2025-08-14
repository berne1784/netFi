using CapaDatosObjetos;
using CapaDeDatosCredito;
using System;
using System.Data;
using System.Diagnostics;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatosNomina;
using CapaDeValidacion;

public partial class Credito_AutorizacionGarantiasReales : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "CRED_AUTO_GARANT_REALES";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            rblTpoConsulta_SelectedIndexChanged(null, null);

            sDatosTipoHipoteca(out sMensajeError, out sEtiqueta);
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

    public void sDatosTipoHipoteca(out string sMensajeError, out string sEtiqueta)
    {
        sMensajeError = "";
        sEtiqueta = "";

        try
        {
            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).ListarTablasComunes("11", out sError);
            if (sError.Length == 0)
            {
                ddlEstadoDetalle.DataValueField = "CODIGO_CAMPO1";
                ddlEstadoDetalle.DataTextField = "DESCRIPCION_CAMPO";

                ddlEstadoDetalle.DataSource = ds.Tables[0];
                ddlEstadoDetalle.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : ESTADOS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception: ESTADOS";
            sMensajeError = "" + ex + "<br>ERROR : <br>" + sError;
        }
    }


    void ListaHipotecas()
    {
        string sPV_Error;
        try
        {
            DataSet dt = (new clsGarantias((objGeneral)Session["servidor"])).ListaHipotecasAutoriza(((objUsario)Session["usuarios"]).SCodigoEmp, rblTpoConsulta.SelectedValue,
                                                                                                   txtFechaInicial.Text, txtFechaFinal.Text, txtCodSocioIncial.Text, txtCodSocioFinal.Text, txtNumeroCredito.Text,
                                                                                                   txtApellidos.Text, txtNombres.Text, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdHipotecas.DataSource = dt.Tables[0];
                    grdHipotecas.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTA HIPOTECAS", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTA HIPOTECAS");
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
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTA HIPOTECAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTA HIPOTECAS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTA HIPOTECAS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTA HIPOTECAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void GuardarHipotecas()
    {
        string sPVError, sMensaje;
        try
        {
            DataTable dtT = new DataTable();

            dtT.Columns.Add("pn_num_registro");
            dtT.Columns.Add("pn_numero_credito");
            dtT.Columns.Add("pv_num_id");
            dtT.Columns.Add("pv_estado");

            for (int i = 0; i < grdHipotecas.Rows.Count; i++)
            {
                if (((CheckBox)grdHipotecas.Rows[i].FindControl("chkSelecciona")).Checked == true)
                {
                    DataRow dw = dtT.NewRow();
                    dw["pn_num_registro"] = ((Label)grdHipotecas.Rows[i].FindControl("lblNumeroRegistroGRDHIPO")).Text;
                    dw["pn_numero_credito"] = ((Label)grdHipotecas.Rows[i].FindControl("lblNumeroCreditoGRDHIPO")).Text;
                    dw["pv_num_id"] = ((Label)grdHipotecas.Rows[i].FindControl("lblNumIdPropieGRDHIPO")).Text;
                    dw["pv_estado"] = ddlEstadoDetalle.SelectedValue;

                    dtT.Rows.Add(dw);
                }
            }

            if ((new clsGarantias((objGeneral)Session["servidor"])).GuardaGarantiasRealesCalificacion(((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SNombreMaquina, dtT, out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    OKMessageBox1.ShowMessage("La información se guardó exitosamente...");
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR HIPOTECAS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR HIPOTECAS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR HIPOTECAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR HIPOTECAS");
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
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR HIPOTECAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR HIPOTECAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void chkSelecciona_CheckedChanged(object sender, EventArgs e)
    {
        for (int i = 0; i < grdHipotecas.Rows.Count; i++)
        {
            if (((CheckBox)grdHipotecas.Rows[i].FindControl("chkSelecciona")).Checked)
                grdHipotecas.Rows[i].BackColor = System.Drawing.Color.Yellow;
            else
                grdHipotecas.Rows[i].BackColor = System.Drawing.Color.White;
        }
    }

    protected void rblTpoConsulta_SelectedIndexChanged(object sender, EventArgs e)
    {
        pnlFecha.Enabled = false;
        pnlSocios.Enabled = false;
        pnlSocios.Visible = true;
        Image1.Visible = false;
        Image2.Visible = false;
        pnlNumeroCredito.Visible = false;
        pnlDuenoBien.Visible = false;

        txtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

        txtCodSocioIncial.Text = null;
        txtCodSocioFinal.Text = null;
        txtNomSocioIncial.Text = null;
        txtNomSocioFinal.Text = null;
        txtNumeroCredito.Text = null;
        txtNombres.Text = null;
        txtApellidos.Text = null;

        if (rblTpoConsulta.SelectedValue == "F")
        {
            pnlFecha.Enabled = true;
            Image1.Visible = true;
            Image2.Visible = true;
        }

        if (rblTpoConsulta.SelectedValue == "S")
        {
            pnlSocios.Enabled = true;
            pnlSocios.Visible = true;
            pnlNumeroCredito.Visible = false;
            pnlDuenoBien.Visible = false;
        }

        if (rblTpoConsulta.SelectedValue == "N")
        {
            pnlDuenoBien.Visible = false;
            pnlSocios.Visible = false;
            pnlNumeroCredito.Visible = true;
        }

        if (rblTpoConsulta.SelectedValue == "D")
        {
            pnlDuenoBien.Visible = true;
            pnlSocios.Visible = false;
            pnlNumeroCredito.Visible = false;
        }
    }

    protected void btnBuscaSocioInicial_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "BusquedaSociosHipotecas.aspx?codigo=hidCodI&nombre=hidNomI");
        ModalPopupExtender1.OnCancelScript = "CancelarLG()";
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayLG('SI')";
        ModalPopupExtender1.Show();
    }

    protected void btnBuscaSocioFinal_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "BusquedaSociosHipotecas.aspx?codigo=hidCodF&nombre=hidNomF");
        ModalPopupExtender1.OnCancelScript = "CancelarLG()";
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayLG('SF')";
        ModalPopupExtender1.Show();
    }

    protected void grdHipotecas_RowCommand(object sender, GridViewCommandEventArgs e)
    {

    }

    protected void btnProcesar_Click(object sender, EventArgs e)
    {
        chkSeleccionarTodos.Checked = false;
        ListaHipotecas();
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        GuardarHipotecas();
        ListaHipotecas();
    }

    protected void grdHipotecas_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        /*if (e.Row.RowType == DataControlRowType.DataRow)
        {
            try
            {
                DataSet ds = (new clsSolicitudCredito((objGeneral)Session["servidor"])).EstadoUbicaDoc("1", ((objUsario)Session["usuarios"]).SCodigoUser, "C", out sError);
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        DropDownList DropDownList1 = (DropDownList)e.Row.FindControl("ddlEstadosGRDHIPO");
                        DropDownList1.DataSource = ds.Tables[0];
                        DropDownList1.DataTextField = "DESCRIP_ESTADO";
                        DropDownList1.DataValueField = "CODIGO_ESTADO";
                        DropDownList1.DataBind();

                        DropDownList1.SelectedValue = ((Label)e.Row.FindControl("lblCodigoEstadoGRDHIPO")).Text;
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : CARGAR ESTADOS GRID");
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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de cargar los estados en el Grid." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Numero Linea: " + linea + "<br>" +
                                          "Nombre del Archivo: " + fileName + "<br>", "Exception :  CARGAR ESTADOS GRID");
            }
        }*/
    }

    protected void chkSeleccionarTodos_CheckedChanged(object sender, EventArgs e)
    {
        for (int i = 0; i < grdHipotecas.Rows.Count; i++)
        {
            if (chkSeleccionarTodos.Checked == true)
            {
                grdHipotecas.Rows[i].BackColor = System.Drawing.Color.Yellow;
                ((CheckBox)grdHipotecas.Rows[i].FindControl("chkSelecciona")).Checked = true;
            }
            else
            {
                grdHipotecas.Rows[i].BackColor = System.Drawing.Color.White;
                ((CheckBox)grdHipotecas.Rows[i].FindControl("chkSelecciona")).Checked = false;
                ((DropDownList)grdHipotecas.Rows[i].FindControl("ddlEstadosGRDHIPO")).SelectedValue = ((Label)grdHipotecas.Rows[i].FindControl("lblCodigoEstadoGRDHIPO")).Text;
            }
        }
    }
}