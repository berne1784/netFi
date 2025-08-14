using CapaDatosObjetos;
using CapaDeDatosCredito;
using CapaDeValidacion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Credito_ControlHipotecas : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "CONTROL_HIPOTECAS";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;
            DataSet ds;
            rblTpoConsulta_SelectedIndexChanged(null, null);

            ListaConsultas("V", out ds, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ddlConulta.DataValueField = "CODIGO_ESTADO";
                ddlConulta.DataTextField = "DESCRIP_ESTADO";

                ddlConulta.DataSource = ds.Tables[0];
                ddlConulta.DataBind();
            }
            else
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

            ListaConsultas("C", out ds, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ddlEstadoDetalle.DataValueField = "CODIGO_ESTADO";
                ddlEstadoDetalle.DataTextField = "DESCRIP_ESTADO";

                ddlEstadoDetalle.DataSource = ds.Tables[0];
                ddlEstadoDetalle.DataBind();
            }
            else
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

    public void ListaConsultas(string sTipo,out DataSet ds,out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        ds = null;
        try
        {
            ds = (new clsSolicitudCredito((objGeneral)Session["servidor"])).EstadoUbicaDoc("1",((objUsario)Session["usuarios"]).SCodigoUser, sTipo, out sError);
            if (sError.Length != 0)
            {
                sEtiqueta = "ERROR : ESTADOS HIPOTECAS";
                sMensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : ESTADOS HIPOTECAS";
            sMensajeError = "" + ex;
        }
    }


    void ListaHipotecas()
    {
        string sPV_Error;
        try
        {
            DataSet dt = (new clsSolicitudCredito((objGeneral)Session["servidor"])).ListaHipotecas(((objUsario)Session["usuarios"]).SCodigoEmp, ddlConulta.SelectedValue,rblTpoConsulta.SelectedValue,
                                                                                                   txtFechaInicial.Text, txtFechaFinal.Text, txtCodSocioIncial.Text, txtCodSocioFinal.Text,txtNumeroCredito.Text,
                                                                                                   txtApellidos.Text,txtNombres.Text,out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdHipotecas.DataSource = dt.Tables[0];
                    grdHipotecas.DataBind();
                }
                else
                {
                   
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD :  LISTA HIPOTECAS", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD :  LISTA HIPOTECAS");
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
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR :  LISTA HIPOTECAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  LISTA HIPOTECAS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  LISTA HIPOTECAS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  LISTA HIPOTECAS");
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

            dtT.Columns.Add("pn_numero_credito");
            dtT.Columns.Add("pn_codigo_estado");

            for (int i = 0; i < grdHipotecas.Rows.Count; i++)
            {
                if (((CheckBox)grdHipotecas.Rows[i].FindControl("chkSelecciona")).Checked == true)
                {
                    DataRow dw = dtT.NewRow();
                    dw["pn_numero_credito"] = ((Label)grdHipotecas.Rows[i].FindControl("lblNumeroCreditoGRDHIPO")).Text;
                    dw["pn_codigo_estado"] = ((DropDownList)grdHipotecas.Rows[i].FindControl("ddlEstadosGRDHIPO")).SelectedValue;

                    dtT.Rows.Add(dw);
                }
            }
            
            if ((new clsSolicitudCredito((objGeneral)Session["servidor"])).GrabarP_GRABA_ESTADOS_HIPOTECAS(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, dtT, out sPVError, out sMensaje, out sError))
            {
                if (sPVError.Length == 0)
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD :  GUARDAR HIPOTECAS", sMensaje, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD :  GUARDAR HIPOTECAS");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR :  GUARDAR HIPOTECAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  GUARDAR HIPOTECAS");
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
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR :  GUARDAR HIPOTECAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  GUARDAR HIPOTECAS");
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
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  GUARDAR HIPOTECAS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  GUARDAR HIPOTECAS");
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
            {
                grdHipotecas.Rows[i].BackColor = System.Drawing.Color.Yellow;
                //((DropDownList)grdHipotecas.Rows[i].FindControl("ddlEstadosGRDHIPO")).Enabled = true;

            }
            else
            {
                grdHipotecas.Rows[i].BackColor = System.Drawing.Color.White;
                //((DropDownList)grdHipotecas.Rows[i].FindControl("ddlEstadosGRDHIPO")).Enabled = false;
                ((DropDownList)grdHipotecas.Rows[i].FindControl("ddlEstadosGRDHIPO")).SelectedValue = ((Label)grdHipotecas.Rows[i].FindControl("lblCodigoEstadoGRDHIPO")).Text;
            }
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
        ddlEstadoDetalle.SelectedIndex = 0;
        ListaHipotecas();
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        GuardarHipotecas();
    }

    protected void grdHipotecas_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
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
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR :  CARGAR ESTADOS GRID", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  CARGAR ESTADOS GRID");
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

            
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  CARGAR ESTADOS GRID", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  CARGAR ESTADOS GRID");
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

    protected void chkSeleccionarTodos_CheckedChanged(object sender, EventArgs e)
    {
        for (int i = 0; i < grdHipotecas.Rows.Count; i++)
        {
            if (chkSeleccionarTodos.Checked == true)
            {
                grdHipotecas.Rows[i].BackColor = System.Drawing.Color.Yellow;
                ((CheckBox)grdHipotecas.Rows[i].FindControl("chkSelecciona")).Checked = true;
                //((DropDownList)grdHipotecas.Rows[i].FindControl("ddlEstadosGRDHIPO")).Enabled = true;
            }
            else
            {
                grdHipotecas.Rows[i].BackColor = System.Drawing.Color.White;
                ((CheckBox)grdHipotecas.Rows[i].FindControl("chkSelecciona")).Checked = false;
                //((DropDownList)grdHipotecas.Rows[i].FindControl("ddlEstadosGRDHIPO")).Enabled = false;
                ((DropDownList)grdHipotecas.Rows[i].FindControl("ddlEstadosGRDHIPO")).SelectedValue = ((Label)grdHipotecas.Rows[i].FindControl("lblCodigoEstadoGRDHIPO")).Text;
            }
        }
    }

    protected void ddlEstadoDetalle_SelectedIndexChanged(object sender, EventArgs e)
    {
        for (int i = 0; i < grdHipotecas.Rows.Count; i++)
        {

            if (((CheckBox)grdHipotecas.Rows[i].FindControl("chkSelecciona")).Checked == true)
            {
                ((DropDownList)grdHipotecas.Rows[i].FindControl("ddlEstadosGRDHIPO")).SelectedValue = ddlEstadoDetalle.SelectedValue;
            }
        }
    }
}