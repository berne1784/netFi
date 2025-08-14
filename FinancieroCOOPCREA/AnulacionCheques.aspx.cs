using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatos;
using CapaDatosObjetos;
using CapaDeValidacion;

public partial class Default3 : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "C23_F_CAJ_RETCHE_ANULACION";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");

        if (!IsPostBack)
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dti = (new clsInformacion(objGen)).CargarMonedaTipo(objUse.SCodigoEmp, out sError);
            cmbMoneda.DataSource = dti.Tables[0];
            cmbMoneda.DataTextField = "descripcion_moneda";
            cmbMoneda.DataValueField = "CODIGO_MONEDA";
            cmbMoneda.DataBind();
            cmbMoneda_TextChanged(null, null);

            
        }
    }

    private void cargaCheques()
    {
        try
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            string ss = new clsInformacion(objGen).validaAperturaCajaAP(objUse.SCodigoUser, objUse.SCodigoEmp, objUse.SCodSuc, objUse.SCodAge, txtMoneda0.Text, out sError);
            if (ss.Trim().Length == 0)
            {
                OKMessageBox1.ShowMessage("Debe aperturar caja para realizar esta operación.", "Atención");
                lblMensaje.Text = "Atención: Caja NO aperturada. Debe aperturar caja para realizar esta operación.";
                cmdAnula.Visible = false;
                pan.Visible = false;
            }
            else
            {
                DataSet ds = (new clsInformacion(objGen)).seleccionaChequesTransac(objUse.SCodigoEmp, objUse.SCodSuc, objUse.SCodAge, objUse.SCodigoUser, out sError);
                grdCheques.DataSource = ds.Tables[0];
                grdCheques.DataBind();

                grdCheques.Columns[0].Visible = false;
                grdCheques.Columns[2].Visible = false;
                grdCheques.Columns[4].Visible = false;
                grdCheques.Columns[12].Visible = false;
                grdCheques.Columns[13].Visible = false;
                grdCheques.Columns[14].Visible = false;
            }
        }
        catch
        {
            OKMessageBox1.ShowMessage("No se han encontrado cheques para esta transacción.", "Atención");
            Response.Redirect("Default2.aspx");
        }
    }

    protected void cmbMoneda_TextChanged(object sender, EventArgs e)
    {
        try
        {
            txtMoneda0.Text = cmbMoneda.SelectedValue.ToString();
            cargaCheques();
        }
        catch
        {
            txtMoneda0.Focus();
        }

    }



    protected void txtMoneda0_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbMoneda.SelectedValue = txtMoneda0.Text;

        }
        catch
        {
            txtMoneda0.Focus();
        }
    }


    private void aBlanco()
    {
        for (int i = 0; i < grdCheques.Rows.Count; i++)
        {
            grdCheques.Rows[i].BackColor = System.Drawing.Color.White;
        }
    }

    //protected void grdCheques_RowCommand(object sender, GridViewCommandEventArgs e)
    //{
    //    if (e.CommandName == "selecc")
    //    {
    //        int rowNum = int.Parse(e.CommandArgument.ToString());
    //        sele.Text = rowNum.ToString();
    //        aBlanco();
    //        grdCheques.Rows[rowNum].BackColor = System.Drawing.Color.Aqua;
    //    }
    //}
    
    protected void cmdCancelar_Click(object sender, EventArgs e)
    {
        Response.Redirect("Default2.aspx");
    }
    protected void cmdAnula_Click(object sender, EventArgs e)
    {
        bool error = false;
        string spNumTrax = "";
        string sPVError = "";
        string lis = "";
        int cua = 0;
        

        for (int f = 0; f < grdCheques.Rows.Count; f++)
        {
             CheckBox che = (CheckBox)grdCheques.Rows[f].FindControl("ChkCheque");
             if (che.Checked)
             {
                 objUsario objUse = (objUsario)Session["usuarios"];
                 objGeneral objGen = (objGeneral)Session["servidor"];
                 bool b = (new clsTransaccion(objGen)).anulacionChequesEntrega("A", grdCheques.Rows[f].Cells[7].Text, grdCheques.Rows[f].Cells[6].Text, grdCheques.Rows[f].Cells[4].Text, objUse.SCodigoEmp, grdCheques.Rows[f].Cells[0].Text,
                     grdCheques.Rows[f].Cells[2].Text, grdCheques.Rows[f].Cells[12].Text, grdCheques.Rows[f].Cells[10].Text, grdCheques.Rows[f].Cells[13].Text, objUse.SCodigoUser, grdCheques.Rows[f].Cells[14].Text, grdCheques.Rows[f].Cells[8].Text,
                 out spNumTrax, out sPVError, out sError);

                 lis = lis + spNumTrax + ",";
                 cua++;

                 if (!b || sPVError.Trim().Length != 0 || sError.Trim().Length != 0)
                 {
                     error = true;
                     break;
                 }                 
             }
        }
        cargaCheques();
        if (error)
        {
           
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : ANULACION CHEQUES", ""+error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : ANULACION CHEQUES");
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
            if (cua > 0)
            {

                OKMessageBox1.ShowMessage("Transaxión exitosa, con códigos:"+lis);
                cargaCheques();
            }
            else
                OKMessageBox1.ShowMessage("Debe seleccionar algo en la grilla");
        }

       
    }

    protected void ChkCheque_OnCheckedChanged(object sender, EventArgs e)
    {
        aBlanco();
        for (int f = 0; f < grdCheques.Rows.Count; f++)
        {
             CheckBox che = (CheckBox)grdCheques.Rows[f].FindControl("ChkCheque");
             if (che.Checked)
             {
                 grdCheques.Rows[f].BackColor = System.Drawing.Color.Aqua;
             }
        }
    }
}