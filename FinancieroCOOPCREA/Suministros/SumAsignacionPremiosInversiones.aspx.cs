using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatosSuministros;
using CapaDatosObjetos;
using System.Diagnostics;
using CapaDeValidacion;

public partial class Suministros_SumAsignacionPremiosInversiones : System.Web.UI.Page
{
    string  sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "INCEN_ASIG_PREMIOS_INVER";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            dsSuministros.dtSucursalesPremiosDataTable dtDetalleSucursalesPremios = new dsSuministros.dtSucursalesPremiosDataTable();
            ViewState.Add("detalleSucursalesPremios", dtDetalleSucursalesPremios);
            grdPremiosSucursales.DataSource = dtDetalleSucursalesPremios;
            grdPremiosSucursales.DataBind();

            dsSuministros.dtSociosDataTable dtSocios = new dsSuministros.dtSociosDataTable();
            ViewState.Add("detalleSocios", dtDetalleSucursalesPremios);
            grdSocios.DataSource = dtDetalleSucursalesPremios;
            grdSocios.DataBind();

            dsSuministros.dtSucursalesAsigPremiosSociosDataTable dtSucursales = new dsSuministros.dtSucursalesAsigPremiosSociosDataTable();
            ViewState.Add("detalleSucursales", dtSucursales);

            dsSuministros.dtSociosPremiosDataTable dtDetallePremiosSocios = new dsSuministros.dtSociosPremiosDataTable();
            ViewState.Add("detallePremiosSocios", dtDetallePremiosSocios);

        }
    }

    private void DatosPremiosPoliza(out string sMensajeError, out string sEtiqueta)
    {
        string sMensaje, sPV_Error, sError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsSuministros((objGeneral)Session["servidor"])).ListaPremiosSocios(out sMensaje,out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    dsSuministros.dtSociosDataTable dtSocios = new dsSuministros.dtSociosDataTable();
                    dtSocios.Merge(ds.Tables[0], true, MissingSchemaAction.Ignore);
                    ViewState.Add("detalleSocios", dtSocios);
                    grdSocios.DataSource = dtSocios;
                    grdSocios.DataBind();

                    dsSuministros.dtSucursalesPremiosDataTable dtDetalleSucursalesPremios = new dsSuministros.dtSucursalesPremiosDataTable();
                    dtDetalleSucursalesPremios.Merge(ds.Tables[1], true, MissingSchemaAction.Ignore);
                    ViewState.Add("detalleSucursalesPremios", dtDetalleSucursalesPremios);
                    grdPremiosSucursales.DataSource = dtDetalleSucursalesPremios;
                    grdPremiosSucursales.DataBind();

                    dsSuministros.dtSucursalesAsigPremiosSociosDataTable dtSucursales = new dsSuministros.dtSucursalesAsigPremiosSociosDataTable();
                    dtSucursales.Merge(ds.Tables[2], true, MissingSchemaAction.Ignore);
                    ViewState.Add("detalleSucursales", dtSucursales);

                    dsSuministros.dtSociosPremiosDataTable dtDetallePremiosSocios = new dsSuministros.dtSociosPremiosDataTable();
                    dtDetallePremiosSocios.Merge(ds.Tables[3], true, MissingSchemaAction.Ignore);
                    ViewState.Add("detallePremiosSocios", dtDetallePremiosSocios);

                    OKMessageBox1.ShowMessage(sMensaje);
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : BUSCAR";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : BUSCAR";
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

            sEtiqueta = "Exception : BUSCAR";
           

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

    private void GenerarAsignacion(out string sMensajeError, out string sEtiqueta)
    {
        string sOutPutCodigoSolicitud, sOutPutCodigoRecepcion, sOutPutCodigoAsignacionSocio, sPV_Error, sError;

        DataTable dtSucursales, dtPremiosSucursales, dtSocios, dtPremiosSocio;

        sEtiqueta = "";
        sMensajeError = "";

        dtSucursales = (DataTable)ViewState["detalleSucursales"];
        if (dtSucursales.Rows.Count == 0)
        {
            sEtiqueta = "MENSAJE";
            sMensajeError = "No existe información de las sucursales.";
            return;
        }

        dtPremiosSucursales = (DataTable)ViewState["detalleSucursalesPremios"];
        if (dtPremiosSucursales.Rows.Count == 0)
        {
            sEtiqueta = "MENSAJE";
            sMensajeError = "No existe los premios de las sucursales.";
            return;
        }

        dtSocios = (DataTable)ViewState["detalleSocios"];
        if (dtSocios.Rows.Count == 0)
        {
            sEtiqueta = "MENSAJE";
            sMensajeError = "No existe la información de los socios.";
            return;
        }

        dtPremiosSocio = (DataTable)ViewState["detallePremiosSocios"];
        if (dtPremiosSocio.Rows.Count == 0)
        {
            sEtiqueta = "MENSAJE";
            sMensajeError = "No existe la informacion de premios del socio.";
            return;
        }

        try
        {
            if ((new clsSuministros((objGeneral)Session["servidor"])).GuardarAsignacionPremiosPoliza("GRABAR", ((objUsario)Session["usuarios"]).SCodigoUser, "M",
                                                                     ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                     ((objUsario)Session["usuarios"]).SCodAge,
                                                                     ((objUsario)Session["usuarios"]).SNombreMaquina, "004",
                                                                     dtSucursales, dtPremiosSucursales, dtSocios, dtPremiosSocio, "P", "S",
                                                                     DateTime.Now.ToString("dd/MM/yyyy"),
                                                                     out sOutPutCodigoSolicitud, out sOutPutCodigoRecepcion, out sOutPutCodigoAsignacionSocio, out sPV_Error, out sError))
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : GENERAR ASIGNACIÓN";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : GENERAR ASIGNACIÓN";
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

            sEtiqueta = "Exception : GENERAR ASIGNACIÓN";
           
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

    protected void btnCalcularPoliza_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        DatosPremiosPoliza(out sMensajeError, out sEtiqueta);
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

    protected void btnGenerarAsignacion_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        GenerarAsignacion(out sMensajeError, out sEtiqueta);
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
        else
        {
            OKMessageBox1.ShowMessage("La asignación se realizo con exito.");
        }
    }
}