using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Data;
using System.Web.UI.WebControls;
using CapaDeDatosLavadoActivos;
using CapaDatosObjetos;
using System.Diagnostics;
using CapaDeValidacion;

public partial class LavadoActivos_MantenimientoOperacionesPasivas : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "LA_OPERACION_PASIVAS";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }
    }

    private void GuardarEliminarOperacionesPasivas(string sAccion, string sDiasDesde, string sDiasHasta, string sDescripcion, string sNivelRiesgo, string sInputCodigo,
                                                   out string sOutCodigo, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        sOutCodigo = "";
        lblNumRegistro.Text = "0";

        string sPvError, sError;
        try
        {
            if ((new clsLavadoActivos((objGeneral)Session["servidor"])).GrabarConfOperacionesPasivas(sAccion, ((objUsario)Session["usuarios"]).SCodigoUser, sDiasDesde, sDiasHasta, sDescripcion, sNivelRiesgo, sInputCodigo, out sOutCodigo, out sPvError, out sError))
            {
                if (sPvError.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : GUARDAR OPERACIONES PASIVAS";
                    sMensajeError = sPvError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : GUARDAR OPERACIONES PASIVAS";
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

            sEtiqueta = "Exception : GUARDAR ELIMINAR OPERACIONES PASIVAS";
            sMensajeError = "Ha ocurrido un error al momento de procesar los datos..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void ListaOperacionesPasivas(string sTipoConsulta, string sFiltro, out string sMensajeError, out string sEtiquera)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];

        string sPVerror, sError;

        sEtiquera = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsLavadoActivos(objGen)).ConsultaConfOperacionesPasivas(sTipoConsulta, sFiltro, out sPVerror, out sError);

            if (sError.Length == 0)
            {
                if (sPVerror.Length == 0)
                {
                    grdOperacionesPasivas.DataSource = ds.Tables[0];
                    grdOperacionesPasivas.DataBind();
                }
                else
                {
                    sEtiquera = "MENSAJE_BD : LISTA OPERACIONES PASIVAS";
                    sMensajeError = sPVerror;
                }
            }
            else
            {
                sEtiquera = "ERROR : LISTA OPERACIONES PASIVAS";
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

            sEtiquera = "Exception :  LISTA OPERACIONES PASIVAS";
            sMensajeError = "Ha ocurrido un error al momento de realizar la busqueda." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    private void Nuevo()
    {
        lblCodigoOpPasivas.Text = null;
        txtDiaDesde.Text = null;
        txtDiasHasta.Text = null;
        txtDescripcion.Text = null;
        ddlNivelRiesgo.SelectedIndex = 0;
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Nuevo();
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string sOutCodigo, sMensajeError, sEtiqueta;

        if (int.Parse(txtDiaDesde.Text) > int.Parse(txtDiasHasta.Text))
        {
            OKMessageBox1.ShowMessage("El campo Día Desde no pude ser superior.");
            return;
        }

        GuardarEliminarOperacionesPasivas("GRABAR", txtDiaDesde.Text, txtDiasHasta.Text, txtDescripcion.Text, ddlNivelRiesgo.SelectedValue,
                                          lblCodigoOpPasivas.Text, out sOutCodigo, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            lblCodigoOpPasivas.Text = sOutCodigo;

            OKMessageBox1.ShowMessage("La información se guardo exitosamente.");

            ListaOperacionesPasivas("C", lblCodigoOpPasivas.Text, out sMensajeError, out sEtiqueta);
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

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        ListaOperacionesPasivas(rblTipoBusqueda.SelectedValue, txtFiltro.Text, out sMensajeError, out sEtiqueta);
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

    protected void grdOperacionesPasivas_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdOperacionesPasivas.Rows[int.Parse(lblNumRegistro.Text)].BackColor = System.Drawing.Color.White;
                grdOperacionesPasivas.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblNumRegistro.Text = rowNum.ToString();

                lblCodigoOpPasivas.Text = ((Label)grdOperacionesPasivas.Rows[rowNum].FindControl("lblCodigoGRDOPPAS")).Text;
                txtDiaDesde.Text = ((Label)grdOperacionesPasivas.Rows[rowNum].FindControl("lblDiasDesdeGRDOPPAS")).Text;
                txtDiasHasta.Text = ((Label)grdOperacionesPasivas.Rows[rowNum].FindControl("lblDiasHastaGRDOPPAS")).Text;
                txtDescripcion.Text = ((Label)grdOperacionesPasivas.Rows[rowNum].FindControl("lblDescripcionGRDOPPAS")).Text;
                ddlNivelRiesgo.SelectedValue = ((Label)grdOperacionesPasivas.Rows[rowNum].FindControl("lblNivelRiesgoGRDOPPAS")).Text;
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  SELECCIONAR OPERACIONES PASIVAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  SELECCIONAR OPERACIONES PASIVAS");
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
                string sOutCodigo, sMensajeError, sEtiqueta;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdOperacionesPasivas.Rows[int.Parse(lblNumRegistro.Text)].BackColor = System.Drawing.Color.White;
                grdOperacionesPasivas.Rows[rowNum].BackColor = System.Drawing.Color.DarkRed;

                lblNumRegistro.Text = rowNum.ToString();

                GuardarEliminarOperacionesPasivas("ELIMINAR", "0", "0", "", "0", ((Label)grdOperacionesPasivas.Rows[rowNum].FindControl("lblCodigoGRDOPPAS")).Text,
                                              out sOutCodigo, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    OKMessageBox1.ShowMessage("El registro se ha eliminado exitosamente.");

                    ListaOperacionesPasivas("T", txtFiltro.Text, out sMensajeError, out sEtiqueta);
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

                    Nuevo();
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

               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  SELECCIONAR OPERACIONES PASIVAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  SELECCIONAR OPERACIONES PASIVAS");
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