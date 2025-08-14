using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.IO;
using System.IO.Compression;
//using System.Windows.Forms;
using System.Drawing;
using CapaDatosDAL;
using CapaDatosObjetos;
using System.Security.Cryptography; //para generar hash
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using CapaDatosGeneradorReportes;
using Ionic.Zip;

public class clsReporteSeps
{
    public string id_reporte;
    private string dia;
    private string mes;
    private string anno;
    private string RutaZip;
    public clsReporteSeps(string uid_reporte, string udia, string umes, string uanno)
    {
        id_reporte = uid_reporte;
        dia = udia;
        mes = umes;
        anno = uanno;
    }
    public clsCabezera Generar_Cabezera_Fichero()
    {
        string sError;
        string codigo_entidad = "";
        try
        {
            DataSet dt1 = ((new clsReportes(new objGeneral().SUser, new objGeneral().SPassword, new objGeneral().SServidor)).CargarDatosSql("SELECT * FROM temp_codigo_institucion_seps ", out sError));
            codigo_entidad = dt1.Tables[0].Rows[0][0].ToString();
        }
        catch
        {
            //MessageBox.Show("Error en TEMP_CODIGO_INSTITUCION_SEPS");
        }
        DataSet dt2 = new DataSet();
        switch (id_reporte)
        {
            case "R01": dt2 = ((new clsReportes(new objGeneral().SUser, new objGeneral().SPassword, new objGeneral().SServidor)).CargarDatosSql("SELECT COUNT(*) FROM TEMP_R01", out sError));
                break;
            case "R02": dt2 = ((new clsReportes(new objGeneral().SUser, new objGeneral().SPassword, new objGeneral().SServidor)).CargarDatosSql("SELECT COUNT(*) FROM TEMP_R02", out sError));
                break;
            case "R03": dt2 = ((new clsReportes(new objGeneral().SUser, new objGeneral().SPassword, new objGeneral().SServidor)).CargarDatosSql("SELECT '0' FROM dual ", out sError));
                break;
            case "R04": dt2 = ((new clsReportes(new objGeneral().SUser, new objGeneral().SPassword, new objGeneral().SServidor)).CargarDatosSql("SELECT COUNT(*) FROM TEMP_R04", out sError));
                break;
            case "R05": dt2 = ((new clsReportes(new objGeneral().SUser, new objGeneral().SPassword, new objGeneral().SServidor)).CargarDatosSql("SELECT COUNT(*) FROM TEMP_R05", out sError));
                break;
            case "R06": dt2 = ((new clsReportes(new objGeneral().SUser, new objGeneral().SPassword, new objGeneral().SServidor)).CargarDatosSql("SELECT COUNT(*) FROM TEMP_R06", out sError));
                break;
            case "R07": dt2 = ((new clsReportes(new objGeneral().SUser, new objGeneral().SPassword, new objGeneral().SServidor)).CargarDatosSql("SELECT COUNT(*) FROM TEMP_R07", out sError));
                break;

            case "R08": dt2 = ((new clsReportes(new objGeneral().SUser, new objGeneral().SPassword, new objGeneral().SServidor)).CargarDatosSql("SELECT '0' FROM dual ", out sError));
                break;

            case "R09": dt2 = ((new clsReportes(new objGeneral().SUser, new objGeneral().SPassword, new objGeneral().SServidor)).CargarDatosSql("SELECT '0' FROM dual ", out sError));
                break;

            case "R20": dt2 = ((new clsReportes(new objGeneral().SUser, new objGeneral().SPassword, new objGeneral().SServidor)).CargarDatosSql("SELECT '0' FROM dual ", out sError));
                break;

            case "R21": dt2 = ((new clsReportes(new objGeneral().SUser, new objGeneral().SPassword, new objGeneral().SServidor)).CargarDatosSql("SELECT '0' FROM dual ", out sError));
                break;

            case "R22": dt2 = ((new clsReportes(new objGeneral().SUser, new objGeneral().SPassword, new objGeneral().SServidor)).CargarDatosSql("SELECT '0' FROM dual ", out sError));
                break;

            //default: dt2 = ((new clsReportes(Clases.new objGeneral().SUser, new objGeneral().SPassword, new objGeneral().SServidor).CargarDatosSql("SELECT COUNT(*) FROM TEMP_R07", out sError));
            //    break;
        }
        string total_registros = dt2.Tables[0].Rows[0][0].ToString();  // de aqui se obtiene el total de registros
        return new clsCabezera(codigo_entidad, total_registros);//devuelve codigo entidad y total de registros
    }

