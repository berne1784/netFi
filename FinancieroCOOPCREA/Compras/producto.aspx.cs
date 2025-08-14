using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosCompras;

public partial class Default3 : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        SINOMessageBox2.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI2ButtonPressed);

          if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

          if (!IsPostBack)
          {
              modot("n");
              objGeneral objGen = (objGeneral)Session["servidor"];
              objUsario objUse = (objUsario)Session["usuarios"];
              DataSet dti = (new clsCompras(objGen)).p_obtiene_cuentas_inventario(objUse.SCodigoEmp, objUse.SCodSuc, objUse.SCodigoPer, out sError);
              ddlCtaContaInv.DataSource = dti.Tables[0];
              ddlCtaContaInv.DataTextField = "CUE_DESCRIPCION";
              ddlCtaContaInv.DataValueField = "CUE_CODIGO";
              ddlCtaContaInv.DataBind();

              dti = (new clsCompras(objGen)).p_obtiene_grupos(objUse.SCodigoEmp, out sError);
              ddlDescGru.DataSource = dti.Tables[0];
              ddlDescGru.DataTextField = "DESCRIPCION_GRUPO";
              ddlDescGru.DataValueField = "CODIGO_GRUPO";
              ddlDescGru.DataBind();
              txtCodGru.Text = dti.Tables[0].Rows[0]["CODIGO_GRUPO"].ToString();

              txtFechIng.Text = System.DateTime.Now.ToShortDateString();
          }
    }

    private void modot(string m)
    {
        modo.Text = m;
        if (m.Equals("n"))
        {
            btnNuevo.Enabled = true;
            btnGuardar.Enabled = true;
            btnEliminar.Enabled = false;
        }
        else
            if (m.Equals("e"))
        {
            btnNuevo.Enabled = true;
            btnGuardar.Enabled = true;
            btnEliminar.Enabled = true;
        }
    }

    string sError = "";

    protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        try
        {
            if (e.CommandName == "salir")
            {
                int rowNum = int.Parse(e.CommandArgument.ToString());

                objGeneral objGen = (objGeneral)Session["servidor"];
                DataSet dti = (new clsCompras(objGen)).p_obtiene_producto(GridView1.Rows[rowNum].Cells[0].Text, "", out sError);

                txtCod.Text = dti.Tables[0].Rows[0]["PROD_CODIGO"].ToString();
                txtCodRef.Text = dti.Tables[0].Rows[0]["PROD_CODIGO_REF"].ToString();
                txtDesc.Text = dti.Tables[0].Rows[0]["PROD_DESCRIPCION"].ToString();
                txtUniMed.Text = dti.Tables[0].Rows[0]["PROD_UNIDAD_MEDIDA"].ToString();
                txtCodGru.Text = dti.Tables[0].Rows[0]["GRUP_CODIGO"].ToString();

                ddlCtaContaInv.SelectedValue = dti.Tables[0].Rows[0]["CUE_CODIGO"].ToString();

                txtRefProd.Text = dti.Tables[0].Rows[0]["PROD_REFERENCIA"].ToString();
                txtnumUni.Text = dti.Tables[0].Rows[0]["PROD_NUMERO_UNID"].ToString();
                txtVidUtil.Text = dti.Tables[0].Rows[0]["PROD_VIDAUTIL"].ToString();

                ddlIVA.SelectedValue = dti.Tables[0].Rows[0]["PROD_IVA"].ToString();
                ddlAfecInvent.SelectedValue = dti.Tables[0].Rows[0]["PROD_AFECTA_INVENTARIO"].ToString();
                ddlCambiaDesc.Text = dti.Tables[0].Rows[0]["PROD_CAMBIA_DESCRIPCION"].ToString();

                txtFechIng.Text = dti.Tables[0].Rows[0]["PROD_FECHA_INGRESO"].ToString();
                modot("e");
            }
        }
        catch { }
    }
   
    protected void txtCodGru_TextChanged(object sender, EventArgs e)
    {
        try
        {
            ddlDescGru.SelectedValue = txtCodGru.Text;
        }
        catch
        {
            OKMessageBox1.ShowMessage("No encontrado...");
            ddlDescGru.Text = "";
        }
    }
    protected void ddlDescGru_TextChanged(object sender, EventArgs e)
    {
        try
        {
            txtCodGru.Text = ddlDescGru.SelectedValue;
        }
        catch {}
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {//LOGICA guardado
        string sPVError = "";
        try
        {
            if (modo.Text.Trim().Equals("n"))//es nuevo
            {
                objUsario objUse = (objUsario)Session["usuarios"];
                objGeneral objGen = (objGeneral)Session["servidor"];                

                bool b = (new clsCompras(objGen)).p_ingreso_producto(objUse.SCodigoEmp, objUse.SCodAge, objUse.SCodSuc, objUse.SCodigoUser, txtCod.Text,
                     txtCodRef.Text, txtDesc.Text, txtUniMed.Text, txtCodGru.Text, txtRefProd.Text, txtnumUni.Text, txtVidUtil.Text, ddlIVA.SelectedValue,
                     ddlAfecInvent.SelectedValue, ddlCambiaDesc.SelectedValue, System.DateTime.Now.ToShortDateString(), ddlCtaContaInv.SelectedValue, out sPVError, out sError);

                if (b)
                {
                    if (sPVError.Trim().Length == 0)
                        OKMessageBox1.ShowMessage("Producto nuevo almacenado correctamente");
                    else
                        OKMessageBox1.ShowMessage(sPVError, "MENSAJE BD : GUARDAR PRODUCTO");
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : GUARDAR PRODUCTO");
                }
            }
            else if (modo.Text.Trim().Equals("e"))//es edición
            {
                objUsario objUse = (objUsario)Session["usuarios"];
                objGeneral objGen = (objGeneral)Session["servidor"];
                bool b = (new clsCompras(objGen)).p_modifica_producto(objUse.SCodigoEmp, objUse.SCodAge, objUse.SCodSuc, objUse.SCodigoUser, txtCod.Text,
                     txtCodRef.Text, txtDesc.Text, txtUniMed.Text, txtCodGru.Text, txtRefProd.Text, txtnumUni.Text, txtVidUtil.Text, ddlIVA.SelectedValue,
                     ddlAfecInvent.SelectedValue, ddlCambiaDesc.SelectedValue, txtFechIng.Text, ddlCtaContaInv.SelectedValue, out sPVError, out sError);

                if (b)
                {
                    if (sPVError.Length == 0)
                        OKMessageBox1.ShowMessage("Producto Modificado");
                    else
                        OKMessageBox1.ShowMessage(sPVError, "MENSAJE BD : MODIFICAR PRODUCTO");
                }
                else
                {
                    OKMessageBox1.ShowMessage(sError, "ERROR : MODIFICAR PRODUCTO");
                }

            }
            modot("e");
        }
        catch(Exception ex)
        {
            OKMessageBox1.ShowMessage("" + ex + "Error:" + sPVError + "." + sError,"Exception : GUARDAR PRODUCTO");
        }
    }
    
    void omb_SI2ButtonPressed(object sender, EventArgs args)
    {//LOGICA eliminado
        string sPVError = "";
        try
        {
            if (modo.Text.Trim().Equals("e"))
            {
                objUsario objUse = (objUsario)Session["usuarios"];
                objGeneral objGen = (objGeneral)Session["servidor"];
                bool b = (new clsCompras(objGen)).p_elimina_producto(txtCod.Text, ((objUsario)Session["usuarios"]).SCodigoUser, out sPVError, out sError);

                if (b)
                {
                    if (sPVError.Length == 0)
                    {
                        OKMessageBox1.ShowMessage("Producto Eliminado");
                        btnNuevo_Click(null, null);
                    }
                    else
                    {
                        OKMessageBox1.ShowMessage(sPVError, "MENSAJE BD : ELIMINAR PRODUCTO");
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage("Error:" + sPVError + "." + sError, "Atención");
                }
            }
        }
        catch(Exception ex)
        {
            OKMessageBox1.ShowMessage(""+ ex +"Error:" + sPVError + "." + sError, "Atención");
        }
    }


    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        txtCod.Text = "";
        txtCodRef.Text = "";
        txtDesc.Text = "";
        txtUniMed.Text = "";

        txtRefProd.Text = "";
        txtnumUni.Text = "";
        txtVidUtil.Text = "";

        ddlIVA.SelectedValue = "0";
        ddlAfecInvent.SelectedValue = "0";
        ddlCambiaDesc.Text = "0";

        ddlCtaContaInv.SelectedIndex = 0;

        txtFechIng.Text = System.DateTime.Now.ToShortDateString();

        modot("n");
        lblmensa.Text = "";
        txtFiltro.Text = "";
    }

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        SINOMessageBox1.ShowMessage("¿Está seguro de realizar estos cambios?");
    }

    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        SINOMessageBox2.ShowMessage("¿Desea Eliminar esta información?");
    }

    protected void btnBuscar_Click(object sender, EventArgs e)
    {
        try
        {

            //objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dti;

            if (rnom.Checked)
            {
                //if (txtFiltro.Text.Trim().Length > 2)
                {
                    dti = (new clsCompras(objGen)).p_obtiene_producto("0", txtFiltro.Text, out sError);
                    GridView1.DataSource = dti.Tables[0];
                    GridView1.DataBind();
                    lblmensa.Text = dti.Tables[0].Rows.Count.ToString() + " registro(s) encontrado(s)";
                    //tb.Visible = true;
                }
            }
            else
                if (rcod.Checked)
            {
                //if (txtFiltro.Text.Trim().Length > 2)
                {
                    dti = (new clsCompras(objGen)).p_obtiene_producto(txtFiltro.Text, "", out sError);
                    GridView1.DataSource = dti.Tables[0];
                    GridView1.DataBind();
                    lblmensa.Text = dti.Tables[0].Rows.Count.ToString() + " registro(s) encontrado(s)";
                    //tb.Visible = true;
                }
            }

        }
        catch { }

        if (sError.Length > 0)
            OKMessageBox1.ShowMessage(sError);
    }
}