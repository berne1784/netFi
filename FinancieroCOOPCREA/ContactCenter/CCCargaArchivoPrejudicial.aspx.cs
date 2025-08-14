using CapaDatosObjetos;
using CapaDeDatosCaja;
using CapaDeDatosContactCenter;
using CapaDeDatosTarjetasCredito;
using CapaDeValidacion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class ContactCenter_CCCargaArchivoPrejudicial : System.Web.UI.Page
{
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string mensajeError, etiqueta;

            listaCargasCab("CAB", "0", out mensajeError, out etiqueta);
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

    private void listaCargasCab(string tipoBusqueda, string codigoCarga, out string mensajeError, out string etiqueta)
    {
        string sPVError, sError;

        etiqueta = "";
        mensajeError = "";

        try
        {
            DataSet ds = (new clsContactCenter((objGeneral)Session["servidor"])).listaCargaUsuCob(tipoBusqueda, ((objUsario)Session["usuarios"]).SCodigoUser, codigoCarga, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    if (tipoBusqueda == "CAB")
                    {
                        grdCabLista.DataSource = ds.Tables[0];
                        grdCabLista.DataBind();

                        grdDetLista.DataSource = null;
                        grdDetLista.DataBind();
                    }

                    if (tipoBusqueda == "DET")
                    {
                        grdDetLista.DataSource = ds.Tables[0];
                        grdDetLista.DataBind();
                    }
                }
                else
                {
                    etiqueta = "MENSAJE_BD: LISTA CAB.";
                    mensajeError = sPVError;
                }
            }
            else
            {
                etiqueta = "ERROR: LISTA CAB.";
                mensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception LISTA CAB.: ";
            mensajeError = "" + ex;
        }
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("CCCargaArchivoPrejudicial.aspx");
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        string etiqueta, mensajeError, sPV_Error, sError, outCodigoCar;

        try
        {
            DataTable dt = null;
            clsValidacion CargaArchivo = new clsValidacion();
            CargaArchivo.CargarArchivo(fuArchvio, "xlsx", Server.MapPath("~/xlsx"), out dt, out mensajeError, out etiqueta);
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

            if ((new clsContactCenter((objGeneral)Session["servidor"])).guardarCargaUsuarioCob("GRABAR", txtObservaciones.Text, "N", ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                        ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                        ((objUsario)Session["usuarios"]).SNombreMaquina, lblCodigoCarga.Text.Length == 0 ? "0" : lblCodigoCarga.Text, dt,
                                                                        out outCodigoCar, out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    lblCodigoCarga.Text = outCodigoCar;
                    OKMessageBox1.ShowMessage("La Información se guardo exitosamente...");

                    listaCargasCab("CAB", "0", out mensajeError, out etiqueta);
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
                    OKMessageBox1.ShowMessage(sPV_Error, "MENSAJE BD : GUARDAR CARGA");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : GUARDAR CARGA");
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR CARGA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR CARGA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnAsignar_Click(object sender, EventArgs e)
    {
        string sPV_Error, sError, mensajeError, etiqueta;

        try
        {
            if (lblCodigoCarga.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que seleccionar un registro para la asignación.");
                return;
            }

            if ((new clsContactCenter((objGeneral)Session["servidor"])).asignacionUsuPrejudicial(lblCodigoCarga.Text, ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                        ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                        ((objUsario)Session["usuarios"]).SNombreMaquina, out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    OKMessageBox1.ShowMessage("La asignación se realizo exitosamente.");

                    listaCargasCab("CAB", "0", out mensajeError, out etiqueta);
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
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : ASIGNAR CARGA", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : ASIGNAR CARGA");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ASIGNAR CARGA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ASIGNAR CARGA");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ASIGNAR CARGA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ASIGNAR CARGA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }

        }
    }

    protected void grdCabLista_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        string mensajeError, etiqueta;

        if (e.CommandName == "seleccionar")
        {
            for (int i = 0; i < grdCabLista.Rows.Count; i++)
                grdCabLista.Rows[i].BackColor = System.Drawing.Color.White;

            int rowNum = int.Parse(e.CommandArgument.ToString());

            grdCabLista.Rows[rowNum].BackColor = System.Drawing.Color.Yellow;
            lblCodigoCarga.Text = ((Label)grdCabLista.Rows[rowNum].FindControl("lblCodigoCargaGRD")).Text;

            listaCargasCab("DET", lblCodigoCarga.Text, out mensajeError, out etiqueta);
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

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        string etiqueta, mensajeError, sPV_Error, sError, outCodigoCar;

        try
        {
            if (lblCodigoCarga.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que seleccionar un registro para eliminar");
                return;
            }

            DataTable dt = null;

            dt = new DataTable();

            dt.Columns.Add("C2");
            dt.Columns.Add("C5");

            DataRow dw = dt.NewRow();
            dw["C2"] = "-1";
            dw["C5"] = "-1";

            dt.Rows.Add(dw);

            if ((new clsContactCenter((objGeneral)Session["servidor"])).guardarCargaUsuarioCob("ELIMINAR", txtObservaciones.Text, "N", ((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                        ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                        ((objUsario)Session["usuarios"]).SNombreMaquina, lblCodigoCarga.Text.Length == 0 ? "0" : lblCodigoCarga.Text, dt,
                                                                        out outCodigoCar, out sPV_Error, out sError))
            {
                if (sPV_Error.Length == 0)
                {
                    lblCodigoCarga.Text = "";
                    OKMessageBox1.ShowMessage("La Información se elimino exitosamente...");

                    listaCargasCab("CAB", "0", out mensajeError, out etiqueta);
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
                    OKMessageBox1.ShowMessage(sPV_Error, "MENSAJE BD : ELIMINAR CARGA");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage(sError, "ERROR : ELIMINAR CARGA");
            }
        }
        catch (Exception ex)
        {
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
}