    public void Generar_Fichero(string rutatextbox, DataSet dt, string extension, string password)
    {

        string subruta;
        if (rutatextbox == "")
        {
            string rutapordefecto = @"C:\Reportes";
            Directory.CreateDirectory(rutapordefecto);
            subruta = rutapordefecto;
        }
        else subruta = rutatextbox;

        string codigo_entidad = Generar_Cabezera_Fichero().cod_Entidad;

        string tot_reg = Generar_Cabezera_Fichero().total_Reg;

        string subruta1 = @"" + subruta + "\\" + "creditos_" + id_reporte + "_" + codigo_entidad + "_" + dia + "-" + mes + "-" + anno;

        Directory.CreateDirectory(subruta1);
        string ruta = @"" + subruta1 + "\\" + "creditos_" + id_reporte + "_" + codigo_entidad + "_" + dia + "-" + mes + "-" + anno;


        if (extension == ".xml")
        {
            string rutatotal = subruta1 + "\\" + "creditos_" + id_reporte + "_" + codigo_entidad + "_" + dia + "-" + mes + "-" + anno + ".xml";

            FileStream myFileStream = new FileStream(rutatotal, FileMode.Create);
            XmlTextWriter writerxml = new XmlTextWriter(myFileStream, Encoding.UTF8); // se crea el objeto escritor-xml

            writerxml.WriteStartDocument();

            switch (id_reporte)
            {
                case "R01":
                    //Creamos el nodo raiz 
                    XNamespace n1 = "http://www.seps.gob.ec/r01";
                    XElement cabecera1 = new XElement(n1 + "organizacion",
                                         new XAttribute(XNamespace.Xmlns + "ns1", "http://www.seps.gob.ec/r01"),
                                         new XAttribute("estructura", id_reporte),
                                         new XAttribute("rucOrganizacion", codigo_entidad),
                                         new XAttribute("fechaCorte", dia + "/" + mes + "/" + anno),
                                         new XAttribute("numRegistro", tot_reg));

                    DataTable tab1 = new DataTable();
                    tab1 = dt.Tables[0];
                    for (int i = 0; i < tab1.Rows.Count; i++)
                    {
                        XElement elemento = new XElement(n1 + "elemento",
                                            new XAttribute("tipoIdentificacion", tab1.Rows[i]["tipo_identificacion_sujeto"].ToString()),
                                            new XAttribute("numIdentificacion", tab1.Rows[i]["identificacion_sujeto"].ToString()),
                                            new XAttribute("actividadEconomica", tab1.Rows[i]["act_econ_sujeto"].ToString()),
                                            new XAttribute("patrimonio", tab1.Rows[i]["patrimonio_sujeto"].ToString()),
                                            new XAttribute("causalVinculacion", tab1.Rows[i]["causal_vinculacion"].ToString()),
                                            new XAttribute("fechaCausalVinculacion", tab1.Rows[i]["fecha_causal_vinculacion"].ToString()),
                                            new XAttribute("provincia", tab1.Rows[i]["provincia"].ToString()),
                                            new XAttribute("canton", tab1.Rows[i]["canton"].ToString()),
                                            new XAttribute("parroquia", tab1.Rows[i]["parroquia"].ToString()),
                                            new XAttribute("genero", tab1.Rows[i]["genero"].ToString()),
                                            new XAttribute("estadoCivil", tab1.Rows[i]["estado_civil"].ToString()),
                                            new XAttribute("nivelEstudio", tab1.Rows[i]["nivel_estudios"].ToString()),
                                            new XAttribute("tipoVivienda", tab1.Rows[i]["tipo_vivienda"].ToString()),
                                            new XAttribute("valorVivienda", tab1.Rows[i]["valor_vivienda"].ToString()),
                                            new XAttribute("tiempoUltimoTrabajo", tab1.Rows[i]["tiempo_ultimo_trab_meses"].ToString()),
                                            new XAttribute("cargaFamiliar", tab1.Rows[i]["cargas_familiares"].ToString()),
                                            new XAttribute("origenIngresos", tab1.Rows[i]["origen_ingresos"].ToString()),
                                            new XAttribute("fechaIngreSocio", tab1.Rows[i]["fecha_ingreso_socio"].ToString()),
                                            new XAttribute("fechaNacimiento", tab1.Rows[i]["fecha_nacimiento"].ToString()));


                        XAttribute dato = elemento.Attribute("fechaCausalVinculacion");

                        if (tab1.Rows[i]["fecha_causal_vinculacion"].ToString().Length == 0)
                        {
                            dato.Remove();
                        }


                        XAttribute dato1 = elemento.Attribute("genero");
                        XAttribute dato2 = elemento.Attribute("estadoCivil");
                        XAttribute dato3 = elemento.Attribute("nivelEstudio");
                        XAttribute dato4 = elemento.Attribute("tipoVivienda");
                        XAttribute dato5 = elemento.Attribute("cargaFamiliar");
                        XAttribute dato6 = elemento.Attribute("origenIngresos");
                        XAttribute dato7 = elemento.Attribute("valorVivienda");
                        XAttribute dato8 = elemento.Attribute("fechaNacimiento");
                        XAttribute dato9 = elemento.Attribute("tiempoUltimoTrabajo");


                        if (tab1.Rows[i]["tipo_identificacion_sujeto"].ToString() == "R")
                        {
                            dato1.Remove();
                            dato2.Remove();
                            dato3.Remove();
                            dato4.Remove();
                            dato5.Remove();
                            dato6.Remove();
                            dato7.Remove();
                            dato8.Remove();
                            dato9.Remove();
                        }

                        cabecera1.Add(elemento);

                    }
                    cabecera1.WriteTo(writerxml);
                    writerxml.Close();


                    break;
                case "R02":
                    
                    
                    //new XAttribute(XNamespace.None + "xmlns", "http//www.seps.gob.ec/balances")
                    XNamespace n2 = "http://www.seps.gob.ec/r02";
                    XElement cabecera2 = new XElement("organizacion",//new XElement(n2 + "organizacion",
                                         new XAttribute(XNamespace.None + "xmlns", "http://www.seps.gob.ec/r02"),//new XAttribute(XNamespace.Xmlns+ "ns2", "http//www.seps.gob.ec/r02"),
                                         new XAttribute("estructura", id_reporte),
                                         new XAttribute("rucOrganizacion", codigo_entidad),
                                         new XAttribute("fechaCorte", dia + "/" + mes + "/" + anno),
                                         new XAttribute("numRegistro", tot_reg));

                    DataTable tab2 = new DataTable();
                    tab2 = dt.Tables[0];
                    for (int i = 0; i < tab2.Rows.Count; i++)
                    {

                        XElement elemento = new XElement("elemento",//new XElement(n2 + "elemento",
                                            new XAttribute("tipoIdentificacion", tab2.Rows[i]["tipo_identificacion"].ToString()),
                                            new XAttribute("numIdentificacion", tab2.Rows[i]["identificacion"].ToString()),
                                            new XAttribute("numOperacion", tab2.Rows[i]["numero_operacion"].ToString()),
                                            new XAttribute("valorOperacion", tab2.Rows[i]["valor_operacion"].ToString()),
                                            new XAttribute("tea", tab2.Rows[i]["tea"].ToString()),
                                            new XAttribute("fechaConcesion", tab2.Rows[i]["fecha_concesion"].ToString()),
                                            new XAttribute("fechaVencimiento", tab2.Rows[i]["fecha_vencimiento"].ToString()),
                                            new XAttribute("lineaCredito", tab2.Rows[i]["linea_credito"].ToString()),
                                            new XAttribute("periodicidadPago", tab2.Rows[i]["periodicidad_pago"].ToString()),
                                            new XAttribute("frecuenciaRevision", tab2.Rows[i]["frecuencia_revision"].ToString()),
                                            new XAttribute("oficinaConcesion", tab2.Rows[i]["oficina_concesion"].ToString()),
                                            new XAttribute("garantesGarantias", tab2.Rows[i]["garantes_garantias"].ToString()),
                                            new XAttribute("tipoCredito", tab2.Rows[i]["tipo_credito"].ToString()),
                                            new XAttribute("claseCredito", tab2.Rows[i]["clase_credito"].ToString()),
                                            new XAttribute("estadoOperacion", tab2.Rows[i]["estado_operacion"].ToString()),
                                            new XAttribute("situacionOperacion", tab2.Rows[i]["situacion_operacion"].ToString()),
                                            new XAttribute("tipoOperacion", tab2.Rows[i]["tipo_operacion"].ToString()),
                                            new XAttribute("causalVinculacion", tab2.Rows[i]["causal_vinculacion"].ToString()),
                                            new XAttribute("desFinancieroOperacion", tab2.Rows[i]["destino_financiero"].ToString()),
                                            new XAttribute("actEcoReceptoraOperacion", tab2.Rows[i]["actividad_economica"].ToString()),
                                            new XAttribute("provinciaDestino", tab2.Rows[i]["destino_geo_provincia"].ToString()),
                                            new XAttribute("cantonDestino", tab2.Rows[i]["destino_geo_canton"].ToString()),
                                            new XAttribute("totalIngresosSujeto", tab2.Rows[i]["total_ingresos"].ToString()),
                                            new XAttribute("totalEgresosSujeto", tab2.Rows[i]["total_egresos"].ToString()),
                                            new XAttribute("nivelEstudioEsperado", tab2.Rows[i]["nivel_estudios"].ToString()),
                                            new XAttribute("participantesComunal", tab2.Rows[i]["numero_participa_cred_sol"].ToString()));


                        XAttribute dato1 = elemento.Attribute("nivelEstudioEsperado");

                        if (tab2.Rows[i]["tipo_credito"].ToString() != "EV")
                        {
                            dato1.Remove();
                        }
                        //XAttribute dato1 = elemento.Attribute("participantesComunal");

                        //if (tab2.Rows[i]["numero_participa_cred_sol"].ToString().Length == 0)
                        //{
                        //    dato1.Remove();
                        //}

                        cabecera2.Add(elemento);

                    }
                    cabecera2.WriteTo(writerxml);
                    writerxml.Close();

                    break;
                case "R03":

                    XNamespace n3 = "http://www.seps.gob.ec/r03";
                    XElement cabecera3 = new XElement(n3 + "organizacion",
                                         new XAttribute(XNamespace.Xmlns + "ns3", "http://www.seps.gob.ec/r03"),
                                         new XAttribute("estructura", id_reporte),
                                         new XAttribute("rucOrganizacion", codigo_entidad),
                                         new XAttribute("fechaCorte", dia + "/" + mes + "/" + anno),
                                         new XAttribute("numRegistro", tot_reg));
                    cabecera3.WriteTo(writerxml);
                    writerxml.Close();
                    break;
                case "R04":

                    XNamespace n4 = "http://www.seps.gob.ec/r04";
                    XElement cabecera4 = new XElement(n4 + "organizacion",
                                         new XAttribute(XNamespace.Xmlns + "ns4", "http://www.seps.gob.ec/r04"),
                                         new XAttribute("estructura", id_reporte),
                                         new XAttribute("rucOrganizacion", codigo_entidad),
                                         new XAttribute("fechaCorte", dia + "/" + mes + "/" + anno),
                                         new XAttribute("numRegistro", tot_reg));

                    DataTable tab4 = new DataTable();
                    tab4 = dt.Tables[0];
                    for (int i = 0; i < tab4.Rows.Count; i++)
                    {
                        XElement elemento = new XElement(n4 + "elemento",
                                            new XAttribute("tipoIdentificacion", tab4.Rows[i]["tipo_identificacion"].ToString()),
                                            new XAttribute("numIdentificacion", tab4.Rows[i]["identificacion"].ToString()),
                                            new XAttribute("numOperacion", tab4.Rows[i]["numero_operacion"].ToString()),
                                            new XAttribute("diasMorosidad", tab4.Rows[i]["dias_morocidad"].ToString()),
                                            new XAttribute("calificacionPropia", tab4.Rows[i]["calificacion_propia"].ToString()),
                                            new XAttribute("calificacionHomologada", tab4.Rows[i]["calificacion_homologada"].ToString()),
                                            new XAttribute("tasaInteres", tab4.Rows[i]["tasa_interes"].ToString()),
                                            new XAttribute("valorPorVencer_1-30_Dias", tab4.Rows[i]["valor_por_vencer_1_30"].ToString()),
                                            new XAttribute("valorPorVencer_31-90_Dias", tab4.Rows[i]["valor_por_vencer_31_90"].ToString()),
                                            new XAttribute("valorPorVencer_91-180_Dias", tab4.Rows[i]["valor_por_vencer_91_180"].ToString()),
                                            new XAttribute("valorPorVencer_181-360_Dias", tab4.Rows[i]["valor_por_vencer_181_360"].ToString()),
                                            new XAttribute("valorPorVencerMayor_360_Dias", tab4.Rows[i]["valor_por_vencer_mas_360"].ToString()),
                                            new XAttribute("valorNoDevengaInteres_1-30_Dias", tab4.Rows[i]["valor_no_devenga_1_30"].ToString()),
                                            new XAttribute("valorNoDevengaInteres_31-90_Dias", tab4.Rows[i]["valor_no_devenga_31_90"].ToString()),
                                            new XAttribute("valorNoDevengaInteres_91-180_Dias", tab4.Rows[i]["valor_no_devenga_91_180"].ToString()),
                                            new XAttribute("valorNoDevengaInteres_181-360_Dias", tab4.Rows[i]["valor_no_devenga_181_360"].ToString()),
                                            new XAttribute("valorNoDevengaInteresMayor_360_Dias", tab4.Rows[i]["valor_no_devenga_mas_360"].ToString()),
                                            new XAttribute("valorVencido_1-30_Dias", tab4.Rows[i]["valor_vencido_1_30"].ToString()),
                                            new XAttribute("valorVencido_31-90_Dias", tab4.Rows[i]["valor_vencido_31_90"].ToString()),
                                            new XAttribute("valorVencido_91-180_Dias", tab4.Rows[i]["valor_vencido_91_180"].ToString()),
                                            new XAttribute("valorVencido_181-270_Dias", tab4.Rows[i]["valor_vencido_181_270"].ToString()),
                                            new XAttribute("valorVencido_271-360_Dias", tab4.Rows[i]["valor_vencido_271_360"].ToString()),
                                            new XAttribute("valorVencido_361-720_Dias", tab4.Rows[i]["valor_vencido_361_720"].ToString()),
                                            new XAttribute("valorVencidoMayor_720_Dias", tab4.Rows[i]["valor_vencido_mas_720"].ToString()),
                                            new XAttribute("gastosRecupCarteraVencida", tab4.Rows[i]["valor_gtos_recup_cartera"].ToString()),
                                            new XAttribute("interesOrdinario", tab4.Rows[i]["interes_ordinario"].ToString()),
                                            new XAttribute("interesSobreMora", tab4.Rows[i]["interes_sobre_mora"].ToString()),
                                            new XAttribute("valorDemandaJudicial", tab4.Rows[i]["valor_demanda_judicial"].ToString()),
                                            new XAttribute("carteraCastigada", tab4.Rows[i]["valor_cartera_castigada"].ToString()),
                                            new XAttribute("provRequeridaOriginal", tab4.Rows[i]["provision_requerida"].ToString()),
                                            new XAttribute("provReducidaGarantiaAutoliquidable", tab4.Rows[i]["provision_const_autoliq"].ToString()),
                                            new XAttribute("provisionConstituida", tab4.Rows[i]["provision_constituida"].ToString()),
                                            new XAttribute("tipoOperacion", tab4.Rows[i]["tipo_operacion"].ToString()),
                                            new XAttribute("objetoFideicomiso", tab4.Rows[i]["objeto_fideicomiso"].ToString()),
                                            new XAttribute("primaODescuento", tab4.Rows[i]["prima_descuento"].ToString()),
                                            new XAttribute("cuotaCredito", tab4.Rows[i]["cuota_credito"].ToString()),
                                            new XAttribute("fechaCastigo", tab4.Rows[i]["fecha_castigo"].ToString()),
                                            new XAttribute("fechaUltimaCuotaCompPagada", tab4.Rows[i]["fecha_ult_cuota_pagada"].ToString()));

                        //XAttribute dato1 = elemento.Attribute("fechaCastigo");

                        //if (tab4.Rows[i]["fecha_castigo"].ToString().Length==0)
                        //{
                        //    dato1.Remove();
                        //}



                        /*////////////////////////////////////////////////////////////////////////////*/
                        /*//////////////PERMITE ELIMINAR TODOS LOS DATOS QUE ESTEN EN BLANCO/////////*/

                        IEnumerable<XAttribute> lista = from elimina in elemento.Attributes()
                                                        where (string)elimina == ""
                                                        select elimina;
                        lista.Remove();
                        /*/////////////////////////////////////////////////////////////////////////////*/

                        cabecera4.Add(elemento);

                    }
                    cabecera4.WriteTo(writerxml);
                    writerxml.Close();

                    break;
                case "R05":
                    //Creamos el nodo raiz 
                    XNamespace n5 = "http://www.seps.gob.ec/r05";
                    XElement cabecera5 = new XElement(n5 + "organizacion",
                        new XAttribute(XNamespace.Xmlns + "ns5", "http://www.seps.gob.ec/r05"),
                                                    new XAttribute("estructura", id_reporte),
                                                    new XAttribute("rucOrganizacion", codigo_entidad),
                                                    new XAttribute("fechaCorte", dia + "/" + mes + "/" + anno),
                                                    new XAttribute("numRegistro", tot_reg));

                    DataTable tab5 = new DataTable();
                    tab5 = dt.Tables[0];
                    for (int i = 0; i < tab5.Rows.Count; i++)
                    {
                        XElement elemento = new XElement(n5 + "elemento",
                                            new XAttribute("tipoIdentificacion", tab5.Rows[i]["tipo_identificacion"].ToString()),
                                            new XAttribute("numIdentificacion", tab5.Rows[i]["identificacion"].ToString()),
                                            new XAttribute("numOperacion", tab5.Rows[i]["numero_operacion"].ToString()),
                                            new XAttribute("tipoTransaccion", tab5.Rows[i]["tipo_transaccion"].ToString()),
                                            new XAttribute("fechaCancelacionCambio", tab5.Rows[i]["fecha_cancelacion"].ToString()),
                                            new XAttribute("formaCancelacion", tab5.Rows[i]["forma_cancelacion"].ToString()),
                                            new XAttribute("calificacion", tab5.Rows[i]["calificacion"].ToString()));


                        IEnumerable<XAttribute> lista = from elimina in elemento.Attributes()
                                                        where (string)elimina == ""
                                                        select elimina;
                        lista.Remove();

                        cabecera5.Add(elemento);

                    }
                    cabecera5.WriteTo(writerxml);
                    writerxml.Close();

                    break;
                case "R06":

                    XNamespace n6 = "http://www.seps.gob.ec/r06";
                    XElement cabecera6 = new XElement(n6 + "organizacion",
                                         new XAttribute(XNamespace.Xmlns + "ns6", "http://www.seps.gob.ec/r06"),
                                         new XAttribute("estructura", id_reporte),
                                         new XAttribute("rucOrganizacion", codigo_entidad),
                                         new XAttribute("fechaCorte", dia + "/" + mes + "/" + anno),
                                         new XAttribute("numRegistro", tot_reg));


                    DataTable tab6 = new DataTable();
                    tab6 = dt.Tables[0];
                    for (int i = 0; i < tab6.Rows.Count; i++)
                    {
                        XElement elemento = new XElement(n6 + "elemento",
                                            new XAttribute("tipoIdentificacion", tab6.Rows[i]["tipo_identificacion"].ToString()),
                                            new XAttribute("numIdentificacion", tab6.Rows[i]["identificacion"].ToString()),
                                            new XAttribute("numOperacion", tab6.Rows[i]["numero_operacion"].ToString()),
                                            new XAttribute("tipoIdentGaranteCodeudor", tab6.Rows[i]["tipo_identificacion_garante"].ToString()),
                                            new XAttribute("numIdentGaranteCodeudor", tab6.Rows[i]["identificacion_garante"].ToString()),
                                            new XAttribute("tipoGaranteCodeudor", tab6.Rows[i]["tipo_garante"].ToString()),
                                            new XAttribute("fechaElimiGaranteCodeudor", tab6.Rows[i]["fecha_eliminacion"].ToString()),
                                            new XAttribute("causaElimiGaranteCodeudor", tab6.Rows[i]["causa_eliminacion"].ToString()));

                        //XAttribute dato1 = elemento.Attribute("fechaElimiGaranteCodeudor");
                        //XAttribute dato2 = elemento.Attribute("causaElimiGaranteCodeudor");

                        //if (tab6.Rows[i]["fecha_eliminacion"].ToString().Length == 0)
                        //{
                        //    dato1.Remove();
                        //}

                        //if (tab6.Rows[i]["causa_eliminacion"].ToString().Length == 0)
                        //{
                        //    dato2.Remove();
                        //}

                        IEnumerable<XAttribute> lista = from elimina in elemento.Attributes()
                                                        where (string)elimina == ""
                                                        select elimina;

                        lista.Remove();

                        cabecera6.Add(elemento);
                    }
                    cabecera6.WriteTo(writerxml);
                    writerxml.Close();

                    break;
                case "R07":

                    XNamespace n7 = "http://www.seps.gob.ec/r07";
                    XElement cabecera7 = new XElement(n7 + "organizacion",
                                         new XAttribute(XNamespace.Xmlns + "ns7", "http://www.seps.gob.ec/r07"),
                                         new XAttribute("estructura", id_reporte),
                                         new XAttribute("rucOrganizacion", codigo_entidad),
                                         new XAttribute("fechaCorte", dia + "/" + mes + "/" + anno),
                                         new XAttribute("numRegistro", tot_reg));

                    DataTable tab7 = new DataTable();
                    tab7 = dt.Tables[0];
                    for (int i = 0; i < tab7.Rows.Count; i++)
                    {
                        XElement elemento = new XElement(n7 + "elemento",
                                            new XAttribute("tipoIdentificacion", tab7.Rows[i]["tipo_identificacion"].ToString()),
                                            new XAttribute("numIdentificacion", tab7.Rows[i]["identificacion"].ToString()),
                                            new XAttribute("numOperacion", tab7.Rows[i]["Numero_Operacion"].ToString()),
                                            new XAttribute("numGarantia", tab7.Rows[i]["numero_garantia"].ToString()),
                                            new XAttribute("tipoGarantia", tab7.Rows[i]["tipo_garantia"].ToString()),
                                            new XAttribute("descGarantia", tab7.Rows[i]["descripcion_garantia"].ToString()),
                                            new XAttribute("provinciaGarantia", tab7.Rows[i]["ubicacion_garantia_provincia"].ToString()),
                                            new XAttribute("cantonGarantia", tab7.Rows[i]["ubicacion_garantia_canton"].ToString()),
                                            new XAttribute("valAvaluoTitulo", tab7.Rows[i]["valor_avaluo"].ToString()),
                                            new XAttribute("fechaAvaluo", tab7.Rows[i]["fecha_avaluo"].ToString()),
                                            new XAttribute("numRegistroGarantia", tab7.Rows[i]["numero_registro_propiedad"].ToString()),
                                            new XAttribute("fecContabGarantia", tab7.Rows[i]["fecha_contabiliza_garantia"].ToString()),
                                            new XAttribute("estadoRegistro", tab7.Rows[i]["estado_registro"].ToString()));

                        //XAttribute dato1 = elemento.Attribute("provinciaGarantia");
                        //XAttribute dato2 = elemento.Attribute("cantonGarantia");

                        //if (tab7.Rows[i]["ubicacion_garantia_provincia"].ToString().Length == 0)
                        //{
                        //    dato1.Remove();
                        //}

                        //if (tab7.Rows[i]["ubicacion_garantia_canton"].ToString().Length == 0)
                        //{
                        //    dato2.Remove();
                        //}



                        cabecera7.Add(elemento);
                    }
                    cabecera7.WriteTo(writerxml);
                    writerxml.Close();
                    break;



                case "R08":

                    XNamespace n8 = "http://www.seps.gob.ec/r08";
                    XElement cabecera8 = new XElement(n8 + "organizacion",
                                         new XAttribute(XNamespace.Xmlns + "ns8", "http://www.seps.gob.ec/r08"),
                                         new XAttribute("estructura", id_reporte),
                                         new XAttribute("rucOrganizacion", codigo_entidad),
                                         new XAttribute("fechaCorte", dia + "/" + mes + "/" + anno),
                                         new XAttribute("numRegistro", tot_reg));
                    cabecera8.WriteTo(writerxml);
                    writerxml.Close();
                    break;

                case "R09":

                    XNamespace n9 = "http://www.seps.gob.ec/r09";
                    XElement cabecera9 = new XElement(n9 + "organizacion",
                                         new XAttribute(XNamespace.Xmlns + "ns9", "http://www.seps.gob.ec/r09"),
                                         new XAttribute("estructura", id_reporte),
                                         new XAttribute("rucOrganizacion", codigo_entidad),
                                         new XAttribute("fechaCorte", dia + "/" + mes + "/" + anno),
                                         new XAttribute("numRegistro", tot_reg));
                    cabecera9.WriteTo(writerxml);
                    writerxml.Close();
                    break;


                case "R20":

                    XNamespace n20 = "http://www.seps.gob.ec/r20";
                    XElement cabecera20 = new XElement(n20 + "organizacion",
                                         new XAttribute(XNamespace.Xmlns + "ns1", "http://www.seps.gob.ec/r20"),
                                         new XAttribute("estructura", id_reporte),
                                         new XAttribute("rucOrganizacion", codigo_entidad),
                                         new XAttribute("fechaCorte", dia + "/" + mes + "/" + anno),
                                         new XAttribute("numRegistro", tot_reg));
                    cabecera20.WriteTo(writerxml);
                    writerxml.Close();
                    break;


                case "R21":

                    XNamespace n21 = "http://www.seps.gob.ec/r21";
                    XElement cabecera21 = new XElement(n21 + "organizacion",
                                         new XAttribute(XNamespace.Xmlns + "ns1", "http://www.seps.gob.ec/r21"),
                                         new XAttribute("estructura", id_reporte),
                                         new XAttribute("rucOrganizacion", codigo_entidad),
                                         new XAttribute("fechaCorte", dia + "/" + mes + "/" + anno),
                                         new XAttribute("numRegistro", tot_reg));
                    cabecera21.WriteTo(writerxml);
                    writerxml.Close();
                    break;




                case "R22":

                    XNamespace n22 = "http://www.seps.gob.ec/r22";
                    XElement cabecera22 = new XElement(n22 + "organizacion",
                                         new XAttribute(XNamespace.Xmlns + "ns1", "http://www.seps.gob.ec/r22"),
                                         new XAttribute("estructura", id_reporte),
                                         new XAttribute("rucOrganizacion", codigo_entidad),
                                         new XAttribute("fechaCorte", dia + "/" + mes + "/" + anno),
                                         new XAttribute("numRegistro", tot_reg));
                    cabecera22.WriteTo(writerxml);
                    writerxml.Close();
                    break;
            }

            /*****************************************************************************************************/
            /******************PERMITE SACAR EL CODIGO HASH******************************************************/

            string ruta_hash = ruta + "-hash";
            Checksum chk = new Checksum();
            string cod_hash = chk.CalculateFileHash(rutatotal, Algorithm.MD5);


            FileStream outstream = new FileStream(ruta_hash + ".txt", FileMode.OpenOrCreate, FileAccess.Write);
            StreamWriter writer1 = new StreamWriter(outstream);
            writer1.WriteLine(cod_hash);
            writer1.Close();

            /*****************************************************************************************************/
            /****************************************************************************************************/

            ZipFile zip = new ZipFile();
            if (password != "")
            {
                zip.Password = password;
            }
            zip.AddFile(rutatotal, "");
            zip.AddFile(ruta_hash + ".txt", "");

            zip.Save(subruta1 + ".zip");
            if (Directory.Exists(subruta1))
            {
                Directory.Delete(subruta1, true);
            }

            RutaZip = subruta1;
        }
        else
        {
            string[] texto;
            //FileStream stream = new FileStream(ruta + extension, FileMode.OpenOrCreate, FileAccess.Write);
            //StreamWriter writer = new StreamWriter(stream);
            texto = new String[dt.Tables[0].Rows.Count + 1];
            //Rellenar la cabecera del fichero
            texto[0] = String.Empty;
            //Rellenar nombre de los registros
            for (int i = 0; i < dt.Tables[0].Columns.Count; i++)
            {
                texto[0] += dt.Tables[0].Columns[i].ColumnName + "\t";
            }
            //writer.WriteLine(texto[0]);
            String linea;
            for (int i = 0; i < dt.Tables[0].Rows.Count; i++)
            {
                linea = String.Empty;
                for (int j = 0; j < dt.Tables[0].Columns.Count; j++)
                {
                    linea += dt.Tables[0].Rows[i][j].ToString() + "\t";
                }
                texto[i + 1] = linea;
                //writer.WriteLine(texto[i + 1]);
            }
            //writer.Close();
            File.WriteAllLines(subruta1 + extension, texto);
            Directory.Delete(subruta1, true);
        }
    }

