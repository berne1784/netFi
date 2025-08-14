using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatos;
using CapaDatosObjetos;
using CapaDeDatosIncentivos;
using System.Text;
using CapaDeValidacion;

public partial class Incentivos_MNFEstadoCuenta : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "I4_MNF_EST_CUENTA";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            ImageButton1.Visible = false;
            Label12.Visible = false;
        }
    }

    void CargarDatosSocio()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            r2d2 rd = new r2d2();
            List<string> L = rd.sith(txtCodSocio.Text);
            txtCodSocio.Text = L[0].ToString();

            DataSet ds = ((new clsIncentivos(objGen)).EstCuenDatosSocio(((objUsario)Session["usuarios"]).SCodigoEmp,txtCodSocio.Text, out sError));
            if (sError.Length == 0)
            {
                txtNombresSocio.Text = ds.Tables[0].Rows[0]["NOMBRES_SOCIO"].ToString();
                txtCedula.Text = ds.Tables[0].Rows[0]["IDENTIFICACION_SOCIO"].ToString();
                txtCodSucursal.Text = ds.Tables[0].Rows[0]["CODIGO_SUCURSAL"].ToString();
                txtDesSucursal.Text = ds.Tables[0].Rows[0]["DESC_SUCURSAL"].ToString();
                txtCodAgencia.Text = ds.Tables[0].Rows[0]["CODIGO_AGENCIA"].ToString();
                txtDesAgencia.Text = ds.Tables[0].Rows[0]["DESC_AGENCIA"].ToString();

                if (ds.Tables[0].Rows[0]["FECHA_INICIAL"].ToString().Length != 0)
                {
                    txtFechaIni.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["FECHA_INICIAL"].ToString()).ToString("dd/MM/yyyy");
                }
                else
                {
                    txtFechaIni.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
                }

                if (ds.Tables[0].Rows[0]["FECHA_FINAL"].ToString().Length != 0)
                {
                    txtFechaFin.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["FECHA_FINAL"].ToString()).ToString("dd/MM/yyyy");
                }
                else
                {
                    txtFechaFin.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
                }

                if (ds.Tables[0].Rows[0]["SALDO_TOTAL"].ToString().Length != 0)
                {
                    //lblSaldoTotal.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["SALDO_TOTAL"].ToString()).ToString("###,##0.00");
                }
                else
                {
                    lblSaldoTotal.Text = "0.00";
                }

                CargarMovimientos();
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GARGAR DATOS SOCIO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR DATOS SOCIO");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GARGAR DATOS SOCIO", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR DATOS SOCIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void CargarMovimientos()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            r2d2 rd = new r2d2();
        
            List<string> L = rd.sith(txtCodSocio.Text);
            txtCodSocio.Text = L[0].ToString();

            DataSet ds = ((new clsIncentivos(objGen)).EstCuenMivimientos(((objUsario)Session["usuarios"]).SCodigoEmp, txtCodSocio.Text,txtFechaIni.Text,txtFechaFin.Text, out sError));
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows[0]["TOTINGRESO"].ToString().Length != 0)
                {
                    lblTotalIngresos.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["TOTINGRESO"].ToString()).ToString("###,##0.00");
                }
                else
                {
                    lblTotalIngresos.Text = "0.00";
                }
                if (ds.Tables[0].Rows[0]["TOTEGRESO"].ToString().Length != 0)
                {
                    lblTotalEgresos.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["TOTEGRESO"].ToString()).ToString("###,##0.00");
                }
                else
                {
                    lblTotalEgresos.Text = "0.00";
                }

                if (ds.Tables[0].Rows[0]["SALDOINCIAL"].ToString().Length != 0)
                {
                    lblSaldoInicial.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["SALDOINCIAL"].ToString()).ToString("###,##0.00");
                }
                else
                {
                    lblSaldoInicial.Text = "0.00";
                }

                if (ds.Tables[0].Rows[0]["SALDO_TOTAL"].ToString().Length != 0)
                {
                    lblSaldoTotal.Text = Convert.ToDecimal(ds.Tables[0].Rows[0]["SALDO_TOTAL"].ToString()).ToString("###,##0.00");
                }
                else
                {
                    lblSaldoTotal.Text = "0.00";
                }
                
                dtLstTransaccion.DataSource = ds.Tables[1];
                dtLstTransaccion.DataBind();

                DataList1.DataSource = ds.Tables[1];
                DataList1.DataBind();

                ImageButton1.Visible = true;
                Label12.Visible = true;
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GARGAR MOVIMIENTOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR MOVIMIENTOS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GARGAR MOVIMIENTOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR MOVIMIENTOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        CargarDatosSocio();
    }
    protected void ImageButton1_Click(object sender, ImageClickEventArgs e)
    {
        DateTime date;
        if (txtFechaIni.Text.Length != 0 && txtFechaFin.Text.Length != 0)
        {
            if (DateTime.TryParseExact(txtFechaIni.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                     System.Globalization.DateTimeStyles.None, out date) && DateTime.TryParseExact(txtFechaFin.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                     System.Globalization.DateTimeStyles.None, out date))
            {
                if (Convert.ToDateTime(txtFechaIni.Text) <= Convert.ToDateTime(txtFechaFin.Text))
                {
                    CargarMovimientos();
                }
                else
                {
                    OKMessageBox1.ShowMessage("La Fecha Inicial es Mayor al Fecha Final...");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Una de la Fecha no Tiene el Formato Correcto...(dd/MM/yyyy)");
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar la Fecha Inicial y la Fecha Final...");
        }
    }
    protected void txtCodSocio_TextChanged(object sender, EventArgs e)
    {
        CargarDatosSocio();
    }

    [System.Web.Services.WebMethodAttribute(),
    System.Web.Script.Services.ScriptMethodAttribute()]
    public static string GetDynamicContent(string contextKey)
    {
        StringBuilder sTemp = new StringBuilder();
        int iInicio = 0;
        int iPos = contextKey.IndexOf("$");
        string sFechaSistema = contextKey.Substring(iInicio, iPos);
        iInicio = iPos;
        iPos = contextKey.IndexOf("$", iPos + 1);
        string sUsuario = contextKey.Substring(iInicio + 1, iPos - iInicio - 1);
        iInicio = iPos;
        iPos = contextKey.IndexOf("$", iPos + 1);
        string sTerminal = contextKey.Substring(iInicio + 1, iPos - iInicio - 1);
        iInicio = iPos;
        iPos = contextKey.IndexOf("$", iPos + 1);
        string sAgencia = contextKey.Substring(iInicio + 1, iPos - iInicio - 1);
        sTemp.Append("<table>");
        sTemp.Append("<tbody align='left'>");
        sTemp.Append("<tr><td rowspan='2'>&nbsp;&nbsp;</td><td><b>Fecha Sistema: </b>" + sFechaSistema + "</td><td rowspan='2'>&nbsp;&nbsp;</td></tr>");
        sTemp.Append("<tr><td><b>Usuario: </b>" + sUsuario + "</td></tr>");
        sTemp.Append("<tr><td rowspan='2'>&nbsp;&nbsp;</td><td><b>Terminal: </b>" + sTerminal + "</td><td rowspan='2'>&nbsp;&nbsp;</td></tr>");
        sTemp.Append("<tr><td><b># Movimiento: </b>" + sAgencia + "</td></tr>");
        sTemp.Append("</tbody>");
        sTemp.Append("</table>");
        return sTemp.ToString();
    }

    protected void dtLstTransaccion_ItemDataBound(object sender, DataListItemEventArgs e)
    {
        if (e.Item.ItemType == ListItemType.Item || e.Item.ItemType == ListItemType.AlternatingItem)
        {
            AjaxControlToolkit.PopupControlExtender pce = (AjaxControlToolkit.PopupControlExtender)e.Item.FindControl("PopupDetalles");
            string behaviorID = "pce" + e.Item.ItemIndex;
            pce.BehaviorID = behaviorID;
            Image i = (Image)e.Item.FindControl("ImageButtonDetalles");
            string OnMouseOverScript = String.Format("$find('{0}').showPopup();", behaviorID);
            string OnMouseOutScript = String.Format("$find('{0}').hidePopup();", behaviorID);
            i.Attributes.Add("onmouseover", OnMouseOverScript);
            i.Attributes.Add("onmouseout", OnMouseOutScript);
        }
    }
    protected void DataList1_SelectedIndexChanged(object sender, EventArgs e)
    {

    }
}