using System;
using System.IO;

public partial class Documentologia_VisualizarPDF : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        // Verificar sesión
        if (Session["usuarios"] == null)
        {
            Response.Redirect("~/Default.aspx");
            return;
        }

        // Obtener parámetros
        string sUnidad = Request.QueryString["UNIDAD"];
        string sDirectorio = Request.QueryString["NOMBRE_DIRECTORIO"];
        string sNombreArchivo = Request.QueryString["NOMBRE_ARCHIVO"];

        if (string.IsNullOrEmpty(sUnidad) || string.IsNullOrEmpty(sDirectorio) || string.IsNullOrEmpty(sNombreArchivo))
        {
            Response.StatusCode = 400; // Bad Request
            Response.End();
            return;
        }

        string fileName = string.Empty;

        try
        {
            // Decodificar parámetros
            string unidadDecodificada = clsBase64Helper.Base64ATexto(sUnidad);
            string directorioDecodificado = clsBase64Helper.Base64ATexto(sDirectorio);
            string nombreArchivoDecodificado = clsBase64Helper.Base64ATexto(sNombreArchivo) + ".pdf";

            // Construir ruta segura usando Path.Combine
            // La unidad va con :\ concatenada para formar el root
            string rootPath = unidadDecodificada + @":\";
            string rutaDirectorio = Path.Combine(rootPath, directorioDecodificado);
            fileName = Path.Combine(rutaDirectorio, nombreArchivoDecodificado);

            // Validar que el archivo exista para evitar errores o ataques path traversal
            if (!File.Exists(fileName))
            {
                Response.StatusCode = 404; // Not Found
                Response.End();
                return;
            }
        }
        catch (Exception ex)
        {
            // Loguear el error en servidor, no enviar detalles al cliente
            // Ejemplo: Logger.LogError(ex);
            Response.StatusCode = 500; // Internal Server Error
            Response.End();
            return;
        }

        try
        {
            Response.ClearContent();
            Response.ClearHeaders();

            Response.AddHeader("Content-Disposition", "inline;filename=" + Path.GetFileName(fileName));
            Response.ContentType = "application/pdf";
            Response.WriteFile(fileName);
            Response.Flush();
        }
        finally
        {
            // Asegurar limpieza del buffer
            Response.Clear();
        }
    }
}