    public string ConvertXMLtoString(XmlDocument xmldoc)
    {
        StringWriter sw = new StringWriter();
        XmlTextWriter tx = new XmlTextWriter(sw);
        xmldoc.WriteTo(tx);
        string str = sw.ToString();
        return str;
    }
    public string Devolver_Subruta(out string subruta)
    {
        subruta = RutaZip;
        return subruta;
        //if (rutatextbox == "")
        //{
        //    string rutapordefecto = @"C:\Reportes";
        //    System.IO.Directory.CreateDirectory(rutapordefecto);
        //    subruta = rutapordefecto + RutaZip ;
        //}
        //else subruta = rutatextbox;
        //return subruta;
    }


    /*/////////////////////////////////////////////////////////////////////////*/
    static string GetMd5Hash(MD5 md5Hash, string input)
    {
        byte[] data = md5Hash.ComputeHash(Encoding.UTF8.GetBytes(input));
        StringBuilder sBuilder = new StringBuilder();
        for (int i = 0; i < data.Length; i++)
        {
            sBuilder.Append(data[i].ToString("x2").ToLower());
        }
        return sBuilder.ToString();
    }
    /*//////////////////////////////////////////////////////////////////////////////*/


    /******************************************************************************************************/
    /*********************************CLASE PARA EL CODIGO HASH*******************************************/
    /****************************************************************************************************/
    public class Checksum
    {
        public string CalculateFileHash(string filename, Algorithm alg)
        {
            // del algoritmo seleccionado obtenemos un proveedor de cifrado.
            HashAlgorithm hash = GetHashProvider(alg);
            // creamos un objeto stream con el archivo especificado.
            FileStream fs = new FileStream(filename, FileMode.Open, FileAccess.Read);

            // el método ComputeHash calcula el valor Hash del flujo 
            // que representa al archivo. convertimos el array a string y lo asignamos
            // a una variable
            string resul = ArrayToString(hash.ComputeHash(fs));
            fs.Close(); //cerramos el flujo.

            return resul; // devolvemos el valor de la variable de cadena.
        }

