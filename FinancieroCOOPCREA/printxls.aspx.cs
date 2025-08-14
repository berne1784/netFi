using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;

public partial class Contabilidad_printxls : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string sFile = Request["archivo"];

        // Create New instance of FileInfo class to get the properties of the file being downloaded
        FileInfo myfile = new FileInfo(sFile);

        // Checking if file exists
        if (myfile.Exists)
        {
            // Clear the content of the response
            Response.ClearContent();

            string extension = ReturnExtension(myfile.Extension.ToLower());

            if (extension.Length > 0)
            {
                // Add the file name and attachment, which will force the open/cancel/save dialog box to show, to the header
                Response.AddHeader("Content-Disposition", "attachment; filename=" + myfile.Name);

                // Add the file size into the response header
                Response.AddHeader("Content-Length", myfile.Length.ToString());

                // Set the ContentType
                Response.ContentType = ReturnExtension(myfile.Extension.ToLower());

                // Write the file into the response (TransmitFile is for ASP.NET 2.0. In ASP.NET 1.1 you have to use WriteFile instead)
                Response.TransmitFile(myfile.FullName);

                // End the response
                Response.End();
            }
            else
            {
                Response.Redirect("./Default.aspx");
            }
        }
        else
        {
            Response.Redirect("./Default.aspx");
        }
    }


    private string ReturnExtension(string fileExtension)
    {
        switch (fileExtension)
        {
            case ".doc":
                return "application/ms-word";
            case ".zip":
                return "application/zip";
            case ".xls":
            case ".xlsx":
            case ".csv":
                return "application/vnd.ms-excel";
            case ".pdf":
                return "application/pdf";
            case ".dat":
                return "application/dat";
            case ".txt":
                return "text/plain";
            case ".xml":
                return "application/xml";
            case ".uaf":
                return "application/uaf";
            default:
                return "";
        }
    }

}