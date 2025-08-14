using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Data;
using SmartXLS;
using CapaDatosObjetos;
using CapaDeDatosRecaudacionesIns;
using System.Diagnostics;
using CapaDeValidacion;

public partial class RecaudacionesInstituciones_CargaArchivo : System.Web.UI.Page
{
    string sError, sPV_Error, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "CARGA_ARCHIVOS";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;
            CargarInstituciones(out sMensajeError, out sEtiqueta);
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

            /*CargaRecaudaciones(txtCodigoInstitucion.Text,out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }*/
        }
    }

    private void CargarInstituciones(out string sMensajeError, out string sEtiqueta)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsRecaudacionesInstituciones(objGen)).ListaInstituciones(out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    ddlInstitucion.DataTextField = "NOMBRE";
                    ddlInstitucion.DataValueField = "CODIGO_INSTITUCION";
                    ddlInstitucion.DataSource = ds.Tables[0];
                    ddlInstitucion.DataBind();
                    ddlInstitucion_SelectedIndexChanged(null, null);
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTA INSTITUCIONES";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA INSTITUCIONES";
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

            sEtiqueta = "Exception : LISTA INSTITUCIONES";
            sMensajeError = "Ha ocurrido un error al momento de cargar las Instituciones..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    private void CargaRecaudaciones(string sCodigoInstitucion, out string sMensajeError, out string sEtiqueta)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsRecaudacionesInstituciones(objGen)).ListaCargasRecaudacion(sCodigoInstitucion,out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdCargas.DataSource = ds.Tables[0];
                    grdCargas.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTA CARGAR";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA CARGAS";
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

            sEtiqueta = "Exception : LISTA CARGAS";
            sMensajeError = "Ha ocurrido un error al momento de listar las cargas..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    private void CargaDatosRecaudaciones(string sNumeroCarga, out string sMensajeError, out string sEtiqueta)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsRecaudacionesInstituciones(objGen)).ListaDatosRecaudacion(sNumeroCarga, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdListaCargas.DataSource = ds.Tables[0];
                    grdListaCargas.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTA DATOS CARGAR";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA DATOS CARGAS";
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

            sEtiqueta = "Exception : LISTA DATOS CARGAS";
            sMensajeError = "Ha ocurrido un error al momento de listar los datos de las cargas..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    DataTable DevolverDatos(string sFile)
    {
        WorkBook m_book = new WorkBook();
        m_book.readXLSX(sFile);

        DataTable customersTable = m_book.ExportDataTable();
        return customersTable;
    }

    private void GuardarDatos(DataTable dt, string sCodigoInstitucion, string sEstado, string sAccion, string sNumeroCarga, string sPrimeraVez, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        lblNumeroRegistro.Text = "0";
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];        
            if ((new clsRecaudacionesInstituciones((objGeneral)Session["servidor"])).CargarDeArchivos(((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoUser, sCodigoInstitucion, sEstado, sAccion, sNumeroCarga, sPrimeraVez, dt, out sPV_Error, out sError))
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : " + sAccion + " LISTADO PERSONAS";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : " + sAccion + " LISTADO PERSONAS";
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

            sEtiqueta = "Exception :" + sAccion + " LISTADO PERSONAS";
            sMensajeError = "Ha ocurrido un error al momento de guardar o eliminar la información de la carga..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName + dt.Rows[0]["N7"].ToString() + " -- " + dt.Rows[0]["N8"].ToString();
        }
    }

    private void EliminarRegistro(string sNumeroCarga, string sCodigoInstitucion, string sCodigoPersona, string sNumeroIdentificacion, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            if ((new clsRecaudacionesInstituciones((objGeneral)Session["servidor"])).EliminaIndividual(sNumeroCarga,sCodigoInstitucion,sCodigoPersona,sNumeroIdentificacion, out sPV_Error, out sError))
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : ELIMINAR REGISTRO";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : ELIMINAR REGISTRO";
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

            sEtiqueta = "Exception : ELIMINAR REGISTRO";
            sMensajeError = "Ha ocurrido un error al momento de eliminar el registro..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    private void GuardarArchivo(HttpPostedFile file)
    {
        string sMensajeError, sEtiqueta;

        string ruta = Server.MapPath("~/xlsx");

        if (!Directory.Exists(ruta))
            Directory.CreateDirectory(ruta);

        string archivo = String.Format("{0}\\{1}", ruta, file.FileName);

        file.SaveAs(archivo);

        DataTable dt = DevolverDatos(archivo);
        dt.Rows.RemoveAt(0);
        for (int i = 0; i < dt.Columns.Count; i++)
            dt.Columns[i].ColumnName = "N" + (i + 1).ToString();

        for (int i = dt.Rows.Count - 1; i >= 0; i--)
        {
            DataRow dr = dt.Rows[i];
            if (dr["N1"].ToString() == "")
            { 
                dr.Delete();
            }
            else
            {
                break;
            }
        }

        GuardarDatos(dt, txtCodigoInstitucion.Text, "P", "GRABAR", "", "S", out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            CargaRecaudaciones(txtCodigoInstitucion.Text,out sMensajeError, out sEtiqueta);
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
            OKMessageBox1.ShowMessage("La Información se ha guardado exitosamente...");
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

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        string sMensajeError, sEtiqueta;

        if (lblCodigoInstitucion.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("No se ha encontrado el código de la institución para eliminar la carga.");
            return;
        }

        if (lblNumeroCarga.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("No se ha encontrado el número de registro para eliminar la carga.");
            return;
        }


        DataTable dt = new DataTable("DATOS");
        dt.Columns.Add("N1");
        dt.Columns.Add("N2");
        dt.Columns.Add("N3");
        dt.Columns.Add("N4");
        dt.Columns.Add("N5");
        dt.Columns.Add("N6");
        dt.Columns.Add("N7");
        dt.Columns.Add("N8");

        DataRow dw = dt.NewRow();
        dw["N1"] = "";
        dw["N2"] = "";
        dw["N3"] = "";
        dw["N4"] = "0";
        dw["N5"] = "";
        dw["N6"] = "";
        dw["N7"] = "01/01/1900";
        dw["N8"] = "01/01/1900";

        dt.Rows.Add(dw);

        GuardarDatos(dt, lblCodigoInstitucion.Text, "P", "ELIMINAR", lblNumeroCarga.Text, "N", out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            CargaRecaudaciones(lblCodigoInstitucion.Text, out sMensajeError, out sEtiqueta);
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

            CargaDatosRecaudaciones(lblNumeroCarga.Text, out sMensajeError, out sEtiqueta);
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

            OKMessageBox1.ShowMessage("La carga se ha eliminado exitosamente.");
            return;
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

    void omb_SI2ButtonPressed(object sender, EventArgs args)
    {
        string sMensajeError, sEtiqueta;

        if (lblNumeroCargaReg.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("No existe el número de carga.");
            return;
        }

        if (lblCodigoInstReg.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("No existe el código de la institución.");
            return;
        }

        if (lblCodigoPersonaReg.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("No existe el código de la persona.");
            return;
        }

        if (lblNumeroIdenReg.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("No existe el número de identificación de la persona.");
            return;
        }

        EliminarRegistro(lblNumeroCargaReg.Text, lblCodigoInstReg.Text, lblCodigoPersonaReg.Text, lblNumeroIdenReg.Text, 
                         out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length == 0)
        {
            CargaDatosRecaudaciones(lblNumeroCargaReg.Text, out sMensajeError, out sEtiqueta);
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
            OKMessageBox1.ShowMessage("El registro se ha eliminado exitosamente.");
        }
    }

    protected void btnCargarArchivo_Click(object sender, EventArgs e)
    {
        try
        {

            if (fuLoadArchivoExcel.HasFile)
            {
                string ext = fuLoadArchivoExcel.PostedFile.FileName;
                ext = ext.Substring(ext.LastIndexOf(".") + 1).ToLower();
                string[] formatos = new string[] { "xlsx" };
                if (Array.IndexOf(formatos, ext) < 0)
                    OKMessageBox1.ShowMessage("Formato de archivo no valido...");
                else
                    GuardarArchivo(fuLoadArchivoExcel.PostedFile);
            }
            else
            {
                OKMessageBox1.ShowMessage("No se ha seleccionado ningun archivo...");
            }
        }
        catch(Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR ARCHIVO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR ARCHIVO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlInstitucion_SelectedIndexChanged(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        txtCodigoInstitucion.Text = ddlInstitucion.SelectedValue;

        CargaRecaudaciones(txtCodigoInstitucion.Text, out sMensajeError, out sEtiqueta);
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

    protected void grdCargas_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "ver_carga")
        {
            string sMensajeError, sEtiqueta;

            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdCargas.Rows[int.Parse(lblNumeroRegistro.Text)].BackColor = System.Drawing.Color.White;

                grdCargas.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblNumeroRegistro.Text = rowNum.ToString();

                string sNumeroCarga = ((Label)grdCargas.Rows[rowNum].FindControl("lblNumeroCargaGRDCARGA")).Text;

                CargaDatosRecaudaciones(sNumeroCarga, out sMensajeError, out sEtiqueta);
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
            catch (Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VER CARGA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VER CARGA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }

            }
        }

        if (e.CommandName == "eliminar_carga")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdCargas.Rows[int.Parse(lblNumeroRegistro.Text)].BackColor = System.Drawing.Color.White;

                grdCargas.Rows[rowNum].BackColor = System.Drawing.Color.DarkRed;

                lblNumeroRegistro.Text = rowNum.ToString();

                lblNumeroCarga.Text = ((Label)grdCargas.Rows[rowNum].FindControl("lblNumeroCargaGRDCARGA")).Text;
                lblCodigoInstitucion.Text = ((Label)grdCargas.Rows[rowNum].FindControl("lblCodigoInsitucionGRDCARGA")).Text;

                SINOMessageBox1.ShowMessage("¿Esta seguro de Eliminar al Carga Seleccinada?");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELMINAR CARGA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELMINAR CARGA");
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

    protected void grdListaCargas_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar_registro")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdListaCargas.Rows[int.Parse(lblNumeroRegistro.Text)].BackColor = System.Drawing.Color.White;

                grdListaCargas.Rows[rowNum].BackColor = System.Drawing.Color.DarkRed;

                lblNumLineaReg.Text = rowNum.ToString();

                lblNumeroCargaReg.Text = ((Label)grdListaCargas.Rows[rowNum].FindControl("lblNumeroCargaGRDCARGALISTA")).Text;
                lblCodigoInstReg.Text = ((Label)grdListaCargas.Rows[rowNum].FindControl("lblCodigoInstitucionGRDCARGALISTA")).Text;
                lblCodigoPersonaReg.Text = ((Label)grdListaCargas.Rows[rowNum].FindControl("lblCodigoPersonaGRDCARGALISTA")).Text;
                lblNumeroIdenReg.Text = ((Label)grdListaCargas.Rows[rowNum].FindControl("lblIdPersonAGRDCARGALISTA")).Text;

                SINOMessageBox2.ShowMessage("¿Esta seguro de eliminar al registro seleccinado?");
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
    }
}