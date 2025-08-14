using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Diagnostics;
using CapaDeValidacion;
using CapaDatosObjetos;
using CapaDeDatosLiquidacionCuentas;

public partial class LiquidacionCuentas_LiqCueCargaMasivaCuentas : System.Web.UI.Page
{
    string sPVError, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "LC_CARGA_CTA_APROB";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            CargarDatosCab(out sMensajeError, out sEtiqueta);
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

    private void CargarDatosCab(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = ((new clsLiquidarCuentas(objGen)).DatosCabeceraLiqCuen(((objUsario)Session["usuarios"]).SCodigoEmp,out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdCargasPendientesCab.DataSource = ds.Tables[0];
                    grdCargasPendientesCab.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : DATOS CABECERA";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : DATOS CABECERA";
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

            sEtiqueta = "Exception : DATOS CABECERA";
            sMensajeError = "Ha ocurrido un error al momento cargar los datos..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void CargarDatosDet(string sNroActa, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = ((new clsLiquidarCuentas(objGen)).DatosDetalleLiqCuen(((objUsario)Session["usuarios"]).SCodigoEmp,sNroActa, out sPVError, out sError));
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdCargasPendientesDet.DataSource = ds.Tables[0];
                    grdCargasPendientesDet.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : DATOS DETALLE";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : DATOS DETALLE";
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

            sEtiqueta = "Exception : DATOS DETALLE";
            sMensajeError = "Ha ocurrido un error al momento cargar los datos..." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    protected void btnCargar_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;
        DataTable dt, dtRF=null,dtRV = null;

        try
        {
            string ruta = Server.MapPath("~/xlsx");

            (new clsValidacion()).CargarArchivo(FileUpload1, "xlsx", ruta, out dt, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                if (dt.Rows.Count == 0)
                {
                    OKMessageBox1.ShowMessage("No existe registros. Por favor revise el archivo.");
                    return;
                }

                //DataRow [] drRF = dt.Select("C4 = 'RF'");//--en caso de fallecimiento
                //if (drRF.Length != 0 )
                //{
                //    dtRF = drRF.CopyToDataTable();

                //    if ((new clsLiquidarCuentas((objGeneral)Session["servidor"])).GuardarCuentasRF(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, dtRF, out sPVError, out sError))
                //    {
                //        if (sPVError.Length != 0)
                //        {
                //            OKMessageBox1.ShowMessage(sPVError, "MENSAJE_BD RF: CARGAR DATOS");
                //            return;
                //        }
                //        else
                //        {
                //            CargarDatosCab(out sMensajeError, out sEtiqueta);
                //            if (sMensajeError.Length != 0)
                //            {
                //                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                //                return;
                //            }
                //        }
                //    }
                //    else
                //    {
                //        OKMessageBox1.ShowMessage(sError, "ERROR RF: CARGAR DATOS");
                //        return;
                //    }
                //}

                //DataRow[] drRV = dt.Select("C4 = 'RV'");
                //    if (drRV.Length != 0)
                //        dtRV = drRV.CopyToDataTable();

                //if (dtRV.Rows.Count == 0 || dtRV ==null)
                //{
                //    OKMessageBox1.ShowMessage("La información se guardó exitosamente.1");

                //    CargarDatosCab(out sMensajeError, out sEtiqueta);
                //    if (sMensajeError.Length != 0)
                //    {
                //        OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                //        return;
                //    }
                //    return;
                //}

                //if ((new clsLiquidarCuentas((objGeneral)Session["servidor"])).GuardarCuentasRV(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, dtRV, out sPVError, out sError))
                //{
                //    if (sPVError.Length == 0)
                //    {
                //        OKMessageBox1.ShowMessage("La información se guardó exitosamente.2");

                //        CargarDatosCab(out sMensajeError, out sEtiqueta);
                //        if (sMensajeError.Length != 0)
                //        {
                //            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                //            return;
                //        }
                //    }
                //    else
                //    {
                //        OKMessageBox1.ShowMessage(sPVError, "MENSAJE_BD RV: CARGAR DATOS");

                //    }
                //}
                //else
                //{
                //    OKMessageBox1.ShowMessage(sError, "ERROR RV: CARGAR DATOS");
                //}

                if ((new clsLiquidarCuentas((objGeneral)Session["servidor"])).GuardarCuentasRF(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, dt, out sPVError, out sError))
                {
                    if (sPVError.Length != 0)
                    {
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD RF: CARGAR DATOS", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD RF: CARGAR DATOS");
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
                        CargarDatosCab(out sMensajeError, out sEtiqueta);
                        if (sMensajeError.Length != 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                            return;
                        }
                    }
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR RF: CARGAR DATOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR RF: CARGAR DATOS");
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
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
        

    }

    protected void grdCargasPendientesCab_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "seleccionar")
        {
            try
            {
                string sMensajeError, sEtiqueta;

                for (int i = 0; i < grdCargasPendientesCab.Rows.Count; i++)
                    grdCargasPendientesCab.Rows[i].BackColor = System.Drawing.Color.White;

                int sNUMROW = int.Parse(e.CommandArgument.ToString());

                grdCargasPendientesCab.Rows[sNUMROW].BackColor = System.Drawing.Color.Yellow;

                CargarDatosDet(((Label)grdCargasPendientesCab.Rows[sNUMROW].FindControl("lblNroActConcejoGRDPENCAB")).Text, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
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

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR REGISTRO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR REGISTRO");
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