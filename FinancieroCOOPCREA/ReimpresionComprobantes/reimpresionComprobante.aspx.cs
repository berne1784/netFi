using CapaDatosObjetos;
using CapaDatosPagoServicios;
using CapaDeDatos;
using CapaDeValidacion;
using Neodynamic.SDK.Web;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ReimpresionComprobantes_reimpresionComprobante : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "D1_F_CRE_SOL";
    string sCodigoIP = "105";
    private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
    protected void Page_Load(object sender, EventArgs e)
    {
        preparaImpresionNeo();
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        try
        {
            if (!IsPostBack)
            {

                string sMensajeError, sError;
                CargarUsuariosAgencias(out sMensajeError, out sError);
                if (sMensajeError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sError, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, sError);
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }

                cargarOpcionesBusqueda(/*out sMensajeError, out sError*/);
            }
            OKCartolaCabecera.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(ombCartolaCabecera_OkButtonPressed);
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de cargar la información. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: Sri");

        }
    }

    void CargarUsuariosAgencias(out string sMensajeError, out string sError)
    {
        sError = "";
        sMensajeError = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];

            DataSet dt = (new clsConsultaPagoServicios(objGen)).CargarUsuarioAgencia(objUse.SCodSuc, out sMensajeError, out sError);
            if (sError.Length == 0)
            {
                ddlUsuarioReImpresion.DataValueField = "codigo_usuario";
                ddlUsuarioReImpresion.DataTextField = "nombre_usuario";
                ddlUsuarioReImpresion.DataSource = dt.Tables[0];
                ddlUsuarioReImpresion.DataBind();
                ddlUsuarioReImpresion_SelectedIndexChanged(null, null);
            }
            else
            {
                sError = "ERROR: CARGAR USUARIO DE AGENCIAS";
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

            sError = "Exception : CARGAR CUENTAS";
            sError = "Exception : CARGAR CUENTAS";
            sMensajeError = "Ha ocurrido un error al momento de cargar las cuentas de socio. " + ex.Message + " - " + linea;
        }
    }

    void cargarOpcionesBusqueda(/*out string sMensajeError, out string sError*/)
    {
        /*
        sError = "";
        sMensajeError = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];

            DataSet dt = (new clsConsultaPagoServicios(objGen)).CargarTipoBusqueda(sCodigoIP,  out sMensajeError, out sError);

            if (sError.Length == 0)
            {
                ddlBqdTransaccion.DataValueField = "id_producto";
                ddlBqdTransaccion.DataTextField = "codigo_producto";
                ddlBqdTransaccion.DataSource = dt.Tables[0];
                ddlBqdTransaccion.DataBind();
                ddlUsuarioReImpresion_SelectedIndexChanged(null, null);
            }
            else
            {
                sError = "ERROR: CARGAR USUARIO DE AGENCIAS";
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

            sError = "Exception : CARGAR TIPOS DE BUSQUEDA";
            sError = "Exception : CARGAR TIPOS DE BUSQUEDA";
            sMensajeError = "Ha ocurrido un error al momento de cargar los tipos de busqueda. " + ex.Message + " - " + linea;
        }
        */
        ListItem lst;
        lst = new ListItem("Placa", "1");
        ddlBqdTransaccion.Items.Add(lst);
        lst = new ListItem("Cedula", "2");
        ddlBqdTransaccion.Items.Add(lst);
        lst = new ListItem("Codigo", "3");
        ddlBqdTransaccion.Items.Add(lst);
    }

    protected void ddlUsuarioReImpresion_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void ddlBqdTransaccion_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    protected void btnConsultar_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtReferencia.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Codigo a buscar NO EXISTE", "INFORMACIÓN");
                return;
            }

            string sMensajeError = "", sError = "";

            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];

            DataSet dt = (new clsConsultaPagoServicios(objGen)).CargarRegistrosPagados(ddlUsuarioReImpresion.SelectedValue, txtReferencia.Text, ddlBqdTransaccion.SelectedValue.ToString(), out sMensajeError, out sError);

            if (dt.Tables[0].Rows.Count <= 0 || dt.Tables.Count <= 0)
            {
                OKMessageBox1.ShowMessage("NO EXISTE DATOS, según los parametros seleccionados", "INFORMACIÓN");
                return;
            }


            if (dt.Tables[0].Rows.Count > 0)
            {
                DataTable dtRegistros = new DataTable();
                dtRegistros.Columns.Add(new DataColumn("fecha", typeof(string)));
                dtRegistros.Columns.Add(new DataColumn("propietarioDeuda", typeof(string)));
                dtRegistros.Columns.Add(new DataColumn("referencia", typeof(string)));
                dtRegistros.Columns.Add(new DataColumn("descripcionServicio", typeof(string)));
                dtRegistros.Columns.Add(new DataColumn("valorCancelado", typeof(string)));
                dtRegistros.Columns.Add(new DataColumn("entidad", typeof(string)));
                dtRegistros.Columns.Add(new DataColumn("secuenciaPago", typeof(string)));
                dtRegistros.Columns.Add(new DataColumn("idPropietario", typeof(string)));
                dtRegistros.Columns.Add(new DataColumn("servPagoAgil", typeof(string)));
                for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
                {

                    DataRow drow = dtRegistros.NewRow();
                    string[] arrayServicio = dt.Tables[0].Rows[i]["descripcion_servicio"].ToString().Split(':');

                    drow["fecha"] = dt.Tables[0].Rows[i]["fecha_registro"].ToString();
                    drow["propietarioDeuda"] = dt.Tables[0].Rows[i]["nombre_propietario"].ToString();
                    drow["referencia"] = dt.Tables[0].Rows[i]["referencia"].ToString();
                    drow["descripcionServicio"] = arrayServicio[1];
                    drow["valorCancelado"] = dt.Tables[0].Rows[i]["total_rubros"].ToString();
                    drow["entidad"] = dt.Tables[0].Rows[i]["id_entidad"].ToString();
                    drow["secuenciaPago"] = dt.Tables[0].Rows[i]["secuencia_pago"].ToString();
                    drow["idPropietario"] = dt.Tables[0].Rows[i]["id_propietario"].ToString();
                    drow["servPagoAgil"] = dt.Tables[0].Rows[i]["solicitud_id"].ToString();

                    dtRegistros.Rows.Add(drow);

                    grdSDTDATOS.DataSource = dtRegistros;
                    grdSDTDATOS.DataBind();
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("No existen registros para la consulta","INFORMACIÓN");
            }


            //txtCodigoSocioEfectivo.Text = ds.Tables[0].Rows[0]["CODIGO_SOCIO"].ToString();

        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();



            log.Error("Ha ocurrido un error al momento de realizar la consulta. Mensaje de Error: " + ex.Message + "Número Línea: " + linea + " Proyecto: Reversos");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CONSULTA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CONSULTA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdSDTDATOS_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        clsValidacionConsultasEM ejecutaConsultasEM = new clsValidacionConsultasEM();
        string sCodigoSucursal, sCodigoTipoID, sCodigoAgencia, sEtiqueta, sTipoError, sTipoCuenta;
        if (e.CommandName.Equals("reimprimir"))
        {
            string sMensajeError = "", sError = "";
            int fila = int.Parse(e.CommandArgument.ToString());

            lblServicioCancelado.Text = ((Label)grdSDTDATOS.Rows[fila].FindControl("lblSecuenciaPago")).Text;
            lblDescripcionServicio.Text = ((Label)grdSDTDATOS.Rows[fila].FindControl("lblDescripcionCancelado")).Text;
            //
            ejecutaConsultasEM.sTipoCuentaSocio("0104030648", out sCodigoSucursal, out sCodigoTipoID, out sCodigoAgencia, out sEtiqueta,
                                            out sMensajeError, out sTipoError, (objGeneral)Session["servidor"], out sTipoCuenta);
            //
            //SINOMessageBox1.ShowMessage("El Pago se realizo exitosamente. ¿Desea imprimir el comprobante?");
            if (sTipoCuenta.Equals("E"))
            {
                OKCartolaCabecera.ShowMessage("El Pago se realizo exitosamente. ¿Desea imprimir el comprobante y actualizar la libreta?");
            }
            else
            {
                ImprimirComprobante(lblServicioCancelado.Text, out sMensajeError, out sError);
            }
        }

    }

    void ImprimirComprobante(string sSecuenciaPago, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError, sDescripcion, sCodigoRubro;

        string fechaImpresion;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = ((new clsConsultaPagoServicios((objGeneral)Session["servidor"])).P_CONSULTA_PAGOS_IMPRESION_ING_EFECTIVO(sSecuenciaPago, out sPVError, out sError));


            if (sError.Length == 0)
            {
                if (sPVError.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : DATOS IMPRESIÓN";
                    sMensajeError = sPVError;
                    return;
                }
            }
            else
            {
                sEtiqueta = "MENSAJE_BD : DATOS IMPRESIÓN";
                sMensajeError = sPVError;
                return;
            }

            objUsario obj = (objUsario)Session["usuarios"];



            string s;
            List<string> L = new List<string>();

            s = @"" + chr(27) + @"" + chr(33) + @"" + chr(5);
            L.Add(s);

            s = ("     " + obj.SNomEmp);
            L.Add(s);

            s = ("       Oficina:     " + ds.Tables[0].Rows[0]["nombre_sucursal"]);
            L.Add(s);

            s = ("     REIMPRESION DE COMPROBANTE DE PAGO ");
            L.Add(s);

            s = ("    "+ lblDescripcionServicio.Text);
            L.Add(s);

            s = (" Numero de Transaccion: " + ds.Tables[0].Rows[0]["nro_transaccion"]);
            L.Add(s);
            s = (" Codigo de Instalacion: " + ds.Tables[0].Rows[0]["referencia"]);
            L.Add(s);
            s = (" Nombre:                " + ds.Tables[0].Rows[0]["nombre_propietario"].ToString());
            L.Add(s);
            s = (" Identificacion:        " + ds.Tables[0].Rows[0]["identificacion"].ToString());
            L.Add(s);
            s = (" Fecha de Pago:         " + ds.Tables[0].Rows[0]["fecha_pago"].ToString());
            L.Add(s);
            s = (" Forma de Pago:         " + ds.Tables[0].Rows[0]["forma_pago"].ToString());
            L.Add(s);

            s = "";
            L.Add(s);
            s = (" VALOR A CANCELAR:      " + ds.Tables[0].Rows[0]["valor_cancelar"].ToString().PadLeft(7));
            L.Add(s);
            s = (" COMISION:              " + ds.Tables[0].Rows[0]["comision"].ToString().PadLeft(7));
            L.Add(s);
            s = (" TOTAL A PAGAR:         " + ds.Tables[0].Rows[0]["total_pagar"].ToString().PadLeft(7));
            L.Add(s);

            s = (" Tipo de Servicio:      " + ds.Tables[0].Rows[0]["tipo_servicio"].ToString() + " ORDEN DE PAGO");
            L.Add(s);
            s = (" Valor:                 " + ds.Tables[0].Rows[0]["valor_cancelar"].ToString());
            L.Add(s);

            s = "";
            L.Add(s);

            s = "";
            L.Add(s);

            s = ("     __________________________");
            L.Add(s);
            s = ("             Cajero(a) ---");
            L.Add(s);
            s = ("       " + ds.Tables[0].Rows[0]["nombre_usuario"].ToString());
            L.Add(s);
            s = ("     ~~~~~GRACIAS POR SU PAGO~~~~~");
            L.Add(s);

            s = (" ");
            L.Add(s);

            s = (" ");
            L.Add(s);

            s = (" ");
            L.Add(s);

            s = (" ");
            L.Add(s);

            s = (" ");
            L.Add(s);

            s = (" ");
            L.Add(s);

            s = (" ");
            L.Add(s);

            s = (" ");
            L.Add(s);

            s = (" ");
            L.Add(s);

            s = @"" + chr(27) + @"" + chr(105) + @"" + chr(27) + @"" + chr(64) + @"" + chr(27) + @"" + chr(33) + @"" + chr(0);//corta en TMU
            L.Add(s);

            agregarTexto(L);
        }
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);
            int linea = frame.GetFileLineNumber();

            log.Error("Ha ocurrido un error al momento de imprimir el comprobante: " + ex.Message + "Número Línea: " + linea + " Proyecto: Loja");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR COMPROBANTE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR COMPROBANTE");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private string chr(int n)
    {
        char character = (char)n;
        string text = character.ToString();
        return text;
    }

    private void agregarTexto(List<string> L)
    {
        string sIP = Guid.NewGuid().ToString();
        string fic = @"c:\tmpo\PAGOAGIL_" + sIP + ".txt";

        try
        {
            System.IO.File.Delete(fic);
        }
        catch { }

        string texto = "";

        System.IO.StreamWriter sw = new System.IO.StreamWriter(fic, true);
        for (int j = 0; j < 2; j++)
        {
            for (int i = 0; i < L.Count; i++)
            {
                texto = L[i];

                sw.WriteLine(texto);
            }
        }
        sw.Close();

        ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:jsWebClientPrint.print('useDefaultPrinter=' + $('#useDefaultPrinter').attr('checked') + '&printerName=' + $('#installedPrinterName').val() + '&id=" + sIP + "');</script>", false);

    }

    private void preparaImpresionNeo()
    {

        if (WebClientPrint.ProcessPrintJob(Request))
        {
            //agregarTexto();
            bool useDefaultPrinter = (Request["useDefaultPrinter"] == "checked");
            string printerName = Server.UrlDecode(Request["printerName"]);

            //full path of the txt file to be printed
            string sIP = Request["id"]; //  Request.UserHostAddress;
            string txtFilePath = @"c:\tmpo\PAGOAGIL_" + sIP + ".txt";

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

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        string sMensajeError, sEtiqueta;

        ImprimirComprobante(lblServicioCancelado.Text, out sMensajeError, out sEtiqueta);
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

    public void tipoBusquedaComprobante()
    {

    }

    void ombCartolaCabecera_OkButtonPressed(object sender, EventArgs args)
    {
        string valor = "";
        string sMensaje, sError;
        DataSet dt = (new clsTransaccion((objGeneral)Session["servidor"])).CargarP_IMP_LIBRETA(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                "1",/*txtMoneda.Text,*/ "1",/*txtTipoPersona.Text,*/ "1",/*txtProducto.Text,*/ "19093667",/*txtCuenta.Text,*/
                                                                                "-1",/*txtNumLibreta.Text,*/ ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                out sMensaje, out sError);
        //ViewState["cartola"] = dt;

        //DataSet dt = (DataSet)ViewState["cartola"];
        objUsario obj = (objUsario)Session["usuarios"];

        string s;
        List<string> L = new List<string>();

        string sValor, sMensajeCartola = "";

        int ban = 0;
        for (int i = 0; i < dt.Tables[1].Rows.Count; i++)
        {
            if (dt.Tables[1].Rows[i]["texto_linea"].ToString().Trim().Length == 0)
                if (i == 0)
                {
                    sValor = chr(27) + "c0" + chr(4) + chr(27) + chr(33) + chr(5) + "  ";
                    ban = 1;
                }
                else
                    sValor = "  ";
            else
                if (i == 0)
            {
                sValor = chr(27) + "c0" + chr(4) + chr(27) + chr(33) + chr(5) + " " + (dt.Tables[1].Rows[i]["texto_linea"].ToString());
                ban = 1;
            }
            else
                sValor = " " + (dt.Tables[1].Rows[i]["texto_linea"].ToString());

            L.Add(sValor);

            if (dt.Tables[1].Rows[i]["mensaje"].ToString().Trim().Length != 0)
            {
                OKMessageBox1.ShowMessage("Atención. Favor Asigne otra Libreta ...");
                sMensajeCartola = "Atención.Favor Asigne otra Libreta ...";
            }

        }
        if (ban == 1)
        {
            s = chr(27) + chr(64);
            L.Add(s);
            s = chr(27) + chr(33) + chr(0);
            L.Add(s);
        }

        agregarTexto(L);


        if (dt.Tables[2].Rows.Count > 0)
            OKCartolaCara2.ShowMessage("Atención. !! Coloque la Libreta de forma adecuada !!  *** El sistema va imprimir la Segunda Cara de la Libreta", "Cartola");

        else
        {
            string sMensajeError, sEtiqueta, sExistenBoletos;
            DataSet ds = null;
            /*
            if (sMensajeCartola.Length == 0)
            {
                if (lblCodigoCampania.Text != "0" && lblCodigoCampania.Text.Length != 0)
                {
                    VerificarCampaniaCondiciones(lblCodigoCampania.Text, txtNumTransaccion.Text, "S", out sExistenBoletos, out ds, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length == 0)
                    {
                        if (sExistenBoletos == "S")
                        {
                            OKMessageBox6.ShowMessage("Atención!!! Prepare la impresora para imprimir los boletos.");
                        }
                        else
                        {
                            if (lblBloqueoPagosCredito.Text == "BLOQUEO")
                            {
                                OKMessageBox9.ShowMessage("Impresión de Autorización de Bloqueo");
                            }
                            else
                            {
                                if (lblConcep.Text.Equals("S"))
                                    OKMessageBox3.ShowMessage("Tiene que Llenar Licitud de Fondos", "Concep");
                                else
                                    NuevaTransaccion();
                            }
                        }
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox2.ShowMessage(sMensajeAUDI, sEtiqueta);
                            return;
                        }
                        else
                        {
                            OKMessageBox2.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                            return;
                        }
                    }
                }
                else
                {
                    if (lblBloqueoPagosCredito.Text == "BLOQUEO")
                    {
                        OKMessageBox9.ShowMessage("Impresión de Autorización de Bloqueo");
                    }
                    else
                    {
                        if (lblConcep.Text.Equals("S"))
                            OKMessageBox3.ShowMessage("Tiene que Llenar Licitud de Fondos", "Concep");
                        else
                            NuevaTransaccion();
                    }
                }
            }
            else
            {
                OKMessageBox8.ShowMessage(sMensajeCartola);
            }
            */
        }

    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("reimpresionComprobante.aspx");
    }
}
