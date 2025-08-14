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
using CapaDeDatos;
using CapaDeValidacion;

public partial class Default3 : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "D11_F_cargaConsumo";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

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
                    OKMessageBox1.ShowMessage("Formato de imagen inválido.");//lblMensajeError.Text = "Formato de imagen inválido.";
                else
                    GuardarArchivo(flieUpArchivos.PostedFile);
                //else
                //    GuardarBD(fileUploader1.PostedFile);
            }
            else
                OKMessageBox1.ShowMessage("Seleccione un archivo del disco duro.");//lblMensajeError.Text = "Seleccione un archivo del disco duro.";
        }
        catch (Exception ex)
        {
            //lblMensajeError.Text = ex.Message;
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
        if ((new clsCargar((objGeneral)Session["servidor"])).CargarDeArchivosCredito(((objUsario)Session["usuarios"]).SCodigoUser,dt, out sMensajeRed, out sError))
        {
            if (sMensajeRed.Trim().Length != 0)
                OKMessageBox1.ShowMessage(sMensajeRed);//lblMensajeError.Text = sMensajeRed;
            else
                OKMessageBox1.ShowMessage("Se Grabo Exitosamente");//lblMensajeError.Text = "Se Grabo Exitosamente";
            CargaDatos();
        }
        else
        {
            OKMessageBox1.ShowMessage(sError);//lblMensajeError.Text = sError;
        }

    }
    void CargaDatos()
    {
        try
        {
            DataSet dt = (new clsCargar((objGeneral)Session["servidor"])).CargarDatosArchivo(out sError);
            if (sError.Length == 0)
            {
                grdDatos.DataSource = dt.Tables[0];
                grdDatos.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS CABECERA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS CABECERA");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS CABECERA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS CABECERA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void grdDatos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "eliminar")
            {
                for (int i = 0; i < grdDatos.Rows.Count; i++)
                    grdDatos.Rows[i].BackColor = System.Drawing.Color.White;

                grdDatos.SelectedRowStyle.ForeColor = System.Drawing.Color.Yellow;
                int rowNum = int.Parse(e.CommandArgument.ToString());
                string sCodigo = ((Label)grdDatos.Rows[rowNum].FindControl("lblNumArc")).Text;
                lblEliminar.Text = sCodigo;
                DataSet dt = (new clsCargar((objGeneral)Session["servidor"])).CargarDatosArchivoDetalle(sCodigo,out sError);
                if (sError.Length == 0)
                {
                    grdDatosDetalle.DataSource = dt.Tables[0];
                    grdDatosDetalle.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR DATOS DETALLE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS DETALLE");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }

                grdDatos.Rows[rowNum].BackColor = System.Drawing.Color.Yellow; 
            }
        }
        catch (Exception ex)
        {
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS DETALLE", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS DETALLE");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
   
    protected void cmdEliminar_Click(object sender, EventArgs e)
    {
        try
        {
            string PVError;
            if ((new clsCargar((objGeneral)Session["servidor"])).EliminarArchivo(lblEliminar.Text, ((objUsario)Session["usuarios"]).SCodigoUser,out PVError, out sError))
            {
                if (sError.Length == 0)
                {
                    if (PVError.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("Se Elimino Correctamente...");

                        CargaDatos();
                    }
                    else
                    {
                        
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ELIMINAR", PVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
                    //OKMessageBox1.ShowMessage(sError,"ERROR 1 : ELIMINAR");
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR1 : ELIMINAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR1 : ELIMINAR");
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
               // OKMessageBox1.ShowMessage(sError, "ERROR 2 : ELIMINAR");
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR2 : ELIMINAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR2 : ELIMINAR");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
            string PVError, fecha;
            fecha = System.DateTime.Now.ToString("dd/MM/yyyy");
            if ((new clsCargar((objGeneral)Session["servidor"])).GeneraCreditos(((objUsario)Session["usuarios"]).SCodigoUser, fecha, "15", ((objUsario)Session["usuarios"]).SCodigoEmp, out PVError, out sError))
            {
                if (sError.Length == 0)
                {
                    if (PVError.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("Exitosamente");
                        lblEliminar.Text = "";
                        CargaDatos();
                    }
                    else
                    {
                        
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GENERAR CREDITOS", PVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GENERAR CREDITOS");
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
                    //OKMessageBox1.ShowMessage(sError, "ERROR1 : GENERAR CREDITOS");
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR1 : GENERAR CREDITOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR1 : GENERAR CREDITOS");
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
                //OKMessageBox1.ShowMessage(sError, "ERROR2 : GENERAR CREDITOS");//lblMensajeError.Text = sError;
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR2 : GENERAR CREDITOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR2 : GENERAR CREDITOS");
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
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR CREDITOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR CREDITOS");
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