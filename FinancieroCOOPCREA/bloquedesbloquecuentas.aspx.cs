using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using CapaDatosObjetos;
using CapaDeDatos;
using System.Data;
using CapaDeValidacion;

public partial class Default3 : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "B15_F_PAR_BLOQ_DESBLOQ_CTAS";
    protected decimal totalSum = 0;
    protected decimal totalSumDesbloqueo = 0;
    string opcionVisualiza = "";
    string opcionBloqueo = "";
    string opcionDesbloq = "";
    string codigoGridViewCoactiva = "";
    string codBloqGridViewCoactiva = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["usuarios"] == null)
            Response.Redirect("~/Default.aspx");


        if (IsPostBack)
        {
            ScriptManager.RegisterStartupScript(this.UpdatePanel1, GetType(), "TABLA FIJA", "tablaFija();", true);
        }

        if (!IsPostBack)
        {
            objUsario objUse = (objUsario)Session["usuarios"];
            objGeneral objGen = (objGeneral)Session["servidor"];

            DataSet dt1 = (new clsInformacion(objGen)).CargarMoneda(objUse.SCodigoEmp, out sError);

            cmbMoneda.DataTextField = "descripcion_moneda";
            cmbMoneda.DataValueField = "codigo_moneda";
            cmbMoneda.DataSource = dt1.Tables[0];
            cmbMoneda.DataBind();
            cmbMoneda_SelectedIndexChanged(null, null);
            DataSet dt = (new clsInformacion(objGen)).CargarProducto_estcue(objUse.SCodigoUser, txtMoneda.Text, "1", objUse.SCodigoEmp, out sError);
            cmbProducto.DataTextField = "descripcion";
            cmbProducto.DataValueField = "codigo_producto";
            cmbProducto.DataSource = dt.Tables[0];
            cmbProducto.DataBind();

            cmbProducto_SelectedIndexChanged(null, null);
            txtMoneda.Focus();

            DataSet detallesOpciones = ObtenerOpcionesCoactiva(((objUsario)Session["usuarios"]).SCodigoUser);
            if (detallesOpciones != null)
            {
                foreach (DataRow dr in detallesOpciones.Tables[0].Rows)
                {
                    opcionVisualiza = dr["codigo_visualiza_opera"] != null ? dr["codigo_visualiza_opera"].ToString() : "";
                    opcionBloqueo = dr["codigo_bloquea_opera"] != null ? dr["codigo_bloquea_opera"].ToString() : "";
                    opcionDesbloq = dr["codigo_desbloquea_opera"] != null ? dr["codigo_desbloquea_opera"].ToString() : "";

                }
            }
        }
    }

    protected void cmbMoneda_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtMoneda.Text = cmbMoneda.SelectedValue;
    }
    protected void txtMoneda_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbMoneda.SelectedValue = txtMoneda.Text;
        }
        catch
        {
            cmbMoneda.SelectedIndex = 0;
            txtMoneda_TextChanged(null, null);
        }
    }
    protected void cmbProducto_SelectedIndexChanged(object sender, EventArgs e)
    {
        txtProducto.Text = cmbProducto.SelectedValue;
    }
    protected void txtProducto_TextChanged(object sender, EventArgs e)
    {
        try
        {
            cmbProducto.SelectedValue = txtProducto.Text;
        }
        catch
        {
            cmbProducto.SelectedIndex = 0;
            txtProducto_TextChanged(null, null);
        }
    }

    protected void Button1_Click(object sender, EventArgs e)
    {
        DataSet dt = (new clsTransaccion((objGeneral)Session["servidor"])).CargarP_CONS_BLOQ_DESBLOQ(txtNumeroCuenta.Text, txtProducto.Text, txtMoneda.Text, "1",
                                                                ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser, out sError);
        if (sError.Length != 0)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : BUSCAR DATOS", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : BUSCAR DATOS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
        try
        {
            txtNombreCuenta.Text = dt.Tables[0].Rows[0]["descripcion_producto"].ToString();
            txtCodigoSucursal.Text = dt.Tables[0].Rows[0]["codigo_sucursal"].ToString();
            txtNombreSucursal.Text = dt.Tables[0].Rows[0]["nombre_sucursal"].ToString();
            txtCodigoSocio.Text = dt.Tables[0].Rows[0]["codigo_socio"].ToString();
            txtNombreSocio.Text = dt.Tables[0].Rows[0]["nombre_socio"].ToString();
            txtCedulaSocio.Text = dt.Tables[0].Rows[0]["mcli_numero_id"].ToString();
            txtNombreCuenta1.Text = dt.Tables[0].Rows[0]["cuen_nombre"].ToString();
            txtNombreBeneficiario.Text = dt.Tables[0].Rows[0]["cuen_nombre_bene"].ToString();
            txtCedulaBeneficiario.Text = dt.Tables[0].Rows[0]["cuen_cedula_bene"].ToString();
            txtNumLibreta.Text = dt.Tables[0].Rows[0]["cuen_numero_libreta"].ToString();
            txtCodEstadoCuenta.Text = dt.Tables[0].Rows[0]["codigo_estado"].ToString();
            txtEstadoCuenta.Text = dt.Tables[0].Rows[0]["nombre_estado"].ToString();
            lblSaldoDisponible.Text = dt.Tables[0].Rows[0]["saldo_disponible"].ToString();
            grdDesbloquear.DataSource = dt.Tables[1];
            grdDesbloquear.DataBind();

            cmbBloqueo.DataTextField = "descripcion";
            cmbBloqueo.DataValueField = "codigo_bloqueo";
            cmbBloqueo.DataSource = dt.Tables[2];
            cmbBloqueo.DataBind();
            DataTable dt1 = CrearTablaTemporal();
            ViewState.Add("tablabloquear", dt1);
            grdBloquar.DataSource = dt1;
            grdBloquar.DataBind();

            DataSet detalles = ObtenerDetallesPorCodigo("11", txtNumeroCuenta.Text);

            // Mostrar los datos en un control (puede ser un GridView o cualquier otro).
            if (detalles != null)
            {
                grdCoactivaDATOS.DataSource = detalles.Tables[0];
                grdCoactivaDATOS.DataBind();
                divDetalleCoactiva.Visible = true; // Asegúrate de que el panel sea visible

            }
        }
        catch (Exception ex)
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : BLOQUEA/DESBLOQUEA CUENTAS", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : BLOQUEA/DESBLOQUEA CUENTAS");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
    protected void grdDesbloquear_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        
        if (e.CommandName == "salir")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            ((TextBox)grdDesbloquear.Rows[rowNum].FindControl("txtValor")).Text = ((Label)grdDesbloquear.Rows[rowNum].FindControl("lblValor")).Text;
            codigoGridViewCoactiva = Convert.ToString(rowNum);
        }
        
        if (e.CommandName == "VerDetalles")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            codigoGridViewCoactiva = Convert.ToString(rowNum);// ((Label)grdDesbloquear.Rows[rowNum].FindControl("lblValor")).Text.ToString();

            DataSet detallesOpciones = ObtenerOpcionesCoactiva(((objUsario)Session["usuarios"]).SCodigoUser);
            if (detallesOpciones != null) {
                foreach (DataRow dr in detallesOpciones.Tables[0].Rows) {
                    opcionVisualiza = dr["codigo_visualiza_opera"] != null ? dr["codigo_visualiza_opera"].ToString() : "";
                    opcionBloqueo = dr["codigo_bloquea_opera"] != null ? dr["codigo_bloquea_opera"].ToString() : "";
                    opcionDesbloq = dr["codigo_desbloquea_opera"] != null ? dr["codigo_desbloquea_opera"].ToString() : "";

                }
            }          

            string codigoBloqueo = e.CommandArgument.ToString();

            // Llamar al método para cargar los datos de la base de datos
            DataSet detalles = ObtenerDetallesPorCodigo(codigoBloqueo, txtNumeroCuenta.Text);

            // Mostrar los datos en un control (puede ser un GridView o cualquier otro).
            if (detalles != null)
            {
                grdCoactivaDATOS.DataSource = detalles.Tables[0];
                grdCoactivaDATOS.DataBind();
                divDetalleCoactiva.Visible = true; // Asegúrate de que el panel sea visible
                
            }
        }
    }

    DataTable CrearTablaTemporal()
    {
        DataTable dt = new DataTable();
        dt.TableName = "bloquear";
        //Define the Columns
        dt.Columns.Add(new DataColumn("codigo", typeof(string)));
        dt.Columns.Add(new DataColumn("descripcion", typeof(string)));
        dt.Columns.Add(new DataColumn("valor", typeof(string)));

        dt.Columns.Add(new DataColumn("EntidadSolicitante", typeof(string)));
        dt.Columns.Add(new DataColumn("NumeroJuicio", typeof(string)));
        dt.Columns.Add(new DataColumn("NumeroOficio", typeof(string)));
        dt.Columns.Add(new DataColumn("ValorOrdenante", typeof(string)));
        return dt;
    }

    DataTable CrearTablaTemporalCoactiva()
    {
        DataTable dt = new DataTable();
        dt.TableName = "bloquear";
        //Define the Columns
        dt.Columns.Add(new DataColumn("codigo", typeof(string)));
        dt.Columns.Add(new DataColumn("descripcion", typeof(string)));
        dt.Columns.Add(new DataColumn("valor", typeof(string)));
        dt.Columns.Add(new DataColumn("EntidadSolicitante", typeof(string)));
        dt.Columns.Add(new DataColumn("NumeroJuicio", typeof(string)));
        dt.Columns.Add(new DataColumn("NumeroOficio", typeof(string)));
        dt.Columns.Add(new DataColumn("ValorOrdenante", typeof(string)));        
        return dt;
        /*
        DataTable dtCoactiva = new DataTable();
        dtCoactiva.TableName = "detalleCoactiva";
        //Define the Columns       
        dtCoactiva.Columns.Add(new DataColumn("EntidadSolicitante", typeof(string)));
        dtCoactiva.Columns.Add(new DataColumn("NumeroJuicio", typeof(string)));
        dtCoactiva.Columns.Add(new DataColumn("NumeroOficio", typeof(string)));
        dtCoactiva.Columns.Add(new DataColumn("ValorOrdenante", typeof(string)));
        dtCoactiva.Columns.Add(new DataColumn("ValorBloqueo", typeof(string)));
        return dtCoactiva;
        */
    }
    protected void cmdAgregar_Click(object sender, EventArgs e)
    {
        DataTable dt = (DataTable)ViewState["tablabloquear"];

        if (dt == null)            
            dt = CrearTablaTemporal();
        if (!txtValorBloq.Text.Equals(""))
        {
            if (Convert.ToDecimal(lblSaldoDisponible.Text) >= Convert.ToDecimal(txtValorBloq.Text))
            {
                if (cmbBloqueo.SelectedValue.Equals("11"))
                {
                    if (txtValorBloq.Text.Equals("0")) 
                    {
                        OKMessageBox1.ShowMessage("Deber ingresar valor mayor a CERO");
                        return;
                    }
                    if (TextBox1.Text.Trim().Equals(""))
                    {
                        OKMessageBox1.ShowMessage("Deber ingresar una ENTIDAD");
                        return;
                    }
                    if (TextBox2.Text.Trim().Equals(""))
                    {
                        OKMessageBox1.ShowMessage("Deber ingresar un Nro de Juicio Coactiva");
                        return;
                    }
                    if (TextBox3.Text.Trim().Equals(""))
                    {
                        OKMessageBox1.ShowMessage("Deber ingresar un Nro de Oficio");
                        return;
                    }
                    if (TextBox4.Text.Trim().Equals(""))
                    {
                        OKMessageBox1.ShowMessage("Deber ingresar un valor Ordenante");
                        return;
                    }


                    dt.Rows.Add(cmbBloqueo.SelectedValue.ToString(), cmbBloqueo.Items[cmbBloqueo.SelectedIndex].Text, txtValorBloq.Text, TextBox1.Text.Trim(), TextBox2.Text.Trim(), TextBox3.Text.Trim(), TextBox4.Text.Trim());
                }
                else
                    dt.Rows.Add(cmbBloqueo.SelectedValue.ToString(), cmbBloqueo.Items[cmbBloqueo.SelectedIndex].Text, txtValorBloq.Text, "", "", "", "");
                ViewState.Add("tablabloquear", dt);
                grdBloquar.DataSource = dt;
                grdBloquar.DataBind();

            }
            else
            {
                OKMessageBox1.ShowMessage("El Valor ingresado es mayor al saldo de la cuenta...");
            }
        }
        else {
            OKMessageBox1.ShowMessage("El Valor a bloquear deber ser diferente de Cero");
        }
        



        //  INICIO AGREGADO POR BCUZCO

        txtValorBloq.Text = string.Empty;
        TextBox1.Text = string.Empty;
        TextBox2.Text = string.Empty;
        TextBox3.Text = string.Empty;
        TextBox4.Text = string.Empty;

        TextBox5.Text = totalSum.ToString();
        //  FIN
    }
    protected void grdBloquar_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "eliminar")
        {
            int rowNum = int.Parse(e.CommandArgument.ToString());
            DataTable dt = (DataTable)ViewState["tablabloquear"];
            dt.Rows.RemoveAt(rowNum);
            ViewState.Add("tablabloquear", dt);
            grdBloquar.DataSource = dt;
            grdBloquar.DataBind();
        }
    }
    protected void cmdGrabar_Click(object sender, EventArgs e)
    {
        if (grdDesbloquear.Rows.Count > 0) 
        {
            for (int i = 0; i < grdDesbloquear.Rows.Count; i++)
            {
                codigoGridViewCoactiva = ((Label)grdDesbloquear.Rows[i].Cells[0].FindControl("lblCodigo")).Text;
            }

            
            DataSet detallesOpciones = ObtenerOpcionesCoactiva(((objUsario)Session["usuarios"]).SCodigoUser);
            if (detallesOpciones != null) 
            {
                if (detallesOpciones.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in detallesOpciones.Tables[0].Rows)
                    {
                        opcionVisualiza = dr["codigo_visualiza_opera"] != null ? dr["codigo_visualiza_opera"].ToString() : "";
                        opcionBloqueo = dr["codigo_bloquea_opera"] != null ? dr["codigo_bloquea_opera"].ToString() : "";
                        opcionDesbloq = dr["codigo_desbloquea_opera"] != null ? dr["codigo_desbloquea_opera"].ToString() : "";

                    }
                    if (codigoGridViewCoactiva.Equals("11"))
                    {
                        if (opcionDesbloq.ToUpper().Equals("N"))
                        {
                            OKMessageBox1.ShowMessage("No tiene permisos para Desbloquear un detalle de coactiva...");
                            return;
                        }
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage("No tiene permisos para Desbloquear en tabla de CAPTA_CUENTA_OPCION_BLOQUEO...");
                    return;
                }
            }    
                                

        }
        /*
        if (grdBloquar.Rows.Count > 0)
        {
            for (int i = 0; i < grdDesbloquear.Rows.Count; i++)
            {
                codBloqGridViewCoactiva = ((Label)grdDesbloquear.Rows[i].Cells[0].FindControl("Codigo")).Text;
            }
            
            DataSet detallesOpciones = ObtenerOpcionesCoactiva(((objUsario)Session["usuarios"]).SCodigoUser);
            if (detallesOpciones != null) 
            {
                if (detallesOpciones.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow dr in detallesOpciones.Tables[0].Rows)
                    {
                        opcionVisualiza = dr["codigo_visualiza_opera"] != null ? dr["codigo_visualiza_opera"].ToString() : "";
                        opcionBloqueo = dr["codigo_bloquea_opera"] != null ? dr["codigo_bloquea_opera"].ToString() : "";
                        opcionDesbloq = dr["codigo_desbloquea_opera"] != null ? dr["codigo_desbloquea_opera"].ToString() : "";

                    }

                    if (opcionBloqueo.ToUpper().Equals("N"))
                    {
                        OKMessageBox1.ShowMessage("No tiene permisos para bloquear un detalle de coactiva...");
                        return;
                    }
                }
                else
                {
                    OKMessageBox1.ShowMessage("No tiene permisos para Bloquear en tabla de CAPTA_CUENTA_OPCION_BLOQUEO...");
                    return;

                }
            }
        }*/
        
        DataSet dtA = new DataSet();
        DataTable dt = new DataTable("desbloquear");
        dt.Columns.Add("codigo");
        dt.Columns.Add("valor");
        dt.Columns.Add("observacion");

        dt.Columns.Add("EntidadSolicitante");
        dt.Columns.Add("NumeroJuicio");
        dt.Columns.Add("NumeroOficio");
        dt.Columns.Add("ValorOrdenante");        
        for (int i = 0; i < grdDesbloquear.Rows.Count; i++)
        {
            if (((TextBox)grdDesbloquear.Rows[i].Cells[3].FindControl("txtValor")).Text.Trim().Length > 0)
            {
                DataRow dw = dt.NewRow();
                dw["codigo"] = ((Label)grdDesbloquear.Rows[i].Cells[0].FindControl("lblCodigo")).Text;
                dw["valor"] = ((TextBox)grdDesbloquear.Rows[i].Cells[3].FindControl("txtValor")).Text;                
                dt.Rows.Add(dw);
            }
        }
        dtA.Tables.Add(dt);
        DataTable dt1 = (DataTable)ViewState["tablabloquear"];
        if (dt1 == null)
            dt1 = CrearTablaTemporal();
        dtA.Tables.Add(dt1);
        string sPVError;        
        
        if ((new clsTransaccion((objGeneral)Session["servidor"])).GrabarP_GRABA_BLOQ_DESBLOQ(txtNumeroCuenta.Text, txtProducto.Text, txtMoneda.Text, "1",
                                                                    ((objUsario)Session["usuarios"]).SCodigoEmp, ((objUsario)Session["usuarios"]).SCodigoUser,
                                                                    dtA, out sPVError, out sError))
        {
            if (sPVError.Trim().Length > 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "MENSAJE_BD : GUARDAR", sPVError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "MENSAJE_BD : GUARDAR");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }
            else {


                //  INICIO  DE MODIFICACION DE BERNARDO CUZCO              

                if (grdCoactivaDATOS.Rows.Count > 0)
                {

                    DataSet dtDetCoa = new DataSet();
                    DataTable dtc = new DataTable("desbloquearCoactiva");
                    dtc.Columns.Add("codigo");
                    dtc.Columns.Add("valor");
                    dtc.Columns.Add("secuencial");
                    dtc.Columns.Add("observacion");

                    //foreach (GridViewRow row in grdCoactivaDATOS.Rows)
                    for (int i = 0; i < grdCoactivaDATOS.Rows.Count; i++)
                    {
                        CheckBox chkRow = (CheckBox)grdCoactivaDATOS.Rows[i].FindControl("chkSelect");
                        if (chkRow != null && chkRow.Checked)
                        {
                            DataRow dw = dtc.NewRow();                            
                            dw["codigo"] = ((Label)grdCoactivaDATOS.Rows[i].Cells[1].FindControl("lblCodigoBloqueo")).Text;                            
                            dw["secuencial"] = ((Label)grdCoactivaDATOS.Rows[i].Cells[1].FindControl("lblSecuencial")).Text;
                            dw["observacion"] = ((TextBox)grdCoactivaDATOS.Rows[i].Cells[1].FindControl("txtObserDesbloqueo")).Text;
                            dtc.Rows.Add(dw);                            
                        }
                    }
                    dtA.Tables.Add(dtc);
                    (new clsTransaccion((objGeneral)Session["servidor"])).updateDetalleCoactivo(dtA.Tables["desbloquearCoactiva"], ((objUsario)Session["usuarios"]).SCodigoUser, txtNumeroCuenta.Text, out sPVError, out sError);
                }
                else {
                    (new clsTransaccion((objGeneral)Session["servidor"])).insertDetalleCoactivo(dtA.Tables["bloquear"], ((objUsario)Session["usuarios"]).SCodigoUser, txtNumeroCuenta.Text, out sPVError, out sError);
                }
                

                

                 //  FIN DE MODIFICACION DE BERNARDO CUZCO



                 OKMessageBox1.ShowMessage("Se Grabo Correctamente");
                Button1_Click(null, null);

            }
                
        }
        else
        {
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GUARDAR", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GUARDAR");
                return;
            }
            else
            {
                OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                return;
            }
        }
    }
        
    protected void btnNuevo_Click(object sender, EventArgs e)
    {
        Response.Redirect("bloquedesbloquecuentas.aspx");
    }

    private DataSet ObtenerDetallesPorCodigo(string codigoBloqueo, string cuenta)
    {
        // Reemplaza con tu lógica de conexión a la base de datos
        
        DataSet dtDatosCoactiva = ((new clsInformacion((objGeneral)Session["servidor"]))
            .CargarDatosSql("select cb.usuario_ejecutor, cb.fecha_bloqueo, cb.valor_bloqueado, cb.valor_desbloquear, cb.estado_bloqueo, " 
            + "cb.cuen_numero_cuenta, cb.valor_ordenado_bloqueo, cb.entidad_solicitante, cb.numero_juicio, cb.numero_oficio, cb.CODIGO_BLOQUEO, cb.SECUENCIAL, cb.OBSERVACION_DESBLOQUEO "
            + "from capta_cuenta_bloqueada_detalle cb "
            + "where cb.codigo_bloqueo = "+ codigoBloqueo + " and cb.ESTADO_BLOQUEO='BLO' and cb.cuen_numero_cuenta  = " + cuenta, out sError));
        

       

        return dtDatosCoactiva;
    }

    private DataSet ObtenerOpcionesCoactiva(string codigoUsuario)
    {
        // Reemplaza con tu lógica de conexión a la base de datos

        DataSet dtDatosOpciones = ((new clsInformacion((objGeneral)Session["servidor"]))
            .CargarDatosSql("select * from coopcrea.capta_cuenta_opcion_bloqueo where estado='ACT' and codigo_usuario=" + codigoUsuario, out sError));

        return dtDatosOpciones;
    }


    protected void cmbBloqueo_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (cmbBloqueo.SelectedValue == "11")
        {
            divOpcCoactivas.Visible = true;
        }
        else {
            divOpcCoactivas.Visible = false;
        }
    }

    private void CalculateSum()
    {
        //decimal total = 0;
        TextBox txtValor = null;


        foreach (GridViewRow row in grdCoactivaDATOS.Rows)
        {
            CheckBox chkRow = (CheckBox)row.FindControl("chkSelect");
            if (chkRow != null && chkRow.Checked)
            {
                // Obtener valores de la fila seleccionada
                string valorBloqueado = ((Label)row.FindControl("lblValorBloqueado")).Text;
                string codigoBloqueo = ((Label)row.FindControl("lblCodigoBloqueo")).Text;

                totalSum = totalSum + Convert.ToDecimal(valorBloqueado);

                // Iterar por las filas de grdDesbloquear
                foreach (GridViewRow desbloquearRow in grdDesbloquear.Rows)
                {
                    Label lblCodigoBloqueoDesbloquear = (Label)desbloquearRow.FindControl("lblCodigo");
                    if (lblCodigoBloqueoDesbloquear != null && lblCodigoBloqueoDesbloquear.Text == codigoBloqueo)
                    {
                        // Asignar el valor al txtValor correspondiente
                        txtValor = (TextBox)desbloquearRow.FindControl("txtValor");
                        if (txtValor != null)
                        {
                            txtValor.Text = valorBloqueado;
                        }
                    }
                }
                txtValor.Text = totalSum.ToString();
            }                  
        }
    }

    protected void chkSelectAll_CheckedChanged(object sender, EventArgs e)
    {
        CheckBox chkHeader = (CheckBox)sender;
        foreach (GridViewRow row in grdCoactivaDATOS.Rows)
        {
            CheckBox chkRow = (CheckBox)row.FindControl("chkSelect");
            chkRow.Checked = chkHeader.Checked;
        }
        CalculateSum();
    }

    protected void chkSelect_CheckedChanged(object sender, EventArgs e)
    {
        CalculateSum();
        // Identificar el CheckBox que disparó el evento
        /*CheckBox chkSelect = (CheckBox)sender;

        // Obtener la fila que contiene el CheckBox
        GridViewRow row = (GridViewRow)chkSelect.NamingContainer;

        // Buscar el TextBox en la misma fila
        TextBox txtInput = (TextBox)row.FindControl("lbLObserDesbloqueo");

        // Cambiar las propiedades del TextBox según el estado del CheckBox
        if (chkSelect.Checked)
        {
            txtInput.Visible = true;
            txtInput.Enabled = true;
        }
        else
        {
            txtInput.Visible = false;
            txtInput.Enabled = false;
        }*/
    }

    protected void grdCoactivaDATOS_RowCommand(object sender, GridViewCommandEventArgs e)
    {

    }

    protected void grdBloquar_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            // Obtén el valor del Código Bloqueo
            string codigoBloqueo = DataBinder.Eval(e.Row.DataItem, "Codigo").ToString();

            // Verifica si el código es 11
            if (codigoBloqueo == "11")
            {
                // Obtén el valor del campo "Valor" y acumula
                decimal valor = Convert.ToDecimal(DataBinder.Eval(e.Row.DataItem, "Valor"));
                totalSum += valor;
            }
        }
    }

    protected void grdCoactivaDATOS_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        if (e.Row.RowType == DataControlRowType.DataRow)
        {
            // Aquí decides si mostrar u ocultar el chkSelect
            //string opcionVisualiza = ObtenerOpcionVisualizaDesdeFiltro(); // Llama tu método que devuelve 'N' o 'S'

            CheckBox chkSelect = (CheckBox)e.Row.FindControl("chkSelect");
            if (opcionVisualiza == "N" && chkSelect != null)
            {
                chkSelect.Visible = false;
                TextBox txtObserDesbloqueo = (TextBox)e.Row.FindControl("lbLObserDesbloqueo ");
                txtObserDesbloqueo.Visible = true;

                /*foreach (GridViewRow desbloquearRow in grdDesbloquear.Rows)
                {                       
                    desbloquearRow.FindControl("txtValor").Visible=false; 
                    
                }*/
            }
        }
    }
}