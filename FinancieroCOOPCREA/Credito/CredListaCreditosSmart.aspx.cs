using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Diagnostics;
using CapaDeValidacion;
using CapaDeDatosCredito;
using CapaDatosObjetos;
using CapaDeDatos;

public partial class Credito_CredListaCreditosSmart : System.Web.UI.Page
{
    string sError = "", sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "CRED_CON_CRED_SMART";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            txtNombreSocio.Enabled = false;
            TxtFechaInicial.Text = System.DateTime.Now.ToShortDateString();
            txtFechaFinal.Text = System.DateTime.Now.ToShortDateString();
        }
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        string sMensajeError = "";
        try
        {
            if (txtCodigoSocio.Text.Length == 0 || txtNombreSocio.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar el código del socio...");
                return;
            }

            string sValidaFecha = (new clsValidacion()).ValidaFecha("2", TxtFechaInicial.Text, txtFechaFinal.Text, out sMensajeError);
            if (sMensajeError.Length != 0)
            {
              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDA FECHAS", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALIDA FECHA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            DataSet ds = (new clsSolicitudCredito((objGeneral)Session["servidor"])).DucumentoCreditosLinea(((objUsario)Session["usuarios"]).SCodigoEmp, txtCodigoSocio.Text, TxtFechaInicial.Text, txtFechaFinal.Text, rblTIpoBusqueda.SelectedValue, out sError);
            if (sError.Length == 0)
            {
                lblNumeroGRD.Text = "0";
                grdDocumentosCreditos.DataSource = ds.Tables[0];
                grdDocumentosCreditos.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CONSULTA DOCUMENTOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CONSULTA DOCUMENTOS");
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

            //OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de realizar la consulta. " + ex.Message + " - " + linea, "Exception : CONSULTA DOCUMENTOS");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CONSULTA DOCUMENTOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CONSULTA DOCUMENTOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdDocumentosCreditos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "documentos")
        {
            try
            {
                int sNUMROW = int.Parse(e.CommandArgument.ToString());

                grdDocumentosCreditos.Rows[int.Parse(lblNumeroGRD.Text)].BackColor = System.Drawing.Color.White;

                lblNumeroGRD.Text = sNUMROW.ToString();

                grdDocumentosCreditos.Rows[sNUMROW].BackColor = System.Drawing.Color.Yellow;

                IframeDOCUPDF.Attributes["src"] = "PopuPDFDOCSMART.aspx?sNumeroCredito=" + ((Label)grdDocumentosCreditos.Rows[sNUMROW].FindControl("lblNroCreditoGRDDOCCRED")).Text;
                ModalPopupExtender_DOCUPDF.Show();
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

              //  OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de ver los documentos. " + ex.Message + " - " + linea, "Exception : VER DOCUMENTOS");
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VER DOCUMENTOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VER DOCUMENTOS");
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

    protected void btnDatsoSocio_Click(object sender, EventArgs e)
    {
        try
        {
            //DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select * from socios where codigo_socio=" + txtCodigoSocio.Text, out sError));
            //if (sError.Length == 0)
            //{
            //    txtNombreSocio.Text = ds.Tables[0].Rows[0]["MCLI_APELLIDO_PAT"].ToString() + " " + ds.Tables[0].Rows[0]["MCLI_APELLIDO_MAT"].ToString() + " " + ds.Tables[0].Rows[0]["MCLI_NOMBRES"].ToString();
            //}
            DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select * from v_datos_socios where codigo_socio=" + txtCodigoSocio.Text, out sError));
            if (sError.Length == 0)
            {
                txtNombreSocio.Text = ds.Tables[0].Rows[0]["nombres_socio"].ToString();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS SOCIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS SOCIO");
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

           // OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de obtener los datos del socio. " + ex.Message + " - " + linea, "Exception : DATOS SOCIO");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS SOCIO");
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