        private string ArrayToString(byte[] byteArray)
        {
            // usamos un objeto stringbuilder por su mejor rendimiento con operaciones
            // de cadenas.
            StringBuilder sb = new StringBuilder(byteArray.Length);

            // por cada byte en el array
            for (int i = 0; i < byteArray.Length; i++)
            {
                // obtenemos su valor hexadecimal y lo agregamos al objeto
                // stringbuilder.
                sb.Append(byteArray[i].ToString("X2"));
            }

            // devolvemos el objeto stringbuilder, formateado a string
            return sb.ToString();
        }

        private HashAlgorithm GetHashProvider(Algorithm alg)
        {
            switch (alg)
            {
                case Algorithm.MD5:
                    return new MD5CryptoServiceProvider();
                case Algorithm.SHA1:
                    return new SHA1CryptoServiceProvider();
                case Algorithm.SHA256:
                    return new SHA256Managed();
                case Algorithm.SHA384:
                    return new SHA384Managed();
                case Algorithm.SHA512:
                    return new SHA512Managed();
                default: // sino se ha encontrado un valor correspondiente en la
                    // enumeración, generamos un excepción para indicarlo.
                    throw new Exception("No es Valido...");
            }
        }
    }
    /*****************************************************************************************************/
    /****************************************************************************************************/

    /***************************************/
    public enum Algorithm
    {
        MD5,
        SHA1,
        SHA256,
        SHA384,
        SHA512
    }
    /**************************************/
}
