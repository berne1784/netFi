using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data;
using CapaDatosObjetos;
using CapaDeDatosContabilidad;
using CapaDeValidacion;
using System.IO;

public partial class Contabilidad_ContaReporteRML : System.Web.UI.Page
{
    string sError, sCodigoErrorAUDI, sMensajeAUDI, sMensajeErrorAUDI, sEtiquetaAUDI;
    const string CODIGO_OPCION = "R_CREPORTERML";
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            TxtFechaInicial.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
            txtFechaFinal.Text = System.DateTime.Now.ToString("dd/MM/yyyy");
        }
    }

    protected void btnGenerar_Click(object sender, EventArgs e)
    {
        string sMensajeError = "", ruta, rutaPrin;

        try
        {
            (new clsValidacion()).ValidaFecha("2", TxtFechaInicial.Text, txtFechaFinal.Text, out sMensajeError);
            if (sMensajeError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : VALIDA FECHA", sMensajeError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : VALIDA FECHA");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }

            DataSet dti = (new clsReportes((objGeneral)Session["servidor"])).ReporteRML(TxtFechaInicial.Text, txtFechaFinal.Text, out sError);
            if (sError.Length != 0)
            {
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : GENERAR REPORTE RML", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : GENERAR REPORTE RML");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }


            DataSet dsDetalle = ((new clsReportes((objGeneral)Session["servidor"])).CargarDatosSql("select to_char(fecha_datos,'DD/MM/YYYY')fecha_datos, cue_codigo, identificacion_emisor, calificacion_cred_emisor, "+
                                                                                                   "calificadora_cred_emisor, identificacion_custodio, calificacion_cred_custodio, calificadora_cred_custodio, " +
                                                                                                   "identificacion_instrumento, tipo_identificador_instrumento, instrumento, to_char(fecha_emision, 'DD/MM/YYYY') fecha_emision, " +
                                                                                                   "to_char(fecha_valor, 'DD/MM/YYYY') fecha_valor, " +
                                                                                                   "to_char(fecha_vencimiento, 'DD/MM/YYYY') fecha_vencimiento, calificacion_cred_emision, calificadora_cred_emision, pais_emision_depositario, moneda, " +
                                                                                                   "cotizacion, trim(to_char(tasa_interes_cupon, '99999999999999990.00000000')) tasa_interes_cupon, periodo_pago, trim(to_char(precio_compra, '99999999999999990.0000000000')) precio_compra, " +
                                                                                                   "trim(to_char(precio_mercado, '99999999999999990.0000000000'))precio_mercado, trim(to_char(saldo_valor_nominal,'99999999999999990.00')), trim(to_char(valor_mercado, '99999999999999990.00')), " +
                                                                                                   "trim(to_char(valor_contable, '99999999999999990.00')), estado_instrumento, tipo_emision, primera_emision_nuevo_emisor " +
                                                                                                   "from rml_detalle_reporte", out sError));
            if (sError.Length != 0)
            {
              
                (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "ERROR : INFORMACIÓN", sError, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
                if (sMensajeErrorAUDI.Length == 0)
                {
                    OKMessageBox1.ShowMessage(sMensajeAUDI, "ERROR : INFORMACIÓN");
                    return;
                }
                else
                {
                    OKMessageBox1.ShowMessage(sMensajeErrorAUDI, sEtiquetaAUDI);
                    return;
                }
            }


            rutaPrin = @"C:\temReporteRML";
            Directory.CreateDirectory(rutaPrin);

            lblDia.Text = txtFechaFinal.Text.Substring(0, 2);
            lblMes.Text = txtFechaFinal.Text.Substring(3, 2);
            lblAnio.Text = txtFechaFinal.Text.Substring(6);

            string NumReg = dsDetalle.Tables[0].Rows.Count.ToString();

            StreamWriter objWrite = new StreamWriter(@"" + rutaPrin + "\\" + "RL" + "5245" + lblDia.Text + lblMes.Text + lblAnio.Text + ".txt");
            objWrite.WriteLine("RL" + "\t" + txtFechaFinal.Text + "\t" + "5245" + "\t" + NumReg);

            int i = 0;
            foreach (DataRow dr in dsDetalle.Tables[0].Rows)
            {
                i++;
                string sLinea = "", linea = "";
                foreach (DataColumn dc in dsDetalle.Tables[0].Columns)
                {
                    sLinea += dr[dc].ToString().Trim() + "\t";// + 
                }

                if (i != int.Parse(NumReg))
                {
                    linea = sLinea.Substring(0, sLinea.Length - 1);
                    objWrite.WriteLine(linea);
                }
                else
                {
                    linea = sLinea.Substring(0, sLinea.Length - 1);
                    objWrite.Write(linea);
                }
            }
            objWrite.Close();

            /*if (Directory.Exists(rutaPrin))
            {
                Directory.Delete(rutaPrin, true);
            }*/
            Response.Redirect("~/printxls.aspx?archivo=" + rutaPrin + "\\" + "RL" + "5245" + lblDia.Text + lblMes.Text + lblAnio.Text + ".txt");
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

        
            (new clsValidacion()).guardaErroresSisFinan((objGeneral)Session["servidor"], (objUsario)Session["usuarios"], CODIGO_OPCION, this.GetType().Name, "0", "0", "Exception : GENERAR REPORTE", "" + ex, out sCodigoErrorAUDI, out sMensajeAUDI, out sMensajeErrorAUDI, out sEtiquetaAUDI);
            if (sMensajeErrorAUDI.Length == 0)
            {
                OKMessageBox1.ShowMessage(sMensajeAUDI, "Exception : GENERAR REPORTE");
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