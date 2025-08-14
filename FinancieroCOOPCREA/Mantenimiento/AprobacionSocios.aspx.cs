using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDeDatos;
using CapaDatosObjetos;
using CapaDeDatosMantenimiento;
using CapaDeValidacion;

public partial class Mantenimiento_AprobacionSocios : System.Web.UI.Page
{
    string sError, PV_Error, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "B43";
    protected void Page_Load(object sender, EventArgs e)
    {
        SINOMessageBox1.SIButtonPressed += new UserControls_SINOMessageBox.SIButtonPressedHandler(omb_SI1ButtonPressed);
        if (!IsPostBack)
        {            
            CalculaFecha();
            ddlEstadoSocios_SelectedIndexChanged(null, null);
            ListarSocios();
        }
    }

    void CalculaFecha()
    {
        try
        {
            txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            DateTime fecha2 = Convert.ToDateTime(txtFechaFinal.Text);
            string fecha = fecha2.AddDays(-int.Parse("15")).ToString("dd/MM/yyyy");
            txtFechaI.Text = fecha;
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CALCULA FECHAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CALCULA FECHAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void ListarSocios()
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            DataSet dt1 = (new clsMantenimiento(objGen)).ListAprobacionSocios(txtFechaI.Text,txtFechaFinal.Text,ddlEstadoSocios.SelectedValue,out PV_Error,out sError);
            if (PV_Error.Length == 0)
            {
                if (sError.Length == 0)
                {
                    grdListaSocios.DataSource = dt1.Tables[0];
                    grdListaSocios.DataBind();
                }
                else
                {
                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CARGAR LISTA DE SOCIOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CARGAR LISTA DE SOCIOS");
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
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CARGAR LISTA DE SOCIOS", PV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CARGAR LISTA DE SOCIOS");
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
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGAR LISTA DE SOCIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CARGAR LISTA DE SOCIOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void ValidaSociosSeleccionados(out string val, out string error)
    {
        val = "";
        error = "";
        try
        {           
            for (int i = 0; i < grdListaSocios.Rows.Count; i++)
            {
                if (((CheckBox)grdListaSocios.Rows[i].FindControl("chkSelecciona")).Checked)
                {
                    val = "1";
                }
            }
            return;
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VALIDAR SOCIOS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VALIDAR SOCIOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
        
    }

    public void ValidaSociosElimina(out string valEli, out string Error)
    {
        valEli = "";
        Error = "";
        try
        {
            for (int i = 0; i < grdListaSocios.Rows.Count; i++)
            {
                if (((CheckBox)grdListaSocios.Rows[i].FindControl("chkSelecciona")).Checked)
                {
                    if (((Label)grdListaSocios.Rows[i].FindControl("lblFechaAprobGRDLISTSOCIOS")).Text.Length == 0 && ((Label)grdListaSocios.Rows[i].FindControl("lblNumActaGRDLISTSOCIOS")).Text.Length == 0)
                    {
                        valEli = "1";
                    }
                }
            }
            return;
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VALIDA DATOS ELIMINA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VALIDA DATOS ELIMINA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    public void ValidaSociosGuardar(out string valG, out string Error)
    {
        valG = "";
        Error = "";
        try
        {
            for (int i = 0; i < grdListaSocios.Rows.Count; i++)
            {
                if (((CheckBox)grdListaSocios.Rows[i].FindControl("chkSelecciona")).Checked)
                {
                    if (((Label)grdListaSocios.Rows[i].FindControl("lblFechaAprobGRDLISTSOCIOS")).Text.Length != 0 && ((Label)grdListaSocios.Rows[i].FindControl("lblNumActaGRDLISTSOCIOS")).Text.Length != 0)
                    {
                        valG = "1";
                    }
                }
            }
            return;
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : VALIDA DATOS ELIMINA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : VALIDA DATOS ELIMINA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }


    void Limpiar()
    {
        txtFechaAprobacion.Text = null;
        txtNumActa.Text = null;
        lblOpcion.Text = null;
    }
    void GuardarSocios()
    {
        try
        {
            objGeneral objGen = (objGeneral)Session["servidor"];
            for (int i = 0; i < grdListaSocios.Rows.Count; i++)
            {
                if (((CheckBox)grdListaSocios.Rows[i].FindControl("chkSelecciona")).Checked)
                {
                    if ((new clsMantenimiento(objGen)).GuardarAprobacioSocios(((Label)grdListaSocios.Rows[i].FindControl("lblCodSocioGRDLISTSOCIOS")).Text,
                                                                                txtFechaAprobacion.Text,txtNumActa.Text,((objUsario)Session["usuarios"]).SCodigoUser,
                                                                                ((objUsario)Session["usuarios"]).SCodigoEmp,lblOpcion.Text,
                                                                                out PV_Error,out sError))
                    {
                        if (PV_Error.Length == 0)
                        {
                            if (lblOpcion.Text == "GRABAR")
                            {
                                OKMessageBox1.ShowMessage("Los Datos se Guardaron Exitosamente...");                                
                            }
                            else
                            {
                                OKMessageBox1.ShowMessage("Los Datos se Eliminaron Exitosamente...");                               
                            }
                        }
                        else
                        {
                            //OKMessageBox1.ShowMessage(PV_Error + "<br>" + "Codigo Socio: " + ((Label)grdListaSocios.Rows[i].FindControl("lblCodSocioGRDLISTSOCIOS")).Text, "MENSAJE BD : GUARDAR DATOS SOCIOS");
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR DATOS SOCIOS", PV_Error, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR DATOS SOCIOS " + "Codigo Socios: " + ((Label)grdListaSocios.Rows[i].FindControl("lblCodSocioGRDLISTSOCIOS")).Text);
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
                      //  OKMessageBox1.ShowMessage(sError + "<br>" + "Codigo Socios: " + ((Label)grdListaSocios.Rows[i].FindControl("lblCodSocioGRDLISTSOCIOS")).Text, "ERROR : GUARDAR DATOS SOCIOS");
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR DATOS SOCIOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR DATOS SOCIOS "+ "Codigo Socios: "+ ((Label)grdListaSocios.Rows[i].FindControl("lblCodSocioGRDLISTSOCIOS")).Text);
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
        }
        catch (Exception ex)
        {
       
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GUARDAR DATOS SOCIO", ""+ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GUARDAR DATOS SOCIOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    void omb_SI1ButtonPressed(object sender, EventArgs args)
    {
        string val, Error1, Error2, valEliSocios;
        lblOpcion.Text = null;
         ValidaSociosSeleccionados(out val, out Error1);
         ValidaSociosElimina(out valEliSocios, out Error2);
         if (val == "1")
         {
             if (Error1.Length == 0)
             {
                 if (valEliSocios == "")
                 {
                     if (Error2.Length == 0)
                     {
                         txtFechaAprobacion.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
                         lblOpcion.Text = "ELIMINAR";
                         GuardarSocios();
                         ListarSocios();
                         Limpiar();
                     }
                     else
                     {
                         
                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDAR SOCIO ELIMINA", Error2, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALIDAR SOCIOS ELIMINA");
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
                     OKMessageBox1.ShowMessage("El Registro que se desea Eliminar No tiene la Fecha Aprobación o Número de Acta...");
                 }
             }
             else
             {
              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDAR DATOS SOCIO", Error1, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALIDAR DATOS SOCIOS");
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
             OKMessageBox1.ShowMessage("No se ha Seleccionado Ningun Registro...");
         }
    }

    protected void btnConsultar_Click(object sender, EventArgs e)
    {
        DateTime date;
        if (txtFechaI.Text.Length != 0 && txtFechaFinal.Text.Length != 0)
        {
            if (DateTime.TryParseExact(txtFechaI.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
            System.Globalization.DateTimeStyles.None, out date) && DateTime.TryParseExact(txtFechaFinal.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
            System.Globalization.DateTimeStyles.None, out date))
            {
                if (Convert.ToDateTime(txtFechaI.Text) < Convert.ToDateTime(txtFechaFinal.Text))
                {
                    ListarSocios();
                }
                else
                {
                    OKMessageBox1.ShowMessage("La Fecha Inicial es Mayor a la Fecha Final...");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("Una de las Fechas no tiene el Formato Correcto...(dd/MM/yyyy)");
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar la Fecha Inicial y la Fecha Final...");
        }
    }
    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        lblOpcion.Text = null;
        string val, Error1, valG, Error2;
        DateTime date;
        if (txtFechaAprobacion.Text.Length != 0)
        {
            if (DateTime.TryParseExact(txtFechaAprobacion.Text, "dd/MM/yyyy", System.Globalization.DateTimeFormatInfo.InvariantInfo,
                System.Globalization.DateTimeStyles.None, out date))
            {
                if (txtNumActa.Text.Length != 0)
                {
                    ValidaSociosSeleccionados(out val, out Error1);
                    ValidaSociosGuardar(out valG, out Error2);
                    if (val == "1")
                    {
                        if (Error1.Length == 0)
                        {
                            if (valG == "")
                            {
                                if (Error2.Length == 0)
                                {
                                    lblOpcion.Text = "GRABAR";
                                    GuardarSocios();
                                    ListarSocios();
                                    Limpiar();
                                }
                                else
                                {
                                  
                                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDAR DATOS SOCIOS GUARDAR", Error2, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                    if (sMensajeErrorAUDI.Length == 0)
                                    {
                                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALIDAR DATOS SOCIOS GUARDAR");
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
                                OKMessageBox1.ShowMessage("El Registro que se desea Guardar ya tiene la Fecha de Aprobación y Número de Acta....");
                            }
                        }
                        else
                        {
                           
                            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDAR DATOS SOCIO", Error1, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                            if (sMensajeErrorAUDI.Length == 0)
                            {
                                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALIDAR DATOS SOCIOS");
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
                        OKMessageBox1.ShowMessage("No se ha Seleccionado Ningun Registro...");
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage("Tiene que Ingresar el Número de Acta...");
                }
            }
            else
            {
                OKMessageBox1.ShowMessage("La Fecha de Aprobación no tiene el Formato Correcto...(dd/MM/yyyy)");
            }
        }
        else
        {
            OKMessageBox1.ShowMessage("Tiene que Ingresar la Fecha de Aprobación...");
        }
    }
    protected void btnEliminar_Click(object sender, EventArgs e)
    {
        SINOMessageBox1.ShowMessage("Esta Seguro de Eliminar los Registros?");
    }
    protected void ddlEstadoSocios_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodEstSocios.Text = ddlEstadoSocios.SelectedValue;
    }

    protected void chkSelecciona_CheckedChanged(object sender, EventArgs e)
    {                    
        for (int i = 0; i < grdListaSocios .Rows.Count; i++)
        {            
            if (((CheckBox)grdListaSocios.Rows[i].FindControl("chkSelecciona")).Checked)
            {
                grdListaSocios.Rows[i].BackColor = System.Drawing.Color.Yellow;
            }
            else
            {
                grdListaSocios.Rows[i].BackColor = System.Drawing.Color.White;
            }
        }
    }
}