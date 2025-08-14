using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDeDatos;
using CapaDatosObjetos;
using System.Data;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;


namespace CapaDeDatosInversiones
{
    public class clsInversiones : clsConectar
    {
        public clsInversiones(objGeneral obj)
            : base(obj)
        { }

        public DataSet generalistadotipoid(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PORTAFOLIO_INVERSIONES.P_TIPOIDEN_02", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            //OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            //paramter2.Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_TIPOIDEN", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            //sPVerror = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            return dt;
        }

        public DataSet generalistanacionalidad(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PORTAFOLIO_INVERSIONES.P_NACIONALIDAD_41", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            //OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            //paramter2.Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_NACIONALIDAD", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            //sPVerror = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            return dt;
        }
        public DataSet generalistatipoemisor(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PORTAFOLIO_INVERSIONES.P_TIPOEMISOR_45", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            //OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            //paramter2.Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_TIPOEMISOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            //sPVerror = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            return dt;
        }
        public DataSet generalistacalificacion(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PORTAFOLIO_INVERSIONES.P_CALIFICAENTIDAD_47", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            //OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            //paramter2.Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CALIFICAENTIDAD", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            //sPVerror = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            return dt;
        }

        public DataSet generalistacalificacionUnico(string sCodCalifica, out string sPVerror, out string sError)//FAlta Este
        {
            OracleCommand myCMD = new OracleCommand("PK_PORTAFOLIO_INVERSIONES.P_CALIFICAENTIDAD_47UNICO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CALIFICA_CODIGO", OracleDbType.NVarchar2, 200)).Value = sCodCalifica;
            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CALIFICAENT_UNI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVerror = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            return dt;
        }



        public DataSet generalistacalificariesgo(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PORTAFOLIO_INVERSIONES.P_CALIFICARIESGO_48", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            //OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            //paramter2.Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CALIFICARIESGO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            //sPVerror = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            return dt;
        }
        public DataSet generalistacalificaemisor(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PORTAFOLIO_INVERSIONES.P_CALIFICAEMISOR_44", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            //OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            //paramter2.Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CALIFICAEMISOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            //sPVerror = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            return dt;
        }

