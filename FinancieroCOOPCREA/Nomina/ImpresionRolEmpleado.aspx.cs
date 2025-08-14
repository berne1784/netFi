using System;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using System.Net;
using CapaDeDatos;
using CapaDatosObjetos;
using CapaDeDatosNomina;
using System.Diagnostics;
using CapaDeValidacion;

public partial class Nomina_ImpresionRolEmpleado : System.Web.UI.Page
{
    string sError, sPVError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "NOM_IMP_ROL_EMPLEADO";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox1.NOButtonPressed += new UserControls_SINOMessageBox.NOButtonPressedHandler(omb_NO1ButtonPressed);
        //SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta, sMensaje;
            
            lblCodigoOpcion.Text = "K2_B03";

            DatosEmpleado(out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                if (sEtiqueta == "MENSAJE")
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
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

            txtCodSoli.Enabled = false;
            txtCodCargo.Enabled = false;
            txtNombres.Enabled = false;
            txtApellidos.Enabled = false;
            txtDiasLaborados.Enabled = false;
            txtNombreCargo.Enabled = false;

            ListarTiposRoles(out sMensaje, out sEtiqueta);
            if (sMensaje.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensaje, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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
    }

    public void ListarTiposRoles(out string sMensaje, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensaje = "";

        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        try
        {

            DataSet dsFechaRol = (new clsNomina(objGen)).CargarDatosSql("select  distinct(to_char(fecha_rol,'dd/MM/YYYY')) as fecha_rol from nom_rol_calculado "
                                                                      + "where codigo_empleado= " + txtCodSoli.Text+ " order by to_date(fecha_rol,'dd/mm/yyyy') asc ", out sError);

            if (sError.Length == 0)
            {
                ddlFechaRol.DataTextField = "fecha_rol";
                ddlFechaRol.DataSource = dsFechaRol.Tables[0];
                ddlFechaRol.DataBind();
                ddlFechaRol_SelectedIndexChanged(null,null);

            }
            else
            {
                sEtiqueta = "ERROR : LISTADO FECHA ROL";
                sMensaje = sError;
            }

            //DataSet ds = (new clsNomina(objGen)).ListarTiposRoles(objUse.SCodigoEmp, out sError);


            //if (sError.Length == 0)
            //{
            //    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
            //    {
            //        if (ds.Tables[0].Rows[i]["TIPO_ROL"].ToString() == "1")
            //        {
            //            txtFechaRol.Text = Convert.ToDateTime(ds.Tables[0].Rows[i]["fecha_rol_a_calcular"]).ToString("dd/MM/yyyy");
            //        }
            //    }
            //}
            //else
            //{
            //    sEtiqueta = "ERROR : LISTADO TIPO ROL";
            //    sMensaje = sError;
            //}


        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : LISTADO TIPO ROL";
            sMensaje = "" + ex + "<br> ERROR : " + sError;
        }
    }


    public void Nuevo()
    {
        string sMensajeError, sEtiqueta;

        txtObservaciones.Text = null;
        lblAccion.Text = null;
        txtCodSoli.Text = null;
        txtDiasLaborados.Text = null;
        DatosEmpleado(out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            if (sEtiqueta == "MENSAJE")
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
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
    }
    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {

        lblAccion.Text = null;
        lblAccion.Text = "ELIMINAR";
        Nuevo();
    }


    void omb_NO1ButtonPressed(object sender, EventArgs args)
    {
        Nuevo();
    }


    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Nuevo();
    }

    
    private void DatosEmpleadoSocio(out string sCodigoEmpleado, out string sNombreEmpleado, out string sCodigoCargo, out string sNombreCargo, out string sMensajerror, out string sEtiqueta)
    {
        string sPV_Error, sError = "";
        sCodigoEmpleado = "";
        sNombreEmpleado = "";
        sCodigoCargo = "";
        sNombreCargo = "";
        sEtiqueta = "";
        sMensajerror = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];

            DataSet ds = (new clsNomina(objGen)).DatosEmpleado(((objUsario)Session["usuarios"]).SCodigoUser, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        sCodigoEmpleado = ds.Tables[0].Rows[0]["codigo_empleado"].ToString();
                        sNombreEmpleado = ds.Tables[0].Rows[0]["nombres_empleado"].ToString();
                        txtApellidos.Text = ds.Tables[0].Rows[0]["apellidos_empleado"].ToString();
                        sCodigoCargo = ds.Tables[0].Rows[0]["codigo_cargo"].ToString();
                        sNombreCargo = ds.Tables[0].Rows[0]["descripcion_cargo"].ToString();
                        txtCodSoli.Text = ds.Tables[0].Rows[0]["codigo_empleado"].ToString();
                        
                    }
                    else
                    {
                        sEtiqueta = "MENSAJE";
                        sMensajerror = "No se ha encontrado ningun registro.<br>" +
                                       "Esto se debe a que no se encuntra registrado como empleado o su información no coincide con su perfil de usuario.<br>" +
                                       "Por favor realizar su ingreso como empleado o actualizar su información de usuario.";
                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE BD : DATOS EMPLEADO";
                    sMensajerror = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : DATOS EMPLEADO";
                sMensajerror = sError;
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

            sEtiqueta = "Exception : DATOS EMPLEADO";
            sMensajerror = "Ha ocurrido un error al momento de obtener los datos del empleado..." + "<br>" +
                           "Mensaje de Error: " + ex.Message + "<br>" +
                           "Número Línea: " + linea;
        }
    }

