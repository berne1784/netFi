using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDeDatosContactCenter;
using CapaDatosObjetos;
using System.Data;
using System.Diagnostics;
using CapaDeValidacion;

public partial class ContactCenter_CCAdministraUsuariosCobranza : System.Web.UI.Page
{
    string sError, sPV_Error, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "CC_ADMIN_USUARIOS";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;

            _ListaTipoBandejas(out sMensajeError, out sEtiqueta);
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

            ddlBandejas_SelectedIndexChanged(null, null);
        }
    }

    public void _ListaTipoBandejas(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsContactCenter((objGeneral)Session["servidor"]))._TipoBandejas(((objUsario)Session["usuarios"]).SCodigoEmp, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    ddlBandejas.DataValueField = "codigo_bandeja";
                    ddlBandejas.DataTextField = "nombre_bandeja";

                    ddlBandejas.DataSource = ds.Tables[0];
                    ddlBandejas.DataBind();

                    ddlBandejas_SelectedIndexChanged(null, null);
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : TIPO BANDEJAS";
                    sMensajeError = "";
                }
            }
            else
            {
                sEtiqueta = "ERROR : TIPO BANDEJAS";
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

            sEtiqueta = "Exception : TIPO BANDEJAS";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Numero Linea: " + linea;
        }
    }

    public void _ListaUsuariosCob(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsContactCenter((objGeneral)Session["servidor"]))._AdministradUsuariosCobranza(((objUsario)Session["usuarios"]).SCodigoEmp,"CONSULTA",ddlBandejas.SelectedValue,"-1","A", ((objUsario)Session["usuarios"]).SCodigoUser, out sPV_Error, out sError);
            if (sError.Length == 0)
            {
                if (sPV_Error.Length == 0)
                {
                    grdUsuariosAdmin.DataSource = ds.Tables[0];
                    grdUsuariosAdmin.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : LISTA USUARIOS ADMINISTRACIÓN";
                    sMensajeError = "";
                }
            }
            else
            {
                sEtiqueta = "ERROR : LISTA USUARIOS ADMINISTRACIÓN";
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

            sEtiqueta = "Exception : LISTA USUARIOS ADMINISTRACIÓN";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Numero Linea: " + linea;
        }
    }

    protected void ddlBandejas_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoBandeja.Text = ddlBandejas.SelectedValue;

        string sMensajeError, sEtiqueta;

        _ListaUsuariosCob(out sMensajeError, out sEtiqueta);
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

    protected void btnGuardar_Click(object sender, EventArgs e)
    {
        try
        {
            string MensajeError = "";

            for (int i = 0; i < grdUsuariosAdmin.Rows.Count; i++)
            {

                if ((new clsContactCenter((objGeneral)Session["servidor"]))._GuardaUsuariosCobranza(((objUsario)Session["usuarios"]).SCodigoEmp, "GRABAR", ((Label)grdUsuariosAdmin.Rows[i].FindControl("lblBandejaGRDADMIN")).Text,
                                                 ((Label)grdUsuariosAdmin.Rows[i].FindControl("lblCodigoUsuarioGRDADMIN")).Text,
                                                 ((DropDownList)grdUsuariosAdmin.Rows[i].FindControl("ddlEstadoGRDCC")).SelectedValue,
                                                 ((objUsario)Session["usuarios"]).SCodigoUser, out sPV_Error, out sError))
                {
                    if (sPV_Error.Length != 0)
                    {
                        MensajeError = MensajeError + "MENSAJE BD : GUARDAR <br>" + sPV_Error + "<br>" +
                                              "Código Usuario: " + ((Label)grdUsuariosAdmin.Rows[i].FindControl("lblCodigoUsuarioGRDADMIN")).Text;
                    }
                }
                else
                {
                    MensajeError = MensajeError + "ERROR : GUARDAR <br>" + sPV_Error + "<br>" +
                                              "Código Usuario: " + ((Label)grdUsuariosAdmin.Rows[i].FindControl("lblCodigoUsuarioGRDADMIN")).Text;
                }

            }

            if (MensajeError.Length == 0)
            {
                OKMessageBox1.ShowMessage("La información se guardo exitosamente.");

                string sMensajeError, sEtiqueta;

                _ListaUsuariosCob(out sMensajeError, out sEtiqueta);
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

                return;
            }
            else
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR", MensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR: GUARDAR");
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
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "EXCEPTION: GUARDAR", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI + " linea - " + linea, "Exception: GUARDAR");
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