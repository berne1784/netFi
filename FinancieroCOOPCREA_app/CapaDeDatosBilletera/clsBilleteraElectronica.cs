using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatosObjetos;
using CapaDeDatos;
using System.Data;
using Oracle.DataAccess.Types;
using Oracle.DataAccess.Client;

namespace CapaDeDatosBilletera
{
    public class clsBilleteraElectronica : clsConectar
    {
        public clsBilleteraElectronica(objGeneral obj)
            : base(obj)
        { }

        //***12/06/2018
        public Boolean GuardarInsBilletera(string sSolicitud, string sCodigoUsuario, string sCodigoInstINT, string sNombreInstitucion, string sClaveInstitucion,
                                           string sEstado, string sFechaVigenciaIni, string sFechaVigenciaFin, string sResponsableIns,
                                           string sCedulaRucIns, string sObservaciones, string sCuenNumeroCuenta, string sCodigoProducto,
                                           string sCodigoSocio, string sEstablecimiento,
                                           string sDireccionInst, string sCorreoInst,
                                           string sTelfInstitucion, string sIdCategoria,
                                           string sBeneficiosInst, string sIdProvincia, string sIdCiudad,
                                           string sLinkUrl, string sRedes, string sTipoSuc, byte[] bImagenLogo,
                                            /*Parametros Adicionales 2*/
                                            string txtActividadP, string txtDescActividad, DataTable dtFormaPago, DataTable dtMControl, string stxtLatitud, string stxtLongitud,
                                           string sTipoCanal, string sDiasAtencion, string sHorarioAtencion, string sFechaGenQr, string sFechaModQr, string sQrColocado,
                                           string sRompeColocado, string sFechaColocacion, string sCodigoEmpresa, string sTxtModificado, string sAcividadEconomica, string sRucactivo,
                                           string facebook, string tiktok, string twiter, string insttagram, string youtube, string usuarioAccion,
                                           out string sCodigoInsOUT, out string sMensaje, out string sPVError, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_BILLETERA_ELECTRONICA.P_GUARDA_INS_BILLETERA", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_solicitud", OracleDbType.NVarchar2, 200)).Value = sSolicitud;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter paramterCodigoInsINT = myCMD.Parameters.Add("pn_codigo_institucion", OracleDbType.Decimal);
            paramterCodigoInsINT.Direction = ParameterDirection.InputOutput;
            paramterCodigoInsINT.Value = new OracleDecimal(Decimal.TryParse(sCodigoInstINT, out sDecimal) ? sDecimal : -1);

