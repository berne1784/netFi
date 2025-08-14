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
using CapaDeValidacion;

public partial class Compras_BandejaContabilidad : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "BANDEJA_PAGOS_FACTURAS";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            TabContainer1.ActiveTabIndex = 0;

            string sMensajeError, sEtiqueta;

            ListadoFacturas(grdFactAutorizadas, "A", out sMensajeError, out sEtiqueta);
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

            ListaEstados(out sMensajeError, out sEtiqueta);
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

            rblTipoBusqueda_SelectedIndexChanged(null, null);
        }

    }

    private void ListaEstados(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        string sPV_Error;
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = ((new clsComprasBandeja(objGen)).ListaEstados(out sPV_Error, out sError));
            if (sError.Length == 0)
            {
                ddlEstados.DataValueField = "ESTADO";
                ddlEstados.DataTextField = "DESCRIPCION";

                ddlEstados.DataSource = ds.Tables[0];
                ddlEstados.DataBind();

            }
            else
            {
                sEtiqueta = "ERROR : LISTA ESTADOS";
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

            sEtiqueta = "Exception : LISTA ESTADOS";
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
            if (((CheckBox)grdFactAutorizadas.Rows[sNumRow].FindControl("chkSeleccionaAuto")).Checked == true)
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                DataSet ds = ((new clsComprasBandeja(objGen)).ListaDepartamentos(((objUsario)Session["usuarios"]).SCodigoEmp, out sError));
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {

                        ((DropDownList)grdFactAutorizadas.Rows[sNumRow].FindControl("ddlDepCodigoGRDFACTAUTO")).Items.Clear();
                        DropDownList DropDownList1 = ((DropDownList)grdFactAutorizadas.Rows[sNumRow].FindControl("ddlDepCodigoGRDFACTAUTO"));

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

    private void ListaUsuario(int sNumRow, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            if (((CheckBox)grdFactAutorizadas.Rows[sNumRow].FindControl("chkSeleccionaAuto")).Checked == true)
            {
                DataSet ds = ((new clsComprasBandeja(objGen)).ListaUsuariosDep(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                     ((DropDownList)grdFactAutorizadas.Rows[sNumRow].FindControl("ddlDepCodigoGRDFACTAUTO")).SelectedValue, out sError));
                if (sError.Length == 0)
                {
                    ((DropDownList)grdFactAutorizadas.Rows[sNumRow].FindControl("ddlUsuariosGRDFACTAUTO")).Items.Clear();
                    DropDownList DropDownList1 = ((DropDownList)grdFactAutorizadas.Rows[sNumRow].FindControl("ddlUsuariosGRDFACTAUTO"));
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
    protected void chkSeleccionaAuto_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            for (int i = 0; i < grdFactAutorizadas.Rows.Count; i++)
            {
                if (((CheckBox)grdFactAutorizadas.Rows[i].FindControl("chkSeleccionaAuto")).Checked == true)
                {
                    ((DropDownList)grdFactAutorizadas.Rows[i].FindControl("ddlEstadoEnviaGRDFACTAUTO")).Enabled = true;
                    ((TextBox)grdFactAutorizadas.Rows[i].FindControl("txtObservacionesGRDFACTAUTO")).Enabled = true;
                }
                else
                {
                    ((DropDownList)grdFactAutorizadas.Rows[i].FindControl("ddlEstadoEnviaGRDFACTAUTO")).Enabled = false;
                    ((TextBox)grdFactAutorizadas.Rows[i].FindControl("txtObservacionesGRDFACTAUTO")).Enabled = false;

                    ((DropDownList)grdFactAutorizadas.Rows[i].FindControl("ddlEstadoEnviaGRDFACTAUTO")).SelectedIndex = 0;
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

           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR FACTURAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR FACTURAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdFactAutorizadas_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            try
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                DataSet ds = ((new clsComprasBandeja(objGen)).EstadosBandejaVisualiza("3", out sError));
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


                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  ESTADOS VISUALIZACCIÓN BANDEJA AUTORIZA", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
                DataSet ds = ((new clsComprasBandeja(objGen)).EstadosBandejaEnvia("3", out sError));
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

                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  ESTADOS ENVIA BANDEJA AUTORIZA", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    protected void btnGuardarAutorizados_Click(object sender, EventArgs e)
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

            for (int i = 0; i < grdFactAutorizadas.Rows.Count; i++)
            {
                if (((CheckBox)grdFactAutorizadas.Rows[i].FindControl("chkSeleccionaAuto")).Checked == true)
                {
                    if (((TextBox)grdFactAutorizadas.Rows[i].FindControl("txtObservacionesGRDFACTAUTO")).Text.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("Tiene que ingresar las observaciones.<br>" +
                                                  "# Factura: " + ((Label)grdFactAutorizadas.Rows[i].FindControl("lblNumeroFacturaGRDFACTAUTO")).Text + "<br>" +
                                                  "Proveedor: " + ((Label)grdFactAutorizadas.Rows[i].FindControl("lblCodigoProveedorGRDFACTAUTO")).Text + " " +
                                                                  ((Label)grdFactAutorizadas.Rows[i].FindControl("lblNombreProveedorGRDFACTAUTO")).Text);
                        return;
                    }

                    if (((DropDownList)grdFactAutorizadas.Rows[i].FindControl("ddlEstadoEnviaGRDFACTAUTO")).SelectedValue == "Z")//***Z BANDEJA DE CONTABILIDAD
                    {
                        OKMessageBox1.ShowMessage("No se puede  Grabar estado.<br>" +
                                                  "# Factura: " + ((Label)grdFactAutorizadas.Rows[i].FindControl("lblNumeroFacturaGRDFACTAUTO")).Text + "<br>" +
                                                  "Proveedor: " + ((Label)grdFactAutorizadas.Rows[i].FindControl("lblCodigoProveedorGRDFACTAUTO")).Text + " " +
                                                                  ((Label)grdFactAutorizadas.Rows[i].FindControl("lblNombreProveedorGRDFACTAUTO")).Text);
                        return;
                    }

                    DataRow dw = dtT.NewRow();

                    dw["PROV_CODIGO"] = ((Label)grdFactAutorizadas.Rows[i].FindControl("lblCodigoProveedorGRDFACTAUTO")).Text;
                    dw["FECHA_FACTURA"] = ((Label)grdFactAutorizadas.Rows[i].FindControl("lblFechaFacturaGRDFACTAUTO")).Text;
                    dw["VALOR_TOTAL"] = ((Label)grdFactAutorizadas.Rows[i].FindControl("lblValorTotalGRDFACTAUTO")).Text;
                    dw["DEP_CODIGO"] = ((DropDownList)grdFactAutorizadas.Rows[i].FindControl("ddlDepCodigoGRDFACTAUTO")).SelectedValue;
                    dw["OBSERVACIONES"] = ((TextBox)grdFactAutorizadas.Rows[i].FindControl("txtObservacionesGRDFACTAUTO")).Text;
                    dw["NOMBRE_ARCHIVO"] = "";
                    dw["ESTADO"] = ((DropDownList)grdFactAutorizadas.Rows[i].FindControl("ddlEstadoEnviaGRDFACTAUTO")).SelectedValue;
                    dw["NUMERO_FACTURA"] = ((Label)grdFactAutorizadas.Rows[i].FindControl("lblNumeroFacturaGRDFACTAUTO")).Text;
                    dw["USUARIO_AUTORIZA"] = ((DropDownList)grdFactAutorizadas.Rows[i].FindControl("ddlUsuariosGRDFACTAUTO")).Text;
                    dw["NUMERO_AUTORIZA"] = ((Label)grdFactAutorizadas.Rows[i].FindControl("lblNumeroAutorizacionGRDFACTAUTO")).Text;
                    dw["REGISTRADO"] = "S";
                    dw["PDF_RIDE"] = null;
                    dw["ACT_CODIGO_TRAMITE_COMP"] = "-1";
                    dw["ID"] = "-1";
                    dw["SUM_COD_TRAMITE_COMP"] = "-1";
                    dw["CRITERIO"] = ((DropDownList)grdFactAutorizadas.Rows[i].FindControl("ddlCriterioAutorizacion")).SelectedValue;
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
                    ListadoFacturas(grdFactAutorizadas, "A", out sMensajeError, out sEtiqueta);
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
                else
                {
                  
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR FACTURAS AUTORIZADAS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR FACTURAS AUTORIZADAS");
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
     
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR FACTURAS AUTORIZADAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR FACTURAS AUTORIZADAS");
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

    protected void grdFactAutorizadas_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "ver_ride_au")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                string sNumeroFactura = ((Label)grdFactAutorizadas.Rows[rowNum].FindControl("lblNumeroFacturaGRDFACTAUTO")).Text;
                string sCodigoProveedor = ((Label)grdFactAutorizadas.Rows[rowNum].FindControl("lblCodigoProveedorGRDFACTAUTO")).Text;
                string tipoFactura = ((Label)grdFactAutorizadas.Rows[rowNum].FindControl("lblTipoFacturaGRDFACTAUTO")).Text;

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

                string sNumeroFactura = ((Label)grdFactAutorizadas.Rows[rowNum].FindControl("lblNumeroFacturaGRDFACTAUTO")).Text;
                string sCodigoProveedor = ((Label)grdFactAutorizadas.Rows[rowNum].FindControl("lblCodigoProveedorGRDFACTAUTO")).Text;
                string sNombreProveedor = ((Label)grdFactAutorizadas.Rows[rowNum].FindControl("lblNombreProveedorGRDFACTAUTO")).Text;
                string sEstadoFactura = ((DropDownList)grdFactAutorizadas.Rows[rowNum].FindControl("ddlEstadoEnviaGRDFACTAUTO")).SelectedValue;
                string sDecripEstadoFactura = ((DropDownList)grdFactAutorizadas.Rows[rowNum].FindControl("ddlEstadoEnviaGRDFACTAUTO")).SelectedItem.Text;
                string tipoFactura = ((Label)grdFactAutorizadas.Rows[rowNum].FindControl("lblTipoFacturaGRDFACTAUTO")).Text;

                IframeDOCUPDF.Attributes["src"] = "PopupImagenesFacturas.aspx?sNumeroFactura=" + sNumeroFactura +
                                                                            "&sCodigoProveedor=" + sCodigoProveedor +
                                                                            "&sNombreProveedor=" + sNombreProveedor +
                                                                            "&sEstadoFactura=" + sEstadoFactura +
                                                                            "&sDescripEstadoFactura=" + sDecripEstadoFactura +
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

        if (e.CommandName == "ingreso_compras")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                if (((CheckBox)grdFactAutorizadas.Rows[rowNum].FindControl("chkSeleccionaAuto")).Checked == false)
                {
                    OKMessageBox1.ShowMessage("Tiene que seleccionar el registro para generar la compra.");
                    return;
                }

                string sNumeroFactura = ((Label)grdFactAutorizadas.Rows[rowNum].FindControl("lblNumeroFacturaGRDFACTAUTO")).Text;
                string sCodigoProveedor = ((Label)grdFactAutorizadas.Rows[rowNum].FindControl("lblCodigoProveedorGRDFACTAUTO")).Text;
                string sFechaFactura = ((Label)grdFactAutorizadas.Rows[rowNum].FindControl("lblFechaFacturaGRDFACTAUTO")).Text;
                string sTotalFactura = ((Label)grdFactAutorizadas.Rows[rowNum].FindControl("lblValorTotalGRDFACTAUTO")).Text;
                string sNumeroAutorizacion = ((Label)grdFactAutorizadas.Rows[rowNum].FindControl("lblNumeroAutorizacionGRDFACTAUTO")).Text;
                string sObservacionAutorizacion = ((TextBox)grdFactAutorizadas.Rows[rowNum].FindControl("txtObservacionesGRDFACTAUTO")).Text;
                string tipoFactura = ((Label)grdFactAutorizadas.Rows[rowNum].FindControl("lblTipoFacturaGRDFACTAUTO")).Text;

                IframeDOCUPDF.Attributes["src"] = "Compras.aspx?Activar=1" + "&sNumeroFactura=" + sNumeroFactura +
                                                                             "&sCodigoProveedor=" + sCodigoProveedor +
                                                                             "&sFechaFactura=" + sFechaFactura +
                                                                             "&sTotalFactura=" + sTotalFactura +
                                                                             "&sNumeroAutorizacion=" + sNumeroAutorizacion +
                                                                             "&tipoFactura=" + tipoFactura; //+"&sObservacionAutorizacion=" + sObservacionAutorizacion;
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

          
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR COMPRA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR COMPRA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "ingreso_comprobante")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                if (((CheckBox)grdFactAutorizadas.Rows[rowNum].FindControl("chkSeleccionaAuto")).Checked == false)
                {
                    OKMessageBox1.ShowMessage("Tiene que seleccionar el registro para generar el comprobante.");
                    return;
                }

                string sNumeroFactura = ((Label)grdFactAutorizadas.Rows[rowNum].FindControl("lblNumeroFacturaGRDFACTAUTO")).Text;
                string sCodigoProveedor = ((Label)grdFactAutorizadas.Rows[rowNum].FindControl("lblCodigoProveedorGRDFACTAUTO")).Text;
                string sNombreProveedor = ((Label)grdFactAutorizadas.Rows[rowNum].FindControl("lblNombreProveedorGRDFACTAUTO")).Text;
                string sObservaciones = ((TextBox)grdFactAutorizadas.Rows[rowNum].FindControl("txtObservacionesGRDFACTAUTO")).Text;

                string sConcepto = "Concepto: " + "Prov.: " + sCodigoProveedor + " " + sNombreProveedor + " Numero Factura: " + sNumeroFactura + " Observaciones: " + sObservaciones.Replace("#", "Nro");
                string sFuente = "Numero Factura: " + sNumeroFactura;

                ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "COMPROBANTES", "NuevaPestanaContabilidad('" + sConcepto + "','" + "5" + "','" + sFuente + "','"+ sCodigoProveedor + "','"+ sNumeroFactura + "');", true);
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

               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR COMPROBANTE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR COMPROBANTE");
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

    protected void ddlDepCodigoGRDFACTNEG_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void grdFactNegadas_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            try
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                DataSet ds = ((new clsComprasBandeja(objGen)).EstadosBandejaVisualiza("5", out sError));
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        DropDownList DropDownList1 = (DropDownList)e.Row.FindControl("ddlEstadoVisualizaGRDFACTNEG");
                        DropDownList1.DataSource = ds.Tables[0];
                        DropDownList1.DataTextField = "DESCRIPCION";
                        DropDownList1.DataValueField = "ESTADO";
                        DropDownList1.DataBind();
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR :  ESTADOS VISUALIZACCIÓN BANDEJA NEGADAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  ESTADOS VISUALIZACCIÓN BANDEJA NEGADAS");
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

          
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  ESTADOS VISUALIZACCIÓN BANDEJA NEGADAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  ESTADOS VISUALIZACCIÓN BANDEJA NEGADAS");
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
                DataSet ds = ((new clsComprasBandeja(objGen)).EstadosBandejaEnvia("5", out sError));
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        DropDownList DropDownList1 = (DropDownList)e.Row.FindControl("ddlEstadoEnviaGRDFACTNEG");
                        DropDownList1.DataSource = ds.Tables[0];
                        DropDownList1.DataTextField = "DESCRIPCION";
                        DropDownList1.DataValueField = "ESTADO";
                        DropDownList1.DataBind();
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR :  ESTADOS ENVIA BANDEJA NEGADAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  ESTADOS ENVIA BANDEJA NEGADAS");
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

              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  ESTADOS ENVIA BANDEJA NEGADAS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  ESTADOS ENVIA BANDEJA NEGADAS");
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

    protected void btnGuardarNegadas_Click(object sender, EventArgs e)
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

            for (int i = 0; i < grdFactNegadas.Rows.Count; i++)
            {
                if (((CheckBox)grdFactNegadas.Rows[i].FindControl("chkSeleccionaFactNeg")).Checked == true)
                {
                    if (((TextBox)grdFactNegadas.Rows[i].FindControl("txtObservacionesGRDFACTNEG")).Text.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("Tiene que ingresar las observaciones.<br>" +
                                                  "# Factura: " + ((Label)grdFactNegadas.Rows[i].FindControl("lblNumeroFacturaGRDFACTNEG")).Text + "<br>" +
                                                  "Proveedor: " + ((Label)grdFactNegadas.Rows[i].FindControl("lblCodigoProveedorGRDFACTNEG")).Text + " " +
                                                                  ((Label)grdFactNegadas.Rows[i].FindControl("lblNombreProveedorGRDFACTNEG")).Text);
                        return;
                    }

                    DataRow dw = dtT.NewRow();

                    dw["PROV_CODIGO"] = ((Label)grdFactNegadas.Rows[i].FindControl("lblCodigoProveedorGRDFACTNEG")).Text;
                    dw["FECHA_FACTURA"] = ((Label)grdFactNegadas.Rows[i].FindControl("lblFechaFacturaGRDFACTNEG")).Text;
                    dw["VALOR_TOTAL"] = ((Label)grdFactNegadas.Rows[i].FindControl("lblValorTotalGRDFACTNEG")).Text;
                    dw["DEP_CODIGO"] = "99";
                    dw["OBSERVACIONES"] = ((TextBox)grdFactNegadas.Rows[i].FindControl("txtObservacionesGRDFACTNEG")).Text;
                    dw["NOMBRE_ARCHIVO"] = "";
                    dw["ESTADO"] = ((DropDownList)grdFactNegadas.Rows[i].FindControl("ddlEstadoEnviaGRDFACTNEG")).SelectedValue;
                    dw["NUMERO_FACTURA"] = ((Label)grdFactNegadas.Rows[i].FindControl("lblNumeroFacturaGRDFACTNEG")).Text;
                    dw["USUARIO_AUTORIZA"] = ((objUsario)Session["usuarios"]).SCodigoUser;
                    dw["NUMERO_AUTORIZA"] = ((Label)grdFactNegadas.Rows[i].FindControl("lblNumeroAutorizacionGRDFACTNEG")).Text;
                    dw["REGISTRADO"] = "S";
                    dw["PDF_RIDE"] = null;
                    dw["ACT_CODIGO_TRAMITE_COMP"] = "-1";
                    dw["ID"] = "-1";
                    dw["SUM_COD_TRAMITE_COMP"] = "-1";
                    dw["CRITERIO"] = "NN";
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
                    ListadoFacturas(grdFactNegadas, "N", out sMensajeError, out sEtiqueta);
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

       
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  GUARDAR FACTURAS AUTORIZADAS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    protected void rblTipoBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {
        pnlEstados.Enabled = false;
        pnlNumFactura.Enabled = false;
        pnlFechas.Enabled = false;
        pnlProveedor.Enabled = false;

        ddlEstados.SelectedIndex = 0;
        txtEstablecimeintoBus.Text = null;
        txtPuntoEmisionBus.Text = null;
        txtSecuencialBus.Text = null;
        txtCodigoProveedor.Text = null;
        lblNombreProveedor.Text = null;

        txtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

        if (rblTipoBusqueda.SelectedValue == "E")
        {
            pnlEstados.Enabled = true;
            pnlFechas.Enabled = true;
        }

        if (rblTipoBusqueda.SelectedValue == "N")
            pnlNumFactura.Enabled = true;

        if (rblTipoBusqueda.SelectedValue == "F")
            pnlFechas.Enabled = true;

        if (rblTipoBusqueda.SelectedValue == "PROV")
        {
            pnlFechas.Enabled = true;
            pnlProveedor.Enabled = true;
        }
    }

    protected void txtSecuencialBus_TextChanged(object sender, EventArgs e)
    {
        txtSecuencialBus.Text = txtSecuencialBus.Text.PadLeft(9, '0');
    }

    protected void brnBuscarFacturas_Click(object sender, EventArgs e)
    {
        string sPV_Error;
        try
        {
            string sFiltro = "", sMensajeErrorValFechas;

            if (rblTipoBusqueda.SelectedValue == "E")
            {
                if (ddlEstados.SelectedValue.Length != 0)
                {
                    sFiltro = ddlEstados.SelectedValue;
                }
                else
                {
                    OKMessageBox1.ShowMessage("No existe el códio del estado...");
                    return;
                }
            }


            if (rblTipoBusqueda.SelectedValue == "N")
            {
                if (txtEstablecimeintoBus.Text.Length == 0 || txtPuntoEmisionBus.Text.Length == 0 || txtSecuencialBus.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Tiene que Ingresar el Número de la Factura...");
                    return;
                }
                sFiltro = txtEstablecimeintoBus.Text + "-" + txtPuntoEmisionBus.Text + "-" + txtSecuencialBus.Text;
            }

            if (rblTipoBusqueda.SelectedValue == "F")
            {
                string sValidaFecha = (new clsValidacion()).ValidaFecha("2", txtFechaInicial.Text, txtFechaFinal.Text, out sMensajeErrorValFechas);
                if (sMensajeErrorValFechas.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDA FECHAS", sMensajeErrorValFechas, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
            }

            if (rblTipoBusqueda.SelectedValue == "PROV")
            {
                string sValidaFecha = (new clsValidacion()).ValidaFecha("2", txtFechaInicial.Text, txtFechaFinal.Text, out sMensajeErrorValFechas);
                if (sMensajeErrorValFechas.Length != 0)
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDA FECHAS", sMensajeErrorValFechas, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

                sFiltro = txtCodigoProveedor.Text;
            }

            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = ((new clsComprasBandeja(objGen)).BusquedaFacturas(((objUsario)Session["usuarios"]).SCodigoEmp, rblTipoBusqueda.SelectedValue,
                                                                           sFiltro, txtFechaInicial.Text, txtFechaFinal.Text, out sPV_Error, out sError));
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdConsultaFacturas.DataSource = ds.Tables[0];
                    grdConsultaFacturas.DataBind();
                }
                else
                {
                   
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD :  BUSQUEDA FACTURAS", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD :  BUSQUEDA FACTURAS");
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
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR :  BUSQUEDA FACTURAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  BUSQUEDA FACTURAS");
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

           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  BUSQUEDA FACTURAS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  BUSQUEDA FACTURAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdConsultaFacturas_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            string sPV_Error;
            try
            {
                objGeneral objGen = (objGeneral)Session["servidor"];

                DataSet ds = ((new clsComprasBandeja(objGen)).ListaEstados(out sPV_Error, out sError));
                if (sError.Length == 0)
                {
                    DropDownList DropDownList1 = (DropDownList)e.Row.FindControl("ddlEstadosGRDCONSULTFACT");
                    DropDownList1.DataSource = ds.Tables[0];
                    DropDownList1.DataTextField = "DESCRIPCION";
                    DropDownList1.DataValueField = "ESTADO";
                    DropDownList1.DataBind();

                    DropDownList1.SelectedValue = ((Label)e.Row.FindControl("lblEstadoGRDFACTCONSUL")).Text;
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTA ESTADOS FACT.CONSUL.", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTA ESTADOS FACT.CONSUL.");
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

     
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTA ESTADOS FACT.CONSUL.", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTA ESTADOS FACT.CONSUL.");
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

    protected void grdConsultaFacturas_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "ver_ride_bus")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                string sNumeroFactura = ((Label)grdConsultaFacturas.Rows[rowNum].FindControl("lblNumeroFacturaGRDFACTCONSUL")).Text;
                string sCodigoProveedor = ((Label)grdConsultaFacturas.Rows[rowNum].FindControl("lblCodigoProveedorGRDFACTCONSUL")).Text;
                string tipoFactura = ((Label)grdConsultaFacturas.Rows[rowNum].FindControl("lblTipoFacturaGRDFACTCONSUL")).Text;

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

               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VISUALIZAR RIDE CONSULTAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VISUALIZAR RIDE CONSULTAS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "documentos_add_bus")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                string sNumeroFactura = ((Label)grdConsultaFacturas.Rows[rowNum].FindControl("lblNumeroFacturaGRDFACTCONSUL")).Text;
                string sCodigoProveedor = ((Label)grdConsultaFacturas.Rows[rowNum].FindControl("lblCodigoProveedorGRDFACTCONSUL")).Text;
                string sNombreProveedor = ((Label)grdConsultaFacturas.Rows[rowNum].FindControl("lblNombreProveedorGRDFACTCONSUL")).Text;
                string sEstadoFactura = ((DropDownList)grdConsultaFacturas.Rows[rowNum].FindControl("ddlEstadosGRDCONSULTFACT")).SelectedValue;
                string sDecripEstadoFactura = ((DropDownList)grdConsultaFacturas.Rows[rowNum].FindControl("ddlEstadosGRDCONSULTFACT")).SelectedItem.Text;
                string tipoFactura = ((Label)grdConsultaFacturas.Rows[rowNum].FindControl("lblTipoFacturaGRDFACTCONSUL")).Text;

                IframeDOCUPDF.Attributes["src"] = "PopupImagenesFacturas.aspx?sNumeroFactura=" + sNumeroFactura +
                                                                            "&sCodigoProveedor=" + sCodigoProveedor +
                                                                            "&sNombreProveedor=" + sNombreProveedor +
                                                                            "&sEstadoFactura=" + sEstadoFactura +
                                                                            "&sDescripEstadoFactura=" + sDecripEstadoFactura +
                                                                            "&ActivaEdicion=" + "N"+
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

               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VISUALIZAR DOCUMENTOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VISUALIZAR DOCUMENTOS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "numero_compra")
        {
            try
            {
                GridViewRow row = (GridViewRow)(((LinkButton)e.CommandSource).NamingContainer);
                string sCodigoCompra = ((LinkButton)row.FindControl("lnkNumerComprasGRDFACTCONSUL")).Text;

                IframeDOCUPDF.Attributes["src"] = "Compras.aspx?sCompra=1" + "&sCodigoCompra=" + sCodigoCompra;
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

        
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VISUALIZAR DOCUMENTOS", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VISUALIZAR DOCUMENTOS");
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

    protected void ddlEstadoEnviaGRDFACTAUTO_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            string sMensajeError, sEtiqueta;

            for (int i = 0; i < grdFactAutorizadas.Rows.Count; i++)
            {
                if (((CheckBox)grdFactAutorizadas.Rows[i].FindControl("chkSeleccionaAuto")).Checked == true)
                {
                    if (((DropDownList)grdFactAutorizadas.Rows[i].FindControl("ddlEstadoEnviaGRDFACTAUTO")).SelectedValue == "T")
                    {
                        ((DropDownList)grdFactAutorizadas.Rows[i].FindControl("ddlDepCodigoGRDFACTAUTO")).Enabled = false;
                        ((DropDownList)grdFactAutorizadas.Rows[i].FindControl("ddlUsuariosGRDFACTAUTO")).Enabled = false;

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

                        if (((Label)grdFactAutorizadas.Rows[i].FindControl("lblDepartamentoCodigoGRDFACTAUTO")).Text.Trim().Length != 0)
                        {
                            ((DropDownList)grdFactAutorizadas.Rows[i].FindControl("ddlDepCodigoGRDFACTAUTO")).SelectedValue = ((Label)grdFactAutorizadas.Rows[i].FindControl("lblDepartamentoCodigoGRDFACTAUTO")).Text;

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

                        ((DropDownList)grdFactAutorizadas.Rows[i].FindControl("ddlUsuariosGRDFACTAUTO")).SelectedValue = ((Label)grdFactAutorizadas.Rows[i].FindControl("lblCodigoUsuarioTransferidoGRDFACTAUTO")).Text;
                        }
                        else
                        {
                            ((DropDownList)grdFactAutorizadas.Rows[i].FindControl("ddlDepCodigoGRDFACTAUTO")).Enabled = false;
                            ((DropDownList)grdFactAutorizadas.Rows[i].FindControl("ddlUsuariosGRDFACTAUTO")).Enabled = false;

                            ((DropDownList)grdFactAutorizadas.Rows[i].FindControl("ddlDepCodigoGRDFACTAUTO")).Items.Clear();
                            ((DropDownList)grdFactAutorizadas.Rows[i].FindControl("ddlUsuariosGRDFACTAUTO")).Items.Clear();
                        }
                    }
                    else
                    {
                        ((DropDownList)grdFactAutorizadas.Rows[i].FindControl("ddlDepCodigoGRDFACTAUTO")).Enabled = false;
                        ((DropDownList)grdFactAutorizadas.Rows[i].FindControl("ddlUsuariosGRDFACTAUTO")).Enabled = false;

                        ((DropDownList)grdFactAutorizadas.Rows[i].FindControl("ddlDepCodigoGRDFACTAUTO")).Items.Clear();
                        ((DropDownList)grdFactAutorizadas.Rows[i].FindControl("ddlUsuariosGRDFACTAUTO")).Items.Clear();
                        /*ListadoDepartamentosBandeja(i, ((DropDownList)grdFacturasAutorizaciones.Rows[i].FindControl("ddlEstadoEnviaGRDFACTAUTO")).SelectedValue, out sMensajeError, out sEtiqueta);
                        if (sMensajeError.Length != 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                            return;
                        }*/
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

    protected void ddlDepCodigoGRDFACTAUTO_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void cmdBuscarProveedor_Click(object sender, EventArgs e)
    {
        if (txtCodigoProveedor.Text.Trim().Length == 0)
            return;
        try
        {
            DataSet ds = (new clsCompras((objGeneral)Session["servidor"])).cargarProveedor(txtCodigoProveedor.Text, "", "", out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                    lblNombreProveedor.Text = ds.Tables[0].Rows[0]["PROV_NOMBRES_RAZON_SOC"].ToString();
                else
                    OKMessageBox1.ShowMessage("No existe el proveedor con el código ingresado.");
            }
            else
            {
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS DEL PROVEEDOR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS DEL PROVEEDOR");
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

          
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS DEL PROVEEDOR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS DEL PROVEEDOR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnActualizaPagina_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        ListadoFacturas(grdFactAutorizadas, "A", out sMensajeError, out sEtiqueta);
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

	protected void grdFactAutorizadas_PageIndexChanging(object sender, GridViewPageEventArgs e)
	{
        grdFactAutorizadas.PageIndex = e.NewPageIndex;
        DisplayCurrentPage();
    }

	private void DisplayCurrentPage()
	{
        string sMensajeError, sEtiqueta;

        ListadoFacturas(grdFactAutorizadas, "A", out sMensajeError, out sEtiqueta);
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
        DisplayCurrentPage1();
    }

	private void DisplayCurrentPage1()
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

	protected void grdConsultaFacturas_PageIndexChanging(object sender, GridViewPageEventArgs e)
	{
        grdConsultaFacturas.PageIndex = e.NewPageIndex;
        DisplayCurrentPage2();
    }

	private void DisplayCurrentPage2()
	{
        brnBuscarFacturas_Click(null,null);
    }
}