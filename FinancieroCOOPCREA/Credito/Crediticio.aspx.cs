using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatos;
using CapaDatosObjetos;
using CapaDeDatosCredito;
using CapaDeValidacion;

public partial class Credito_Crediticio : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "D10_F_CRE_OC";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }
    }
    void Buscar()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet ds = (new clsSolicitudCredito(objGen)).Crediticio(objUse.SCodigoEmp, txtNumCedula.Text, out sError);
            if (sError.Length == 0)
            {
                grdDatos.DataSource = ds.Tables[0];
                grdDatos.DataBind();
                grdDatos.Visible = true;
            }
            else
            {
               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ATENCION", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ATENCION");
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
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ATENCION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ATENCION");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }
    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        if (txtNumCedula.Text.Length != 0)
        {           
            Buscar();
        }
        else
        {           
            OKMessageBox1.ShowMessage("Tiene que Ingresar el Número de Cedula...", "ATENCIÓN");
        }
    }
    protected void txtNumCedula_TextChanged(object sender, EventArgs e)
    {
        if (txtNumCedula.Text.Length != 0)
        {          
            Buscar();
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar el Número de Cedula...", "ATENCIÓN");
            grdDatos.Visible=false;
        }
    }
}