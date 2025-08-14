using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.IO;
using System.Net;
using iTextSharp.text;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;
using CapaDatosObjetos;

public partial class Credito_printpdf : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        string file = "";
        string URL = "";
        try
        {
            file = Request["pagina"];

            WebClient client = new WebClient();
            Byte[] buffer = client.DownloadData(file);
            Response.ContentType = "application/pdf";
            Response.AddHeader("content-length", buffer.Length.ToString());
            Response.BinaryWrite(buffer);
        }
        catch (Exception q)
        {
            string ss = q.Message;
            Response.Write(ss + " " + file + URL);
        }
    }
}