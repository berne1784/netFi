using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatos;
using CapaDatosObjetos;
using CapaDeDatosCompras;
using System.IO;
using CapaDeValidacion;

public partial class Default3 : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "M2_ANEXO_TRA";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");
        if (!IsPostBack)
        {
        }
    }
    protected void cmdProcesar_Click(object sender, EventArgs e)
    {
        try
        {
            if (txtFechaInicio.Text.Trim().Length == 0 || txtFechaFinal.Text.Trim().Length == 0)
                return;
            txtFechaInicio_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaInicio.Text);
            txtFechaFinal_CalendarExtender.SelectedDate = Convert.ToDateTime(txtFechaFinal.Text);
            DateTime sFechaI = txtFechaInicio_CalendarExtender.SelectedDate.Value;
            DateTime sFechaF = txtFechaFinal_CalendarExtender.SelectedDate.Value;

            lblMensaje.Text = "";
            string sPvError;
            DataSet dt = (new clsCompras((objGeneral)Session["servidor"])).CargarDatosXML(((objUsario)Session["usuarios"]).SCodigoEmp, sFechaI.ToString(clsVariables.SFormatoFecha),
                                                        sFechaF.ToString(clsVariables.SFormatoFecha), ((objUsario)Session["usuarios"]).SCodigoUser, out sPvError, out sError);
            if (sError.Trim().Length == 0)
            {
                if (sPvError.Trim().Length > 0)
                {
                    OKMessageBox1.ShowMessage(sPvError, "MENSAJE_BD : GENERAR ATS");
                    lblMensaje.Text = sPvError;
                    return;
                }
                string sIP = Request.UserHostAddress;
                string fic = Server.MapPath("~/tmpo/generarxml" + sIP + ".xml");
                try
                {
                    System.IO.File.Delete(fic);
                }
                catch (Exception ex)
                {
                    lblMensaje.Text = "RUTA : " + fic + "</br>" + ex;
                    return;
                }

                System.IO.StreamWriter sw = new System.IO.StreamWriter(fic, true);

                for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
                    sw.WriteLine(dt.Tables[0].Rows[i][0].ToString());

                sw.Close();
                Response.Redirect("~/printxls.aspx?archivo=" + fic);
                lblMensaje.Text = "";
            }
            else
            {
                lblMensaje.Text = sError;
            }
        }
        catch (Exception ex)
        {
           
            lblMensaje.Text = "Exception : GENERAR XML : <br>" + ex + "<br>ERROR : <br> " +sError;
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", " Exception : GENERAR ATS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, " Exception : GENERAR ATS");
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