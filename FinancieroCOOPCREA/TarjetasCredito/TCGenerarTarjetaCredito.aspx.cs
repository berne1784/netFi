using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatosTarjetasCredito;
using CapaDeValidacion;

public partial class TarjetasCredito_TCGenerarTarjetaCredito : System.Web.UI.Page
{
    string sSubCodigo = "ELABO_SOLI_TAR_CRED";
    string sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "TAR_CRED_CREACION_TARJETAS";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            string sMensajeError, sEtiqueta;
            DataTable dt;

            TabContainer1.ActiveTabIndex = 0;

            CargarCredenciales(out sMensajeError, out sEtiqueta);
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

            CargarDatosIniciales("TIPOIDENTIFI",out dt, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ddlTipoIdentificacion.DataValueField = "CODIGO";
                ddlTipoIdentificacion.DataTextField = "DESCRIPCION";

                ddlTipoIdentificacion.DataSource = dt;
                ddlTipoIdentificacion.DataBind();
            }
            else
            {
                if (sEtiqueta == "MENSAJE_WS")
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                    return;
                }
                else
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

            CargarDatosIniciales("NACIONALIDAD", out dt, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ddlNacionalidad.DataValueField = "CODIGO";
                ddlNacionalidad.DataTextField = "DESCRIPCION";

                ddlNacionalidad.DataSource = dt;
                ddlNacionalidad.DataBind();
            }
            else
            {
                if (sEtiqueta == "MENSAJE_WS")
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                    return;
                }
                else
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

            CargarDatosIniciales("SEXO", out dt, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ddlGenero.DataValueField = "CODIGO";
                ddlGenero.DataTextField = "DESCRIPCION";

                ddlGenero.DataSource = dt;
                ddlGenero.DataBind();
            }
            else
            {
                if (sEtiqueta == "MENSAJE_WS")
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                    return;
                }
                else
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

            CargarDatosIniciales("ESTADOCIVIL", out dt, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ddlEstadoCivil.DataValueField = "CODIGO";
                ddlEstadoCivil.DataTextField = "DESCRIPCION";

                ddlEstadoCivil.DataSource = dt;
                ddlEstadoCivil.DataBind();
            }
            else
            {
                if (sEtiqueta == "MENSAJE_WS")
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                    return;
                }
                else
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

            CargarDatosIniciales("INGRESOS", out dt, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ddlTipoIngresos.DataValueField = "CODIGO";
                ddlTipoIngresos.DataTextField = "DESCRIPCION";

                ddlTipoIngresos.DataSource = dt;
                ddlTipoIngresos.DataBind();
            }
            else
            {
                if (sEtiqueta == "MENSAJE_WS")
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                    return;
                }
                else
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

            CargarDatosIniciales("PROFESION", out dt, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ddlProfesion.DataValueField = "CODIGO";
                ddlProfesion.DataTextField = "DESCRIPCION";

                ddlProfesion.DataSource = dt;
                ddlProfesion.DataBind();
            }
            else
            {
                if (sEtiqueta == "MENSAJE_WS")
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                    return;
                }
                else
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

            CargarDatosIniciales("INSTRUCCION", out dt, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ddlNivelAcademico.DataValueField = "CODIGO";
                ddlNivelAcademico.DataTextField = "DESCRIPCION";

                ddlNivelAcademico.DataSource = dt;
                ddlNivelAcademico.DataBind();
            }
            else
            {
                if (sEtiqueta == "MENSAJE_WS")
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                    return;
                }
                else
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

            CargarDatosIniciales("SITUACIONCLIENT", out dt, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ddlSituacionActual.DataValueField = "CODIGO";
                ddlSituacionActual.DataTextField = "DESCRIPCION";

                ddlSituacionActual.DataSource = dt;
                ddlSituacionActual.DataBind();
            }
            else
            {
                if (sEtiqueta == "MENSAJE_WS")
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                    return;
                }
                else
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

            CargarDatosIniciales("TIPOACTIVIDAD", out dt, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ddlActividadEconomica.DataValueField = "CODIGO";
                ddlActividadEconomica.DataTextField = "DESCRIPCION";

                ddlActividadEconomica.DataSource = dt;
                ddlActividadEconomica.DataBind();
            }
            else
            {
                if (sEtiqueta == "MENSAJE_WS")
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                    return;
                }
                else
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
            
            CargarDatosIniciales("PAIS", out dt, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ddlPais.DataValueField = "CODIGO";
                ddlPais.DataTextField = "DESCRIPCION";

                ddlPais.DataSource = dt;
                ddlPais.DataBind();
            }
            else
            {
                if (sEtiqueta == "MENSAJE_WS")
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                    return;
                }
                else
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

            CargarDatosIniciales("PROVINCIAS", out dt, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ddlProvincia.DataValueField = "CODIGO";
                ddlProvincia.DataTextField = "DESCRIPCION";

                ddlProvincia.DataSource = dt;
                ddlProvincia.DataBind();
            }
            else
            {
                if (sEtiqueta == "MENSAJE_WS")
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                    return;
                }
                else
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

            CargarDatosIniciales("CIUDAD", out dt, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ddlCiudad.DataValueField = "CODIGO";
                ddlCiudad.DataTextField = "DESCRIPCION";

                ddlCiudad.DataSource = dt;
                ddlCiudad.DataBind();
            }
            else
            {
                if (sEtiqueta == "MENSAJE_WS")
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                    return;
                }
                else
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

            CargarDatosIniciales("TIPOLOCALI", out dt, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ddlDireccion1.DataValueField = "CODIGO";
                ddlDireccion1.DataTextField = "DESCRIPCION";

                ddlDireccion1.DataSource = dt;
                ddlDireccion1.DataBind();
            }
            else
            {
                if (sEtiqueta == "MENSAJE_WS")
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                    return;
                }
                else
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

            CargarDatosIniciales("TIPOLOCALI", out dt, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ddlDireccion2.DataValueField = "CODIGO";
                ddlDireccion2.DataTextField = "DESCRIPCION";

                ddlDireccion2.DataSource = dt;
                ddlDireccion2.DataBind();
            }
            else
            {
                if (sEtiqueta == "MENSAJE_WS")
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                    return;
                }
                else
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

