using CapaDatosObjetos;
using System;
using System.Data;
using System.Web.UI;
using CapaDeDatosCaja;
using System.Diagnostics;
using CapaDeValidacion;

public partial class EspecieMonetaria_ControlEspecie : System.Web.UI.Page
{
    string sError, sPVError, Mensajes, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "ESP_MON";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            ddlTipoEspecie_TextChanged(null, null);
            ListarControlEspecieM();
        }
    }
    protected void ddlTipoEspecie_TextChanged(object sender, EventArgs e)
    {
        divSerie.Visible = false;
        txtASerieBillete.Text = null;

        txtTipoEspecie.Text = ddlTipoEspecie.SelectedValue;

        if (ddlTipoEspecie.SelectedValue == "1")
            divSerie.Visible = true;
    }

    private void ListarControlEspecieM()
    {
        try
        {
            DataSet dt = (new clsCaja((objGeneral)Session["servidor"])).ListaEspecieMonetaria(((objUsario)Session["usuarios"]).SCodigoUser, out sError, out sPVError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    grdEspecieM.DataSource = dt.Tables[0];
                    grdEspecieM.DataBind();
                }
                else
                {
                   
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LISTA", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LISTA");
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
          
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LISTA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LISTA");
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
         
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LISTA", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LISTA");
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
        Response.Redirect("ControlEspecie.aspx");
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        /*if (ddlTipoEspecie.SelectedValue == "1")
        {
            if (txtASerieBillete.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar la serie de los billetes.");
                return;
            }
        }
        else if (ddlTipoEspecie.SelectedValue == "2")
        {
            txtASerieBillete.Text = "-";
        }

        if (txtTipoEspecie.Text.Length == 0 || txtDenominacion.Text.Length == 0 || ddlTipoEspecie.SelectedValue.Length == 0 || txtObservacion.Text.Length == 0)
        {
            OKMessageBox1.ShowMessage("Tiene que completar la informacion");
            return;
        }*/

        try
        {
            if ((new clsCaja((objGeneral)Session["servidor"])).GuardarEliminarEspecie("GRABAR", ddlTipoEspecie.SelectedValue, txtASerieBillete.Text, txtDenominacion.Text.Length == 0 ? "0" : txtDenominacion.Text, txtObservacion.Text,
                                                                                         ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodAge,
                                                                                         ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                         ((objUsario)Session["usuarios"]).SCodigoRol, out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    OKMessageBox1.ShowMessage("Los Datos se guardaron exitosamente.");                    
                    ListarControlEspecieM();                   
                }
                else
                {
                
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR");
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

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VERIFICA DATOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VERIFICA DATOS");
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