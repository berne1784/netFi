using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Diagnostics;
using CapaDeDatosSuministros;
using CapaDatosObjetos;
using CapaDeValidacion;

public partial class Suministros_PopupSumListaSuministros : System.Web.UI.Page
{
    string sPv_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "SUM_DEV_SUMINISTROS";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            rblTipoBusqueda_SelectedIndexChanged(null, null);
            lblNumRegGRD.Text = "0";
        }
    }

    public void BuscarSuministros(string sTipoBusqueda, string sCodigoDescripcion, string sFechaInicial, string sFechaFinal,
                                  out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsSuministros((objGeneral)Session["servidor"])).BuscarSuministros(sTipoBusqueda, sCodigoDescripcion, sFechaInicial, sFechaFinal, out sPv_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPv_Error.Length == 0)
                {
                    grdSuministros.DataSource = ds.Tables[0];
                    grdSuministros.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : BUSCAR SUMINISTROS";
                    sMensajeError = sPv_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : BUCAR SUMINISTROS";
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

            sEtiqueta = "Exception : BUSCAR SUMINISTROS";
           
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
        lblEtiquetaCodDescrip.Text = null;
        txtCodigoDescripcion.Text = null;
        txtCodigoDescripcion.Enabled = false;

        if (rblTipoBusqueda.SelectedValue == "DES")
        {
            lblEtiquetaCodDescrip.Text = "Descripción";
            txtCodigoDescripcion.Enabled = true;
        }

        if (rblTipoBusqueda.SelectedValue == "COD")
        {
            lblEtiquetaCodDescrip.Text = "Código";
            txtCodigoDescripcion.Enabled = true;
        }
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        lblNumRegGRD.Text = "0";
        try
        {
            if (rblTipoBusqueda.SelectedValue == "DES")
            {
                if (txtCodigoDescripcion.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que ingresar la descripción del suministro...");
                    return;
                }
            }

            if (rblTipoBusqueda.SelectedValue == "COD")
            {
                if (txtCodigoDescripcion.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que ingresar el código del suministro...");
                    return;
                }
            }

            BuscarSuministros(rblTipoBusqueda.SelectedValue, txtCodigoDescripcion.Text, "01/01/1900", "01/01/1900", out sMensajeError, out sEtiqueta);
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
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCAR SUMINISTROS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCAR SUMINISTROS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdSuministros_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdSuministros.Rows[int.Parse(lblNumRegGRD.Text)].BackColor = System.Drawing.Color.White;

                grdSuministros.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblNumRegGRD.Text = rowNum.ToString();

                string sCodigo = ((Label)grdSuministros.Rows[rowNum].FindControl("lblCodigoSuministroGRDSUM")).Text;
                string sNombre = ((Label)grdSuministros.Rows[rowNum].FindControl("lblDescripcionSuministroGRDSUM")).Text;

                ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:mostrarMensaje('" + sCodigo + "','" + sNombre + "','" + Request["codigo"] + "','" + Request["nombre"] + "');</script>", false);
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

               

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR SUMINISTROS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR SUMINISTROS");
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
}