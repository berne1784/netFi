using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosCredito;
using CapaDeValidacion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatosTarjetasCredito;
using ClosedXML.Excel;
using System.IO;
using System.Drawing;

public partial class TarjetasCredito_PopupTCBusquedaSolicitudes : System.Web.UI.Page
{
    string sError, sProd, sMoneda, sTipoPersona, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;

    const string CODIGO_OPCION = "PopupTCBusquedaSolicitudes";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string mensajeError, etiqueta;

            canal(out mensajeError, out etiqueta);
            if (mensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(mensajeError, etiqueta);
                return;
            }

            CargarEstados();

            rblTiposBusqueda_SelectedIndexChanged(null, null);
        }
    }

    private void canal(out string mensajeError, out string etiqueta)
    {
        string sPVError;

        etiqueta = "";
        mensajeError = "";

        try
        {
            DataSet ds = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).tiposCanal(((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodSuc, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    ddlCanal.DataValueField = "codigo_canal";
                    ddlCanal.DataTextField = "descripcion_canal";

                    ddlCanal.DataSource = ds.Tables[0];
                    ddlCanal.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CANAL", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CANAL");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CANAL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CANAL");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CANAL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CANAL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void cmdBuscar_Click(object sender, EventArgs e)
    {
        try
        {
            string estadoTC = cmbEstado.SelectedValue.ToString();
            DataSet dt = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).busquedaSolicitud(((objUsario)Session["usuarios"]).SCodigoEmp, TxtFechaInicial.Text, txtFechaFinal.Text,
                                                        txtNroSocio.Text.Length==0 ? "0": txtNroSocio.Text, txtNumCredito.Text.Length==0 ? "0" : txtNumCredito.Text, estadoTC, rblTiposBusqueda.SelectedValue, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodSuc,ddlCanal.SelectedValue, out sError);
            if (sError.Length == 0)
            {
                grdCreditos.DataSource = dt.Tables[0];
                grdCreditos.DataBind();
            }
            else
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR :  LISTA CRÉDITOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  LISTA CRÉDITOS");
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
            // Los datos separados de nuestra excepción 
            // se encuentran en la variable frame.

            //Obtener el nombre de archivo
            string fileName = frame.GetFileName();

            //Obtener el nombre del método
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;

            //Obtener el número de línea
            int linea = frame.GetFileLineNumber();

            //Obtener el número de columna
            int columna = frame.GetFileColumnNumber();

            //Obtener código del error
            int codigo = frame.GetHashCode();


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  LISTA CRÉDITOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  LISTA CRÉDITOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdCreditos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "salir")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());
                string sCodigoCredito = ((Label)grdCreditos.Rows[rowNum].FindControl("lblnumeroSolicitudGRD")).Text;
                string codigoSocio = ((Label)grdCreditos.Rows[rowNum].FindControl("lblCodigoSocio")).Text;
                string estadoSoli = ((Label)grdCreditos.Rows[rowNum].FindControl("lblEstadoGRD")).Text;
                lblcodigoSocio.Text = ((Label)grdCreditos.Rows[rowNum].FindControl("lblCodigoSocio")).Text;

                
               // ModalPopupExtenderAN.Show();

                string tipoSolicitud = ((Label)grdCreditos.Rows[rowNum].FindControl("lblTipoTCGRD")).Text;

                //ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:mostrarMensaje('" + sCodigoCredito + "','" + codigoSocio + "','" + tipoSolicitud + "','" + estadoSoli + "');</script>", false);
                ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:mostrarMensaje('" + sCodigoCredito + "','" + codigoSocio + "','" + tipoSolicitud + "','" + estadoSoli + "');</script>", false);

                //if (tipoSolicitud.Equals("M") && estadoSoli.Equals("P"))
                //{
                //    ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:mostrarMensajeM('" + codigoSocio + "','" + tipoSolicitud + "');</script>", false);
                //}
                //else
                //{
                //    ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:mostrarMensaje('" + sCodigoCredito + "','" + "-1" + "','" + codigoSocio + "','" + tipoSolicitud + "');</script>", false);
                //} 
            }
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);
                // Los datos separados de nuestra excepción 
                // se encuentran en la variable frame.

                //Obtener el nombre de archivo
                string fileName = frame.GetFileName();

                //Obtener el nombre del método
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;

                //Obtener el número de línea
                int linea = frame.GetFileLineNumber();

                //Obtener el número de columna
                int columna = frame.GetFileColumnNumber();

                //Obtener código del error
                int codigo = frame.GetHashCode();


                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  SELECCIONAR CRÉDITOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  SELECCIONAR CRÉDITOS");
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
    protected void grdCreditos_PageIndexChanging(object sender, GridViewPageEventArgs e)
    {
        grdCreditos.PageIndex = e.NewPageIndex;
        cmdBuscar_Click(null, null);
    }

    protected void rblTiposBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {
        cmbEstado.SelectedIndex = 0;
        txtNumCredito.Text = null;
        txtNroSocio.Text = null;
        txtNombreSocio.Text = null;

        TxtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

        lblEtiquetaEstado.Visible = false;
        cmbEstado.Visible = false;

        lblEtiFechaIni.Visible = false;
        TxtFechaInicial.Visible = false;
        imgPopup1.Visible = false;

        lblEtiFechaFin.Visible = false;
        txtFechaFinal.Visible = false;
        ImageButton1.Visible = false;

        lblEiquetaNumCred.Visible = false;
        txtNumCredito.Visible = false;

        lblEtiquetaSocio.Visible = false;
        txtNroSocio.Visible = false;
        txtNombreSocio.Visible = false;

        btnBuscaSocio.Visible = false;

        ddlCanal.SelectedIndex = 0;
        divCanal.Visible = false;

        if (rblTiposBusqueda.SelectedValue == "F")
        {
            lblEtiFechaIni.Visible = true;
            TxtFechaInicial.Visible = true;
            imgPopup1.Visible = true;

            lblEtiFechaFin.Visible = true;
            txtFechaFinal.Visible = true;
            ImageButton1.Visible = true;
        }

        if (rblTiposBusqueda.SelectedValue == "E")
        {
            lblEtiquetaEstado.Visible = true;
            cmbEstado.Visible = true;

            lblEtiFechaIni.Visible = true;
            TxtFechaInicial.Visible = true;
            imgPopup1.Visible = true;

            lblEtiFechaFin.Visible = true;
            txtFechaFinal.Visible = true;
            ImageButton1.Visible = true;

            divCanal.Visible = true;
        }

        if (rblTiposBusqueda.SelectedValue == "N")
        {
            lblEiquetaNumCred.Visible = true;
            txtNumCredito.Visible = true;
        }

        if (rblTiposBusqueda.SelectedValue == "C")
        {
            lblEtiquetaSocio.Visible = true;
            txtNroSocio.Visible = true;
            txtNombreSocio.Visible = true;

            btnBuscaSocio.Visible = true;
        }
    }

    protected void txtNroSocio_TextChanged(object sender, EventArgs e)
    {
        try
        {
            DataSet ds = (new clsInformacion((objGeneral)Session["servidor"])).CargarDatosSql("select f_nombre_socio(" + txtNroSocio.Text + ") nombres_socio from dual", out sError);
            if (sError.Length == 0)
            {
                txtNombreSocio.Text = ds.Tables[0].Rows[0]["nombres_socio"].ToString();
            }
            else
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSCA SOCIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSCA SOCIO");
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
            // Los datos separados de nuestra excepción 
            // se encuentran en la variable frame.

            //Obtener el nombre de archivo
            string fileName = frame.GetFileName();

            //Obtener el nombre del método
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;

            //Obtener el número de línea
            int linea = frame.GetFileLineNumber();

            //Obtener el número de columna
            int columna = frame.GetFileColumnNumber();

            //Obtener código del error
            int codigo = frame.GetHashCode();


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCA SOCIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCA SOCIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void lnkExcel_Click(object sender, EventArgs e)
    {
        try
        {
            DataSet ds = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).busquedaSolicitud(((objUsario)Session["usuarios"]).SCodigoEmp, TxtFechaInicial.Text, txtFechaFinal.Text,
                                                        txtNroSocio.Text.Length == 0 ? "0" : txtNroSocio.Text, txtNumCredito.Text.Length == 0 ? "0" : txtNumCredito.Text, cmbEstado.SelectedValue.ToString(), rblTiposBusqueda.SelectedValue, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodSuc, ddlCanal.SelectedValue,out sError);
            if (sError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR :  LISTA CRÉDITOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR :  LISTA CRÉDITOS");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }

            }

            string ruta = @"C:\tempBuscaSoli";

            string sFile = "", nombreArchivo = "Reporte_" + ((objUsario)Session["usuarios"]).SCodigoUser + "_" + DateTime.Now.Ticks.ToString() + ".xlsx";

            Directory.CreateDirectory(ruta);

            var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("SOLICITUDES");

            int aux1 = 1;

            worksheet.Cell("A" + aux1).SetValue("SOLICITUDES DE TARJETAS DE CRÉDITO").Style.Font.SetFontSize(14).Font.SetBold(true).Font.FontName = "Arial";
            worksheet.Range("A" + aux1, "I" + aux1).Merge();
            aux1++;

            worksheet.Cell("A" + aux1).InsertTable(ds.Tables[0].AsEnumerable());
            worksheet.Columns().AdjustToContents();
            sFile = @"" + ruta + "\\" + nombreArchivo;
            workbook.SaveAs(@"" + sFile);
            
            Response.Redirect("~/printxls.aspx?archivo=" + sFile, false);
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : EXCEL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCA SOCIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void CargarEstados()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt1 = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).CargarEstados(out sError);
            if (sError.Length == 0)
            {
                cmbEstado.DataTextField = "TCES_DESCRIPCION";
                cmbEstado.DataValueField = "TCES_ESTADO";
                cmbEstado.DataSource = dt1.Tables[0];
                cmbEstado.DataBind();
                //cmbMoneda_SelectedIndexChanged(null, null);

                cmbEstado.Items.Insert(0, new ListItem("TODOS", "ALL"));
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR ESTADOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR ESTADOS");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR ESTADOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR ESTADOS");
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