            myCMD.Parameters.Add(new OracleParameter("pv_nombre_institucion", OracleDbType.NVarchar2, 200)).Value = sNombreInstitucion;
            myCMD.Parameters.Add(new OracleParameter("pv_clave_institucion", OracleDbType.NVarchar2, 200)).Value = sClaveInstitucion;
            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2, 200)).Value = sEstado;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_vigincia_incial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaVigenciaIni).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pb_fecha_vigencia_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaVigenciaFin).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pv_resonsable_insituticion", OracleDbType.NVarchar2, 500)).Value = sResponsableIns;
            myCMD.Parameters.Add(new OracleParameter("pv_cedula_ruc_responsable", OracleDbType.NVarchar2, 500)).Value = sCedulaRucIns;
            myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 1000)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("pn_cuen_numero_cuenta", OracleDbType.Decimal)).Value = sCuenNumeroCuenta;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_nombre_establecimiento", OracleDbType.NVarchar2, 100)).Value = sEstablecimiento;

            myCMD.Parameters.Add(new OracleParameter("pv_direccion_inst", OracleDbType.NVarchar2, 500)).Value = sDireccionInst;
            myCMD.Parameters.Add(new OracleParameter("pv_correo_inst", OracleDbType.NVarchar2, 100)).Value = sCorreoInst;
            //myCMD.Parameters.Add(new OracleParameter("pv_nro_comercio", OracleDbType.NVarchar2, 100)).Value = sNumComercio;
            myCMD.Parameters.Add(new OracleParameter("pv_telf_inst", OracleDbType.NVarchar2, 100)).Value = sTelfInstitucion;
            myCMD.Parameters.Add(new OracleParameter("pv_id_categoria", OracleDbType.NVarchar2, 100)).Value = sIdCategoria;
            myCMD.Parameters.Add(new OracleParameter("pv_beneficios_inst", OracleDbType.NVarchar2, 100)).Value = sBeneficiosInst;
            myCMD.Parameters.Add(new OracleParameter("pv_id_provincia", OracleDbType.NVarchar2, 100)).Value = sIdProvincia;
            myCMD.Parameters.Add(new OracleParameter("pv_id_ciudad", OracleDbType.NVarchar2, 100)).Value = sIdCiudad;
            myCMD.Parameters.Add(new OracleParameter("pv_link_url", OracleDbType.NVarchar2, 100)).Value = sLinkUrl;
            myCMD.Parameters.Add(new OracleParameter("pv_redes", OracleDbType.NVarchar2, 100)).Value = sRedes;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_sucursal", OracleDbType.NVarchar2, 100)).Value = sTipoSuc;
            myCMD.Parameters.Add(new OracleParameter("pb_imagen", OracleDbType.Blob, ParameterDirection.Input)).Value = bImagenLogo;

            myCMD.Parameters.Add(new OracleParameter("pv_actividad", OracleDbType.NVarchar2, 500)).Value = txtActividadP;
            myCMD.Parameters.Add(new OracleParameter("pv_desc_actividad", OracleDbType.NVarchar2, 500)).Value = txtDescActividad;
            myCMD.Parameters.Add(new OracleParameter("pv_latitud", OracleDbType.NVarchar2, 500)).Value = stxtLatitud;
            myCMD.Parameters.Add(new OracleParameter("pv_longitud", OracleDbType.NVarchar2, 500)).Value = stxtLongitud;
            myCMD.Parameters.Add(new OracleParameter("pn_tipo_canal", OracleDbType.NVarchar2, 500)).Value = sTipoCanal;

            myCMD.Parameters.Add(new OracleParameter("pn_dias_atencion", OracleDbType.NVarchar2, 500)).Value = sDiasAtencion;
            myCMD.Parameters.Add(new OracleParameter("pv_horario_atencion", OracleDbType.NVarchar2, 500)).Value = sHorarioAtencion;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_gen_qr", OracleDbType.NVarchar2, 500)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaGenQr).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_mod", OracleDbType.NVarchar2, 500)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaModQr).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pv_qr_colocado", OracleDbType.NVarchar2, 500)).Value = sQrColocado;
            myCMD.Parameters.Add(new OracleParameter("pv_rompetrafico_colocado", OracleDbType.NVarchar2, 500)).Value = sRompeColocado;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_colocacion", OracleDbType.NVarchar2, 500)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaColocacion).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.NVarchar2, 500)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.NVarchar2, 500)).Value = sTxtModificado;
            myCMD.Parameters.Add(new OracleParameter("pv_actividad_economica", OracleDbType.NVarchar2, 500)).Value = sAcividadEconomica;
            myCMD.Parameters.Add(new OracleParameter("pv_ruc_activo", OracleDbType.NVarchar2, 500)).Value = sRucactivo;
            myCMD.Parameters.Add(new OracleParameter("pv_red_facebook", OracleDbType.NVarchar2, 500)).Value = facebook;
            myCMD.Parameters.Add(new OracleParameter("pv_red_tiktok", OracleDbType.NVarchar2, 500)).Value = tiktok;
            myCMD.Parameters.Add(new OracleParameter("pv_red_twiter", OracleDbType.NVarchar2, 500)).Value = twiter;
            myCMD.Parameters.Add(new OracleParameter("pv_red_instagram", OracleDbType.NVarchar2, 500)).Value = insttagram;
            myCMD.Parameters.Add(new OracleParameter("pv_red_youtube", OracleDbType.NVarchar2, 500)).Value = youtube;
            myCMD.Parameters.Add(new OracleParameter("pn_usuario_accion", OracleDbType.Decimal)).Value = usuarioAccion;

            OracleParameter paramterMensaje = myCMD.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 5000);
            paramterMensaje.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sCodigoInsOUT = paramterCodigoInsINT.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCodigoInsINT.Value.ToString();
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
                /* graba las formas de pago */
                foreach (DataRow dr in dtFormaPago.Rows)
                {
                    if (dr["VerificaCambio"].ToString().Equals("SI"))
                    {
                        myCMD = new OracleCommand("PK_BILLETERA_ELECTRONICA.P_CADUCAR_INST_FORMAPAGO", cn);
                        myCMD.Transaction = myTrans1;
                        myCMD.CommandType = CommandType.StoredProcedure;
                        myCMD.Parameters.Add(new OracleParameter("PN_COD_INSTITUCION", OracleDbType.Decimal)).Value = sCodigoInsOUT;
                        myCMD.Parameters.Add(new OracleParameter("PN_COD_SUCURSAL", OracleDbType.Decimal)).Value = "0";

                        paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                        paramterError.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                        sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                        {
                            myTrans1.Rollback();
                            cn.Close();
                            r = false;
                            return r;
                        }
                    }
                }


                if (sSolicitud.Equals("GRABAR"))
                {
                    foreach (DataRow dr in dtFormaPago.Rows)
                    {
                        if (dr["VerificaCambio"].ToString().Equals("SI"))
                        {
                            myCMD = new OracleCommand("PK_BILLETERA_ELECTRONICA.P_GUARDA_INST_FORMAPAGO", cn);

                            myCMD.Transaction = myTrans1;
                            myCMD.CommandType = CommandType.StoredProcedure;

                            var codInstTmp = dr["CodInst"].ToString();
                            if (codInstTmp is null || codInstTmp == "") codInstTmp = sCodigoInsOUT;

                            var codSucTmp = dr["CodSuc"].ToString();
                            if (codSucTmp is null || codSucTmp == "") codSucTmp = "0";

                            myCMD.Parameters.Add(new OracleParameter("PN_COD_INSTITUCION", OracleDbType.Decimal)).Value = codInstTmp;
                            myCMD.Parameters.Add(new OracleParameter("PN_COD_SUCURSAL", OracleDbType.Decimal)).Value = codSucTmp;
                            myCMD.Parameters.Add(new OracleParameter("PN_COD_FP", OracleDbType.Decimal)).Value = dr["CodFP"];
                            myCMD.Parameters.Add(new OracleParameter("PV_BENEFICIO", OracleDbType.Varchar2)).Value = dr["Beneficio"];
                            myCMD.Parameters.Add(new OracleParameter("PN_COD_BENEFICIO", OracleDbType.Varchar2)).Value = dr["TipoBeneficio"];
                            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_DESDE", OracleDbType.Varchar2)).Value = dr["FechaDesde"];
                            myCMD.Parameters.Add(new OracleParameter("PD_FECHA_HASTA", OracleDbType.Varchar2)).Value = dr["FechaHasta"];

                            paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                            paramterError.Direction = ParameterDirection.Output;

                            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

                            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                            {
                                myTrans1.Rollback();
                                cn.Close();
                                r = false;
                                return r;
                            }
                        }
                    }


                }
                /* graba los mecanismos de control */
                myCMD = new OracleCommand("PK_BILLETERA_ELECTRONICA.P_CADUCAR_INST_MCONTROL", cn);
                myCMD.Transaction = myTrans1;
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("PN_COD_INSTITUCION", OracleDbType.Decimal)).Value = sCodigoInsOUT;

                paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

                if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                {
                    myTrans1.Rollback();
                    cn.Close();
                    r = false;
                    return r;
                }
                if (sSolicitud.Equals("GRABAR"))
                {
                    foreach (DataRow dr in dtMControl.Rows)
                    {
                        myCMD = new OracleCommand("PK_BILLETERA_ELECTRONICA.P_GUARDA_INST_MCONTROL", cn);

                        myCMD.Transaction = myTrans1;
                        myCMD.CommandType = CommandType.StoredProcedure;

                        var codInstTmp = dr["CodInst"].ToString();
                        if (codInstTmp is null || codInstTmp == "") codInstTmp = sCodigoInsOUT;

                        myCMD.Parameters.Add(new OracleParameter("PN_COD_INSTITUCION", OracleDbType.Decimal)).Value = codInstTmp;
                        myCMD.Parameters.Add(new OracleParameter("PN_COD_MC", OracleDbType.Decimal)).Value = dr["CodMC"];

                        paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                        paramterError.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                        sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

                        if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                        {
                            myTrans1.Rollback();
                            cn.Close();
                            r = false;
                            return r;
                        }
                    }
                }

                if (r)
                {
                    myTrans1.Commit();
                    cn.Close();
                }

                return r;

                /*
                foreach (DataRow dr in dtFormaPago.Rows)
                {
                    myCMD = new OracleCommand("PK_BILLETERA_ELECTRONICA.P_GUARDA_INST_FP", cn);

                    myCMD.Transaction = myTrans1;
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("PN_COD_INSTITUCION", OracleDbType.Decimal, 200)).Value = dr[""];
                    myCMD.Parameters.Add(new OracleParameter("PN_COD_CONVENIO", OracleDbType.Decimal)).Value = sCodigoUsuario;
                    myCMD.Parameters.Add(new OracleParameter("PD_FECHA_CONVENIO", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaConvenio).ToString("dd/MM/yyyy")));

                    paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                    paramterError.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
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
                }*/
            }
        }

        //***12/06/2018
        public DataSet BUsquedaInsBilletera(string sTipoFiltro, string sFiltro, out string sPVError, out string sError)
        {
            DataSet dt = null;
            using (OracleCommand myCMD = new OracleCommand("PK_BILLETERA_ELECTRONICA.P_BUSCA_INS_BILLETERA", cn))
            {

                //OracleCommand myCMD = new OracleCommand("PK_BILLETERA_ELECTRONICA.P_BUSCA_INS_BILLETERA", cn);
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pv_tipo_filtro", OracleDbType.NVarchar2, 200)).Value = sTipoFiltro;
                myCMD.Parameters.Add(new OracleParameter("pv_filtro", OracleDbType.NVarchar2, 200)).Value = sFiltro;

                OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                myCMD.Parameters.Add("C_CURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                dt = DevolverDataSet(myCMD, out sError);

                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
            }
            return dt;
        }

        public DataSet BUsquedaInsBilleteraDataAddicional(string sCodInst, string sCodSucursal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BILLETERA_ELECTRONICA.P_BUSCA_INS_DATA_ADDICIONAL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_COD_INSTITUCION", OracleDbType.NVarchar2, 200)).Value = sCodInst;
            myCMD.Parameters.Add(new OracleParameter("PN_COD_SUCURSAL", OracleDbType.NVarchar2, 200)).Value = sCodSucursal;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CURSOR_FP", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CURSOR_MC", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_CURSOR_TC", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public Boolean SaveQR(string sCodInst, string sCodSuc, string sQr64, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_BILLETERA_ELECTRONICA.P_SAVE_QR", cn);
            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoInstitucion", OracleDbType.NVarchar2, 200)).Value = sCodInst;
            myCMD.Parameters.Add(new OracleParameter("pn_cbs_codigo", OracleDbType.NVarchar2, 200)).Value = sCodSuc;
            myCMD.Parameters.Add(new OracleParameter("Pv_codigoqr64", OracleDbType.Clob)).Value = sQr64;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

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


        public DataSet GetProvincias(int nPais, string nProvincia, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PARAMETRIZACION.P_SIFV_PROVINCIA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Pais", OracleDbType.Int64, 10)).Value = nPais;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Provincia", OracleDbType.NVarchar2, 10)).Value = nProvincia;
            myCMD.Parameters.Add("C_SIFV_PROVINCIA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);
            return dt;
        }


        public DataSet GetCuidad(int nPais, string sProvincia, string sCiudad, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_PARAMETRIZACION.P_SIFV_CIUDADES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Pais", OracleDbType.Int64, 10)).Value = nPais;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Provincia", OracleDbType.NVarchar2, 10)).Value = sProvincia;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Ciudad", OracleDbType.NVarchar2, 10)).Value = sCiudad;
            myCMD.Parameters.Add("C_SIFV_CIUDADES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);
            return dt;
        }


        public DataSet GetCategoriaServicios(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BILLETERA_ELECTRONICA.P_GET_CATEGORIA_SERVICIOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("C_CAT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);
            return dt;
        }


        public DataSet GetFPComercios(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BILLETERA_ELECTRONICA.P_GET_FORMAS_PAGO_COMERCIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_FP", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);
            return dt;
        }


        public DataSet GetMCComercios(out string sError)
        {
            DataSet dt = null;
            using (OracleCommand myCMD = new OracleCommand("PK_BILLETERA_ELECTRONICA.P_GET_MECANISMO_CONTROL", cn))
            {
                //OracleCommand myCMD = new OracleCommand("PK_BILLETERA_ELECTRONICA.P_GET_MECANISMO_CONTROL", cn);
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add("C_MC", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

                dt = DevolverDataSet(myCMD, out sError);

                cn.Close();
                cn.Dispose();
                return dt;
            }

        }


        public DataSet GetConveniosComercios(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BILLETERA_ELECTRONICA.P_GET_TIPO_CONVENIOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_TP", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);
            return dt;
        }


        public DataSet BusquedaSucBilletera(string sCodInst, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BILLETERA_ELECTRONICA.P_BUSCA_SUC_BILLETERA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_codigo_inst", OracleDbType.NVarchar2, 200)).Value = sCodInst;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }


        public DataSet DatosReporteComercios(out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BILLETERA_ELECTRONICA.P_REPORTE_COMERCIOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_CAB", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DET", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }


        public Boolean GuardarSucBilletera(string sCodigoInstINT, string sNombreInstitucion, string sEstado, string sCodSucursal,
                                           string sFechaVigenciaIni, string sFechaVigenciaFin, string sResponsableIns,
                                           string sDireccionInst, string sCorreoInst, string sTelfInstitucion,
                                           string sTipoSuc, string sCbsNumero, string slblLatitudSuc, string slblLongitudSuc,
                                           string nroQrColocado, string cantSuc, decimal provsucursal, string ciusucursal, string sector, string sNroCuenta,
                                           out string sCodSucursalOut, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_BILLETERA_ELECTRONICA.P_GUARDA_SUC_BILLETERA", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_institucion", OracleDbType.NVarchar2, 200)).Value = sCodigoInstINT;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_sucursal", OracleDbType.NVarchar2, 100)).Value = sTipoSuc;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_sucursal", OracleDbType.NVarchar2, 200)).Value = sCodSucursal;
            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2, 200)).Value = sEstado;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_institucion", OracleDbType.NVarchar2, 200)).Value = sNombreInstitucion;
            myCMD.Parameters.Add(new OracleParameter("pv_direccion_inst", OracleDbType.NVarchar2, 500)).Value = sDireccionInst;
            myCMD.Parameters.Add(new OracleParameter("pv_correo_inst", OracleDbType.NVarchar2, 100)).Value = sCorreoInst;
            myCMD.Parameters.Add(new OracleParameter("pv_telf_inst", OracleDbType.NVarchar2, 100)).Value = sTelfInstitucion;
            myCMD.Parameters.Add(new OracleParameter("pv_resonsable_institucion", OracleDbType.NVarchar2, 500)).Value = sResponsableIns;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_vigencia_incial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaVigenciaIni).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pb_fecha_vigencia_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaVigenciaFin).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pv_cbs_numero", OracleDbType.NVarchar2, 500)).Value = sCbsNumero;

            OracleParameter pCodSucursalOut = myCMD.Parameters.Add("pv_codigo_sucursal_out", OracleDbType.NVarchar2, 5000);
            myCMD.Parameters.Add(new OracleParameter("pv_latitud", OracleDbType.NVarchar2, 500)).Value = slblLatitudSuc;
            myCMD.Parameters.Add(new OracleParameter("pv_longitud", OracleDbType.NVarchar2, 500)).Value = slblLongitudSuc;
            myCMD.Parameters.Add(new OracleParameter("pv_nroqrcolocado", OracleDbType.NVarchar2, 10)).Value = nroQrColocado;
            myCMD.Parameters.Add(new OracleParameter("pv_cantidadsucursal", OracleDbType.NVarchar2, 10)).Value = cantSuc;
            myCMD.Parameters.Add(new OracleParameter("pv_provincia_suc", OracleDbType.Decimal)).Value = provsucursal;
            myCMD.Parameters.Add(new OracleParameter("pv_ciudad_suc", OracleDbType.NVarchar2, 10)).Value = ciusucursal;
            myCMD.Parameters.Add(new OracleParameter("pv_sector_ref", OracleDbType.NVarchar2, 200)).Value = sector;
            myCMD.Parameters.Add(new OracleParameter("pv_cuen_numero_cuenta", OracleDbType.NVarchar2, 200)).Value = sNroCuenta;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            pCodSucursalOut.Direction = ParameterDirection.Output;
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
            sCodSucursalOut = pCodSucursalOut.Value.ToString().ToUpper().Equals("NULL") ? "" : pCodSucursalOut.Value.ToString();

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


        public Boolean GuardarConvenioBilletera(string sFecha, string sCodUser, string scodigoRol, string scodSucursal, DataTable dtContratos,
                                                out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            Boolean r = false;
            sPVError = "";
            sError = "";

            foreach (DataRow dr in dtContratos.Rows)
            {
                OracleCommand myCMD = new OracleCommand("PK_BILLETERA_ELECTRONICA.P_GUARDA_INST_CONVENIO", cn);

                myCMD.Transaction = myTrans1;
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("PN_COD_INSTITUCION", OracleDbType.NVarchar2, 200)).Value = dr["CodInst"];
                myCMD.Parameters.Add(new OracleParameter("PN_COD_CONVENIO", OracleDbType.NVarchar2, 100)).Value = dr["CodConvenio"];
                myCMD.Parameters.Add(new OracleParameter("PD_FECHA_CONVENIO", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecha).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("PV_COD_USUARIO", OracleDbType.NVarchar2, 100)).Value = sCodUser;
                myCMD.Parameters.Add(new OracleParameter("PV_COD_ROL", OracleDbType.NVarchar2, 100)).Value = scodigoRol;
                myCMD.Parameters.Add(new OracleParameter("PN_COD_SUCURSAL", OracleDbType.Decimal)).Value = scodSucursal;

                OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

                if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
                {
                    myTrans1.Rollback();
                    cn.Close();
                    r = false;
                    return r;
                }
            }

            if (r)
            {
                myTrans1.Commit();
                cn.Close();
            }

            return r;
        }


        public Boolean EliminaConvenioBilletera(string sCodInst, string sCodUser, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_BILLETERA_ELECTRONICA.P_ELIMINAR_INST_CONVENIO", cn);
            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_COD_INSTITUCION", OracleDbType.NVarchar2, 200)).Value = sCodInst;
            myCMD.Parameters.Add(new OracleParameter("PN_COD_USER", OracleDbType.NVarchar2, 200)).Value = sCodUser;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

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

        public DataSet GuardaImagenEstablecimiento(string nombreImg, string tipoImg, string estadoImg, string codSucursal, string codUsuario,
                                                   string nroQrColocado, string cantSuc, string extImagen, string provsucursal, string ciusucursal,
                                                   string sector, string codInstitucion, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BILLETERA_ELECTRONICA.P_GUARDA_IMAGEN_ESTABLECIMIENTO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_NOMBREIMG", OracleDbType.NVarchar2, 200)).Value = nombreImg;
            myCMD.Parameters.Add(new OracleParameter("PV_TIPOIMG", OracleDbType.NVarchar2, 200)).Value = tipoImg;
            myCMD.Parameters.Add(new OracleParameter("PV_ESTADOIMG", OracleDbType.NVarchar2, 200)).Value = estadoImg;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGOSUC", OracleDbType.Decimal)).Value = codSucursal;
            myCMD.Parameters.Add(new OracleParameter("PV_USUARIO", OracleDbType.Decimal)).Value = codUsuario;
            myCMD.Parameters.Add(new OracleParameter("PV_NROQRCOLOCADO", OracleDbType.Decimal)).Value = nroQrColocado;
            myCMD.Parameters.Add(new OracleParameter("PV_CANTIDADSUCURSAL", OracleDbType.Decimal)).Value = cantSuc;
            myCMD.Parameters.Add(new OracleParameter("PV_EXT_ARCHIVO", OracleDbType.NVarchar2, 200)).Value = extImagen;
            myCMD.Parameters.Add(new OracleParameter("PV_PROVINCIA_SUC", OracleDbType.Decimal)).Value = provsucursal;
            myCMD.Parameters.Add(new OracleParameter("PV_CIUDAD_SUC", OracleDbType.Decimal)).Value = 1;// ciusucursal;
            myCMD.Parameters.Add(new OracleParameter("PV_SECTOR_REF", OracleDbType.NVarchar2, 200)).Value = sector;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_INSTITUCION", OracleDbType.Decimal)).Value = codInstitucion;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public DataSet GuardaContactoQrSucursal(string id, string correo, string celular, string estadoSuc, string codSucursal,
                                                string codUsuario, string nroContacto, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BILLETERA_ELECTRONICA.P_GUARDA_CONTACTOQR_SUCURSAL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_ID", OracleDbType.Decimal)).Value = id;
            myCMD.Parameters.Add(new OracleParameter("PV_CORREO", OracleDbType.NVarchar2, 200)).Value = correo;
            myCMD.Parameters.Add(new OracleParameter("PV_CELULAR", OracleDbType.NVarchar2, 200)).Value = celular;
            myCMD.Parameters.Add(new OracleParameter("PV_ESTADO_CONTACTO", OracleDbType.NVarchar2, 200)).Value = estadoSuc;
            myCMD.Parameters.Add(new OracleParameter("PV_CODIGOSUC", OracleDbType.Decimal)).Value = codSucursal;
            myCMD.Parameters.Add(new OracleParameter("PV_USUARIO", OracleDbType.Decimal)).Value = codUsuario;
            myCMD.Parameters.Add(new OracleParameter("PV_NUMERO_CONTACTO", OracleDbType.Decimal)).Value = nroContacto;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public DataSet BUsquedaDataImagenesComercio(string scodSuc, string stipoSuc, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BILLETERA_ELECTRONICA.P_BUSCA_IMAGEN_SUCURSAL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_CODIGOSUC", OracleDbType.Decimal)).Value = scodSuc;
            myCMD.Parameters.Add(new OracleParameter("PV_TIPOSUC", OracleDbType.NVarchar2, 200)).Value = stipoSuc;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public DataSet BUsquedaRutaDavBilleteraElectroncia(string scodigo, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BILLETERA_ELECTRONICA.P_BUSCA_RUTA_DAV_BILLETERA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_OPCION", OracleDbType.Decimal)).Value = scodigo;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public DataSet ObtenerDetalleContactoQr(string scodigoSucursal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BILLETERA_ELECTRONICA.OBTENER_CONTACTO_QR", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_CODIGOSUC", OracleDbType.Decimal)).Value = scodigoSucursal;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public DataSet GuardaRedesSocialesEstablecimiento(string sCodigoInstitucion, string sRedFacebook, string sRedTiktok, string sRedTwitter, string sRedInstagram, string sRedYoutubue, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BILLETERA_ELECTRONICA.P_GUARDA_REDES_SOCIALES_ESTABLECIMIENTO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_INSTITUCION", OracleDbType.NVarchar2, 10)).Value = sCodigoInstitucion;
            myCMD.Parameters.Add(new OracleParameter("PV_URL_FACEBOOK", OracleDbType.NVarchar2, 150)).Value = sRedFacebook;
            myCMD.Parameters.Add(new OracleParameter("PV_URL_TIKTOK", OracleDbType.NVarchar2, 150)).Value = sRedTiktok;
            myCMD.Parameters.Add(new OracleParameter("PV_URL_TWITTER", OracleDbType.NVarchar2, 150)).Value = sRedTwitter;
            myCMD.Parameters.Add(new OracleParameter("PV_URL_INSTAGRAM", OracleDbType.NVarchar2, 150)).Value = sRedInstagram;
            myCMD.Parameters.Add(new OracleParameter("PV_URL_YOUTUBE", OracleDbType.NVarchar2, 150)).Value = sRedYoutubue;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public DataSet GuardaImagenLogoMasivo(string sCodigoInstitucion, byte[] bImagenLogo, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BILLETERA_ELECTRONICA.P_SUBIDA_IMAGEN_INSTITUCION_MASIVO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PV_CODIGO_INSTITUCION", OracleDbType.NVarchar2, 10)).Value = sCodigoInstitucion;
            myCMD.Parameters.Add(new OracleParameter("PV_IMAGEN", OracleDbType.Blob, ParameterDirection.Input)).Value = bImagenLogo;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public DataSet ObtenerDatosDelSocio(string scodInst, out string sError)
        {
            OracleCommand myCMD = new OracleCommand();
            myCMD.Connection = cn;
            //myCMD.CommandText = @"select *
            //                        from coopcrea.socios 
            //                        where mcli_numero_id=:CEDULA
            //                        and codigo_empresa = :COD_EMPRESA";

            myCMD.CommandText = @"select (case when cb.USUARIO_CARGO is null then 
                                                    (select max(s.USU_CARGO) 
                                                     from coopcrea.sifv_usuarios_sistema s 
                                                     where s.codigo_usuario = cb.COD_USR_RESPONSABLE_AGENCIA 
                                                    ) 
                                                else cb.USUARIO_CARGO 
                                            end
                                         ) as USUARIO_CARGO,
                                        ( select  s.USU_APELLIDOS ||' '|| s.USU_NOMBRES
                                          from coopcrea.sifv_usuarios_sistema s 
                                          where s.codigo_usuario = cb.COD_USR_RESPONSABLE_AGENCIA) as NOMBRE_CARGO,
                                        ( select s.USU_APELLIDOS ||' '|| s.USU_NOMBRES
                                          from coopcrea.sifv_usuarios_sistema s 
                                          where s.codigo_usuario = cb.CODUSUARIO and s.estado = 'A') as NOMBRE_USR_CREA_CONVENIO, cb.* 
                                from coopcrea.capta_billelect_inst_convenio cb
                                where cb.codigo_institucion = :scodInst and cb.fhasta = TO_DATE('31/12/2999','dd/MM/yyyy') ";

            myCMD.CommandType = CommandType.Text;

            myCMD.Parameters.Add("PN_COD_INSTITUCION", scodInst);

            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet obtenerTipoSocioJuridicoNatural(string codigoSocio, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BILLETERA_ELECTRONICA.P_BUSCA_SOCIOS_NATURAL_JURIDICO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.NVarchar2, 10)).Value = codigoSocio;
            myCMD.Parameters.Add("C_CURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;

        }

        public DataSet obtenerCiudadContrato(string codigoSucursal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_BILLETERA_ELECTRONICA.P_OBTIENE_CIUDAD_CONTRATO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("p_codigo_sucursal", OracleDbType.NVarchar2, 10)).Value = codigoSucursal;
            myCMD.Parameters.Add("C_CURSOR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;

        }

        public DataSet CargarDatosSql(string sQsl, out string sError)
        {
            OracleCommand myCMD = new OracleCommand(sQsl, cn);
            myCMD.CommandType = CommandType.Text;
            return DevolverDatasetFunciones(myCMD, out sError);
        }

        public Boolean GuardarAdendumBilletera(DataTable dt, string idBeneficio, string idInsConvenio, out string sPVError, out string sError)
        {
            Boolean r = true;
            sPVError = "";
            sError = "";
            cn.Open();
            OracleTransaction myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);

            try
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {

                    OracleCommand insertCMD = new OracleCommand();
                    insertCMD.Transaction = myTrans;
                    insertCMD.Connection = cn;


                    // Comando INSERT
                    insertCMD.CommandText = @"
                    insert into coopcrea.capta_billelect_inst_adendum (ID, CODIGO_CONVENIO, CODIGO_INSTITUCION, fecha_adendum, "
                    + "FHASTA, CODUSUARIO, CODSUCURSAL_USRCONVENIO, COD_USR_RESPONSABLE_AGENCIA, USUARIO_CARGO, id_beneficio_institucion, id_ins_convenio)  "
                    + "values((select count(*)+1 from coopcrea.capta_billelect_inst_adendum), :codigo_convenio, :codigo_institucion, "
                    + "sysdate, to_date('31/12/2999','dd/MM/yyyy'), :codusuario, :codsucusrconvenio, :codusrrespagencia, :usuario_cargo, :idBeneficio, :idInsConvenio) ";
                    insertCMD.CommandType = CommandType.Text;
                    insertCMD.Parameters.Add(new OracleParameter("codigo_convenio", OracleDbType.Decimal)).Value = decimal.Parse(dt.Rows[i]["CODIGO_CONVENIO"].ToString());
                    insertCMD.Parameters.Add(new OracleParameter("codigo_institucion", OracleDbType.Decimal)).Value = decimal.Parse(dt.Rows[i]["codigo_institucion"].ToString());
                    //insertCMD.Parameters.Add(new OracleParameter("fecha_convenio", OracleDbType.Date)).Value = dt.Rows[i]["fecha_convenio"];
                    // insertCMD.Parameters.Add(new OracleParameter("fhasta", OracleDbType.Date)).Value = dt.Rows[i]["fhasta"];
                    insertCMD.Parameters.Add(new OracleParameter("codusuario", OracleDbType.Varchar2, 50)).Value = dt.Rows[i]["CODUSUARIO"].ToString();
                    insertCMD.Parameters.Add(new OracleParameter("codsucusrconvenio", OracleDbType.Decimal)).Value = decimal.Parse(dt.Rows[i]["CODSUCURSAL_USRCONVENIO"].ToString());
                    insertCMD.Parameters.Add(new OracleParameter("codusrrespagencia", OracleDbType.Decimal)).Value = dt.Rows[i]["COD_USR_RESPONSABLE_AGENCIA"].ToString();
                    insertCMD.Parameters.Add(new OracleParameter("usuario_cargo", OracleDbType.Varchar2, 100)).Value = dt.Rows[i]["USUARIO_CARGO"].ToString();
                    insertCMD.Parameters.Add(new OracleParameter("idBeneficio", OracleDbType.Decimal)).Value = decimal.Parse(idBeneficio);
                    insertCMD.Parameters.Add(new OracleParameter("idInsConvenio", OracleDbType.Decimal)).Value = decimal.Parse(idInsConvenio);
                    // Ejecutar INSERT
                    insertCMD.ExecuteNonQuery();
                }

                // Commit de la transacción si todo va bien
                myTrans.Commit();
                return true;
            }
            catch (Exception ex)
            {
                // Rollback en caso de error
                myTrans.Rollback();
                sError = ex.Message;
                return false;
            }
            finally
            {
                cn.Close();
            }
        }
    }


}
