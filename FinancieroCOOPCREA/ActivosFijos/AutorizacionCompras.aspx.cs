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

public partial class ActivosFijos_AutorizacionCompras : System.Web.UI.Page
{
    string sCodigoOpcion = "TRAMI_COMP_ACT_FIJOS";
    string sSubCodigo = "ACTFIJO_TRAMITE";
    const string CODIGO_OPCION = "TRAMI_COMP_ACT_FIJOS";

    string sPV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            rblTipoBusqueda_SelectedIndexChanged(null, null);
        }
    }

    public void ListaAdjudicacionCompras(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaComprasAdjudicacion(((objUsario)Session["usuarios"]).SCodigoUser,rblTipoBusqueda.SelectedValue,out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdComprasAutorizar.DataSource = ds.Tables[0];
                    grdComprasAutorizar.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTA";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR :  LISTA";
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

        
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdComprasAutorizar_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "proforma")
        {
            try
            {
                for (int i = 0; i < grdComprasAutorizar.Rows.Count; i++)
                    grdComprasAutorizar.Rows[i].BackColor = System.Drawing.Color.White;


                int rowNum = int.Parse(e.CommandArgument.ToString());
                grdComprasAutorizar.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;


                string sCodigoProveedor = ((Label)grdComprasAutorizar.Rows[rowNum].FindControl("lblCodigoProveedorGRDCOMAUT")).Text;
                string sCodigoTramiComp = ((Label)grdComprasAutorizar.Rows[rowNum].FindControl("lblNumeroTramiteCompraGRDCOMAUT")).Text;

                if (sCodigoProveedor.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No se puede cargar la documentologia por que no existe el código del proveedor...");
                    return;
                }

                if (sCodigoTramiComp.Length == 0)
                {
                    OKMessageBox1.ShowMessage("No existe el número de tramite de compra...");
                    return;
                }

                string sActiva = "A";
                IframeDOCUFIN.Attributes["src"] = "../Documentologia/Documentacion.aspx?CODIGO=" + sCodigoOpcion + "&SUBCODIGO=" + sSubCodigo + "&CODIGO_SOCIO=" + "0" + "&NUMERO_OPERACION=" + sCodigoProveedor + "&ACTIVA=" + sActiva + "&CODIGO_ALTERNO=" + sCodigoTramiComp;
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

    protected void chkSelec_CheckedChanged(object sender, EventArgs e)
    {
        try
        {
            for (int i = 0; i < grdComprasAutorizar.Rows.Count; i++)
            {
                if (((CheckBox)grdComprasAutorizar.Rows[i].FindControl("chkSelec")).Checked == true)
                {
                    grdComprasAutorizar.Rows[i].BackColor = System.Drawing.Color.Yellow;
                    ((DropDownList)grdComprasAutorizar.Rows[i].FindControl("ddlEstadosGRDCOMAUT")).Enabled = true;
                    ((DropDownList)grdComprasAutorizar.Rows[i].FindControl("ddlObservacionesGRDCOMAUT")).Enabled = true;
                }
                else
                {
                    grdComprasAutorizar.Rows[i].BackColor = System.Drawing.Color.White;
                    ((DropDownList)grdComprasAutorizar.Rows[i].FindControl("ddlEstadosGRDCOMAUT")).Enabled = false;
                    ((DropDownList)grdComprasAutorizar.Rows[i].FindControl("ddlObservacionesGRDCOMAUT")).Enabled = false;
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

           

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR SOLICITUD", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR SOLICITUD");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdComprasAutorizar_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            try
            {
                DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaPrioridades("9", out sError);
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        DropDownList DropDownList1 = (DropDownList)e.Row.FindControl("ddlEstadosGRDCOMAUT");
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
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR ESTADOS GRID", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR ESTADOS GRID");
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

                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR ESTADOS GRID", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR ESTADOS GRID");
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
                DataSet ds = (new clsActivosFijos((objGeneral)Session["servidor"])).ListaPrioridades("30", out sError);
                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count > 0)
                    {
                        DropDownList DropDownList1 = (DropDownList)e.Row.FindControl("ddlObservacionesGRDCOMAUT");
                        DropDownList1.DataSource = ds.Tables[0];
                        DropDownList1.DataTextField = "DESCRIPCION_CAMPO";
                        DropDownList1.DataValueField = "CODIGO_CAMPO";
                        DropDownList1.DataBind();

                        DropDownList1.Enabled = false;
                    }
                }
                else
                {

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR ESTADOS GRID", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR ESTADOS GRID");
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


                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR TIPOS OBSERVACIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR TIPOS OBSERVACIÓN");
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

    protected void btnActualizar_Click(object sender, EventArgs e)
    {
        try
        {
            string sMensajeError, sEtiqueta;

            DataTable dt = new DataTable("AutorizacionCompras");

            dt.Columns.Add("pn_act_codigo_tramite_comp");
            dt.Columns.Add("pv_observaciones_autoriza");
            dt.Columns.Add("pv_estado");
            dt.Columns.Add("pv_prov_codigo");
            dt.Columns.Add("pn_codigo_autoriza_obs");

            for (int i = 0; i < grdComprasAutorizar.Rows.Count; i++)
            {
                if (((CheckBox)grdComprasAutorizar.Rows[i].FindControl("chkSelec")).Checked == true)
                {
                    if (((DropDownList)grdComprasAutorizar.Rows[i].FindControl("ddlObservacionesGRDCOMAUT")).SelectedValue.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("Tiene que ingresar las observaciones de la Solicitud # " +
                                                 ((Label)grdComprasAutorizar.Rows[i].FindControl("lblNumeroTramiteCompraGRDCOMAUT")).Text);
                        return;
                    }

                    if (((DropDownList)grdComprasAutorizar.Rows[i].FindControl("ddlObservacionesGRDCOMAUT")).SelectedValue == "-1")
                    {
                        OKMessageBox1.ShowMessage("Tiene que seleccionar un tipo de observación de la Solicitud # " +
                                                 ((Label)grdComprasAutorizar.Rows[i].FindControl("lblNumeroTramiteCompraGRDCOMAUT")).Text);
                        return;
                    }

                    if (((DropDownList)grdComprasAutorizar.Rows[i].FindControl("ddlEstadosGRDCOMAUT")).SelectedValue == "0")
                    {
                        OKMessageBox1.ShowMessage("Tiene que seleccionar el estado de la Solicitud # " +
                                                 ((Label)grdComprasAutorizar.Rows[i].FindControl("lblNumeroTramiteCompraGRDCOMAUT")).Text);
                        return;
                    }

                    DataRow dw = dt.NewRow();

                    dw["pn_act_codigo_tramite_comp"] = ((Label)grdComprasAutorizar.Rows[i].FindControl("lblNumeroTramiteCompraGRDCOMAUT")).Text;
                    dw["pv_observaciones_autoriza"] = ((DropDownList)grdComprasAutorizar.Rows[i].FindControl("ddlObservacionesGRDCOMAUT")).SelectedItem;
                    dw["pv_estado"] = ((DropDownList)grdComprasAutorizar.Rows[i].FindControl("ddlEstadosGRDCOMAUT")).SelectedValue;
                    dw["pv_prov_codigo"] = ((Label)grdComprasAutorizar.Rows[i].FindControl("lblCodigoProveedorGRDCOMAUT")).Text;
                    dw["pn_codigo_autoriza_obs"] = ((DropDownList)grdComprasAutorizar.Rows[i].FindControl("ddlObservacionesGRDCOMAUT")).SelectedValue;

                    dt.Rows.Add(dw);
                }
            }

            if ((new clsActivosFijos((objGeneral)Session["servidor"])).ActualizaAutorizacionCompra(((objUsario)Session["usuarios"]).SCodigoUser,
                                                                      ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                      dt, out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    OKMessageBox1.ShowMessage("La Información se actualizo exitosamente...");
                    ListaAdjudicacionCompras(out sMensajeError, out sEtiqueta);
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
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ACTUALIZAR INFORMACIÓN", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ACTUALIZAR INFORMACIÓN");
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
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ACTUALIZAR INFORMACIÓN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ACTUALIZAR INFORMACIÓN");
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

           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ACTUALIZAR INFORMACIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ACTUALIZAR INFORMACIÓN");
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
        string sMensajeError, sEtiqueta;

        ListaAdjudicacionCompras(out sMensajeError, out sEtiqueta);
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