            CargarDatosIniciales("TIPOLOCALI", out dt, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ddlTelefono1.DataValueField = "CODIGO";
                ddlTelefono1.DataTextField = "DESCRIPCION";

                ddlTelefono1.DataSource = dt;
                ddlTelefono1.DataBind();
            }
            else
            {
                if (sEtiqueta == "MENSAJE_WS")
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                    return;
                }
                else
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

            CargarDatosIniciales("TIPOLOCALI", out dt, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ddlTelefono2.DataValueField = "CODIGO";
                ddlTelefono2.DataTextField = "DESCRIPCION";

                ddlTelefono2.DataSource = dt;
                ddlTelefono2.DataBind();
            }
            else
            {
                if (sEtiqueta == "MENSAJE_WS")
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                    return;
                }
                else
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

            txtBin.Enabled = false;
            CargarDatosIniciales("BIN", out dt, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ddlBin.DataValueField = "CODIGO";
                ddlBin.DataTextField = "DESCRIPCION";

                ddlBin.DataSource = dt;
                ddlBin.DataBind();

                ddlBin_SelectedIndexChanged(null, null);
            }
            else
            {
                if (sEtiqueta == "MENSAJE_WS")
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                    return;
                }
                else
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

            txtAfinidad.Enabled = false;
            CargarDatosIniciales("AFINIDADES", out dt, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ddlAfinidad.DataValueField = "CODIGO";
                ddlAfinidad.DataTextField = "DESCRIPCION";

                ddlAfinidad.DataSource = dt;
                ddlAfinidad.DataBind();

                ddlAfinidad_SelectedIndexChanged(null, null);
            }
            else
            {
                if (sEtiqueta == "MENSAJE_WS")
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                    return;
                }
                else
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

            txtCodigoVendedor.Enabled = false;
            CargarDatosIniciales("VENDEDORES", out dt, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ddlVendedor.DataValueField = "CODIGO";
                ddlVendedor.DataTextField = "DESCRIPCION";

                ddlVendedor.DataSource = dt;
                ddlVendedor.DataBind();

                ddlVendedor_SelectedIndexChanged(null, null);
            }
            else
            {
                if (sEtiqueta == "MENSAJE_WS")
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                    return;
                }
                else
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

