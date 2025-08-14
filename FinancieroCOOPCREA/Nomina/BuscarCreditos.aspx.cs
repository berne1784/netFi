using CapaDatosObjetos;
using CapaDeDatosNomina;
using CapaDeValidacion;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class Nomina_BuscarCreditos : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "BuscarCreditos";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            rblTipoBusqueda_SelectedIndexChanged(null, null);
        }
    }

    void DatosEmpleado()
    {
        objUsario objUse = (objUsario)Session["usuarios"];
        objGeneral objGen = (objGeneral)Session["servidor"];

        try
        {
            DataSet dt = (new clsNomina(objGen)).BusquedaEmpleados(txtCodEmpleado.Text, "COD", out sError);
            if (sError.Length == 0)
            {
                if (dt.Tables[0].Rows[0][0].ToString() == "ok")
                {
                    txtNombreEmpleado.Text = dt.Tables[1].Rows[0]["MCLI_APELLIDO_PAT"].ToString() + " " +
                                             dt.Tables[1].Rows[0]["MCLI_APELLIDO_MAT"].ToString() + " " +
                                             dt.Tables[1].Rows[0]["MCLI_NOMBRES"].ToString();
                }
                else
                {
                   // OKMessageBox1.ShowMessage(dt.Tables[0].Rows[0][0].ToString(), "MENSAJE BD : DATOS DEL EMPLEADO");
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD: DATOS DEL EMPLEADO", dt.Tables[0].Rows[0][0].ToString(), out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DATOS DEL EMPLEADO");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR: DATOS DEL EMPLEADO", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS DEL EMPLEADO");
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
            OKMessageBox1.ShowMessage("" + ex, "Exception : DATOS DEL EMPLEADO");
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception: DATOS DEL EMPLEADO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS DEL EMPLEADO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void Datos()
    {
        try
        {
            string sFiltro = "";
            if (rblTipoBusqueda.SelectedValue == "CE")
                sFiltro = txtCodEmpleado.Text;

            if (rblTipoBusqueda.SelectedValue == "NC")
                sFiltro = txtNumeroCredito.Text;

            DataSet ds = (new clsNomina((objGeneral)Session["servidor"])).BuscarCreditos(sFiltro,((objUsario)Session["usuarios"]).SCodigoEmp,TxtFechaInicial.Text,txtFechaFinal.Text,rblTipoBusqueda.SelectedValue, out sError);
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows[0][0].ToString() == "ok")
                {
                    grdDatos.DataSource = ds.Tables[1];
                    grdDatos.DataBind();
                }
                else
                {
                    
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : DATOS BUSQUEDA", ds.Tables[0].Rows[0][0].ToString(), out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : DATOS BUSQUEDA");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : DATOS BUSQUEDA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : DATOS BUSQUEDA");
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
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : DATOS BUSQUEDA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : DATOS BUSQUEDA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnBuscaClientes_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "ListadoEmpleadoPopUp.aspx");
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayi()";
        ModalPopupExtender1.OnCancelScript = "Cancelari()";
        ModalPopupExtender1.Show();
    }

    protected void rblTipoBusqueda_SelectedIndexChanged(object sender, EventArgs e)
    {
        pnlEmpleado.Enabled = false;
        pnlNroCredito.Enabled = false;
        pnlFechaIni.Enabled = false;
        pnlFechaFin.Enabled = false;

        txtCodEmpleado.Text = null;
        txtNombreEmpleado.Text = null;

        txtNumeroCredito.Text = null;

        TxtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");

        if (rblTipoBusqueda.SelectedValue == "CE")
            pnlEmpleado.Enabled = true;

        if (rblTipoBusqueda.SelectedValue == "NC")
            pnlNroCredito.Enabled = true;

        if (rblTipoBusqueda.SelectedValue == "FE")
        {
            pnlFechaIni.Enabled = true;
            pnlFechaFin.Enabled = true;
        }
    }

    protected void txtCodEmpleado_TextChanged(object sender, EventArgs e)
    {
        DatosEmpleado();
    }

    protected void grdDatos_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            string estado = e.CommandName;

            if (estado == "seleccionar")
            {
                ////////////////////////////////////////////
                for (int i = 0; i < grdDatos.Rows.Count; i++)
                {
                    grdDatos.Rows[i].BackColor = System.Drawing.Color.White;
                }
                int rowNum = int.Parse(e.CommandArgument.ToString());
                grdDatos.Rows[rowNum].BackColor = System.Drawing.Color.Aqua;
                ////////////////////////////////////////////

                int index = int.Parse(e.CommandArgument.ToString());
                GridViewRow row = grdDatos.Rows[index];
                string cod_cred = ((Label)grdDatos.Rows[rowNum].FindControl("lblNumeroCreditoGRDDATOS")).Text;
                
                ScriptManager.RegisterStartupScript((Page)HttpContext.Current.Handler, typeof(Page), "script1", "<script>javascript:mostrarMensaje('" + cod_cred + "');</script>", false);
            }
        }
        catch (Exception ex)
        {
            
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : SELECCIONAR DATOS TIPO DOCUMENTOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : SELECCIONAR DATOS TIPO DOCUMENTOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void imgBtnBuscar_Click(object sender, ImageClickEventArgs e)
    {
        Datos();
    }
}