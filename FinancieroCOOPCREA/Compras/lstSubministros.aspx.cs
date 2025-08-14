using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using System.Diagnostics;
using CapaDatosObjetos;
using CapaDeDatosCompras;
using CapaDeDatosSuministros;
using CapaDeValidacion;

public partial class Compras_lstCompras : System.Web.UI.Page
{
    string sPV_Error, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "lstSubministros";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;
            Decimal valirIva = 0;


            lblValorExcentoIva.Text = "0";
            lblCodigoDoc.Text = Request["codigodoc"];
            lblCodProv.Text = Request["codigoProv"];
            lblCodigoBod.Text = Request["codigoBod"];
            txtCodBodega.Text = Request["codigoBod"];
            txtEstado.Text = "Pendiente";
            txtFecha.Text = System.DateTime.Today.ToShortDateString();
            lblNumFac.Text = Request["numFac"];
            lblNumLinea.Text = Request["numLinea"];
            lblIva.Text = Request["iva"];
            lblAsumeIVA.Text = Request["IvaAsu"];
            lblValorExcentoIva.Text = Request["valorExceptoIva"];

            valorIVA(out valirIva, out sMensajeError, out sEtiqueta);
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

            if (valirIva <= 0)
            {
                OKMessageBox1.ShowMessage("El procentaje del IVA es cero(0), por favor revisar la información", "INICIO");
                return;
            }

            if (Request["IvaAsu"].ToString().Equals("S"))
                lblValorGasto.Text =Convert.ToDecimal(((Convert.ToDecimal(Request["valorgasto"]) * valirIva) / 100) + Convert.ToDecimal(Request["valorgasto"]) + Convert.ToDecimal(lblValorExcentoIva.Text)).ToString("#####0.00");
            else
                lblValorGasto.Text = Convert.ToDecimal(Request["valorgasto"]).ToString("#####0.00");
            txtCodDoc.Text = "NEW";
            DataSet dt1 = (new clsCompras((objGeneral)Session["servidor"])).CargaP_LISTADO_SUBMINISTROS(((objUsario)Session["usuarios"]).SCodigoEmp, lblNumFac.Text, lblNumLinea.Text, lblCodigoDoc.Text, out sError);
            dtDatos.detallesubministrosDataTable dtG = new dtDatos.detallesubministrosDataTable();
            ViewState.Add("compSubministros", dtG);
            dtG.Merge(dt1.Tables[1]);
            grdSubministros.DataSource = dtG;
            grdSubministros.DataBind();
            lblTotal.Text = dtG.Compute("Sum(TOTALREG)", "").ToString();
            cmdGrabar.Visible = false;
            if (dt1.Tables[0].Rows.Count > 0)
            {
                txtCodDoc.Text = dt1.Tables[0].Rows[0]["CODIGO_DOCUMENTO"].ToString();
                txtTipoDoc.Text = dt1.Tables[0].Rows[0]["TIPO_DOCUMENTO"].ToString();
                txtNomTipoDoc.Text = dt1.Tables[0].Rows[0]["DESCRIPCION"].ToString();
                txtMotivo.Text = dt1.Tables[0].Rows[0]["MOTIVO"].ToString();
                txtFecha.Text = dt1.Tables[0].Rows[0]["FECHA"].ToString();
                txtCodBodega.Text = dt1.Tables[0].Rows[0]["CODIGO_BODEGA"].ToString();
                txtEstado.Text = dt1.Tables[0].Rows[0]["ESTADO"].ToString();
            }

