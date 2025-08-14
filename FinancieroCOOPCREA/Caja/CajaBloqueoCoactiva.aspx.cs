using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatosCaja;
using CapaDatosObjetos;
using CapaDeValidacion;
using SmartXLS;
using System.Net;
using CapaDeDatos;
using ClosedXML.Excel;

public partial class Caja_CajaBloqueoCoactiva : System.Web.UI.Page
{
    string sError, sPvError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "B65_F_CARGA_COACTIVA";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");
        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }
        if (!IsPostBack)
        {
            PanelFecha.Visible = false;
            lblNumSecuencia.Text = "";
            lbltotalimportado.Text = "";
        }
    }

    r2d2 r = new r2d2();
    public void GuardarCoactiva1(HttpPostedFile file)
    {
        // Se carga la ruta física de la carpeta temp del sitio
        string ruta = Server.MapPath("~/xlsx");

        // Si el directorio no existe, crearlo
        if (!Directory.Exists(ruta))
            Directory.CreateDirectory(ruta);

        string archivo1 = String.Format("{0}\\{1}", ruta, file.FileName);

        //// Verificar que el archivo no exista
        //if (File.Exists(archivo))
        //{

        //    lblMensajeError.Text = (String.Format(
        //      "Ya existe una imagen con nombre\"{0}\".", file.FileName));
        //}
        //else
        //{
        file.SaveAs(archivo1);

        grabarBaseDatos1(archivo1);
        //}
    }

    public void GuardarCoactiva2(HttpPostedFile file)
    {
        // Se carga la ruta física de la carpeta temp del sitio
        string ruta = Server.MapPath("~/xlsx");

        // Si el directorio no existe, crearlo
        if (!Directory.Exists(ruta))
            Directory.CreateDirectory(ruta);

        string archivo = String.Format("{0}\\{1}", ruta, file.FileName);

        //// Verificar que el archivo no exista
        //if (File.Exists(archivo))
        //{

        //    lblMensajeError.Text = (String.Format(
        //      "Ya existe una imagen con nombre\"{0}\".", file.FileName));
        //}
        //else
        //{
        file.SaveAs(archivo);

        grabarBaseDatos2(archivo);
        //}
    }
    DataTable DevolverDatos(string sFile)
    {
        WorkBook m_book = new WorkBook();
        m_book.readXLSX(sFile);

        //Read data from spreadsheet.
        DataTable customersTable = m_book.ExportDataTable();
        return customersTable;
    }
    void grabarBaseDatos1(string sFile)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUser = (objUsario)Session["usuarios"];
        DataTable dt = DevolverDatos(sFile);
        dt.Rows.RemoveAt(0);
        for (int i = 0; i < dt.Columns.Count; i++)
            dt.Columns[i].ColumnName = "N" + (i + 1).ToString();       

        if ((new clsBloqueoCoactiva((objGeneral)Session["servidor"])).GuardarDatosCoactivaC1(dt, ((objUsario)Session["usuarios"]).SCodigoUser, out sPvError, out sError))
        {
            if (sPvError.Length == 0)
            {
                OKMessageBox1.ShowMessage("IMPORTADO SATISFACTORIAMENTE CARGA C1 OK");
                lblMensaje.Text = "IMPORTADO SATISFACTORIAMENTE CARGA C1 OK";               
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : IMPORTAR", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : IMPORTAR");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : IMPORTAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : IMPORTAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }
    void grabarBaseDatos2(string sFile)
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUser = (objUsario)Session["usuarios"];
            DataTable dt = DevolverDatos(sFile);
            dt.Rows.RemoveAt(0);
            for (int i = 0; i < dt.Columns.Count; i++)
                dt.Columns[i].ColumnName = "N" + (i + 1).ToString();
            string sNum_secuencia = "";

            if ((new clsBloqueoCoactiva((objGeneral)Session["servidor"])).GuardarDatosCoactivaC2(dt, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SNombreMaquina, out sNum_secuencia, out sPvError, out sError))
            {
                if (sPvError.Length == 0)
                {
                    lblMensaje.Text = "IMPORTADO SATISFACTORIAMENTE C2";
                    OKMessageBox1.ShowMessage("IMPORTADO SATISFACTORIAMENTE C2");
                    CargaDatos(sNum_secuencia);
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : IMPORTAR CARGA 2", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : IMPORTAR CARGA 2");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : IMPORTAR CARGA 2", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : IMPORTAR CARGA 2");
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

         
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPORTAR CARGA 2", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPORTAR CARGA 2");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }


        }

    }

    void CargaDatos( string sNum_secuencia)
    {
        lbltotalimportado.Text = "";
        lbltotalbloquear.Text = "";
        DataSet dt = (new clsBloqueoCoactiva((objGeneral)Session["servidor"])).cargarDatosArchivo(((objUsario)Session["usuarios"]).SCodigoEmp, sNum_secuencia, ((objUsario)Session["usuarios"]).SCodigoUser, out sPvError, out sError);
        if (sError.Length == 0)
        {
            if (dt.Tables[0].Rows.Count > 0)
            {
                lblNumSecuencia.Text = sNum_secuencia;
                grdDatosImpor.DataSource = dt.Tables[0];
                grdDatosImpor.DataBind();
                decimal Stotal_cargado = 0; decimal Stotal_bloqueado=0;
                for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
                {
                    Stotal_cargado = Stotal_cargado + Convert.ToDecimal(dt.Tables[0].Rows[i]["valor_Cargado"]);
                    Stotal_bloqueado = Stotal_bloqueado + Convert.ToDecimal(dt.Tables[0].Rows[i]["valor_bloqueado"]);
                }
                lbltotalimportado.Text = Stotal_cargado.ToString("###,###.00");
                lbltotalbloquear.Text = Stotal_bloqueado.ToString("###,###.00");
            }
            else
            {
                lblNumSecuencia.Text = "";
                grdDatosImpor.DataSource = null;
                grdDatosImpor.DataBind();
                grddetalleSubCtas.DataSource = null;
                grddetalleSubCtas.DataBind();
            }

        }
    }

    protected void btnBuscarSec_Click(object sender, EventArgs e)
    {
        lblSecuencia.Text = txtSecuencia.Text;

        if (txtSecuencia.Text != "")
        {
            Buscar(txtSecuencia.Text);
        }
        else
        {
            OKMessageBox1.ShowMessage("El campo de busqueda no puede estar vacio!");
        }
    }

    void Buscar(string secuencia)
    {
        string mensaje, sError;
        objGeneral objGen = (objGeneral)Session["servidor"];
        try
        {

            DataSet ds = (new clsBloqueoCoactiva(objGen)).BuscarCargaCoactiva(secuencia, out mensaje, out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    grdDatosImpor.DataSource = ds.Tables[0];
                    grdDatosImpor.DataBind();
                    lblNumSecuencia.Text = secuencia;
                    lblMensaje.Text = mensaje;
                }
                else
                {
                    lblNumSecuencia.Text = "";
                    grdDatosImpor.DataSource = null;
                    grdDatosImpor.DataBind();
                    OKMessageBox1.ShowMessage("No hay datos.");
                }
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSCAR CARGA DE COACTIVAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSCAR CARGA DE COACTIVAS");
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
         
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCAR CARGA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCAR CARGA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

        void Buscar_Fechas(string sFechaInicial, string sFechaFinal)
        {
            string mensaje, sError;
            string sMensajeErrorFechas;
            string sEtiqueta = "";
            string sMensajeError = "";
            objGeneral objGen = (objGeneral)Session["servidor"];
            try
            {
                if (sFechaInicial.Length != 0 && sFechaFinal.Length != 0)
                {
                     string sValidaFechas = (new clsValidacion()).ValidaFecha("2", sFechaInicial, sFechaFinal, out sMensajeErrorFechas);
                    if (sMensajeErrorFechas.Length != 0)
                    {
                        sEtiqueta = "VALIDA FECHAS";
                        sMensajeError = sMensajeErrorFechas;
                    OKMessageBox1.ShowMessage("Error:" + sMensajeError);
                        return;
                    }
                }
                else
                {
                    sMensajeError = "Tiene que Ingresar la Fecha Incial y la Fecha Final...";
                    return;
                }

                DataSet ds = (new clsBloqueoCoactiva(objGen)).BuscarListaCoactivaFecha(sFechaInicial, sFechaFinal, out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count > 0)
                {
                    grdBusquedaCargasFechas.DataSource = ds.Tables[0];
                    grdBusquedaCargasFechas.DataBind();
                    //lblMensaje.Text = mensaje;
                }
                else
                {
                    OKMessageBox1.ShowMessage("No hay datos.");
                }
            }
            else
                {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSCAR CARGA COACTIVA FECHAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSCAR CARGA COACTIVA FECHAS");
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
                
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCAR CARGA FECHAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCAR CARGA FECHAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
        }


    protected void btnImportarC1_Click(object sender, EventArgs e)
    {
        try
        {
            if (fullArchivo.HasFile)
            {
                // Se verifica que la extensión sea de un formato válido
                string ext = fullArchivo.PostedFile.FileName;
                ext = ext.Substring(ext.LastIndexOf(".") + 1).ToLower();
                string[] formatos =
                  new string[] { "xlsx" };
                if (Array.IndexOf(formatos, ext) < 0)
                    OKMessageBox1.ShowMessage("Formato de imagen inválido.");
                else
                    GuardarCoactiva1(fullArchivo.PostedFile);
            }
            else
            {
                OKMessageBox1.ShowMessage("Seleccione un archivo del disco duro.");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPORTAR INFORMACION CARGA 1", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPORTAR INFORMACION CARGA 1");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }


        }
    }


    protected void btnFormato_Click(object sender, EventArgs e)
    {
        try
        {

            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"FormatosCargaMasiva\FORMATO_CARGA_COACTIVA.rar";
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DESCARGA DOCUMENTO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DESCARGA DOCUMENTO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }


    protected void grdDatosImpor_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                grdDatosImpor.SelectedRowStyle.ForeColor = System.Drawing.Color.Yellow;
                int rowNum = int.Parse(e.CommandArgument.ToString());
                string sNumsecuencia = ((Label)grdDatosImpor.Rows[rowNum].FindControl("lblSecuenciaGRDDatosImport")).Text;
                string sIdentificacion = ((Label)grdDatosImpor.Rows[rowNum].FindControl("lblIdentificaGRDDatosImport")).Text;

                DataSet dt = (new clsBloqueoCoactiva((objGeneral)Session["servidor"])).cargar_sub_detalle_coactivas(sNumsecuencia, sIdentificacion, out sError);
                if (sError.Length == 0)
                {
                    if (dt.Tables[0].Rows.Count > 0)
                    { 
                        grddetalleSubCtas.DataSource = dt.Tables[0];
                        grddetalleSubCtas.DataBind();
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCA SUBDETALLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCA SUBDETALLE");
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

    protected void btnBuscarFec_Click(object sender, EventArgs e)
    {
        if ((txtFechaInicial.Text != "")  || (txtFechaFinal.Text != ""))
        {
            Buscar_Fechas( txtFechaInicial.Text, txtFechaFinal.Text);
        }
        else
        {
            OKMessageBox1.ShowMessage("El campo de busqueda no puede estar vacio!");
        }
    }

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        SINOMessageBox1.ShowMessage("¿ Realmente desea **ELIMINAR CARGA NRO.**  ?'", "COACTIVAS");
        
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        try
        {
            lblSecuencia.Text = txtSecuencia.Text;

            if ((new clsBloqueoCoactiva((objGeneral)Session["servidor"])).DatosEliminarCarga(txtSecuencia.Text, ((objUsario)Session["usuarios"]).SCodigoUser, out sPvError, out sError))
            {
                if (sPvError.Length == 0)
                {
                    Buscar(txtSecuencia.Text);                   
                }
                else
                {
                  
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ELMINAR", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ELMINAR");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ELMINAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ELMINAR");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELMINAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELMINAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
     

    protected void btnProcesar_Click(object sender, EventArgs e)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUser = (objUsario)Session["usuarios"];

        string sPVError = "", sError = "";

        
        try
        {
            if (lblNumSecuencia.Text.Trim().Length == 0)
            {
                OKMessageBox1.ShowMessage("Debe Buscar o cargar un archivo de Proceso de Coactiva");
                return;
            }         

            if ((new clsBloqueoCoactiva((objGeneral)Session["servidor"])).GrabarProcesarCoactiva(objUser.SCodigoEmp, objUser.SCodSuc, lblNumSecuencia.Text, objUser.SCodigoUser,
                                                                       out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    if (sPVError.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("PROCESADO SATISFACTORIAMENTE");
                        CargaDatos(lblNumSecuencia.Text);
                    }
                    else

                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : PROCESAR BLOQUEO COACTIVAS", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : PROCESAR BLOQUEO COACTIVAS");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : PROCESAR BLOQUEO COACTIVAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : PROCESAR BLOQUEO COACTIVAS");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : PROCESAR BLOQUEO COACTIVAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : PROCESAR BLOQUEO COACTIVAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void Button1_Click(object sender, EventArgs e)
    {

    }

    

    protected void btnExportar_Click(object sender, EventArgs e)
    {

        try
        {
            string SMS;
            DateTime date;

            objGeneral objGen = (objGeneral)Session["servidor"];


            DataSet ds = (new clsBloqueoCoactiva(objGen)).cargar_detalle_exp_coactivasC1(((objUsario)Session["usuarios"]).SCodigoUser, out sPvError, out sError);

            if (sError.Length == 0)
            {
                if (sPvError.Length == 0)
                {
                    // OKMessageBox1.ShowMessage("PROCESADO SATISFACTORIAMENTE");
                    DataSet dtN1 = new DataSet();
                    try
                    {
                        dtN1 = ((new clsInformacion(objGen)).CargarDatosSql("select identificacion, nombre, valor, saldo_disponible, saldo_bloqueado  from carga_detalle_temp_coactvicas", out sError));
                        if (sError.Length != 0)
                        {
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS EXCEL COACTIVA 1", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS EXCEL COACTIVA 1");
                                return;
                            }
                            else
                            {
                                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                                return;
                            }
                        }
                        if (dtN1.Tables[0].Rows.Count == 0)
                        {
                            OKMessageBox1.ShowMessage("No hay Datos para Generar el Archivo Excel...", "CARGAR DATOS COACTIVA EXCEL C01");
                            return;
                        }
                    }
                    catch (Exception ex)
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS EXCEL COACTIVA 1", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS EXCEL COACTIVA 1");
                            return;
                        }
                        else
                        {
                            OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                            return;
                        }
                    }

                    string rutaPrin, archivo;
                    rutaPrin = @"C:\ReporteCOACTIVAC1(COACTIVA)";
                    Directory.CreateDirectory(rutaPrin);

                    string subruta = @"" + rutaPrin + "\\ArchivosExcel";
                    Directory.CreateDirectory(subruta);

                    var wbCabecera = new XLWorkbook();
                    wbCabecera.Worksheets.Add(dtN1.Tables[0]);
                    archivo = subruta + "\\ReporteCOACTIVAC1.xlsx";
                    wbCabecera.SaveAs(subruta + "\\ReporteCOACTIVAC1.xlsx");

                    Response.Redirect("~/printxls.aspx?archivo=" + subruta + "\\ReporteCOACTIVAC1.xlsx");
                }
                else

                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : PROCESAR BLOQUEO COACTIVAS", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : PROCESAR BLOQUEO COACTIVAS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : PROCESAR BLOQUEO COACTIVAS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : PROCESAR BLOQUEO COACTIVAS");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: IMPORTAR INFORMACION CARGA 1", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPORTAR INFORMACION CARGA 1");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }


        }



    }


    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Caja/CajaBloqueoCoactiva.aspx");
    }

    protected void btnImportarC2_Click(object sender, EventArgs e)
    {
        try
        {
            if (fullArchivo2.HasFile)
            {
                // Se verifica que la extensión sea de un formato válido
                string ext = fullArchivo2.PostedFile.FileName;
                ext = ext.Substring(ext.LastIndexOf(".") + 1).ToLower();
                string[] formatos =
                  new string[] { "xlsx" };
                if (Array.IndexOf(formatos, ext) < 0)
                    OKMessageBox1.ShowMessage("Formato de imagen inválido.");
                else
                    GuardarCoactiva2(fullArchivo2.PostedFile);
            }
            else
            {
                OKMessageBox1.ShowMessage("Seleccione un archivo del disco duro.");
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

         
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: IMPORTAR INFORMACION CARGA 2", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPORTAR INFORMACION CARGA 2");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }


        }
    }



    protected void grdBusquedaCargasFechas_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                grdBusquedaCargasFechas.SelectedRowStyle.ForeColor = System.Drawing.Color.Yellow;
                int rowNum = int.Parse(e.CommandArgument.ToString());
                string sNumsecuencia = ((Label)grdBusquedaCargasFechas.Rows[rowNum].FindControl("lblNumSecgrdBusquedaCargas")).Text;

                txtSecuencia.Text = sNumsecuencia;
                PanelFecha.Visible = false;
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BUSCAR SUBDETALLE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BUSCAR SUBDETALLE");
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

    protected void btnBuscaSecuencias_Click(object sender, EventArgs e)
    {
        PanelFecha.Visible = true;
    }

    protected void btnBuscarFec_cerrar_Click(object sender, EventArgs e)
    {
        PanelFecha.Visible = false;
    }
}