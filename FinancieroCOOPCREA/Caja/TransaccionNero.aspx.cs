using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatos;
using CapaDeDatosCaja;
using CapaDatosObjetos;
using System.Diagnostics;
using CapaDeValidacion;

public partial class Caja_TransaccionNero : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "C_TRANS_PROYEC_NERO";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");
        if (!IsPostBack)
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            CargaDatos();

        }
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
    }

    protected void grdBusquedaTransacciones_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());
                lblmovimientoselec.Text = grdBusquedaTransacciones.Rows[rowNum].Cells[1].Text;

                SINOMessageBox1.ShowMessage("Esta segúro de Eliminar el Movimiento Nro." + lblmovimientoselec.Text );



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

                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELMINAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELMINAR");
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

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
       
        if (txtnumtransaccion.Text.Trim().Length == 0)
        {
            OKMessageBox1.ShowMessage("Debe ingresar el numero de transacción");
            return;
        }
        if (txtmontotransaccion.Text.Trim().Length == 0)
        {
            OKMessageBox1.ShowMessage("Debe ingresar el monto de transacción");
            return;
        }
        string sPVError;
        if ((new clsTransaccionNero((objGeneral)Session["servidor"])).GrabarTransaccionNero(((objUsario)Session["usuarios"]).SCodigoEmp, "1", ((objUsario)Session["usuarios"]).SCodSuc,
                                                                                           ((objUsario)Session["usuarios"]).SCodigoUser, Convert.ToDecimal(txtnumtransaccion.Text), Convert.ToDecimal(txtmontotransaccion.Text), "Recaudación Proyecto Nero",
                                                                                           ((objUsario)Session["usuarios"]).SNombreMaquina, "GRABAR", "0",
                                                                                             out sPVError, out sError))
        {
            if (sPVError.Trim().Length > 0)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GRABAR TRANSACCIONES NERO", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GRABAR TRANSACCIONES NERO");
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
                OKMessageBox1.ShowMessage("" + "Grabo Exitosamente");
                CargaDatos();
                txtmontotransaccion.Text = "";
                txtnumtransaccion.Text = "";
            }
        }
        else
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GRABAR TRANSACCIONES NERO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GRABAR TRANSACCIONES NERO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("TransaccionNero.aspx");
    }

    void CargaDatos()
    {

        DataSet dt = (new clsTransaccionNero((objGeneral)Session["servidor"])).seleccionaTransaccioinNero(((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoUser, out sError);

        grdBusquedaTransacciones.DataSource = dt.Tables[0];
        grdBusquedaTransacciones.DataBind();
    }
    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {//COMPROBANTE

        string  sPVError;
        if ((new clsTransaccionNero((objGeneral)Session["servidor"])).GrabarTransaccionNero(((objUsario)Session["usuarios"]).SCodigoEmp, "1", ((objUsario)Session["usuarios"]).SCodSuc,
                                                                                           ((objUsario)Session["usuarios"]).SCodigoUser, Convert.ToDecimal(txtnumtransaccion.Text), Convert.ToDecimal(txtmontotransaccion.Text), "TEXTO", ((objUsario)Session["usuarios"]).SNombreMaquina, "ELIMINAR",
                                                                                             lblmovimientoselec.Text, out sPVError, out sError))
        {
            if (sPVError.Trim().Length > 0)
            {

                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GRABAR TRANSACCIONES NERO", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GRABAR TRANSACCIONES NERO");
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
                OKMessageBox1.ShowMessage("Eliminado Exitosamente");
                CargaDatos();

            }
        }
        else
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GRABAR TRANSACCIONES NERO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GRABAR TRANSACCIONES NERO");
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