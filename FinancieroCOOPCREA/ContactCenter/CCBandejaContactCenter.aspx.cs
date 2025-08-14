using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatosContactCenter;
using CapaDatosObjetos;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Web;
using System.Threading;
using ClosedXML.Excel;
using System.Text;
using System.Threading.Tasks;
using CapaDeValidacion;

public partial class ContactCenter_CCBandejaContactCenter : System.Web.UI.Page
{
    string sPV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "CC_BANDEJA_CONTACT_CENTER";

    protected void Page_Load(object sender, EventArgs e)
    {
        OKMessageBox2.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb_OkButtonPressed);

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            _ListaCreditos(out sMensajeError, out sEtiqueta);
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

    public void _ListaCreditos(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            //574
            DataSet ds = (new clsContactCenter((objGeneral)Session["servidor"]))._ContactCenter(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    Session.Add("ds_bandeja_contact_center", ds);
                    grdCreditosCobranzas.DataSource = (Session["ds_bandeja_contact_center"] as DataSet).Tables[0];
                    grdCreditosCobranzas.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD: LISTA DE CRÉDITOS";
                    sMensajeError = "";
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA DE CRÉDITOS";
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

            sEtiqueta = "Exception : LISTA DE CRÉDITOS";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Numero Linea: " + linea;
        }
    }

    public void _sMensajesSocio(string sCodigoSocio, string sCedula, out string sMensajesSocio, out string sContinua, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        sMensajesSocio = "";
        sContinua = "";


        try
        {
            DataSet ds = (new clsContactCenter((objGeneral)Session["servidor"]))._MensajesSocio(((objUsario)Session["usuarios"]).SCodigoEmp, sCodigoSocio, sCedula, out sMensajesSocio, out sContinua, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : MENSAJES";
                    sMensajeError = "";
                }
            }
            else
            {
                sEtiqueta = "ERROR : MENSAJES";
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

            sEtiqueta = "Exception : MENSAJES";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Numero Linea: " + linea;
        }
    }

    protected void grdCreditosCobranzas_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "numeroCredito")
        {
            try
            {
                string sMensajesSocio, sContinua, sMensajeError, sEtiqueta;

                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                string sNumeroCredito = ((LinkButton)row.FindControl("lnkBtnNumeroCreditoGRDCREDALIQ")).Text;
                lblNumeroCredito.Text = ((LinkButton)row.FindControl("lnkBtnNumeroCreditoGRDCREDALIQ")).Text;
                lblTotalVencido.Text = ((Label)row.FindControl("lblTotalVencidoGRDCC")).Text;

                _sMensajesSocio(((Label)row.FindControl("lblCodigoSocioGRDCC")).Text, ((Label)row.FindControl("lblIndentificacionGRDCC")).Text,
                    out sMensajesSocio, out sContinua, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    if (sMensajesSocio.Length == 0)
                    {
                        IframeNoti.Attributes["src"] = "CCPopupNotificaciones.aspx?activa=1" + "&sModulo=" + "CC" + "&sNumeroCredito=" + sNumeroCredito + "&sTotalVencido=" + lblTotalVencido.Text;
                        ModalPopupExtenderNoti.Show();
                    }
                    else
                    {
                        OKMessageBox2.ShowMessage(sMensajesSocio, "MENSAJE");
                    }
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: SELECCIONAR CRÉDITO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR CRÉDITO");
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
    void omb_OkButtonPressed(object sender, EventArgs args)
    {
        IframeNoti.Attributes["src"] = "CCPopupNotificaciones.aspx?activa=1" + "&sModulo=" + "CC" + "&sNumeroCredito=" + lblNumeroCredito.Text + "&sTotalVencido=" + lblTotalVencido.Text;
        ModalPopupExtenderNoti.Show();
    }

    protected void btnCargaCreditos_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        _ListaCreditos(out sMensajeError, out sEtiqueta);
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

    protected void btnGenerateExcel_Click(object sender, EventArgs e)
    {
        try
        {

            DataSet ds = (Session["ds_bandeja_contact_center"] as DataSet);
            string time = DateTime.Now.Ticks.ToString().Replace("/", "").Replace("-","");
            string rutaPrin, archivo;
            rutaPrin = @"C:\ReportesContactCenter";
            Directory.CreateDirectory(rutaPrin);
            string subruta = @"" + rutaPrin + "\\ArchivosExcel";
            Directory.CreateDirectory(subruta);
            var wbCabecera = new XLWorkbook();
            wbCabecera.Worksheets.Add(ds.Tables[0]);
            Response.Write("<script>hideLoagind();</script>");
            archivo = subruta + "\\ReporteBandejaContactCenter" + time + ".xlsx";
            wbCabecera.SaveAs(subruta + "\\ReporteBandejaContactCenter" + time + ".xlsx");
            Response.Redirect("~/printxls.aspx?archivo=" + subruta + "\\ReporteBandejaContactCenter" + time + ".xlsx", false);
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: GENERACIÓN DE ARCHIVO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERACIÓN DE ARCHIVO");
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