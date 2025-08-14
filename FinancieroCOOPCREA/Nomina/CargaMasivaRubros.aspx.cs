using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Diagnostics;
using System.Data;
using CapaDeValidacion;
using CapaDatosObjetos;
using CapaDeDatosNomina;

public partial class Nomina_CargaMasivaRubros : System.Web.UI.Page
{
    clsValidacion csValidaciones = new clsValidacion();
    string sPv_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "NOM_CARGA_MASI_RUB";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            ListarTiposRoles(out sMensajeError, out sEtiqueta);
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
    }

    public void ListarTiposRoles(out string sMensaje, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensaje = "";

        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        try
        {
            DataSet ds = (new clsNomina(objGen)).ListarTiposRoles(objUse.SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                grdTipoRol.DataSource = ds.Tables[0];
                grdTipoRol.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : LISTADO TIPO ROL";
                sMensaje = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : LISTADO TIPO ROL";
            sMensaje = "" + ex + "<br> ERROR : " + sError;
        }
    }

    public void ListaDetalleCarga(string sCodigoIngreso, out string sMensaje, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensaje = "";

        objGeneral objGen = (objGeneral)Session["servidor"];
        objUsario objUse = (objUsario)Session["usuarios"];

        try
        {
            DataSet ds = (new clsNomina(objGen)).ListaRubrosDetalle(sCodigoIngreso,out sPv_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPv_Error.Length == 0)
                {
                    grdDetalleRubros.DataSource = ds.Tables[0];
                    grdDetalleRubros.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : DETALLE CARGA";
                    sMensaje = sPv_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : DETALLE CARGA";
                sMensaje = sError;
            }
        }
        catch (Exception ex)
        {
            sEtiqueta = "Exception : DETALLE CARGA";
            sMensaje = "" + ex + "<br> ERROR : " + sError;
        }
    }

    public void GeneraSecuencia(out string sNumeroSecuencia,out string sMensajeError, out string sEtiqueta)
    {
        sNumeroSecuencia = "";
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = ((new clsNomina((objGeneral)Session["servidor"])).CargarDatosSql("select seq_ing_rub_roles.nextval SECUENCIA from dual", out sError));
            if (sError.Length == 0)
            {
                sNumeroSecuencia = ds.Tables[0].Rows[0]["SECUENCIA"].ToString();
            }
            else
            {
                sEtiqueta = "ERROR : GENERAR SECUENCIA";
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

            sEtiqueta = "Exception : GENERAR SECUENCIA";
            sMensajeError = "Ha ocurrido un error al momento de generar la secuencia." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    public void GuardarArchivo(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        DataTable dt = null;

        string sNumeroSecuencia;

        try
        {
            csValidaciones.CargarArchivo(fuLoadArchivoExcel, "xlsx", Server.MapPath("~/xlsx"), out dt, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                GeneraSecuencia(out sNumeroSecuencia, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length != 0)
                {
                    return;
                }

                if (sNumeroSecuencia.Length == 0)
                {
                    sEtiqueta = "MENSAJE";
                    sMensajeError = "No se puede guardar debido a que no exite la secuencia...";
                    return;
                }

                if (lblCodigoTipoRol.Text.Length == 0)
                {
                    sEtiqueta = "MENSAJE";
                    sMensajeError = "Tiene que se seleccionar el tipo de  ROL...";
                    return;
                }

                if ((new clsNomina((objGeneral)Session["servidor"])).GuardarRubros(((objUsario)Session["usuarios"]).SCodigoEmp, lblCodigoTipoRol.Text, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina, sNumeroSecuencia, "INSERTAR", dt, out sPv_Error, out sError))
                {
                    if (sPv_Error.Length != 0)
                    {
                        sEtiqueta = "MENSAJE_BD : GUARDAR ARCHIVO";
                        sMensajeError = sPv_Error;
                    }
                }
                else
                {
                    sEtiqueta = "ERROR : GUARDAR ARCHIVO";
                    sMensajeError = sError;
                }
            }
            else
            {
                return;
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

            sEtiqueta = "Exception : GUARDAR ARCHIVO";
            sMensajeError = "Ha ocurrido un error al momento de guardar el la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    public void ListaCargasMasivas(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = ((new clsNomina((objGeneral)Session["servidor"])).ListaCargasRubros(((objUsario)Session["usuarios"]).SCodigoEmp,lblCodigoTipoRol.Text, lblFechaUltimoRol.Text, out sError));
            if (sError.Length == 0)
            {
                grdListaCargas.DataSource = ds.Tables[0];
                grdListaCargas.DataBind();
            }
            else
            {
                sEtiqueta = "ERROR : LISTA CARGAS MASIVAS";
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

            sEtiqueta = "Exception : LISTA CARGAS MASIVAS";
            sMensajeError = "Ha ocurrido un error al momento de listar las cargas masivas." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        try
        {
            string sMensajeError, sEtiqueta;

            DataTable dt = new DataTable("Detalle");

            dt.Columns.Add("C1");
            dt.Columns.Add("C2");
            dt.Columns.Add("C3");
            dt.Columns.Add("C4");
            dt.Columns.Add("C5");

            DataRow dw = dt.NewRow();

            dw["C1"] = "01/01/2019";
            dw["C2"] = "0";
            dw["C3"] = "0";
            dw["C4"] = "0";
            dw["C5"] = ".";

            dt.Rows.Add(dw);

            if ((new clsNomina((objGeneral)Session["servidor"])).GuardarRubros(((objUsario)Session["usuarios"]).SCodigoEmp, lblCodigoTipoRol.Text, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina, lblNumeroSecuencia.Text, "ELIMINAR", dt, out sPv_Error, out sError))
            {
                if (sPv_Error.Length == 0)
                {
                    OKMessageBox1.ShowMessage("La carga se eliminó exitosamente...");

                    ListaCargasMasivas(out sMensajeError, out sEtiqueta);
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

                    ListaDetalleCarga(lblNumeroSecuencia.Text, out sMensajeError, out sEtiqueta);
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
                else
                {
                  
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ELIMINAR CARGA", sPv_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ELIMINAR CARGA");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ELIMINAR CARGA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ELIMINAR CARGA");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR CARGA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR CARGA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnCargarArchivo_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        if (fuLoadArchivoExcel.HasFile)
        {
            GuardarArchivo(out sMensajeError, out sEtiqueta);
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
            else
            {
                OKMessageBox1.ShowMessage("La carga se realizo exitosamente...");

                ListaCargasMasivas(out sMensajeError, out sEtiqueta);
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
        }
        else
        {
            OKMessageBox1.ShowMessage("No se ha seleccionado ningun archivo...");
        }
    }

    protected void grdTipoRol_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            string sMensajeError, sEtiqueta;

            try
            {
                for (int i = 0; i < grdTipoRol.Rows.Count; i++)
                    grdTipoRol.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdTipoRol.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblCodigoTipoRol.Text = ((Label)grdTipoRol.Rows[rowNum].FindControl("lblTipoRolGRDTIPOROL")).Text;
                lblFechaUltimoRol.Text = ((Label)grdTipoRol.Rows[rowNum].FindControl("lblFechaGRDTIPOROL")).Text;

                ListaCargasMasivas(out sMensajeError, out sEtiqueta);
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
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR TIPO DE ROL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR TIPO DE ROL");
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

    protected void grdListaCargas_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            try
            {
                for (int i = 0; i < grdListaCargas.Rows.Count; i++)
                    grdListaCargas.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdListaCargas.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblNumeroSecuencia.Text = ((Label)grdListaCargas.Rows[rowNum].FindControl("lblCodigoIngresoGRDCAR")).Text;

                SINOMessageBox1.ShowMessage("¿Esta reguro de eliminar el registro?");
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR CARGA ELIMINA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR CARGA ELIMINA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "seleccionar")
        {
            try
            {
                string sMensajeError, sEtiqueta;

                for (int i = 0; i < grdListaCargas.Rows.Count; i++)
                    grdListaCargas.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdListaCargas.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                lblNumeroSecuencia.Text = ((Label)grdListaCargas.Rows[rowNum].FindControl("lblCodigoIngresoGRDCAR")).Text;

                ListaDetalleCarga(lblNumeroSecuencia.Text, out sMensajeError, out sEtiqueta);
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
            catch(Exception ex)
            {
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

               

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR CARGA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR CARGA");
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
}