using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDatosObjetos;
using CapaDeDatosCaja;
using System.Diagnostics;
using CapaDeValidacion;

public partial class Caja_CajaResumenTransaDiarias : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "CAJA_RESUMEN_TRANSA_DIARIAS";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        OKMessageBox2.OkButtonPressed += new UserControls_OKMessageBox.OkButtonPressedHandler(omb_OkButtonPressed);

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            if (((objUsario)Session["usuarios"]).SCodigoRol.Trim() != "ASIS_OPE"  &&
                ((objUsario)Session["usuarios"]).SCodigoRol.Trim() != "SUP_OPERA" &&
                ((objUsario)Session["usuarios"]).SCodigoRol.Trim() != "JEF_AGEN"  &&
                ((objUsario)Session["usuarios"]).SCodigoRol.Trim() != "SUP_VENT")
            {
                OKMessageBox2.ShowMessage("Estimado usuario no tiene permisos para esta opción." + ((objUsario)Session["usuarios"]).SCodigoRol);
                return;
            }

            rblTipoBusqueda_SelectedIndexChanged(null, null);
        }
    }

    void omb_OkButtonPressed(object sender, EventArgs args)
    {
        Response.Redirect("~/Default2.aspx");
    }

    private void ListaUsuarioTransacciones(out string sMensajeError, out string sEtiqueta)
    {
        sMensajeError = "";
        sEtiqueta = "";
        string PV_Error;
        try
        {
            DataSet ds = (new clsCaja((objGeneral)Session["servidor"])).ListaUsuariosAperturaCaja(rblTipoBusqueda.SelectedValue,txtFiltro.Text,((objUsario)Session["usuarios"]).SCodSuc,((objUsario)Session["usuarios"]).SCodigoRol,out PV_Error,out sError);
            if (sError.Length == 0)
            {
                if (PV_Error.Length == 0)
                {
                    grdUsuarioAperturaCaja.DataSource = ds.Tables[0];
                    grdUsuarioAperturaCaja.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : USUARIOS TRANSACCIONES";
                    sMensajeError = PV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : USUARIOS TRANSACCIONES";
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

            sEtiqueta = "Exception : USUARIOS TRANSACCIONES";
            sMensajeError = "Ha ocurrido un error al momento de obtener la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void ListaTransaccionesUsuarios(string sCodigoUsuario, string sCodigoProducto, out string sMensajeError, out string sEtiqueta)
    {
        sMensajeError = "";
        sEtiqueta = "";
        string PV_Error;
        try
        {
            DataSet ds = (new clsCaja((objGeneral)Session["servidor"])).ListaTransaccionesUsuario(sCodigoUsuario,sCodigoProducto, ((objUsario)Session["usuarios"]).SCodigoEmp, out PV_Error, out sError);
            if (sError.Length == 0)
            {
                if (PV_Error.Length == 0)
                {
                    grdTransacciones.DataSource = ds.Tables[0];
                    grdTransacciones.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : TRANSACCIONES";
                    sMensajeError = PV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR : TRANSACCIONES";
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

            sEtiqueta = "Exception : TRANSACCIONES";
            sMensajeError = "Ha ocurrido un error al momento de obtener la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void GuardarReverso(string sTipoTransaccion, string sCodigoSucursalTRX, string sCodigoAgenciaTRX, string sCodigoProductoTN, 
                                string sCodigoTransaccionTN, string sCodigoConceptoTN, string sNumeroCuenta, string sIdentificacion, string sNumeroComprobante,
                                string sValorEfectivo, string sValorCheque, string sObservaciones, string sCodigoUsuarioTRX, string CedulaPersonaRealizaTransa,
                                string sNombrePersonaRealizaTransa, DataTable dtDinero, DataTable dtSeries, string sValorTransaCodDesglose,



                                string sCodigoProductoOrigen, string sCodigoTransaccionOrigen, string sCodigoConceptoOrigen, string sNumeroCuentaOrigen,
                                string sCodigoProductoDestino, string sCodigoTransaccionDestino, string sCodigoConceptoDestino, string sNumeroCuentaDestino,
                                string sIdentificacionOrigen, string sIdentificacionDestino, string sNumeroComprobanteTranfer, string sValorTransfer,


                                string sCodigoMovimiento, string sObservacionesRev,
                                
                                out string sMensajeError, out string sEtiqueta)
    {
        string sDevFechaTN, sDevConcepTN, sDevNumeTransaccionTN, sOutNumeroTRXORI, sOutNUmeroTRXDES, sPVError;

        sEtiqueta = "";
        sMensajeError = "";
        

        try
        {
            if ((new clsCaja((objGeneral)Session["servidor"])).GuardarReversosTN(sTipoTransaccion, ((objUsario)Session["usuarios"]).SCodigoEmp, "1", "1", sCodigoSucursalTRX,
                                                                                 sCodigoAgenciaTRX, sCodigoProductoTN, sCodigoTransaccionTN, sCodigoConceptoTN,
                                                                                 "",  sNumeroCuenta, sIdentificacion, sNumeroComprobante,
                                                                                 sValorEfectivo, sValorCheque, sObservaciones, ((objUsario)Session["usuarios"]).SNombreMaquina, sCodigoUsuarioTRX,
                                                                                 CedulaPersonaRealizaTransa, sNombrePersonaRealizaTransa, "",
                                                                                 dtDinero, dtSeries, sValorTransaCodDesglose,
                                                                                 out sDevFechaTN, out sDevConcepTN, out sDevNumeTransaccionTN,

                                                                                //---DATOS TRANSFERENCIA
                                                                                sCodigoProductoOrigen, sCodigoTransaccionOrigen, sCodigoConceptoOrigen, sNumeroCuentaOrigen,
                                                                                sCodigoProductoDestino, sCodigoTransaccionDestino, sCodigoConceptoDestino, sNumeroCuentaDestino,
                                                                                sIdentificacionOrigen, sIdentificacionDestino, sNumeroComprobanteTranfer, sValorTransfer,
                                                                                out sOutNumeroTRXORI, out sOutNUmeroTRXDES,
                                                                               
                                                                                //--DATOS REVERSO
                                                                                sCodigoMovimiento, ((objUsario)Session["usuarios"]).SCodAge, ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoUser, sObservacionesRev,
                                                                                out sPVError, out sError))
            {
                if (sPVError.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : REALIZAR REVERSO";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : REALIZAR REVERSO";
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

            sEtiqueta = "Exception : REALIZAR REVERSO";
            sMensajeError = "Ha ocurrido un error al momento de procesar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    protected void grdUsuarioAperturaCaja_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "TRANSA")
        {
            string sMensajeError, sEtiqueta;

            try
            {
                for (int i = 0; i < grdUsuarioAperturaCaja.Rows.Count; i++)
                    grdUsuarioAperturaCaja.Rows[i].BackColor = System.Drawing.Color.White;

                int sNUMROW = int.Parse(e.CommandArgument.ToString());

                grdUsuarioAperturaCaja.Rows[sNUMROW].BackColor = System.Drawing.Color.Yellow;

                lblCodigoUsuario.Text = ((Label)grdUsuarioAperturaCaja.Rows[sNUMROW].FindControl("lblCodigoUsuarioGRDUSUAPCA")).Text;
                lblNombreUsuario.Text = ((Label)grdUsuarioAperturaCaja.Rows[sNUMROW].FindControl("lblNombreUsuarioGRDUSUAPCA")).Text;

                ListaTransaccionesUsuarios(((Label)grdUsuarioAperturaCaja.Rows[sNUMROW].FindControl("lblCodigoUsuarioGRDUSUAPCA")).Text, "1", out sMensajeError, out sEtiqueta);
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
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

             
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : TRANSACCIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : TRANSACCIONES");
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

    protected void grdTransacciones_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "REV")
        {
            try
            {
                string sTipoTransaccion = "", sCodigoSucursalTRX, sCodigoAgenciaTRX, sCodigoProductoTN, sCodigoTransaccionTN = "", sCodigoConceptoTN = "",
                       sNumeroCuenta, sIdentificacion, sNumeroComprobante, sValorEfectivo, sValorCheque, sObservaciones, sCodigoUsuarioTRX,
                       CedulaPersonaRealizaTransa, sNombrePersonaRealizaTransa, sCodigoProductoOrigen ="", sCodigoTransaccionOrigen ="",
                       sCodigoConceptoOrigen ="", sNumeroCuentaOrigen="", sCodigoProductoDestino="", sCodigoTransaccionDestino="", sCodigoConceptoDestino="", sNumeroCuentaDestino="",
                       sIdentificacionOrigen ="", sIdentificacionDestino="", sNumeroComprobanteTranfer="", sValorTransfer="",
                       sCodigoMovimiento, sObservacionesRev, sMensajeError = "", sEtiqueta = "";

                for (int i = 0; i < grdTransacciones.Rows.Count; i++)
                    grdTransacciones.Rows[i].BackColor = System.Drawing.Color.White;

                int sNUMROW = int.Parse(e.CommandArgument.ToString());

                grdTransacciones.Rows[sNUMROW].BackColor = System.Drawing.Color.Yellow;

                if (((Label)grdTransacciones.Rows[sNUMROW].FindControl("lblTransferenciaGRDTRX")).Text == "1")
                    sTipoTransaccion = "T";
                else
                    sTipoTransaccion = "D";

                sCodigoSucursalTRX = ((Label)grdTransacciones.Rows[sNUMROW].FindControl("lblCodigoSucursalGRDTRX")).Text;
                sCodigoAgenciaTRX = ((Label)grdTransacciones.Rows[sNUMROW].FindControl("lblCodigoAgenciaGRDTRX")).Text;
                sCodigoProductoTN = ((Label)grdTransacciones.Rows[sNUMROW].FindControl("lblCodigoProductoGRDTRX")).Text;

                //--NOTA: VERIFICAR SI EN PRODUCCION CON LOS MISMOS CODIGOS
                if (((Label)grdTransacciones.Rows[sNUMROW].FindControl("lblDescripcionTransaccionGRDTRX")).Text == "DEPOSITOS")
                {
                    sCodigoTransaccionTN = "4";
                    sCodigoConceptoTN = "14";
                }

                if (((Label)grdTransacciones.Rows[sNUMROW].FindControl("lblDescripcionTransaccionGRDTRX")).Text == "RETIROS")
                {
                    sCodigoTransaccionTN = "3";
                    sCodigoConceptoTN = "13";
                }
                //--

                sNumeroCuenta = ((Label)grdTransacciones.Rows[sNUMROW].FindControl("lblNumeroCuentaGRDTRX")).Text;
                sIdentificacion = ((Label)grdTransacciones.Rows[sNUMROW].FindControl("lblNumeroIDSocioGRDTRX")).Text;
                sNumeroComprobante = "REV" + ((Label)grdTransacciones.Rows[sNUMROW].FindControl("lblNumeroCuentaGRDTRX")).Text;
                sValorEfectivo = ((Label)grdTransacciones.Rows[sNUMROW].FindControl("lblTotalEfectivoGRDTRX")).Text;
                sValorCheque = ((Label)grdTransacciones.Rows[sNUMROW].FindControl("lblTotalChequesGRDTRX")).Text;
                sObservaciones = "Reverso de Transación: Nro.Transa. origen - " + ((Label)grdTransacciones.Rows[sNUMROW].FindControl("lblCodigoMovimientoGRDTRX")).Text +
                                 " - Usuario realiza reverso: " + ((objUsario)Session["usuarios"]).SCodigoUser + " " + ((objUsario)Session["usuarios"]).SNomApe +
                                 " - Sucursal realiza reverso:" + ((objUsario)Session["usuarios"]).SCodSuc;
                sCodigoUsuarioTRX = ((Label)grdTransacciones.Rows[sNUMROW].FindControl("lblCodigoUsuariosGRDTRX")).Text;
                CedulaPersonaRealizaTransa = ((Label)grdTransacciones.Rows[sNUMROW].FindControl("lblCedulaUsuariosGRDTRX")).Text;
                sNombrePersonaRealizaTransa = ((objUsario)Session["usuarios"]).SNomApe;

                //--TRANSFERENCIAS
                if (((Label)grdTransacciones.Rows[sNUMROW].FindControl("lblTransferenciaGRDTRX")).Text == "1")
                {
                    sCodigoProductoOrigen = ((Label)grdTransacciones.Rows[sNUMROW].FindControl("lblCodigoProductoGRDTRX")).Text;
                    sCodigoTransaccionOrigen = "3";
                    sCodigoConceptoOrigen = "108";
                    sNumeroCuentaOrigen = ((Label)grdTransacciones.Rows[sNUMROW].FindControl("lblNumeroCuentaGRDTRX")).Text;

                    sCodigoProductoDestino = "1";
                    sCodigoTransaccionDestino = "4";
                    sCodigoConceptoDestino = "135";
                    sNumeroCuentaDestino = ((Label)grdTransacciones.Rows[sNUMROW].FindControl("lblCuentaDestinoGRDTRX")).Text;

                    sIdentificacionOrigen = ((Label)grdTransacciones.Rows[sNUMROW].FindControl("lblNumeroIDSocioGRDTRX")).Text;
                    sIdentificacionDestino = ((Label)grdTransacciones.Rows[sNUMROW].FindControl("lblNumeroIdSocioDestinoGRDTRX")).Text;
                    sNumeroComprobanteTranfer = "REVT" + ((Label)grdTransacciones.Rows[sNUMROW].FindControl("lblNumeroCuentaGRDTRX")).Text;
                    sValorTransfer = ((Label)grdTransacciones.Rows[sNUMROW].FindControl("lblTotalEfectivoGRDTRX")).Text; ;
                }

                sCodigoMovimiento = ((Label)grdTransacciones.Rows[sNUMROW].FindControl("lblCodigoMovimientoGRDTRX")).Text;
                sObservacionesRev = ((TextBox)grdTransacciones.Rows[sNUMROW].FindControl("txtObservacionesGRDTRX")).Text;

                if (sObservacionesRev.Length < 5)
                {
                    OKMessageBox1.ShowMessage("Tiene que ingresar la observaciones.");
                    return;
                }

                GuardarReverso(sTipoTransaccion, sCodigoSucursalTRX, sCodigoAgenciaTRX, sCodigoProductoTN,
                               sCodigoTransaccionTN, sCodigoConceptoTN, sNumeroCuenta, sIdentificacion, sNumeroComprobante,
                               sValorEfectivo, sValorCheque, sObservaciones, sCodigoUsuarioTRX, CedulaPersonaRealizaTransa,
                               sNombrePersonaRealizaTransa, null, null, "0",


                               sCodigoProductoOrigen, sCodigoTransaccionOrigen, sCodigoConceptoOrigen, sNumeroCuentaOrigen,
                               sCodigoProductoDestino, sCodigoTransaccionDestino, sCodigoConceptoDestino, sNumeroCuentaDestino,
                               sIdentificacionOrigen, sIdentificacionDestino, sNumeroComprobanteTranfer, sValorTransfer,


                               sCodigoMovimiento, sObservacionesRev,

                                out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length == 0)
                {
                    OKMessageBox1.ShowMessage("El reverso se realizo exitosamente.");

                    ListaTransaccionesUsuarios(lblCodigoUsuario.Text, "1", out sMensajeError, out sEtiqueta);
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

            

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : REVSERSO TRANSACCIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : REVERSO TRANSACCIONES");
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

    protected void rblTipoBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblEtiquetaFiltro.Text = "";

        if (rblTipoBusqueda.SelectedValue == "NOM")
            lblEtiquetaFiltro.Text = "Nombre: ";
        else
            lblEtiquetaFiltro.Text = "Cédula: ";
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta;

        ListaUsuarioTransacciones(out sMensajeError, out sEtiqueta);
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