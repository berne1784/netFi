using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Diagnostics;
using CapaDatosObjetos;
using CapaDeDatosActivosFijos;
using CapaDeDatosSeguridades;
using CapaDeValidacion;

public partial class ActivosFijos_PopupDetalleSolicitusCompra : System.Web.UI.Page
{
    string sPv_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "PopupDetalleSolicitusCompra";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            lblCodigoDocumento.Text = Request.QueryString["sCodigoDocumento"];
            lblNumeroSolicitud.Text = Request.QueryString["sNumeroSolicitud"];

            RecuperarDatosDetalle(out sMensajeError, out sEtiqueta);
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

            ListaParametros(out sMensajeError, out sEtiqueta);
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

    public void ListaParametros(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet dt = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaPrioridades("6", out sError);
            if (sError.Length == 0)
            {
                ddlPrioridades.DataValueField = "CODIGO_CAMPO1";
                ddlPrioridades.DataTextField = "DESCRIPCION_CAMPO";

                ddlPrioridades.DataSource = dt.Tables[0];
                ddlPrioridades.DataBind();

                this.ddlPrioridades.Items.Insert(0, new ListItem("-- Seleccione --", "0"));
                this.ddlPrioridades.Items.Insert(1, new ListItem("Todos", "T"));
            }
            else
            {
                sEtiqueta = "ERROR : LISTAR PARAMETROS";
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

           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR PARAMETROS",""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR PARAMETROS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void RecuperarDatosDetalle(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).ConsultaBandeja(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoUser, "DET", lblCodigoDocumento.Text, lblNumeroSolicitud.Text, "01/01/1900", "01/01/1900", out sPv_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPv_Error.Length == 0)
                {
                    grDetalleSolicitud.DataSource = ds.Tables[0];
                    grDetalleSolicitud.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : RECUPERAR SOLICITUD";
                    sMensajeError = sPv_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : RECUPERAR SOLICITUD";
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

           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : RECUPERAR SOLICITUD", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : RECUPERAR SOLICITUD");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void ListaUsuariosDepartamentos(int sNumRow, string sCodigoDepartamento, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            if (((CheckBox)grDetalleSolicitud.Rows[sNumRow].FindControl("chkSelec")).Checked == true)
            {
                DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaUsuariosDep(((objUsario)Session["usuarios"]).SCodigoEmp, sCodigoDepartamento, out sError);
                if (sError.Length == 0)
                {
                    ((DropDownList)grDetalleSolicitud.Rows[sNumRow].FindControl("ddlUsuarioDestionoGRDDETSOLI")).Items.Clear();
                    DropDownList DropDownListUsu = ((DropDownList)grDetalleSolicitud.Rows[sNumRow].FindControl("ddlUsuarioDestionoGRDDETSOLI"));

                    DropDownListUsu.DataTextField = "usu_nombres";
                    DropDownListUsu.DataValueField = "codigo_usuario";
                    DropDownListUsu.DataSource = ds.Tables[0];
                    DropDownListUsu.DataBind();

                    DropDownListUsu.Items.Insert(0, new ListItem("-- Seleccione --", "0"));

                    DropDownListUsu.Enabled = true;
                }
                else
                {
                    sEtiqueta = "ERROR : LISTA USUARIOS DEPARTAMENTOS";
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTA DEPARTAMENTOS BANDEJA PENDIENTE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTA DEPARTAMENTOS BANDEJA PENDIENTE");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void SeleccionarPrioridades(string sPrioridad,out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            for (int i = 0; i < grDetalleSolicitud.Rows.Count; i++)
            {
                ((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtObservacionesGRDDETSOLI")).Text = null;

                if (sPrioridad == "T")
                {
                    ((CheckBox)grDetalleSolicitud.Rows[i].FindControl("chkSelec")).Checked = true;
                    grDetalleSolicitud.Rows[i].BackColor = System.Drawing.ColorTranslator.FromHtml("#7dcea0");
                    ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlEstadosGRDDETSOLI")).Enabled = true;
                    ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlEstadosGRDDETSOLI")).SelectedValue ="A";

                    ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlProcesosGRDDETSOLI")).Enabled = true;
                    ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlProcesosGRDDETSOLI")).SelectedValue = "E";

                    ((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtObservacionesGRDDETSOLI")).Enabled = true;
                }
                else
                {
                    if (((Label)grDetalleSolicitud.Rows[i].FindControl("lblPrioridadGRDDEP")).Text == sPrioridad)
                    {
                        ((CheckBox)grDetalleSolicitud.Rows[i].FindControl("chkSelec")).Checked = true;
                        grDetalleSolicitud.Rows[i].BackColor = System.Drawing.ColorTranslator.FromHtml("#7dcea0");
                        ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlEstadosGRDDETSOLI")).Enabled = true;
                        ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlEstadosGRDDETSOLI")).SelectedValue = "A";

                        ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlProcesosGRDDETSOLI")).Enabled = true;
                        ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlProcesosGRDDETSOLI")).SelectedValue = "E";

                        ((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtObservacionesGRDDETSOLI")).Enabled = true;
                    }
                    else
                    {
                        ((CheckBox)grDetalleSolicitud.Rows[i].FindControl("chkSelec")).Checked = false;
                        grDetalleSolicitud.Rows[i].BackColor = System.Drawing.Color.White;
                        ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlEstadosGRDDETSOLI")).Enabled = false;
                        ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlEstadosGRDDETSOLI")).SelectedValue = "0";

                        ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlProcesosGRDDETSOLI")).Enabled = false;
                        ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlProcesosGRDDETSOLI")).SelectedValue = "0";

                        ((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtObservacionesGRDDETSOLI")).Enabled = false;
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR PRIORIDAD", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR PRIORIDAD");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void chkSelec_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            int i = int.Parse(txtNumeroRegistro.Text);

            ((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtObservacionesGRDDETSOLI")).Enabled = false;

            if (((CheckBox)grDetalleSolicitud.Rows[i].FindControl("chkSelec")).Checked == true)
            {
                ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlEstadosGRDDETSOLI")).Enabled = true;
                ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlProcesosGRDDETSOLI")).Enabled = true;
                ((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtObservacionesGRDDETSOLI")).Enabled = true;

                grDetalleSolicitud.Rows[i].BackColor = System.Drawing.ColorTranslator.FromHtml("#7dcea0");

                if (((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlEstadosGRDDETSOLI")).SelectedValue == "A" ||
                    ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlEstadosGRDDETSOLI")).SelectedValue == "0")
                {
                    ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlEstadosGRDDETSOLI")).SelectedValue = "A";
                    grDetalleSolicitud.Rows[i].BackColor = System.Drawing.ColorTranslator.FromHtml("#7dcea0");
                    ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlProcesosGRDDETSOLI")).SelectedValue = "E";
                    ddlProcesosGRDDETSOLI_SelectedIndexChanged(null, null);
                }

                if (((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlEstadosGRDDETSOLI")).SelectedValue == "N")
                {
                    ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlEstadosGRDDETSOLI")).SelectedValue = "N";
                    grDetalleSolicitud.Rows[i].BackColor = System.Drawing.ColorTranslator.FromHtml("#ec7063");
                    ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlProcesosGRDDETSOLI")).Enabled = false;
                    ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlProcesosGRDDETSOLI")).SelectedValue = "0";
                }
            }
            else
            {
                ((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtObservacionesGRDDETSOLI")).Text = null;
                grDetalleSolicitud.Rows[i].BackColor = System.Drawing.Color.White;
                ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlEstadosGRDDETSOLI")).Enabled = false;
                ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlEstadosGRDDETSOLI")).SelectedValue = "0";
                ((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtObservacionesGRDDETSOLI")).Enabled = false;

                ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlProcesosGRDDETSOLI")).Enabled = false;
                ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlProcesosGRDDETSOLI")).SelectedValue = "0";

                if (((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlEstadosGRDDETSOLI")).SelectedValue == "A")
                {
                    ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlEstadosGRDDETSOLI")).SelectedValue = "A";
                    grDetalleSolicitud.Rows[i].BackColor = System.Drawing.ColorTranslator.FromHtml("#7dcea0");
                }

                if (((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlEstadosGRDDETSOLI")).SelectedValue == "N")
                {
                    ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlEstadosGRDDETSOLI")).SelectedValue = "N";
                    grDetalleSolicitud.Rows[i].BackColor = System.Drawing.ColorTranslator.FromHtml("#ec7063");
                }

                ((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtEntregarGRDDETSOLI")).Text = null;
                ((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtRealizarCompraGRDDETSOLI")).Text = null;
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR REGISTRO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR REGISTRO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlPrioridades_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        SeleccionarPrioridades(ddlPrioridades.SelectedValue, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
        }
    }

    protected void grDetalleSolicitud_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            e.Row.Attributes.Add("onclick", "myButton_onclick(" + e.Row.RowIndex + ")");
            //----ESTADOS---
            try
            {
                DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaPrioridades("7", out sError);
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        DropDownList DropDownList1 = (DropDownList)e.Row.FindControl("ddlEstadosGRDDETSOLI");
                        DropDownList1.DataSource = ds.Tables[0];
                        DropDownList1.DataTextField = "DESCRIPCION_CAMPO";
                        DropDownList1.DataValueField = "CODIGO_CAMPO1";
                        DropDownList1.DataBind();

                        DropDownList1.Items.Insert(0, new ListItem("-- Seleccione --", "0"));

                        DropDownList1.Enabled = false;
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS GRID", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS GRID");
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

               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: SELECCIONAR REGISTRO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR REGISTRO");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }


            //----PROCESOS----
            try
            {
                DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaPrioridades("8", out sError);
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        DropDownList DropDownList1 = (DropDownList)e.Row.FindControl("ddlProcesosGRDDETSOLI");
                        DropDownList1.DataSource = ds.Tables[0];
                        DropDownList1.DataTextField = "DESCRIPCION_CAMPO";
                        DropDownList1.DataValueField = "CODIGO_CAMPO1";
                        DropDownList1.DataBind();

                        DropDownList1.Items.Insert(0, new ListItem("-- Seleccione --", "0"));

                        DropDownList1.Enabled = false;
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR PROCESOS GRID", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR PROCESOS GRID");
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

                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  CARGAR PROCESOS GRID", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  CARGAR PROCESOS GRID");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            //----DEPARTAMENTOS---
            try
            {
                DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaDepartamentos(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
                if (sError.Length == 0)
                {
                    DropDownList DropDownList1 = (DropDownList)e.Row.FindControl("ddlDepartamentoGRDDETSOLI");
                    DropDownList1.DataSource = ds.Tables[0];
                    DropDownList1.DataTextField = "DEP_DESCRIPCION";
                    DropDownList1.DataValueField = "DEP_CODIGO";
                    DropDownList1.DataBind();

                    DropDownList1.Items.Insert(0, new ListItem("-- Seleccione --", "0"));

                    DropDownList1.Enabled = false;
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTAR USUARIOS GRID", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTAR USUARIOS GRID");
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

                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  CARGAR PROCESOS GRID", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  CARGAR PROCESOS GRID");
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

    protected void ddlEstadosGRDDETSOLI_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            for (int i = 0; i < grDetalleSolicitud.Rows.Count; i++)
            {
                if (((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlEstadosGRDDETSOLI")).SelectedValue == "0")
                {
                    ((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtObservacionesGRDDETSOLI")).Text = null;
                    ((CheckBox)grDetalleSolicitud.Rows[i].FindControl("chkSelec")).Checked = false;
                    grDetalleSolicitud.Rows[i].BackColor = System.Drawing.Color.White;
                    ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlEstadosGRDDETSOLI")).Enabled = false;
                    ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlProcesosGRDDETSOLI")).Enabled = false;
                    ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlProcesosGRDDETSOLI")).SelectedValue = "0";
                    ((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtObservacionesGRDDETSOLI")).Enabled = false;
                    ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlDepartamentoGRDDETSOLI")).SelectedValue = "0";
                    ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlDepartamentoGRDDETSOLI")).Enabled = false;
                    ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlUsuarioDestionoGRDDETSOLI")).Enabled = false;
                    ((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtEntregarGRDDETSOLI")).Enabled = false;
                    ((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtRealizarCompraGRDDETSOLI")).Enabled = false;
                    ((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtEntregarGRDDETSOLI")).Text = null;
                    ((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtRealizarCompraGRDDETSOLI")).Text = null;

                }

                if (((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlEstadosGRDDETSOLI")).SelectedValue == "A")
                {
                    grDetalleSolicitud.Rows[i].BackColor = System.Drawing.ColorTranslator.FromHtml("#7dcea0");


                    if (((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlProcesosGRDDETSOLI")).SelectedValue == "0")
                    {
                        ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlProcesosGRDDETSOLI")).SelectedValue = "E";
                        ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlProcesosGRDDETSOLI")).Enabled = true;
                        ((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtObservacionesGRDDETSOLI")).Enabled = true;
                        ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlDepartamentoGRDDETSOLI")).Enabled = true;
                        ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlUsuarioDestionoGRDDETSOLI")).Enabled = true;
                        ((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtEntregarGRDDETSOLI")).Enabled = true;
                        ((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtEntregarGRDDETSOLI")).Text = null;
                        ((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtRealizarCompraGRDDETSOLI")).Text = null;

                        ddlProcesosGRDDETSOLI_SelectedIndexChanged(null, null);
                    }
                }

                if (((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlEstadosGRDDETSOLI")).SelectedValue == "N")
                {
                    grDetalleSolicitud.Rows[i].BackColor = System.Drawing.ColorTranslator.FromHtml("#ec7063");
                    ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlProcesosGRDDETSOLI")).Enabled = false;
                    ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlProcesosGRDDETSOLI")).SelectedValue = "0";
                    ((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtObservacionesGRDDETSOLI")).Enabled = true;
                    ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlDepartamentoGRDDETSOLI")).SelectedValue = "0";
                    ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlDepartamentoGRDDETSOLI")).Enabled = false;
                    ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlUsuarioDestionoGRDDETSOLI")).SelectedValue = "0";
                    ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlUsuarioDestionoGRDDETSOLI")).Enabled = false;
                    ((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtEntregarGRDDETSOLI")).Enabled = false;
                    ((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtRealizarCompraGRDDETSOLI")).Enabled = false;
                    ((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtEntregarGRDDETSOLI")).Text = null;
                    ((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtRealizarCompraGRDDETSOLI")).Text = null;

                    ddlProcesosGRDDETSOLI_SelectedIndexChanged(null, null);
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR REGISTRO AUTORIZAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR REGISTRO AUTORIZAR");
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
        string sMensajeError, sEtiqueta;
        decimal sSumaItems = 0;
        try
        {
            if (grDetalleSolicitud.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No existe detalle...");
                return;
            }

            DataTable dt = new DataTable("Detalle");

            dt.Columns.Add("pv_estado");
            dt.Columns.Add("pn_id");
            dt.Columns.Add("pv_observacion_act");
            dt.Columns.Add("pv_estado_proceso");
            dt.Columns.Add("pv_dep_cod_realiza_comp");
            dt.Columns.Add("pn_codigo_usu_realiza_comp");
            dt.Columns.Add("pn_cantidad_entrega");
            dt.Columns.Add("pn_cantidad_realiza_compra");
            dt.Columns.Add("pv_estado_realiza_compra");

            for (int i = 0; i < grDetalleSolicitud.Rows.Count; i++)
            {
                if (((CheckBox)grDetalleSolicitud.Rows[i].FindControl("chkSelec")).Checked == true)
                {
                    if (((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtObservacionesGRDDETSOLI")).Text.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("Tiene que Ingresar las Observaciones.<br> Verificar el registro número: " + ((Label)grDetalleSolicitud.Rows[i].FindControl("lblNumeroFilaGRDDETGRUPOR")).Text);
                        return;
                    }

                    if (((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlEstadosGRDDETSOLI")).SelectedValue == "A")
                    {
                        if (((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlProcesosGRDDETSOLI")).SelectedValue == "0")
                        {
                            OKMessageBox1.ShowMessage("Tiene que Selecccionar el tipo de Proceso. <br> Verificar el registro número:" + ((Label)grDetalleSolicitud.Rows[i].FindControl("lblNumeroFilaGRDDETGRUPOR")).Text);
                            return;
                        }

                        if (((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlProcesosGRDDETSOLI")).SelectedValue == "C")
                        {
                            /*if (((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlDepartamentoGRDDETSOLI")).SelectedValue == "0")
                            {
                                OKMessageBox1.ShowMessage("Tiene que seleccionar el departamento. <br> Verificar el registro número: " + ((Label)grDetalleSolicitud.Rows[i].FindControl("lblNumeroFilaGRDDETGRUPOR")).Text);
                                return;
                            }

                            if (((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlUsuarioDestionoGRDDETSOLI")).SelectedValue == "0")
                            {
                                OKMessageBox1.ShowMessage("Tiene que seleccionar el usuario. <br> Verificar el registro número: " + ((Label)grDetalleSolicitud.Rows[i].FindControl("lblNumeroFilaGRDDETGRUPOR")).Text);
                                return;
                            }*/

                            if (((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtEntregarGRDDETSOLI")).Text.Length == 0)
                            {
                                OKMessageBox1.ShowMessage("Tiene que ingresar el número de items a entregar.<br> Verificar el registro número: " + ((Label)grDetalleSolicitud.Rows[i].FindControl("lblNumeroFilaGRDDETGRUPOR")).Text);
                                return;
                            }

                            if (Convert.ToDecimal(((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtEntregarGRDDETSOLI")).Text) < 0)
                            {
                                OKMessageBox1.ShowMessage("El número de items ingresados para la entrega tiene que ser mayor o igual cero.<br> Verificar el registro número: " + ((Label)grDetalleSolicitud.Rows[i].FindControl("lblNumeroFilaGRDDETGRUPOR")).Text);
                                return;
                            }

                            if (((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtRealizarCompraGRDDETSOLI")).Text.Length == 0)
                            {
                                OKMessageBox1.ShowMessage("Tiene que ingresar el número de item para realizar la compra.<br> Verificar el registro número: " + ((Label)grDetalleSolicitud.Rows[i].FindControl("lblNumeroFilaGRDDETGRUPOR")).Text);
                                return;
                            }

                            if (Convert.ToDecimal(((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtRealizarCompraGRDDETSOLI")).Text) < 0)
                            {
                                OKMessageBox1.ShowMessage("El número de items ingresados para realizar la compra tiene que ser mayor o igual a cero.<br> Verificar el registro número: " + ((Label)grDetalleSolicitud.Rows[i].FindControl("lblNumeroFilaGRDDETGRUPOR")).Text);
                                return;
                            }

                            sSumaItems = Convert.ToDecimal(((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtEntregarGRDDETSOLI")).Text) + Convert.ToDecimal(((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtRealizarCompraGRDDETSOLI")).Text);

                            if (sSumaItems > Convert.ToDecimal(((Label)grDetalleSolicitud.Rows[i].FindControl("lblCantidadGRDDEP")).Text))
                            {
                                OKMessageBox1.ShowMessage("El número de items no puede superar la cantidad total.<br> Verificar el registro número: " + ((Label)grDetalleSolicitud.Rows[i].FindControl("lblNumeroFilaGRDDETGRUPOR")).Text);
                                return;
                            }
                        }
                    }

                    DataRow dw = dt.NewRow();

                    dw["pv_estado"] = ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlEstadosGRDDETSOLI")).SelectedValue;
                    dw["pn_id"] = ((Label)grDetalleSolicitud.Rows[i].FindControl("lblIdGRDDEP")).Text;
                    dw["pv_observacion_act"] = ((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtObservacionesGRDDETSOLI")).Text;

                    if (((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlEstadosGRDDETSOLI")).SelectedValue != "N")
                    {
                        if (Convert.ToDecimal(((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtEntregarGRDDETSOLI")).Text) > 0)
                            dw["pv_estado_proceso"] = "E";
                        else
                            dw["pv_estado_proceso"] = "";


                        if (Convert.ToDecimal(((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtRealizarCompraGRDDETSOLI")).Text) > 0)
                            dw["pv_estado_realiza_compra"] = "C";
                        else
                            dw["pv_estado_realiza_compra"] = "";
                    }
                    else
                    {
                        dw["pv_estado_realiza_compra"] = "";
                    }


                    //dw["pv_estado_proceso"] = ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlProcesosGRDDETSOLI")).SelectedValue;
                    dw["pv_dep_cod_realiza_comp"] = "010";//((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlDepartamentoGRDDETSOLI")).SelectedValue;
                    dw["pn_codigo_usu_realiza_comp"] = "3";//((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlUsuarioDestionoGRDDETSOLI")).SelectedValue.Length == 0 ? "0" : ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlUsuarioDestionoGRDDETSOLI")).SelectedValue;
                    dw["pn_cantidad_entrega"] = ((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtEntregarGRDDETSOLI")).Text.Length == 0 ? "0" : ((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtEntregarGRDDETSOLI")).Text;
                    dw["pn_cantidad_realiza_compra"] = ((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtRealizarCompraGRDDETSOLI")).Text.Length == 0 ? "0" : ((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtRealizarCompraGRDDETSOLI")).Text;

                    dt.Rows.Add(dw);
                }
            }
            
            if ((new clsActivosFijos((objGeneral)Session["servidor"])).ActualizaEstadosDetalleSoliCompra(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                       lblCodigoDocumento.Text, lblNumeroSolicitud.Text, ((objUsario)Session["usuarios"]).SCodigoUser, dt, out sPv_Error, out sError))
            {
                if (sPv_Error.Length == 0)
                {
                    OKMessageBox1.ShowMessage("El Detalle se ha guardado Exitosamente");
                    RecuperarDatosDetalle(out sMensajeError, out sEtiqueta);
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
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR DETALLE", sPv_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR DETALLE");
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
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR GUARDAR DETALLE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR DETALLE");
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR DETALLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR DETALLE");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlProcesosGRDDETSOLI_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            for (int i = 0; i < grDetalleSolicitud.Rows.Count; i++)
            {
                if (((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlProcesosGRDDETSOLI")).SelectedValue == "C")
                {
                    ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlUsuarioDestionoGRDDETSOLI")).Enabled = true;
                    ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlUsuarioDestionoGRDDETSOLI")).SelectedValue = "0";
                    ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlDepartamentoGRDDETSOLI")).Enabled = true;
                    ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlDepartamentoGRDDETSOLI")).SelectedValue = "0";
                    ((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtEntregarGRDDETSOLI")).Enabled = true;

                    if (((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlEstadosGRDDETSOLI")).SelectedValue == "N")
                    {
                        ((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtEntregarGRDDETSOLI")).Text = null;
                        ((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtRealizarCompraGRDDETSOLI")).Text = null;
                    }
                    else
                    {
                        ((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtEntregarGRDDETSOLI")).Text = "0";
                        ((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtRealizarCompraGRDDETSOLI")).Text = ((Label)grDetalleSolicitud.Rows[i].FindControl("lblCantidadGRDDEP")).Text;
                    }
                }
                else
                {
                    ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlDepartamentoGRDDETSOLI")).Enabled = false;
                    ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlDepartamentoGRDDETSOLI")).SelectedValue = "0";
                    ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlUsuarioDestionoGRDDETSOLI")).Enabled = false;
                    ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlUsuarioDestionoGRDDETSOLI")).SelectedValue = "0";
                    ((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtEntregarGRDDETSOLI")).Enabled = false;
                    ((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtRealizarCompraGRDDETSOLI")).Enabled = false;
                    ((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtEntregarGRDDETSOLI")).Text = null;
                    ((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtRealizarCompraGRDDETSOLI")).Text = null;

                    if (((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlEstadosGRDDETSOLI")).SelectedValue == "N")
                    {
                        ((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtEntregarGRDDETSOLI")).Text = null;
                        ((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtRealizarCompraGRDDETSOLI")).Text = null;
                    }
                    else
                    {
                        ((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtEntregarGRDDETSOLI")).Text = ((Label)grDetalleSolicitud.Rows[i].FindControl("lblCantidadGRDDEP")).Text;
                        ((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtRealizarCompraGRDDETSOLI")).Text = "0";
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : PROCESOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : PROCESOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlDepartamentoGRDDETSOLI_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        try
        {
            for (int i = 0; i < grDetalleSolicitud.Rows.Count; i++)
            {
                if (((CheckBox)grDetalleSolicitud.Rows[i].FindControl("chkSelec")).Checked == true)
                {
                    if (((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlProcesosGRDDETSOLI")).SelectedValue == "C")
                    {
                        ListaUsuariosDepartamentos(i, ((DropDownList)grDetalleSolicitud.Rows[i].FindControl("ddlDepartamentoGRDDETSOLI")).SelectedValue, out sMensajeError, out sEtiqueta);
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR DEPARTAMENTO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR DEPARTAMENTO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnCalcularItems_Click(object sender, EventArgs e)
    {
        try
        {
            for (int i = 0; i < grDetalleSolicitud.Rows.Count; i++)
            {
                if (((CheckBox)grDetalleSolicitud.Rows[i].FindControl("chkSelec")).Checked == true)
                {
                    if (((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtEntregarGRDDETSOLI")).Text.Length != 0)
                    {
                        if (Convert.ToDecimal(((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtEntregarGRDDETSOLI")).Text) > Convert.ToDecimal(((Label)grDetalleSolicitud.Rows[i].FindControl("lblCantidadGRDDEP")).Text))
                        {
                            ((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtEntregarGRDDETSOLI")).Text = ((Label)grDetalleSolicitud.Rows[i].FindControl("lblCantidadGRDDEP")).Text;
                            ((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtRealizarCompraGRDDETSOLI")).Text = "0";
                            OKMessageBox1.ShowMessage("La Cantidad a entregar en mayor a la cantidad solicitada...");
                            return;
                        }

                        ((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtRealizarCompraGRDDETSOLI")).Text = Convert.ToDecimal(Convert.ToDecimal(((Label)grDetalleSolicitud.Rows[i].FindControl("lblCantidadGRDDEP")).Text) -
                                                                                                                                  Convert.ToDecimal(((TextBox)grDetalleSolicitud.Rows[i].FindControl("txtEntregarGRDDETSOLI")).Text)).ToString();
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CALCULO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CALCULO");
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