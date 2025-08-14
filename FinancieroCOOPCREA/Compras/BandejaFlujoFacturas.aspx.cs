using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatosCompras;
using System.Data;
using System.Diagnostics;
using System.Web.Script.Serialization;
using CapaDeValidacion;

public partial class Compras_BandejaFlujoFacturas : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "BANDEJA_FACT_AUTORIZA";
    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            TabContainer1.ActiveTabIndex = 0;

            btnGuardar.Enabled = false;
            btnGuardarFactAuto.Enabled = false;

            string sMensajeError, sEtiqueta;
            ListadoFacturas(grdListaFactPendientes, "T", out sMensajeError, out sEtiqueta);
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

            ListadoFacturas(grdFacturasAutorizaciones, "R", out sMensajeError, out sEtiqueta);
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

            ListadoFacturas(grdFactNegadas, "N", out sMensajeError, out sEtiqueta);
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

    private void ValidaUsuario(string sCodigoUsuario, string sMontoAutorizacion, out string sMensajeError, out string sEtiqueta)
    {
        string sPV_Error;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = ((new clsComprasBandeja((objGeneral)Session["servidor"])).ValidaAutorizacionUsuario(sCodigoUsuario, sMontoAutorizacion, out sPV_Error, out sError));
            if (sError.Length == 0)
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : VALIDA USUARIO MONTO";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : VALIDA USUARIO MONTO";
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

            sEtiqueta = "Exception : VALIDA USUARIO MONTO";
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

    private void ListadoFacturas(GridView grd, string sEstadoConsulta, out string sMensajeError, out string sEtiqueta)
    {
        string sPV_Error;
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = ((new clsComprasBandeja(objGen)).ListaFacturasBandeja(((objUsario)Session["usuarios"]).SCodigoUser, sEstadoConsulta, out sPV_Error, out sError));
            if (sError.Length == 0)
            {
                grd.DataSource = ds.Tables[0];
                grd.DataBind();

                if (sEstadoConsulta == "T" && ds.Tables[0].Rows.Count != 0)
                    btnGuardar.Enabled = true;

                if (sEstadoConsulta == "R" && ds.Tables[0].Rows.Count != 0)
                    btnGuardarFactAuto.Enabled = true;
            }
            else
            {
                sEtiqueta = "ERROR : LISTA FACTURAS";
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

            sEtiqueta = "Exception : LISTA FACTURAS";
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


    private void ListadoDepartamentosBandeja(int sNumRow, string sEstadoBandeja, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            if (((CheckBox)grdFacturasAutorizaciones.Rows[sNumRow].FindControl("chkSeleccionaAuto")).Checked == true)
            {
                DataSet ds = ((new clsComprasBandeja(objGen)).ListaDepartamentosBandeja(((objUsario)Session["usuarios"]).SCodigoEmp, sEstadoBandeja, out sError));
                if (sError.Length == 0)
                {
                    ((DropDownList)grdFacturasAutorizaciones.Rows[sNumRow].FindControl("ddlDepCodigoGRDFACTAUTO")).Items.Clear();
                    DropDownList DropDownListDep = ((DropDownList)grdFacturasAutorizaciones.Rows[sNumRow].FindControl("ddlDepCodigoGRDFACTAUTO"));

                    DropDownListDep.DataTextField = "DEP_DESCRIPCION";
                    DropDownListDep.DataValueField = "DEP_CODIGO";
                    DropDownListDep.DataSource = ds.Tables[0];
                    DropDownListDep.DataBind();

                    ListaUsuario(sNumRow, out sMensajeError, out sEtiqueta);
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
                else
                {
                    sEtiqueta = "ERROR : LISTA DEPARTAMENTOS BANDEJA";
                    sMensajeError = sError;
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

            sEtiqueta = "Exception : LISTA DEPARTAMENTOS BANDEJA";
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

    private void ListaDepartamentos(int sNumRow, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            if (((CheckBox)grdFacturasAutorizaciones.Rows[sNumRow].FindControl("chkSeleccionaAuto")).Checked == true)
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                DataSet ds = ((new clsComprasBandeja(objGen)).ListaDepartamentos(((objUsario)Session["usuarios"]).SCodigoEmp, out sError));
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {

                        ((DropDownList)grdFacturasAutorizaciones.Rows[sNumRow].FindControl("ddlDepCodigoGRDFACTAUTO")).Items.Clear();
                        DropDownList DropDownList1 = ((DropDownList)grdFacturasAutorizaciones.Rows[sNumRow].FindControl("ddlDepCodigoGRDFACTAUTO"));

                        DropDownList1.DataSource = ds.Tables[0];
                        DropDownList1.DataTextField = "DEP_DESCRIPCION";
                        DropDownList1.DataValueField = "DEP_CODIGO";
                        DropDownList1.DataBind();
                    }
                }
                else
                {
                    sEtiqueta = "ERROR : CARGAR DEPARTAMENTOS AUTORIZA SELECCIONA";
                    sMensajeError = sError;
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

            sEtiqueta = "Exception :  CARGAR DEPARTAMENTOS AUTORIZA. SELECCIONA";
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

    private void SeleccionDepartamentos(int sNumRow, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            if (((CheckBox)grdFacturasAutorizaciones.Rows[sNumRow].FindControl("chkSeleccionaAuto")).Checked == true)
            {
                if (((DropDownList)grdFacturasAutorizaciones.Rows[sNumRow].FindControl("ddlEstadoEnviaGRDFACTAUTO")).SelectedValue == "N")
                {
                    ((DropDownList)grdFacturasAutorizaciones.Rows[sNumRow].FindControl("ddlDepCodigoGRDFACTAUTO")).Enabled = false;
                    ((DropDownList)grdFacturasAutorizaciones.Rows[sNumRow].FindControl("ddlUsuariosGRDFACTAUTO")).Enabled = false;

                    ListaDepartamentos(sNumRow, out sMensajeError, out sEtiqueta);
                    if (sError.Length != 0)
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

                    ((DropDownList)grdFacturasAutorizaciones.Rows[sNumRow].FindControl("ddlDepCodigoGRDFACTAUTO")).SelectedValue = ((Label)grdFacturasAutorizaciones.Rows[sNumRow].FindControl("lblDepOrigenCodigoGRDFACTAUTO")).Text;
                }
                else
                {
                    ((DropDownList)grdFacturasAutorizaciones.Rows[sNumRow].FindControl("ddlDepCodigoGRDFACTAUTO")).Enabled = true;
                    ((DropDownList)grdFacturasAutorizaciones.Rows[sNumRow].FindControl("ddlUsuariosGRDFACTAUTO")).Enabled = true;

                    ListadoDepartamentosBandeja(sNumRow, ((DropDownList)grdFacturasAutorizaciones.Rows[sNumRow].FindControl("ddlEstadoEnviaGRDFACTAUTO")).SelectedValue, out sMensajeError, out sEtiqueta);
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

            sEtiqueta = "Exception :  CARGAR DEPARTAMENTOS AUTORIZA. SELECCIONA";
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

    private void ListaUsuario(int sNumRow, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            if (((CheckBox)grdFacturasAutorizaciones.Rows[sNumRow].FindControl("chkSeleccionaAuto")).Checked == true)
            {
                DataSet ds = ((new clsComprasBandeja(objGen)).ListaUsuariosDep(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                     ((DropDownList)grdFacturasAutorizaciones.Rows[sNumRow].FindControl("ddlDepCodigoGRDFACTAUTO")).SelectedValue, out sError));
                if (sError.Length == 0)
                {
                    ((DropDownList)grdFacturasAutorizaciones.Rows[sNumRow].FindControl("ddlUsuariosGRDFACTAUTO")).Items.Clear();
                    DropDownList DropDownList1 = ((DropDownList)grdFacturasAutorizaciones.Rows[sNumRow].FindControl("ddlUsuariosGRDFACTAUTO"));
                    DropDownList1.DataSource = ds.Tables[0];
                    DropDownList1.DataTextField = "USU_NOMBRES";
                    DropDownList1.DataValueField = "CODIGO_USUARIO";
                    DropDownList1.DataBind();
                }
                else
                {
                    sEtiqueta = "ERROR : CARGAR USUARIOS";
                    sMensajeError = sError;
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

            sEtiqueta = "Exception :  CARGAR USUARIOS";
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


    //-----------------------------FACTURAS PENDIENTES-----------------------------
    private void SeleccionDepFactTranPago(int sNumRow, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            if (((CheckBox)grdListaFactPendientes.Rows[sNumRow].FindControl("chkSeleccionaPend")).Checked == true)
            {
                if (((DropDownList)grdListaFactPendientes.Rows[sNumRow].FindControl("ddlEstadoEnviaGRDFACTPENDLST")).SelectedValue == "R")
                {
                    /*((DropDownList)grdListaFactPendientes.Rows[sNumRow].FindControl("ddlDepCodigoGRDFACTPENDLST")).Enabled = false;
                    ((DropDownList)grdListaFactPendientes.Rows[sNumRow].FindControl("ddlUsuariosGRDFACTPENDLST")).Enabled = false;*/

                    ListaDepFactTranPago(sNumRow, out sMensajeError, out sEtiqueta);
                    if (sError.Length != 0)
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

                    //((DropDownList)grdListaFactPendientes.Rows[sNumRow].FindControl("ddlDepCodigoGRDFACTPENDLST")).SelectedValue = ((Label)grdListaFactPendientes.Rows[sNumRow].FindControl("lblDepOrigenCodigoGRDFACTPENDLST")).Text;
                }
                else
                {
                    ((DropDownList)grdListaFactPendientes.Rows[sNumRow].FindControl("ddlDepCodigoGRDFACTPENDLST")).Enabled = true;
                    ((DropDownList)grdListaFactPendientes.Rows[sNumRow].FindControl("ddlUsuariosGRDFACTPENDLST")).Enabled = true;

                    ListadoDepBandejaPend(sNumRow, ((DropDownList)grdListaFactPendientes.Rows[sNumRow].FindControl("ddlEstadoEnviaGRDFACTPENDLST")).SelectedValue, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length != 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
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

            sEtiqueta = "Exception :  CARGAR DEPARTAMENTOS AUTORIZA. SELECCIONA";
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

    private void ListaDepFactTranPago(int sNumRow, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            if (((CheckBox)grdListaFactPendientes.Rows[sNumRow].FindControl("chkSeleccionaPend")).Checked == true)
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                DataSet ds = ((new clsComprasBandeja(objGen)).ListaDepartamentos(((objUsario)Session["usuarios"]).SCodigoEmp, out sError));
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {

                        ((DropDownList)grdListaFactPendientes.Rows[sNumRow].FindControl("ddlDepCodigoGRDFACTPENDLST")).Items.Clear();
                        DropDownList DropDownList1 = ((DropDownList)grdListaFactPendientes.Rows[sNumRow].FindControl("ddlDepCodigoGRDFACTPENDLST"));

                        DropDownList1.DataSource = ds.Tables[0];
                        DropDownList1.DataTextField = "DEP_DESCRIPCION";
                        DropDownList1.DataValueField = "DEP_CODIGO";
                        DropDownList1.DataBind();
                    }
                }
                else
                {
                    sEtiqueta = "ERROR : CARGAR DEPARTAMENTOS PENDIENTE";
                    sMensajeError = sError;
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

            sEtiqueta = "Exception :  CARGAR DEPARTAMENTOS PENDIENTE";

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

    private void ListaUsuarioFactTranPago(int sNumRow, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            if (((CheckBox)grdListaFactPendientes.Rows[sNumRow].FindControl("chkSeleccionaPend")).Checked == true)
            {
                DataSet ds = ((new clsComprasBandeja(objGen)).ListaUsuariosDep(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                     ((DropDownList)grdListaFactPendientes.Rows[sNumRow].FindControl("ddlDepCodigoGRDFACTPENDLST")).SelectedValue, out sError));
                if (sError.Length == 0)
                {
                    ((DropDownList)grdListaFactPendientes.Rows[sNumRow].FindControl("ddlUsuariosGRDFACTPENDLST")).Items.Clear();
                    DropDownList DropDownList1 = ((DropDownList)grdListaFactPendientes.Rows[sNumRow].FindControl("ddlUsuariosGRDFACTPENDLST"));
                    DropDownList1.DataSource = ds.Tables[0];
                    DropDownList1.DataTextField = "USU_NOMBRES";
                    DropDownList1.DataValueField = "CODIGO_USUARIO";
                    DropDownList1.DataBind();
                }
                else
                {
                    sEtiqueta = "ERROR : CARGAR USUARIOS PENDIENTE";
                    sMensajeError = sError;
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

            sEtiqueta = "Exception :  CARGAR USUARIOS PENDIENTE";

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

    private void ListadoDepBandejaPend(int sNumRow, string sEstadoBandeja, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            if (((CheckBox)grdListaFactPendientes.Rows[sNumRow].FindControl("chkSeleccionaPend")).Checked == true)
            {
                DataSet ds = ((new clsComprasBandeja(objGen)).ListaDepartamentosBandeja(((objUsario)Session["usuarios"]).SCodigoEmp, sEstadoBandeja, out sError));
                if (sError.Length == 0)
                {
                    ((DropDownList)grdListaFactPendientes.Rows[sNumRow].FindControl("ddlDepCodigoGRDFACTPENDLST")).Items.Clear();
                    DropDownList DropDownListDep = ((DropDownList)grdListaFactPendientes.Rows[sNumRow].FindControl("ddlDepCodigoGRDFACTPENDLST"));

                    DropDownListDep.DataTextField = "DEP_DESCRIPCION";
                    DropDownListDep.DataValueField = "DEP_CODIGO";
                    DropDownListDep.DataSource = ds.Tables[0];
                    DropDownListDep.DataBind();

                    ListaUsuarioFactTranPago(sNumRow, out sMensajeError, out sEtiqueta);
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
                else
                {
                    sEtiqueta = "ERROR : LISTA DEPARTAMENTOS BANDEJA";
                    sMensajeError = sError;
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

            sEtiqueta = "Exception : LISTA DEPARTAMENTOS BANDEJA PENDIENTE";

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
    //------------------------------------

    protected void grdListaFactPendientes_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            /*
            try
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                DataSet ds = ((new clsComprasBandeja(objGen)).ListaDepartamentos(((objUsario)Session["usuarios"]).SCodigoEmp, out sError));
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        DropDownList DropDownList1 = (DropDownList)e.Row.FindControl("ddlDepCodigoGRDFACTPENDLST");
                        DropDownList1.DataSource = ds.Tables[0];
                        DropDownList1.DataTextField = "DEP_DESCRIPCION";
                        DropDownList1.DataValueField = "DEP_CODIGO";
                        DropDownList1.DataBind();

                        DropDownList1.SelectedValue = "99";
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : CARGAR DEPARTAMENTOS");
                    return;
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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de cargar los departamentos en el Grid." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea + "<br>" +
                                          "Nombre del Archivo: " + fileName + "<br>", "Exception :  CARGAR DEPARTAMENTOS");
                return;
            }
            */

            try
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                DataSet ds = ((new clsComprasBandeja(objGen)).EstadosBandejaVisualiza("2", out sError));
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        DropDownList DropDownList1 = (DropDownList)e.Row.FindControl("ddlEstadoVisualizaGRDFACTPENDLST");
                        DropDownList1.DataSource = ds.Tables[0];
                        DropDownList1.DataTextField = "DESCRIPCION";
                        DropDownList1.DataValueField = "ESTADO";
                        DropDownList1.DataBind();
                    }
                }
                else
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR :  ESTADOS VISUALIZACCIÓN BANDEJA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  ESTADOS VISUALIZACCIÓN BANDEJA");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  ESTADOS VISUALIZACCIÓN BANDEJA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  ESTADOS VISUALIZACCIÓN BANDEJA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }


            try
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                DataSet ds = ((new clsComprasBandeja(objGen)).EstadosBandejaEnvia("2", out sError));
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        DropDownList DropDownList1 = (DropDownList)e.Row.FindControl("ddlEstadoEnviaGRDFACTPENDLST");
                        DropDownList1.DataSource = ds.Tables[0];
                        DropDownList1.DataTextField = "DESCRIPCION";
                        DropDownList1.DataValueField = "ESTADO";
                        DropDownList1.DataBind();
                    }
                }
                else
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR :  ESTADOS ENVIA BANDEJA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  ESTADOS ENVIA BANDEJA");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }

                DataSet dsCrit = ((new clsComprasBandeja(objGen)).EstadosBandejaEnvia("7", out sError));
                if (sError.Length == 0)
                {
                    if (dsCrit.Tables[0].Rows.Count > 0)
                    {
                        DropDownList DropDownList1 = (DropDownList)e.Row.FindControl("ddlCriterio");
                        DropDownList1.DataSource = dsCrit.Tables[0];
                        DropDownList1.DataTextField = "DESCRIPCION";
                        DropDownList1.DataValueField = "ESTADO";
                        DropDownList1.DataBind();
                    }
                }
                else
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR :  ESTADOS ENVIA BANDEJA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  ESTADOS ENVIA BANDEJA");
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


                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  ESTADOS ENVIA BANDEJA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  ESTADOS ENVIA BANDEJA");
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

    protected void chkSeleccionaPend_CheckedChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        try
        {
            string sNumRegistro = this.grdListaFactPendientes.TabIndex.ToString();

            for (int i = 0; i < grdListaFactPendientes.Rows.Count; i++)
            {
                if (((CheckBox)grdListaFactPendientes.Rows[i].FindControl("chkSeleccionaPend")).Checked == true)
                {
                    ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlEstadoEnviaGRDFACTPENDLST")).Enabled = true;
                    ((TextBox)grdListaFactPendientes.Rows[i].FindControl("txtObservacionesGRDFACTPENDLST")).Enabled = true;
                    ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlDepCodigoGRDFACTPENDLST")).Enabled = true;
                    ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlUsuariosGRDFACTPENDLST")).Enabled = true;
                    ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlCriterio")).Enabled = true;

                    if (((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlEstadoEnviaGRDFACTPENDLST")).SelectedValue != "R")
                    {
                        ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlDepCodigoGRDFACTPENDLST")).Enabled = false;
                        ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlUsuariosGRDFACTPENDLST")).Enabled = false;

                        /*((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlDepCodigoGRDFACTPENDLST")).SelectedValue = "99";
                        ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlUsuariosGRDFACTPENDLST")).Items.Clear();*/
                    }

                    SeleccionDepFactTranPago(i, out sMensajeError, out sEtiqueta);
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
                else
                {
                    ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlEstadoEnviaGRDFACTPENDLST")).Enabled = false;
                    ((TextBox)grdListaFactPendientes.Rows[i].FindControl("txtObservacionesGRDFACTPENDLST")).Enabled = false;
                    ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlDepCodigoGRDFACTPENDLST")).Enabled = false;
                    ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlUsuariosGRDFACTPENDLST")).Enabled = false;
                    ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlCriterio")).Enabled = false;

                    ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlEstadoEnviaGRDFACTPENDLST")).SelectedIndex = 0;
                    ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlDepCodigoGRDFACTPENDLST")).Items.Clear();
                    ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlUsuariosGRDFACTPENDLST")).Items.Clear();

                    ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlCriterio")).SelectedValue = "NN";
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


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTA FACTURAS PENDIENTES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTA FACTURAS PENDIENTES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlEstadoEnviaGRDFACTPENDLST_SelectedIndexChanged(object sender, EventArgs e)
    {

        string sMensajeError, sEtiqueta;
        for (int i = 0; i < grdListaFactPendientes.Rows.Count; i++)
        {
            if (((CheckBox)grdListaFactPendientes.Rows[i].FindControl("chkSeleccionaPend")).Checked == true)
            {
                if (((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlEstadoEnviaGRDFACTPENDLST")).SelectedValue != "R")
                {
                    ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlDepCodigoGRDFACTPENDLST")).Enabled = true;
                    ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlUsuariosGRDFACTPENDLST")).Enabled = true;

                    /*((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlDepCodigoGRDFACTPENDLST")).SelectedValue = "99";
                    ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlUsuariosGRDFACTPENDLST")).Items.Clear();*/

                    if (((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlEstadoEnviaGRDFACTPENDLST")).SelectedValue == "C" ||
                        ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlEstadoEnviaGRDFACTPENDLST")).SelectedValue == "S")
                    {
                        ListadoDepBandejaPend(i, ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlEstadoEnviaGRDFACTPENDLST")).SelectedValue, out sMensajeError, out sEtiqueta);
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
                    else
                    {
                        ListaDepFactTranPago(i, out sMensajeError, out sEtiqueta);
                        if (sError.Length != 0)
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

                        //((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlDepCodigoGRDFACTPENDLST")).SelectedValue = ((Label)grdListaFactPendientes.Rows[i].FindControl("lblDepOrigenCodigoGRDFACTPENDLST")).Text;

                        ListaUsuarioFactTranPago(i, out sMensajeError, out sEtiqueta);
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

                        //((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlUsuariosGRDFACTPENDLST")).SelectedValue = ((Label)grdListaFactPendientes.Rows[i].FindControl("lblCodigoUsuarioTransferidoGRDFACTPENDLST")).Text;
                    }

                    ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlCriterio")).Enabled = true;
                    ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlCriterio")).SelectedValue = "NN";
                }
                else
                {
                    if (((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlEstadoEnviaGRDFACTPENDLST")).SelectedValue == "R")
                        ddlUsuariosGRDFACTPENDLST_SelectedIndexChanged(null, null);



                    ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlDepCodigoGRDFACTPENDLST")).Enabled = true;
                    ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlUsuariosGRDFACTPENDLST")).Enabled = true;


                    //

                    /*((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlDepCodigoGRDFACTPENDLST")).SelectedValue = "99";
                    ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlUsuariosGRDFACTPENDLST")).Items.Clear();*/

                    /*ListadoDepBandejaPend(i, ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlEstadoEnviaGRDFACTPENDLST")).SelectedValue, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length != 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                        return;
                    }*/

                    ListaDepFactTranPago(i, out sMensajeError, out sEtiqueta);
                    if (sError.Length != 0)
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

                    //((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlDepCodigoGRDFACTPENDLST")).SelectedValue = ((Label)grdListaFactPendientes.Rows[i].FindControl("lblDepOrigenCodigoGRDFACTPENDLST")).Text;

                    ListaUsuarioFactTranPago(i, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length != 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                        return;
                    }

                    ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlCriterio")).Enabled = false;
                    ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlCriterio")).SelectedValue = "MS";

                    //((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlUsuariosGRDFACTPENDLST")).SelectedValue = ((Label)grdListaFactPendientes.Rows[i].FindControl("lblCodigoUsuarioTransferidoGRDFACTPENDLST")).Text;
                }
            }
        }
    }

    protected void ddlDepCodigoGRDFACTPENDLST_SelectedIndexChanged(object sender, EventArgs e)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        try
        {
            for (int i = 0; i < grdListaFactPendientes.Rows.Count; i++)
            {
                if (((CheckBox)grdListaFactPendientes.Rows[i].FindControl("chkSeleccionaPend")).Checked == true)
                {
                    DataSet ds = ((new clsComprasBandeja(objGen)).ListaUsuariosDep(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                         ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlDepCodigoGRDFACTPENDLST")).SelectedValue, out sError));
                    if (sError.Length == 0)
                    {
                        ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlUsuariosGRDFACTPENDLST")).Items.Clear();
                        DropDownList DropDownList1 = ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlUsuariosGRDFACTPENDLST"));
                        DropDownList1.DataSource = ds.Tables[0];
                        DropDownList1.DataTextField = "USU_NOMBRES";
                        DropDownList1.DataValueField = "CODIGO_USUARIO";
                        DropDownList1.DataBind();
                    }
                    else
                    {

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR :  CARGAR USUARIOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  CARGAR USUARIOS");
                            return;
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                            return;
                        }
                    }

                    if (((CheckBox)grdListaFactPendientes.Rows[i].FindControl("chkSeleccionaPend")).Checked == true &&
                        ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlEstadoEnviaGRDFACTPENDLST")).SelectedValue == "R")
                        ddlUsuariosGRDFACTPENDLST_SelectedIndexChanged(null, null);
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


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  CARGAR USUARIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  CARGAR USUARIOS");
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
        string sPVError, sMensajeError, sEtiqueta, sCodigoError;
        try
        {
            DataTable dtT = new DataTable();

            dtT.Columns.Add("PROV_CODIGO");
            dtT.Columns.Add("FECHA_FACTURA");
            dtT.Columns.Add("VALOR_TOTAL");
            dtT.Columns.Add("DEP_CODIGO");
            dtT.Columns.Add("OBSERVACIONES");
            dtT.Columns.Add("NOMBRE_ARCHIVO");
            dtT.Columns.Add("ESTADO");
            dtT.Columns.Add("NUMERO_FACTURA");
            dtT.Columns.Add("USUARIO_AUTORIZA");
            dtT.Columns.Add("NUMERO_AUTORIZA");
            dtT.Columns.Add("REGISTRADO");
            dtT.Columns.Add("PDF_RIDE", typeof(byte[]));
            dtT.Columns.Add("ACT_CODIGO_TRAMITE_COMP");
            dtT.Columns.Add("ID");
            dtT.Columns.Add("SUM_COD_TRAMITE_COMP");
            dtT.Columns.Add("CRITERIO");
            dtT.Columns.Add("COD_CONCEPTO_RECFACT");
            dtT.Columns.Add("PROV_NOMBRES_RAZON_SOC");

            for (int i = 0; i < grdListaFactPendientes.Rows.Count; i++)
            {

                if (((CheckBox)grdListaFactPendientes.Rows[i].FindControl("chkSeleccionaPend")).Checked == true)
                {
                    if (((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlCriterio")).SelectedValue == "NN")
                    {
                        OKMessageBox1.ShowMessage("Tiene que seleccionar el Criterio para continuar con el tramite de pago...");
                        return;
                    }

                    if (((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlEstadoEnviaGRDFACTPENDLST")).SelectedValue != "R")
                    {
                        if (((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlDepCodigoGRDFACTPENDLST")).SelectedValue.Length == 0 ||
                             ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlDepCodigoGRDFACTPENDLST")).SelectedValue == "99")
                        {
                            OKMessageBox1.ShowMessage("No existe el codigo del departamento o no esta definido.<br>" +
                                                      "# Factura: " + ((Label)grdListaFactPendientes.Rows[i].FindControl("lblNumeroFacturaGRDFACTPENDLST")).Text + "<br>" +
                                                      "Proveedor: " + ((Label)grdListaFactPendientes.Rows[i].FindControl("lblCodigoProveedorGRDFACTPENDLST")).Text + " " +
                                                                      ((Label)grdListaFactPendientes.Rows[i].FindControl("lblNombreProveedorGRDFACTPENDLST")).Text);
                            return;
                        }

                        if (((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlUsuariosGRDFACTPENDLST")).SelectedValue.Length == 0)
                        {
                            OKMessageBox1.ShowMessage("No existe el codigo del Usuario.<br>" +
                                                      "# Factura: " + ((Label)grdListaFactPendientes.Rows[i].FindControl("lblNumeroFacturaGRDFACTPENDLST")).Text + "<br>" +
                                                      "Proveedor: " + ((Label)grdListaFactPendientes.Rows[i].FindControl("lblCodigoProveedorGRDFACTPENDLST")).Text + " " +
                                                                      ((Label)grdListaFactPendientes.Rows[i].FindControl("lblNombreProveedorGRDFACTPENDLST")).Text);
                            return;
                        }
                    }


                    if (((TextBox)grdListaFactPendientes.Rows[i].FindControl("txtObservacionesGRDFACTPENDLST")).Text.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("Tiene que ingresar las observaciones.<br>" +
                                                  "# Factura: " + ((Label)grdListaFactPendientes.Rows[i].FindControl("lblNumeroFacturaGRDFACTPENDLST")).Text + "<br>" +
                                                  "Proveedor: " + ((Label)grdListaFactPendientes.Rows[i].FindControl("lblCodigoProveedorGRDFACTPENDLST")).Text + " " +
                                                                  ((Label)grdListaFactPendientes.Rows[i].FindControl("lblNombreProveedorGRDFACTPENDLST")).Text);
                        return;
                    }

                    DataRow dw = dtT.NewRow();

                    dw["PROV_CODIGO"] = ((Label)grdListaFactPendientes.Rows[i].FindControl("lblCodigoProveedorGRDFACTPENDLST")).Text;
                    dw["FECHA_FACTURA"] = ((Label)grdListaFactPendientes.Rows[i].FindControl("lblFechaFacturaGRDFACTPENDLST")).Text;
                    dw["VALOR_TOTAL"] = ((Label)grdListaFactPendientes.Rows[i].FindControl("lblValorTotalGRDFACTPENDLST")).Text;
                    dw["DEP_CODIGO"] = ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlDepCodigoGRDFACTPENDLST")).SelectedValue;
                    dw["OBSERVACIONES"] = ((TextBox)grdListaFactPendientes.Rows[i].FindControl("txtObservacionesGRDFACTPENDLST")).Text;
                    dw["NOMBRE_ARCHIVO"] = "";
                    dw["ESTADO"] = ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlEstadoEnviaGRDFACTPENDLST")).SelectedValue;
                    dw["NUMERO_FACTURA"] = ((Label)grdListaFactPendientes.Rows[i].FindControl("lblNumeroFacturaGRDFACTPENDLST")).Text;
                    dw["USUARIO_AUTORIZA"] = ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlUsuariosGRDFACTPENDLST")).SelectedValue;
                    dw["NUMERO_AUTORIZA"] = ((Label)grdListaFactPendientes.Rows[i].FindControl("lblNumeroAutorizacionGRDFACTPENDLST")).Text;
                    dw["REGISTRADO"] = "S";
                    dw["PDF_RIDE"] = null;
                    dw["ACT_CODIGO_TRAMITE_COMP"] = "-1";
                    dw["ID"] = "-1";
                    dw["SUM_COD_TRAMITE_COMP"] = "-1";
                    dw["CRITERIO"] = ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlCriterio")).SelectedValue;
                    dw["COD_CONCEPTO_RECFACT"] = "0";
                    dw["PROV_NOMBRES_RAZON_SOC"] = ((Label)grdListaFactPendientes.Rows[i].FindControl("lblNombreProveedorGRDFACTPENDLST")).Text;
                    dtT.Rows.Add(dw);
                }
            }

            if (dtT.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que seleccionar por lo menos una factura...");
                return;
            }

            if ((new clsComprasBandeja((objGeneral)Session["servidor"])).IngresoActulizaFacturas(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                 ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                                 dtT, out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                    {
                    string sErrorMensajes = "";
                    if (!(new clsComprasBandeja((objGeneral)Session["servidor"])).ActualizarMensajesOperativos(((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                                           dtT,
                                                                                                           out sErrorMensajes))
                    {
                        OKMessageBox1.ShowMessage("Error al actualizar mensaje: " + sErrorMensajes);
                        return;
                    }
                    else
                    {
                        log.Error("TODO OK DIANA");
                        #region Envio mensaje a Whatsapp una vez guardada la Actualizacion de registros.
                        for (int i = 0; i < dtT.Rows.Count; i++)
                        {
                            /// solo para autorizar se envia
                            List<clsVariablesWh> sVariablesProvee = new List<clsVariablesWh>();

                        ///OBTENEGO EL NUMERO DE CELULAR DE USUARIO SELECCIONADO
                        objGeneral objGen = (objGeneral)Session["servidor"];
                        objUsario objUse = (objUsario)Session["usuarios"];

                        DataSet dtCelUsu = ((new clsCompras(objGen)).CargaDatosSQL("SELECT  nvl(substr(usu_telefono,2),999999999) usu_telefono "
                                                                        + "FROM sifv_usuarios_sistema "
                                                                        + "WHERE codigo_empresa =1 "
                                                                        + "AND tipo_usuario     ='F' AND estado='A' "
                                                                        + "and codigo_usuario   = " + dtT.Rows[i]["USUARIO_AUTORIZA"].ToString(), out sError));

                        if (dtT.Rows[i]["ESTADO"].ToString() == "R")
                        {
                            //Genero passToHash
                            string hashedPassword = BCrypt.Net.BCrypt.HashPassword("223" + "aprobacion_facturas2" + "WHA" + "593" + dtCelUsu.Tables[0].Rows[0]["usu_telefono"].ToString() + "0Ht1DS2PF8");

                            clsParametrosWhatsapp sVariables = new clsParametrosWhatsapp();

                            //ARMADO DE ESTRUCTURA JSON
                            sVariables.codCliente = "223";
                            sVariables.template = "aprobacion_facturas2";
                            sVariables.canal = "WHA";
                            sVariables.seguro = hashedPassword;
                            sVariables.idioma = "ES";
                            sVariables.to = "593" + dtCelUsu.Tables[0].Rows[0]["usu_telefono"].ToString(); //numero celular de Usuario al que se transfiere  factura autorizada


                            sVariablesProvee.Add(new clsVariablesWh()
                            {
                                text = dtT.Rows[i]["NUMERO_FACTURA"].ToString(), //Numero de fatura,

                            });

                            sVariablesProvee.Add(new clsVariablesWh()
                            {
                                text = dtT.Rows[i]["PROV_CODIGO"].ToString() + " - " + dtT.Rows[i]["PROV_NOMBRES_RAZON_SOC"].ToString(),

                            });

                            sVariablesProvee.Add(new clsVariablesWh()
                            {
                                text = Convert.ToDecimal(dtT.Rows[i]["VALOR_TOTAL"].ToString()).ToString("###,###.00"),

                            });

                            sVariables.variables = sVariablesProvee;
                            var sDatosRequest = new JavaScriptSerializer().Serialize(sVariables);

                            //*****CONSUMO DEL WEB SERVICES DE MENSAJERIA WHATSAPP 
                            //(new clsWSWhatsapp()).WSConsumoWhatsapp("https://www.mensajea.chat/IN/API/enviarTemplate.php", sDatosRequest, out sCodigoError, out sMensajeError);
                            //if (sMensajeError.Length == 0)
                            //{

                            //}
                            //una vex enviado el mensaje se setea las variables
                            sVariables.variables.Clear();
                            }
                        }
                        #endregion

                        if (dtT.Rows[0]["ESTADO"].ToString() == "R")
                        {
                            ListadoFacturas(grdFacturasAutorizaciones, "R", out sMensajeError, out sEtiqueta);
                        }

                        ListadoFacturas(grdListaFactPendientes, "T", out sMensajeError, out sEtiqueta);
                        if (sMensajeError.Length == 0)
                            OKMessageBox1.ShowMessage("Las Facturas se guardaron exitosamente.");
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
                else
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD :  GUARDAR FACTURAS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD :  GUARDAR FACTURAS");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR :  GUARDAR FACTURAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  GUARDAR FACTURAS");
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


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  GUARDAR FACTURAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  GUARDAR FACTURAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void chkSeleccionaAuto_CheckedChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        try
        {
            for (int i = 0; i < grdFacturasAutorizaciones.Rows.Count; i++)
            {
                if (((CheckBox)grdFacturasAutorizaciones.Rows[i].FindControl("chkSeleccionaAuto")).Checked == true)
                {
                    ((DropDownList)grdFacturasAutorizaciones.Rows[i].FindControl("ddlEstadoEnviaGRDFACTAUTO")).Enabled = true;
                    ((TextBox)grdFacturasAutorizaciones.Rows[i].FindControl("txtObservacionesGRDFACTAUTO")).Enabled = true;
                    ((DropDownList)grdFacturasAutorizaciones.Rows[i].FindControl("ddlDepCodigoGRDFACTAUTO")).Enabled = true;
                    ((DropDownList)grdFacturasAutorizaciones.Rows[i].FindControl("ddlUsuariosGRDFACTAUTO")).Enabled = true;
                    ((DropDownList)grdFacturasAutorizaciones.Rows[i].FindControl("ddlCriterioAutorizacion")).Enabled = true;

                    if (((DropDownList)grdFacturasAutorizaciones.Rows[i].FindControl("ddlEstadoEnviaGRDFACTAUTO")).SelectedValue == "N")
                    {
                        ((DropDownList)grdFacturasAutorizaciones.Rows[i].FindControl("ddlDepCodigoGRDFACTAUTO")).Enabled = false;
                        ((DropDownList)grdFacturasAutorizaciones.Rows[i].FindControl("ddlUsuariosGRDFACTAUTO")).Enabled = false;
                        ((DropDownList)grdFacturasAutorizaciones.Rows[i].FindControl("ddlCriterioAutorizacion")).Enabled = false;

                        ((DropDownList)grdFacturasAutorizaciones.Rows[i].FindControl("ddlDepCodigoGRDFACTAUTO")).SelectedValue = "99";
                        ((DropDownList)grdFacturasAutorizaciones.Rows[i].FindControl("ddlUsuariosGRDFACTAUTO")).Items.Clear();
                    }

                    SeleccionDepartamentos(i, out sMensajeError, out sEtiqueta);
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
                else
                {
                    ((DropDownList)grdFacturasAutorizaciones.Rows[i].FindControl("ddlEstadoEnviaGRDFACTAUTO")).Enabled = false;
                    ((TextBox)grdFacturasAutorizaciones.Rows[i].FindControl("txtObservacionesGRDFACTAUTO")).Enabled = false;
                    ((DropDownList)grdFacturasAutorizaciones.Rows[i].FindControl("ddlDepCodigoGRDFACTAUTO")).Enabled = false;
                    ((DropDownList)grdFacturasAutorizaciones.Rows[i].FindControl("ddlUsuariosGRDFACTAUTO")).Enabled = false;
                    ((DropDownList)grdFacturasAutorizaciones.Rows[i].FindControl("ddlCriterioAutorizacion")).Enabled = false;

                    ((DropDownList)grdFacturasAutorizaciones.Rows[i].FindControl("ddlEstadoEnviaGRDFACTAUTO")).SelectedIndex = 0;
                    ((DropDownList)grdFacturasAutorizaciones.Rows[i].FindControl("ddlUsuariosGRDFACTAUTO")).Items.Clear();
                    ((DropDownList)grdFacturasAutorizaciones.Rows[i].FindControl("ddlDepCodigoGRDFACTAUTO")).Items.Clear();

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


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTA FACTURAS AUTORIZADAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTA FACTURAS AUTORIZADAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlEstadoEnviaGRDFACTAUTO_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string sMensajeError, sEtiqueta;

            for (int i = 0; i < grdFacturasAutorizaciones.Rows.Count; i++)
            {
                if (((CheckBox)grdFacturasAutorizaciones.Rows[i].FindControl("chkSeleccionaAuto")).Checked == true)
                {
                    if (((DropDownList)grdFacturasAutorizaciones.Rows[i].FindControl("ddlEstadoEnviaGRDFACTAUTO")).SelectedValue == "N")
                    {
                        ((DropDownList)grdFacturasAutorizaciones.Rows[i].FindControl("ddlDepCodigoGRDFACTAUTO")).Enabled = false;
                        ((DropDownList)grdFacturasAutorizaciones.Rows[i].FindControl("ddlUsuariosGRDFACTAUTO")).Enabled = false;

                        ListaDepartamentos(i, out sMensajeError, out sEtiqueta);
                        if (sError.Length != 0)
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

                        ((DropDownList)grdFacturasAutorizaciones.Rows[i].FindControl("ddlDepCodigoGRDFACTAUTO")).SelectedValue = ((Label)grdFacturasAutorizaciones.Rows[i].FindControl("lblDepOrigenCodigoGRDFACTAUTO")).Text;

                        ListaUsuario(i, out sMensajeError, out sEtiqueta);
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

                        ((DropDownList)grdFacturasAutorizaciones.Rows[i].FindControl("ddlUsuariosGRDFACTAUTO")).SelectedValue = ((Label)grdFacturasAutorizaciones.Rows[i].FindControl("lblCodigoUsuarioTransferidoGRDFACTAUTO")).Text;
                    }
                    else
                    {
                        ((DropDownList)grdFacturasAutorizaciones.Rows[i].FindControl("ddlDepCodigoGRDFACTAUTO")).Enabled = true;
                        ((DropDownList)grdFacturasAutorizaciones.Rows[i].FindControl("ddlUsuariosGRDFACTAUTO")).Enabled = true;

                        ListadoDepartamentosBandeja(i, ((DropDownList)grdFacturasAutorizaciones.Rows[i].FindControl("ddlEstadoEnviaGRDFACTAUTO")).SelectedValue, out sMensajeError, out sEtiqueta);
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



            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR ENVIA ESTADO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR ENVIA ESTADO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdFacturasAutorizaciones_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            /*
            try
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                DataSet ds = ((new clsComprasBandeja(objGen)).ListaDepartamentos(((objUsario)Session["usuarios"]).SCodigoEmp, out sError));
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        DropDownList DropDownList1 = (DropDownList)e.Row.FindControl("ddlDepCodigoGRDFACTAUTO");
                        DropDownList1.DataSource = ds.Tables[0];
                        DropDownList1.DataTextField = "DEP_DESCRIPCION";
                        DropDownList1.DataValueField = "DEP_CODIGO";
                        DropDownList1.DataBind();

                        DropDownList1.SelectedValue = "99";
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : CARGAR DEPARTAMENTOS AUTORIZA");
                    return;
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

                OKMessageBox1.ShowMessage("Ha ocurrido un error al momento de cargar los departamentos en el Grid. AUTORIZA." + "<br>" +
                                          "Mensaje de Error: " + ex.Message + "<br>" +
                                          "Número Línea: " + linea + "<br>" +
                                          "Nombre del Archivo: " + fileName + "<br>", "Exception :  CARGAR DEPARTAMENTOS AUTORIZA.");
                return;
            }
            */

            try
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                DataSet ds = ((new clsComprasBandeja(objGen)).EstadosBandejaVisualiza("4", out sError));
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        DropDownList DropDownList1 = (DropDownList)e.Row.FindControl("ddlEstadoVisualizaGRDFACTAUTO");
                        DropDownList1.DataSource = ds.Tables[0];
                        DropDownList1.DataTextField = "DESCRIPCION";
                        DropDownList1.DataValueField = "ESTADO";
                        DropDownList1.DataBind();
                    }
                }
                else
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR :  ESTADOS VISUALIZACCIÓN BANDEJA AUTORIZA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  ESTADOS VISUALIZACCIÓN BANDEJA AUTORIZA");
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


                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  ESTADOS VISUALIZACCIÓN BANDEJA AUTORIZA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  ESTADOS VISUALIZACCIÓN BANDEJA AUTORIZA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }


            try
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                DataSet ds = ((new clsComprasBandeja(objGen)).EstadosBandejaEnvia("4", out sError));
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        DropDownList DropDownList1 = (DropDownList)e.Row.FindControl("ddlEstadoEnviaGRDFACTAUTO");
                        DropDownList1.DataSource = ds.Tables[0];
                        DropDownList1.DataTextField = "DESCRIPCION";
                        DropDownList1.DataValueField = "ESTADO";
                        DropDownList1.DataBind();
                    }
                }
                else
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR :  ESTADOS ENVIA BANDEJA AUTORIZA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  ESTADOS ENVIA BANDEJA AUTORIZA");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }

                DataSet dsCrit = ((new clsComprasBandeja(objGen)).EstadosBandejaEnvia("7", out sError));
                if (sError.Length == 0)
                {
                    if (dsCrit.Tables[0].Rows.Count > 0)
                    {
                        DropDownList DropDownList1 = (DropDownList)e.Row.FindControl("ddlCriterioAutorizacion");
                        DropDownList1.DataSource = dsCrit.Tables[0];
                        DropDownList1.DataTextField = "DESCRIPCION";
                        DropDownList1.DataValueField = "ESTADO";
                        DropDownList1.SelectedValue = ((Label)e.Row.FindControl("lblCriterioAutorizacion")).Text;
                        DropDownList1.DataBind();
                    }
                }
                else
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR :  ESTADOS ENVIA BANDEJA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  ESTADOS ENVIA BANDEJA");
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


                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  ESTADOS ENVIA BANDEJA AUTORIZA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  ESTADOS ENVIA BANDEJA AUTORIZA");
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

    protected void btnGuardarFactAuto_Click(object sender, EventArgs e)
    {
        string sPVError, sMensajeError, sEtiqueta;
        try
        {
            DataTable dtT = new DataTable();

            dtT.Columns.Add("PROV_CODIGO");
            dtT.Columns.Add("FECHA_FACTURA");
            dtT.Columns.Add("VALOR_TOTAL");
            dtT.Columns.Add("DEP_CODIGO");
            dtT.Columns.Add("OBSERVACIONES");
            dtT.Columns.Add("NOMBRE_ARCHIVO");
            dtT.Columns.Add("ESTADO");
            dtT.Columns.Add("NUMERO_FACTURA");
            dtT.Columns.Add("USUARIO_AUTORIZA");
            dtT.Columns.Add("NUMERO_AUTORIZA");
            dtT.Columns.Add("REGISTRADO");
            dtT.Columns.Add("PDF_RIDE", typeof(byte[]));
            dtT.Columns.Add("ACT_CODIGO_TRAMITE_COMP");
            dtT.Columns.Add("ID");
            dtT.Columns.Add("SUM_COD_TRAMITE_COMP");
            dtT.Columns.Add("CRITERIO");
            dtT.Columns.Add("COD_CONCEPTO_RECFACT");

            for (int i = 0; i < grdFacturasAutorizaciones.Rows.Count; i++)
            {
                if (((CheckBox)grdFacturasAutorizaciones.Rows[i].FindControl("chkSeleccionaAuto")).Checked == true)
                {
                    if (((DropDownList)grdFacturasAutorizaciones.Rows[i].FindControl("ddlCriterioAutorizacion")).SelectedValue == "NN")
                    {
                        OKMessageBox1.ShowMessage("No puede cambiar el Criterio a Criterio (-------------------).");
                        return;
                    }

                    if (((DropDownList)grdFacturasAutorizaciones.Rows[i].FindControl("ddlEstadoEnviaGRDFACTAUTO")).SelectedValue == "A")
                    {
                        if (((DropDownList)grdFacturasAutorizaciones.Rows[i].FindControl("ddlDepCodigoGRDFACTAUTO")).SelectedValue.Length == 0 ||
                             ((DropDownList)grdFacturasAutorizaciones.Rows[i].FindControl("ddlDepCodigoGRDFACTAUTO")).SelectedValue == "99")
                        {
                            OKMessageBox1.ShowMessage("No existe el codigo del departamento o no esta definido.<br>" +
                                                      "# Factura: " + ((Label)grdFacturasAutorizaciones.Rows[i].FindControl("lblNumeroFacturaGRDFACTAUTO")).Text + "<br>" +
                                                      "Proveedor: " + ((Label)grdFacturasAutorizaciones.Rows[i].FindControl("lblCodigoProveedorGRDFACTAUTO")).Text + " " +
                                                                      ((Label)grdFacturasAutorizaciones.Rows[i].FindControl("lblNombreProveedorGRDFACTAUTO")).Text);
                            return;
                        }

                        if (((DropDownList)grdFacturasAutorizaciones.Rows[i].FindControl("ddlUsuariosGRDFACTAUTO")).SelectedValue.Length == 0)
                        {
                            OKMessageBox1.ShowMessage("No existe el codigo del Usuario.<br>" +
                                                      "# Factura: " + ((Label)grdFacturasAutorizaciones.Rows[i].FindControl("lblNumeroFacturaGRDFACTAUTO")).Text + "<br>" +
                                                      "Proveedor: " + ((Label)grdFacturasAutorizaciones.Rows[i].FindControl("lblCodigoProveedorGRDFACTAUTO")).Text + " " +
                                                                      ((Label)grdFacturasAutorizaciones.Rows[i].FindControl("lblNombreProveedorGRDFACTAUTO")).Text);
                            return;
                        }
                    }


                    if (((TextBox)grdFacturasAutorizaciones.Rows[i].FindControl("txtObservacionesGRDFACTAUTO")).Text.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("Tiene que ingresar las observaciones.<br>" +
                                                  "# Factura: " + ((Label)grdFacturasAutorizaciones.Rows[i].FindControl("lblNumeroFacturaGRDFACTAUTO")).Text + "<br>" +
                                                  "Proveedor: " + ((Label)grdFacturasAutorizaciones.Rows[i].FindControl("lblCodigoProveedorGRDFACTAUTO")).Text + " " +
                                                                  ((Label)grdFacturasAutorizaciones.Rows[i].FindControl("lblNombreProveedorGRDFACTAUTO")).Text);
                        return;
                    }

                    DataRow dw = dtT.NewRow();

                    dw["PROV_CODIGO"] = ((Label)grdFacturasAutorizaciones.Rows[i].FindControl("lblCodigoProveedorGRDFACTAUTO")).Text;
                    dw["FECHA_FACTURA"] = ((Label)grdFacturasAutorizaciones.Rows[i].FindControl("lblFechaFacturaGRDFACTAUTO")).Text;
                    dw["VALOR_TOTAL"] = ((Label)grdFacturasAutorizaciones.Rows[i].FindControl("lblValorTotalGRDFACTAUTO")).Text;
                    dw["DEP_CODIGO"] = ((DropDownList)grdFacturasAutorizaciones.Rows[i].FindControl("ddlDepCodigoGRDFACTAUTO")).SelectedValue;
                    dw["OBSERVACIONES"] = ((TextBox)grdFacturasAutorizaciones.Rows[i].FindControl("txtObservacionesGRDFACTAUTO")).Text;
                    dw["NOMBRE_ARCHIVO"] = "";
                    dw["ESTADO"] = ((DropDownList)grdFacturasAutorizaciones.Rows[i].FindControl("ddlEstadoEnviaGRDFACTAUTO")).SelectedValue;
                    dw["NUMERO_FACTURA"] = ((Label)grdFacturasAutorizaciones.Rows[i].FindControl("lblNumeroFacturaGRDFACTAUTO")).Text;
                    dw["USUARIO_AUTORIZA"] = ((DropDownList)grdFacturasAutorizaciones.Rows[i].FindControl("ddlUsuariosGRDFACTAUTO")).SelectedValue;
                    dw["NUMERO_AUTORIZA"] = ((Label)grdFacturasAutorizaciones.Rows[i].FindControl("lblNumeroAutorizacionGRDFACTAUTO")).Text;
                    dw["REGISTRADO"] = "S";
                    dw["PDF_RIDE"] = null;
                    dw["ACT_CODIGO_TRAMITE_COMP"] = "-1";
                    dw["ID"] = "-1";
                    dw["SUM_COD_TRAMITE_COMP"] = "-1";
                    dw["CRITERIO"] = ((DropDownList)grdFacturasAutorizaciones.Rows[i].FindControl("ddlCriterioAutorizacion")).SelectedValue;
                    dw["COD_CONCEPTO_RECFACT"] = "0";

                    dtT.Rows.Add(dw);
                }
            }

            if (dtT.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que seleccionar por lo menos una factura...");
                return;
            }

            if ((new clsComprasBandeja((objGeneral)Session["servidor"])).IngresoActulizaFacturas(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                 ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                                 dtT, out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    string sErrorMensajes = "";
                    if (!(new clsComprasBandeja((objGeneral)Session["servidor"])).ActualizarMensajesOperativos(((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                                           dtT,
                                                                                                           out sErrorMensajes))
                    {
                        OKMessageBox1.ShowMessage("Error al actualizar mensaje: " + sErrorMensajes);
                        return;
                    }
                    else
                    {
                        ListadoFacturas(grdFacturasAutorizaciones, "R", out sMensajeError, out sEtiqueta);
                        if (sMensajeError.Length == 0)
                            OKMessageBox1.ShowMessage("Las Facturas se guardaron exitosamente.");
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
                else
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD :  GUARDAR FACTURAS AUTORIZADAS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD :  GUARDAR FACTURAS AUTORIZADAS");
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
                OKMessageBox1.ShowMessage(sError, "ERROR : GUARDAR FACTURAS AUTORIZADAS");
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR :  GUARDAR FACTURAS AUTORIZADAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  GUARDAR FACTURAS AUTORIZADAS");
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


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  GUARDAR FACTURAS AUTORIZADAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  GUARDAR FACTURAS AUTORIZADAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlDepCodigoGRDFACTAUTO_SelectedIndexChanged(object sender, EventArgs e)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        try
        {
            for (int i = 0; i < grdFacturasAutorizaciones.Rows.Count; i++)
            {
                if (((CheckBox)grdFacturasAutorizaciones.Rows[i].FindControl("chkSeleccionaAuto")).Checked == true)
                {
                    DataSet ds = ((new clsComprasBandeja(objGen)).ListaUsuariosDep(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                         ((DropDownList)grdFacturasAutorizaciones.Rows[i].FindControl("ddlDepCodigoGRDFACTAUTO")).SelectedValue, out sError));
                    if (sError.Length == 0)
                    {
                        ((DropDownList)grdFacturasAutorizaciones.Rows[i].FindControl("ddlUsuariosGRDFACTAUTO")).Items.Clear();
                        DropDownList DropDownList1 = ((DropDownList)grdFacturasAutorizaciones.Rows[i].FindControl("ddlUsuariosGRDFACTAUTO"));
                        DropDownList1.DataSource = ds.Tables[0];
                        DropDownList1.DataTextField = "USU_NOMBRES";
                        DropDownList1.DataValueField = "CODIGO_USUARIO";
                        DropDownList1.DataBind();
                    }
                    else
                    {

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR :  CARGAR USUARIOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  CARGAR USUARIOS");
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
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  CARGAR USUARIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  CARGAR USUARIOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdListaFactPendientes_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "ver_ride")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                string sNumeroFactura = ((Label)grdListaFactPendientes.Rows[rowNum].FindControl("lblNumeroFacturaGRDFACTPENDLST")).Text;
                string sCodigoProveedor = ((Label)grdListaFactPendientes.Rows[rowNum].FindControl("lblCodigoProveedorGRDFACTPENDLST")).Text;
                string tipoFactura = ((Label)grdListaFactPendientes.Rows[rowNum].FindControl("lblTipoFacturaRDFACTPENDLST")).Text;

                IframeDOCUPDF.Attributes["src"] = "PopupPDFRIDE.aspx?sNumeroFactura=" + sNumeroFactura + "&sCodigoProveedor=" + sCodigoProveedor + "&tipoFactura=" + tipoFactura;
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


                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VISUALIZAR RIDE FACTURA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VISUALIZAR RIDE FACTURA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "documentos_add")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());

            string sNumeroFactura = ((Label)grdListaFactPendientes.Rows[rowNum].FindControl("lblNumeroFacturaGRDFACTPENDLST")).Text;
            string sCodigoProveedor = ((Label)grdListaFactPendientes.Rows[rowNum].FindControl("lblCodigoProveedorGRDFACTPENDLST")).Text;
            string sNombreProveedor = ((Label)grdListaFactPendientes.Rows[rowNum].FindControl("lblNombreProveedorGRDFACTPENDLST")).Text;
            string sEstadoFactura = ((DropDownList)grdListaFactPendientes.Rows[rowNum].FindControl("ddlEstadoEnviaGRDFACTPENDLST")).SelectedValue;
            string sDecripEstadoFactura = ((DropDownList)grdListaFactPendientes.Rows[rowNum].FindControl("ddlEstadoEnviaGRDFACTPENDLST")).SelectedItem.Text;
            string tipoFactura = ((Label)grdListaFactPendientes.Rows[rowNum].FindControl("lblTipoFacturaRDFACTPENDLST")).Text;

            IframeDOCUPDF.Attributes["src"] = "PopupImagenesFacturas.aspx?sNumeroFactura=" + sNumeroFactura +
                                                                        "&sCodigoProveedor=" + sCodigoProveedor +
                                                                        "&sNombreProveedor=" + sNombreProveedor.Replace(" ", "_") +
                                                                        "&sEstadoFactura=" + sEstadoFactura +
                                                                        "&sDescripEstadoFactura=" + sDecripEstadoFactura.Replace(" ", "_") +
                                                                        "&ActivaEdicion=" + "S" +
                                                                        "&tipoFactura=" + tipoFactura;
            ModalPopupExtender_DOCUPDF.Show();
        }

        if (e.CommandName == "ver_proforma")
        {
            try
            {
                for (int i = 0; i < grdListaFactPendientes.Rows.Count; i++)
                    grdListaFactPendientes.Rows[i].BackColor = System.Drawing.Color.White;


                int rowNum = int.Parse(e.CommandArgument.ToString());
                grdListaFactPendientes.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;


                string sCodigoProveedor = ((Label)grdListaFactPendientes.Rows[rowNum].FindControl("lblCodigoProveedorGRDFACTPENDLST")).Text;

                if (sCodigoProveedor.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No se puede cargar la documentologia por que no existe el código del proveedor...");
                    return;
                }

                string sCodigoOpcion = "TRAMI_COMP_ACT_FIJOS";
                string sSubCodigo = "ACTFIJO_TRAMITE";
                string sActiva = "I";

                IframeDOCUFIN.Attributes["src"] = "../Documentologia/Documentacion.aspx?CODIGO=" + sCodigoOpcion + "&SUBCODIGO=" + sSubCodigo + "&CODIGO_SOCIO=" + "0" + "&NUMERO_OPERACION=" + sCodigoProveedor + "&ACTIVA=" + sActiva + "&CODIGO_ALTERNO=0";
                ModalPopupExtender_DOCUFIN.Show();

            }
            catch (Exception ex)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DIGITALIZAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DIGITALIZAR");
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

    protected void grdFacturasAutorizaciones_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "ver_ride_au")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                string sNumeroFactura = ((Label)grdFacturasAutorizaciones.Rows[rowNum].FindControl("lblNumeroFacturaGRDFACTAUTO")).Text;
                string sCodigoProveedor = ((Label)grdFacturasAutorizaciones.Rows[rowNum].FindControl("lblCodigoProveedorGRDFACTAUTO")).Text;
                string tipoFactura = ((Label)grdFacturasAutorizaciones.Rows[rowNum].FindControl("lblTipoFacturaGRDFACTAUTO")).Text;

                IframeDOCUPDF.Attributes["src"] = "PopupPDFRIDE.aspx?sNumeroFactura=" + sNumeroFactura + "&sCodigoProveedor=" + sCodigoProveedor + "&tipoFactura=" + tipoFactura;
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


                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VISUALIZAR RIDE AUTORIZACIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VISUALIZAR RIDE AUTORIZACIONES");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "documentos_add_auto")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                string sNumeroFactura = ((Label)grdFacturasAutorizaciones.Rows[rowNum].FindControl("lblNumeroFacturaGRDFACTAUTO")).Text;
                string sCodigoProveedor = ((Label)grdFacturasAutorizaciones.Rows[rowNum].FindControl("lblCodigoProveedorGRDFACTAUTO")).Text;
                string sNombreProveedor = ((Label)grdFacturasAutorizaciones.Rows[rowNum].FindControl("lblNombreProveedorGRDFACTAUTO")).Text;
                string sEstadoFactura = ((DropDownList)grdFacturasAutorizaciones.Rows[rowNum].FindControl("ddlEstadoEnviaGRDFACTAUTO")).SelectedValue;
                string sDecripEstadoFactura = ((DropDownList)grdFacturasAutorizaciones.Rows[rowNum].FindControl("ddlEstadoEnviaGRDFACTAUTO")).SelectedItem.Text;
                string tipoFactura = ((Label)grdFacturasAutorizaciones.Rows[rowNum].FindControl("lblTipoFacturaGRDFACTAUTO")).Text;

                IframeDOCUPDF.Attributes["src"] = "PopupImagenesFacturas.aspx?sNumeroFactura=" + sNumeroFactura +
                                                                            "&sCodigoProveedor=" + sCodigoProveedor +
                                                                            "&sNombreProveedor=" + sNombreProveedor.Replace(" ", "_") +
                                                                            "&sEstadoFactura=" + sEstadoFactura +
                                                                            "&sDescripEstadoFactura=" + sDecripEstadoFactura.Replace(" ", "_") +
                                                                            "&ActivaEdicion=" + "S" +
                                                                            "&tipoFactura=" + tipoFactura;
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


                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : AGREGAR DOCUMENTOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : AGREGAR DOCUMENTOS");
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

    protected void chkSeleccionaFactNeg_CheckedChanged(object sender, EventArgs e)
    {

    }

    protected void ddlEstadoEnviaGRDFACTNEG_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void ddlUsuariosGRDFACTPENDLST_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        try
        {

            for (int i = 0; i < grdListaFactPendientes.Rows.Count; i++)
            {
                if (((CheckBox)grdListaFactPendientes.Rows[i].FindControl("chkSeleccionaPend")).Checked == true &&
                    ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlEstadoEnviaGRDFACTPENDLST")).SelectedValue == "R")
                {
                    ValidaUsuario(((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlUsuariosGRDFACTPENDLST")).SelectedValue.Length == 0 ? "-1" : ((DropDownList)grdListaFactPendientes.Rows[i].FindControl("ddlUsuariosGRDFACTPENDLST")).SelectedValue, ((Label)grdListaFactPendientes.Rows[i].FindControl("lblValorTotalGRDFACTPENDLST")).Text, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length != 0)
                    {
                        btnGuardar.Enabled = false;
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
                        btnGuardar.Enabled = true;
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


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR USUARIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR USUARIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdListaFactPendientes_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdListaFactPendientes.PageIndex = e.NewPageIndex;
        DisplayCurrentPage();
    }

    private void DisplayCurrentPage()
    {
        string sMensajeError, sEtiqueta;
        ListadoFacturas(grdListaFactPendientes, "T", out sMensajeError, out sEtiqueta);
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

    protected void grdFacturasAutorizaciones_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdFacturasAutorizaciones.PageIndex = e.NewPageIndex;
        DisplayCurrentPage1();

    }

    private void DisplayCurrentPage1()
    {
        string sMensajeError, sEtiqueta;
        ListadoFacturas(grdFacturasAutorizaciones, "R", out sMensajeError, out sEtiqueta);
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

    protected void grdFactNegadas_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdFactNegadas.PageIndex = e.NewPageIndex;
        DisplayCurrentPage2();

    }
    private void DisplayCurrentPage2()
    {
        string sMensajeError, sEtiqueta;
        ListadoFacturas(grdFactNegadas, "N", out sMensajeError, out sEtiqueta);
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