using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Diagnostics;
using CapaDatosObjetos;
using CapaDeDatosCaja;
using CapaDeValidacion;

public partial class Caja_BandejaExcepcionesPF : System.Web.UI.Page
{
    string sPV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "EXCEPCIONES_PLAZO_FIJO";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            DataSet ds;

            string sMensajeError, sEtiqueta;

            sListaPFExcepciones(out ds, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                grdExcepcionesPF.DataSource = ds.Tables[0];
                grdExcepcionesPF.DataBind();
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

    private void sListaPFExcepciones(out DataSet ds, out string sMensajeError, out string sEtiquetas)
    {
        ds = null;

        sEtiquetas = "";
        sMensajeError = "";
        try
        {
            ds = (new clsCaja((objGeneral)Session["servidor"])).BandejaExceptionPlazoFijo(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                                  ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                                  out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length != 0)
                {
                    sEtiquetas = "MENSAJE_BD : LISTA PF EXCEPCIONES";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiquetas = "ERROR : LISTA PF EXCEPCIONES";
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

            sEtiquetas = "Exception : LISTA PF EXCEPCIONES";
            sMensajeError = "Ha ocurrido un error al momento de cargar el listado de los certificados de Depósito Plazo Fijo..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea + "<br>" +
                            "Nombre del Archivo: " + fileName;
        }
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        try
        {
            string sMensajeError, sEtiqueta;
            DataSet ds;
            DataTable dtExcepPF = new DataTable("ExcepPF");

            dtExcepPF.Columns.Add("Pv_estado_autoriza");
            dtExcepPF.Columns.Add("Pn_codigo_plazo");
            dtExcepPF.Columns.Add("Pv_observac_autoriza");

            for (int i = 0; i < grdExcepcionesPF.Rows.Count; i++)
            {
                if (((DropDownList)grdExcepcionesPF.Rows[i].FindControl("cmbEstadoGRDPF")).SelectedValue != "X")
                {
                    DataRow drPF = dtExcepPF.NewRow();
                    drPF["Pv_estado_autoriza"] = ((DropDownList)grdExcepcionesPF.Rows[i].FindControl("cmbEstadoGRDPF")).Text;
                    drPF["Pn_codigo_plazo"] = ((Label)grdExcepcionesPF.Rows[i].FindControl("lblCodigoPlazoGRDPF")).Text;
                    drPF["Pv_observac_autoriza"] = ((TextBox)grdExcepcionesPF.Rows[i].FindControl("txtObservacionesAutorizaGRDPF")).Text;

                    dtExcepPF.Rows.Add(drPF);
                }
            }

            if (dtExcepPF.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No hay Certificados de Plazo Fijo que procesar...");
                return;
            }

            if ((new clsCaja((objGeneral)Session["servidor"])).GrabarExceptionPF(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                 ((objUsario)Session["usuarios"]).SCodigoUser, "SISTEMA", dtExcepPF,
                                                                                 out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Se Grabo Correctamente");

                    sListaPFExcepciones(out ds, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length == 0)
                    {
                        grdExcepcionesPF.DataSource = ds.Tables[0];
                        grdExcepcionesPF.DataBind();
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
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR DATOS", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR DATOS");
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
          
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR DATOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR DATOS");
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


            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR DATOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void grdExcepcionesPF_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "ver_pdf")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                IframeDOCUPDF.Attributes["src"] = "PopupPlazoFijoPDF.aspx?CODIGO_OPCION=C5_F_CAJ04_CD" +
                                                                     "&CODIGO_SUBOPCION=CERTIFICADO_PLAZO_FIJO" +
                                                                     "&CODIGO_GRUPO=19" +
                                                                     "&CODIGO_DOCUMENTO=129" +
                                                                     "&NOMBRE_SOCIO=" + ((Label)grdExcepcionesPF.Rows[rowNum].FindControl("lblSocioGRDPF")).Text + 
                                                                     "&CODIGO_SOCIO=" + ((Label)grdExcepcionesPF.Rows[rowNum].FindControl("lblCodigoSocioGRDPF")).Text +
                                                                     "&NUMERO_OPERACION=" + ((Label)grdExcepcionesPF.Rows[rowNum].FindControl("lblCodigoPlazoGRDPF")).Text +
                                                                     "&NUMERO_IMAGEN=1"+
                                                                     "&CODIGO_ADCIONAL=0"; 
                ModalPopupExtender_DOCUPDF.Show();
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

                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VISUALIZAR JUSTIFICATIVO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VISUALIZAR JUSTIFICATIVO");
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