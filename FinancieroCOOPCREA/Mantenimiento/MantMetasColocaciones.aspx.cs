using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosMantenimiento;
using CapaDeValidacion;
using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Mantenimiento_MantMetasColocaciones : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "B14_F_PAR14_OC";

    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(btnSI1_Click);

        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            string mensajeError, etiqueta;

            if (getExisteRegistrosFechaActual() == false)
            {               
                
                btnSubidaExcel.Visible = false;
                FileUploadMeta.Visible = false;
            }
            else
            {                
                SINOMessageBox1.ShowMessage("No existe ningún registro de METAS DE AGENCIA PARA EL MES ACTUAL, ¿DESEA SUBIR AHORA...?");
                btnSubidaExcel.Visible = true;
                FileUploadMeta.Visible = true;
            }


            porcentajesSocios(out mensajeError, out etiqueta);
            if (mensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", etiqueta, mensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, etiqueta);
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

    private void btnSI1_Click(object sender, EventArgs args)
    {        
        btnSubidaExcel.Visible = true;
        FileUploadMeta.Visible = true;
    }

    private void porcentajesSocios(out string mensajeError, out string etiqueta)
    {
        string sPV_Error, sError;
        etiqueta = "";
        mensajeError = "";

        try
        {
            DataSet ds = (new clsMantenimiento((objGeneral)Session["servidor"])).listaSucursalesMetas(out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdSucursalesMetas.DataSource = ds.Tables[0];
                    grdSucursalesMetas.DataBind();
                }
                else
                {
                    etiqueta = "ERROR : MENSAJE_BD LISTA SUCURSALES";
                    mensajeError = sPV_Error;
                }
            }
            else
            {
                etiqueta = "ERROR : LISTA SUCURSALES";
                mensajeError = sError;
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

            etiqueta = "Exception: LISTA SUCURSALES";
            mensajeError = "Ha ocurrido un error al momento de cargar el listado: " + ex + " linea: " + linea;
        }
    }

    private void editListaSucucsalesMetas(out DataSet dsOUT, out string mensajeError, out string etiqueta)
    {
        string sPV_Error, sError;
        etiqueta = "";
        mensajeError = "";
        dsOUT = null;

        try
        {
            DataSet ds = (new clsMantenimiento((objGeneral)Session["servidor"])).listaSucursalesMetas(out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    dsOUT = ds;
                }
                else
                {
                    etiqueta = "MENSAJE_BD :  SUCURSALES EDIT";
                    mensajeError = sPV_Error;
                }
            }
            else
            {
                etiqueta = "ERROR : SUCURSALES EDIT";
                mensajeError = sError;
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

            etiqueta = "Exception: SUCURSALES EDIT";
            mensajeError = "Ha ocurrido un error al momento de cargar el listado: " + ex + " linea: " + linea;
        }
    }

    protected void grdSucursalesMetas_RowEditing(object sender, GridViewEditEventArgs e)
    {
        string mensajeError, etiqueta;
        DataSet ds = null;

        editListaSucucsalesMetas(out ds, out mensajeError, out etiqueta);
        if (mensajeError.Length == 0)
        {
            grdSucursalesMetas.EditIndex = e.NewEditIndex;
            grdSucursalesMetas.DataSource = ds.Tables[0];
            grdSucursalesMetas.DataBind();
        }
        else
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", etiqueta, mensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, etiqueta);
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdSucursalesMetas_RowUpdating(object sender, GridViewUpdateEventArgs e)
    {
        string sPvError, sError, mensajeError, etiqueta;

        try
        {
            if (((TextBox)grdSucursalesMetas.Rows[e.RowIndex].FindControl("txtColocaBrutaGRDSUC")).Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar el valor de Colocación bruta.");
                return;
            }

            if (((TextBox)grdSucursalesMetas.Rows[e.RowIndex].FindControl("txtColocaNetaGRDSUC")).Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar el valor de Colocación neta.");
                return;
            }

            if (((TextBox)grdSucursalesMetas.Rows[e.RowIndex].FindControl("txtCaptaNetaGRDSUC")).Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar el valor de Captación neta.");
                return;
            }

            if (((TextBox)grdSucursalesMetas.Rows[e.RowIndex].FindControl("txtCarteraImproGRDSUC")).Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar el valor de Cartera improductiva.");
                return;
            }

            if (((TextBox)grdSucursalesMetas.Rows[e.RowIndex].FindControl("txtAperCuenGRDSUC")).Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar el valor de Aperturas de cuentas.");
                return;
            }

            if (((TextBox)grdSucursalesMetas.Rows[e.RowIndex].FindControl("txtTCGRDSUC")).Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar el valor de T/C.");
                return;
            }

            if (((TextBox)grdSucursalesMetas.Rows[e.RowIndex].FindControl("txtTDGRDSUC")).Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar el valor de T/D.");
                return;
            }

            if (((TextBox)grdSucursalesMetas.Rows[e.RowIndex].FindControl("txtObservacionesGRDSUC")).Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar las observaciones.");
                return;
            }

            
            if (((TextBox)grdSucursalesMetas.Rows[e.RowIndex].FindControl("txtFechaCreacion")).Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar una fecha de inicio válida.");
                return;
            }

            if (((TextBox)grdSucursalesMetas.Rows[e.RowIndex].FindControl("txtFechaFin")).Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar una fecha de fin válida.");
                return;
            }


            DataTable dt = new DataTable();
            dt.Columns.Add("codigo_meta");
            dt.Columns.Add("valor_meta");

            var rowMeta1 = dt.NewRow();
            rowMeta1["codigo_meta"] = 1;
            rowMeta1["valor_meta"] = ((TextBox)grdSucursalesMetas.Rows[e.RowIndex].FindControl("txtColocaBrutaGRDSUC")).Text;
            dt.Rows.Add(rowMeta1);

            rowMeta1 = dt.NewRow();
            rowMeta1["codigo_meta"] = 2;
            rowMeta1["valor_meta"] = ((TextBox)grdSucursalesMetas.Rows[e.RowIndex].FindControl("txtColocaNetaGRDSUC")).Text;
            dt.Rows.Add(rowMeta1);

            rowMeta1 = dt.NewRow();
            rowMeta1["codigo_meta"] = 3;
            rowMeta1["valor_meta"] = ((TextBox)grdSucursalesMetas.Rows[e.RowIndex].FindControl("txtCaptaNetaGRDSUC")).Text;
            dt.Rows.Add(rowMeta1);

            rowMeta1 = dt.NewRow();
            rowMeta1["codigo_meta"] = 4;
            rowMeta1["valor_meta"] = ((TextBox)grdSucursalesMetas.Rows[e.RowIndex].FindControl("txtCarteraImproGRDSUC")).Text;
            dt.Rows.Add(rowMeta1);

            rowMeta1 = dt.NewRow();
            rowMeta1["codigo_meta"] = 5;
            rowMeta1["valor_meta"] = ((TextBox)grdSucursalesMetas.Rows[e.RowIndex].FindControl("txtAperCuenGRDSUC")).Text;
            dt.Rows.Add(rowMeta1);

            rowMeta1 = dt.NewRow();
            rowMeta1["codigo_meta"] = 6;
            rowMeta1["valor_meta"] = ((TextBox)grdSucursalesMetas.Rows[e.RowIndex].FindControl("txtTCGRDSUC")).Text;
            dt.Rows.Add(rowMeta1);

            rowMeta1 = dt.NewRow();
            rowMeta1["codigo_meta"] = 7;
            rowMeta1["valor_meta"] = ((TextBox)grdSucursalesMetas.Rows[e.RowIndex].FindControl("txtTDGRDSUC")).Text;
            dt.Rows.Add(rowMeta1);

            rowMeta1 = dt.NewRow();
            rowMeta1["codigo_meta"] = 8;
            rowMeta1["valor_meta"] = ((TextBox)grdSucursalesMetas.Rows[e.RowIndex].FindControl("txtCarteraProvisionGRDSUC")).Text;
            dt.Rows.Add(rowMeta1);

            if ((new clsMantenimiento((objGeneral)Session["servidor"])).guardarMetas(dt,
                                                                                     ((Label)grdSucursalesMetas.Rows[e.RowIndex].FindControl("lblCodigoSucursalGRDSUC")).Text,
                                                                                     ((objUsario)Session["usuarios"]).SCodigoEmp, ((TextBox)grdSucursalesMetas.Rows[e.RowIndex].FindControl("txtObservacionesGRDSUC")).Text,
                                                                                     ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                     ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                                     ((TextBox)grdSucursalesMetas.Rows[e.RowIndex].FindControl("txtFechaCreacion")).Text,
                                                                                     ((TextBox)grdSucursalesMetas.Rows[e.RowIndex].FindControl("txtFechaFin")).Text, out sPvError, out sError))
            {
                if (sPvError.Length == 0)
                {
                    OKMessageBox1.ShowMessage("La información se actualizo exitosamente.");

                    DataSet ds = null;
                    editListaSucucsalesMetas(out ds, out mensajeError, out etiqueta);
                    if (mensajeError.Length != 0)
                    {
                        OKMessageBox1.ShowMessage(mensajeError, etiqueta);
                    }

                    grdSucursalesMetas.EditIndex = -1;
                    grdSucursalesMetas.DataSource = ds.Tables[0];
                    grdSucursalesMetas.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ACTUALIZAR INFORMACIÓN", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ACTUALIZAR INFORMACIÓN");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ACTUALIZAR INFORMACIÓN", sPvError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ACTUALIZAR INFORMACIÓN");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ACTUALIZAR INFORMACIÓN", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ACTUALIZAR INFORMACIÓN");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdSucursalesMetas_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
    {
        string mensajeError, etiqueta;
        DataSet ds = null;

        editListaSucucsalesMetas(out ds, out mensajeError, out etiqueta);
        if (mensajeError.Length == 0)
        {
            grdSucursalesMetas.EditIndex = -1;
            grdSucursalesMetas.DataSource = ds.Tables[0];
            grdSucursalesMetas.DataBind();
        }
        else
        {
            OKMessageBox1.ShowMessage(mensajeError, etiqueta);
        }
    }


    protected void txtFechaCreacion_TextChanged(object sender, EventArgs e)
    {
        TextBox txtFechaCreacion = (TextBox)sender;
        DateTime inputDate;
        if (DateTime.TryParse(txtFechaCreacion.Text, out inputDate))
        {
            if (inputDate < DateTime.Today)
            {
                // La fecha es inferior a la fecha de hoy
                OKMessageBox1.ShowMessage("La fecha seleccionada:" + txtFechaCreacion.Text + "no puede ser menor a la fecha ACTUAL");
                txtFechaCreacion.Text = "";
                return;
            }
        }
        else
        {
            // El texto no es una fecha válida
            OKMessageBox1.ShowMessage("La fecha de inicio del convenio no es válida");
        }
    }

    protected void txtFechaFin_TextChanged(object sender, EventArgs e)
    {
        TextBox txtFechaFin = (TextBox)sender;
        DateTime inputDate;
        if (DateTime.TryParse(txtFechaFin.Text, out inputDate))
        {
            if (inputDate < DateTime.Today)
            {
                // La fecha es inferior a la fecha de hoy
                OKMessageBox1.ShowMessage("La fecha seleccionada:" + txtFechaFin.Text + "no puede ser menor a la fecha ACTUAL");
                txtFechaFin.Text = "";
                return;
            }
        }
        else
        {
            // El texto no es una fecha válida
            OKMessageBox1.ShowMessage("La fecha de inicio del convenio no es válida");
        }
    }

    protected void btnSubidaExcel_Click(object sender, EventArgs e)
    {
        string sPV_Error = "", sError = "";
        try
        {
            OKMessageBox1.ShowMessage("tamaño: "+ FileUploadMeta.FileContent.Length);
            if(FileUploadMeta.FileContent.Length==0)            
            {
                OKMessageBox1.ShowMessage("Seleccione un archivo para continuar.");
                return;
            }
            string extension = Path.GetExtension(FileUploadMeta.FileName).ToLower();
            if (extension != ".xlsx" && extension != ".xls")
            {
                OKMessageBox1.ShowMessage("Solo se permiten archivos .xlsx.");
                return;
            }

            using (var stream = FileUploadMeta.PostedFile.InputStream)
            {
                using (var workbook = new XLWorkbook(stream))
                {
                    var worksheet = workbook.Worksheet(1); // Puedes cambiar por nombre
                    DataTable dt = new DataTable();
                    bool esPrimeraFila = true;

                    foreach (var fila in worksheet.RowsUsed())
                    {
                        if (esPrimeraFila)
                        {
                            foreach (var celda in fila.Cells())
                                dt.Columns.Add(celda.Value.ToString());
                            esPrimeraFila = false;
                        }
                        else
                        {
                            var nuevaFila = dt.NewRow();
                            int i = 0;
                            foreach (var celda in fila.Cells())
                                nuevaFila[i++] = celda.Value.ToString();
                            dt.Rows.Add(nuevaFila);
                        }
                    }

                    DataTable dtfin = dt;

                    DateTime ultimoDiaMes = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month));
                    DateTime ahora = DateTime.Now;
                    string nombreMesAnio = ahora.ToString("MMMM yyyy", new System.Globalization.CultureInfo("es-ES"));

                    Boolean ds = (new clsMantenimiento((objGeneral)Session["servidor"])).insertMetaAgencia(dt, ultimoDiaMes, ((objUsario)Session["usuarios"]).SCodigoUser, out sPV_Error, out sError);
                    if (sError.Length == 0)
                    {
                        Boolean dsAudi = (new clsMantenimiento((objGeneral)Session["servidor"])).insertAudiMetaAgencia(dt, ultimoDiaMes, ((objUsario)Session["usuarios"]).SCodigoUser, nombreMesAnio, out sPV_Error, out sError);
                        if (sError.Length == 0)
                        {
                            string mensajeError = "", etiqueta = "";

                            OKMessageBox1.ShowMessage("Se ha subido el archivo correctamente");
                            porcentajesSocios(out mensajeError, out etiqueta);
                            if (mensajeError.Length != 0)
                            {
                                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", etiqueta, mensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                if (sMensajeErrorAUDI.Length == 0)
                                {
                                    OKMessageBox1.ShowMessage(sMensajeAUDI, etiqueta);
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
                            OKMessageBox1.ShowMessage("Existe un error al cargar el archivo... " + sError);
                        }

                    }
                    else
                    {
                        OKMessageBox1.ShowMessage("Existe un error al cargar el archivo... " + sError);
                    }
                    if (getExisteRegistrosFechaActual() == false)
                    {                        
                        btnSubidaExcel.Visible = false;
                        FileUploadMeta.Visible = false;
                    }
                    else
                    {                     
                        btnSubidaExcel.Visible = true;
                        FileUploadMeta.Visible = true;
                    }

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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR METAS AGENCIAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : METAS AGENCIAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public bool getExisteRegistrosFechaActual()
    {
        string sError = "";
        bool respuesta = false;
        DateTime ultimoDiaMes = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.DaysInMonth(DateTime.Now.Year, DateTime.Now.Month));
        string fechaFormateada = ultimoDiaMes.ToString("dd/MM/yyyy");
        DataSet dsDav = ((new clsMantenimiento((objGeneral)Session["servidor"])).CargarDatosSql("select count(*) as contador from coopcrea.sifv_metas_sucursales where trunc(fecha_fin) = to_date('" + fechaFormateada + "','dd/MM/yyyy') ", out sError));
        if (sError.Length == 0)
        {
            int contador = Convert.ToInt32(dsDav.Tables[0].Rows[0]["contador"]);
            if (contador == 0)
            {
                respuesta = true;
            }
            else
            {
                respuesta = false;
            }
        }
        else
        {

        }
        return respuesta;
    }
}