            if (grdSubministros.Rows.Count == 0)
            {
                txtValor.Text = Request["valorgasto"];
                DatosComprasSuministros(lblNumFac.Text.Substring(0, 3), lblNumFac.Text.Substring(4, 3), lblNumFac.Text.Substring(8, 9), lblCodProv.Text, out sMensajeError, out sEtiqueta);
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
            chkSelecTodos.Checked = true;
            chkSelecTodos_CheckedChanged(null, null);
        }
    }

    private void valorIVA(out Decimal valorIVA,out string mensajeError, out string etiqueta)
    {
        etiqueta = "";
        mensajeError = "";
        valorIVA = 0;

        try
        {
            DataSet ds = ((new clsCompras((objGeneral)Session["servidor"])).CargaDatosSQL(@"SELECT valor
                                                                                                FROM FACT_PARAM_GENERALES
                                                                                                WHERE CODIGO_PARAMETRO=1
                                                                                                AND VALOR_DEFECTO = 1
                                                                                                order by VALOR_DEFECTO desc", out sError));
            if (sError.Length == 0)
            {
                if (ds.Tables[0].Rows.Count != 0)
                    valorIVA = Convert.ToDecimal(ds.Tables[0].Rows[0]["valor"].ToString());
                else
                {
                    etiqueta = "MENSAJE VALOR IVA";
                    mensajeError = "No existe configurado el porcentaje del iva, por favor revise la información.";
                }
            }
            else
            {
                etiqueta = "ERROR: PROCENTAJE IVA";
                mensajeError = sError;
            }
        }
        catch (Exception ex)
        {
            etiqueta = "Exception: PROCENTAJE IVA";
            mensajeError = "" + ex;
        }
    }

    public void DatosComprasSuministros(string sNumeroFactEstablecimiento, string sNumeroFactPuntoEmision, string sNumeroFactSecuencia, string sCodigoProveedor, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            txtCantidad.Text = null;

            DataSet ds = (new clsSuministros((objGeneral)Session["servidor"])).DetalleProductoCompra(sNumeroFactEstablecimiento, sNumeroFactPuntoEmision, sNumeroFactSecuencia, sCodigoProveedor, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        grdSuministros.DataSource = ds.Tables[0];
                        grdSuministros.DataBind();
                    }   
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTA";
                    sMensajeError = sPV_Error;
                }
            }
            else
            {
                sEtiqueta = "ERROR :  LISTA";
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

            sEtiqueta = "Exception : LISTA";
         
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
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

    protected void cmdCargarProducto_Click(object sender, EventArgs e)
    {
        objGeneral objGen = (objGeneral)Session["servidor"];
        DataSet dti = (new clsCompras(objGen)).p_obtiene_producto(txtCodProd.Text, "", out sError);
        if (dti.Tables[0].Rows.Count > 0)
        {
            lblDescripcionProd.Text = dti.Tables[0].Rows[0]["PROD_DESCRIPCION"].ToString();
            lblPrecioUnitario.Text = "0";
        }
    }
    protected void cmdAgregar_Click(object sender, EventArgs e)
    {
        if (txtCantidad.Text.Trim().Length > 0)
        {
            DataTable dtG = (DataTable)ViewState["compSubministros"];
            dtG.Rows.Add(txtCodProd.Text, lblDescripcionProd.Text, txtCantidad.Text, lblPrecioUnitario.Text, txtValor.Text);
            txtCodProd.Text="";
            lblDescripcionProd.Text="";
            txtCantidad.Text="";
            lblPrecioUnitario.Text="";
            txtValor.Text = "";
            ViewState["compSubministros"] = dtG;
            lblTotal.Text = dtG.Compute("Sum(TOTALREG)", "").ToString();
            grdSubministros.DataSource = dtG;
            grdSubministros.DataBind();
            if (Convert.ToDecimal(lblTotal.Text) == Convert.ToDecimal(lblValorGasto.Text))
                cmdGrabar.Visible = true;
            else
                cmdGrabar.Visible = false;
        }
    }
    protected void cmdGrabar_Click(object sender, EventArgs e)
    {
        decimal sValorIva=0,sValorSinIva=0,sPorcIva=0,sCotoIva=0,sTotalIngresos=0;
        string sMensajeError, sEtiqueta;

        if (lblIva.Text.Equals("S"))
        {
            valorIVA(out sPorcIva, out sMensajeError, out sEtiqueta);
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

            if (sPorcIva <= 0)
            {
                OKMessageBox1.ShowMessage("El procentaje del IVA es cero(0), por favor revisar la información", "GUARDAR");
                return;
            }

            sValorIva = ((sPorcIva * Convert.ToDecimal(lblTotal.Text)) / 100);
            sValorSinIva=0;
            sCotoIva = ((sPorcIva * Convert.ToDecimal(lblTotal.Text)) / 100) + Convert.ToDecimal(lblTotal.Text);
            sTotalIngresos = sCotoIva + sValorIva;
        }
        else
        {
            sPorcIva=0;
            sValorIva=0;
            sValorSinIva=0;
            sCotoIva=0;
            sTotalIngresos = Convert.ToDecimal(lblTotal.Text);
        }
        string sEstado = "P";
        string sDevTipoDocumento;
        if ((new clsCompras((objGeneral)Session["servidor"])).grabarP_INGRESO_SUBMINISTROS(((objUsario)Session["usuarios"]).SCodigoEmp, "0", "1", ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                txtCodDoc.Text, txtNomTipoDoc.Text, txtFecha.Text, txtCodBodega.Text, sValorIva.ToString(), sValorSinIva.ToString(), sPorcIva.ToString(),
                                                                sCotoIva.ToString(), txtMotivo.Text, sEstado, sTotalIngresos.ToString(), lblCodigoDoc.Text, lblNumFac.Text, lblNumLinea.Text,
                                                                txtTipoDoc.Text, lblIva.Text, (DataTable)ViewState["compSubministros"], out sDevTipoDocumento, out sError))
        {
            OKMessageBox1.ShowMessage("Se Grabo Exitosamente");
            txtCodDoc.Text = sDevTipoDocumento;
        }
        else
        {
            OKMessageBox1.ShowMessage(sError, "ERROR : GUARDAR");
        }
    }
    protected void txtCantidad_TextChanged(object sender, EventArgs e)
    {
        try
        {
            lblPrecioUnitario.Text = (Math.Round(Convert.ToDecimal(txtValor.Text) / Convert.ToDecimal(txtCantidad.Text), 2)).ToString();
        }
        catch
        {
            lblPrecioUnitario.Text = "0";
        }
    }
    protected void txtValor_TextChanged(object sender, EventArgs e)
    {
        try
        {
            lblPrecioUnitario.Text = (Math.Round(Convert.ToDecimal(txtValor.Text) / Convert.ToDecimal(txtCantidad.Text), 2)).ToString();
        }
        catch
        {
            lblPrecioUnitario.Text = "0";
        }
    }

    protected void grdSubministros_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            try
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());
                DataTable dtG = (DataTable)ViewState["compSubministros"];

                dtG.Rows.RemoveAt(rowNum);
                ViewState["compSubministros"] = dtG;

                lblTotal.Text = dtG.Compute("Sum(TOTALREG)", "").ToString();
                
                grdSubministros.DataSource = dtG;
                grdSubministros.DataBind();

                if (lblTotal.Text.Equals(lblValorGasto.Text))
                    cmdGrabar.Visible = true;
                else
                    cmdGrabar.Visible = false;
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

               
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ELIMINAR", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ELIMINAR");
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

    #region CALCULAR COSTO UNITARIO
    protected void btnCalcularCostoUni_Click(object sender, EventArgs e)
    {
        Decimal costoTotal = 0, cosTotItems = 0, costoSum = 0, valorTotal = 0, totalSumi = 0, sPorcIva = 0;
        string sMensajeError, sEtiqueta;

        try
        {
            valorIVA(out sPorcIva, out sMensajeError, out sEtiqueta);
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

            if (sPorcIva <= 0)
            {
                OKMessageBox1.ShowMessage("El procentaje del IVA es cero(0), por favor revisar la información", "CALCULAR COSTO UNITARIO");
                return;
            }

            costoSum = Convert.ToDecimal(lblValorGasto.Text);

            for (int i = 0; i < grdSuministros.Rows.Count; i++)
            {
                if (((TextBox)grdSuministros.Rows[i].FindControl("txtSubTotalGRDSUM")).Text.Length != 0)
                {
                    try
                    {
                        if (((CheckBox)grdSuministros.Rows[i].FindControl("chkIVAGRD")).Checked == true)
                            costoTotal = ((Convert.ToDecimal(((TextBox)grdSuministros.Rows[i].FindControl("txtSubTotalGRDSUM")).Text) * sPorcIva) / 100) + Convert.ToDecimal(((TextBox)grdSuministros.Rows[i].FindControl("txtSubTotalGRDSUM")).Text);
                        else
                            costoTotal = Convert.ToDecimal(((TextBox)grdSuministros.Rows[i].FindControl("txtSubTotalGRDSUM")).Text);

                        ((TextBox)grdSuministros.Rows[i].FindControl("txtCostoTotalGRDSUM")).Text = Convert.ToDecimal(costoTotal).ToString("#####0.00");
                    }
                    catch (Exception ex)
                    {
                        costoTotal = 0;
                        ((TextBox)grdSuministros.Rows[i].FindControl("txtSubTotalGRDSUM")).Text = "0.00";
                        ((TextBox)grdSuministros.Rows[i].FindControl("txtCostoTotalGRDSUM")).Text = "0.00";
                    }

                    if (costoTotal > 0)
                        ((TextBox)grdSuministros.Rows[i].FindControl("txtCostoUnitarioGRDSUM")).Text = Convert.ToDecimal(costoTotal / Convert.ToDecimal(((Label)grdSuministros.Rows[i].FindControl("lblCantidadProductoGRDSUM")).Text)).ToString("#####0.00");
                    else
                        ((TextBox)grdSuministros.Rows[i].FindControl("txtCostoUnitarioGRDSUM")).Text = "0.00";
                }
            }

            for (int i = 0; i < grdSuministros.Rows.Count; i++)
            {
                try
                {
                    valorTotal = Convert.ToDecimal(((TextBox)grdSuministros.Rows[i].FindControl("txtCostoTotalGRDSUM")).Text);
                }
                catch (Exception ex)
                {
                    valorTotal = 0;
                }

                cosTotItems = cosTotItems + valorTotal;
            }

            lblTotalSuministros.Text = Convert.ToDecimal(cosTotItems).ToString("#####0.00");

            if (cosTotItems > costoSum)
            {
                OKMessageBox1.ShowMessage("La suma de los suministros supera el valor total, por favor verifique la información.");
                return;
            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CALCULAR COSTO UNITARIO", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CALCULAR COSTO UNITARIO");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void lnkAgregarTodo_Click(object sender, EventArgs e)
    {
        try
        {
            DataTable dtG = (DataTable)ViewState["compSubministros"];

            for (int i = 0; i < grdSuministros.Rows.Count; i++)
            {
                if (((CheckBox)grdSuministros.Rows[i].FindControl("chkSeleccionaPend")).Checked == true)
                {
                    if (((TextBox)grdSuministros.Rows[i].FindControl("txtCostoTotalGRDSUM")).Text.Length != 0 && ((TextBox)grdSuministros.Rows[i].FindControl("txtCostoUnitarioGRDSUM")).Text.Length != 0)
                    {
                        if (Convert.ToDecimal(((TextBox)grdSuministros.Rows[i].FindControl("txtCostoUnitarioGRDSUM")).Text) > 0)
                        {
                            dtG.Rows.Add(((Label)grdSuministros.Rows[i].FindControl("lblCodigoProductoGRDSUM")).Text,//txtCodProd.Text,
                                     ((Label)grdSuministros.Rows[i].FindControl("lblDescripcionProductoGRDSUM")).Text,//lblDescripcionProd.Text,
                                     ((Label)grdSuministros.Rows[i].FindControl("lblCantidadProductoGRDSUM")).Text,//txtCantidad.Text,
                                     ((TextBox)grdSuministros.Rows[i].FindControl("txtCostoUnitarioGRDSUM")).Text,//lblPrecioUnitario.Text,
                                     ((TextBox)grdSuministros.Rows[i].FindControl("txtCostoTotalGRDSUM")).Text//txtValor.Text
                                     );
                        }
                    }
                }
            }

            txtCodProd.Text = "";
            lblDescripcionProd.Text = "";
            txtCantidad.Text = "";
            lblPrecioUnitario.Text = "";
            txtValor.Text = "";

            ViewState["compSubministros"] = dtG;
            lblTotal.Text = dtG.Compute("Sum(TOTALREG)", "").ToString();

            grdSubministros.DataSource = dtG;
            grdSubministros.DataBind();


            if (Convert.ToDecimal(lblTotal.Text) == Convert.ToDecimal(lblValorGasto.Text))
                cmdGrabar.Visible = true;
            else
                cmdGrabar.Visible = false;
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : AGREGAR GRID", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : AGREGAR GRID");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void chkSelecTodos_CheckedChanged(object sender, EventArgs e)
    {
        if (chkSelecTodos.Checked == true)
        {
            for (int i = 0; i < grdSuministros.Rows.Count; i++)
                ((CheckBox)grdSuministros.Rows[i].FindControl("chkSeleccionaPend")).Checked = true;
        }
        else
        {
            for (int i = 0; i < grdSuministros.Rows.Count; i++)
                ((CheckBox)grdSuministros.Rows[i].FindControl("chkSeleccionaPend")).Checked = false;
        }
    }

    protected void chkIVAGRD_CheckedChanged(object sender, EventArgs e)
    {
        btnCalcularCostoUni_Click(null, null);
    }
    #endregion
}