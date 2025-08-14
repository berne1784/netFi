using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Diagnostics;
using CapaDatosObjetos;
using CapaDeDatosSuministros;
using CapaDeValidacion;

public partial class Suministros_SumDevolucionSuministros : System.Web.UI.Page
{
    string sPV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "SUM_DEV_SUMINISTROS";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            txtFecha.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFecha.Enabled = false;
            rblTipoBusqueda_SelectedIndexChanged(null, null);

            lblNumREGGRD.Text = "0";

            grdDetalleDevolucion.Visible = false;
        }
    }

    public void ListaRecepciones(string sTipoBusqueda, string sSumCodigoRecepcion, string sTipoRecepcion, string sFechaInicial,
                                 string sFechaFinal, out DataSet ds, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        ds = null;

        try
        {
            ds = (new clsSuministros((objGeneral)Session["servidor"])).ListaRecepcionSuministrosDev(sTipoBusqueda, sSumCodigoRecepcion, ((objUsario)Session["usuarios"]).SCodigoUser, sTipoRecepcion, sFechaInicial, sFechaFinal, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : LISTA RECEPCIONES";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA RECEPCIONES";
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

            sEtiqueta = "Exception : LISTA RECEPCIONES";
      
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    public void BuscarSuministrosDev(string sTipoBusqueda, string sCodigoDevolucion, string sFechaInicial, string sFechaFinal,
                                     out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsSuministros((objGeneral)Session["servidor"])).BuscaDevolucionSuministros(sTipoBusqueda, sCodigoDevolucion, ((objUsario)Session["usuarios"]).SCodigoUser, sFechaInicial, sFechaFinal, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    lblCodigoDevlucion.Text = ds.Tables[0].Rows[0]["sum_codigo_devolucion"].ToString();
                    lblEstado.Text = ds.Tables[0].Rows[0]["descripcion_estado"].ToString();
                    lblCodigoRecepcion.Text = ds.Tables[0].Rows[0]["sum_codigo_recepcion"].ToString();
                    txtFecha.Text = ds.Tables[0].Rows[0]["fecha_devolucion"].ToString();
                    txtObservaciones.Text = ds.Tables[0].Rows[0]["observaciones"].ToString();

                    grdDetalleRecepciones.Visible = false;
                    grdDetalleDevolucion.Visible = true;

                    chkDevolverTodo.Enabled = false;
                    pnlBusqueda.Enabled = false;
                    btnGuardar.Enabled = false;

                    grdDetalleDevolucion.DataSource = ds.Tables[1];
                    grdDetalleDevolucion.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : BUSCA DEVOLUCIÓN SUMINISTROS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : BUSCA DEVOLUCIÓN SUMINISTROS";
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

            sEtiqueta = "Exception : BUSCA DEVOLUCIÓN SUMINISTROS";
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    protected void rblTipoBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {
        pnlFechas.Enabled = false;
        TxtFechaInicial.Text = System.DateTime.Now.ToShortDateString();
        txtFechaFinal.Text = System.DateTime.Now.ToShortDateString();
        txtCodigoBusqueda.Text = null;
        txtCodigoBusqueda.Enabled = false;

        if (rblTipoBusqueda.SelectedValue == "FE")
            pnlFechas.Enabled = true;

        if (rblTipoBusqueda.SelectedValue == "COD")
            txtCodigoBusqueda.Enabled = true;
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        DataSet ds = null;

        ListaRecepciones(rblTipoBusqueda.SelectedValue, txtCodigoBusqueda.Text.Length == 0 ? "0" : txtCodigoBusqueda.Text, ddlTipoRecepcion.SelectedValue,
                         TxtFechaInicial.Text, txtFechaFinal.Text, out ds, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            grdListaRecepciones.DataSource = ds.Tables[0];
            grdListaRecepciones.DataBind();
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

    protected void grdListaRecepciones_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                grdListaRecepciones.Rows[int.Parse(lblNumREGGRD.Text)].BackColor = System.Drawing.Color.White;

                int sNumRow = int.Parse(e.CommandArgument.ToString());
                lblNumREGGRD.Text = sNumRow.ToString();
                lblCodigoRecepcion.Text = ((Label)grdListaRecepciones.Rows[sNumRow].FindControl("lblCodigoRecepcionGRD")).Text;

                grdListaRecepciones.Rows[sNumRow].BackColor = System.Drawing.Color.Yellow;

                string sMensajeError, sEtiqueta;
                DataSet ds = null;

                ListaRecepciones("DET", lblCodigoRecepcion.Text, "U", "01/01/1900", "01/01/1900", out ds, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    grdDetalleRecepciones.DataSource = ds.Tables[0];
                    grdDetalleRecepciones.DataBind();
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
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION : SELECCIONAR RECEPCIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR RECEPCIONES");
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

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("SumDevolucionSuministros.aspx");
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sOutPutCodigoSumDevolucion = "";
        try
        {
            if (txtFecha.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe la fecha de la devolución. Verifique la información...");
                return;
            }

            if (lblCodigoRecepcion.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el número de recepción. Por favor seleccionar un recepcion antes guardar los datos...");
                return;
            }

            DataTable dtT = new DataTable();

            dtT.Columns.Add("prod_codigo");
            dtT.Columns.Add("cantidad");

            for (int i = 0; i < grdDetalleRecepciones.Rows.Count; i++)
            {
                if (((TextBox)grdDetalleRecepciones.Rows[i].FindControl("txtCantidadDevDETREGRD")).Text.Length != 0 &&
                    Convert.ToDecimal(((TextBox)grdDetalleRecepciones.Rows[i].FindControl("txtCantidadDevDETREGRD")).Text) > 0)
                {
                    DataRow dw = dtT.NewRow();

                    dw["prod_codigo"] = ((Label)grdDetalleRecepciones.Rows[i].FindControl("lblCodigoRecepcionGRD")).Text;
                    dw["cantidad"] = ((TextBox)grdDetalleRecepciones.Rows[i].FindControl("txtCantidadDevDETREGRD")).Text;

                    dtT.Rows.Add(dw);
                }
            }

            if (dtT.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No existe el detalle de la devolución...");
                return;
            }

            if ((new clsSuministros((objGeneral)Session["servidor"])).GuardarDevolucionSuministro(lblCodigoRecepcion.Text, txtFecha.Text,
                                                                      txtObservaciones.Text, "P", ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                      ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                      ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                      lblCodigoDevlucion.Text, dtT, out sOutPutCodigoSumDevolucion, out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    lblCodigoDevlucion.Text = sOutPutCodigoSumDevolucion;
                    OKMessageBox1.ShowMessage("La devolución de ha guardado exitosamente...");
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

           

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    protected void btnBuscarDev_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "PopupSumBuscaDevolucionSumi.aspx");
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayBR()";
        ModalPopupExtender1.OnCancelScript = "CancelarBR()";
        ModalPopupExtender1.Show();
    }

    protected void btnValidaCantidadDev_Click(object sender, EventArgs e)
    {
        try
        {
            btnGuardar.Enabled = true;

            for (int i = 0; i < grdDetalleRecepciones.Rows.Count; i++)
            {
                if (((TextBox)grdDetalleRecepciones.Rows[i].FindControl("txtCantidadDevDETREGRD")).Text.Length != 0)
                {
                    if (Convert.ToDecimal(((TextBox)grdDetalleRecepciones.Rows[i].FindControl("txtCantidadDevDETREGRD")).Text) > Convert.ToDecimal(((Label)grdDetalleRecepciones.Rows[i].FindControl("lblCantidadDETREGRD")).Text))
                    {
                        btnGuardar.Enabled = false;
                        OKMessageBox1.ShowMessage("La cantidad a devolver es mayor que la cantidad de recepción...");
                        return;
                    }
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

         

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CANTIDAD DEVOLUCION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CANTIDAD DEVOLUCION");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void chkDevolverTodo_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            if (chkDevolverTodo.Checked == true)
            {
                for (int i = 0; i < grdDetalleRecepciones.Rows.Count; i++)
                {
                    ((TextBox)grdDetalleRecepciones.Rows[i].FindControl("txtCantidadDevDETREGRD")).Enabled = false;
                    ((TextBox)grdDetalleRecepciones.Rows[i].FindControl("txtCantidadDevDETREGRD")).Text = ((Label)grdDetalleRecepciones.Rows[i].FindControl("lblCantidadDETREGRD")).Text;
                }
            }
            else
            {
                for (int i = 0; i < grdDetalleRecepciones.Rows.Count; i++)
                {
                    ((TextBox)grdDetalleRecepciones.Rows[i].FindControl("txtCantidadDevDETREGRD")).Enabled = true;
                    ((TextBox)grdDetalleRecepciones.Rows[i].FindControl("txtCantidadDevDETREGRD")).Text = "0";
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

         

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DEVOLVER TODO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DEVOLVER TODO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void txtCodigoDevolucion_TextChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        lblCodigoDevlucion.Text = txtCodigoDevolucion.Text;
        BuscarSuministrosDev("CD", lblCodigoDevlucion.Text, "01/01/1900", "01/01/1900", out sMensajeError, out sEtiqueta);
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