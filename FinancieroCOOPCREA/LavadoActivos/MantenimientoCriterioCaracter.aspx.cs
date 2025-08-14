using CapaDatosObjetos;
using CapaDeDatosLavadoActivos;
using CapaDeValidacion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class LavadoActivos_MantenimientoCriterioCaracter : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "LA_CRITERIO_CARACT";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;
            dsLavadoActivos.dtCriterioCaraterDataTable dtCriterioCarcter = new dsLavadoActivos.dtCriterioCaraterDataTable();
            ViewState.Add("CriterioCarater", dtCriterioCarcter);
            grdCaracterCriterio.DataSource = dtCriterioCarcter;
            grdCaracterCriterio.DataBind();

            lblNewCriterioCaracter.Text = "NEW";

            ListaCriterio(out sMensajeError, out sEtiqueta);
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

            lblEditaDatos.Text = "1";
        }
    }

    private void ListaCriterio(out string sMensajeError, out string sEtiquera)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];

        string sError;

        sEtiquera = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsLavadoActivos(objGen)).ConsultaCriterio(out sError);

            if (sError.Length == 0)
            {

                ddlCriterio.DataValueField = "CODIGO_CRITERIO";
                ddlCriterio.DataTextField = "NOMBRE_CRITERIO";
                ddlCriterio.DataSource = ds.Tables[0];
                ddlCriterio.DataBind();
                ddlCriterio_SelectedIndexChanged(null, null);
            }
            else
            {
                sEtiquera = "ERROR : LISTA CRITERIO";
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

            sEtiquera = "Exception :  LISTA CRITERIO";
            sMensajeError = "Ha ocurrido un error al momento de listar los criterios." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    private void GuardarEliminarCriterioCaracter(string sAccion, string sBandera, DataTable dt,out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        
        string sPvError, sError;
        try
        {
            if ((new clsLavadoActivos((objGeneral)Session["servidor"])).GuardarCriterioCaracter(sAccion, ((objUsario)Session["usuarios"]).SCodigoUser, sBandera, dt, out sPvError, out sError))
            {
                if (sPvError.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : GUARDAR CRITERIO CARACTER";
                    sMensajeError = sPvError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : GUARDAR CRITERIO CARACTER";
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

            sEtiqueta = "Exception : GUARDAR ELIMINAR CRITERIO CARACTER";
            sMensajeError = "Ha ocurrido un error al momento de procesar los datos..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void ListaCriterioCaracter(string sTipoConsulta, string sFiltro, out string sMensajeError, out string sEtiquera)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];

        string sPVerror, sError;

        sEtiquera = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsLavadoActivos(objGen)).ConsultaCriterioCaracter(sTipoConsulta, sFiltro, out sPVerror, out sError);

            if (sError.Length == 0)
            {
                if (sPVerror.Length == 0)
                {
                   grdCriterioCaracter.DataSource = ds.Tables[0];
                   grdCriterioCaracter.DataBind();
                }
                else
                {
                    sEtiquera = "MENSAJE_BD : LISTA CRITERIO CARACTER";
                    sMensajeError = sPVerror;
                }
            }
            else
            {
                sEtiquera = "ERROR : LISTA CRITERIO CARACTER";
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

            sEtiquera = "Exception :  LISTA CRITERIO CARACTER";
            sMensajeError = "Ha ocurrido un error al momento de realizar la busqueda." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    private void NuevoDetalle()
    {
        lblNewCriterioCaracter.Text = "NEW";
        txtDescripcionCaracter.Text = null;
        ddlNivelRiesgo.SelectedIndex = 0;
        txtCodProdActEco.Text = null;
        txtRangoIncial.Text = null;
        txtRangoFinal.Text = null;

    }
    protected void ddlCriterio_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoCriterio.Text = ddlCriterio.SelectedValue;
    }

    protected void btnAgregar_Click(object sender, EventArgs e)
    {
        if (txtCodigoCriterio.Text.Length == 0 || ddlCriterio.SelectedItem.Text.Length == 0 ||
                    txtDescripcionCaracter.Text.Length == 0 || ddlNivelRiesgo.SelectedValue.Length == 0 ||
                    txtCodProdActEco.Text.Length == 0 || txtRangoIncial.Text.Length == 0 || txtRangoFinal.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que completar la Información.");
            return;
        }

        if (lblNewCriterioCaracter.Text == "NEW")
        {
            try
            {
                DataTable dtCriterioCarcter = (DataTable)ViewState["CriterioCarater"];
                dtCriterioCarcter.Rows.Add(txtCodigoCriterio.Text,//--CODIGO_CRITERIO
                                           ddlCriterio.SelectedItem,//--NOMBRE_CRITERIO
                                           txtDescripcionCaracter.Text,//--CARACTERISTICA
                                           ddlNivelRiesgo.SelectedValue,//--NIVEL_RIESGO
                                           txtCodProdActEco.Text,//--CODIGO
                                           txtRangoIncial.Text,//--RANGO_INI
                                           txtRangoFinal.Text//--RANGO_FIN
                                           );

                ViewState["CriterioCarater"] = dtCriterioCarcter;
                grdCaracterCriterio.DataSource = dtCriterioCarcter;
                grdCaracterCriterio.DataBind();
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : AGREGAR DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : AGREGAR DATOS");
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
            try
            {
                int rowNum = Convert.ToInt32(lblNewCriterioCaracter.Text);
                DataTable dtdetalle = (DataTable)ViewState["CriterioCarater"];

                dtdetalle.Rows[rowNum]["CODIGO_CRITERIO"] = txtCodigoCriterio.Text;
                dtdetalle.Rows[rowNum]["NOMBRE_CRITERIO"] = ddlCriterio.SelectedItem;
                dtdetalle.Rows[rowNum]["CARACTERISTICA"] = txtDescripcionCaracter.Text;
                dtdetalle.Rows[rowNum]["NIVEL_RIESGO"] = ddlNivelRiesgo.SelectedValue;
                dtdetalle.Rows[rowNum]["CODIGO"] = txtCodProdActEco.Text;
                dtdetalle.Rows[rowNum]["RANGO_INI"] = txtRangoIncial.Text;
                dtdetalle.Rows[rowNum]["RANGO_FIN"] = txtRangoFinal.Text;
                
                ViewState["CriterioCarater"] = dtdetalle;
                grdCaracterCriterio.DataSource = dtdetalle;
                grdCaracterCriterio.DataBind();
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  ACTUALIZAR DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  ACTUALIZAR DATOS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        NuevoDetalle();
    }

    protected void grdCaracterCriterio_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                for (int i = 0; i < grdCaracterCriterio.Rows.Count; i++)
                    grdCaracterCriterio.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdCaracterCriterio.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblNewCriterioCaracter.Text = rowNum.ToString();

                ddlCriterio.SelectedValue = ((Label)grdCaracterCriterio.Rows[rowNum].FindControl("lblCodigoFactorGRDCARACCRI")).Text;
                ddlCriterio_SelectedIndexChanged(null, null);

                txtDescripcionCaracter.Text = ((Label)grdCaracterCriterio.Rows[rowNum].FindControl("lblCarateristicaGRDCARACCRI")).Text;
                ddlNivelRiesgo.SelectedValue = ((Label)grdCaracterCriterio.Rows[rowNum].FindControl("lblNivelGRDCARACCRI")).Text;
                txtCodProdActEco.Text = ((Label)grdCaracterCriterio.Rows[rowNum].FindControl("lblCodigoProdActEcoGRDCARACCRI")).Text;
                txtRangoIncial.Text = ((Label)grdCaracterCriterio.Rows[rowNum].FindControl("lblRangoIniGRDCARACCRI")).Text;
                txtRangoFinal.Text = ((Label)grdCaracterCriterio.Rows[rowNum].FindControl("lblRangoFinGRDCARACCRI")).Text;

                if (lblEditaDatos.Text == "2")
                    txtDescripcionCaracter.Enabled = false;
                else
                    txtDescripcionCaracter.Enabled = true;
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

               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  SELECCIONAR EL REGISTRO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  SELECCIONAR EL REGISTRO");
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
                int rowNum = int.Parse(e.CommandArgument.ToString());
                DataTable dtCriterioCarcter = (DataTable)ViewState["CriterioCarater"];
                dtCriterioCarcter.Rows.RemoveAt(rowNum);
                ViewState["CriterioCarater"] = dtCriterioCarcter;
                grdCaracterCriterio.DataSource = dtCriterioCarcter;
                grdCaracterCriterio.DataBind();

                NuevoDetalle();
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

           
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  ELIMINAR EL REGISTRO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  ELIMINAR EL REGISTRO");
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
        Session["CriterioCarater"] = null;
        Response.Redirect("MantenimientoCriterioCaracter.aspx");
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        GuardarEliminarCriterioCaracter("GRABAR", lblEditaDatos.Text,(DataTable)ViewState["CriterioCarater"], out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            OKMessageBox1.ShowMessage("La información se guardo exitosamente.");

            ListaCriterioCaracter("C", ((Label)grdCaracterCriterio.Rows[0].FindControl("lblCodigoFactorGRDCARACCRI")).Text, out sMensajeError, out sEtiqueta);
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
                Session["CriterioCarater"] = null;
                btnGuardar.Enabled = false;
                grdCaracterCriterio.DataSource = null;
                grdCaracterCriterio.DataBind();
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

    protected void grdCriterioCaracter_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                lblEditaDatos.Text = "2";

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdCriterioCaracter.Rows[int.Parse(lblNumRegistro.Text)].BackColor = System.Drawing.Color.White;
                grdCriterioCaracter.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblNumRegistro.Text = rowNum.ToString();

                ddlCriterio.SelectedValue = ((Label)grdCriterioCaracter.Rows[rowNum].FindControl("lblCodigoCriterioGRDCRICARAC")).Text;

                DataTable dtCriterioCarcter = (DataTable)ViewState["CriterioCarater"];

                dtCriterioCarcter.Rows.Add(((Label)grdCriterioCaracter.Rows[rowNum].FindControl("lblCodigoCriterioGRDCRICARAC")).Text,//--CODIGO_CRITERIO
                                           ddlCriterio.SelectedItem,//--NOMBRE_CRITERIO
                                           ((Label)grdCriterioCaracter.Rows[rowNum].FindControl("lblDescripcionGRDCRICARAC")).Text,//--CARACTERISTICA
                                           ((Label)grdCriterioCaracter.Rows[rowNum].FindControl("lblNivelRiesgoGRDCRICARAC")).Text,//--NIVEL_RIESGO
                                           ((Label)grdCriterioCaracter.Rows[rowNum].FindControl("lblCodigoProdActEcoGRDCRICARAC")).Text,//--CODIGO
                                           ((Label)grdCriterioCaracter.Rows[rowNum].FindControl("lblRangoIniGRDCRICARAC")).Text,//--RANGO_INI
                                           ((Label)grdCriterioCaracter.Rows[rowNum].FindControl("lblRangoFinGRDCRICARAC")).Text//--RANGO_FIN
                                           );

                ViewState["CriterioCarater"] = dtCriterioCarcter;
                grdCaracterCriterio.DataSource = dtCriterioCarcter;
                grdCaracterCriterio.DataBind();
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  ELIMINAR EL REGISTRO BASE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  ELIMINAR EL REGISTRO BASE");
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
                string sMensajeError, sEtiqueta;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdCriterioCaracter.Rows[int.Parse(lblNumRegistro.Text)].BackColor = System.Drawing.Color.White;
                grdCriterioCaracter.Rows[rowNum].BackColor = System.Drawing.Color.DarkRed;

                lblNumRegistro.Text = rowNum.ToString();

                DataTable dt = new DataTable("CRITERIO_CARACTER");

                dt.Columns.Add("CODIGO_CRITERIO");
                dt.Columns.Add("CARACTERISTICA");
                dt.Columns.Add("NIVEL_RIESGO");
                dt.Columns.Add("CODIGO");
                dt.Columns.Add("RANGO_INI");
                dt.Columns.Add("RANGO_FIN");

                DataRow dw = dt.NewRow();

                dw["CODIGO_CRITERIO"] = ((Label)grdCriterioCaracter.Rows[rowNum].FindControl("lblCodigoCriterioGRDCRICARAC")).Text;
                dw["CARACTERISTICA"] = ((Label)grdCriterioCaracter.Rows[rowNum].FindControl("lblDescripcionGRDCRICARAC")).Text;
                dw["NIVEL_RIESGO"] = "0";
                dw["CODIGO"] = "0";
                dw["RANGO_INI"] = "0";
                dw["RANGO_FIN"] = "0";
                
                dt.Rows.Add(dw);

                GuardarEliminarCriterioCaracter("ELIMINAR","-1",dt, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    OKMessageBox1.ShowMessage("El registro se ha eliminado exitosamente.");

                    ListaCriterioCaracter("T", txtFiltro.Text, out sMensajeError, out sEtiqueta);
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

          
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  ELIMINAR EL REGISTRO BASE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  ELIMINAR EL REGISTRO BASE");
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

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        ListaCriterioCaracter(rblTipoBusqueda.SelectedValue, txtFiltro.Text, out sMensajeError, out sEtiqueta);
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