    private void DatosEmpleado(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        string sCodigoEmpleado, sNombreEmpleado, sCodigoCargo, sNombreCargo;

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            objUsario objUse = (objUsario)Session["usuarios"];

            DatosEmpleadoSocio(out sCodigoEmpleado, out sNombreEmpleado, out sCodigoCargo, out sNombreCargo, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                return;
            }

            txtNombres.Text = sNombreEmpleado;
            txtCodEmp.Text = sCodigoEmpleado;
            txtCodCargo.Text = sCodigoCargo;
            txtNombreCargo.Text = sNombreCargo;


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

            sEtiqueta = "Exception : DATOS EMPLEADO";
            sMensajeError = "Ha ocurrido un error al momento de obtener los datos del empleado..." + "<br>" +
                           "Mensaje de Error: " + ex.Message + "<br>" +
                           "Número Línea: " + linea;
        }
    }

    


    

    r2d2 r = new r2d2();

    protected void grdOpciones_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                if (((Label)e.Row.FindControl("lblEstadoGRD")).Text == "C")
                {
                    e.Row.Cells[11].Enabled = false;
                    e.Row.Cells[11].ControlStyle.ForeColor = System.Drawing.ColorTranslator.FromHtml("#b4b1b1");

                    e.Row.Cells[12].Enabled = false;
                    e.Row.Cells[12].ControlStyle.ForeColor = System.Drawing.ColorTranslator.FromHtml("#b4b1b1");
                }
                else
                {
                    e.Row.Cells[11].Enabled = true;
                    e.Row.Cells[12].Enabled = true;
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


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception :  ACTIVA EDICIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception :  ACTIVA EDICIÓN");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnImprimirRol_Click(object sender, EventArgs e)
    {
        string sNombreTablaROL, sMensaje, PV_Error;


        try
        {
            if ((new clsNomina((objGeneral)Session["servidor"])).ImprimirROL("1", "1", ddlFechaRol.SelectedItem.ToString(),
                                                                ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                ((objUsario)Session["usuarios"]).SCodigoEmp, ".",
                                                                out sNombreTablaROL, out sMensaje, out PV_Error, out sError))
            {
                lblNombreTablaROL.Text = sNombreTablaROL;

                if (PV_Error.Length == 0)
                    {
                        ROL_PDF();
                    }
                    else
                    {
                        
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : IMPRIMIR ROL", PV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : IMPRIMIR ROL");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : IMPRIMIR ROL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : IMPRIMIR ROL");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS ROL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS ROL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }


    }

    
    void ROL_PDF()
    {
        try
        {
            clsTexto t = new clsTexto();
            string sIP = Request.UserHostAddress;
            string fic = r.pathTemp + @"temp\ROL_PAGOS_INDIVIDUAL" + sIP + "_" + ((objUsario)Session["usuarios"]).SCodigoUser + ".pdf";

            DataSet ds, dsdatos;

            //Primero obtenemos el día actual
            DateTime dFechaRol = Convert.ToDateTime(ddlFechaRol.SelectedItem.ToString());

            //Asi obtenemos el primer dia del mes actual
            DateTime dPrimerDiaDelMes = new DateTime(dFechaRol.Year, dFechaRol.Month, 1);


            try
            {
                objGeneral objGen = (objGeneral)Session["servidor"];
                objUsario objUse = (objUsario)Session["usuarios"];

                ds = ((new clsInformacion(objGen)).CargarDatosSql("select * from sifv_empresas", out sError));
                if (sError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : INFORMACIÓN DE LA EMPRESA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : INFORMACIÓN DE LA EMPRESA");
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
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : INFORMACIÓN DE LA EMPRESA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : INFORMACIÓN DE LA EMPRESA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }


            try
            {
                dsdatos = (new clsNomina((objGeneral)Session["servidor"])).RecuperaROLImprimir("1", "1", ddlFechaRol.SelectedItem.ToString(),
                                                                                                  "I", ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                                  ((objUsario)Session["usuarios"]).SNombreMaquina, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                  ".",lblNombreTablaROL.Text, txtCodSoli.Text , txtCodSoli.Text, out sError);
                if (sError.Length != 0)
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS ROL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS ROL");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS ROL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS ROL");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            //********INICIO PDF*******
            StringWriter sw = new StringWriter();
            string html = sw.ToString();

            string pdfpath = Server.MapPath("PDFs");

            Document Doc = new Document(iTextSharp.text.PageSize.A4);
            Doc.AddAuthor("Walter Acevedo");
            Doc.AddKeywords("pdf, PdfWriter; Documento; iTextSharp");

            //Doc.SetMargins(10.0f, 10.0f, 10.0f, 10f);

            iTextSharp.text.Rectangle page = Doc.PageSize; //Obtenemos el tamaño total 

            PdfWriter writer = PdfWriter.GetInstance(Doc, new FileStream(fic, FileMode.Create));

            Doc.Open();

            PdfContentByte cb = writer.DirectContent;

            string sNumeroIdentificacion;
            int aux1 = 0;
            int aux2 = 0;

            sNumeroIdentificacion = dsdatos.Tables[1].Rows[0]["numero_identificacion"].ToString();

            for (int i = aux1; i < dsdatos.Tables[1].Rows.Count; i++)
            {
                //*****************DATOS DE LA EMPRESA**********************
                try
                {
                    Font TituloNomEmpresa = FontFactory.GetFont(FontFactory.TIMES, 12, Font.BOLD);
                    Font Subtitulo = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);
                    Font letravalor = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);

                    PdfPTable tcab = new PdfPTable(2);
                    tcab.WidthPercentage = 100;
                    tcab.TotalWidth = page.Width - 120;
                    //tcab.LockedWidth = true;
                    tcab.HorizontalAlignment = 0;
                    float[] widthstcab = new float[] { .3f, .3f };
                    tcab.SetWidths(widthstcab);
                    tcab.SpacingBefore = 10f;


                    PdfPCell celd = new PdfPCell(new Phrase(((objUsario)Session["usuarios"]).SNomEmp, TituloNomEmpresa));
                    celd.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd.HorizontalAlignment = Element.ALIGN_CENTER;
                    tcab.AddCell(celd);

                    //-----------------------------------------

                    //PdfPCell celd1 = new PdfPCell(new Phrase("RUC: " + ds.Tables[0].Rows[0]["RUC"].ToString(), TituloNomEmpresa));
                    //celd1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    //celd1.HorizontalAlignment = Element.ALIGN_CENTER;
                    //celd1.Colspan = 2;
                    //tcab.AddCell(celd1);

                    //-----------------------------------------

                    PdfPCell celdROL = new PdfPCell(new Phrase("AVISO DE PAGOS", Subtitulo));
                    celdROL.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celdROL.HorizontalAlignment = Element.ALIGN_CENTER;
                    tcab.AddCell(celdROL);
                    //-----------------------------------------

                    //PdfPCell celd2 = new PdfPCell(new Phrase("Dirección: " + ds.Tables[0].Rows[0]["DIRECCION"].ToString(), letravalor));
                    //celd2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    //celd2.HorizontalAlignment = Element.ALIGN_LEFT;
                    //celd2.Colspan = 2;
                    //tcab.AddCell(celd2);

                    //PdfPCell celd3 = new PdfPCell(new Phrase("Teléfono: " + ds.Tables[0].Rows[0]["TELEFONO"].ToString(), letravalor));
                    //celd3.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    //celd3.HorizontalAlignment = Element.ALIGN_LEFT;
                    //celd3.Colspan = 2;
                    //tcab.AddCell(celd3);

                    Doc.Add(tcab);
                }
                catch (Exception ex)
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS ENCABEZADO ROL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS ENCABEZADO ROL");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
                //*********************FIN DATOS DEL LA EMPRESA***********************************


                //*********************DATOS CABECERA DEL ROL********************
                try
                {
                    Font TituloCabecera = FontFactory.GetFont(FontFactory.TIMES, 13, Font.BOLD);
                    Font SubtitulosProv = FontFactory.GetFont(FontFactory.TIMES, 12, Font.BOLD);
                    Font Subtitulos = FontFactory.GetFont(FontFactory.TIMES, 10, Font.NORMAL);

                    PdfPTable tCabComp = new PdfPTable(6);
                    tCabComp.WidthPercentage = 100;
                    tCabComp.TotalWidth = page.Width - 120;
                    //tCabComp.LockedWidth = true;
                    tCabComp.HorizontalAlignment = 0;
                    float[] widthstcabComp = new float[] { .2f, .3f, .2f, .2f, .2f, .2f };
                    tCabComp.SetWidths(widthstcabComp);
                    tCabComp.SpacingBefore = 10f;

                    PdfPCell celd2Cab = new PdfPCell(new Phrase("Apellidos:", Subtitulos));
                    celd2Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd2Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                    tCabComp.AddCell(celd2Cab);

                    PdfPCell celd3Cab = new PdfPCell(new Phrase(txtApellidos.Text, Subtitulos)); 
                    celd3Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd3Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                    tCabComp.AddCell(celd3Cab);

                    PdfPCell celd4Cab = new PdfPCell(new Phrase("Codigo:", Subtitulos));
                    celd4Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd4Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                    tCabComp.AddCell(celd4Cab);

                    PdfPCell celd5Cab = new PdfPCell(new Phrase(txtCodSoli.Text, Subtitulos));
                    celd5Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd5Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd5Cab.Colspan = 3;
                    tCabComp.AddCell(celd5Cab);


                    //----------------------------------------------

                    //PdfPCell celd6Cab = new PdfPCell(new Phrase("Dias Trabajados:", Subtitulos));
                    //celd6Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    //celd6Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                    //tCabComp.AddCell(celd6Cab);

                    //PdfPCell celd7Cab = new PdfPCell(new Phrase(" " + txtDiasLaborados.Text, Subtitulos));
                    //celd7Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    //celd7Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                    //tCabComp.AddCell(celd7Cab);


                    PdfPCell celd8Cab = new PdfPCell(new Phrase("Nombres:", Subtitulos));
                    celd8Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd8Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                    tCabComp.AddCell(celd8Cab);

                    PdfPCell celd9Cab = new PdfPCell(new Phrase(txtNombres.Text , Subtitulos));
                    celd9Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd9Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                    tCabComp.AddCell(celd9Cab);

                    PdfPCell celd10Cab = new PdfPCell(new Phrase("Fecha desde:", Subtitulos));
                    celd10Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd10Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                    tCabComp.AddCell(celd10Cab);

                    PdfPCell celd11Cab = new PdfPCell(new Phrase(""+ Convert.ToDateTime(dPrimerDiaDelMes).ToString("dd/MM/yyyy"), Subtitulos));
                    celd11Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd11Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                    tCabComp.AddCell(celd11Cab);

                    PdfPCell celd12Cab = new PdfPCell(new Phrase("Fecha hasta:", Subtitulos));
                    celd12Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd12Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                    tCabComp.AddCell(celd12Cab);

                    PdfPCell celd13Cab = new PdfPCell(new Phrase(""+ Convert.ToDateTime(ddlFechaRol.SelectedItem.ToString()).ToString("dd/MM/yyyy"), Subtitulos));
                    celd13Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd13Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                    tCabComp.AddCell(celd13Cab);



                    PdfPCell celd14Cab = new PdfPCell(new Phrase("Cargo:", Subtitulos));
                    celd14Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd14Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                    tCabComp.AddCell(celd14Cab);

                    PdfPCell celd15Cab = new PdfPCell(new Phrase(txtNombreCargo.Text, Subtitulos));
                    celd15Cab.BorderColor = iTextSharp.text.BaseColor.WHITE;
                    celd15Cab.HorizontalAlignment = Element.ALIGN_LEFT;
                    celd15Cab.Colspan = 5;
                    tCabComp.AddCell(celd15Cab);

                    
                    Doc.Add(tCabComp);
                }
                catch (Exception ex)
                {
                    Doc.Close();
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS CABECERA COMPRA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS CABECERA COMPRA");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }
                //*******************FIN DATOS CABECERA DEL ROL************************


                try
                {
                    Font TituloCabDet = FontFactory.GetFont(FontFactory.TIMES, 13, Font.BOLD);
                    Font SubtitulosCabDet = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);

                    PdfPTable tDetComp = new PdfPTable(3);
                    tDetComp.WidthPercentage = 100;
                    tDetComp.TotalWidth = page.Width - 90;
                    //tDetComp.LockedWidth = true;
                    tDetComp.HorizontalAlignment = 0;
                    float[] widthstDetComp = new float[] { .1f, .8f, .1f };
                    tDetComp.SetWidths(widthstDetComp);

                    PdfPCell celd1DetTit = new PdfPCell(new Phrase("" + "\n", SubtitulosCabDet));
                    celd1DetTit.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celd1DetTit.HorizontalAlignment = Element.ALIGN_CENTER;
                    celd1DetTit.Colspan = 3;
                    tDetComp.AddCell(celd1DetTit);

                    //PdfPCell celd1Det = new PdfPCell(new Phrase("Rub.Cod." + "\n", SubtitulosCabDet));
                    //celd1Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    //celd1Det.HorizontalAlignment = Element.ALIGN_CENTER;
                    //tDetComp.AddCell(celd1Det);

                    //PdfPCell celd2Det = new PdfPCell(new Phrase("Descripción" + "\n", SubtitulosCabDet));
                    //celd2Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    //celd2Det.HorizontalAlignment = Element.ALIGN_CENTER;
                    //tDetComp.AddCell(celd2Det);

                    //PdfPCell celd3Det = new PdfPCell(new Phrase("Valor" + "\n", SubtitulosCabDet));
                    //celd3Det.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    //celd3Det.HorizontalAlignment = Element.ALIGN_CENTER;
                    //tDetComp.AddCell(celd3Det);

                    Doc.Add(tDetComp);

                }
                catch (Exception ex)
                {
                    Doc.Close();
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DETALLE DE FORMA DE PAGO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DETALLE DE FORMA DE PAGO");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }


                PdfPTable tRecuadro = new PdfPTable(3);
                tRecuadro.WidthPercentage = 100;
                tRecuadro.TotalWidth = page.Width - 90;
                float[] widthstRecuadro = new float[] { .4f, .1f, .1f };
                tRecuadro.SetWidths(widthstRecuadro);

                PdfPTable tRecuadro2 = new PdfPTable(2);
                tRecuadro2.WidthPercentage = 100;
                tRecuadro2.TotalWidth = page.Width - 90;
                float[] widthstRecuadro2 = new float[] { .4f, .4f };
                tRecuadro2.SetWidths(widthstRecuadro2);

                try
                {
                    //**********************************INFORMACION DETALLE INVENTARIOS****************************

                    Font LetraCambio = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);
                    Font LetraCambioTot = FontFactory.GetFont(FontFactory.TIMES, 10, Font.BOLD);

                    PdfPTable tDetInfComp = new PdfPTable(3);
                    tDetInfComp.WidthPercentage = 100;
                    tDetInfComp.TotalWidth = page.Width - 90;
                    tDetInfComp.HorizontalAlignment = 0;
                    float[] widthstDetInfComp = new float[] { .1f, .8f, .1f };
                    tDetInfComp.SetWidths(widthstDetInfComp);

                    PdfPTable tDetInfComp1 = new PdfPTable(3);
                    tDetInfComp1.WidthPercentage = 100;
                    tDetInfComp1.TotalWidth = page.Width - 90;
                    tDetInfComp1.HorizontalAlignment = 0;
                    float[] widthstDetInfComp1 = new float[] { .1f, .8f, .2f };
                    tDetInfComp1.SetWidths(widthstDetInfComp1);

                    PdfPTable tDetInfComp2 = new PdfPTable(3);
                    tDetInfComp2.WidthPercentage = 100;
                    tDetInfComp2.TotalWidth = page.Width - 90;
                    tDetInfComp2.HorizontalAlignment = 0;
                    float[] widthstDetInfComp2 = new float[] { .1f, .8f, .2f };
                    tDetInfComp2.SetWidths(widthstDetInfComp2);


                    for (int j = aux1; j < dsdatos.Tables[1].Rows.Count; j++)
                    {
                        Font LetraContenido = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL);

                        if (dsdatos.Tables[1].Rows[j]["numero_identificacion"].ToString() == sNumeroIdentificacion)
                        {
                            if (dsdatos.Tables[1].Rows[j]["rub_sumatoria"].ToString() == "T" || dsdatos.Tables[1].Rows[j]["rub_sumatoria"].ToString() == "L")
                            {
                                PdfPCell celd1DetEsp1 = new PdfPCell(new Phrase(" ", LetraContenido));
                                celd1DetEsp1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celd1DetEsp1.HorizontalAlignment = Element.ALIGN_CENTER;
                                celd1DetEsp1.Colspan = 3;
                                tDetInfComp.AddCell(celd1DetEsp1);

                                if (dsdatos.Tables[1].Rows[j]["rub_sumatoria"].ToString() == "T")
                                    LetraContenido = LetraCambio;
                                else
                                    LetraContenido = LetraCambioTot;
                            }

                            PdfPCell celd1Det = new PdfPCell(new Phrase(dsdatos.Tables[1].Rows[j]["rub_codigo"].ToString(), LetraContenido));
                            celd1Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd1Det.HorizontalAlignment = Element.ALIGN_CENTER;
                            //tDetInfComp.AddCell(celd1Det);

                            PdfPCell celd2Det = new PdfPCell(new Phrase(dsdatos.Tables[1].Rows[j]["rub_descripcion"].ToString(), LetraContenido));
                            celd2Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd2Det.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd2Det.Colspan = 2;
                            tDetInfComp.AddCell(celd2Det);

                            PdfPCell celd3Det = new PdfPCell(new Phrase(dsdatos.Tables[1].Rows[j]["valor"].ToString(), LetraContenido));
                            celd3Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd3Det.HorizontalAlignment = Element.ALIGN_RIGHT;
                            tDetInfComp.AddCell(celd3Det);

                            if (dsdatos.Tables[1].Rows[j]["rub_sumatoria"].ToString() == "T" || dsdatos.Tables[1].Rows[j]["rub_sumatoria"].ToString() == "L")
                            {
                                PdfPCell celd1DetEsp2 = new PdfPCell(new Phrase(" ", LetraContenido));
                                celd1DetEsp2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celd1DetEsp2.HorizontalAlignment = Element.ALIGN_CENTER;
                                celd1DetEsp2.Colspan = 3;
                                tDetInfComp.AddCell(celd1DetEsp2);
                            }
                        }
                        else
                        {
                            sNumeroIdentificacion = dsdatos.Tables[1].Rows[j]["numero_identificacion"].ToString();
                            aux1 = j;
                            i = j;
                            break;
                        }

                        if (dsdatos.Tables[1].Rows.Count - 1 == j)
                        {
                            aux1 = dsdatos.Tables[1].Rows.Count;
                            i = dsdatos.Tables[1].Rows.Count - 1;
                        }
                    }

                    PdfPCell celda = new PdfPCell((tDetInfComp));
                    celda.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celda.HorizontalAlignment = Element.ALIGN_CENTER;
                    celda.BorderWidth = 1f;
                    celda.Colspan = 3;
                    tRecuadro.AddCell(celda);

                    //Doc.Add(tRecuadro);

                    decimal sTotLiqPagar = 0;
                    decimal sTotIngresos = 0;
                    decimal sTotEgresos = 0;

                    for (int v = aux2; v < dsdatos.Tables[1].Rows.Count; v++)
                    {
                        Font LetraContenido1 = FontFactory.GetFont(FontFactory.TIMES, 8, Font.NORMAL);

                        if (dsdatos.Tables[1].Rows[v]["rub_tipo"].ToString() == "I" && dsdatos.Tables[1].Rows[v]["rub_codigo"].ToString() != "29" && dsdatos.Tables[1].Rows[v]["rub_codigo"].ToString() != "30" )
                        {
                            PdfPCell celd1Det = new PdfPCell(new Phrase(dsdatos.Tables[1].Rows[v]["rub_codigo"].ToString(), LetraContenido1));
                            celd1Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd1Det.HorizontalAlignment = Element.ALIGN_CENTER;
                            //tDetInfComp1.AddCell(celd1Det);

                            PdfPCell celd2Det = new PdfPCell(new Phrase(dsdatos.Tables[1].Rows[v]["rub_descripcion"].ToString(), LetraContenido1));
                            celd2Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd2Det.HorizontalAlignment = Element.ALIGN_LEFT;
                            celd2Det.Colspan = 2;
                            tDetInfComp1.AddCell(celd2Det);

                            PdfPCell celd3Det = new PdfPCell(new Phrase(Convert.ToDecimal(dsdatos.Tables[1].Rows[v]["valor"].ToString()).ToString("###,##0.00"), LetraContenido1));
                            celd3Det.BorderColor = iTextSharp.text.BaseColor.WHITE;
                            celd3Det.HorizontalAlignment = Element.ALIGN_RIGHT;
                            tDetInfComp1.AddCell(celd3Det);

                        }
                        else
                        {
                            if (dsdatos.Tables[1].Rows[v]["rub_tipo"].ToString() == "E" && dsdatos.Tables[1].Rows[v]["rub_codigo"].ToString() != "60" && dsdatos.Tables[1].Rows[v]["rub_codigo"].ToString() != "70" )
                            {
                                PdfPCell celd1Det1 = new PdfPCell(new Phrase(dsdatos.Tables[1].Rows[v]["rub_codigo"].ToString(), LetraContenido1));
                                celd1Det1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celd1Det1.HorizontalAlignment = Element.ALIGN_CENTER;
                                //tDetInfComp2.AddCell(celd1Det1);

                                PdfPCell celd2Det1 = new PdfPCell(new Phrase(dsdatos.Tables[1].Rows[v]["rub_descripcion"].ToString(), LetraContenido1));
                                celd2Det1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celd2Det1.HorizontalAlignment = Element.ALIGN_LEFT;
                                celd2Det1.Colspan = 2;
                                tDetInfComp2.AddCell(celd2Det1);

                                PdfPCell celd3Det1 = new PdfPCell(new Phrase(Convert.ToDecimal(dsdatos.Tables[1].Rows[v]["valor"].ToString()).ToString("###,##0.00"), LetraContenido1));
                                celd3Det1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                                celd3Det1.HorizontalAlignment = Element.ALIGN_RIGHT;
                                tDetInfComp2.AddCell(celd3Det1);
                            }
                        }

                        if (dsdatos.Tables[1].Rows[v]["rub_tipo"].ToString() == "I" && dsdatos.Tables[1].Rows[v]["rub_codigo"].ToString() == "30")
                        {
                            sTotIngresos = Convert.ToDecimal(dsdatos.Tables[1].Rows[v]["valor"].ToString());
                        }

                        if (dsdatos.Tables[1].Rows[v]["rub_tipo"].ToString() == "E" && dsdatos.Tables[1].Rows[v]["rub_codigo"].ToString() == "60")
                        {
                            sTotEgresos = Convert.ToDecimal(dsdatos.Tables[1].Rows[v]["valor"].ToString());
                        }

                        if (dsdatos.Tables[1].Rows[v]["rub_tipo"].ToString() == "E" && dsdatos.Tables[1].Rows[v]["rub_codigo"].ToString() == "70")
                        {
                            sTotLiqPagar = Convert.ToDecimal(dsdatos.Tables[1].Rows[v]["valor"].ToString());
                        }

                    }

                    PdfPCell celda2 = new PdfPCell((tDetInfComp1));
                    celda2.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celda2.HorizontalAlignment = Element.ALIGN_LEFT;
                    celda2.UseVariableBorders = true;
                    celda2.BorderColorRight = iTextSharp.text.BaseColor.WHITE;
                    celda2.BorderWidth = 1f;
                    tRecuadro2.AddCell(celda2);

                    PdfPCell celda3 = new PdfPCell((tDetInfComp2));
                    celda3.BorderColor = iTextSharp.text.BaseColor.LIGHT_GRAY;
                    celda3.HorizontalAlignment = Element.ALIGN_LEFT;
                    celda3.UseVariableBorders = true;
                    celda3.BorderColorLeft = iTextSharp.text.BaseColor.WHITE;
                    celda3.BorderWidth = 1f;
                    tRecuadro2.AddCell(celda3);

                    Doc.Add(tRecuadro2);

                    try
                    {
                        Font LetraFirmas = FontFactory.GetFont(FontFactory.TIMES, 9, Font.BOLD);
                        Font LetraFechas = FontFactory.GetFont(FontFactory.TIMES, 8, Font.BOLD);
                        Font LetrObservaciones = FontFactory.GetFont(FontFactory.TIMES, 9, Font.NORMAL);

                        PdfPTable tFirmasComp0 = new PdfPTable(3);
                        tFirmasComp0.WidthPercentage = 100;
                        tFirmasComp0.TotalWidth = page.Width - 120;
                        //tTotComp.LockedWidth = true;
                        tFirmasComp0.HorizontalAlignment = 0;
                        float[] widthstFirmasComp0 = new float[] { .4f, .4f, .4f };
                        tFirmasComp0.SetWidths(widthstFirmasComp0);
                        tFirmasComp0.SpacingBefore = 10f;

                        PdfPTable tFirmasComp = new PdfPTable(2);
                        tFirmasComp.WidthPercentage = 100;
                        tFirmasComp.TotalWidth = page.Width - 120;
                        //tTotComp.LockedWidth = true;
                        tFirmasComp.HorizontalAlignment = 0;
                        float[] widthstFirmasComp = new float[] { .4f, .4f };
                        tFirmasComp.SetWidths(widthstFirmasComp);
                        tFirmasComp.SpacingBefore = 10f;

                        PdfPCell celdTotales = new PdfPCell(new Phrase("Total Ingresos  :  " + Convert.ToDecimal(sTotIngresos).ToString("###,##0.00"), LetraFirmas));
                        celdTotales.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdTotales.HorizontalAlignment = Element.ALIGN_LEFT;
                        tFirmasComp0.AddCell(celdTotales);

                        PdfPCell celdTotales1 = new PdfPCell(new Phrase("Liquido a Cobrar  :  " + Convert.ToDecimal(sTotLiqPagar).ToString("###,##0.00"), LetraFirmas));
                        celdTotales1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdTotales1.HorizontalAlignment = Element.ALIGN_CENTER;
                        tFirmasComp0.AddCell(celdTotales1);

                        PdfPCell celdTotales2 = new PdfPCell(new Phrase("Total Descuentos  :  " + Convert.ToDecimal(sTotEgresos).ToString("###,##0.00"), LetraFirmas));
                        celdTotales2.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celdTotales2.HorizontalAlignment = Element.ALIGN_RIGHT;
                        tFirmasComp0.AddCell(celdTotales2);

                        Doc.Add(tFirmasComp0);


                        PdfPCell celd1Obs = new PdfPCell(new Phrase("\nSi existe alguna inquietud, favor acercarse a Talento Humano\n\n\n\n\n", LetrObservaciones));
                        celd1Obs.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd1Obs.HorizontalAlignment = Element.ALIGN_CENTER;
                        celd1Obs.Colspan = 2;
                        tFirmasComp.AddCell(celd1Obs);


                        PdfPCell celd1FirComp = new PdfPCell(new Phrase("\n\n" + "RRHH __________________________________", LetraFirmas));
                        celd1FirComp.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd1FirComp.HorizontalAlignment = Element.ALIGN_LEFT;
                        tFirmasComp.AddCell(celd1FirComp);

                        PdfPCell celd1FirComp1 = new PdfPCell(new Phrase("\n\n" + "RECIBI CONFORME __________________________________", LetraFirmas));
                        celd1FirComp1.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd1FirComp1.HorizontalAlignment = Element.ALIGN_LEFT;
                        tFirmasComp.AddCell(celd1FirComp1);

                        PdfPCell celd1FirCompFec = new PdfPCell(new Phrase("\n\nFecha de Impresión: " + System.DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss"), LetraFechas));
                        celd1FirCompFec.BorderColor = iTextSharp.text.BaseColor.WHITE;
                        celd1FirCompFec.HorizontalAlignment = Element.ALIGN_LEFT;
                        celd1FirCompFec.Colspan = 2;
                        tFirmasComp.AddCell(celd1FirCompFec);

                        Doc.Add(tFirmasComp);
                    }
                    catch (Exception ex)
                    {
                        Doc.Close();
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : FIRMAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : FIRMAS");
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
                    Doc.Close();
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DETALLE FACTURA INVENTARIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DETALLE FACTURA INVENTARIOS");
                        return;
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                        return;
                    }
                }

                Doc.NewPage();
            }
            System.Xml.XmlTextReader xmlReader = new System.Xml.XmlTextReader(new StringReader(html));

            Doc.Close();
            string path = fic;
            WebClient client = new WebClient();
            Byte[] buffer = client.DownloadData(path);

            if (buffer != null)
            {
                Response.ContentType = "application/pdf";

                Response.AddHeader("Content-Disposition", "attachment;filename=" + path);

                Response.TransmitFile(path);
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : IMPRIMIR PDF", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : IMPRIMIR PDF");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void ddlFechaRol_SelectedIndexChanged(object sender, EventArgs e)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        DataSet dsDiasLab = (new clsNomina(objGen)).CargarDatosSql("SELECT PK_NOMINAS.F_DIAS_TRABAJADOS('" + txtCodSoli.Text +
                                                                   "','" + Convert.ToDateTime(ddlFechaRol.SelectedItem.ToString()).ToShortDateString() 
                                                                   + "') as dias_laborados FROM DUAL", out sError);

        txtDiasLaborados.Text = dsDiasLab.Tables[0].Rows[0]["dias_laborados"].ToString();
    }
}