            txtModoDebito.Enabled = false;
            CargarDatosIniciales("FORMACOBRO", out dt, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                ddlModoDebito.DataValueField = "CODIGO";
                ddlModoDebito.DataTextField = "DESCRIPCION";

                ddlModoDebito.DataSource = dt;
                ddlModoDebito.DataBind();

                ddlModoDebito_SelectedIndexChanged(null, null);
            }
            else
            {
                if (sEtiqueta == "MENSAJE_WS")
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                    return;
                }
                else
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
        }
    }

    private void CargarCredenciales(out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        string sError, sPVError;

        try
        {
            DataSet ds = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).CargarCredenciales("1",out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    lblURL.Text = ds.Tables[0].Rows[0]["URL"].ToString();
                    lblUsuario.Text = ds.Tables[0].Rows[0]["USUARIO"].ToString();
                    lblContrasena.Text = ds.Tables[0].Rows[0]["CONTRASENA"].ToString();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : CREDENCIALES";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : CREDENCIALES";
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

            sEtiqueta = "Exception : CREDENCIALES";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void CargarDatosIniciales(string sParametroGrupo, out DataTable dt,out string sMensajeError, out string sEtiqueta)
    {
        dt = null;

        sEtiqueta = "";
        sMensajeError = "";

        string sRespuesta = "";

        DataTable dataSDTDATOS = new DataTable();

        dataSDTDATOS.Columns.Add(new DataColumn("CODIGO"));
        dataSDTDATOS.Columns.Add(new DataColumn("DESCRIPCION"));

        try
        {
            (new clsWSCaptec())._ConsumirWebServices(lblURL.Text + "servicio_tarjeta_principal.php?wsdl", lblUsuario.Text, lblContrasena.Text, "BuscaCatalogo", "grupo", sParametroGrupo,
                                                 out sRespuesta, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                int iposY = 0;
                int iposX = 0;

                iposX = sRespuesta.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
                iposY = sRespuesta.IndexOf("</return>");

                sRespuesta = sRespuesta.Substring(iposX, iposY - iposX);

                char[] delimiterChars = { '/' };
                string[] words = sRespuesta.Split(delimiterChars);

                char[] sCharsVal = { '|' };
                string[] sCharsVerificarVal = words[0].Split(sCharsVal);

                if (sCharsVerificarVal.Length != 1)
                {
                    for (int i = 0; i < words.Length; i++)
                    {
                        char[] sChars = { '|' };
                        string[] sCharsVerificar = words[i].Split(sChars);

                        DataRow dw = dataSDTDATOS.NewRow();

                        dw["CODIGO"] = sCharsVerificar[0].Trim();
                        dw["DESCRIPCION"] = words[i].Trim();

                        dataSDTDATOS.Rows.Add(dw);
                    }

                    dt = dataSDTDATOS;
                }
                else
                {
                    sEtiqueta = "MENSAJE_WS";
                    sMensajeError = sRespuesta;
                }
            }
            else
            {
                return; 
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

            sEtiqueta = "DATOS INICIALES";
            sMensajeError = "Ha ocurrido un error al momento de procesar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }
   
    #region GUARDAR TRAMAS
    private void GuardarTramasEntrada(string sIdentificaccion, string sMetodoCadena, string sCadena, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;
        
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            if ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).GuardaTramaEntrada(((objUsario)Session["usuarios"]).SCodigoEmp, 
                                                                                        ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                                        sIdentificaccion,sMetodoCadena,sCadena, out sPVError, out sError))
            {
                if (sPVError.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : GUARDAR TRAMAS ENTRADA";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : GUARDAR TRAMAS ENTRADA";
                sMensajeError = sError;
            }
        }
        catch(Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiqueta = "GIARDAR TRAMAS ENTRADA";
            sMensajeError = "Ha ocurrido un error al momento de procesar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void GuardarTramasSalida(string sIdentificaccion, string sMetodoCadena, string sCadena, string sMensajeErrorTrama, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            if ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).GuardaTramaSalida(((objUsario)Session["usuarios"]).SCodigoEmp,
                                                                                        ((objUsario)Session["usuarios"]).SCodigoUser, ((objUsario)Session["usuarios"]).SNombreMaquina,
                                                                                        sIdentificaccion, sMetodoCadena, sCadena,sMensajeErrorTrama, "-1","-1",out sPVError, out sError))
            {
                if (sPVError.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : GUARDAR TRAMAS SALIDA";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : GUARDAR TRAMAS SALIDA";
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

            sEtiqueta = "GIARDAR TRAMAS SALIDA";
            sMensajeError = "Ha ocurrido un error al momento de procesar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }
    #endregion


    #region CONSULTAR CLIENTE
    private void ConsultarClienteTarjeta(string sIdentificacion, out string sMensaje,out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";
        sMensaje = "";

        string sRespuesta;

        try
        {
            (new clsWSCaptec())._ConsumirWebServices(lblURL.Text + "servicio_tarjeta_principal.php?wsdl", lblUsuario.Text, lblContrasena.Text, "BuscaClientePrincipal", "cedula", sIdentificacion,
                                                     out sRespuesta, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                int iposY = 0;
                int iposX = 0;

                iposX = sRespuesta.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
                iposY = sRespuesta.IndexOf("</return>");

                sRespuesta = sRespuesta.Substring(iposX, iposY - iposX);

                char[] delimiterChars = { '/' };
                string[] words = sRespuesta.Split(delimiterChars);

                char[] sChars = { '|' };
                string[] sCharsVerificar = words[0].Split(sChars);

                if (sCharsVerificar.Length != 1)
                {
                    if (sCharsVerificar[0].Length == 0)
                        sMensaje = "Código del cliente<br>";
                    else
                        lblCodigoSocioTarjeta.Text = sCharsVerificar[0];//--Codigo Cliente

                    if (sCharsVerificar[1].Length == 0)
                        sMensaje = sMensaje + "Estado del cliente<br>";
                    else
                        lblEstado.Text = sCharsVerificar[1];//--Estado

                    if (sCharsVerificar[2].Length == 0)
                        sMensaje = sMensaje + "Tipo identificación<br>";
                    else
                        ddlTipoIdentificacion.Text = sCharsVerificar[2];//--Tipo Identificacion

                    //***RECUPERAMOS LOS DATOS.
                    /*ddlTipoIdentificacion.Text
                        txtIdentificacion.Text
                        txtPrimerNombre.Text
                        txtSegundoNombre.Text
                        txtPrimerApellido.Text
                        txtSegundoApellido.Text
                        ddlGenero.SelectedValue
                        txtFechaNacimiento.Text
                        ddlEstadoCivil.SelectedValue
                        txtCorreoElectronico.Text
                        ddlProfesion.SelectedValue
                        ddlNivelAcademico.SelectedValue
                        ddlSituacionActual.SelectedValue
                        ddlActividadEconomica.SelectedValue
                        ddlNacionalidad.SelectedValue
                        ddlPais.SelectedValue
                        ddlProvincia.SelectedValue
                        ddlCiudad.SelectedValue
                    ddlDireccion1.SelectedValue
                        txtDireccion1.Text
                        ddlDireccion2.SelectedValue
                        txtDireccion2.Text
                        ddlTelefono1.SelectedValue
                        txtTelefono1.Text
                        ddlTelefono2.SelectedValue
                        txtTelefono2
                    */




                    if (sCharsVerificar[3].Length == 0)
                        sMensaje = sMensaje + "Número de identificación<br>";
                    else
                        txtIdentificacion.Text = sCharsVerificar[3];//--Numero Identificacion

                    if (sCharsVerificar[4].Length == 0)
                        sMensaje = sMensaje + "Primer nombre<br>";
                    else
                        txtPrimerNombre.Text = sCharsVerificar[4];//--Primer Nombre

                    if (sCharsVerificar[5].Length == 0)
                        sMensaje = sMensaje + "Segundo nombre<br>";
                    else
                        txtSegundoNombre.Text = sCharsVerificar[5];//--Segundo Nombre

                    if (sCharsVerificar[6].Length == 0)
                        sMensaje = sMensaje + "Primer apellido<br>";
                    else
                        txtPrimerApellido.Text = sCharsVerificar[6];//--Primer Apellido

                    if (sCharsVerificar[7].Length == 0)
                        sMensaje = sMensaje + "Segundo apellido<br>";
                    else
                        txtSegundoApellido.Text = sCharsVerificar[7];//--Segundo Apellido

                    lblHeaderSocioCod.Text = txtCodigoSocio.Text;
                    lblHeaderClienteCod.Text = sCharsVerificar[0];
                    lblHeaderNombre.Text = sCharsVerificar[4] +" "+ sCharsVerificar[5] + " "+ sCharsVerificar[6] + " "+ sCharsVerificar[7];

                    try
                    {
                        if (sCharsVerificar[8].Length == 0)
                            sMensaje = sMensaje + "Genero<br>";
                        else
                            ddlGenero.SelectedValue = sCharsVerificar[8];//--Genero
                    }
                    catch (Exception ex)
                    {
                        sMensaje = sMensaje + "El código del genero no existe o es incorrecto Codigo: "+ sCharsVerificar[8] + "<br>";
                    }

                    if (sCharsVerificar[9].Length == 0)
                        sMensaje = sMensaje + "Fecha nacimiento<br>";
                    else
                        txtFechaNacimiento.Text = sCharsVerificar[9];//--Fecha Nacimiento

                    try
                    {
                        if (sCharsVerificar[10].Length == 0)
                            sMensaje = sMensaje + "Estado Civil<br>";
                        else
                            ddlEstadoCivil.SelectedValue = sCharsVerificar[10];//--Codigo Estado Civil
                    }
                    catch (Exception ex)
                    {
                        sMensaje = sMensaje + "El código del estado civil no existe o es incorrecto. Codigo: " + sCharsVerificar[10] + "<br>";
                    }


                    if (sCharsVerificar[11].Length == 0)
                        sMensaje = sMensaje + "Correo electrónico<br>";
                    else
                        txtCorreoElectronico.Text = sCharsVerificar[11];//--Correo electronico

                    try
                    {
                        if (sCharsVerificar[12].Length == 0)
                            sMensaje = sMensaje + "Profesión<br>";
                        else
                            ddlProfesion.SelectedValue = sCharsVerificar[12];//--Codigo Profesion
                    }
                    catch (Exception ex)
                    {
                        sMensaje = sMensaje + "El código de profesión no existe o es incorrecto. Codigo: " + sCharsVerificar[12] + "<br>";
                    }


                    try
                    {
                        if (sCharsVerificar[13].Length == 0)
                            sMensaje = sMensaje + "Nivel academico<br>";
                        else
                            ddlNivelAcademico.SelectedValue = sCharsVerificar[13];//--Codigo Nivel Academico
                    }
                    catch (Exception ex)
                    {
                        sMensaje = sMensaje + "El código del nivel academico no existe o es incorrecto. Codigo: " + sCharsVerificar[13] + "<br>";
                    }


                    try
                    {
                        if (sCharsVerificar[14].Length == 0)
                            sMensaje = sMensaje + "Situacion actual<br>";
                        else
                            ddlSituacionActual.SelectedValue = sCharsVerificar[14];//--Codigo Situacion Actual
                    }
                    catch (Exception ex)
                    {
                        sMensaje = sMensaje + "El código de situación actual no existe o es incorrecto. Codigo: " + sCharsVerificar[14] + "<br>";
                    }

                    try
                    {
                        if (sCharsVerificar[15].Trim().Length == 0)
                            sMensaje = sMensaje + "Actividad económica<br>";
                        else
                            ddlActividadEconomica.SelectedValue = sCharsVerificar[15];//--Codigo actividad economica
                    }
                    catch (Exception ex)
                    {
                        sMensaje = sMensaje + "El código de actividad económica no existe o es incorrecto. Codigo: " + sCharsVerificar[15] + "<br>";
                    }

                    try
                    {
                        if (sCharsVerificar[16].Trim().Length == 0)
                            sMensaje = sMensaje + "Nacionalidad<br>";
                        else
                            ddlNacionalidad.SelectedValue = sCharsVerificar[16];//--Codigo Nacionalidad
                    }
                    catch (Exception ex)
                    {
                        sMensaje = sMensaje + "El código de nacionalidad no existe o es incorrecto. Codigo: " + sCharsVerificar[15] + "<br>";
                    }


                    try
                    {
                        if (sCharsVerificar[17].Length == 0)
                            sMensaje = sMensaje + "País<br>";
                        else
                            ddlPais.SelectedValue = sCharsVerificar[17];//--Codigo Pais
                    }
                    catch (Exception ex)
                    {
                        sMensaje = sMensaje + "El código de país no existe o es incorrecto. Codigo: " + sCharsVerificar[16] + "<br>";
                    }

                    try
                    {
                        if (sCharsVerificar[18].Length == 0)
                            sMensaje = sMensaje + "Provincia<br>";
                        else
                            ddlProvincia.SelectedValue = sCharsVerificar[18];//--Codigo Provincia
                    }
                    catch (Exception ex)
                    {
                        sMensaje = sMensaje + "El código de provincia no existe o es incorrecto. Codigo: " + sCharsVerificar[17] + "<br>";
                    }

                    try
                    {
                        if (sCharsVerificar[19].Length == 0)
                            sMensaje = sMensaje + "Ciudad<br>";
                        else
                            ddlCiudad.SelectedValue = sCharsVerificar[19];//--Codigo Ciudad
                    }
                    catch (Exception ex)
                    {
                        sMensaje = sMensaje + "El código de ciudad no existe o es incorrecto. Codigo: " + sCharsVerificar[18] + "<br>";
                    }
                }
                else
                {
                    sMensajeError = sRespuesta;
                }
            }
            else
            {
                return;
            }
        }
        catch(Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            sEtiqueta = "EXCEPTION";
            sMensajeError = "Ha ocurrido un error al momento de procesar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }    
    #endregion

    #region REGISTAR CLIENTE
    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("TCGenerarTarjetaCredito.aspx");
    }

    private void CargarCuentasSocios(string sCodigoSocio, out string sMensajeError, out string sEtiqueta)
    {
        sEtiqueta = "";
        sMensajeError = "";

        string sError, sPVError;

        try
        {
            DataSet ds = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).CuentasSocios(sCodigoSocio,out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    ddlCuentasSocio.DataValueField = "cuen_numero_cuenta";
                    ddlCuentasSocio.DataTextField = "cuen_nombre";

                    ddlCuentasSocio.DataSource = ds.Tables[0];
                    ddlCuentasSocio.DataBind();
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : CUENTAS SOCIOS";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : CUENTAS SOCIOS";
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

            sEtiqueta = "Exception : CUENTAS SOCIOS";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    private void BuscaDatosSocio(out string sMensaje,out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;

        sMensaje = "";
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            DataSet ds = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).DatosSocio(txtCodigoSocio.Text,((objUsario)Session["usuarios"]).SCodigoEmp,out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    ddlTipoIdentificacion.SelectedValue = ds.Tables[0].Rows[0]["CODIGO_IDENTIFICACION"].ToString();
                    txtIdentificacion.Text = ds.Tables[0].Rows[0]["MCLI_NUMERO_ID"].ToString();

                    ConsultarClienteTarjeta(txtIdentificacion.Text, out sMensaje, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length != 0)
                    {
                        if (sMensajeError.Trim() == "NO EXISTE CLIENTE")
                        {
                            txtPrimerApellido.Text = ds.Tables[0].Rows[0]["MCLI_APELLIDO_PAT"].ToString();
                            txtSegundoApellido.Text = ds.Tables[0].Rows[0]["MCLI_APELLIDO_MAT"].ToString();
                            txtPrimerNombre.Text = ds.Tables[0].Rows[0]["NOMBRE1"].ToString();
                            txtSegundoNombre.Text = ds.Tables[0].Rows[0]["NOMBRE2"].ToString();
                            txtFechaNacimiento.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["MCLI_FECNACI"].ToString()).ToString("yyyy-MM-dd");
                            txtCorreoElectronico.Text = ds.Tables[0].Rows[0]["email"].ToString();
                            ddlEstadoCivil.SelectedValue = ds.Tables[0].Rows[0]["estado_civil"].ToString();
                            ddlGenero.SelectedValue = ds.Tables[0].Rows[0]["mcli_sexo"].ToString();
                            txtToalIngresos.Text = ds.Tables[0].Rows[0]["total_ingresos"].ToString();


                            sMensaje = sMensajeError;
                            sMensajeError = "";
                        }
                        else
                        {
                            if (sEtiqueta == "EXCEPTION")
                            {
                                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                                if (sMensajeErrorAUDI.Length == 0)
                                {
                                    sEtiqueta = "EXCEPTION: ConsultarClienteTarjeta";
                                    sMensajeError = sMensajeAUDI;
                                    return;
                                }
                                else
                                {
                                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                                    return;
                                }
                            }
                            else
                                return;
                        }
                    }
                    else
                    {
                        return;
                        //OKMessageBox1.ShowMessage("Por favor actualizar la siguente información<br>" + sMensaje);
                    }
                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : DATOS SOCIO";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : DATOS SOCIO";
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

            sEtiqueta = "Exception : DATOS SOCIO";
            sMensajeError = "Ha ocurrido un error al momento de recuperar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }

    protected void btnBuscarSocio_Click(object sender, EventArgs e)
    {
        Iframe1.Attributes.Add("src", "~/ListadoSocioPopupIngre.aspx?tipo=1");
        ModalPopupExtender1.OnOkScript = "NewExpanseOkayi()";
        ModalPopupExtender1.OnCancelScript = "Cancelari()";
        ModalPopupExtender1.Show();
    }

    protected void btnDatosSocio_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta, sMensaje;

        r2d2 rd = new r2d2();
        List<string> L = rd.sith(txtCodigoSocio.Text);
        txtCodigoSocio.Text = L[0].ToString();

        BuscaDatosSocio(out sMensaje,out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", sEtiqueta, sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, sEtiqueta);
                sMensajeError = sMensajeAUDI;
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
            CargarCuentasSocios(txtCodigoSocio.Text, out sMensajeError, out sEtiqueta);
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

            if (sMensaje.Length != 0)
                OKMessageBox1.ShowMessage(sMensaje);
        }

        CargarDatosInvestigacion(out sMensajeError, out sEtiqueta);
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
            //return;
        }

        tarjetasSocios(txtIdentificacion.Text, out sMensajeError, out sEtiqueta);
        if (sMensajeError.Length != 0)
        {
            if (sEtiqueta == "MENSAJE_WS")
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }
            else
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
    }

    protected void btnCrearCliente_Click(object sender, EventArgs e)
    {
        string sDatos = "", sCodigoCliente, sMensajeErrorWebServices, sPVError, sError, sMensajeError, sEtiqueta;

        try
        {
            if (ddlCuentasSocio.SelectedValue.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe la cuenta del socio. Verifique la información");
                return;
            }

            if (txtToalIngresos.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que ingresar el total de ingresos.");
                return;
            }


            sDatos = ddlTipoIdentificacion.SelectedValue + "|";//-- TIPO IDENTIFICACION|
            sDatos = sDatos + txtIdentificacion.Text + "|";//-- NUMERO IDENTIFICACION|
            sDatos = sDatos + txtPrimerNombre.Text + "|";//--  PRIMER NOMBRE|
            sDatos = sDatos + txtSegundoNombre.Text + "|";//-- SEGUNDO NOMBRE|
            sDatos = sDatos + txtPrimerApellido.Text + "|";//-- PRIMER APELLIDO|
            sDatos = sDatos + txtSegundoApellido.Text + "|";//-- SEGUNDO APELLIDO|
            sDatos = sDatos + ddlGenero.SelectedValue + "|";//-- CODIGO GENERO|
            sDatos = sDatos + txtFechaNacimiento.Text + "|";//-- FECHA NACIMIENTO|
            sDatos = sDatos + ddlEstadoCivil.SelectedValue + "|";//-- CODIGO ESTADO CIVIL|
            sDatos = sDatos + ddlNacionalidad.SelectedValue + "|";//-- COD NACIONALIDAD|
            sDatos = sDatos + ddlActividadEconomica.SelectedValue + "|";//-- COD ACTIVIDAD ECONOMICA|
            sDatos = sDatos + ddlTipoIngresos.SelectedValue + "|";//-- COD TABLA INGRESO|
            sDatos = sDatos + ((objUsario)Session["usuarios"]).SCodSuc + "|";//-- CODIGO OFICINA|
            sDatos = sDatos + ddlCiudad.SelectedValue + "|";//-- COD CIUDAD|
            sDatos = sDatos + ((objUsario)Session["usuarios"]).SCodSuc + "|";//-- COD ENTREGA TARJETA|
            sDatos = sDatos + ((objUsario)Session["usuarios"]).SCodSuc + "|";//-- COD ENTREGA ESTADO CUENTA|
            sDatos = sDatos + ddlDireccion1.SelectedValue + "|";//-- COD DIRECCION 1|
            sDatos = sDatos + txtDireccion1.Text + "|";//-- DIRECCION 1|
            sDatos = sDatos + ddlTelefono1.SelectedValue + "|";//-- COD TELEFONO 1|
            sDatos = sDatos + txtTelefono1.Text + "|";//-- NUMERO TELEFONO 1|
            sDatos = sDatos + ddlDireccion2.SelectedValue + "|";//-- COD DIRECCION 2|
            sDatos = sDatos + txtDireccion2.Text + "|";//-- DIRECCION 2|
            sDatos = sDatos + ddlTelefono2.SelectedValue + "|";//-- COD TELEFONO 2|
            sDatos = sDatos + txtTelefono2.Text + "|";//-- NUMERO TELEFONO 2|
            sDatos = sDatos + txtCorreoElectronico.Text + "|";//-- EMAIL|
            sDatos = sDatos + txtToalIngresos.Text + "|";//-- TOTAL INGRESOS|
            sDatos = sDatos + ddlCuentasSocio.SelectedValue;//-- NUMERO CUENTA.

            //---GUARDAMOS LA TRAMA ENTRADA AL WEB SERVICES
            GuardarTramasEntrada(txtIdentificacion.Text, "SOLICITUD", sDatos, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }
            //---

            if ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).GuardarSolicitud("GRABAR", ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoUser, ddlTipoIdentificacion.SelectedValue,
                                                                                        txtIdentificacion.Text, txtPrimerNombre.Text, txtSegundoNombre.Text, txtPrimerApellido.Text, txtSegundoApellido.Text,
                                                                                        ddlGenero.SelectedValue, txtFechaNacimiento.Text, ddlEstadoCivil.SelectedValue, ddlNacionalidad.SelectedValue, ddlActividadEconomica.SelectedValue,
                                                                                        ddlTipoIngresos.SelectedValue, ((objUsario)Session["usuarios"]).SCodSuc, ddlCiudad.SelectedValue, ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodSuc,
                                                                                        ddlDireccion1.SelectedValue, txtDireccion1.Text, ddlTelefono1.SelectedValue, txtTelefono1.Text, ddlDireccion2.SelectedValue, txtDireccion2.Text,
                                                                                        ddlTelefono2.SelectedValue, txtTelefono2.Text, txtCorreoElectronico.Text, txtToalIngresos.Text, ddlCuentasSocio.SelectedValue,"SOLICITUD", sDatos, ((objUsario)Session["usuarios"]).SNombreMaquina,

                                                                                        //--DATOS WEB SERVICES
                                                                                        lblURL.Text + "servicio_tarjeta_principal.php?wsdl", lblUsuario.Text, lblContrasena.Text, sDatos, out sCodigoCliente, out sMensajeErrorWebServices,
                                                                                        out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    if (sMensajeErrorWebServices.Length == 0)
                    {
                        GuardarTramasSalida(txtIdentificacion.Text, "SOLICITUD", sDatos, "RESPUESTA : CLIENTE REGISTRADO " + "CODIGO CLIENTE: " + sCodigoCliente , out sMensajeError, out sEtiqueta);
                        if (sMensajeError.Length != 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                            return;
                        }

                        lblCodigoSocioTarjeta.Text = sCodigoCliente;
                        OKMessageBox1.ShowMessage("CLIENTE REGISTRADO");
                    }
                    else
                    {
                        GuardarTramasSalida(txtIdentificacion.Text, "SOLICITUD", sDatos, "MENSAJE CAPTEC: " + sMensajeErrorWebServices, out sMensajeError, out sEtiqueta);
                        if (sMensajeError.Length != 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                            return;
                        }

                        OKMessageBox1.ShowMessage(sMensajeErrorWebServices, "MENSAJE CAPTEC");
                    }
                }
                else
                {
                    GuardarTramasSalida(txtIdentificacion.Text, "SOLICITUD", sDatos, "MENSAJE_BD: REGISTRAR CLIENTE " + sPVError, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length != 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                        return;
                    }

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : REGISTRAR CLIENTE", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : REGISTRAR CLIENTE");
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
                GuardarTramasSalida(txtIdentificacion.Text, "SOLICITUD", sDatos, "ERROR: REGISTRAR CLIENTE " + sError, out sMensajeError, out sEtiqueta);
                if (sMensajeError.Length != 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                    return;
                }
                
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : REGISTRAR CLIENTE", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : REGISTRAR CLIENTE");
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

            GuardarTramasSalida(txtIdentificacion.Text, "SOLICITUD", sDatos, "Exception: REGISTRAR CLIENTE " + ex.Message + " linea " + linea, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CREA CLIENTE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CREA CLIENTE");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    #endregion


    #region CREAR TARJETA
    protected void ddlBin_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtBin.Text = ddlBin.SelectedValue;
    }

    protected void ddlVendedor_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtCodigoVendedor.Text = ddlVendedor.SelectedValue;
    }

    protected void ddlAfinidad_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtAfinidad.Text = ddlAfinidad.SelectedValue;
    }

    protected void ddlModoDebito_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtModoDebito.Text = ddlModoDebito.SelectedValue;
    }

    private void ActualizarTarjeta(string sSecuenciaCoop, string sNumeroTarjeta, out string sMensajeError, out string sEtiqueta)
    {
        string sPVError, sError;
        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            if ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).ActualizaTarjeta(((objUsario)Session["usuarios"]).SCodigoEmp, sSecuenciaCoop,sNumeroTarjeta, out sPVError, out sError))
            {
                if (sPVError.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : ACTUALIZAR TARJETA";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : ACTUALIZAR TARJETA";
                sMensajeError = sError;
            }
        }
        catch(Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : ACTUALIZAR TARJETA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : ACTUALIZAR TARJETA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    protected void btnCrearTajeta_Click(object sender, EventArgs e)
    {
        string sMensajeError, sEtiqueta, sDatos = "", sPVError, sError, sMensaje, sMensajeErrorWebServices, sNumeroTarjeta, sSecuenciaCoop;

        try
        {
            if (lblCodigoSocioTarjeta.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el codigo del cliente. Verifique la información.");
                return;
            }

            if (txtCodigoSocio.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe el código del socio.");
                return;
            }

            if (ddlCuentasSocio.SelectedValue.Length == 0)
            {
                OKMessageBox1.ShowMessage("No existe la cuenta del socio.");
                return;
            }

            if (txtNombreNuevoPlastico.Text.Length == 0 || txtCodigoVendedor.Text.Length == 0 || txtBin.Text.Length == 0 || txtAfinidad.Text.Length == 0 ||
                txtCupo.Text.Length == 0 || txtModoDebito.Text.Length == 0)
            {
                OKMessageBox1.ShowMessage("Tiene que completar la información de la tarjeta. Verifique los datos");
                return;
            }


            sDatos = lblCodigoSocioTarjeta.Text + "|" + ((objUsario)Session["usuarios"]).SCodSuc + "|" + txtCodigoVendedor.Text + "|" + txtNombreNuevoPlastico.Text +
                  "|" + txtBin.Text + "|" + txtAfinidad.Text + "|" + txtCupo.Text + "|" + txtModoDebito.Text;


            //---GUARDAMOS LA TRAMA ENTRADA AL WEB SERVICES
            GuardarTramasEntrada(txtIdentificacion.Text, "CREAR TARJETA", sDatos, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }
            //---


            if ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).CrearTarjeta("GRABAR", ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodSuc, ((objUsario)Session["usuarios"]).SCodigoUser, txtCodigoSocio.Text, lblCodigoSocioTarjeta.Text,
                                                                                                    ((objUsario)Session["usuarios"]).SCodSuc, txtCodigoVendedor.Text, txtNombreNuevoPlastico.Text, txtBin.Text, txtAfinidad.Text, txtCupo.Text,
                                                                                                    txtModoDebito.Text, "0000", ddlCuentasSocio.SelectedValue, ((objUsario)Session["usuarios"]).SNombreMaquina,ddlFormaPago.SelectedValue,

                                                                                                    //--DATOS WEB SERVICES
                                                                                                    lblURL.Text + "servicio_tarjeta_principal.php?wsdl", lblUsuario.Text, lblContrasena.Text, sDatos, out sNumeroTarjeta, out sMensaje, out sMensajeErrorWebServices,
                                                                                                    out sSecuenciaCoop, out sPVError, out sError))
            {
                if (sPVError.Length == 0)
                {
                    if (sMensajeErrorWebServices.Length == 0)
                    {
                        GuardarTramasSalida(txtIdentificacion.Text, "CREAR TARJETA", sDatos, sMensaje + " SEC: " + sSecuenciaCoop, out sMensajeError, out sEtiqueta);
                        if (sMensajeError.Length != 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                            return;
                        }

                        ActualizarTarjeta(sSecuenciaCoop, sNumeroTarjeta, out sMensajeError, out sEtiqueta);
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

                        OKMessageBox1.ShowMessage(sMensaje);
                        tarjetasSocios(txtIdentificacion.Text, out sMensajeError, out sEtiqueta);
                        if (sMensajeError.Length != 0)
                        {
                            if (sEtiqueta == "MENSAJE_WS")
                            {
                                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                                return;
                            }
                            else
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
                    }
                    else
                    {
                        GuardarTramasSalida(txtIdentificacion.Text, "CREAR TARJETA", sDatos, "MENSAJE WS " + sMensajeErrorWebServices, out sMensajeError, out sEtiqueta);
                        if (sMensajeError.Length != 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                            return;
                        }

                        OKMessageBox1.ShowMessage(sMensajeErrorWebServices, "MENSAJE WS");
                    }
                }
                else
                {
                    GuardarTramasSalida(txtIdentificacion.Text, "CREAR TARJETA", sDatos, "MENSAJE_BD : CREAR TARJETA " + sPVError, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length != 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                        return;
                    }

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : CREAR TARJETA", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : CREAR TARJETA");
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
                if (sError.Length == 0)
                {
                    if (sMensajeErrorWebServices.Length != 0)
                    {
                        GuardarTramasSalida(txtIdentificacion.Text, "CREAR TARJETA", sDatos, "MENSAJE WS " + sMensajeErrorWebServices, out sMensajeError, out sEtiqueta);
                        if (sMensajeError.Length != 0)
                        {
                            OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                            return;
                        }

                        OKMessageBox1.ShowMessage(sMensajeErrorWebServices, "MENSAJE WS");
                    }
                }
                else
                {
                    GuardarTramasSalida(txtIdentificacion.Text, "CREAR TARJETA", sDatos, "ERROR : CREAR TARJETA" + sError, out sMensajeError, out sEtiqueta);
                    if (sMensajeError.Length != 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                        return;
                    }

                    (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : CREAR TARJETA", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                    if (sMensajeErrorAUDI.Length == 0)
                    {
                        OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : CREAR TARJETA");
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
        catch (Exception ex)
        {
            StackTrace st = new StackTrace(ex, true);
            StackFrame frame = st.GetFrame(st.FrameCount - 1);

            string fileName = frame.GetFileName();
            string nombreMetodo = frame.GetMethod().DeclaringType.Name;
            int linea = frame.GetFileLineNumber();
            int columna = frame.GetFileColumnNumber();
            int codigo = frame.GetHashCode();

            GuardarTramasSalida(txtIdentificacion.Text, "CREAR TARJETA", sDatos, "Exception : CREAR TARJETA" + ex.Message, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
                return;
            }

            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CREA TARJETA", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : CREA TARJETA");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }

    private void tarjetasSocios(string sCedulaSocio, out string sMensajeError, out string sEtiqueta)
    {
        string Respuestas;

        sEtiqueta = "";
        sMensajeError = "";

        try
        {
            (new clsWSCaptec())._ConsumirWebServices(lblURL.Text + "servicio_pago_tarjeta.php?wsdl", lblUsuario.Text, lblContrasena.Text, "ConsultaTarjetas", "cedula", sCedulaSocio, out Respuestas, out sMensajeError, out sEtiqueta);
            if (sMensajeError.Length == 0)
            {
                int iposY = 0;
                int iposX = 0;

                iposX = Respuestas.IndexOf(@"<return xsi:type=""xsd:string"">") + 30;
                iposY = Respuestas.IndexOf("</return>");

                Respuestas = Respuestas.Substring(iposX, iposY - iposX);

                char[] delimiterChars = { '/' };
                string[] words = Respuestas.Split(delimiterChars);

                char[] sChars = { '|' };
                string[] sCharsVerificar = words[0].Split(sChars);

                if (sCharsVerificar.Length != 1)
                {
                    DataTable dataSDTDATOS = new DataTable();

                    dataSDTDATOS.Columns.Add(new DataColumn("ID_TARJETA"));
                    dataSDTDATOS.Columns.Add(new DataColumn("NUM_TARJETA_REAL_ENMASCARADA"));
                    dataSDTDATOS.Columns.Add(new DataColumn("ESTADO_CUENTA"));
                    dataSDTDATOS.Columns.Add(new DataColumn("ESTADO_PLASTICO"));

                    for (int i = 0; i < words.Length; i++)
                    {

                        string[] wordsChars = words[i].Split(sChars);

                        DataRow dw = dataSDTDATOS.NewRow();

                        dw["ID_TARJETA"] = wordsChars[0];
                        dw["NUM_TARJETA_REAL_ENMASCARADA"] = wordsChars[1];
                        dw["ESTADO_CUENTA"] = wordsChars[2];
                        dw["ESTADO_PLASTICO"] = wordsChars[3];

                        dataSDTDATOS.Rows.Add(dw);
                    }


                    grdListaTarjetas.DataSource = dataSDTDATOS;
                    grdListaTarjetas.DataBind();
                }
                else
                {
                    if (Respuestas != "NO EXISTE DATOS")
                    {
                        sEtiqueta = "MENSAJE_WS";
                        sMensajeError = Respuestas;
                    }
                }
            }
            else
            {
                return;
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

            sEtiqueta = "Exception : CONSULTAR TARJETAS";
            sMensajeError = "Ha ocurrido un error al momento de realizar la consulta." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
    }
    #endregion

    protected void btnDocumentos_Click(object sender, EventArgs e)
    {
        if (TabContainer1.ActiveTabIndex == 2)
        {
            string sActiva = "A", sElimina = "S";
            if (txtCodigoSocio.Text.Length>0 && lblCodigoSocioTarjeta.Text.Length>0)
            Iframe2.Attributes["src"] = "../Documentologia/Documentacion.aspx?CODIGO=" + CODIGO_OPCION + "&SUBCODIGO=" + sSubCodigo + "&CODIGO_SOCIO=" + txtCodigoSocio.Text + "&NUMERO_OPERACION=" + lblCodigoSocioTarjeta.Text + "&ACTIVA=" + sActiva + "&CODIGO_ALTERNO=" + "0" + "&ELIMINA=" + sElimina;
            else
                OKMessageBox1.ShowMessage("Primero debe seleccionar un socio en la pestaña REGISTRO DE SOCIOS");
        }
        else {
            Iframe2.Attributes["src"] = "";
        }

    }

    void CargarDatosInvestigacion(out string sMensajeError, out string sEtiqueta) {
        sEtiqueta = "";
        sMensajeError = "";

        string sError, sPVError;

        try
        {
            DataSet ds = (new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).BuscarDatosInvestigacion(txtCodigoSocio.Text, out sPVError, out sError);
            if (sError.Length == 0)
            {
                if (sPVError.Length == 0)
                {
                    lblInvestActividadEconomica.Text = ds.Tables[0].Rows[0]["act_econ"].ToString();
                    lblInvestIngreso.Text = ds.Tables[0].Rows[0]["INGRESO_SOCIO"].ToString();
                    lblInvestBuro.Text = ds.Tables[0].Rows[0]["score"].ToString();
                    lblInvestCapacidadPago.Text = ds.Tables[0].Rows[0]["capacidad_pago"].ToString();

                    try {
                        if (ds.Tables[1].Rows.Count > 0)
                        {
                            txtCaracterObservacion.Text = ds.Tables[1].Rows[0]["observaciones"].ToString();
                            txtCapacidadGestionObservacion.Text = ds.Tables[1].Rows[1]["observaciones"].ToString();
                            txtCapitalObservacion.Text = ds.Tables[1].Rows[2]["observaciones"].ToString();
                            txtCorateralObservacion.Text = ds.Tables[1].Rows[3]["observaciones"].ToString();
                            txtCondicionesObservacion.Text = ds.Tables[1].Rows[4]["observaciones"].ToString();
                        }
                    }
                    catch (Exception ex) { }

                }
                else
                {
                    sEtiqueta = "MENSAJE_BD : DATOS INVESTIGACION";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : DATOS INVESTIGACION";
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

            sEtiqueta = "Exception : DATOS INVESTIGACION";
            sMensajeError = "Ha ocurrido un error al momento de cargar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
        
    }

    protected void btnInvestGuardar_Click(object sender, EventArgs e)
    {
        string sPVError, sError;

        string sEtiqueta = "";
        string sMensajeError = "";

        string[] cs = new string[5];
        cs[0] = txtCaracterObservacion.Text;
        cs[1] = txtCapacidadGestionObservacion.Text;
        cs[2] = txtCapitalObservacion.Text;
        cs[3] = txtCorateralObservacion.Text;
        cs[4] = txtCondicionesObservacion.Text;
        try
        {
            if ((new clsProcedimientosTarjetasCredito((objGeneral)Session["servidor"])).Guardar5C(txtCodigoSocio.Text, cs, out sPVError, out sError))
            {
                if (sPVError.Length != 0)
                {
                    sEtiqueta = "MENSAJE_BD : GUARDAR TRAMAS ENTRADA";
                    sMensajeError = sPVError;
                }
            }
            else
            {
                sEtiqueta = "ERROR : GUARDAR TRAMAS ENTRADA";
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

            sEtiqueta = "GIARDAR TRAMAS ENTRADA";
            sMensajeError = "Ha ocurrido un error al momento de procesar la información." + "<br>" +
                            "Mensaje de Error: " + ex.Message + "<br>" +
                            "Número Línea: " + linea;
        }
        finally {
            if (sMensajeError.Length != 0)
            {
                OKMessageBox1.ShowMessage(sMensajeError, sEtiqueta);
            }
        }

    }
}