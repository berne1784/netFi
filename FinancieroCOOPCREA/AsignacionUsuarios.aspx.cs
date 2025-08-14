using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatos;
using CapaDatosObjetos;
using System.Data;
using CapaDatosDAL;
using CapaDeValidacion;

public partial class AsignacionUsuarios : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "AsignacionUsuarios";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            CaragarUsuarios();
            Productos();
        }
    }

    void CaragarUsuarios()
    {
        try
        {
            DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).CargaP_OFICIAL_CUENTA(out sError);
            if (sError.Length == 0)
            {
                ddlUsuarios.DataValueField = "CODIGO_USUARIO";
                ddlUsuarios.DataTextField = "NOMBRES";
                ddlUsuarios.DataSource = dt.Tables[0];
                ddlUsuarios.DataBind();
                ddlUsuarios_SelectedIndexChanged(null, null);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGA CUENTA OFICIAL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGA CUENTA OFICIAL");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGA CUENTA OFICIAL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGA CUENTA OFICIAL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void Productos()
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt = (new clsConfTransacciones(objGen)).CargarP_SELECCIONA_PRODUCTOS_TIPOCLI(((objUsario)Session["usuarios"]).SCodigoEmp, "1", out sError);
            if (sError.Length == 0)
            {
                grdProducto.DataSource = dt.Tables[0];
                grdProducto.DataBind();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : SELECCIONA PRODUCTOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : SELECCIONA PRODUCTOS");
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
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONA PRODUCTOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONA PRODUCTOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void ddlUsuarios_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodUsuario.Text = ddlUsuarios.SelectedValue.ToString();
    }
    protected void grdProducto_SelectedIndexChanged(object sender, EventArgs e)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        try
        {

            lblCodProducto.Text = ((Label)grdProducto.SelectedRow.FindControl("lblCodigoProGRD")).Text;//grdProducto.Rows[e.RowIndex].Cells["CODIGO_PRODUCTO"].Value.ToString();

            DataSet dt = (new clsConfTransacciones(objGen)).CargarDatosP_SELECCIONA_TRANSACCIONES(((objUsario)Session["usuarios"]).SCodigoEmp, "1", lblCodProducto.Text, out sError);
            if (sError.Length == 0)
            {
                grdTransacciones.DataSource = dt.Tables[0];
                grdTransacciones.DataBind();
                grdConcepto.Visible = false;
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : SELECCIONA TRANSACCIONES", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : SELECCIONA TRANSACCIONES");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONA TRANSACCIONES", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONA TRANSACCIONES");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }
    protected void grdTransacciones_SelectedIndexChanged(object sender, EventArgs e)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        try
        {
            lblCodTran.Text = ((Label)grdTransacciones.SelectedRow.FindControl("lblCodigoTranGRD")).Text;
            DataSet dt = (new clsConfTransacciones(objGen)).CargarDatosP_SELECCIONA_CONCEPTOSTRANSAC(((objUsario)Session["usuarios"]).SCodigoEmp, "1", lblCodProducto.Text, lblCodTran.Text, "", "0", out sError);
            if (sError.Length == 0)
            {
                grdConcepto.DataSource = dt.Tables[0];
                grdConcepto.DataBind();
                grdConcepto.Visible = true;
   
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : SELECCIONAR CONCEPTOS TRNASACCION",sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : SELECCIONAR CONCEPTOS TRNASACCION");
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
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR CONCEPTOS TRANSACCION", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR CONCEPTOS TRANSACCION");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void grdConcepto_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
}