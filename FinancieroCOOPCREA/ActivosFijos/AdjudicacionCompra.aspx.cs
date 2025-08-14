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
using CapaDeValidacion;

public partial class ActivosFijos_AdjudicacionCompra : System.Web.UI.Page
{
    string sCodigoOpcion = "TRAMI_COMP_ACT_FIJOS";
    string sSubCodigo = "ACTFIJO_TRAMITE";
    const string CODIGO_OPCION = "TRAMI_COMP_ACT_FIJOS";

    string sPV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            rblTipoBusqueda_SelectedIndexChanged(null, null);
            rblBusquedaProf_SelectedIndexChanged(null, null);

            ListDepartamentos(out sMensajeError, out sEtiqueta);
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

            lblNumROW.Text = "0";
        }
    }

    public void ListDepartamentos(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet dt = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaDepartamentos(((objUsario)Session["usuarios"]).SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                ddlDepartamento.DataValueField = "DEP_CODIGO";
                ddlDepartamento.DataTextField = "DEP_DESCRIPCION";

                ddlDepartamento.DataSource = dt.Tables[0];
                ddlDepartamento.DataBind();

                ddlDepartamento_SelectedIndexChanged(null, null);


                ddlDepartamentosProf.DataValueField = "DEP_CODIGO";
                ddlDepartamentosProf.DataTextField = "DEP_DESCRIPCION";

                ddlDepartamentosProf.DataSource = dt.Tables[0];
                ddlDepartamentosProf.DataBind();

                ddlDepartamentosProf_SelectedIndexChanged(null, null);
            }
            else
            {
                sEtiqueta = "ERROR : LISTAR DEPARTAMENTOS";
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR DEPARTAMENTOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR DEPARTAMENTOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void ListaUsuarios(string sCodigoDepartamento, out DataSet ds,out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        ds = null;

        try
        {
            ds = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaUsuariosDep(((objUsario)Session["usuarios"]).SCodigoEmp, sCodigoDepartamento, out sError);
            if (sError.Length != 0)
            {
                sEtiqueta = "ERROR : LISTAR USUARIOS";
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTAR USUARIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTAR USUARIOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void RecuperarDatosCabeceraDetalle(string sActCodigoTramiteComp, out DataSet ds,out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        ds = null;

        try
        {
            ds = (new clsActivosFijos((objGeneral)Session["servidor"])).BusquedaAdjudicacionCompra("CD",sActCodigoTramiteComp, "01/01/1900", "01/01/1900", "",out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : RECUPERAR SOLICITUD";
                    sMensajeError = sPV_Error;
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

    protected void rblTipoBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {
        pnlFechas.Enabled = false;
        TxtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        ddlDepartamento.Enabled = false;
        ddlUsuarios.Enabled = false;

        if (rblTipoBusqueda.SelectedValue == "FE")
            pnlFechas.Enabled = true;

        if (rblTipoBusqueda.SelectedValue == "DEP")
            ddlDepartamento.Enabled = true;

        if (rblTipoBusqueda.SelectedValue == "CU")
        {
            ddlDepartamento.Enabled = true;
            ddlUsuarios.Enabled = true;
        }

    }

    protected void ddlDepartamento_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        DataSet ds;

        ListaUsuarios(ddlDepartamento.SelectedValue, out ds,out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
            return;
        }
        else
        {
            ddlUsuarios.DataValueField = "codigo_usuario";
            ddlUsuarios.DataTextField = "usu_nombres";

            ddlUsuarios.DataSource = ds.Tables[0];
            ddlUsuarios.DataBind();
        }
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        try
        {
            lblNumROW.Text = "0";
            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).BusquedaAdjudicacionCompra(rblTipoBusqueda.SelectedValue, "-1", TxtFechaInicial.Text,
                                                                               txtFechaFinal.Text, "P",out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdTramiteActFijos.DataSource = ds.Tables[0];
                    grdTramiteActFijos.DataBind();

                    grdDetalleProformas.DataSource = null;
                    grdDetalleProformas.DataBind();
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ACTUALIZAR", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ACTUALIZAR");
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
                OKMessageBox1.ShowMessage(sError, "ERROR : BUSCAR");
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSCAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSCAR");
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdTramiteActFijos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string sMensajeError, sEtiqueta;

        if (e.CommandName == "seleccionar")
        {
            DataSet ds = null;
            try
            {
                grdTramiteActFijos.Rows[int.Parse(lblNumROW.Text)].BackColor = System.Drawing.Color.White;

                int sNumROW = int.Parse(e.CommandArgument.ToString());

                lblNumROW.Text = sNumROW.ToString();

                grdTramiteActFijos.Rows[sNumROW].BackColor = System.Drawing.Color.Yellow;

                lblTramiteCompra.Text = ((Label)grdTramiteActFijos.Rows[sNumROW].FindControl("lblNumeroTramiteCompraGRDACT")).Text;

                RecuperarDatosCabeceraDetalle(((Label)grdTramiteActFijos.Rows[sNumROW].FindControl("lblNumeroTramiteCompraGRDACT")).Text,
                                              out ds,out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                    return;
                }
                else
                {
                    grdDetalleProformas.DataSource = ds.Tables[0];
                    grdDetalleProformas.DataBind();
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

    protected void grdDetalleProformas_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "proforma")
        {
            try
            {
                for (int i = 0; i < grdDetalleProformas.Rows.Count; i++)
                    grdDetalleProformas.Rows[i].BackColor = System.Drawing.Color.White;


                int rowNum = int.Parse(e.CommandArgument.ToString());
                grdDetalleProformas.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;


                string sCodigoProveedor = ((Label)grdDetalleProformas.Rows[rowNum].FindControl("lblCodigoProveedorGRDDETPROF")).Text;

                if (sCodigoProveedor.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No se puede cargar la documentologia por que no existe el código del proveedor...");
                    return;
                }

                if (lblTramiteCompra.Text.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No existe el número de tramite de compra...");
                    return;
                }

                string sActiva = "A";
                IframeDOCUFIN.Attributes["src"] = "../Documentologia/Documentacion.aspx?CODIGO=" + sCodigoOpcion + "&SUBCODIGO=" + sSubCodigo + "&CODIGO_SOCIO=" + "0" + "&NUMERO_OPERACION=" + sCodigoProveedor + "&ACTIVA=" + sActiva + "&CODIGO_ALTERNO=" + lblTramiteCompra.Text;
                ModalPopupExtender_DOCUFIN.Show();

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

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        try
        {
            int aux = 0;
            DataTable dt = new DataTable("Proformas");

            dt.Columns.Add("pv_observaciones_actualiza");
            dt.Columns.Add("pv_estado");
            dt.Columns.Add("pv_prov_codigo");

            if (lblTramiteCompra.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se puede actualizar por que no existe el número del Tramite de compra...");
                return;
            }

            for (int i = 0; i < grdDetalleProformas.Rows.Count; i++)
            {
                if (((RadioButton)grdDetalleProformas.Rows[i].FindControl("rbSeleccionaGRDDETPROF")).Checked == true)
                {
                    if (((TextBox)grdDetalleProformas.Rows[i].FindControl("txtObservacionesUpdateGRDDETPROF")).Text.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("Tiene que ingresar las observaciones...");
                        return;
                    }


                    DataRow dw = dt.NewRow();

                    dw["pv_observaciones_actualiza"] = ((TextBox)grdDetalleProformas.Rows[i].FindControl("txtObservacionesUpdateGRDDETPROF")).Text;
                    dw["pv_estado"] = "A";
                    dw["pv_prov_codigo"] = ((Label)grdDetalleProformas.Rows[i].FindControl("lblCodigoProveedorGRDDETPROF")).Text;

                    dt.Rows.Add(dw);

                    aux++;
                }
                else
                {
                    DataRow dw = dt.NewRow();

                    dw["pv_observaciones_actualiza"] = ((TextBox)grdDetalleProformas.Rows[i].FindControl("txtObservacionesUpdateGRDDETPROF")).Text;
                    dw["pv_estado"] = "R";
                    dw["pv_prov_codigo"] = ((Label)grdDetalleProformas.Rows[i].FindControl("lblCodigoProveedorGRDDETPROF")).Text;

                    dt.Rows.Add(dw);
                }
            }

            if (aux == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que seleccionar una de las Proformas...");
                return;
            }

            if ((new clsActivosFijos((objGeneral)Session["servidor"])).ActualizarTramiteCompra(lblTramiteCompra.Text, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                       ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SNombreMaquina, dt,out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    OKMessageBox1.ShowMessage("La Información se actualizó exitosamente...");
                    btnBuscar_Click(null, null);
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPV_Error, "MENSAJE BD : ACTUALIZAR");
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ACTUALIZAR", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ACTUALIZAR");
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
                OKMessageBox1.ShowMessage(sError, "ERROR : ACTUALIZAR");
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ACTUALIZAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ACTUALIZAR");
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

           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR PROFORMA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR PROFORMA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void rblBusquedaProf_SelectedIndexChanged(object sender, EventArgs e)
    {
        pnlFechasProf.Enabled = false;
        txtFechaInicialProf.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtFechaFinalProf.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        ddlDepartamentosProf.Enabled = false;
        ddlUsuariosProf.Enabled = false;

        if (rblBusquedaProf.SelectedValue == "FE")
            pnlFechasProf.Enabled = true;

        if (rblBusquedaProf.SelectedValue == "DEP")
            ddlDepartamento.Enabled = true;

        if (rblBusquedaProf.SelectedValue == "CU")
        {
            ddlDepartamentosProf.Enabled = true;
            ddlUsuariosProf.Enabled = true;
        }
    }

    protected void ddlDepartamentosProf_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        DataSet ds;
        ListaUsuarios(ddlDepartamento.SelectedValue, out ds,out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
            return;
        }
        else
        {
            ddlUsuariosProf.DataValueField = "codigo_usuario";
            ddlUsuariosProf.DataTextField = "usu_nombres";

            ddlUsuariosProf.DataSource = ds.Tables[0];
            ddlUsuariosProf.DataBind();
        }
    }

    protected void btnBuscarProf_Click(object sender, EventArgs e)
    {
        try
        {
            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).BusquedaAdjudicacionCompra(rblBusquedaProf.SelectedValue, "-1", txtFechaInicialProf.Text,
                                                                                txtFechaFinalProf.Text, "T",out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdTramiteProf.DataSource = ds.Tables[0];
                    grdTramiteProf.DataBind();

                    grdProformasTrami.DataSource = null;
                    grdProformasTrami.DataBind();
                }
                else
                {
                    OKMessageBox1.ShowMessage(sPV_Error, "MENSAJE BD : BUSCAR");
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: BUSCAR", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : BUSCAR");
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
                OKMessageBox1.ShowMessage(sError, "ERROR : BUSCAR");
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSCAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSCAR");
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

       
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdTramiteProf_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string sMensajeError, sEtiqueta;

        if (e.CommandName == "seleccionar")
        {
            DataSet ds = null;
            try
            {
                grdTramiteProf.Rows[int.Parse(lblNumROW.Text)].BackColor = System.Drawing.Color.White;

                int sNumROW = int.Parse(e.CommandArgument.ToString());

                lblNumROW.Text = sNumROW.ToString();

                grdTramiteProf.Rows[sNumROW].BackColor = System.Drawing.Color.Yellow;

                RecuperarDatosCabeceraDetalle(((Label)grdTramiteProf.Rows[sNumROW].FindControl("lblNumeroTramiteCompraGRDACTPROF")).Text,
                                              out ds, out sMensajeError, out sEtiqueta);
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
                    grdProformasTrami.DataSource = ds.Tables[0];
                    grdProformasTrami.DataBind();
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

    protected void grdProformasTrami_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "proforma")
        {
            try
            {
                for (int i = 0; i < grdProformasTrami.Rows.Count; i++)
                    grdProformasTrami.Rows[i].BackColor = System.Drawing.Color.White;


                int rowNum = int.Parse(e.CommandArgument.ToString());
                grdProformasTrami.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;


                string sCodigoProveedor = ((Label)grdProformasTrami.Rows[rowNum].FindControl("lblCodigoProveedorGRDDETPROFTRA")).Text;

                if (sCodigoProveedor.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No se puede cargar la documentologia por que no existe el código del proveedor...");
                    return;
                }

                string sActiva = "A";
                IframeDOCUFIN.Attributes["src"] = "../Documentologia/Documentacion.aspx?CODIGO=" + sCodigoOpcion + "&SUBCODIGO=" + sSubCodigo + "&CODIGO_SOCIO=" + "0" + "&NUMERO_OPERACION=" + sCodigoProveedor + "&ACTIVA=" + sActiva + "&CODIGO_ALTERNO=0";
                ModalPopupExtender_DOCUFIN.Show();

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

             

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DIGITALIZAR 1", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DIGITALIZAR 1");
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

    protected void grdProformasTrami_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            if(((Label)e.Row.FindControl("lblEstadoGRDDETPROFTRA")).Text == "A")
                e.Row.BackColor = System.Drawing.ColorTranslator.FromHtml("#a2f30a");
            else
                e.Row.BackColor = System.Drawing.ColorTranslator.FromHtml("#ea7358");
        }
    }
}