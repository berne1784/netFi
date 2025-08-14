using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatos;
using CapaDatosObjetos;
using CapaDeDatosCredito;
using System.Data;
using CapaDeValidacion;

public partial class LiquidesCaja : System.Web.UI.Page
{
    string sPV_Error, sError, snivel="", sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "B20_F_CAJ_DISPONIBLE_CAJA";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            CargarMoneda();
            txtFecha.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            CargarLiquidez();
        }

        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }
    }
    void CargarLiquidez()
    {
        decimal v1 = 0, v2 = 0;
        try
        {
            
            DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).Liquidez(((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, txtCodMoneda.Text, txtFecha.Text, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    //grdDisponibilidad.DataSource = dt.Tables[0];
                    //grdDisponibilidad.DataBind();
                    if(dt.Tables[0].Rows.Count>0)
                    { 
                    grdDetalleTodasSucursales.DataSource = dt.Tables[0];
                    grdDetalleTodasSucursales.DataBind();
                    }
                    else
                    {
                        grdDetalleTodasSucursales.DataSource = null;
                    }

                    //for (int i = 0; i < grdDisponibilidad.Rows.Count; i++)
                    //{
                    //    v1 = v1 + Convert.ToDecimal(((Label)grdDisponibilidad.Rows[i].FindControl("lblAperCajaGRD")).Text);
                    //    v2 = v2 + Convert.ToDecimal(((Label)grdDisponibilidad.Rows[i].FindControl("lblSaldoGRD")).Text);

                    //}

                    //txtTotApertura.Text = v1.ToString();
                    //txtTotSaldo.Text = v2.ToString();

                    for (int i = 0; i < grdDetalleTodasSucursales.Rows.Count; i++)
                    {
                        //v1 = v1 + Convert.ToDecimal(((Label)grdDetalleTodasSucursales.Rows[i].FindControl("lblAperCajaGRD")).Text);
                        //v2 = v2 + Convert.ToDecimal(((Label)grdDetalleTodasSucursales.Rows[i].FindControl("lblSaldoGRD")).Text);
                        v1 = v1 + Convert.ToDecimal(((Label)grdDetalleTodasSucursales.Rows[i].FindControl("lblDetToAperEfecGRD")).Text);
                        v2 = v2 + Convert.ToDecimal(((Label)grdDetalleTodasSucursales.Rows[i].FindControl("lblDetToSaldoGRD")).Text);

                    }

                    //txtTotApertura.Text = v1.ToString();
                    //txtTotSaldo.Text = v2.ToString();
                    txtAperturaGeneral.Text = v1.ToString();
                    txtSaldoGeneral.Text = v2.ToString();

                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LIQUIDEZ CAJA", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LIQUIDEZ CAJA");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LIQUIDEZ CAJA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LIQUIDEZ CAJA");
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
         
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LIQUIDEZ CAJA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LIQUIDEZ CAJA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void CargarLiquidezGeneral()
    {
        decimal v1 = 0, v2 = 0;
        try
        {
            DataSet dt = (new clsInformacion((objGeneral)Session["servidor"])).Liquidez(((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, txtCodMoneda.Text, txtFecha.Text, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdDetalleTodasSucursales.DataSource = dt.Tables[0];
                    grdDetalleTodasSucursales.DataBind();

                    for (int i = 0; i < grdDetalleTodasSucursales.Rows.Count; i++)
                    {
                        v1 = v1 + Convert.ToDecimal(((Label)grdDetalleTodasSucursales.Rows[i].FindControl("lblDetToAperEfecGRD")).Text);
                        v2 = v2 + Convert.ToDecimal(((Label)grdDetalleTodasSucursales.Rows[i].FindControl("lblDetToSaldoGRD")).Text);

                    }

                    txtAperturaGeneral.Text = v1.ToString();
                    txtSaldoGeneral.Text = v2.ToString();
                }
                else
                {
                
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : LIQUIDEZ GENERAL", sPV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : LIQUIDEZ GENERAL");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : LIQUIDEZ GENERAL", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : LIQUIDEZ GENERAL");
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
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : LIQUIDEZ GENERAL", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : LIQUIDEZ GENERAL");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }

    }

    
    void CargarMoneda()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt1 = (new clsInformacion(objGen)).CargarMoneda(objUse.SCodigoEmp, out sError);
            if (sError.Length == 0)
            {
                ddlMoneda.DataTextField = "descripcion_moneda";
                ddlMoneda.DataValueField = "codigo_moneda";
                ddlMoneda.DataSource = dt1.Tables[0];
                ddlMoneda.DataBind();
                ddlMoneda_SelectedIndexChanged(null, null);
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR MONEDA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR MONEDA");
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
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR MONEDA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR MONEDA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void txtFecha_TextChanged(object sender, EventArgs e)
    {
        if (txtFecha.Text.Length != 0)
        {
            CargarLiquidez();
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar la Fecha...");
        }
    }
    protected void ddlMoneda_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodMoneda.Text = ddlMoneda.SelectedValue.ToString();
    }
    protected void btnCargarDatos_Click(object sender, EventArgs e)
    {
        if (txtFecha.Text.Length != 0)
        {
            CargarLiquidez();
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar la Fecha...");
        }
    }
    protected void btnLiquidezGeneral_Click(object sender, EventArgs e)
    {
        if (txtFecha.Text.Length != 0)
        {
            CargarLiquidezGeneral();
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar la Fecha...");
        }
    }

    
}