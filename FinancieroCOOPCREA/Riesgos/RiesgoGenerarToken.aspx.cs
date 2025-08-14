using System;
using System.Data;
using System.Web.UI.WebControls;
using System.Diagnostics;
using CapaDatosObjetos;
using CapaDeDatosRiesgos;
using CapaDeValidacion;

public partial class Riesgos_RiesgoGenerarToken : System.Web.UI.Page
{
    string sPV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "RIEAGO_GENERA_TOKEN";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            lblNumREGGRD.Text = "0";
        }
    }

    public void ListaRecepciones(string sTipoBusqueda, string sCodigoSocio, string sCodicion, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
       
        try
        {
            DataSet ds = (new clsRiesgos((objGeneral)Session["servidor"])).BuscarSocioVinculado(sTipoBusqueda,sCodigoSocio,sCodicion, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdDatosSocio.DataSource = ds.Tables[0];
                    grdDatosSocio.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : DATOS SOCIO";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : DATOS SOCIO";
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

            sEtiqueta = "Exception : DATOS SOCIO";
            sMensajeError = "Ha ocurrido un error al momento de obtener los datos del socio..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    protected void btnBuscarSocio_Click(object sender, EventArgs e)
    {
        string sCodigoSocio, sMensajeError, sEtiqueta;

        lblNumREGGRD.Text = "0";

        if (rblTipoBusqueda.SelectedValue != "COD")
            sCodigoSocio = "0";
        else
            sCodigoSocio = txtBusqueda.Text;


        ListaRecepciones(rblTipoBusqueda.SelectedValue, sCodigoSocio, txtBusqueda.Text, out sMensajeError, out sEtiqueta);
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

    protected void grdDatosSocio_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                grdDatosSocio.Rows[int.Parse(lblNumREGGRD.Text)].BackColor = System.Drawing.Color.White;

                int sNumRow = int.Parse(e.CommandArgument.ToString());
                lblNumREGGRD.Text = sNumRow.ToString();

                lblCodigoSocio.Text = ((Label)grdDatosSocio.Rows[sNumRow].FindControl("lblCodigoSocioGRDDATSO")).Text;
                lblNombreSocio.Text = ((Label)grdDatosSocio.Rows[sNumRow].FindControl("lblNombreSocioGRDDATSO")).Text;

                grdDatosSocio.Rows[sNumRow].BackColor = System.Drawing.Color.Yellow;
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR RECEPCIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
        Response.Redirect("RiesgoGenerarToken.aspx");
    }

    protected void btnGenerar_Click(object sender, EventArgs e)
    {
        try
        {
            if (lblCodigoSocio.Text.Length == 0 || lblNombreSocio.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que seleccionar un socio...");
                return;
            }

            if (txtObservaciones.Text.Length < 5)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar las observaciones...");
                return;
            }

            if ((new clsRiesgos((objGeneral)Session["servidor"])).GenerarToken(lblCodigoSocio.Text, txtObservaciones.Text, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                  ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                  ((objUsario)Session["usuarios"]).SNombreMaquina, out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    btnGenerar.Enabled = false;
                    OKMessageBox1.ShowMessage("El token se genero exitosamente....");
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GENERAR TOKEN", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GENERAR TOKEN");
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
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR TOKEN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR TOKEN");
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

           

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR TOKEN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR TOKEN");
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