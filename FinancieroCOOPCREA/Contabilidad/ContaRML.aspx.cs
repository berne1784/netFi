using CapaDatosObjetos;
using CapaDeDatosContabilidad;
using CapaDeValidacion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO.Ports;
using System.Linq;
using System.Web;
using System.Web.ModelBinding;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Contabilidad_ContaRML : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "R_CMANTENIMIENTORML";

    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            txtFechaEmiIngresar.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFechaVenIngre.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

            LstCatalogoCuentas(out sMensajeError, out sEtiqueta);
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

            LstRUCInsFinanciera(out sMensajeError, out sEtiqueta);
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

            LstCalificacion(out sMensajeError, out sEtiqueta);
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

            LstCalificacinesCred(out sMensajeError, out sEtiqueta);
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

            LstTipoIDInstrumento(out sMensajeError, out sEtiqueta);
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

            LstInstrumento(out sMensajeError, out sEtiqueta);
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

            LstPaises(out sMensajeError, out sEtiqueta);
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

            LstMonedas(out sMensajeError, out sEtiqueta);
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

            LstEstInstrumento(out sMensajeError, out sEtiqueta);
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

            LstTipoEmision(out sMensajeError, out sEtiqueta);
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

            LstNuevoEmisor(out sMensajeError, out sEtiqueta);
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

            LstRML(out sMensajeError, out sEtiqueta);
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

    private void LstCatalogoCuentas(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsRML((objGeneral)Session["servidor"])).ListaCatalogoCuentas(out sError);
            if (sError.Length == 0)
            {
                ddlCatalogoCuentas.DataValueField = "CODIGO";
                ddlCatalogoCuentas.DataTextField = "DESCRIPCION";

                ddlCatalogoCuentas.DataSource = ds.Tables[0];
                ddlCatalogoCuentas.DataBind();

                ddlCatalogoCuentas_SelectedIndexChanged(null, null);
            }
            else
            {
                sEtiqueta = "ERROR : LISTA CATALOGOS";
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

            sEtiqueta = "Exception : LISTA CATALOGOS";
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

    private void LstRUCInsFinanciera(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsRML((objGeneral)Session["servidor"])).ListaRUCInsFinanciera(out sError);
            if (sError.Length == 0)
            {
                ddlRUCInsFinanciera.DataValueField = "RUC";
                ddlRUCInsFinanciera.DataTextField = "ENTIDAD_FINANCIERA";

                ddlRUCInsFinanciera.DataSource = ds.Tables[0];
                ddlRUCInsFinanciera.DataBind();

                ddlRUCInsFinanciera_SelectedIndexChanged(null, null);
            }
            else
            {
                sEtiqueta = "ERROR : RUC INS. FINANCIERA";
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

            sEtiqueta = "Exception : RUC INS. FINANCIERA";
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

    private void LstCalificacion(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsRML((objGeneral)Session["servidor"])).ListaCalificaciones(out sError);
            if (sError.Length == 0)
            {
                /*ddlCalificacion.DataValueField = "RUC";
                ddlCalificacion.DataTextField = "ENTIDAD_FINANCIERA";

                ddlCalificacion.DataSource = ds.Tables[0];
                ddlCalificacion.DataBind();*/
            }
            else
            {
                sEtiqueta = "ERROR : LISTA CATALOGOS";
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

            sEtiqueta = "Exception : LISTA CATALOGOS";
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

    private void LstCalificacinesCred(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsRML((objGeneral)Session["servidor"])).ListaCalificacionesCred(out sError);
            if (sError.Length == 0)
            {
                ddlCalificacionCred.DataValueField = "CODIGO";
                ddlCalificacionCred.DataTextField = "CALIFICADORA_CRED";

                ddlCalificacionCred.DataSource = ds.Tables[0];
                ddlCalificacionCred.DataBind();

                ddlCalificacionCred_SelectedIndexChanged(null, null);

                ddlCalificadoraEmisor.DataValueField = "CODIGO";
                ddlCalificadoraEmisor.DataTextField = "CALIFICADORA_CRED";

                ddlCalificadoraEmisor.DataSource = ds.Tables[0];
                ddlCalificadoraEmisor.DataBind();

                ddlCalificadoraEmisor_SelectedIndexChanged(null, null);
            }
            else
            {
                sEtiqueta = "ERROR : LISTA CATALOGOS";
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

            sEtiqueta = "Exception : LISTA CATALOGOS";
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

    private void LstTipoIDInstrumento(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsRML((objGeneral)Session["servidor"])).ListaTipoIDInstrumento(out sError);
            if (sError.Length == 0)
            {
                ddlTipoIDInstrumento.DataValueField = "CODIGO";
                ddlTipoIDInstrumento.DataTextField = "IDENTIFICACION";

                ddlTipoIDInstrumento.DataSource = ds.Tables[0];
                ddlTipoIDInstrumento.DataBind();

                ddlTipoIDInstrumento_SelectedIndexChanged(null, null);
            }
            else
            {
                sEtiqueta = "ERROR : LISTA CATALOGOS";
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

            sEtiqueta = "Exception : LISTA CATALOGOS";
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

    private void LstInstrumento(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsRML((objGeneral)Session["servidor"])).ListaInstrumento(out sError);
            if (sError.Length == 0)
            {

                ddlInstrumento.DataValueField = "CODIGO";
                ddlInstrumento.DataTextField = "INSTRUMENTO";

                ddlInstrumento.DataSource = ds.Tables[0];
                ddlInstrumento.DataBind();

                ddlInstrumento_SelectedIndexChanged(null, null);
            }
            else
            {
                sEtiqueta = "ERROR : LISTA CATALOGOS";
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

            sEtiqueta = "Exception : LISTA CATALOGOS";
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

    private void LstPaises(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsRML((objGeneral)Session["servidor"])).ListaPaises(out sError);
            if (sError.Length == 0)
            {
                ddlPaises.DataValueField = "CODIGO";
                ddlPaises.DataTextField = "PAIS";

                ddlPaises.DataSource = ds.Tables[0];
                ddlPaises.DataBind();

                ddlPaises_SelectedIndexChanged(null, null);
            }
            else
            {
                sEtiqueta = "ERROR : LISTA CATALOGOS";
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

            sEtiqueta = "Exception : LISTA CATALOGOS";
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

    private void LstMonedas(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsRML((objGeneral)Session["servidor"])).ListaMonedas(out sError);
            if (sError.Length == 0)
            {
                ddlMonedas.DataValueField = "CODIGO";
                ddlMonedas.DataTextField = "MONEDA";

                ddlMonedas.DataSource = ds.Tables[0];
                ddlMonedas.DataBind();

                ddlMonedas_SelectedIndexChanged(null, null);
            }
            else
            {
                sEtiqueta = "ERROR : LISTA CATALOGOS";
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

            sEtiqueta = "Exception : LISTA CATALOGOS";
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

    private void LstEstInstrumento(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsRML((objGeneral)Session["servidor"])).ListaEstIntrumento(out sError);
            if (sError.Length == 0)
            {
                ddlEstadoInstrumento.DataValueField = "CODIGO";
                ddlEstadoInstrumento.DataTextField = "ESTADO_TITULO";

                ddlEstadoInstrumento.DataSource = ds.Tables[0];
                ddlEstadoInstrumento.DataBind();

                ddlEstadoInstrumento_SelectedIndexChanged(null, null);
            }
            else
            {
                sEtiqueta = "ERROR : LISTA CATALOGOS";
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

            sEtiqueta = "Exception : LISTA CATALOGOS";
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

    private void LstTipoEmision(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsRML((objGeneral)Session["servidor"])).ListaTipoEmision(out sError);
            if (sError.Length == 0)
            {

                ddlTipoEmision.DataValueField = "CODIGO";
                ddlTipoEmision.DataTextField = "ESTADO_TITULO";

                ddlTipoEmision.DataSource = ds.Tables[0];
                ddlTipoEmision.DataBind();

                ddlTipoEmision_SelectedIndexChanged(null, null);
            }
            else
            {
                sEtiqueta = "ERROR : LISTA CATALOGOS";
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

            sEtiqueta = "Exception : LISTA CATALOGOS";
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

    private void LstNuevoEmisor(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsRML((objGeneral)Session["servidor"])).ListaNuevoEmisor(out sError);
            if (sError.Length == 0)
            {
                ddlNuevoEmisor.DataValueField = "CODIGO";
                ddlNuevoEmisor.DataTextField = "ESTADO_TITULO";

                ddlNuevoEmisor.DataSource = ds.Tables[0];
                ddlNuevoEmisor.DataBind();

                ddlNuevoEmisor_SelectedIndexChanged(null, null);
            }
            else
            {
                sEtiqueta = "ERROR : LISTA CATALOGOS";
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

            sEtiqueta = "Exception : LISTA CATALOGOS";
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

    private void LstRML(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsRML((objGeneral)Session["servidor"])).RecuperaRML(out sError);
            if (sError.Length == 0)
            {
                grdRML.DataSource = ds.Tables[0];
                grdRML.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : LISTA CATALOGOS";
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

            sEtiqueta = "Exception : LISTA CATALOGOS";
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

    protected void ddlCatalogoCuentas_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodCatalogoCta.Text = ddlCatalogoCuentas.SelectedValue;
    }

    protected void ddlRUCInsFinanciera_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodRucInfFinan.Text = ddlRUCInsFinanciera.SelectedValue;
    }

    protected void ddlCalificacionCred_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoCaliCred.Text = ddlCalificacionCred.SelectedValue;
    }

    protected void ddlCalificadoraEmisor_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodCalificadoraEmisor.Text = ddlCalificadoraEmisor.SelectedValue;

    }

    protected void ddlTipoIDInstrumento_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoTipIDInstrumento.Text = ddlTipoIDInstrumento.SelectedValue;
    }

    protected void ddlInstrumento_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoInstrumento.Text = ddlInstrumento.SelectedValue;
    }

    protected void ddlPaises_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoPaises.Text = ddlPaises.SelectedValue;
    }

    protected void ddlMonedas_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoMonedas.Text = ddlMonedas.SelectedValue;
    }

    protected void ddlEstadoInstrumento_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoEstInstrumento.Text = ddlEstadoInstrumento.SelectedValue;
    }

    protected void ddlTipoEmision_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoTipoEmision.Text = ddlTipoEmision.Text;
    }

    protected void ddlNuevoEmisor_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoNuevoEmisor.Text = ddlNuevoEmisor.SelectedValue;
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        try
        {
            if ((new clsRML((objGeneral)Session["servidor"])).EliminarRML(lblSecuenciaAUX.Text, out sError))
            {
                OKMessageBox1.ShowMessage("La informacion se elimino exitosamente.");
            }
            else
            {
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ELIMINAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ELIMINAR");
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sMensaje, sPV_Error, sMensajeError, sEtiqueta;
        try
        {
            if ((new clsRML((objGeneral)Session["servidor"])).GuardarRML("GRABAR", ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, lblSecuencia.Text, 
                                                              txtCodCatalogoCta.Text, ddlCatalogoCuentas.SelectedItem.ToString(), txtCodRucInfFinan.Text, txtCalificacionEmisor.Text, txtCodCalificadoraEmisor.Text,
                                                              txtIDCustodio.Text, txtCodigoCalificacion.Text, txtCodigoCaliCred.Text, txtIndentificacionIntrumento.Text, txtCodigoTipIDInstrumento.Text, txtCodigoInstrumento.Text, txtFechaEmiIngresar.Text, txtFechaVenIngre.Text, txtCodigoCaliCred.Text,
                                                              txtCodigoCaliCred.Text, txtCodigoPaises.Text, txtCodigoMonedas.Text, "1", txtTasaInteresCupon.Text, txtPeriodoPago.Text, "0",
                                                              "0", "0", "0", "0", txtCodigoEstInstrumento.Text, txtCodigoTipoEmision.Text, txtCodigoNuevoEmisor.Text, "N", 
                                                              out sMensaje, out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    LstRML(out sMensajeError, out sEtiqueta);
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

                    OKMessageBox1.ShowMessage(sMensaje);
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

    protected void btnBuscaCalificacion_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "PopupContaRMLCalificacion.aspx?codigo=hidCodL&nombre=hidNomL");
        ModalPopupExtender1.OnCancelScript = "CancelarLG()";
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayLG('GAR')";
        ModalPopupExtender1.Show();
    }

    protected void Buttoncalificacion_Click(object sender, EventArgs e)
    {

    }

    protected void grdRML_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdRML.Rows.Count; i++)
                    grdRML.Rows[i].BackColor = System.Drawing.Color.White;

                int sNUMROW = int.Parse(e.CommandArgument.ToString());

                grdRML.Rows[sNUMROW].BackColor = System.Drawing.Color.Yellow;

                lblSecuencia.Text = ((Label)grdRML.Rows[sNUMROW].FindControl("lblSecuenciaGRDRML")).Text;

                ddlCatalogoCuentas.SelectedValue = ((Label)grdRML.Rows[sNUMROW].FindControl("lblCodigoGRDRML")).Text;
                ddlCatalogoCuentas_SelectedIndexChanged(null, null);

                ddlRUCInsFinanciera.SelectedValue = ((Label)grdRML.Rows[sNUMROW].FindControl("lblIDEmisorGRDRML")).Text;
                ddlRUCInsFinanciera_SelectedIndexChanged(null, null);

                txtCalificacionEmisor.Text = ((Label)grdRML.Rows[sNUMROW].FindControl("lblCaliCredEmisorGRDRML")).Text;
                ddlCalificadoraEmisor.SelectedValue = ((Label)grdRML.Rows[sNUMROW].FindControl("lblCalificadoraCredEmisorGRDRML")).Text;
                ddlCalificadoraEmisor_SelectedIndexChanged(null, null);

                txtFechaEmiIngresar.Text = ((Label)grdRML.Rows[sNUMROW].FindControl("lblFechaEmisionGRDRML")).Text;
                txtFechaVenIngre.Text = ((Label)grdRML.Rows[sNUMROW].FindControl("lblFechaVencimientoGRDRML")).Text;

                txtCodigoCalificacion.Text = ((Label)grdRML.Rows[sNUMROW].FindControl("lblCaliCredEmisorGRDRML")).Text;

                txtIDCustodio.Text = ((Label)grdRML.Rows[sNUMROW].FindControl("lblIDCustodioGRDRML")).Text;

                ddlCalificacionCred.SelectedValue = ((Label)grdRML.Rows[sNUMROW].FindControl("lblCalificadoraCredCustodioGRDRML")).Text;
                ddlCalificacionCred_SelectedIndexChanged(null, null);

                ddlTipoIDInstrumento.SelectedValue = ((Label)grdRML.Rows[sNUMROW].FindControl("lblTipoIDInstrumentoGRDRML")).Text;
                ddlTipoIDInstrumento_SelectedIndexChanged(null, null);

                ddlInstrumento.SelectedValue = ((Label)grdRML.Rows[sNUMROW].FindControl("lblInstrumentoGRDRML")).Text;
                ddlInstrumento_SelectedIndexChanged(null, null);

                txtIndentificacionIntrumento.Text = ((Label)grdRML.Rows[sNUMROW].FindControl("lblIdentInstrumentoGRDRML")).Text;

                ddlPaises.SelectedValue = ((Label)grdRML.Rows[sNUMROW].FindControl("lblPaisGRDRML")).Text;
                ddlPaises_SelectedIndexChanged(null, null);

                ddlMonedas.SelectedValue = ((Label)grdRML.Rows[sNUMROW].FindControl("lblMonedaGRDRML")).Text;
                ddlMonedas_SelectedIndexChanged(null, null);

                txtTasaInteresCupon.Text = ((Label)grdRML.Rows[sNUMROW].FindControl("lblTasaInteresCuponGRDRML")).Text;
                txtPeriodoPago.Text = ((Label)grdRML.Rows[sNUMROW].FindControl("lblPeriodoPagoGRDRML")).Text;

                ddlEstadoInstrumento.SelectedValue = ((Label)grdRML.Rows[sNUMROW].FindControl("lblEstadoInstrumentoGRDRML")).Text;
                ddlEstadoInstrumento_SelectedIndexChanged(null, null);

                ddlTipoEmision.SelectedValue = ((Label)grdRML.Rows[sNUMROW].FindControl("lblTipoEmisionGRDRML")).Text;
                ddlTipoEmision_SelectedIndexChanged(null, null);

                ddlNuevoEmisor.SelectedValue = ((Label)grdRML.Rows[sNUMROW].FindControl("lblPrimEmiNuevoEmiGRDRML")).Text;
                ddlNuevoEmisor_SelectedIndexChanged(null, null);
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

                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "eliminar")
        {
            try
            {
                for (int i = 0; i < grdRML.Rows.Count; i++)
                    grdRML.Rows[i].BackColor = System.Drawing.Color.White;

                int sNUMROW = int.Parse(e.CommandArgument.ToString());

                grdRML.Rows[sNUMROW].BackColor = System.Drawing.Color.Yellow;

                lblSecuenciaAUX.Text = ((Label)grdRML.Rows[sNUMROW].FindControl("lblSecuenciaGRDRML")).Text;

                SINOMessageBox1.ShowMessage("Esta seguro de eliminar la información?");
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

               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR");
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
        Response.Redirect("ContaRML.aspx");
    }

    protected void btnCaliEmisor_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "PopupContaRMLCalificacion.aspx?codigo=hidCodL&nombre=hidNomL");
        ModalPopupExtender1.OnCancelScript = "CancelarLG()";
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayLG('EMI')";
        ModalPopupExtender1.Show();
    }
}