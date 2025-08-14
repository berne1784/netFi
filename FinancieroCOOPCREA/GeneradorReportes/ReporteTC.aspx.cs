using CapaDatosGeneradorReportes;
using CapaDatosObjetos;
using CapaDeValidacion;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class GeneradorReportes_ReporteTC : System.Web.UI.Page
{
    string sError, PvError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ReportesSEPS_TC_";

    protected void Page_Load(object sender, EventArgs e)
    {
    }

    protected void ChkC05_CheckedChanged(object sender, EventArgs e)
    {
        ChkC06.Checked = false;
        ChkC07.Checked = false;
        pnlValores.Visible = false;
        txtFechaInicial.Text = "";
    }
    protected void ChkC06_CheckedChanged(object sender, EventArgs e)
    {
        ChkC05.Checked = false;
        ChkC07.Checked = false;
        pnlValores.Visible = false;
        txtFechaInicial.Text = "";
    }
    protected void ChkC07_CheckedChanged(object sender, EventArgs e)
    {
        ChkC05.Checked = false;
        ChkC06.Checked = false;
        pnlValores.Visible = false;
        txtFechaInicial.Text = "";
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
                  new string[] { "txt" };
                if (Array.IndexOf(formatos, ext) < 0)
                    lblMensajeError.Text = "Formato de imagen inválido.";
                else
                    GuardarArchivo(flieUpArchivos.PostedFile);
            }
            else
                lblMensajeError.Text = "Seleccione un archivo del disco duro.";
        }
        catch (Exception ex)
        {
            lblMensajeError.Text = ex.Message;
        }
        ChkC05.Checked = false;
        ChkC06.Checked = false;
        ChkC07.Checked = false;
    }

    private void GuardarArchivo(HttpPostedFile file)
    {
        if (Path.GetExtension(file.FileName).ToLower() == ".txt")
        {
            string ruta = Server.MapPath("~/txt");
            if (!Directory.Exists(ruta))
                Directory.CreateDirectory(ruta);
            string archivo = Path.Combine(ruta, file.FileName);
            file.SaveAs(archivo);
            if (ChkC05.Checked)
            {
                grabarBaseDatos5(archivo);
            }
            else if (ChkC06.Checked)
            {
                grabarBaseDatos6(archivo);
            }
            else if (ChkC07.Checked)
            {
                grabarBaseDatos7(archivo);
            }
        }
        else
        {
            throw new InvalidOperationException("Solo se permiten archivos .txt");
        }
    }

    void grabarBaseDatos5(string sFile)
    {
        try
        {
            DataTable dt = DevolverDatos(sFile);
            //dt.Rows.RemoveAt(0);
            for (int i = 0; i < dt.Columns.Count; i++)
            {
                dt.Columns[i].ColumnName = "N" + (i + 1).ToString();
            }
            if ((new clsReportes((objGeneral)Session["servidor"])).CargarTC5(dt, txtFechaInicial.Text, out PvError, out sError))
            {
                if (PvError.Length == 0)
                {
                    OKMessageBox1.ShowMessage("GUARDADO SATISFACTORIAMENTE");
                    //return;
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR TC C05", PvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR C05");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR TC C05", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR TC C05");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR TC C05 ", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR TC C05");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void grabarBaseDatos6(string sFile)
    {
        try
        {
            DataTable dt = DevolverDatos(sFile);
            //dt.Rows.RemoveAt(0);
            for (int i = 0; i < dt.Columns.Count; i++)
            {
                dt.Columns[i].ColumnName = "N" + (i + 1).ToString();
            }
            if ((new clsReportes((objGeneral)Session["servidor"])).CargarTC6(dt, txtFechaInicial.Text, out PvError, out sError))
            {
                if (PvError.Length == 0)
                {
                    OKMessageBox1.ShowMessage("GUARDADO SATISFACTORIAMENTE");
                    //return;
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR TC C06", PvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR C06");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR TC C06", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR TC C06");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR TC C06 ", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR TC C06");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void grabarBaseDatos7(string sFile)
    {
        try
        {
            DataTable dt = DevolverDatos(sFile);
            //dt.Rows.RemoveAt(0);
            for (int i = 0; i < dt.Columns.Count; i++)
            {
                dt.Columns[i].ColumnName = "N" + (i + 1).ToString();
            }
            if ((new clsReportes((objGeneral)Session["servidor"])).CargarTC7(dt, txtFechaInicial.Text, out PvError, out sError))
            {
                if (PvError.Length == 0)
                {
                    OKMessageBox1.ShowMessage("GUARDADO SATISFACTORIAMENTE");
                    //return;
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR TC C07", PvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR C07");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR TC C07", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR TC C07");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR TC C07 ", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR TC C07");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    DataTable DevolverDatos(string sFile)
    {
        DataTable dataTable = new DataTable();

        // Asegurarse de que el archivo tenga la extensión .txt
        if (Path.GetExtension(sFile).ToLower() == ".txt")
        {
            // Leer todas las líneas del archivo
            string[] lines = File.ReadAllLines(sFile);

            if (lines.Length > 0)
            {
                // Asumir que la primera línea contiene los encabezados de las columnas
                string[] headers = lines[0].Split('\t');  // O usa ',' si es CSV

                // Crear columnas en el DataTable basadas en los encabezados
                foreach (string header in headers)
                {
                    dataTable.Columns.Add(header);
                }

                int formaCancelacionIndex = 0;
                if (ChkC06.Checked)
                {
                    // Encontrar la posición de la columna FORMACANCELACION
                    formaCancelacionIndex = Array.IndexOf(headers, "FORMACANCELACION");
                }

                // Leer el resto de las líneas y añadirlas como filas
                for (int i = 1; i < lines.Length; i++)
                    {
                        string[] data = lines[i].Split('\t');  // O usa ',' si es CSV

                        // Verificar si el número de columnas es menor al número de columnas esperadas
                        if (data.Length < dataTable.Columns.Count)
                        {
                            // Rellenar con valores vacíos para las columnas faltantes
                            Array.Resize(ref data, dataTable.Columns.Count);
                        }

                        // Asignar "X" a la columna FORMACANCELACION si aparece en el campo correspondiente
                        if (formaCancelacionIndex >= 0 && formaCancelacionIndex < data.Length && data[formaCancelacionIndex] == "X")
                        {
                            // Aquí ya está asignada la "X" a FORMACANCELACION correctamente
                            data[formaCancelacionIndex] = "X";
                        }
                        else if (formaCancelacionIndex >= 0 && formaCancelacionIndex < data.Length && string.IsNullOrEmpty(data[formaCancelacionIndex]))
                        {
                            // Si está vacía, puedes dejarlo como está o asignar un valor predeterminado si lo necesitas
                            data[formaCancelacionIndex] = ""; // Aquí puedes asignar lo que consideres adecuado
                        }

                        // Añadir la fila al DataTable
                        dataTable.Rows.Add(data);
                    }
                
            }
        }
        else
        {
            throw new InvalidOperationException("El archivo no es un archivo .txt");
        }

        return dataTable;
    }

    protected void Buttoni_Click(object sender, EventArgs e)
    {

    }
}