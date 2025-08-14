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
using CapaDeDatosCaja;
using System.Diagnostics;
using CapaDeValidacion;

public partial class Default3 : System.Web.UI.Page
{
    string sPV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "C9_";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (!IsPostBack)
        {
            CargaDatos();
        }
    }
    protected void cmdCargarArchivo_Click(object sender, EventArgs e)
    {
        try
        {
            if (flieUpArchivos.HasFile)
            {
                // Se verifica que la extensión sea de un formato válido
                string ext = flieUpArchivos.PostedFile.FileName;
                ext = ext.Substring(ext.LastIndexOf(".") + 1).ToLower();
                string[] formatos =
                  new string[] { "xlsx" };
                if (Array.IndexOf(formatos, ext) < 0)
                    OKMessageBox1.ShowMessage("Formato de imagen inválido.");
                else
                    GuardarArchivo(flieUpArchivos.PostedFile);
                //else
                //    GuardarBD(fileUploader1.PostedFile);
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

           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ARCHIVO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ARCHIVO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }
    private void GuardarArchivo(HttpPostedFile file)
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

        grabarBaseDatos(archivo);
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
    void grabarBaseDatos(string sFile)
    {
        DataTable dt = DevolverDatos(sFile);
        dt.Rows.RemoveAt(0);
        for (int i = 0; i < dt.Columns.Count; i++)
            dt.Columns[i].ColumnName = "N" + (i + 1).ToString();

        string sMensajeRed;
        if ((new clsCaja((objGeneral)Session["servidor"])).CargarDeArchivos(dt, ((objUsario)Session["usuarios"]).SCodigoUser,out sMensajeRed,out sPV_Error, out sError))
        {
            if (sPV_Error.Length == 0)
            {
                if (sMensajeRed.Trim().Length != 0)
                    OKMessageBox1.ShowMessage(sMensajeRed);
                else
                    OKMessageBox1.ShowMessage("Se Grabo Exitosamente");
                CargaDatos();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
          
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }
    void CargaDatos()
    {
        DataSet dt = (new clsCaja((objGeneral)Session["servidor"])).CargarP_Archivos(out sError);
        grdDatos.DataSource = dt.Tables[0];
        grdDatos.DataBind();
    }
    protected void grdDatos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            grdDatos.SelectedRowStyle.ForeColor = System.Drawing.Color.Yellow;
            int rowNum = int.Parse(e.CommandArgument.ToString());
            string sCodigo = ((Label)grdDatos.Rows[rowNum].FindControl("lblNumArc")).Text;
            lblEliminar.Text = sCodigo;
            DataSet dt = (new clsCaja((objGeneral)Session["servidor"])).CargarP_Archivos(sCodigo, out sError);
            grdDatosDetalle.DataSource = dt.Tables[0];
            grdDatosDetalle.DataBind();
        }
    }
    
    protected void cmdEliminar_Click(object sender, EventArgs e)
    {
        try
        {
            string sMensaje;
            if ((new clsCaja((objGeneral)Session["servidor"])).DatosEliminarCarga(lblEliminar.Text, ((objUsario)Session["usuarios"]).SCodigoUser, out sPV_Error, out sMensaje, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensaje);
                    lblEliminar.Text = "";
                    CargaDatos();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ELIMINAR", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ELIMINAR");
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
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ELIMINAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ELIMINAR");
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

            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void cmdGenerarTra_Click(object sender, EventArgs e)
    {
        try
        {
            if ((new clsCaja((objGeneral)Session["servidor"])).GeneraTransacciones(((objUsario)Session["usuarios"]).SCodigoUser, DateTime.Today.ToString(clsVariables.SFormatoFecha),
                                                                        ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Se genero Exitosamente");
                    lblEliminar.Text = "";
                    CargaDatos();
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GENERAR TRANSACCIONES", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GENERAR TRANSACCIONES");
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
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR TRANSACCIONES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR TRANSACCIONES");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR TRANSACCIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR TRANSACCIONES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnActualizar_Click(object sender, EventArgs e)
    {
        CargaDatos();
    }
}