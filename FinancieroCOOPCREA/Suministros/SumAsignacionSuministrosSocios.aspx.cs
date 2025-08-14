using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Diagnostics;
using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosSuministros;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Net;
using CapaDeValidacion;

public partial class Suministros_SumAsignacionSuministrosSocios : System.Web.UI.Page
{
    r2d2 rd = new r2d2();

    string sPV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;

    const string CODIGO_OPCION = "SUM_ASIGNACION_SUMI_SOCIOS";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            txtNombreSocio.Enabled = false;
            txtNombreSocioBusca.Enabled = false;

            ListaSuministros(out sMensajeError, out sEtiqueta);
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

            dsSuministros.dtDetalleAsigSumiSocioDataTable dtDetalle = new dsSuministros.dtDetalleAsigSumiSocioDataTable();
            ViewState.Add("detalleSum", dtDetalle);
            grdSuminitrosDetalle.DataSource = dtDetalle;
            grdSuminitrosDetalle.DataBind();

            TabContainer1.ActiveTabIndex = 0;

            rblTipoBusqueda_SelectedIndexChanged(null, null);
            lblNumeroRegGRD.Text = "0";

            btnGuardar.Enabled = true;
            btnRealizarEntrega.Enabled = true;
        }
    }

    public void ListaSuministros(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = ((new clsSuministros((objGeneral)Session["servidor"])).ListaSuministrosSocios(((objUsario)Session["usuarios"]).SCodSuc,out sPV_Error, out sError));
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdSuministros.DataSource = ds.Tables[0];
                    grdSuministros.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTAR SUMINISTROS";
                    sMensajeError = sPV_Error;
                    
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTAR SUMINISTROS";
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

            sEtiqueta = "Exception : LISTAR SUMINISTROS";
           

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    public void ListaRecepcionSuministros(out DataSet ds,out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        ds = null;

        try
        {
            ds = ((new clsSuministros((objGeneral)Session["servidor"])).ListaRecepcionSocios(((objUsario)Session["usuarios"]).SCodSuc, out sPV_Error, out sError));
            if (sError.Length == 0)
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : LISTAR RCEPCIÓN SUMINISTROS";
                    sMensajeError = sPV_Error;

                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTAR RCEPCIÓN SUMINISTROS";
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

            sEtiqueta = "Exception : LISTAR RCEPCIÓN SUMINISTROS";
          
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

    public void GuardarAsignacion(DataTable dt,out string sOutPutNumeroAsignacion, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        sOutPutNumeroAsignacion = "";
        
        try
        {
            if ((new clsSuministros((objGeneral)Session["servidor"])).GuardarAsignacionSuministro("GRABAR", txtCodigoSocio.Text, txtObservaciones.Text,
                                                                          ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                          ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                          ((objUsario)Session["usuarios"]).SNombreMaquina, "P", "-1",lblNumeroAsignacion.Text, dt,
                                                                          out sOutPutNumeroAsignacion, out sPV_Error, out sError))
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : GUARDAR ASIGNACIÓN";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = sError;
                sMensajeError = "ERROR : GUARDAR ASIGNACIÓN";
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

            sEtiqueta = "Exception : GUARDAR ASIGNACIÓN";
            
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

    public void ListaAsignacionSocios(string sTipoBusqueda, string sFiltro, string sFechaInicial, string sFechaFinal,out DataSet ds,out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        ds = null;


        try
        {
            ds = ((new clsSuministros((objGeneral)Session["servidor"])).ListaAsignacionSocios(sTipoBusqueda, sFiltro, sFechaInicial, sFechaFinal, out sPV_Error, out sError));
            if (sError.Length == 0)
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : LISTA ASIGNACIÓN";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA ASIGNACIÓN";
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

            sEtiqueta = "Exception : LISTA ASIGNACIÓN";
          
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

    protected void btnBuscaDatosSocio_Click(object sender, EventArgs e)
    {
        try
        {
            List<string> L = rd.sith(txtCodigoSocio.Text);
            txtCodigoSocio.Text = L[0].ToString();

            //DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select mcli_apellido_pat || ' ' || mcli_apellido_mat || ' ' || mcli_nombres nombres_socio from socios where codigo_socio=" + txtCodigoSocio.Text, out sError));
            DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres as nombres_socio from VIMACOOP.pers_personas_naturales pn where pn.codigo_persona=" + txtCodigoSocio.Text, out sError));
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    txtNombreSocio.Text = ds.Tables[0].Rows[0]["nombres_socio"].ToString();
                }
                else
                {
                    OKMessageBox1.ShowMessage("No ha encontrado ningun socio con el códiog ingresado...");
                }
            }
            else
            {
              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : NOMBRES SOCIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : NOMBRES SOCIO");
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : NOMBRES SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : NOMBRES SOCIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnAgregar_Click(object sender, EventArgs e)
    {
        string sMensajeError = "";
        try
        {
            DataTable dtDetalle = (DataTable)ViewState["detalleSum"];

            for (int i = 0; i < grdSuministros.Rows.Count; i++)
            {
                if (((TextBox)grdSuministros.Rows[i].FindControl("txtCantidadGRDSUM")).Text.Length != 0 &&
                    Convert.ToDecimal(((TextBox)grdSuministros.Rows[i].FindControl("txtCantidadGRDSUM")).Text) != 0)
                {
                    DataRow[] resultado = dtDetalle.Select("PROD_CODIGO='" + ((Label)grdSuministros.Rows[i].FindControl("lblCodigoSuministroGRDSUM")).Text + "'");
                    if (resultado.Count() == 0)
                    {

                        dtDetalle.Rows.Add(((Label)grdSuministros.Rows[i].FindControl("lblCodigoSuministroGRDSUM")).Text,//--PROD_CODIGO
                                           ((Label)grdSuministros.Rows[i].FindControl("lblDescripcionSuministroGRDSUM")).Text,//--PROD_DESCRIPCION
                                           ((TextBox)grdSuministros.Rows[i].FindControl("txtCantidadGRDSUM")).Text//--CANTIDAD
                                           );
                    }
                    else
                    {
                        sMensajeError = sMensajeError + " " + ((Label)grdSuministros.Rows[i].FindControl("lblCodigoSuministroGRDSUM")).Text + " " +
                                                              ((Label)grdSuministros.Rows[i].FindControl("lblDescripcionSuministroGRDSUM")).Text + "<br>";
                    }
                }
            }


            ViewState["detalleSum"] = dtDetalle;
            grdSuminitrosDetalle.DataSource = dtDetalle;
            grdSuminitrosDetalle.DataBind();

            if (sMensajeError.Length != 0)
                OKMessageBox1.ShowMessage("Los siguientes suministros no se agregaron debido a que ya existe en el detalle.<br><br>" + sMensajeError);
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : AGREGAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : AGREGAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdSuminitrosDetalle_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());
                DataTable dtDetalle = (DataTable)ViewState["detalleSum"];
                dtDetalle.Rows.RemoveAt(rowNum);
                ViewState["detalleSum"] = dtDetalle;
                grdSuminitrosDetalle.DataSource = dtDetalle;
                grdSuminitrosDetalle.DataBind();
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

               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR SUMINISTRO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR SUMINISTRO");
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
        Response.Redirect("SumAsignacionSuministrosSocios.aspx");
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sOutPutNumeroAsignacion, sMensajeError, sEtiqueta;
        DataSet ds = null;

        DataTable dtDetalle = new DataTable();
        DataTable dtDetalleRecep = new DataTable();

        dtDetalle.Columns.Add("sum_codigo_recepcion");
        dtDetalle.Columns.Add("prod_codigo");
        dtDetalle.Columns.Add("cantidad");

        ListaRecepcionSuministros(out ds, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
            return;

        int sCantidadAsigna = 0, sCantidadRecep = 0;

        for (int i = 0; i < grdSuminitrosDetalle.Rows.Count; i++)
        {
            sCantidadAsigna = int.Parse(((Label)grdSuminitrosDetalle.Rows[i].FindControl("lblCantidadGRDSUMDET")).Text);

            EnumerableRowCollection<DataRow> queryAllCustomers = from order
                                                                 in ds.Tables[0].AsEnumerable()
                                                                 where order.Field<String>("PROD_CODIGO") == ((Label)grdSuminitrosDetalle.Rows[i].FindControl("lblCodigoSuministroGRDSUMDET")).Text
                                                                 select order;


            DataView view = queryAllCustomers.AsDataView();
            foreach (DataRowView drv in view)
            {
                sCantidadRecep = int.Parse(drv["CANTIDAD"].ToString());

                if (sCantidadAsigna > 0)
                {
                    if (sCantidadAsigna >= sCantidadRecep)
                    {
                        sCantidadAsigna = sCantidadAsigna - sCantidadRecep;

                        DataRow dw = dtDetalle.NewRow();

                        dw["sum_codigo_recepcion"] = drv["SUM_CODIGO_RECEPCION"].ToString();
                        dw["prod_codigo"] = ((Label)grdSuminitrosDetalle.Rows[i].FindControl("lblCodigoSuministroGRDSUMDET")).Text;
                        dw["cantidad"] = sCantidadRecep;

                        dtDetalle.Rows.Add(dw);
                    }
                    else
                    {
                        sCantidadRecep = sCantidadRecep - sCantidadAsigna;

                        DataRow dw = dtDetalle.NewRow();

                        dw["sum_codigo_recepcion"] = drv["SUM_CODIGO_RECEPCION"].ToString();
                        dw["prod_codigo"] = ((Label)grdSuminitrosDetalle.Rows[i].FindControl("lblCodigoSuministroGRDSUMDET")).Text;
                        dw["cantidad"] = sCantidadAsigna;

                        dtDetalle.Rows.Add(dw);
                        sCantidadAsigna = 0;
                    }
                }
                else
                    break;
            }
        }

        GuardarAsignacion(dtDetalle,out sOutPutNumeroAsignacion,out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            lblNumeroAsignacion.Text = sOutPutNumeroAsignacion;
            OKMessageBox1.ShowMessage("La Asignación se guardo exitosamente...");
            btnGuardar.Enabled = false;
            ListaSuministros(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
            }
        }
        else
        {
            OKMessageBox1.ShowMessage(sMensajeError,sEtiqueta);
            return;
        }
    }

    protected void rblTipoBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {
        TxtFechaInicial.Text = System.DateTime.Now.ToShortDateString();
        txtFechaFinal.Text = System.DateTime.Now.ToShortDateString();
        txtCodigoSocioBusca.Text = null;
        txtNombreSocioBusca.Text = null;
        txtNumeroSolicitud.Text = null;
        pnlFechas.Visible = false;
        pnlSocioBusca.Visible = false;
        pnlNumeroSuministro.Visible = false;
        lblEtiquetaCodigo.Text = null;

        if (rblTipoBusqueda.SelectedValue == "FE")
            pnlFechas.Visible = true;

        if (rblTipoBusqueda.SelectedValue == "CS")
        {
            lblEtiquetaCodigo.Text = "Socio";
            pnlSocioBusca.Visible = true;
        }

        if (rblTipoBusqueda.SelectedValue == "CA")
        {
            lblEtiquetaCodigo.Text = "# Asignación";
            pnlNumeroSuministro.Visible = true;
        }
    }

    protected void btnBuscaAsignaciones_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        DataSet ds = null;
        try
        {
            ListaAsignacionSocios(rblTipoBusqueda.SelectedValue, txtCodigoSocioBusca.Text.Length == 0 ? txtNumeroSolicitud.Text.Length == 0 ? "0" : txtNumeroSolicitud.Text : txtCodigoSocioBusca.Text.Length == 0 ? "0" : txtCodigoSocioBusca.Text,
                                  TxtFechaInicial.Text, txtFechaFinal.Text, out ds, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                lblNumeroRegGRD.Text = "0";
                grdListaAsignacion.DataSource = ds.Tables[0];
                grdListaAsignacion.DataBind();

                grdDetalleAsignacion.DataSource = null;
                grdDetalleAsignacion.DataBind();
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR ASIGNACION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR ASIGNACION");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdListaAsignacion_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "detalle")
        {
            string sMensajeError, sEtiqueta;
            DataSet ds = null;

            try
            {
                grdListaAsignacion.Rows[int.Parse(lblNumeroRegGRD.Text)].BackColor = System.Drawing.Color.White;

                int sNumRow = int.Parse(e.CommandArgument.ToString());

                lblCodigoAsignacion.Text = ((Label)grdListaAsignacion.Rows[sNumRow].FindControl("lblCodigoAsignacionGRDLSTASI")).Text;
                lblCodigoSocio.Text = ((Label)grdListaAsignacion.Rows[sNumRow].FindControl("lblCodigoSocioGRDLSTASI")).Text;
                lblNombreSocio.Text = ((Label)grdListaAsignacion.Rows[sNumRow].FindControl("lblNombresSocioGRDLSTASI")).Text;

                grdListaAsignacion.Rows[sNumRow].BackColor = System.Drawing.Color.Yellow;

                ListaAsignacionSocios("CD", ((Label)grdListaAsignacion.Rows[sNumRow].FindControl("lblCodigoAsignacionGRDLSTASI")).Text,
                                      "01/01/1900", "01/01/1900", out ds, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    lblNumeroRegGRD.Text = "0";
                    grdDetalleAsignacion.DataSource = ds.Tables[1];
                    grdDetalleAsignacion.DataBind();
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

                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR ASIGNACION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR ASIGNACION");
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

    protected void btnRealizarEntrega_Click(object sender, EventArgs e)
    {
        try
        {
            string sDevTipoDocumento = "";
            Decimal sTotalIngresos = 0;
            DataTable dt = new DataTable();

            if (lblCodigoAsignacion.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No puede guardar la entrega debido a que no existe el código de asignación. Por favor seleccione...");
                return;
            }

            if (grdDetalleAsignacion.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No se puede guardar la entrega debido a que no existe el detalle...");
                return;
            }

            dt.Columns.Add("CODIGOPRODUCTO");
            dt.Columns.Add("CANTIDAD");
            dt.Columns.Add("IVA");
            dt.Columns.Add("PRECIOUNITARIO");
            dt.Columns.Add("TOTALUNITARIO");

            for (int i = 0; i < grdDetalleAsignacion.Rows.Count; i++)
            {
                DataRow dw = dt.NewRow();

                dw["CODIGOPRODUCTO"] = ((Label)grdDetalleAsignacion.Rows[i].FindControl("lblCodigoProductoGRDASIGDET")).Text;
                dw["CANTIDAD"] = ((Label)grdDetalleAsignacion.Rows[i].FindControl("lblCantidadGRDASIGDET")).Text;
                dw["IVA"] = "0";
                dw["PRECIOUNITARIO"] = ((Label)grdDetalleAsignacion.Rows[i].FindControl("lblCostoUnitarioGRDASIGDET")).Text;
                dw["TOTALUNITARIO"] = Convert.ToDecimal(Convert.ToDecimal(((Label)grdDetalleAsignacion.Rows[i].FindControl("lblCantidadGRDASIGDET")).Text) * Convert.ToDecimal(((Label)grdDetalleAsignacion.Rows[i].FindControl("lblCostoUnitarioGRDASIGDET")).Text)).ToString();

                sTotalIngresos = sTotalIngresos + Convert.ToDecimal(Convert.ToDecimal(((Label)grdDetalleAsignacion.Rows[i].FindControl("lblCantidadGRDASIGDET")).Text) * Convert.ToDecimal(((Label)grdDetalleAsignacion.Rows[i].FindControl("lblCostoUnitarioGRDASIGDET")).Text));

                dt.Rows.Add(dw);
            }
            

            if ((new clsSuministros((objGeneral)Session["servidor"])).GuardarEntregaSumiSocios(((objUsario)Session["usuarios"]).SCodigoEmp, "0",
                                                                      ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                      "NEW", "EGRESO ENTREGA SOCIO Nro: " + lblCodigoAsignacion.Text, "08",
                                                                      System.DateTime.Now.ToShortDateString(), "1", "0", "0", "12", "0",
                                                                      "Egreso por entrega de suministro al Socio(a): " + lblCodigoSocio.Text + " " + lblNombreSocio.Text,
                                                                      "N", sTotalIngresos.ToString(), "E", ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                      dt, lblCodigoAsignacion.Text, txtObservacionesEntrega.Text, out sDevTipoDocumento, out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    btnRealizarEntrega.Enabled = false;
                    OKMessageBox1.ShowMessage("La entrega se guardo exitosamente...");
                }
                else
                {
                    

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR ENTREGA", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR ENTREGA");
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
                

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR ENTREGA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR ENTREGA");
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR ENTREGA", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR ENTREGA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public class PDFFooter : PdfPageEventHelper
    {
        // This is the contentbyte object of the writer
        PdfContentByte cb, img;
        // we will put the final number of pages in a template
        PdfTemplate template;
        // this is the BaseFont we are going to use for the header / footer
        BaseFont bf = null;
        // This keeps track of the creation time
        DateTime PrintTime = DateTime.Now;
        #region Properties
        private string _Title;
        public string Title
        {
            get { return _Title; }
            set { _Title = value; }
        }

        private string _HeaderLeft;
        public string HeaderLeft
        {
            get { return _HeaderLeft; }
            set { _HeaderLeft = value; }
        }
        private string _HeaderRight;
        public string HeaderRight
        {
            get { return _HeaderRight; }
            set { _HeaderRight = value; }
        }
        private Font _HeaderFont;
        public Font HeaderFont
        {
            get { return _HeaderFont; }
            set { _HeaderFont = value; }
        }
        private Font _FooterFont;
        public Font FooterFont
        {
            get { return _FooterFont; }
            set { _FooterFont = value; }
        }
        #endregion
        // write on top of document
        public override void OnOpenDocument(PdfWriter writer, Document document)
        {
            try
            {
                PrintTime = DateTime.Now;
                bf = BaseFont.CreateFont(BaseFont.HELVETICA, BaseFont.CP1252, BaseFont.NOT_EMBEDDED);
                cb = writer.DirectContent;
                template = cb.CreateTemplate(50, 50);
            }
            catch (DocumentException de)
            {
            }
            catch (System.IO.IOException ioe)
            {
            }

        }

        // write on start of each page
        public override void OnStartPage(PdfWriter writer, Document Doc)
        {
            base.OnStartPage(writer, Doc);
            Rectangle pageSize = Doc.PageSize;

            if (HeaderLeft + HeaderRight != string.Empty)
            {
                PdfPTable HeaderTable = new PdfPTable(2);
                HeaderTable.DefaultCell.VerticalAlignment = Element.ALIGN_MIDDLE;
                HeaderTable.TotalWidth = pageSize.Width - 80;
                HeaderTable.SetWidthPercentage(new float[] { 45, 45 }, pageSize);

                PdfPCell HeaderLeftCell = new PdfPCell(new Phrase(8, HeaderLeft, HeaderFont));
                HeaderLeftCell.Padding = 5;
                HeaderLeftCell.PaddingBottom = 8;
                HeaderLeftCell.BorderWidthRight = 0;
                HeaderTable.AddCell(HeaderLeftCell);
                PdfPCell HeaderRightCell = new PdfPCell(new Phrase(8, HeaderRight, HeaderFont));
                HeaderRightCell.HorizontalAlignment = PdfPCell.ALIGN_RIGHT;
                HeaderRightCell.Padding = 5;
                HeaderRightCell.PaddingBottom = 8;
                HeaderRightCell.BorderWidthLeft = 0;
                HeaderTable.AddCell(HeaderRightCell);
                cb.SetRGBColorFill(0, 0, 0);
                HeaderTable.WriteSelectedRows(0, -1, pageSize.GetLeft(40), pageSize.GetTop(50), cb);
            }
        }

        // write on end of each page
        int cont, suma;
        public override void OnEndPage(PdfWriter writer, Document Doc)
        {
            //******************NUMERACION  DE PAGINAS*************************
            r2d2 rRuta = new r2d2();
            base.OnEndPage(writer, Doc);
            int pageN = writer.PageNumber;
            String text = "Pagina " + pageN + " de ";
            float len = bf.GetWidthPoint(text, 8);
            Rectangle pageSize = Doc.PageSize;
            cb.SetRGBColorFill(100, 100, 100);
            cb.BeginText();
            cb.SetFontAndSize(bf, 8);
            cb.SetTextMatrix(pageSize.GetRight(100), pageSize.GetBottom(30));
            cb.ShowText(text);
            cb.EndText();
            cb.AddTemplate(template, pageSize.GetRight(100) + len, pageSize.GetBottom(30));

            //********************FIN NUMERACION DE PAGINA************************************

            //********************DATOS CABECERA**********************************************

            ///   PARA IMAGEN EN CABECERA
            Rectangle page = Doc.PageSize;
            // Step 2 - create two column table;
            PdfPTable head = new PdfPTable(1);
            head.TotalWidth = page.Width / 8;

            //*****PRODUCCION
            PdfPCell imghead = new PdfPCell(iTextSharp.text.Image.GetInstance(rRuta.pathTemp + @"\imagenes\CreaLogo.png"), true);
            imghead.HorizontalAlignment = Element.ALIGN_RIGHT;

            imghead.Border = Rectangle.NO_BORDER;
            head.AddCell(imghead);

            head.WriteSelectedRows(0, -1, page.Width / 8, page.Height - Doc.TopMargin + head.TotalHeight, writer.DirectContent);

            //*************************FIN DATOS CABECERA*********************************************
        }

        //write on close of document
        public override void OnCloseDocument(PdfWriter writer, Document document)
        {
            //base.OnCloseDocument(writer, document);
            base.OnCloseDocument(writer, document);
            template.BeginText();
            template.SetFontAndSize(bf, 8);
            template.SetTextMatrix(0, 0);
            template.ShowText("" + (writer.PageNumber - 1));
            template.EndText();

        }
    }

    protected void btnImprimirActa_Click(object sender, EventArgs e)
    {
        DataSet ds = null;

        try
        {
            //lblCodigoAsignacion.Text = "1";

            if (lblCodigoAsignacion.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No se puede imprimir por que no existe el código de asignación...");
                return;
            }

            try
            {
                ds = ((new clsSuministros((objGeneral)Session["servidor"])).ImprimirEntregaSumiSocios(lblCodigoAsignacion.Text, out sPV_Error, out sError));
                if (sError.Length == 0)
                {
                    if (sPV_Error.Length != 0)
                    {
                        
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : INFORMACIÓN IMPRESIÓN", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : INFORMACIÓN IMPRESIÓN");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : INFORMACIÓN IMPRESIÓN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : INFORMACIÓN IMPRESIÓN");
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

                

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : INFORMACIÓN IMPRESIÓN", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : INFORMACIÓN IMPRESIÓN");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }


            //---INICIO PDF
            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            string sIP = Request.UserHostAddress;
            string fic = rd.pathTemp + @"temp\EnregaSuministros_" + sIP + "-" + lblCodigoAsignacion.Text + ".pdf";

            Document Doc = new Document(iTextSharp.text.PageSize.A4);
            Doc.AddAuthor("Walter Acevedo");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");
            Doc.SetMargins(30.0f, 30.0f, 60f, 30f);
            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));
            writer.PageEvent = new PDFFooter();

            Doc.Open();

            Chunk Titulo = new Chunk("ENTREGA DE SUMINISTROS", FontFactory.GetFont("Verdana", 14, Font.BOLD));
            Paragraph pTitulo3 = new Paragraph();
            pTitulo3.Alignment = Element.ALIGN_CENTER;
            pTitulo3.Add(Titulo);
            Doc.Add(pTitulo3);

            Chunk NroRecepcion = new Chunk("NÚMERO:" + ds.Tables[0].Rows[0]["sum_codigo_asignacion"].ToString(), FontFactory.GetFont("Verdana", 12, Font.BOLD));
            Paragraph pRecep3 = new Paragraph();
            pRecep3.Alignment = Element.ALIGN_CENTER;
            pRecep3.Add(NroRecepcion);
            Doc.Add(pRecep3);

            try
            {
                Font LetTitulos = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                Font LetNormal = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);

                //**************DATOS CABECERA************************
                PdfPTable DatCab = new PdfPTable(4);
                DatCab.WidthPercentage = 100;
                DatCab.TotalWidth = page.Width - 90;
                DatCab.LockedWidth = true;
                DatCab.HorizontalAlignment = 0;
                float[] widthstDatCred = new float[] { .1f, .3f, .1f, .2f };
                DatCab.SetWidths(widthstDatCred);
                DatCab.SpacingBefore = 10f;

                //---------------
                PdfPCell celd01 = new PdfPCell(new Phrase("Socio: ", LetTitulos));
                celd01.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd01.HorizontalAlignment = Element.ALIGN_LEFT;
                DatCab.AddCell(celd01);

                PdfPCell celd02 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["codigo_socio"].ToString() + " " + ds.Tables[0].Rows[0]["nombres_socio"].ToString(), LetNormal));
                celd02.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd02.HorizontalAlignment = Element.ALIGN_LEFT;
                DatCab.AddCell(celd02);
                
                PdfPCell celd03 = new PdfPCell(new Phrase("Fecha: ", LetTitulos));
                celd03.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd03.HorizontalAlignment = Element.ALIGN_LEFT;
                DatCab.AddCell(celd03);

                PdfPCell celd04 = new PdfPCell(new Phrase(ds.Tables[0].Rows[0]["fecha_entrega"].ToString(), LetNormal));
                celd04.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd04.HorizontalAlignment = Element.ALIGN_LEFT;
                DatCab.AddCell(celd04);
                //-----

                Doc.Add(DatCab);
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

                

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR CABECERA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : INPRIMIR CABECERA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            //-----CABECERA DETALLE--
            try
            {
                Font TituloCabDet = FontFactory.GetFont(FontFactory.TIMES, 12, Font.BOLD);
                Font SubtitulosCabDet = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);

                PdfPTable tDetCab = new PdfPTable(3);
                tDetCab.WidthPercentage = 100;
                tDetCab.TotalWidth = page.Width - 90;
                tDetCab.HorizontalAlignment = 0;
                float[] widthstDetComp = new float[] { .1f, .3f, .1f };
                tDetCab.SetWidths(widthstDetComp);
                tDetCab.SpacingBefore = 10f;

                PdfPCell celd1Det = new PdfPCell(new Phrase("Código" + "\n", SubtitulosCabDet));
                celd1Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd1Det.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetCab.AddCell(celd1Det);

                PdfPCell celd2Det = new PdfPCell(new Phrase("Descripción" + "\n", SubtitulosCabDet));
                celd2Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd2Det.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetCab.AddCell(celd2Det);

                PdfPCell celd3Det = new PdfPCell(new Phrase("Cantidad" + "\n", SubtitulosCabDet));
                celd3Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celd3Det.HorizontalAlignment = Element.ALIGN_CENTER;
                tDetCab.AddCell(celd3Det);

                Doc.Add(tDetCab);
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

                

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR CABECERA DETALLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : INPRIMIR CABECERA DETALLE");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            PdfPTable tRecuadro = new PdfPTable(1);
            tRecuadro.WidthPercentage = 100;
            tRecuadro.TotalWidth = page.Width - 90;
            float[] widthstRecuadro = new float[] { .3f };
            tRecuadro.SetWidths(widthstRecuadro);

            //---DATAS DETALLE---
            try
            {
                Font LetraContenido = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);

                PdfPTable tDetInf = new PdfPTable(3);
                tDetInf.WidthPercentage = 100;
                tDetInf.TotalWidth = page.Width - 90;
                tDetInf.HorizontalAlignment = 0;
                float[] widthstDetInfComp = new float[] { .1f, .3f, .1f };
                tDetInf.SetWidths(widthstDetInfComp);

                for (int i = 0; i < ds.Tables[1].Rows.Count; i++)
                {
                    PdfPCell celd1Det = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["prod_codigo"].ToString(), LetraContenido));
                    celd1Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd1Det.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetInf.AddCell(celd1Det);

                    PdfPCell celd2Det = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["prod_descripcion"].ToString(), LetraContenido));
                    celd2Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd2Det.HorizontalAlignment = Element.ALIGN_CENTER;
                    tDetInf.AddCell(celd2Det);

                    PdfPCell celd3Det = new PdfPCell(new Phrase(ds.Tables[1].Rows[i]["cantidad"].ToString(), LetraContenido));
                    celd3Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd3Det.HorizontalAlignment = Element.ALIGN_RIGHT;
                    tDetInf.AddCell(celd3Det);
                }

                PdfPCell celda = new PdfPCell((tDetInf));
                celda.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                celda.HorizontalAlignment = Element.ALIGN_CENTER;
                celda.BorderWidth = 1f;
                tRecuadro.AddCell(celda);

                Doc.Add(tRecuadro);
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

               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR DETALLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : INPRIMIR DETALLE");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            //---FIRMAS---
            try
            {
                Font LetraFirmas = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);

                PdfPTable tFirmas = new PdfPTable(2);
                tFirmas.WidthPercentage = 100;
                tFirmas.TotalWidth = page.Width - 120;
                tFirmas.HorizontalAlignment = 0;
                float[] widthstFirmasComp = new float[] { .2f, .2f };
                tFirmas.SetWidths(widthstFirmasComp);
                tFirmas.SpacingBefore = 10f;

                PdfPCell celd1Fir1 = new PdfPCell(new Phrase("\n\n" + "______________________________" + "\n"
                                                                       + "ENTREGA" + "\n"
                                                                       + ds.Tables[0].Rows[0]["nombres_usuario_entrega"].ToString(), LetraFirmas));
                celd1Fir1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1Fir1.HorizontalAlignment = Element.ALIGN_CENTER;
                tFirmas.AddCell(celd1Fir1);

                PdfPCell celd1Fir2 = new PdfPCell(new Phrase("\n\n" + "______________________________" + "\n"
                                                                       + "RECIBE" + "\n"
                                                                       + ds.Tables[0].Rows[0]["nombres_socio"].ToString(), LetraFirmas));
                celd1Fir2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                celd1Fir2.HorizontalAlignment = Element.ALIGN_CENTER;
                tFirmas.AddCell(celd1Fir2);

                Doc.Add(tFirmas);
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

               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR FIRMAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR FIRMAS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            Doc.Close();
            string path = fic;
            WebClient client = new WebClient();
            Byte[] buffer = client.DownloadData(path);

            if (buffer != null)
            {
                Response.ContentType = "application/pdf";

                Response.AddHeader("Content-Disposition", "attachment;filename=" + path);

                Response.TransmitFile(path);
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

            

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR DOCUMENTO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR DOCUMENTO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnBuscaNombresSocios_Click(object sender, EventArgs e)
    {
        try
        {
            List<string> L = rd.sith(txtCodigoSocioBusca.Text);
            txtCodigoSocioBusca.Text = L[0].ToString();

            //DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select mcli_apellido_pat || ' ' || mcli_apellido_mat || ' ' || mcli_nombres nombres_socio from socios where codigo_socio=" + txtCodigoSocioBusca.Text, out sError));
            DataSet ds = ((new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select pn.apellido_paterno||' '||pn.apellido_materno||' '||pn.nombres as nombres_socio from VIMACOOP.pers_personas_naturales pn where pn.codigo_persona=" + txtCodigoSocioBusca.Text, out sError));
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                {
                    txtNombreSocioBusca.Text = ds.Tables[0].Rows[0]["nombres_socio"].ToString();
                }
                else
                {
                    OKMessageBox1.ShowMessage("No ha encontrado ningun socio con el códiog ingresado...");
                }
            }
            else
            {
        

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : NOMBRES SOCIO ", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : NOMBRES SOCIO");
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

     
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : NOMBRES SOCIO BUSCA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : NOMBRES SOCIO BUSCA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnValidaCantidades_Click(object sender, EventArgs e)
    {
        btnGuardar.Enabled = true;
        try
        {
            for (int i = 0; i < grdSuministros.Rows.Count; i++)
            {
                if (((TextBox)grdSuministros.Rows[i].FindControl("txtCantidadGRDSUM")).Text.Length > 0 && Convert.ToDecimal(((TextBox)grdSuministros.Rows[i].FindControl("txtCantidadGRDSUM")).Text) > 0)
                {
                    if (Convert.ToDecimal(((TextBox)grdSuministros.Rows[i].FindControl("txtCantidadGRDSUM")).Text) > Convert.ToDecimal(((Label)grdSuministros.Rows[i].FindControl("lblStockSucursalGRDSUM")).Text))
                    {
                        btnGuardar.Enabled = false;
                        OKMessageBox1.ShowMessage("La cantidad solicitada no puede ser mayor al stock.<br>" + 
                                                  "Producto: " + ((Label)grdSuministros.Rows[i].FindControl("lblCodigoSuministroGRDSUM")).Text + " " + ((Label)grdSuministros.Rows[i].FindControl("lblDescripcionSuministroGRDSUM")).Text + "<br>" +
                                                  "Cantidad: " + ((TextBox)grdSuministros.Rows[i].FindControl("txtCantidadGRDSUM")).Text +"<br>"+
                                                  "Stock: " + ((Label)grdSuministros.Rows[i].FindControl("lblStockSucursalGRDSUM")).Text);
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

            

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VALIDAR CANTIDADES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VALIDAR CANTIDADES");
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