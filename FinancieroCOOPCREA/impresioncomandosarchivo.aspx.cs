using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using Neodynamic.SDK.Web;

public partial class impresioncomandosarchivo : System.Web.UI.Page
{
    const string PRINTER_COMMANDS = "-PrinterCommands";

    protected void Page_Load(object sender, EventArgs e)
    {
        preparaImpresionNeo();
    }

    private void preparaImpresionComandos()
    { 
        if (WebClientPrint.ProcessPrintJob(Request))
        {

            bool useDefaultPrinter = (Request["useDefaultPrinter"] == "checked");
            string printerName = Server.UrlDecode(Request["printerName"]);


            //Create a ClientPrintJob and send it back to the client!
            ClientPrintJob cpj = new ClientPrintJob();
            //set ESC/POS commands to print...
            HttpApplicationState app = HttpContext.Current.Application;
            object printerCommands = app[PRINTER_COMMANDS];
            cpj.PrinterCommands = printerCommands.ToString();
            cpj.FormatHexValues = true;

            //set client printer...
            if (useDefaultPrinter || printerName == "null")
                cpj.ClientPrinter = new DefaultPrinter();
            else
                cpj.ClientPrinter = new InstalledPrinter(printerName);
            //send it...
            cpj.SendToClient(Response);

        }
    }

    private void preparaImpresionNeo()
    {

        if (WebClientPrint.ProcessPrintJob(Request))
        {

            //agregarTexto();

            bool useDefaultPrinter = (Request["useDefaultPrinter"] == "checked");
            string printerName = Server.UrlDecode(Request["printerName"]);

            //full path of the txt file to be printed



            string sIP = Request.UserHostAddress;
            string txtFilePath = Server.MapPath("~/tmpo/trn_" + sIP + ".txt");

            //create a temp file name for our txt file...
            string fileName = Guid.NewGuid().ToString("N") + System.IO.Path.GetExtension(txtFilePath);



            //Create a PrintFile object with the txt file
            PrintFile file = new PrintFile(txtFilePath, fileName);
            //Create a ClientPrintJob and send it back to the client!  


            ClientPrintJob cpj = new ClientPrintJob();
            //set file to print...

            cpj.BinaryPrinterCommands = System.IO.File.ReadAllBytes(txtFilePath);

            //cpj.PrintFile = file;

            //set client printer...
            if (useDefaultPrinter || printerName == "null")
                cpj.ClientPrinter = new DefaultPrinter();
            else
                cpj.ClientPrinter = new InstalledPrinter(printerName);
            //send it...
            cpj.SendToClient(Response);

        }
    }


    private void agregarTexto(List<string> L)
    {
        string sIP = Request.UserHostAddress;
        string fic = Server.MapPath("~/tmpo/trn_" + sIP + ".txt");

        try
        {
            System.IO.File.Delete(fic);
        }
        catch { }

        string texto = "";



        System.IO.StreamWriter sw = new System.IO.StreamWriter(fic, true);
        for (int i = 0; i < L.Count; i++)
        {
            texto = L[i];
            sw.WriteLine(texto);
        }
        sw.Close();

        ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());</script>", false);

    }


    protected void Button2_Click(object sender, EventArgs e)
    {
        List<string> L = new List<string>();
        string ESC = chr(27); //ESC byte in hex notation
        string NewLine = chr(10); //LF byte in hex notation

        string cmds = ESC + "@"; //Initializes the printer (ESC @)
        cmds += ESC + "!" + chr(56); //Emphasized + Double-height + Double-width mode selected (ESC ! (8 + 16 + 32)) 56 dec => 38 hex
        L.Add(cmds);
        L.Add("hola áéíóúñÑ");
        agregarTexto(L);
    }

    private string chr(int n)
    {
        char character = (char)n;
        string text = character.ToString();
        return text;
    }
    protected void Button3_Click(object sender, EventArgs e)
    {

        //Create ESC/POS commands for sample receipt
        string ESC = "0x1B"; //ESC byte in hex notation
        string NewLine = "0x0A"; //LF byte in hex notation

        string cmds = ESC + "@"; //Initializes the printer (ESC @)
        cmds += ESC + "!" + "0x38"; //Emphasized + Double-height + Double-width mode selected (ESC ! (8 + 16 + 32)) 56 dec => 38 hex
        cmds += "BEST DEAL STORES"; //text to print
        cmds += NewLine + NewLine;
        cmds += ESC + "!" + "0x00"; //Character font A selected (ESC ! 0)
        cmds += "COOKIES                   5.00";
        cmds += NewLine;
        cmds += "MILK 65 Fl oz             3.78";
        cmds += NewLine + NewLine;
        cmds += "SUBTOTAL                  8.78";
        cmds += NewLine;
        cmds += "TAX 5%                    0.44";
        cmds += NewLine;
        cmds += "TOTAL                     9.22";
        cmds += NewLine;
        cmds += "CASH TEND                10.00";
        cmds += NewLine;
        cmds += "CASH DUE                  0.78";
        cmds += NewLine;
        cmds += "ñaño número liníáúñé                  0.78";
        cmds += NewLine + NewLine;
        cmds += ESC + "!" + "0x18"; //Emphasized + Double-height mode selected (ESC ! (16 + 8)) 24 dec => 18 hex
        cmds += "# ITEMS SOLD 2";
        cmds += ESC + "!" + "0x00"; //Character font A selected (ESC ! 0)
        cmds += NewLine + NewLine;
        cmds += "11/03/13  19:53:17";
        
        HttpApplicationState app = HttpContext.Current.Application;
        app[PRINTER_COMMANDS] = cmds;

        ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val());</script>", false);

    }
}