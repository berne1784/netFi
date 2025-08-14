using CapaDatosObjetos;
using CapaDeDatosSuministros;
using iTextSharp.text.pdf.codec.wmf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatosContabilidad;
using System.Data;
using System.Data.SqlClient;
using CapaDeValidacion;

public partial class Contabilidad_ContaGeneracionMasivaComprobantes : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "Q_GENERA_MASIVA_COMPROB";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string mensajeError, etiqueta;

            txtFecha.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

            TabContainer1.ActiveTabIndex = 0;

            tipoDocumentos(out mensajeError, out etiqueta);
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

                }
            }

            rblTipoBusqueda_SelectedIndexChanged(null, null);
        }
    }

    private void tipoDocumentos(out string mensajeError, out string etiqueta)
    {
        string sError;

        etiqueta = "";
        mensajeError = "";

        try
        {
            DataSet dt = (new clsTipoDocumento((objGeneral)Session["servidor"])).CargarDatos(((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                        ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge,
                                                                                        "1", "", "", out sError);
            if (sError.Length == 0)
            {
                cmbTipoDoc.DataValueField = "tip_doc_codigo";
                cmbTipoDoc.DataTextField = "tip_doc_descripcion";
                cmbTipoDoc.DataSource = dt.Tables[0];
                cmbTipoDoc.DataBind();
                cmbTipoDoc_SelectedIndexChanged(null, null);
            }
            else
            {
                etiqueta = "ERROR : DATOS TIPO DOCUMENTO";
                mensajeError = sError;
            }
        }
        catch (Exception ex)
        {

            etiqueta = "Exception : DATOS TIPO DOCUMENTO";
            mensajeError = "" + ex;
        }
    }

    private void busquedaMasiva(string tipoBusqueda, string codigoContaMasiva, out string mensajeError, out string etiqueta)
    {
        string sPV_Error, sError;

        etiqueta = "";
        mensajeError = "";

        try
        {
            DataSet ds = (new clsContabilizacionMasiva((objGeneral)Session["servidor"])).buquedaCargaMasiva(tipoBusqueda, codigoContaMasiva, TxtFechaInicial.Text, txtFechaFinal.Text, rblTipoBusqueda.SelectedValue, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    if(tipoBusqueda=="CAB")
                    {
                        grdCargas.DataSource = ds.Tables[0];
                        grdCargas.DataBind();
                    }

                    if (tipoBusqueda == "DET")
                    {
                        grdDetalle.DataSource = ds.Tables[0];
                        grdDetalle.DataBind();
                    }
                }
                else
                {
                    etiqueta = "MENSAJE_BD : BUSQUEDA";
                    mensajeError = sError;
                }
            }
            else
            {
                etiqueta = "ERROR : BUSQUEDA";
                mensajeError = sError;
            }
        }
        catch (Exception ex)
        {

            etiqueta = "Exception : BUSQUEDA";
            mensajeError = "" + ex;
        }
    }

    private void generaComprobantes(string codigoCarga, out string mensajeError, out string etiqueta)
    {
        string sPVError, sError;

        etiqueta = "";
        mensajeError = "";

        try
        {
            if ((new clsContabilizacionMasiva((objGeneral)Session["servidor"])).generaContaMasiva(codigoCarga, ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoPer, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodAge,
                                                                                                  ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SNombreMaquina, out sPVError, out sError))
            {
                if (sPVError.Length != 0)
                {
                    etiqueta = "MENSAJE_BD: GENERAR";
                    mensajeError = sPVError;
                }
            }
            else
            {
                etiqueta = "ERROR: GENERAR";
                mensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception: GENERAR";
            mensajeError = "" + ex;
        }
    }
    protected void cmbTipoDoc_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtTipoDoc.Text = cmbTipoDoc.SelectedValue;
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("ContaGeneracionMasivaComprobantes.aspx");
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        DataTable dt = new DataTable();
        DataTable dtCta = new DataTable();

        string outCodigoContaMasiva, sPVError, sError, mensajeError, etiqueta, debCred = "", valDC = "";

        try
        {
            clsValidacion CargaArchivo = new clsValidacion();
            CargaArchivo.CargarArchivo(fulArchivo, "xlsx", Server.MapPath("~/xlsx"), out dt, out mensajeError, out etiqueta);
            if (mensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(mensajeError, etiqueta);
                return;
            }

            if (dt.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No existe el detalle, por favor cargar el archivo.");
                return;
            }

            if (cmbTipoDoc.SelectedValue.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el tipo de documento.");
                return;
            }

            CargaArchivo.ValidaFecha("1", txtFecha.Text, "", out mensajeError);
            if (mensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(mensajeError, "VALIDA FECHA");
                return;
            }

            if (txtConcepto.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar el concepto.");
                return;
            }

            dtCta.Columns.Add("C1");
            dtCta.Columns.Add("C2");
            dtCta.Columns.Add("C3");
            dtCta.Columns.Add("C4");
            dtCta.Columns.Add("C5");

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                debCred = "";
                valDC = "";

                if (dt.Rows[i]["C4"].ToString().Length > 0)
                {
                    if (Convert.ToDecimal(dt.Rows[i]["C4"].ToString()) > 0)
                    {
                        valDC = dt.Rows[i]["C4"].ToString();
                        debCred = "D";
                    }
                }

                if (dt.Rows[i]["C5"].ToString().Length > 0)
                {
                    if (Convert.ToDecimal(dt.Rows[i]["C5"].ToString()) > 0)
                    {
                        valDC = dt.Rows[i]["C5"].ToString();
                        debCred = "C";
                    }
                }


                if (debCred == "" || valDC=="")
                {
                    OKMessageBox1.ShowMessage("No se puede definir si es débito o crédito, por favor revise la información. REG: " + i + 1);
                    return;
                }

                DataRow dw = dtCta.NewRow();

                dw["C1"] = dt.Rows[i]["C1"].ToString();
                dw["C2"] = dt.Rows[i]["C2"].ToString();
                dw["C3"] = dt.Rows[i]["C3"].ToString();
                dw["C4"] = debCred;
                dw["C5"] = valDC;

                dtCta.Rows.Add(dw);
            }

            if (dtCta.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No existe información, por favor verifique el archivo.");
                return;
            }

            if ((new clsContabilizacionMasiva((objGeneral)Session["servidor"])).guardarContaMasiva("GRABAR", cmbTipoDoc.SelectedValue, txtFecha.Text, txtConcepto.Text, "N", ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                  ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                                  ((objUsario)Session["usuarios"]).SNombreMaquina, lblCodigoCarga.Text.Length == 0 ? "-1" : lblCodigoCarga.Text,
                                                                                                  dtCta, out outCodigoContaMasiva, out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    lblCodigoCarga.Text = outCodigoContaMasiva;
                    OKMessageBox1.ShowMessage("La carga se realizo exitosamente.");

                    busquedaMasiva("CAB", "-1", out mensajeError, out etiqueta);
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

                        }
                    }

                    busquedaMasiva("DET", outCodigoContaMasiva, out mensajeError, out etiqueta);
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

                        }
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: GUARDAR", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: GUARDAR");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: GUARDAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: GUARDAR");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: GUARDAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: GUARDAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdCargas_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string mensajeError, etiqueta, codigoCarga;

        if (e.CommandName == "detalle")
        {
            try
            {
                for (int i = 0; i < grdCargas.Rows.Count; i++)
                    grdCargas.Rows[i].BackColor = System.Drawing.Color.White;

                int rowNum = int.Parse(e.CommandArgument.ToString());

                grdCargas.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

                busquedaMasiva("DET", ((Label)grdCargas.Rows[rowNum].FindControl("lblCodigoCargaGRD")).Text, out mensajeError, out etiqueta);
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
                    }
                }
            }
            catch (Exception ex)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: SELECCIONAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: SELECCIONAR");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
        }

        if (e.CommandName == "generar")
        {
            for (int i = 0; i < grdCargas.Rows.Count; i++)
                grdCargas.Rows[i].BackColor = System.Drawing.Color.White;

            int rowNum = int.Parse(e.CommandArgument.ToString());

            grdCargas.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;

            codigoCarga = ((Label)grdCargas.Rows[rowNum].FindControl("lblCodigoCargaGRD")).Text;

            generaComprobantes(codigoCarga, out mensajeError, out etiqueta);
            if (mensajeError.Length == 0)
            {
                OKMessageBox1.ShowMessage("La generacion se realizo exitosamente.");

                busquedaMasiva("CAB", codigoCarga, out mensajeError, out etiqueta);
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
                    }
                }

                busquedaMasiva("DET", codigoCarga, out mensajeError, out etiqueta);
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
                    }
                }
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
                }
            }
        }

        if (e.CommandName == "eliminar")
        {
            string sPVError = "", outCodigoContaMasiva = "", sError = "";

            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                codigoCarga = ((Label)grdCargas.Rows[rowNum].FindControl("lblCodigoCargaGRD")).Text;

                if ((new clsContabilizacionMasiva((objGeneral)Session["servidor"])).guardarContaMasiva("ELIMINAR", cmbTipoDoc.SelectedValue, txtFecha.Text, txtConcepto.Text, "E", ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                  ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                                  ((objUsario)Session["usuarios"]).SNombreMaquina, codigoCarga,
                                                                                                  null, out outCodigoContaMasiva, out sPVError, out sError))
                {
                    if (sPVError.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("La carga se elimino exitosamente.");

                        busquedaMasiva("CAB", "-1", out mensajeError, out etiqueta);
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

                            }
                        }
                    }
                    else
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: ELIMINAR", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD: ELIMINAR");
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: ELIMINAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: ELIMINAR");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: ELIMINAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception: ELIMINAR");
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

    protected void btnContabilizar_Click(object sender, EventArgs e)
    {
        string mensajeError, etiqueta;

        if (lblCodigoCarga.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("No existe el codigo de la carga, por favor verifique la información.");
            return;
        }

        generaComprobantes(lblCodigoCarga.Text, out mensajeError, out etiqueta);
        if (mensajeError.Length == 0)
        {
            OKMessageBox1.ShowMessage("La generacion se realizo exitosamente.");

            busquedaMasiva("DET", lblCodigoCarga.Text, out mensajeError, out etiqueta);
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
                }
            }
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
            }
        }
    }

    protected void rblTipoBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {
        string mensajeError, etiqueta;

        TxtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

        busquedaMasiva("CAB", "-1", out mensajeError, out etiqueta);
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
            }
        }
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        string mensajeError, etiqueta;

        busquedaMasiva("CAB", "-1", out mensajeError, out etiqueta);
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
            }
        }
    }

    protected void lnkBtnDescargarFormato_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/FormatosCarga/PLANTILLA CARGA MASIVA COMPROBANTE CONTABLE.xlsx");
    }
}