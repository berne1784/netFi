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

public partial class printpdf : System.Web.UI.Page
{

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            string file = Server.MapPath("~/rpMiReporte.pdf");
            int ll = 0;
            for (int i = Request.Url.ToString().IndexOf("?"); i > 0; i--)
                if (Request.Url.AbsoluteUri.Substring(i, 1).Equals("/"))
                {
                    ll = i;
                    break;
                }

            
            string Dir = Request.Url.AbsoluteUri.Substring(0, ll + 1);
            string URL = Dir + Request["pagina"] + "?parametros=" + Request["parametros"] + "&servidor={User=" + ((objGeneral)Session["servidor"]).SUser +
                                                                                                    "^Pass=" + ((objGeneral)Session["servidor"]).SPassword +                                                                                                   
                                                                                                    "^DataBase=" + ((objGeneral)Session["servidor"]).SServidor + "}"
                                                                                          + "&usuario={empresa=" + ((objUsario)Session["usuarios"]).SCodigoEmp +
                                                                                                    "^sucursal=" + ((objUsario)Session["usuarios"]).SCodSuc +
                                                                                                    "^agencia=" + ((objUsario)Session["usuarios"]).SCodAge +
                                                                                                    "^usuario=" + ((objUsario)Session["usuarios"]).SCodigoUser +
                                                                                                    "^periodo=" + ((objUsario)Session["usuarios"]).SCodigoPer + "}";

            //ENVIO FERNANDO
            ////este stream es para jalar el código
            //string TemPath = Application.StartupPath.ToString();
            //TemPath = TemPath.Substring(0, TemPath.Length - 10);
            //string pathFileForm1cs = TemPath + @"\Form1.cs";
            //System.IO.StreamReader reader = new System.IO.StreamReader(pathFileForm1cs);
            ////leemos primera línea
            //string linea = reader.ReadLine();
            ////creamos la fuente
            //iTextSharp.text.Font myfont = new iTextSharp.text.Font(
            //FontFactory.GetFont(FontFactory.COURIER, 10, iTextSharp.text.Font.ITALIC));
            ////creamos un objeto párrafo, donde insertamos cada una de las líneas que 
            ////se vaya leyendo mediante el reader 
            //Paragraph myParagraph = new Paragraph("Código fuente en Visual C# \n\n", myfont);
            //do
            //{
            //    //leyendo linea de texto
            //    linea = reader.ReadLine();
            //    //concatenando cada parrafo que estará formado por una línea
            //    myParagraph.Add(new Paragraph(linea, myfont));
            //} while (linea != null); //mientras no llegue al final de documento, sigue leyendo
            ////agregar todo el paquete de texto
            //document.Add(myParagraph);
            ////esto es importante, pues si no cerramos el document entonces no se creara el pdf.
            //document.Close();





            //EXPERIMENTO
            //System.Net.WebClient wc = new System.Net.WebClient();
            //string html = wc.DownloadString(URL);

            //string sHoja = "";
            //sHoja = Request["hoja"] == null ? "V" : Request["hoja"];
            //Document document = null;        

            //if (sHoja.Equals("H"))
            //    document = new Document(PageSize.A4.Rotate(), 70, 40, 20, 55);
            //else
            //    document = new Document(PageSize.A4, 70, 40, 20, 55);

            ////PdfWriter.GetInstance(document, new FileStream(file, FileMode.Create));
            //document.Open();

            //System.IO.StreamReader reader = new System.IO.StreamReader(file);
            //string linea = reader.ReadLine();
            //iTextSharp.text.Font myfont = new iTextSharp.text.Font(FontFactory.GetFont(FontFactory.COURIER, 10, iTextSharp.text.Font.ITALIC));
            //Paragraph myParagraph = new Paragraph("Código fuente en Visual C# \n\n", myfont);
            //do
            //{
            //    //leyendo linea de texto
            //    linea = reader.ReadLine();
            //    //concatenando cada parrafo que estará formado por una línea
            //    myParagraph.Add(new Paragraph(linea, myfont));
            //} while (linea != null); //mientras no llegue al final de documento, sigue leyendo
            ////agregar todo el paquete de texto
            //document.Add(myParagraph);
            //document.Close();

            //WebClient client = new WebClient();
            //Byte[] buffer = client.DownloadData(file);
            //Response.ContentType = "application/pdf";
            //Response.AddHeader("content-length", buffer.Length.ToString());
            //Response.BinaryWrite(buffer);






            //FUNCIONAL
            System.Net.WebClient wc = new System.Net.WebClient();
            string html = wc.DownloadString(URL);
            Document document = null;
            string sHoja = "";
            sHoja = Request["hoja"] == null ? "V" : Request["hoja"];

            //if (sHoja.Equals("H"))
            //    document = new Document(PageSize.A4.Rotate(), 80, 50, 30, 65);
            //else
            //    document = new Document(PageSize.A4, 80, 50, 30, 65);

            if (sHoja.Equals("H"))
                document = new Document(PageSize.A4.Rotate(), 70, 40, 20, 55);
            else
                document = new Document(PageSize.A4, 70, 40, 20, 55);

            

            PdfWriter.GetInstance(document, new FileStream(file, FileMode.Create));
            document.Open();
            foreach (IElement E in HTMLWorker.ParseToList(new StringReader(html), new StyleSheet())) document.Add(E);
            document.Close();

            WebClient client = new WebClient();
            Byte[] buffer = client.DownloadData(file);
            Response.ContentType = "application/pdf";
            Response.AddHeader("content-length", buffer.Length.ToString());
            Response.BinaryWrite(buffer);




        }
        catch (Exception q)
        {
            string ss = q.Message;
        }
    }
}