        public DataSet obtieneInversiones(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PORTAFOLIO_INVERSIONES.P_LISTA_INSTITUCIONES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            //OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            //paramter2.Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_INSTITUCIONES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet obtieneInversionesUnico(string sCodInst, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PORTAFOLIO_INVERSIONES.P_BUSCA_INSTITUCION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_INS_CODIGO", OracleDbType.Decimal)).Value = sCodInst;

            //OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            //paramter2.Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_INSTITUCION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public Boolean GuardarMantenimientoInversion(string sAccion, string sCodigoUsuario, string sCodInst, string sInstTipo, string sRuc, string sDireccion, string sCiudad, string sTelefono, string sContacto,
                                                     string sRepresentante, string sCiRepresent, string sCodEmp, string sNombre, string sIdCodigo, string sNaciona, string sClCodigo, string sCeCodigo,
                                                     string sInstFecha, string sCrCodigo, string sInstPInv, string sOrig, string sDesc, string sCcInteres, string sCcProv, string sCleCod, out string sMensaje, out string sPv_Error, out string sError, out string sCodInv)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_PORTAFOLIO_INVERSIONES.P_MANT_INSTITUCIONES", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_ACCION", OracleDbType.NVarchar2, 200)).Value = sAccion;//Accion
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter paramter0 = myCMD.Parameters.Add("PN_INS_CODIGO", OracleDbType.Decimal, 200);//numero comprobante
            paramter0.Direction = ParameterDirection.InputOutput;
            paramter0.Value = sCodInst;

            myCMD.Parameters.Add(new OracleParameter("pv_INS_TIPO", OracleDbType.NVarchar2, 200)).Value = sInstTipo;//Inst tipo
            myCMD.Parameters.Add(new OracleParameter("pv_INS_RUC", OracleDbType.NVarchar2, 200)).Value = sRuc;//Ruc Inst
            myCMD.Parameters.Add(new OracleParameter("pv_INS_DIRECCION", OracleDbType.NVarchar2, 200)).Value = sDireccion;//Direccion Inst
            myCMD.Parameters.Add(new OracleParameter("pv_INS_CIUDAD", OracleDbType.NVarchar2, 200)).Value = sCiudad;//Ciudad Ins
            myCMD.Parameters.Add(new OracleParameter("pv_INS_TELEFONO", OracleDbType.NVarchar2, 200)).Value = sTelefono;//Telefono Ins
            myCMD.Parameters.Add(new OracleParameter("pv_INS_CONTACTO", OracleDbType.NVarchar2, 200)).Value = sContacto;//Contacto Ins
            myCMD.Parameters.Add(new OracleParameter("pv_INS_REPRESENTE", OracleDbType.NVarchar2, 200)).Value = sRepresentante;//Nomb Repres
            myCMD.Parameters.Add(new OracleParameter("pv_INS_CIREPRESENTANTE", OracleDbType.NVarchar2, 200)).Value = sCiRepresent;//CI Representante
            myCMD.Parameters.Add(new OracleParameter("pn_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmp;//Cod Empresa
            myCMD.Parameters.Add(new OracleParameter("pv_INS_NOMBRE", OracleDbType.NVarchar2, 200)).Value = sNombre;//Inst Nombre
            myCMD.Parameters.Add(new OracleParameter("pv_ID_CODIGO", OracleDbType.NVarchar2, 200)).Value = sIdCodigo;//Tipo Id
            myCMD.Parameters.Add(new OracleParameter("pv_NAC_CODIGO", OracleDbType.NVarchar2, 200)).Value = sNaciona;//Nacionalidad
            myCMD.Parameters.Add(new OracleParameter("pv_CL_CODIGO", OracleDbType.NVarchar2, 200)).Value = sClCodigo;//Tipo Emisor
            myCMD.Parameters.Add(new OracleParameter("pv_CE_CODIGO", OracleDbType.NVarchar2, 200)).Value = sCeCodigo;//Califica Emisor
            myCMD.Parameters.Add(new OracleParameter("pd_INS_FECING", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sInstFecha).ToString("dd/MM/yyyy")));//Fecha Sistema
            myCMD.Parameters.Add(new OracleParameter("pv_CR_CODIGO", OracleDbType.NVarchar2, 200)).Value = sCrCodigo;//Califica Riesgo
            myCMD.Parameters.Add(new OracleParameter("pn_INS_PINV", OracleDbType.Decimal)).Value = sInstPInv;//Invertir
            myCMD.Parameters.Add(new OracleParameter("pn_INS_PORI", OracleDbType.Decimal)).Value = sOrig;//Origen
            myCMD.Parameters.Add(new OracleParameter("pn_INS_PDES", OracleDbType.Decimal)).Value = sDesc;//Destino
            myCMD.Parameters.Add(new OracleParameter("pv_INCU_CCINTERES", OracleDbType.NVarchar2, 200)).Value = sCcInteres;//""
            myCMD.Parameters.Add(new OracleParameter("pv_INCU_CCPROVINT", OracleDbType.NVarchar2, 200)).Value = sCcProv;//""
            myCMD.Parameters.Add(new OracleParameter("pv_CLE_CODIGO", OracleDbType.NVarchar2, 200)).Value = sCleCod;//Califica Emisor

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sCodInv = paramter0.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter0.Value.ToString();
            sMensaje = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            sPv_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPv_Error.Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Commit();
                cn.Close();
                return r;
            }
        }

        //Desde aqui 
        //***07/02/2017
        public DataSet InstitutoOrigen(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PORTAFOLIO_INVERSIONES.P_INSTITUCION_ORIGEN", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_INST_ORIGEN", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //***07/02/2017
        public DataSet InstitutoDestino(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PORTAFOLIO_INVERSIONES.P_INSTITUCION_DESTINO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_INST_DESTINO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }


        //***07/02/2017
        public DataSet Impuestos(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PORTAFOLIO_INVERSIONES.P_IMPUESTOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_IMPUESTOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //***07/02/2017
        public DataSet CantInvSB(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PORTAFOLIO_INVERSIONES.P_CATINV_SB67", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_CATINV", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //***07/02/2017
        public DataSet TipInstr(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PORTAFOLIO_INVERSIONES.P_TIPINSTR_43", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_TIPINSTR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //***07/02/2017
        public DataSet CatRieNormat51(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PORTAFOLIO_INVERSIONES.P_CATRIENORMAT_51", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_CATRIENORMAT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //***07/02/2017
        public DataSet TasaBaseSB(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PORTAFOLIO_INVERSIONES.P_TASABASE_SB64", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_TASABASE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //***07/02/2017
        public DataSet EstTitulo(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PORTAFOLIO_INVERSIONES.P_ESTTITULO_46", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_ESTTITULO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //***07/02/2017
        public DataSet TipoIden(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PORTAFOLIO_INVERSIONES.P_TIPOIDEN_02", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_TIPOIDEN", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //***07/02/2017
        public DataSet Nacionalidad(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PORTAFOLIO_INVERSIONES.P_NACIONALIDAD_41", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_NACIONALIDAD", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //***07/02/2017
        public DataSet TipoEmisor(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PORTAFOLIO_INVERSIONES.P_TIPOEMISOR_45", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_TIPOEMISOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //***07/02/2017
        public DataSet CalificaEntidad(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PORTAFOLIO_INVERSIONES.P_CALIFICAENTIDAD_47", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_CALIFICAENTIDAD", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //***07/02/2017
        public DataSet CalificaRiesgo(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PORTAFOLIO_INVERSIONES.P_CALIFICARIESGO_48", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_CALIFICARIESGO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //***07/02/2017
        public DataSet CalificaEmisor(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PORTAFOLIO_INVERSIONES.P_CALIFICAEMISOR_44", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_CALIFICAEMISOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //***07/02/2017
        public DataSet ColocaRango(string sCodEmpresa, string sDiasPlazo, string sCiCodigo, string sInsCodigo, out string sPVerror, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PORTAFOLIO_INVERSIONES.P_COLOCARANGO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGOEMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_DIASPLAZO", OracleDbType.Decimal)).Value = sDiasPlazo;
            myCMD.Parameters.Add(new OracleParameter("PV_CI_CODIGO", OracleDbType.NVarchar2, 200)).Value = sCiCodigo;
            myCMD.Parameters.Add(new OracleParameter("PV_INS_CODIGO", OracleDbType.NVarchar2, 200)).Value = sInsCodigo;

            myCMD.Parameters.Add("C_RANGOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVerror = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        //***07/02/2017
        public Boolean GuardarPlazosFijos(string sCodEmpresa, string sInsCodigoC, string sPfoValor, string sIcCodigo, string sPfiValor, string sInsCodigo,
                                          string sCiCodigo, string sTiCodigo, string sPfComprobante, string sPfNumero, string sPfFechaEmi, string sPfFechaComp,
                                          string sPfDiasPlazo, string sFechaVen, string sTbCodigo, string sPfTasInt, string sPfValNom, string sBaseCalc, string sPfValCom,
                                          string sPfProvInt, string sCodigoUsuario, string sCodMaduracion, string sCriCodigo, string sEtCodigo, string sPfFechaCali,
                                          string sCrCodigo, string sCeCodigo, out string sPVError, out string sError, out string sCodNumeracion)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_PORTAFOLIO_INVERSIONES.P_PLAZOSFIJOS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;//empresa
            myCMD.Parameters.Add(new OracleParameter("PN_INS_CODIGOC", OracleDbType.Decimal)).Value = sInsCodigoC;//inst ori
            myCMD.Parameters.Add(new OracleParameter("PN_PFO_VALOR", OracleDbType.Decimal)).Value = sPfoValor;//valor inst ori
            myCMD.Parameters.Add(new OracleParameter("PN_IC_CODIGO", OracleDbType.Decimal)).Value = sIcCodigo;//cod imp
            myCMD.Parameters.Add(new OracleParameter("PN_PFI_VALOR", OracleDbType.Decimal)).Value = sPfiValor;//valor imp
            myCMD.Parameters.Add(new OracleParameter("PN_INS_CODIGO", OracleDbType.Decimal)).Value = sInsCodigo;//cod dest
            myCMD.Parameters.Add(new OracleParameter("PV_CI_CODIGO", OracleDbType.NVarchar2, 200)).Value = sCiCodigo;//cat inver
            myCMD.Parameters.Add(new OracleParameter("PV_TI_CODIGO", OracleDbType.NVarchar2, 200)).Value = sTiCodigo;//tipo instru
            myCMD.Parameters.Add(new OracleParameter("PV_PF_COMPROBANTE", OracleDbType.NVarchar2, 200)).Value = sPfComprobante;//comprobante
            //myCMD.Parameters.Add(new OracleParameter("PN_PF_NUMERO", OracleDbType.Decimal)).Value = sPfNumero;//numero comprobante

            OracleParameter paramter0 = myCMD.Parameters.Add("PN_PF_NUMERO", OracleDbType.NVarchar2, 200);//numero comprobante
            paramter0.Direction = ParameterDirection.InputOutput;
            paramter0.Value = sInsCodigoC;

            myCMD.Parameters.Add(new OracleParameter("PD_PF_FECHAEMI", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sPfFechaEmi).ToString("dd/MM/yyyy")));//fecha emision
            myCMD.Parameters.Add(new OracleParameter("PD_PF_FECHACOM", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sPfFechaComp).ToString("dd/MM/yyyy")));//fecha comprob
            myCMD.Parameters.Add(new OracleParameter("PN_PF_DIASPLAZO", OracleDbType.Decimal)).Value = sPfDiasPlazo;//dias plazo
            myCMD.Parameters.Add(new OracleParameter("PD_PF_FECHAVEN", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaVen).ToString("dd/MM/yyyy")));//fecha venc
            myCMD.Parameters.Add(new OracleParameter("PV_TB_CODIGO", OracleDbType.NVarchar2, 200)).Value = sTbCodigo;//tasa base
            myCMD.Parameters.Add(new OracleParameter("PV_PF_TASINT", OracleDbType.NVarchar2, 200)).Value = sPfTasInt;//tasa int
            myCMD.Parameters.Add(new OracleParameter("PN_BASECALCULO", OracleDbType.Decimal)).Value = sBaseCalc;//base Calc
            myCMD.Parameters.Add(new OracleParameter("PN_PF_VALNOM", OracleDbType.Decimal)).Value = sPfValNom;//val nominal
            myCMD.Parameters.Add(new OracleParameter("PN_PF_VALCOM", OracleDbType.Decimal)).Value = sPfValCom;//val compra
            myCMD.Parameters.Add(new OracleParameter("PN_PF_PROVINT", OracleDbType.Decimal)).Value = sPfProvInt;//prov interes
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;//user
            myCMD.Parameters.Add(new OracleParameter("PD_PF_FECHACALI", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sPfFechaCali).ToString("dd/MM/yyyy")));//fecha calificacion
            myCMD.Parameters.Add(new OracleParameter("PV_CUE_CODIGO_MADURACION", OracleDbType.NVarchar2, 200)).Value = sCodMaduracion;//cod maduracion
            myCMD.Parameters.Add(new OracleParameter("PV_CRI_CODIGO", OracleDbType.NVarchar2, 200)).Value = sCriCodigo;//calificacion riesgo
            myCMD.Parameters.Add(new OracleParameter("PV_ET_CODIGO", OracleDbType.NVarchar2, 200)).Value = sEtCodigo;//estado

            myCMD.Parameters.Add(new OracleParameter("PV_CR_CODIGO", OracleDbType.NVarchar2, 200)).Value = sCrCodigo;//
            myCMD.Parameters.Add(new OracleParameter("PV_CE_CODIGO", OracleDbType.NVarchar2, 200)).Value = sCeCodigo;//

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sCodNumeracion = paramter0.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter0.Value.ToString();
            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Commit();
            }
            return r;
        }


        //***07/02/2017
        public DataSet ListaPF(string sCodEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PORTAFOLIO_INVERSIONES.P_LISTA_PF", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;

            myCMD.Parameters.Add("C_LISTA_PLAZOFIJO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        public DataSet obtieneTiempoMad(string sCodEmpresa, string fechaEm, string diasPlazo, string ciCod, string insCod, out string PV_error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PORTAFOLIO_INVERSIONES.P_COLOCARANGO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGOEMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PD_FECEMI", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaEm).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("PN_DIASPLAZO", OracleDbType.Decimal)).Value = Convert.ToDecimal(diasPlazo);
            myCMD.Parameters.Add(new OracleParameter("PV_CI_CODIGO", OracleDbType.NVarchar2, 100)).Value = ciCod;
            myCMD.Parameters.Add(new OracleParameter("PN_INS_CODIGO", OracleDbType.Decimal)).Value = Convert.ToDecimal(insCod);

            myCMD.Parameters.Add("C_RANGOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;


            DataSet dt = DevolverDataSet(myCMD, out sError);

            PV_error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            return dt;
        }

        //***07/02/2017
        public DataSet BuscaPF(string sCodEmpresa, string sPFNumero, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PORTAFOLIO_INVERSIONES.P_BUSCA_PF", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_PF_NUMERO", OracleDbType.Decimal)).Value = sPFNumero;

            myCMD.Parameters.Add("C_PLAZOFIJO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_PLAZOFIJO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_PFORIGEN", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        ////////////////////////////////////////////////////////////////////////////////////////////////////////////////
        ///////////////////////////////////////////14 - 02 - 2017///////////////////////////////////////////////////////
        ////////////////////////////////////////////////////////////////////////////////////////////////////////////////

        public DataSet obtieneListaOrigDest(string sCodInst, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PORTAFOLIO_INVERSIONES.P_LISTA_CUENTASF", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_INS_CODIGO", OracleDbType.Decimal)).Value = sCodInst;
            //OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            //paramter2.Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CUENTASF", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            //sPVerror = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            return dt;
        }

        public DataSet obtieneListaInteres(string sCodInst, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PORTAFOLIO_INVERSIONES.P_LISTA_CUENTASI", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_INS_CODIGO", OracleDbType.Decimal)).Value = sCodInst;
            //OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            //paramter2.Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CUENTASI", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            //sPVerror = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            return dt;
        }

        public DataSet obtieneListaEdades(string sCodInst, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PORTAFOLIO_INVERSIONES.P_LISTA_CUENTASR", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_INS_CODIGO", OracleDbType.Decimal)).Value = sCodInst;
            //OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            //paramter2.Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CUENTASR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            //sPVerror = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            return dt;
        }

        public DataSet obtieneListaOrgDest(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PORTAFOLIO_INVERSIONES.P_LISTA_PLANCTAS_F_I", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            //OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            //paramter2.Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_PLANCTAS_I_F", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            //sPVerror = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            return dt;
        }

        public DataSet obtieneListasCC(string sCodInv, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PORTAFOLIO_INVERSIONES.P_LISTA_PLANCTAS_MAD", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("PN_INS_CODIGO", OracleDbType.Varchar2, 200)).Value = sCodInv;
            //OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            //paramter2.Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_PLANCTAS_MAD", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            //sPVerror = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
            return dt;
        }

        public Boolean EliminarInstitucionesOrigen(string sCodInstitucion, string sAccion,string sCodigoUsuario, string sCodEmps, string sCCorigen, string sInsTipoCuenta, string sCuenta, out string sMensaje, out string sError, out string sPV_Error, out string sCodNumeracion)
        {
            //Variables a Retornar
            sPV_Error = "";
            sError = "";
            sMensaje = "";
            sCodNumeracion = "";
            cn.Open();
            OracleTransaction myTrans1;
            OracleCommand myCMD = new OracleCommand();
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans1;
            myCMD.Connection = cn;
            myCMD = new OracleCommand("PK_PORTAFOLIO_INVERSIONES.P_CUENTASF", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_ACCION", OracleDbType.NVarchar2)).Value = sAccion;//accion

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter paramter0 = myCMD.Parameters.Add("PN_INS_CODIGO", OracleDbType.NVarchar2, 200);//numero comprobante
            paramter0.Direction = ParameterDirection.InputOutput;
            paramter0.Value = sCodInstitucion;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmps;//cod empresa
            myCMD.Parameters.Add(new OracleParameter("PV_INCU_CCORIGEN", OracleDbType.NVarchar2)).Value = sCCorigen;//
            myCMD.Parameters.Add(new OracleParameter("PV_INS_TIPOCUENTA", OracleDbType.NVarchar2)).Value = sInsTipoCuenta;//
            myCMD.Parameters.Add(new OracleParameter("PV_INS_CUENTA", OracleDbType.NVarchar2)).Value = sCuenta;//

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sCodNumeracion = paramter0.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter0.Value.ToString();
            sMensaje = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            sPV_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPV_Error.Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Commit();
                return r;
            }
        }

        public Boolean EliminarInstitucionesInteres(string sCodInstitucion, string sAccion, string sCodEmps, string sInci, string sInsiTipo, string sCiCod, out string sMensaje, out string sError, out string sPV_Error, out string sCodNumeracion)
        {
            //Variables a Retornar
            sPV_Error = "";
            sError = "";
            sMensaje = "";
            sCodNumeracion = "";
            cn.Open();
            OracleTransaction myTrans1;
            OracleCommand myCMD = new OracleCommand();
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans1;
            myCMD.Connection = cn;
            myCMD = new OracleCommand("PK_PORTAFOLIO_INVERSIONES.P_CUENTASI", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_ACCION", OracleDbType.NVarchar2)).Value = sAccion;//accion

            OracleParameter paramter0 = myCMD.Parameters.Add("PN_INS_CODIGO", OracleDbType.NVarchar2, 200);//numero comprobante
            paramter0.Direction = ParameterDirection.InputOutput;
            paramter0.Value = sCodInstitucion;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmps;//cod empresa
            myCMD.Parameters.Add(new OracleParameter("PV_INCI_CC", OracleDbType.NVarchar2)).Value = sInci;//
            myCMD.Parameters.Add(new OracleParameter("PV_INCI_TIPO", OracleDbType.NVarchar2)).Value = sInsiTipo;//
            myCMD.Parameters.Add(new OracleParameter("PV_CI_CODIGO", OracleDbType.NVarchar2)).Value = sCiCod;//

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sCodNumeracion = paramter0.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter0.Value.ToString();
            sMensaje = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            sPV_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPV_Error.Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Commit();
                return r;
            }
        }

        public Boolean EliminarInstitucionesCuentas(string sCodInstitucion, string sAccion, string sCodEmps, string sCiCod, string sDiasIni, string sDiasFin, string sCCColoca, out string sMensaje, out string sError, out string sPV_Error, out string sCodNumeracion)
        {
            //Variables a Retornar
            sPV_Error = "";
            sError = "";
            sMensaje = "";
            sCodNumeracion = "";
            cn.Open();
            OracleTransaction myTrans1;
            OracleCommand myCMD = new OracleCommand();
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans1;
            myCMD.Connection = cn;
            myCMD = new OracleCommand("PK_PORTAFOLIO_INVERSIONES.P_CUENTASR", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_ACCION", OracleDbType.NVarchar2)).Value = sAccion;//accion

            OracleParameter paramter0 = myCMD.Parameters.Add("PN_INS_CODIGO", OracleDbType.NVarchar2, 200);//numero comprobante
            paramter0.Direction = ParameterDirection.InputOutput;
            paramter0.Value = sCodInstitucion;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmps;//cod empresa
            myCMD.Parameters.Add(new OracleParameter("PV_CI_CODIGO", OracleDbType.NVarchar2)).Value = sCiCod;//
            myCMD.Parameters.Add(new OracleParameter("PN_INCU_DIASINI", OracleDbType.Decimal)).Value = sDiasIni;//
            myCMD.Parameters.Add(new OracleParameter("PN_INCU_DIASFIN", OracleDbType.Decimal)).Value = sDiasFin;//
            myCMD.Parameters.Add(new OracleParameter("PV_INCU_CCCOLOCA", OracleDbType.NVarchar2)).Value = sCCColoca;//

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sCodNumeracion = paramter0.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter0.Value.ToString();
            sMensaje = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            sPV_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPV_Error.Length != 0)
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans1.Commit();
                return r;
            }
        }


        public Boolean GuardarInstituciones(string sCodInstitucion, string sAccion, string sCodigoUsuario, string sCodEmps, DataSet dsctasordes, DataSet dsprovint, DataSet dsctas, out string sMensaje, out string sError, out string sPV_Error, out string sCodNumeracion)
        {
            //Variables a Retornar
            sPV_Error = "";
            sError = "";
            sMensaje = "";
            sCodNumeracion = "";
            Boolean r = true;
            cn.Open();
            OracleTransaction myTrans1;
            OracleCommand myCMD = new OracleCommand();
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans1;
            myCMD.Connection = cn;

            if (dsctasordes.Tables[0].Rows.Count > 0 || dsprovint.Tables[0].Rows.Count > 0 || dsctas.Tables[0].Rows.Count > 0)
            {

                //Primero Origen/Destino
                if (dsctasordes.Tables[0].Rows.Count > 0)
                {

                    foreach (DataRow rw in dsctasordes.Tables[0].Rows)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans1;
                        myCMD.Connection = cn;
                        myCMD = new OracleCommand("PK_PORTAFOLIO_INVERSIONES.P_CUENTASF", cn);
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("PV_ACCION", OracleDbType.NVarchar2)).Value = sAccion;//accion
                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;

                        OracleParameter paramter0 = myCMD.Parameters.Add("PN_INS_CODIGO", OracleDbType.NVarchar2, 200);//numero comprobante
                        paramter0.Direction = ParameterDirection.InputOutput;
                        paramter0.Value = sCodInstitucion;

                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmps;//cod empresa
                        myCMD.Parameters.Add(new OracleParameter("PV_INCU_CCORIGEN", OracleDbType.NVarchar2)).Value = rw[3];//
                        myCMD.Parameters.Add(new OracleParameter("PV_INS_TIPOCUENTA", OracleDbType.NVarchar2)).Value = rw[1];//
                        myCMD.Parameters.Add(new OracleParameter("PV_INS_CUENTA", OracleDbType.NVarchar2)).Value = rw[2];//


                        OracleParameter paramter1 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                        paramter1.Direction = ParameterDirection.Output;

                        OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                        paramter2.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sCodNumeracion = paramter0.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter0.Value.ToString();
                        sMensaje = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
                        sPV_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPV_Error.Length != 0)
                        {
                            myTrans1.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                }
                if (dsprovint.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow rw in dsprovint.Tables[0].Rows)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans1;
                        myCMD.Connection = cn;
                        myCMD = new OracleCommand("PK_PORTAFOLIO_INVERSIONES.P_CUENTASI", cn);
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("PV_ACCION", OracleDbType.NVarchar2)).Value = sAccion;//accion

                        OracleParameter paramter0 = myCMD.Parameters.Add("PN_INS_CODIGO", OracleDbType.NVarchar2, 200);//numero comprobante
                        paramter0.Direction = ParameterDirection.InputOutput;
                        paramter0.Value = sCodInstitucion;

                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmps;//cod empresa
                        myCMD.Parameters.Add(new OracleParameter("PV_INCI_CC", OracleDbType.NVarchar2)).Value = rw[3];//
                        myCMD.Parameters.Add(new OracleParameter("PV_INCI_TIPO", OracleDbType.NVarchar2)).Value = rw[2];//
                        myCMD.Parameters.Add(new OracleParameter("PV_CI_CODIGO", OracleDbType.NVarchar2)).Value = rw[0];//


                        OracleParameter paramter1 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                        paramter1.Direction = ParameterDirection.Output;

                        OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                        paramter2.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sCodNumeracion = paramter0.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter0.Value.ToString();
                        sMensaje = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
                        sPV_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPV_Error.Length != 0)
                        {
                            myTrans1.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                }
                if (dsctas.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow rw in dsctas.Tables[0].Rows)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans1;
                        myCMD.Connection = cn;
                        myCMD = new OracleCommand("PK_PORTAFOLIO_INVERSIONES.P_CUENTASR", cn);
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("PV_ACCION", OracleDbType.NVarchar2)).Value = sAccion;//accion

                        OracleParameter paramter0 = myCMD.Parameters.Add("PN_INS_CODIGO", OracleDbType.NVarchar2, 200);//numero comprobante
                        paramter0.Direction = ParameterDirection.InputOutput;
                        paramter0.Value = sCodInstitucion;

                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmps;//cod empresa
                        myCMD.Parameters.Add(new OracleParameter("PV_CI_CODIGO", OracleDbType.NVarchar2)).Value = rw[0];//
                        myCMD.Parameters.Add(new OracleParameter("PN_INCU_DIASINI", OracleDbType.Decimal)).Value = rw[2];//
                        myCMD.Parameters.Add(new OracleParameter("PN_INCU_DIASFIN", OracleDbType.Decimal)).Value = rw[3];//
                        myCMD.Parameters.Add(new OracleParameter("PV_INCU_CCCOLOCA", OracleDbType.NVarchar2)).Value = rw[4];//

                        OracleParameter paramter1 = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                        paramter1.Direction = ParameterDirection.Output;

                        OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                        paramter2.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sCodNumeracion = paramter0.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter0.Value.ToString();
                        sMensaje = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
                        sPV_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPV_Error.Length != 0)
                        {
                            myTrans1.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                }
                if (!r || sError.Trim().Length != 0 || sPV_Error.Length != 0)
                {
                    myTrans1.Rollback();
                    cn.Close();
                    return r;
                }
                else
                {
                    myTrans1.Commit();
                    return r;
                }
            }
            else
            {
                r = true;
                sMensaje = "No existen Registros a Actualizar";
                return r;
            }
        }

        //--23/10/2019
        //--Inversiones/IngresoInversiones.aspx
        public DataSet DatosInstituciones(string sCodigoInstitucion, out string sPVerror, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PORTAFOLIO_INVERSIONES.P_DATOS_CALI_RIESGO_INS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_INS_CODIGO", OracleDbType.Decimal)).Value = sCodigoInstitucion;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVerror = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //--28/03/2023
        //--Inversion/IngresoInversiones.aspx
        public Boolean GuardaInversionRML(string sCodEmpresa, string sInsCodigoC, string sPfoValor, string sIcCodigo, string sPfiValor, string sInsCodigo,
                                          string sCiCodigo, string sTiCodigo, string sPfComprobante, string sPfNumero, string sPfFechaEmi, string sPfFechaComp,
                                          string sPfDiasPlazo, string sFechaVen, string sTbCodigo, string sPfTasInt, string sPfValNom, string sBaseCalc, string sPfValCom,
                                          string sPfProvInt, string sCodigoUsuario, string sCodMaduracion, string sCriCodigo, string sEtCodigo, string sPfFechaCali,
                                          string sCrCodigo, string sCeCodigo, 
                                          
                                          //--RML
                                          string sAccion, string sSecuencia, string sCueCodigo, string sDescripcion, string sIdentificacion_emisor,
                                          string sCalificacion_cred_emisor, string sCalificadora_cred_emisor, string sIdentificacion_custodio, string sCalificacion_cred_custodio, string sCalificadora_cred_custodio,
                                          string sIdentificacion_instrumento, string sTipo_identif_instrumento, string sInstrumento, string sFecha_emision, string sFecha_vencimiento, string sCalificacion_cred_emision,
                                          string sCalificadora_cred_emision, string sPais_emision_depositario, string sMoneda, string sCotizacion, string sTasa_interes_cupon, string sPeriodo_pago, string sPrecio_compra,
                                          string sPrecio_mercado, string sSaldo_valor_nominal, string sValor_mercado, string sValor_contable, string sEstado_instrumento, string sTipo_emision, string sPrim_emision_nuevo_emisor,
                                          string sEstado, out string sMensaje,


                                          out string sPVError, out string sError, out string sCodNumeracion)
        {
            sMensaje = ""; 

            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_PORTAFOLIO_INVERSIONES.P_PLAZOSFIJOS", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;//empresa
            myCMD.Parameters.Add(new OracleParameter("PN_INS_CODIGOC", OracleDbType.Decimal)).Value = sInsCodigoC;//inst ori
            myCMD.Parameters.Add(new OracleParameter("PN_PFO_VALOR", OracleDbType.Decimal)).Value = sPfoValor;//valor inst ori
            myCMD.Parameters.Add(new OracleParameter("PN_IC_CODIGO", OracleDbType.Decimal)).Value = sIcCodigo;//cod imp
            myCMD.Parameters.Add(new OracleParameter("PN_PFI_VALOR", OracleDbType.Decimal)).Value = sPfiValor;//valor imp
            myCMD.Parameters.Add(new OracleParameter("PN_INS_CODIGO", OracleDbType.Decimal)).Value = sInsCodigo;//cod dest
            myCMD.Parameters.Add(new OracleParameter("PV_CI_CODIGO", OracleDbType.NVarchar2, 200)).Value = sCiCodigo;//cat inver
            myCMD.Parameters.Add(new OracleParameter("PV_TI_CODIGO", OracleDbType.NVarchar2, 200)).Value = sTiCodigo;//tipo instru
            myCMD.Parameters.Add(new OracleParameter("PV_PF_COMPROBANTE", OracleDbType.NVarchar2, 200)).Value = sPfComprobante;//comprobante

            OracleParameter paramter0 = myCMD.Parameters.Add("PN_PF_NUMERO", OracleDbType.NVarchar2, 200);//numero comprobante
            paramter0.Direction = ParameterDirection.InputOutput;
            paramter0.Value = sInsCodigoC;

            myCMD.Parameters.Add(new OracleParameter("PD_PF_FECHAEMI", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sPfFechaEmi).ToString("dd/MM/yyyy")));//fecha emision
            myCMD.Parameters.Add(new OracleParameter("PD_PF_FECHACOM", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sPfFechaComp).ToString("dd/MM/yyyy")));//fecha comprob
            myCMD.Parameters.Add(new OracleParameter("PN_PF_DIASPLAZO", OracleDbType.Decimal)).Value = sPfDiasPlazo;//dias plazo
            myCMD.Parameters.Add(new OracleParameter("PD_PF_FECHAVEN", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaVen).ToString("dd/MM/yyyy")));//fecha venc
            myCMD.Parameters.Add(new OracleParameter("PV_TB_CODIGO", OracleDbType.NVarchar2, 200)).Value = sTbCodigo;//tasa base
            myCMD.Parameters.Add(new OracleParameter("PV_PF_TASINT", OracleDbType.NVarchar2, 200)).Value = sPfTasInt;//tasa int
            myCMD.Parameters.Add(new OracleParameter("PN_BASECALCULO", OracleDbType.Decimal)).Value = sBaseCalc;//base Calc
            myCMD.Parameters.Add(new OracleParameter("PN_PF_VALNOM", OracleDbType.Decimal)).Value = sPfValNom;//val nominal
            myCMD.Parameters.Add(new OracleParameter("PN_PF_VALCOM", OracleDbType.Decimal)).Value = sPfValCom;//val compra
            myCMD.Parameters.Add(new OracleParameter("PN_PF_PROVINT", OracleDbType.Decimal)).Value = sPfProvInt;//prov interes
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;//user
            myCMD.Parameters.Add(new OracleParameter("PD_PF_FECHACALI", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sPfFechaCali).ToString("dd/MM/yyyy")));//fecha calificacion
            myCMD.Parameters.Add(new OracleParameter("PV_CUE_CODIGO_MADURACION", OracleDbType.NVarchar2, 200)).Value = sCodMaduracion;//cod maduracion
            myCMD.Parameters.Add(new OracleParameter("PV_CRI_CODIGO", OracleDbType.NVarchar2, 200)).Value = sCriCodigo;//calificacion riesgo
            myCMD.Parameters.Add(new OracleParameter("PV_ET_CODIGO", OracleDbType.NVarchar2, 200)).Value = sEtCodigo;//estado

            myCMD.Parameters.Add(new OracleParameter("PV_CR_CODIGO", OracleDbType.NVarchar2, 200)).Value = sCrCodigo;//
            myCMD.Parameters.Add(new OracleParameter("PV_CE_CODIGO", OracleDbType.NVarchar2, 200)).Value = sCeCodigo;//

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sCodNumeracion = paramter0.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter0.Value.ToString();
            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (r && sError.Trim().Length == 0 && sPVError.Length == 0)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans1;
                myCMD.Connection = cn;
                myCMD = new OracleCommand("PK_RML.P_MANT_RML", cn);
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("PV_ACCION", OracleDbType.NVarchar2)).Value = sAccion;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;

                OracleParameter paramter = myCMD.Parameters.Add("Pn_Secuencia", OracleDbType.Decimal);
                paramter.Direction = ParameterDirection.InputOutput;
                paramter.Value = sSecuencia.Length == 0 ? "-1" : sSecuencia;

                myCMD.Parameters.Add(new OracleParameter("Pv_cue_codigo", OracleDbType.NVarchar2)).Value = sCueCodigo;
                myCMD.Parameters.Add(new OracleParameter("Pv_descripcion", OracleDbType.NVarchar2)).Value = sDescripcion;
                myCMD.Parameters.Add(new OracleParameter("Pv_identificacion_emisor", OracleDbType.NVarchar2)).Value = sIdentificacion_emisor;
                myCMD.Parameters.Add(new OracleParameter("Pv_calificacion_cred_emisor", OracleDbType.NVarchar2)).Value = sCalificacion_cred_emisor;
                myCMD.Parameters.Add(new OracleParameter("Pv_calificadora_cred_emisor", OracleDbType.NVarchar2)).Value = sCalificadora_cred_emisor;
                myCMD.Parameters.Add(new OracleParameter("Pv_identificacion_custodio", OracleDbType.NVarchar2)).Value = sIdentificacion_custodio;
                myCMD.Parameters.Add(new OracleParameter("Pv_calificacion_cred_custodio", OracleDbType.NVarchar2)).Value = sCalificacion_cred_custodio;
                myCMD.Parameters.Add(new OracleParameter("Pv_calificadora_cred_custodio", OracleDbType.NVarchar2)).Value = sCalificadora_cred_custodio;
                myCMD.Parameters.Add(new OracleParameter("Pv_identificacion_instrumento", OracleDbType.NVarchar2)).Value = sIdentificacion_instrumento;
                myCMD.Parameters.Add(new OracleParameter("Pv_tipo_identif_instrumento", OracleDbType.NVarchar2)).Value = sTipo_identif_instrumento;
                myCMD.Parameters.Add(new OracleParameter("Pv_instrumento", OracleDbType.NVarchar2)).Value = sInstrumento;
                myCMD.Parameters.Add(new OracleParameter("Pv_fecha_emision", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecha_emision).ToString("dd/MM/yyyy"))); ;
                myCMD.Parameters.Add(new OracleParameter("Pv_fecha_vencimiento", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecha_vencimiento).ToString("dd/MM/yyyy"))); ;
                myCMD.Parameters.Add(new OracleParameter("Pv_calificacion_cred_emision", OracleDbType.NVarchar2)).Value = sCalificacion_cred_emision;
                myCMD.Parameters.Add(new OracleParameter("Pv_calificadora_cred_emision", OracleDbType.NVarchar2)).Value = sCalificadora_cred_emision;
                myCMD.Parameters.Add(new OracleParameter("Pv_pais_emision_depositario", OracleDbType.NVarchar2)).Value = sPais_emision_depositario;
                myCMD.Parameters.Add(new OracleParameter("Pv_moneda", OracleDbType.NVarchar2)).Value = sMoneda;
                myCMD.Parameters.Add(new OracleParameter("Pv_cotizacion", OracleDbType.NVarchar2)).Value = sCotizacion;
                myCMD.Parameters.Add(new OracleParameter("Pv_tasa_interes_cupon", OracleDbType.NVarchar2)).Value = sTasa_interes_cupon;
                myCMD.Parameters.Add(new OracleParameter("Pv_periodo_pago", OracleDbType.NVarchar2)).Value = sPeriodo_pago;
                myCMD.Parameters.Add(new OracleParameter("Pv_precio_compra", OracleDbType.NVarchar2)).Value = sPrecio_compra;
                myCMD.Parameters.Add(new OracleParameter("Pv_precio_mercado", OracleDbType.NVarchar2)).Value = sPrecio_mercado;
                myCMD.Parameters.Add(new OracleParameter("Pv_saldo_valor_nominal", OracleDbType.NVarchar2)).Value = sSaldo_valor_nominal;
                myCMD.Parameters.Add(new OracleParameter("Pv_valor_mercado", OracleDbType.NVarchar2)).Value = sValor_mercado;
                myCMD.Parameters.Add(new OracleParameter("Pv_valor_contable", OracleDbType.NVarchar2)).Value = sValor_contable;
                myCMD.Parameters.Add(new OracleParameter("Pv_estado_instrumento", OracleDbType.NVarchar2)).Value = sEstado_instrumento;
                myCMD.Parameters.Add(new OracleParameter("Pv_tipo_emision", OracleDbType.NVarchar2)).Value = sTipo_emision;
                myCMD.Parameters.Add(new OracleParameter("Pv_prim_emision_nuevo_emisor", OracleDbType.NVarchar2)).Value = sPrim_emision_nuevo_emisor;
                myCMD.Parameters.Add(new OracleParameter("Pv_estado", OracleDbType.NVarchar2)).Value = sEstado;

                OracleParameter paramterMensaje = myCMD.Parameters.Add("PV_MENSAJE", OracleDbType.NVarchar2, 5000);
                paramterMensaje.Direction = ParameterDirection.Output;

                OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sMensaje = paramterMensaje.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterMensaje.Value.ToString();
                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

                if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                {
                    myTrans1.Rollback();
                    cn.Close();
                    return r;
                }
                else
                {
                    myTrans1.Commit();
                    cn.Close();
                    return r;
                }
            }
            else
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }
        }
    }
}
