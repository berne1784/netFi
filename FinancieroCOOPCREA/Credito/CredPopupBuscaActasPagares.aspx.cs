using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatosCredito;
using CapaDatosObjetos;
using CapaDeValidacion;
using System.Diagnostics;

public partial class Credito_CredPopupBuscaActasPagares : System.Web.UI.Page
{
    string sPv_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "CredPopupBuscaActasPagares";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            lblTipoRecepcion.Text = Request["tipoRecepcion"].ToString();
            lblCodigoUsr.Text = Request["CodigoUsuario"].ToString();
            lblRolUsr.Text = Request["RolUsuario"].ToString();

            rblTipoBusqueda_SelectedIndexChanged(null, null);
            lblNumRegGRD.Text = "0";

            //if ((lblRolUsr.Text == "TESOR_FIN") ||(lblRolUsr.Text == "AUX_TESOR"))
            //{
            //    ddlEntSali.Visible = true;
            //    Label1.Visible = true;
            //}
            //else
            //{
            //    ddlEntSali.Visible = false;
            //    Label1.Visible = false;
            //}
        }
    }

    public void Buscar(string sTipoBusqueda, string stipoActa, string sFechaInicial, string sFechaFinal, string sNumeroActa,
                       string sCodigoUsr, string sCodigoRol, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsControlPagares((objGeneral)Session["servidor"])).BuscaPagares(sTipoBusqueda, stipoActa, ((objUsario)Session["usuarios"]).SCodSuc, sFechaInicial, sFechaFinal, sNumeroActa, sCodigoUsr, sCodigoRol, out sPv_Error, out sError);
            //OKMessageBox1.ShowMessage(sTipoBusqueda+"-"+ stipoActa + "-" + ((objUsario)Session["usuarios"]).SCodSuc + "-" +  sNumeroActa + "-" + sCodigoUsr + "-" + sCodigoRol);
            //return;
            if (sError.Length == 0)
            {
                if (sPv_Error.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        grdActasPagares.DataSource = ds.Tables[0];
                        grdActasPagares.DataBind();
                    }
                    else
                    {
                        grdActasPagares.DataSource = null;
                        grdActasPagares.DataBind();
                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : BUSCA";
                    sMensajeError = sPv_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : BUSCA";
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

            sEtiqueta = "Exception : BUSCA";
            sMensajeError = "Ha ocurrido un error al momento de realizar la busqueda ..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    protected void rblTipoBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {
        TxtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        pnlFechas.Enabled = false;
        txtCodigo.Enabled = false;

        if (rblTipoBusqueda.SelectedValue == "NA")
            txtCodigo.Enabled = true;
        
        if (rblTipoBusqueda.SelectedValue == "FE")
            pnlFechas.Enabled = true;
    }

    protected void grdActasPagares_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdActasPagares.Rows[int.Parse(lblNumRegGRD.Text)].BackColor = System.Drawing.Color.White;

                grdActasPagares.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblNumRegGRD.Text = rowNum.ToString();

                ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:mostrarMensaje('" + ((Label)grdActasPagares.Rows[rowNum].FindControl("lblNumeroActaGRDPAG")).Text + "','"+ddlEntSali.SelectedValue+"');</script>", false);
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

            
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR RECEPCIÓN SUMINISTROS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR RECEPCIÓN SUMINISTROS");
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

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        lblNumRegGRD.Text = "0";
        try
        {
            if (rblTipoBusqueda.SelectedValue == "NA")
            {
                if (txtCodigo.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que ingresar el código...");
                    return;
                }
            }

            string sValidaFechas = (new clsValidacion().ValidaFecha("2", TxtFechaInicial.Text, txtFechaFinal.Text, out sMensajeError));
            if (sMensajeError.Length != 0)
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDA FECHAS", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALIDA FECHAS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            Buscar(rblTipoBusqueda.SelectedValue , ddlEntSali.SelectedValue.ToString(), TxtFechaInicial.Text, txtFechaFinal.Text, txtCodigo.Text,
                   lblCodigoUsr.Text, lblRolUsr.Text, out sMensajeError, out sEtiqueta);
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
}