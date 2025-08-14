using CapaDatosObjetos;
using CapaDeDatos;
using CapaDeDatosCargaMasiva;
using CapaDeDatosLDAP;
using CapaDeValidacion;
using GenericParsing;
using SmartXLS;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlTypes;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using File = System.IO.File;
using TextBox = System.Web.UI.WebControls.TextBox;

public partial class CargaMasiva : System.Web.UI.Page
{
    string sPVError, sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    int tabActivo;
    const string CODIGO_OPCION = "CargaMasiva";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            limpiarGridOFAC();
            limpiarGridOnu();
            limpiarGridEmpresasFantasma();
            limpiarGridSentenciados();
            limpiarGridPeps();
        }
        else
        {

            TabContainer1_ActiveTabChanged(null, null);
        }
    }

    void limpiarGridOFAC()
    {
        grdDatosXml.DataSource = new DataTable();
        grdDatosXml.DataBind();
        btnGuardarCargaMasiva.Enabled = true;


    }

    void limpiarGridOnu()
    {
        grdDatosXmlOnu.DataSource = new DataTable();
        grdDatosXmlOnu.DataBind();
        btnGuardarCargaMasiva.Enabled = true;
    }

    void limpiarGridEmpresasFantasma()
    {

        grCargaMasivaEmpresasFantasma.DataSource = new DataTable();
        grCargaMasivaEmpresasFantasma.DataBind();
        btnGuardarCargaMasiva.Enabled = true;

    }

    void limpiarGridSentenciados()
    {

        grdSentenciados.DataSource = new DataTable();
        grdSentenciados.DataBind();
        btnGuardarCargaMasiva.Enabled = true;

    }

    void limpiarGridPeps()
    {

        grdPeps.DataSource = new DataTable();
        grdPeps.DataBind();
        btnGuardarCargaMasiva.Enabled = true;

    }
    protected void btnImportarArchivo_Click(object sender, EventArgs e)
    {
        btnImportarArchivo.Enabled = false;
        try
        {
            if (FileUpload.HasFile)
            {
                // Se verifica que la extensión sea de un formato válido
                string ext = FileUpload.PostedFile.FileName;
                ext = ext.Substring(ext.LastIndexOf(".") + 1).ToLower();


                if (TabContainer1.ActiveTabIndex == 0)
                {


                    string[] formatos = new string[] { "csv" };
                    if (Array.IndexOf(formatos, ext) < 0)
                    {
                        OKMessageBox1.ShowMessage("Formato de inválido, debe de cargar un archivo .csv", "Error");
                        btnImportarArchivo.Enabled = true;
                        return;
                    }


                    realizarCargaMasivaOfacTemp();
                }
                else if (TabContainer1.ActiveTabIndex == 1)
                {
                    string[] formatos = new string[] { "xml" };
                    if (Array.IndexOf(formatos, ext) < 0)
                    {
                        OKMessageBox1.ShowMessage("Formato de inválido, debe de cargar un archivo .xml", "Error");
                        btnImportarArchivo.Enabled = true;
                        return;
                    }

                    realizarCargaMasivaOnuTemp();
                }
                else if (TabContainer1.ActiveTabIndex == 2)
                {
                    string[] formatos = new string[] { "xlsx" };
                    if (Array.IndexOf(formatos, ext) < 0)
                    {
                        OKMessageBox1.ShowMessage("Formato de inválido,  debe de cargar un archivo .xlsx", "Error");
                        btnImportarArchivo.Enabled = true;
                        return;
                    }

                    realizarCargaMasivaEmpresasFantasmaTemp(FileUpload.PostedFile);
                }
                else if (TabContainer1.ActiveTabIndex == 3)
                {
                    string[] formatos = new string[] { "xlsx" };
                    if (Array.IndexOf(formatos, ext) < 0)
                    {
                        OKMessageBox1.ShowMessage("Formato de inválido,  debe de cargar un archivo .xlsx", "Error");
                        btnImportarArchivo.Enabled = true;
                        return;
                    }
                    realizarCargaMasivaSentenciadosTemp();
                }
                else
                {
                    string[] formatos = new string[] { "xlsx" };
                    if (Array.IndexOf(formatos, ext) < 0)
                    {
                        OKMessageBox1.ShowMessage("Formato de inválido,  debe de cargar un archivo .xlsx", "Error");
                        btnImportarArchivo.Enabled = true;
                        return;
                    }
                    realizarCargaMasivaPepsTemp();
                }

            }
            else
            {
                OKMessageBox1.ShowMessage("Debe de cargar el archivo", "ERROR AL CARGAR EL ARCHIVO");
                btnImportarArchivo.Enabled = true;
            }

        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage(ex.Message, "Error al importar archivo");
            btnImportarArchivo.Enabled = true;
        }
    }

    void realizarCargaMasivaOfacTemp()
    {
        try
        {


            Boolean respuesta = (new clsCargaMasiva((objGeneral)Session["servidor"])).eliminarCargaMasivaOfac(out sPVError, out sError);
            
            if (sError.Trim().Length != 0)
            {
                OKMessageBox1.ShowMessage(sError, "Error al eliminar carga masiva");
                btnImportarArchivo.Enabled = true;
                return;
            }
            if (sPVError.Trim().Length != 0)
            {
                OKMessageBox1.ShowMessage(sPVError, "Error al eliminar carga masiva");
                btnImportarArchivo.Enabled = true;
                return;
            }



            string archivo = guardarArchivo();

            GenericParserAdapter dataParser = new GenericParserAdapter();
            try
            {
                dataParser.FirstRowHasHeader = false;
                dataParser.SetDataSource(archivo);
                dataParser.ColumnDelimiter = ',';
                dataParser.SkipStartingDataRows = 0;
                dataParser.MaxBufferSize = 4096;
                dataParser.MaxRows = 1000000;
                dataParser.TextQualifier = '\"';
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage(ex.Message, "Error al asignar las configuraciones para obtencion de informacion de ofac");
                return;
            }

            DataTable dataTable = new DataTable();
            try
            {
                dataTable = dataParser.GetDataTable();
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage(ex.Message, "Error al obtener la informacion de archivo ofac para la carga masiva ofac");
                return;
            }


            List<string> listaErrores = new List<string>();
            for (int i = 0; i < dataTable.Rows.Count; i++)
            {
                try
                {
                    bool guardarCargaMasivaTemporal = (new clsCargaMasiva((objGeneral)Session["servidor"])).guardarCargaMasivaOfac(dataTable.Rows[i]["Column1"].ToString().Trim(),
                                                                                                                                   dataTable.Rows[i]["Column2"].ToString().Trim(),
                                                                                                                                   dataTable.Rows[i]["Column10"].ToString().Trim(),
                                                                                                                                   dataTable.Rows[i]["Column12"].ToString().Trim(),
                                                                                                                                   out sPVError,
                                                                                                                                   out sError);
                    if (sError.Trim().Length != 0)
                    {
                        listaErrores.Add("Error al intentar guardar el registro: " + (i + 1).ToString() + " " + sError);
                    }
                    if (sPVError.Trim().Length != 0)
                    {
                        listaErrores.Add("Error al intentar guardar el registro: " + (i + 1).ToString() + " " + sPVError);
                    }
                    
                    if (listaErrores.Count > 20)
                    {
                        string mensaje = "";
                        for (int e = 0; e < listaErrores.Count; e++)
                        {
                            mensaje = mensaje + listaErrores[e].ToString() + " \n";
                        }
                        btnImportarArchivo.Enabled = true;

                        (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : CARGA MASIVA",  mensaje,  out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                        if (sMensajeErrorAUDI.Length == 0)
                        {
                            OKMessageBox1.ShowMessage("Archivo Corrupto.. " + sMensajeAUDI, "Exception : CARGA MASIVA LISTAS DE CONTROL" );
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
                    listaErrores.Add("Error al intentar guardar el registro: " + (i + 1).ToString() + " " + ex.Message);
                }


            }


            if (listaErrores.Count > 0)
            {
                string mensaje = "";
                for (int i = 0; i < listaErrores.Count; i++)
                {
                    mensaje = mensaje + listaErrores[i].ToString() + " \n";
                }
                OKMessageBox1.ShowMessage(mensaje, "Error al guardar registros en tabla temporal");
                btnImportarArchivo.Enabled = true;
            }
            else
            {
                OKMessageBox1.ShowMessage("Se ha realizado la carga masiva de manera exitosa", "Atencion");
            }

            btnImportarArchivo.Enabled = true;

        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage(ex.Message, "Error al realizar carga masiva temporal");
            btnImportarArchivo.Enabled = true;
        }

    }




    void realizarCargaMasivaOnuTemp()
    {

        Boolean respuesta = (new clsCargaMasiva((objGeneral)Session["servidor"])).eliminarCargaMasivaOnu(out sPVError, out sError); 

        if (sError.Trim().Length != 0)
        {
            OKMessageBox1.ShowMessage(sError, "Error al eliminar carga masiva");
            btnImportarArchivo.Enabled = true;
            return;
        }
        if (sPVError.Trim().Length != 0)
        {
            OKMessageBox1.ShowMessage(sPVError, "Error al eliminar carga masiva");
            btnImportarArchivo.Enabled = true;
            return;
        }

        List<string> listaErrores = new List<string>();
        CargaMasivaOnu cargaMasivaOnu = new CargaMasivaOnu();
        try
        {

            try
            {
                using (TextReader reader = new StreamReader(FileUpload.PostedFile.InputStream))
                {
                    string verificar = reader.ReadToEnd();
                    int primerIndice = verificar.IndexOf("<INDIVIDUALS>");
                    int segundoIndice = verificar.IndexOf("<ENTITIES>");
                    string xmlActualizado = verificar.Substring(primerIndice, segundoIndice - primerIndice);


                    XmlSerializer serializerObjeto = new XmlSerializer(typeof(CargaMasivaOnu));

                    using (StringReader stringReader = new StringReader(xmlActualizado))
                    {
                        cargaMasivaOnu = (CargaMasivaOnu)serializerObjeto.Deserialize(stringReader);
                    }
                }
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage(ex.Message, "Error al subir archivo para la carga masiva onu");
            }

            for (int i = 0; i < cargaMasivaOnu.listaCargaMasivaOnu.Count; i++)
            {
                try
                {


                    INDIVIDUAL individual = cargaMasivaOnu.listaCargaMasivaOnu[i];
                    string nombre = individual.FIRST_NAME != null ? individual.FIRST_NAME.Trim() : " " +
                                    individual.SECOND_NAME != null ? individual.SECOND_NAME.Trim() : " " +
                                    individual.THIRD_NAME != null ? individual.THIRD_NAME.Trim() : " " +
                                    individual.FOURTH_NAME != null ? individual.FOURTH_NAME.Trim() : " ";

                    bool guardarCargaMasivaTemporalOnu = (new clsCargaMasiva((objGeneral)Session["servidor"])).guardarCargaMasivaOnu(individual.DATAID != null ? individual.DATAID.Trim() : " ",
                                                                                                                                individual.FIRST_NAME != null ? individual.FIRST_NAME.Trim() : "",
                                                                                                                                individual.SECOND_NAME != null ? individual.SECOND_NAME.Trim() : " ",
                                                                                                                                individual.THIRD_NAME != null ? individual.THIRD_NAME.Trim() : " ",
                                                                                                                                individual.FOURTH_NAME != null ? individual.FOURTH_NAME.Trim() : " ",
                                                                                                                                individual.COMMENTS1 != null ? individual.COMMENTS1.Trim() : " ",
                                                                                                                                individual.LISTED_ON != null ? individual.LISTED_ON.Trim() : " ",
                                                                                                                                individual.NATIONALITY != null ? individual.NATIONALITY.VALUE[0] != null ? individual.NATIONALITY.VALUE[0].Trim() : " " : " ",
                                                                                                                                (individual.INDIVIDUAL_DOCUMENT != null && individual.INDIVIDUAL_DOCUMENT.Count >0) ? individual.INDIVIDUAL_DOCUMENT[0].NUMBER != null ? individual.INDIVIDUAL_DOCUMENT[0].NUMBER.Trim() : " " : " ",
                                                                                                                                (individual.INDIVIDUAL_DATE_OF_BIRTH != null && individual.INDIVIDUAL_DATE_OF_BIRTH.Count>0) ? individual.INDIVIDUAL_DATE_OF_BIRTH[0].DATE != null ? individual.INDIVIDUAL_DATE_OF_BIRTH[0].DATE.Trim() : " " : " ",
                                                                                                                                (individual.INDIVIDUAL_ALIAS != null && individual.INDIVIDUAL_ALIAS.Count > 0) ? individual.INDIVIDUAL_ALIAS[0].ALIAS_NAME != null ? individual.INDIVIDUAL_ALIAS[0].ALIAS_NAME.Trim() : " " : " ",
                                                                                                                                (individual.INDIVIDUAL_PLACE_OF_BIRTH != null && individual.INDIVIDUAL_PLACE_OF_BIRTH.Count > 0) ? individual.INDIVIDUAL_PLACE_OF_BIRTH[0].CITY != null ? individual.INDIVIDUAL_PLACE_OF_BIRTH[0].CITY.Trim() : " " : " ",
                                                                                                                                (individual.INDIVIDUAL_ADDRESS != null && individual.INDIVIDUAL_ADDRESS.Count > 0) ? individual.INDIVIDUAL_ADDRESS[0].STREET != null ? individual.INDIVIDUAL_ADDRESS[0].STREET.Trim() : " " : " ",
                                                                                                                                individual.UN_LIST_TYPE != null ? individual.UN_LIST_TYPE.Trim() : " ",
                                                                                                                                out sPVError,
                                                                                                                                out sError);
                    if (sError.Trim().Length != 0)
                    {
                        listaErrores.Add("Error al intentar guardar el registro: " + (i + 1).ToString() + " :" + sError);
                    }
                    if (sPVError.Trim().Length != 0)
                    {
                        listaErrores.Add("Error al intentar guardar el registro: " + (i + 1).ToString() + " :" + sPVError);
                    }
                }
                catch (Exception ex)
                {
                    listaErrores.Add("Error al intentar guardar el registro: " + (i + 1).ToString() + " :" + ex.Message);
                }



            }


            if (listaErrores.Count > 0)
            {
                string mensaje = "";
                for (int i = 0; i < listaErrores.Count; i++)
                {
                    mensaje = mensaje + listaErrores[i].ToString() + " \n";
                }
                OKMessageBox1.ShowMessage(mensaje, "Error al guardar registros en carga masiva");
                btnImportarArchivo.Enabled = true;
            }
            else
            {

                OKMessageBox1.ShowMessage("Se ha realizado la carga masiva correctamente", "Atencion");
            }

            btnImportarArchivo.Enabled = true;



        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage(ex.Message, "Error al realizar carga masiva onu");
            btnImportarArchivo.Enabled = true;

        }

    }


    protected void btnBuscarPersonasOnu_Click(object sender, EventArgs e)
    {
        PnlCargarCampos.Visible = false;
        if (txtBuscar.Text == "")
        {
            OKMessageBox1.ShowMessage("Debe ingresar un valor en el campo de texto", "Error");
            limpiarGridOnu(); 
            limpiarPanelOnu();
            return;
        }

        if (!rdNumeroIdentificacion.Checked && !rdNombre.Checked)
        {
            OKMessageBox1.ShowMessage("Debe ingresar el tipo de busqueda", "Error");
            limpiarGridOnu();
            limpiarPanelOnu();
            return;
        }


        try
            {
            string tipoBusqueda = rdNumeroIdentificacion.Checked ? "I" : "N";
            DataSet dt = (new clsCargaMasiva((objGeneral)Session["servidor"])).obtenerDatosBusquedaCargaOnu(txtBuscar.Text, tipoBusqueda, out sError);
            if (sError.Trim().Length != 0)
            {
                OKMessageBox1.ShowMessage(sError, "Error");
                limpiarGridOnu();
                limpiarPanelOnu();
                return;
            }

            if (dt.Tables[0].Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No se encontraron valores con los datos ingresados", "Error");
                limpiarGridOnu();
                limpiarPanelOnu();
                return;
            }
            grdDatosXmlOnu.DataSource = dt.Tables[0];
            grdDatosXmlOnu.DataBind();
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage(ex.Message, "Error al obtener datos que no se encuentran en la carga masiva");
        }
    }



    void actualizarCargaMasivaOfac()
    {
        try
        {

            string nombre = "";
            List<string> listaErrores = new List<string>();
            foreach (GridViewRow row in grdDatosXml.Rows)
            {
                try
                {
                    nombre = (row.Cells[0].FindControl("txtNombre") as TextBox).Text;
                    bool guardarCargaMasivaTemporal = (new clsCargaMasiva((objGeneral)Session["servidor"])).actualizarCargaMasivaOfac((row.Cells[0].FindControl("txtNumeroRegistro") as TextBox).Text,
                                                                                                                                   (row.Cells[0].FindControl("txtNombre") as TextBox).Text,
                                                                                                                                   (row.Cells[0].FindControl("textPais") as TextBox).Text,
                                                                                                                                   (row.Cells[0].FindControl("txtDetalleConsulta") as TextBox).Text,
                                                                                                                                   out sPVError,
                                                                                                                                   out sError);
                    if (sError.Trim().Length != 0)
                    {
                        listaErrores.Add("Error al intentar guardar el registro: " + nombre + " " + sError);
                    }
                    if (sPVError.Trim().Length != 0)
                    {
                        listaErrores.Add("Error al intentar guardar el registro: " + nombre + " " + sPVError);
                    }

                }
                catch (Exception ex)
                {
                    listaErrores.Add("Error al intentar guardar el registro: " + nombre + " " + ex.Message);
                }


            }


            if (listaErrores.Count > 0)
            {
                string mensaje = "";
                for (int i = 0; i < listaErrores.Count; i++)
                {
                    mensaje = mensaje + listaErrores[i].ToString() + " \n";
                }
                OKMessageBox1.ShowMessage(mensaje, "Error al guardar registros en tabla temporal");
                limpiarGridOFAC();
                limpiarPanelOfac();
                btnImportarArchivo.Enabled = true;
            }
            else
            {
                OKMessageBox1.ShowMessage("Se ha realizado la actualizacion de manera exitosa", "Atencion");
                limpiarGridOFAC();
                limpiarPanelOfac();
            }

            btnImportarArchivo.Enabled = true;

        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage(ex.Message, "Error al realizar carga masiva temporal");
            limpiarGridOFAC();
            limpiarPanelOfac();
            btnImportarArchivo.Enabled = true;
        }

    }



    protected void grdDatosXmlOnu_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Seleccionar")
        {
            PnlCargarCampos.Visible = true;
            int fila = int.Parse(e.CommandArgument.ToString());
            GridViewRow row = grdDatosXmlOnu.Rows[fila];
            txtPrimerNombreIngreso.Text = (row.Cells[0].FindControl("txtPrimerNombre") as TextBox).Text;
            txtSegundoNombreIngreso.Text = (row.Cells[0].FindControl("txtSegundoNombre") as TextBox).Text;
            txtTercerNombreIngreso.Text = (row.Cells[0].FindControl("txtTercerNombre") as TextBox).Text;
            txtCuartoNombreIngreso.Text = (row.Cells[0].FindControl("txtCuartoNombre") as TextBox).Text;
            txtFechaIngresoI.Text = (row.Cells[0].FindControl("txtFechaIngreso") as TextBox).Text;
            txtNacionalidadIngreso.Text = (row.Cells[0].FindControl("txtNacionalidad") as TextBox).Text;
            txtFechaNacimientoIngreso.Text = (row.Cells[0].FindControl("txtFechaNacimiento") as TextBox).Text;
            txtLugarNacimientoOnuIngreso.Text = (row.Cells[0].FindControl("txtLugarNacimiento") as TextBox).Text;
            txtTituloOnuIngreso.Text = (row.Cells[0].FindControl("txtTitulo") as TextBox).Text;
            txtComentarioIngreso.Text = (row.Cells[0].FindControl("txtComentario") as TextBox).Text;
            txtIdentificacionOnuIngreso.Text = (row.Cells[0].FindControl("txtIdentificacion") as TextBox).Text;
            txtDireccionIngreso.Text = (row.Cells[0].FindControl("txtDireccion") as TextBox).Text;
            txtAliasIngreso.Text = (row.Cells[0].FindControl("txtAlias") as TextBox).Text;
            ViewState["filaActualizacion"] = fila;
        }
    }


    protected void btnActualizarRegistro_Click(object sender, EventArgs e)
    {
        int fila = (int)ViewState["filaActualizacion"];
        GridViewRow row = grdDatosXmlOnu.Rows[fila];
        (row.Cells[0].FindControl("txtPrimerNombre") as TextBox).Text = txtPrimerNombreIngreso.Text;
        (row.Cells[0].FindControl("txtSegundoNombre") as TextBox).Text = txtSegundoNombreIngreso.Text;
        (row.Cells[0].FindControl("txtTercerNombre") as TextBox).Text = txtTercerNombreIngreso.Text;
        (row.Cells[0].FindControl("txtCuartoNombre") as TextBox).Text = txtCuartoNombreIngreso.Text;
        (row.Cells[0].FindControl("txtFechaIngreso") as TextBox).Text = txtFechaIngresoI.Text;
        (row.Cells[0].FindControl("txtNacionalidad") as TextBox).Text = txtNacionalidadIngreso.Text;
        (row.Cells[0].FindControl("txtFechaNacimiento") as TextBox).Text = txtFechaNacimientoIngreso.Text;
        (row.Cells[0].FindControl("txtLugarNacimiento") as TextBox).Text = txtLugarNacimientoOnuIngreso.Text;
        (row.Cells[0].FindControl("txtTitulo") as TextBox).Text = txtTituloOnuIngreso.Text;
        (row.Cells[0].FindControl("txtComentario") as TextBox).Text = txtComentarioIngreso.Text;
        (row.Cells[0].FindControl("txtIdentificacion") as TextBox).Text = txtIdentificacionOnuIngreso.Text;
        (row.Cells[0].FindControl("txtDireccion") as TextBox).Text = txtDireccionIngreso.Text;
        (row.Cells[0].FindControl("txtAlias") as TextBox).Text = txtAliasIngreso.Text;
        PnlCargarCampos.Visible = false;
    }


    void realizarCargaMasivaEmpresasFantasmaTemp(HttpPostedFile file)
    {
        try
        {
            Boolean respuesta = (new clsCargaMasiva((objGeneral)Session["servidor"])).eliminarCargaMasivaEmpresasFantasma(out sPVError, out sError);
            
            if (sError.Trim().Length != 0)
            {
                OKMessageBox1.ShowMessage(sError, "Error al eliminar carga masiva");
                btnImportarArchivo.Enabled = true;
                return;
            }
            if (sPVError.Trim().Length != 0)
            {
                OKMessageBox1.ShowMessage(sPVError, "Error al eliminar carga masiva");
                btnImportarArchivo.Enabled = true;
                return;
            }


            List<string> listaErrores = new List<string>();

            string archivo = guardarArchivo();
            DataTable dt = DevolverDatos(archivo);

            DataTable dataTableFiltrado = dt.Clone();
            dt.AsEnumerable().Where(row => row["column1"].ToString() != "" && row["column2"].ToString() != "" && row["column3"].ToString() != "").ToList().ForEach(row => dataTableFiltrado.ImportRow(row));
            dataTableFiltrado.Rows.RemoveAt(0);


            for (int i = 0; i < dataTableFiltrado.Rows.Count; i++)
            {

                try
                {
                    bool guardarCargaMasivaTemporalOnu = (new clsCargaMasiva((objGeneral)Session["servidor"])).guardarCargaMasivaEmpresasFantasma(dataTableFiltrado.Rows[i]["Column2"].ToString().Trim(),
                                                                                                                                                  dataTableFiltrado.Rows[i]["Column3"].ToString().Trim(),
                                                                                                                                                  out sPVError,
                                                                                                                                                  out sError);
                    if (sError.Trim().Length != 0)
                    {
                        listaErrores.Add("Error al intentar guardar el registro: " + (i + 1).ToString() + " " + sError);
                    }
                    if (sPVError.Trim().Length != 0)
                    {
                        listaErrores.Add("Error al intentar guardar el registro: " + (i + 1).ToString() + " " + sPVError);
                    }
                }
                catch (Exception ex)
                {
                    listaErrores.Add("Error al intentar guardar el registro: " + (i + 1).ToString() + " " + ex.Message);
                }

            }

            if (listaErrores.Count > 0)
            {
                string mensaje = "";
                for (int i = 0; i < listaErrores.Count; i++)
                {
                    mensaje = mensaje + listaErrores[i].ToString() + " \n";
                }
                OKMessageBox1.ShowMessage(mensaje, "Error al guardar registros en tabla temporal");
                btnImportarArchivo.Enabled = true;
            }
            else
            {

                OKMessageBox1.ShowMessage("Se ha realizado la carga masiva correctamente", "Atencion");
            }
            btnImportarArchivo.Enabled = true;

        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage(ex.Message, "Error al realizar carga masiva empresas fantasma temporal");
            btnImportarArchivo.Enabled = true;
        }


    }


   
    void realizarCargaMasivaSentenciadosTemp()
    {
        try
        {
            List<string> listaErrores = new List<string>();

            string archivo = guardarArchivo();
            DataTable dt = DevolverDatos(archivo);

            if ((new clsCargaMasiva((objGeneral)Session["servidor"])).eliminarCargaMasivaTemporalSentenciados(out sPVError, out sError))
            {
                if (sError.Trim().Length != 0)
                {
                    OKMessageBox1.ShowMessage(sError, "Error al eliminar carga masiva temporal");
                    btnImportarArchivo.Enabled = true;
                    return;
                }
                if (sPVError.Trim().Length != 0)
                {
                    OKMessageBox1.ShowMessage(sPVError, "Error al eliminar carga masiva temporal");
                    btnImportarArchivo.Enabled = true;
                    return;
                }
            }


            dt.Rows.RemoveAt(0);


            for (int i = 0; i < dt.Rows.Count; i++)
            {

                try
                {
                    bool guardarCargaMasivaTemporalSentenciados = (new clsCargaMasiva((objGeneral)Session["servidor"])).guardarCargaMasivaSentenciados(dt.Rows[i]["Column1"].ToString().Trim(),
                                                                                                                                                       dt.Rows[i]["Column2"].ToString().Trim(),
                                                                                                                                                       dt.Rows[i]["Column3"].ToString().Trim(),
                                                                                                                                                       dt.Rows[i]["Column4"].ToString().Trim(),
                                                                                                                                                       dt.Rows[i]["Column5"].ToString().Trim(),
                                                                                                                                                       "T",
                                                                                                                                                      out sPVError,
                                                                                                                                                      out sError);
                    if (sError.Trim().Length != 0)
                    {
                        listaErrores.Add("Error al intentar guardar el registro: " + (i + 1).ToString() + " " + sError);
                    }
                    if (sPVError.Trim().Length != 0)
                    {
                        listaErrores.Add("Error al intentar guardar el registro: " + (i + 1).ToString() + " " + sPVError);
                    }
                }
                catch (Exception ex)
                {
                    listaErrores.Add("Error al intentar guardar el registro: " + (i + 1).ToString() + " " + ex.Message);
                }

            }

            obtenerDatosNoGuardadosCargaMasivaSentenciados();


            if (listaErrores.Count > 0)
            {
                string mensaje = "";
                for (int i = 0; i < listaErrores.Count; i++)
                {
                    mensaje = mensaje + listaErrores[i].ToString() + " \n";
                }
                OKMessageBox1.ShowMessage(mensaje, "Error al guardar registros en tabla temporal");
                btnImportarArchivo.Enabled = true;
            }
            btnImportarArchivo.Enabled = true;

        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage(ex.Message, "Error al realizar carga masiva sentenciados");
            btnImportarArchivo.Enabled = true;
        }


    }

    void obtenerDatosNoGuardadosCargaMasivaSentenciados()
    {
        try
        {
            DataSet dt = (new clsCargaMasiva((objGeneral)Session["servidor"])).obtenerDatosNoGuardadosCargaMasivaSentenciados(out sError);
            if (sError.Trim().Length != 0)
            {
                lblVerificacionDeDatosCargados.Text = sError;
                return;
            }

            if (dt.Tables[0].Rows.Count == 0)
            {
                lblVerificacionDeDatosCargados.Text = "Los datos del archivo ya han sido ingresados en la base";
                return;
            }
            grdSentenciados.DataSource = dt.Tables[0];
            grdSentenciados.DataBind();
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage(ex.Message, "Error al obtener datos que no se encuentran en la carga masiva\"");
        }
    }


    void realizarCargaMasivaSentenciados()
    {
        if (grdSentenciados.Rows.Count == 0)
        {
            OKMessageBox1.ShowMessage("No hay registros para guardar en carga masiva de sentenciados", "Error");
            return;
        }
        try
        {
            List<string> listaErrores = new List<string>();
            foreach (GridViewRow row in grdSentenciados.Rows)
            {
                if (row.RowType == DataControlRowType.DataRow)
                {
                    string tipoIdentificacionn = "";
                    if ((row.Cells[0].FindControl("txtIdentificacionSentenciado") as TextBox).Text.Length == 10)
                    {
                        tipoIdentificacionn = "cedula";
                    }else if ((row.Cells[0].FindControl("txtIdentificacionSentenciado") as TextBox).Text.Length == 9)
                    {
                        tipoIdentificacionn = "pasaporte";
                    }else if ((row.Cells[0].FindControl("txtIdentificacionSentenciado") as TextBox).Text.Length == 13)
                    {
                        tipoIdentificacionn = "ruc";
                    }
                    else{
                        tipoIdentificacionn = "desconocido";
                    }


                    try
                    {
                        bool guardarCargaMasivaSentenciados = (new clsCargaMasiva((objGeneral)Session["servidor"])).guardarCargaMasivaSentenciados(tipoIdentificacionn,
                                                                                                                                                  (row.Cells[0].FindControl("txtIdentificacionSentenciado") as TextBox).Text,
                                                                                                                                                  (row.Cells[0].FindControl("txtNombresSentenciado") as TextBox).Text,
                                                                                                                                                  (row.Cells[0].FindControl("txtApellidosSentenciado") as TextBox).Text,
                                                                                                                                                  (row.Cells[0].FindControl("txtNacionalidadSentenciado") as TextBox).Text,
                                                                                                                                                   "N",
                                                                                                                                                   out sPVError,
                                                                                                                                                   out sError);
                        if (sError.Trim().Length != 0)
                        {
                            listaErrores.Add("Error al intentar guardar el registro: " + (row.Cells[0].FindControl("txtNombresSentenciado") as TextBox).Text);
                        }
                        if (sPVError.Trim().Length != 0)
                        {
                            listaErrores.Add("Error al intentar guardar el registro: " + (row.Cells[0].FindControl("txtNombresSentenciado") as TextBox).Text);
                        }
                    }
                    catch (Exception ex)
                    {
                        listaErrores.Add("Error al momento de guardar el registro :" + ex.Message);
                    }

                }
            }

            if (listaErrores.Count > 0)
            {
                string mensaje = "";
                for (int i = 0; i < listaErrores.Count; i++)
                {
                    mensaje = mensaje + listaErrores[i].ToString() + " \n";
                }
                OKMessageBox1.ShowMessage(mensaje, "Error al guardar registros");
                limpiarGridSentenciados();
            }
            else
            {
                OKMessageBox1.ShowMessage("Se ha guardado los datos exitosamente ", "GUARDADO EXITOSO");
                limpiarGridSentenciados();
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage(ex.Message, "Error al realizar carga masiva sentenciados");
        }
    }


    DataTable DevolverDatos(string sFile)
    {
        WorkBook m_book = new WorkBook();
        m_book.readXLSX(sFile);

        //Read data from spreadsheet.
        DataTable customersTable = m_book.ExportDataTable();
        return customersTable;
    }

  

   
    void limpiarPanelOnu()
    {
        PnlCargarCampos.Visible = false;
        txtPrimerNombreIngreso.Text = "";
        txtSegundoNombreIngreso.Text = "";
        txtTercerNombreIngreso.Text = "";
        txtCuartoNombreIngreso.Text = "";
        txtComentarioIngreso.Text = "";
        txtBuscar.Text = "";
    }
    void limpiarPanelEmpresasFantasma()
    {
        panelEmpresasFantasma.Visible = false;
        txtBuscarEmpresasFantasma.Text = "";
        txtIdentificacionEmpresaFantasmaIngreso.Text = "";
        txtNombreEmpresaFanstamaIngreso.Text = "";
        txtBuscarEmpresasFantasma.Text = "";
    }


    void limpiarPanelOfac()
    {
        pnlOfac.Visible = false;
        txtBuscarOfac.Text = "";
        txtNombreOfacIngreso.Text = "";
        txtBuscarOfac.Text = "";
    }

    void limpiarPanelSentenciado()
    {
        pnlSentenciados.Visible = false;
        txtBuscarSentenciado.Text = "";
        txtIdentificacionSentenciadoIngreso.Text = "";
        txtNombreSentenciadoIngreso.Text = "";
        txtApellidosSentenciadoIngreso.Text = "";
        txtNacionalidadSentenciadoIngreso.Text = "";
        txtBuscarSentenciado.Text = "";
    }

    void limpiarPanelPeps()
    {
        panelPeps.Visible = false;
        txtBuscarPeps.Text = "";
        txtNombresPepsIngreso.Text = "";
        txtDePuestoPepsIngreso.Text = "";
        txtEntidadPepsIngreso.Text = "";
        txtEstadoPepsIngreso.Text = "";
    }


    protected void btnBuscarEmpresasFantasma_Click(object sender, EventArgs e)
    {
        panelEmpresasFantasma.Visible = false;
        if (txtBuscarEmpresasFantasma.Text == "")
        {
            OKMessageBox1.ShowMessage("Debe ingresar un valor en el campo de texto", "Error");
            limpiarPanelEmpresasFantasma();
            limpiarGridEmpresasFantasma();
            return;
        }

        if (!rbIdentificacionEmpresasFantasma.Checked && !rbNombresEmpresasFantasma.Checked)
        {
            OKMessageBox1.ShowMessage("Debe ingresar el tipo de busqueda", "Error");
            limpiarPanelEmpresasFantasma();
            limpiarGridEmpresasFantasma();
            return;
        }


        try
        {
            string tipoBusqueda = rbIdentificacionEmpresasFantasma.Checked ? "I" : "N";
            DataSet dt = (new clsCargaMasiva((objGeneral)Session["servidor"])).obtenerDatosBusquedaCargaEmpresasFantasma(txtBuscarEmpresasFantasma.Text, tipoBusqueda, out sError);
            if (sError.Trim().Length != 0)
            {

                OKMessageBox1.ShowMessage(sError, "Error");
                limpiarPanelEmpresasFantasma();
                limpiarGridEmpresasFantasma();
                return;
            }

            if (dt.Tables[0].Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No se obtuvo datos con los valores ingresados", "Atencion");
                limpiarPanelEmpresasFantasma();
                limpiarGridEmpresasFantasma();
                return;
            }
            grCargaMasivaEmpresasFantasma.DataSource = dt.Tables[0];
            grCargaMasivaEmpresasFantasma.DataBind();
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage(ex.Message, "Error al obtener datos que no se encuentran en la carga masiva");
        }

    }

    protected void btnActualizarEmpresasFantasma_Click(object sender, EventArgs e)
    {
        int fila = (int)ViewState["filaActualizacionEmpresaFantasma"];
        GridViewRow row = grCargaMasivaEmpresasFantasma.Rows[fila];
        (row.Cells[0].FindControl("txtRuc") as TextBox).Text = txtIdentificacionEmpresaFantasmaIngreso.Text;
        (row.Cells[0].FindControl("txtRazonSocial") as TextBox).Text = txtNombreEmpresaFanstamaIngreso.Text;
        panelEmpresasFantasma.Visible=false;
    }

    protected void btnBuscarOfac_Click(object sender, EventArgs e)
    {
        pnlOfac.Visible = false;
        try
        {
            if (txtBuscarOfac.Text == "")
            {
                OKMessageBox1.ShowMessage("Debe ingresar un valor en el campo de texto", "Error");
                limpiarPanelOfac();
                limpiarGridOFAC();
                return;
            }

            if (!rdbNombreOfac.Checked)
            {
                OKMessageBox1.ShowMessage("Debe ingresar el tipo de busqueda", "Error");
                limpiarPanelOfac();
                limpiarGridOFAC();
                return;
            }

            try
            {
                DataSet dt = (new clsCargaMasiva((objGeneral)Session["servidor"])).obtenerDatosBusquedaCargaOfac(txtBuscarOfac.Text, out sError);
                if (sError.Trim().Length != 0)
                {
                    OKMessageBox1.ShowMessage(sError, "Error");
                    limpiarPanelOfac();
                    limpiarGridOFAC();
                    return;
                }

                if (dt.Tables[0].Rows.Count == 0)
                {
                    OKMessageBox1.ShowMessage("No se obtuvo datos con los valores ingresados", "Atencion");
                    limpiarPanelOfac();
                    limpiarGridOFAC();
                    return;
                }
                grdDatosXml.DataSource = dt.Tables[0];
                grdDatosXml.DataBind();
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage(ex.Message, "Error al obtener datos en la carga masiva");
            }


        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage(ex.Message, "Error al buscar");
        }
        
    }

    protected void btnActualizarOfac_Click(object sender, EventArgs e)
    {
        int fila = (int)ViewState["filaActualizacionOfac"];
        GridViewRow row = grdDatosXml.Rows[fila];
        (row.Cells[0].FindControl("txtNombre") as TextBox).Text = txtNombreOfacIngreso.Text;
        (row.Cells[0].FindControl("textPais") as TextBox).Text = txtPaisOfacIngreso.Text;
        (row.Cells[0].FindControl("txtDetalleConsulta") as TextBox).Text = txtDetalleConsultaOfacIngreso.Text;
        pnlOfac.Visible = false;
    }

    public string guardarArchivo()
    {
        string ruta = Server.MapPath("~/xlsx");
        // Si el directorio no existe, crearlo
        if (!Directory.Exists(ruta))
            Directory.CreateDirectory(ruta);


        string archivo = String.Format("{0}\\{1}", ruta, FileUpload.PostedFile.FileName);

        if (File.Exists(archivo))
        {
            File.Delete(archivo);
        }

        FileUpload.SaveAs(archivo);

        return archivo;
    }

   
    protected void btnBuscarSentenciado_Click(object sender, EventArgs e)
    {

        try
        {
            pnlSentenciados.Visible = false;

            if (txtBuscarSentenciado.Text == "")
            {
                OKMessageBox1.ShowMessage("Debe ingresar un valor en el campo de texto", "Error");
                limpiarPanelSentenciado();
                return;
            }

            if (!rdIdentificacionSen.Checked && !rdNombresSentenciado.Checked)
            {
                OKMessageBox1.ShowMessage("Debe ingresar el tipo de busqueda", "Error");
                limpiarPanelSentenciado();
                return;
            }

            lblValidacionSentenciados.Text = "";

            if (grdSentenciados.Rows.Count == 0)
            {
                lblValidacionSentenciados.Text = "No hay datos existentes";
                return;
            }


            bool sinRegistros = false;
            for (int i = 0; i < grdSentenciados.Rows.Count; i++)
            {
                GridViewRow row = grdSentenciados.Rows[i];
                TextBox txtIdentificacionSentenciado = (row.Cells[0].FindControl("txtIdentificacionSentenciado") as TextBox);
                TextBox txtNombresSentenciado = (row.Cells[0].FindControl("txtNombresSentenciado") as TextBox);
                TextBox txtApellidosSentenciado = (row.Cells[0].FindControl("txtApellidosSentenciado") as TextBox);
                TextBox txtNacionalidadSentenciado = (row.Cells[0].FindControl("txtNacionalidadSentenciado") as TextBox);

                if (txtNombresSentenciado.Text.Trim().Contains(txtBuscarSentenciado.Text) && rdNombresSentenciado.Checked)
                {
                    sinRegistros = true;
                    pnlSentenciados.Visible = true;
                    txtIdentificacionSentenciadoIngreso.Text = txtIdentificacionSentenciado.Text;
                    txtNombreSentenciadoIngreso.Text = txtNombresSentenciado.Text;
                    txtApellidosSentenciadoIngreso.Text = txtApellidosSentenciado.Text;
                    txtNacionalidadSentenciadoIngreso.Text = txtNacionalidadSentenciado.Text;
                    ViewState["filaActualizacionSentenciados"] = i;


                }

                if (txtIdentificacionSentenciado.Text.Trim().Contains(txtBuscarSentenciado.Text) && rdIdentificacionSen.Checked)
                {
                    sinRegistros = true;
                    PnlCargarCampos.Visible = true;
                    pnlSentenciados.Visible = true;
                    txtIdentificacionSentenciadoIngreso.Text = txtIdentificacionSentenciado.Text;
                    txtNombreSentenciadoIngreso.Text = txtNombresSentenciado.Text;
                    txtApellidosSentenciadoIngreso.Text = txtApellidosSentenciado.Text;
                    txtNacionalidadSentenciadoIngreso.Text = txtNacionalidadSentenciado.Text;
                    ViewState["filaActualizacionSentenciados"] = i;
                }
            }

            if (!sinRegistros)
            {
                lblValidacionSentenciados.Text = "No hay datos que se asemejen a la busqueda";
                limpiarPanelSentenciado();
                return;
            }
        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage(ex.Message, "Error al buscar");
        }
    }

    protected void btnActualizarSentenciado_Click(object sender, EventArgs e)
    {
        int fila = (int)ViewState["filaActualizacionSentenciados"];
        GridViewRow row = grdSentenciados.Rows[fila];
        (row.Cells[0].FindControl("txtIdentificacionSentenciado") as TextBox).Text = txtIdentificacionSentenciadoIngreso.Text;
        (row.Cells[0].FindControl("txtNombresSentenciado") as TextBox).Text = txtNombreSentenciadoIngreso.Text;
        (row.Cells[0].FindControl("txtApellidosSentenciado") as TextBox).Text = txtApellidosSentenciadoIngreso.Text;
        (row.Cells[0].FindControl("txtNacionalidadSentenciado") as TextBox).Text = txtNacionalidadSentenciadoIngreso.Text;
        pnlSentenciados.Visible = false;
    }


    void realizarCargaMasivaPepsTemp()
    {
        try
        {

            Boolean respuesta = (new clsCargaMasiva((objGeneral)Session["servidor"])).eliminarCargaMasivaPeps(out sPVError, out sError);

            if (sError.Trim().Length != 0)
            {
                OKMessageBox1.ShowMessage(sError, "Error al eliminar carga masiva");
                btnImportarArchivo.Enabled = true;
                return;
            }
            if (sPVError.Trim().Length != 0)
            {
                OKMessageBox1.ShowMessage(sPVError, "Error al eliminar carga masiva");
                btnImportarArchivo.Enabled = true;
                return;
            }


            List<string> listaErrores = new List<string>();

            string archivo = guardarArchivo();
            DataTable dt = DevolverDatos(archivo);
            dt.Rows.RemoveAt(0);


            for (int i = 0; i < dt.Rows.Count; i++)
            {

                try
                {
                    bool guardarCargaMasivaTemporalSentenciados = (new clsCargaMasiva((objGeneral)Session["servidor"])).guardarCargaMasivaPeps( dt.Rows[i]["Column1"].ToString().Trim(),
                                                                                                                                                dt.Rows[i]["Column2"].ToString().Trim(),
                                                                                                                                                dt.Rows[i]["Column3"].ToString().Trim(),
                                                                                                                                                dt.Rows[i]["Column4"].ToString().Trim(),
                                                                                                                                                "",
                                                                                                                                                out sPVError,
                                                                                                                                                out sError);
                    if (sError.Trim().Length != 0)
                    {
                        listaErrores.Add("Error al intentar guardar el registro: " + (i + 1).ToString() + " " + sError);
                    }
                    if (sPVError.Trim().Length != 0)
                    {
                        listaErrores.Add("Error al intentar guardar el registro: " + (i + 1).ToString() + " " + sPVError);
                    }
                }
                catch (Exception ex)
                {
                    listaErrores.Add("Error al intentar guardar el registro: " + (i + 1).ToString() + " " + ex.Message);
                }

            }

            if (listaErrores.Count > 0)
            {
                string mensaje = "";
                for (int i = 0; i < listaErrores.Count; i++)
                {
                    mensaje = mensaje + listaErrores[i].ToString() + " \n";
                }
                OKMessageBox1.ShowMessage(mensaje, "Error al guardar registros en tabla temporal");
                btnImportarArchivo.Enabled = true;
            }
            else
            {

                OKMessageBox1.ShowMessage("Se ha realizado la carga masiva correctamente", "Atencion");
            }
            btnImportarArchivo.Enabled = true;

        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage(ex.Message, "Error al realizar carga masiva sentenciados");
            btnImportarArchivo.Enabled = true;
        }


    }

    protected void btnBuscarPeps_Click(object sender, EventArgs e)
    {
        panelPeps.Visible = false;
        try
        {

            if (txtBuscarPeps.Text == "")
            {
                OKMessageBox1.ShowMessage("Debe ingresar un valor en el campo de texto", "Error");
                limpiarPanelPeps();
                limpiarGridPeps();
                return;
            }

            if (!rdbIdentificacionPeps.Checked && !rdbNombresPeps.Checked)
            {
                OKMessageBox1.ShowMessage("Debe ingresar el tipo de busqueda", "Error");
                limpiarPanelPeps();
                limpiarGridPeps();
                return;
            }

            try
            {
                string tipoBusqueda = rdbIdentificacionPeps.Checked ? "I" : "N";
                DataSet dt = (new clsCargaMasiva((objGeneral)Session["servidor"])).obtenerDatosBusquedaCargaPeps(txtBuscarPeps.Text, tipoBusqueda, out sError);
                if (sError.Trim().Length != 0)
                {
                    OKMessageBox1.ShowMessage(sError,"Error");
                    limpiarPanelPeps();
                    limpiarGridPeps();
                    return;
                }

                if (dt.Tables[0].Rows.Count == 0)
                {
                    OKMessageBox1.ShowMessage("No se obtuvo datos con los valores ingresados","Atencion");
                    limpiarPanelPeps();
                    limpiarGridPeps();
                    return;
                }
                grdPeps.DataSource = dt.Tables[0];
                grdPeps.DataBind();
            }
            catch (Exception ex)
            {
                OKMessageBox1.ShowMessage(ex.Message, "Error al obtener datos que no se encuentran en la carga masiva");
            }

        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage(ex.Message, "Error al buscar");
        }
    }

    protected void btnActualizarPeps_Click(object sender, EventArgs e)
    {

        int fila = (int)ViewState["filaActualizacionPeps"];
        GridViewRow row = grdPeps.Rows[fila];
        (row.Cells[0].FindControl("txtNombresPeps") as TextBox).Text = txtNombresPepsIngreso.Text;
        (row.Cells[0].FindControl("txtDePuestoPeps") as TextBox).Text = txtDePuestoPepsIngreso.Text;
        (row.Cells[0].FindControl("txtEntidadPeps") as TextBox).Text = txtEntidadPepsIngreso.Text;
        (row.Cells[0].FindControl("txtEstadoPeps") as TextBox).Text = txtEstadoPepsIngreso.Text;
        panelPeps.Visible = false;
    }

   


    protected void btnGuardarCargaMasiva_Click(object sender, EventArgs e)
    {
        btnGuardarCargaMasiva.Enabled = false;
        realizarCargaMasivaSentenciados();
        limpiarPanelSentenciado();
        limpiarGridSentenciados();

    }



    protected void btnActualizarDatosCargaMasiva_Click(object sender, EventArgs e)
    {

        List<string> listaErrores = new List<string>();
        if (TabContainer1.ActiveTabIndex == 0)
        {
            if (grdDatosXml.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No hay datos para actualizar", "Atencion");
                return;
            }
            actualizarCargaMasivaOfac();
        }
        if (TabContainer1.ActiveTabIndex == 1)
        {
            if (grdDatosXmlOnu.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No hay datos para actualizar", "Atencion");
                return;
            }
            realizarActualizacionCargamasivaOnu();
        }else if (TabContainer1.ActiveTabIndex == 2)
        {
            if (grCargaMasivaEmpresasFantasma.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No hay datos para actualizar", "Atencion");
                return;
            }
            realizarActualizacionCargamasivaEmpresasFantasma();
        }else if (TabContainer1.ActiveTabIndex == 4)
        {
            if (grdPeps.Rows.Count == 0)
            {
                OKMessageBox1.ShowMessage("No hay datos para actualizar", "Atencion");
                return;
            }
            realizarActualizacionCargaMasivaPeps();
        }

    }

    void realizarActualizacionCargamasivaOnu()
    {
        try
        {
            List<string> listaErrores = new List<string>();


            foreach (GridViewRow row in grdDatosXmlOnu.Rows)
            {

                string nombre = (row.Cells[0].FindControl("txtPrimerNombre") as TextBox).Text + " " +
                (row.Cells[0].FindControl("txtSegundoNombre") as TextBox).Text + " " +
                (row.Cells[0].FindControl("txtTercerNombre") as TextBox).Text + " " +
                (row.Cells[0].FindControl("txtCuartoNombre") as TextBox).Text;
                try
                {


                    bool guardarCargaMasivaTemporalOnu = (new clsCargaMasiva((objGeneral)Session["servidor"])).actualizarCargaMasivaOnu((row.Cells[0].FindControl("txtNumeroReferencia") as TextBox).Text,
                                                                                                                                        (row.Cells[0].FindControl("txtPrimerNombre") as TextBox).Text,
                                                                                                                                        (row.Cells[0].FindControl("txtSegundoNombre") as TextBox).Text,
                                                                                                                                        (row.Cells[0].FindControl("txtTercerNombre") as TextBox).Text,
                                                                                                                                        (row.Cells[0].FindControl("txtCuartoNombre") as TextBox).Text,
                                                                                                                                        (row.Cells[0].FindControl("txtComentario") as TextBox).Text,
                                                                                                                                        (row.Cells[0].FindControl("txtFechaIngreso") as TextBox).Text,
                                                                                                                                        (row.Cells[0].FindControl("txtNacionalidad") as TextBox).Text,
                                                                                                                                        (row.Cells[0].FindControl("txtIdentificacion") as TextBox).Text,
                                                                                                                                        (row.Cells[0].FindControl("txtFechaNacimiento") as TextBox).Text,
                                                                                                                                        (row.Cells[0].FindControl("txtAlias") as TextBox).Text,
                                                                                                                                        (row.Cells[0].FindControl("txtLugarNacimiento") as TextBox).Text,
                                                                                                                                        (row.Cells[0].FindControl("txtDireccion") as TextBox).Text,
                                                                                                                                        (row.Cells[0].FindControl("txtTitulo") as TextBox).Text,
                                                                                                                                        out sPVError,
                                                                                                                                        out sError);



                    if (sError.Trim().Length != 0)
                    {
                        listaErrores.Add("Error al intentar guardar el registro: " + nombre + " :" + sError);
                    }
                    if (sPVError.Trim().Length != 0)
                    {
                        listaErrores.Add("Error al intentar guardar el registro: " + nombre + " :" + sPVError);
                    }
                }
                catch (Exception ex)
                {
                    listaErrores.Add("Error al intentar guardar el registro: " + nombre + " :" + ex.Message);
                }
            }


            if (listaErrores.Count > 0)
            {
                string mensaje = "";
                for (int i = 0; i < listaErrores.Count; i++)
                {
                    mensaje = mensaje + listaErrores[i].ToString() + " \n";
                }
                OKMessageBox1.ShowMessage(mensaje, "Error al actualizar registros en carga masiva");
                limpiarGridOnu();
                limpiarPanelOnu();
            }
            else
            {

                OKMessageBox1.ShowMessage("Se ha realizado la actualizacion correctamente", "Atencion");
                limpiarGridOnu();
                limpiarPanelOnu();
            }

        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage(ex.Message, "Error al actualizar registros en carga masiva");
        }
    }


    void realizarActualizacionCargamasivaEmpresasFantasma()
    {
        try
        {
            List<string> listaErrores = new List<string>();

            string nombre = "";
            foreach (GridViewRow row in grCargaMasivaEmpresasFantasma.Rows)
            {

                try
                {

                    nombre = (row.Cells[0].FindControl("txtRazonSocial") as TextBox).Text;

                    bool guardarCargaMasivaTemporalOnu = (new clsCargaMasiva((objGeneral)Session["servidor"])).actualizarCargaMasivaEmpresasFantasma((row.Cells[0].FindControl("txtNumeroRegistro") as TextBox).Text,
                                                                                                                                                    (row.Cells[0].FindControl("txtRuc") as TextBox).Text,
                                                                                                                                                    (row.Cells[0].FindControl("txtRazonSocial") as TextBox).Text,
                                                                                                                                                    out sPVError,
                                                                                                                                                    out sError);



                    if (sError.Trim().Length != 0)
                    {
                        listaErrores.Add("Error al intentar guardar el registro: " + nombre + " :" + sError);
                    }
                    if (sPVError.Trim().Length != 0)
                    {
                        listaErrores.Add("Error al intentar guardar el registro: " + nombre + " :" + sPVError);
                    }
                }
                catch (Exception ex)
                {
                    listaErrores.Add("Error al intentar guardar el registro: " + nombre + " :" + ex.Message);
                }
            }


            if (listaErrores.Count > 0)
            {
                string mensaje = "";
                for (int i = 0; i < listaErrores.Count; i++)
                {
                    mensaje = mensaje + listaErrores[i].ToString() + " \n";
                }
                OKMessageBox1.ShowMessage(mensaje, "Error al actualizar registros en carga masiva");
                limpiarGridEmpresasFantasma();
                limpiarPanelEmpresasFantasma();
            }
            else
            {

                OKMessageBox1.ShowMessage("Se ha realizado la actualizacion correctamente", "Atencion");
                limpiarGridEmpresasFantasma();
                limpiarPanelEmpresasFantasma();
            }

        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage(ex.Message, "Error al actualizar registros en carga masiva");
        }
    }

    void realizarActualizacionCargaMasivaPeps()
    {
        try
        {
            List<string> listaErrores = new List<string>();
            string nombre= "";
            foreach (GridViewRow row in grdPeps.Rows)
            {

                try
                {
                    nombre = (row.Cells[0].FindControl("txtNombresPeps") as TextBox).Text;

                    bool guardarCargaMasivaTemporalSentenciados = (new clsCargaMasiva((objGeneral)Session["servidor"])).actualizarCargaMasivaPeps((row.Cells[0].FindControl("txtIdentificacionPeps") as TextBox).Text,
                                                                                                                                                (row.Cells[0].FindControl("txtNombresPeps") as TextBox).Text,
                                                                                                                                                (row.Cells[0].FindControl("txtDePuestoPeps") as TextBox).Text,
                                                                                                                                                (row.Cells[0].FindControl("txtEntidadPeps") as TextBox).Text,
                                                                                                                                                (row.Cells[0].FindControl("txtEstadoPeps") as TextBox).Text,
                                                                                                                                                out sPVError,
                                                                                                                                                out sError);
                    if (sError.Trim().Length != 0)
                    {
                        listaErrores.Add("Error al intentar guardar el registro: " + nombre + " " + sError);
                    }
                    if (sPVError.Trim().Length != 0)
                    {
                        listaErrores.Add("Error al intentar guardar el registro: " + nombre + " " + sPVError);
                    }
                }
                catch (Exception ex)
                {
                    listaErrores.Add("Error al intentar guardar el registro: " + nombre + " " + ex.Message);
                }

            }

            if (listaErrores.Count > 0)
            {
                string mensaje = "";
                for (int i = 0; i < listaErrores.Count; i++)
                {
                    mensaje = mensaje + listaErrores[i].ToString() + " \n";
                }
                OKMessageBox1.ShowMessage(mensaje, "Error al actualizar registros en carga masiva");
                limpiarGridPeps();
                limpiarPanelPeps();
            }
            else
            {
                OKMessageBox1.ShowMessage("Se ha realizado la actualizacion correctamente", "Atencion");
                limpiarGridPeps();
                limpiarPanelPeps();
            }

        }
        catch (Exception ex)
        {
            OKMessageBox1.ShowMessage(ex.Message, "Error al realizar carga masiva sentenciados");
            btnImportarArchivo.Enabled = true;
        }


    }


    protected void TabContainer1_ActiveTabChanged(object sender, EventArgs e)
    {
        if (TabContainer1.ActiveTabIndex == 3)
        {
            btnActualizarDatosCargaMasiva.Visible = false;
            btnGuardarCargaMasiva.Visible=true;
        }
        else
        {
            btnActualizarDatosCargaMasiva.Visible = true;
            btnGuardarCargaMasiva.Visible = false;
        }
    }

    protected void grCargaMasivaEmpresasFantasma_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Seleccionar")
        {
            panelEmpresasFantasma.Visible = true;
            int fila = int.Parse(e.CommandArgument.ToString());
            GridViewRow row = grCargaMasivaEmpresasFantasma.Rows[fila];
            txtIdentificacionEmpresaFantasmaIngreso.Text = (row.Cells[0].FindControl("txtRuc") as TextBox).Text;
            txtNombreEmpresaFanstamaIngreso.Text = (row.Cells[0].FindControl("txtRazonSocial") as TextBox).Text;
            ViewState["filaActualizacionEmpresaFantasma"] = fila;

        }
    }

    protected void grdPeps_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Seleccionar")
        {
            panelPeps.Visible = true;
            int fila = int.Parse(e.CommandArgument.ToString());
            GridViewRow row = grdPeps.Rows[fila];
            txtNombresPepsIngreso.Text = (row.Cells[0].FindControl("txtNombresPeps") as TextBox).Text;
            txtDePuestoPepsIngreso.Text = (row.Cells[0].FindControl("txtDePuestoPeps") as TextBox).Text;
            txtEntidadPepsIngreso.Text = (row.Cells[0].FindControl("txtEntidadPeps") as TextBox).Text;
            txtEstadoPepsIngreso.Text = (row.Cells[0].FindControl("txtEstadoPeps") as TextBox).Text;
            ViewState["filaActualizacionPeps"] = fila;
        }
    }

    protected void grdDatosXml_RowCommand(object sender, GridViewCommandEventArgs e)
    {
        if (e.CommandName == "Seleccionar")
        {
            pnlOfac.Visible = true;
            int fila = int.Parse(e.CommandArgument.ToString());
            GridViewRow row = grdDatosXml.Rows[fila];
            txtNombreOfacIngreso.Text = (row.Cells[0].FindControl("txtNombre") as TextBox).Text;
            txtPaisOfacIngreso.Text = (row.Cells[0].FindControl("textPais") as TextBox).Text;
            txtDetalleConsultaOfacIngreso.Text = (row.Cells[0].FindControl("txtDetalleConsulta") as TextBox).Text;
            ViewState["filaActualizacionOfac"] = fila;
        }
    }
}