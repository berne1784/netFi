using CapaDatosObjetos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CapaDatosObjetos;
using CapaDeDatos;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
using System.Data;

namespace CapaDeDatosCaja
{
    public class ClsLicitudFondos : clsConectar
    {
        public ClsLicitudFondos(objGeneral obj) : base(obj)
        {
        }

        //**17/12/2021
        //****.aspx //cajaimpresionlicitudes.aspx
        public DataSet _buscaLicitudes(string sTipoBusqueda, string sFiltro, string sFechaInicial, string sFechaFinal, string sEstado, string sCodigoSucursal, string sTipoSucursal, string codigoUsuario, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMIN_LICITUD.P_BUSCA_LICITUD", cn);
            myCMD.CommandType = CommandType.StoredProcedure;


            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pv_filtro", OracleDbType.NVarchar2)).Value = sFiltro;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2)).Value = sEstado;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_tipo_agencia", OracleDbType.NVarchar2)).Value = sTipoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;

            myCMD.Parameters.Add("c_datos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }


        public DataSet ListaLicitudPendientes(string sCodigoEmpresa, string sCodigoSocio, string sIdenReaTransa, string sCodigoUsuario, out string sMensajes, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("P_MENSAJES_LICITUDES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pv_Num_iden_rea_transa", OracleDbType.NVarchar2)).Value = sIdenReaTransa;
            
            OracleParameter paramterMensaje = myCMD.Parameters.Add("Pv_Mensaje", OracleDbType.NVarchar2, 5000);
            paramterMensaje.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sMensajes = paramterMensaje.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterMensaje.Value.ToString();

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }
        public DataSet CargarP_DATOS_LICITUD_PERS_FIRMA(string sCodigoEmpresa, string sNumIdentificacion, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMIN_LICITUD.P_OBTIENE_PERSONA_IMAGEN", this.cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pv_Filtro_Cedula", OracleDbType.NVarchar2)).Value = sNumIdentificacion;
            myCMD.Parameters.Add("C_OBTIENE_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return base.DevolverDataSet(myCMD, out sError);
        }
        public bool GrabarLicitudes(string sCuenNumeroCuenta, string sSaldoTransa, string sMoviFechaTrans, string sCodMoneda, string sCodEmpresa, string sCodSocio,
                                    string sCodUsuario, string sCodSucursal, string sCodAgencia, string sNomReaTransa, string sDirReaTransa, string sCiRucReaTransa,
                                    string sCiudadReaTransa, string sTelfReaTransa, string sCodOcupReaTransa, string sCodDesDetReaTransa, string sCodOcupaPrinReaTransa,
                                    string sCodProfReaTransa, string sCodLugTrabReaTransa, string sCodDirecTrabReaTransa, string sOrigFondos, string sSecuencia,
                                    string sUtilizacionFondos, string sCodigoFondosDestino, string sCodigoFondosProviene, string sOrigenFondoOtros, string sUtilizacionfondosOtros,
                                    string sTipoIdenReaTransa, string accion, string mismoIngreso, string descripNuevoIngreso,
                                    DataSet dt, DataSet dsD, out string sPVError, out string sError)
        {

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;


            myCMD.CommandText = "PK_ADMIN_LICITUD.P_GRABA_LICITUD";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_CUEN_NUMERO_CUENTA", OracleDbType.Decimal)).Value = sCuenNumeroCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pn_SALDO_TRANSA", OracleDbType.Decimal)).Value = new OracleDecimal(Convert.ToDecimal(sSaldoTransa));
            myCMD.Parameters.Add(new OracleParameter("Pd_MOVI_FECHA_IMPRESION", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sMoviFechaTrans).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pn_CODIGO_MONEDA", OracleDbType.Decimal)).Value = sCodMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_CODIGO_SUCURSAL", OracleDbType.Decimal)).Value = sCodSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_CODIGO_AGENCIA", OracleDbType.Decimal)).Value = sCodAgencia;
            myCMD.Parameters.Add(new OracleParameter("Pv_NOMBRE_REALTRANSAC", OracleDbType.NVarchar2, 300)).Value = sNomReaTransa;
            myCMD.Parameters.Add(new OracleParameter("Pv_DIRECC_REALTRANSAC", OracleDbType.NVarchar2, 300)).Value = sDirReaTransa;
            myCMD.Parameters.Add(new OracleParameter("Pn_CI_RUC_REALTRANSAC", OracleDbType.NVarchar2, 300)).Value = sCiRucReaTransa;
            myCMD.Parameters.Add(new OracleParameter("Pv_CIUDAD_REALTRANSAC", OracleDbType.NVarchar2, 300)).Value = sCiudadReaTransa;
            myCMD.Parameters.Add(new OracleParameter("Pv_TELEF_REALTRANSAC", OracleDbType.NVarchar2, 200)).Value = sTelfReaTransa;
            myCMD.Parameters.Add(new OracleParameter("Pv_COD_OCUP_REALTRANSAC", OracleDbType.NVarchar2, 300)).Value = sCodOcupReaTransa;
            myCMD.Parameters.Add(new OracleParameter("Pv_COD_OCUP_PRIN_REALTRANSAC", OracleDbType.NVarchar2, 300)).Value = sCodDesDetReaTransa;
            myCMD.Parameters.Add(new OracleParameter("Pv_COD_DEST_DET_REALTRANSAC", OracleDbType.NVarchar2, 300)).Value = sCodOcupaPrinReaTransa;
            myCMD.Parameters.Add(new OracleParameter("Pv_COD_PROF_REALTRANSAC", OracleDbType.NVarchar2, 300)).Value = sCodProfReaTransa;
            myCMD.Parameters.Add(new OracleParameter("Pv_LUG_TRAB_REALTRANSAC", OracleDbType.NVarchar2, 300)).Value = sCodLugTrabReaTransa;
            myCMD.Parameters.Add(new OracleParameter("Pv_DIREC_TRAB_REALTRANSAC", OracleDbType.NVarchar2, 300)).Value = sCodDirecTrabReaTransa;
            myCMD.Parameters.Add(new OracleParameter("Pv_ORIGEN_FONDOS", OracleDbType.NVarchar2, 300)).Value = sOrigFondos;
            myCMD.Parameters.Add(new OracleParameter("Pv_UTLIZACION_FONDOS", OracleDbType.NVarchar2, 300)).Value = sUtilizacionFondos;
            myCMD.Parameters.Add(new OracleParameter("PN_SECUENCIA", OracleDbType.NVarchar2, 300)).Value = sSecuencia;
            myCMD.Parameters.Add(new OracleParameter("PN_COD_FONDOS_DESTINO", OracleDbType.Decimal)).Value = sCodigoFondosDestino;
            myCMD.Parameters.Add(new OracleParameter("PN_COD_FONDS_PROVE", OracleDbType.Decimal)).Value = sCodigoFondosProviene;
            myCMD.Parameters.Add(new OracleParameter("Pv_ORIGEN_FONDOS_OTROS", OracleDbType.NVarchar2, 300)).Value = sOrigenFondoOtros;
            myCMD.Parameters.Add(new OracleParameter("Pv_UTLIZACION_FONDOS_OTROS", OracleDbType.NVarchar2, 300)).Value = sUtilizacionfondosOtros;
            myCMD.Parameters.Add(new OracleParameter("Pv_TIPO_IDEN_REALTRANSAC", OracleDbType.NVarchar2, 20)).Value = sTipoIdenReaTransa;
            
            myCMD.Parameters.Add(new OracleParameter("pv_mismo_ingreso", OracleDbType.NVarchar2, 20)).Value = mismoIngreso;
            myCMD.Parameters.Add(new OracleParameter("pv_descripcion_nuevo_ingreso", OracleDbType.NVarchar2, 500)).Value = descripNuevoIngreso;

            OracleParameter paramter = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramter.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter.Value.ToString();


            if (!r || sPVError.Trim().Length != 0)
            {
                sPVError = "Error Guardar Licitud Fondos :  " + sError + " BBDD" + sPVError;
                myTrans.Rollback();
                cn.Close();
                return r;
            }
            else            
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_ADMIN_LICITUD.P_GRABA_LICITUD_ORIGEN";
                myCMD.CommandType = CommandType.StoredProcedure;


                myCMD.Parameters.Add(new OracleParameter("Pn_secuencia", OracleDbType.Decimal)).Value = sSecuencia;
                myCMD.Parameters.Add(new OracleParameter("Pn_CUEN_NUMERO_CUENTA", OracleDbType.Decimal)).Value = sCuenNumeroCuenta;
                myCMD.Parameters.Add(new OracleParameter("Pv_VVplaca", OracleDbType.NVarchar2, 200)).Value = dt.Tables["DatosOrigen"].Rows[0]["Pv_VVplaca"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_VVmarca", OracleDbType.NVarchar2, 200)).Value = dt.Tables["DatosOrigen"].Rows[0]["Pv_VVmarca"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_VVmodelo", OracleDbType.NVarchar2, 300)).Value = dt.Tables["DatosOrigen"].Rows[0]["Pv_VVmodelo"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_VVanio", OracleDbType.NVarchar2, 200)).Value = dt.Tables["DatosOrigen"].Rows[0]["Pv_VVanio"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_VItipo", OracleDbType.NVarchar2, 200)).Value = dt.Tables["DatosOrigen"].Rows[0]["Pv_VItipo"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_VIdireccion", OracleDbType.NVarchar2, 200)).Value = dt.Tables["DatosOrigen"].Rows[0]["Pv_VIdireccion"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_VIduenio", OracleDbType.NVarchar2, 200)).Value = dt.Tables["DatosOrigen"].Rows[0]["Pv_VIduenio"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Gremesadora", OracleDbType.NVarchar2, 200)).Value = dt.Tables["DatosOrigen"].Rows[0]["Pv_Gremesadora"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Gpais_proc", OracleDbType.NVarchar2, 200)).Value = dt.Tables["DatosOrigen"].Rows[0]["Pv_Gpais_proc"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Gnombre_remi", OracleDbType.NVarchar2, 200)).Value = dt.Tables["DatosOrigen"].Rows[0]["Pv_Gnombre_remi"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Llugar_trabajo", OracleDbType.NVarchar2, 200)).Value = dt.Tables["DatosOrigen"].Rows[0]["Pv_Llugar_trabajo"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Ltiempo_aho", OracleDbType.NVarchar2, 200)).Value = dt.Tables["DatosOrigen"].Rows[0]["Pv_Ltiempo_aho"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Lubicacion_aho", OracleDbType.NVarchar2, 200)).Value = dt.Tables["DatosOrigen"].Rows[0]["Pv_Lubicacion_aho"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Hantecesor", OracleDbType.NVarchar2, 200)).Value = dt.Tables["DatosOrigen"].Rows[0]["Pv_Hantecesor"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Potorgante", OracleDbType.NVarchar2, 200)).Value = dt.Tables["DatosOrigen"].Rows[0]["Pv_Potorgante"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_Ddeudor", OracleDbType.NVarchar2, 200)).Value = dt.Tables["DatosOrigen"].Rows[0]["Pv_Ddeudor"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_COMPRADOR", OracleDbType.NVarchar2, 200)).Value = dt.Tables["DatosOrigen"].Rows[0]["Pv_COMPRADOR"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_PARENTESCO", OracleDbType.NVarchar2, 200)).Value = dt.Tables["DatosOrigen"].Rows[0]["Pv_PARENTESCO"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_MOTIVO", OracleDbType.NVarchar2, 5000)).Value = dt.Tables["DatosOrigen"].Rows[0]["Pv_MOTIVO"].ToString();

                #region LICITUD DE FONDOS MODIFICADOS
                myCMD.Parameters.Add(new OracleParameter("pv_actividad_eco_nego", OracleDbType.NVarchar2, 5000)).Value = dt.Tables["DatosOrigen"].Rows[0]["pv_actividad_eco_nego"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_lugar_negocio", OracleDbType.NVarchar2, 5000)).Value = dt.Tables["DatosOrigen"].Rows[0]["pv_lugar_negocio"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_periodo_venta", OracleDbType.NVarchar2, 5000)).Value = dt.Tables["DatosOrigen"].Rows[0]["pv_periodo_venta"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_ins_mant_inversion", OracleDbType.NVarchar2, 5000)).Value = dt.Tables["DatosOrigen"].Rows[0]["pv_ins_mant_inversion"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_nombre_prestamista", OracleDbType.NVarchar2, 5000)).Value = dt.Tables["DatosOrigen"].Rows[0]["pv_nombre_prestamista"].ToString();
                #endregion

                OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                if (!r || sPVError.Trim().Length != 0)
                {
                    sPVError = "Error Guardar Licitud Fondos¨Orige :  " + sError + " BBDD" + sPVError;
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
                else
                {
                    if (dsD.Tables[0].Rows.Count != 0)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_ADMIN_LICITUD.P_GUARDA_LICITUD_DESTINO";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2, 200)).Value = accion;
                        myCMD.Parameters.Add(new OracleParameter("pn_secuencia", OracleDbType.Decimal)).Value = sSecuencia;
                        myCMD.Parameters.Add(new OracleParameter("pn_cuen_numero_cuenta", OracleDbType.Decimal)).Value = sCuenNumeroCuenta;
                        myCMD.Parameters.Add(new OracleParameter("pv_inv_prod_servicio", OracleDbType.NVarchar2, 200)).Value = dsD.Tables["DatosDestino"].Rows[0]["pv_inv_prod_servicio"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_adq_equipo_maquinaria", OracleDbType.NVarchar2, 200)).Value = dsD.Tables["DatosDestino"].Rows[0]["pv_adq_equipo_maquinaria"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_pago_publicidad", OracleDbType.NVarchar2, 300)).Value = dsD.Tables["DatosDestino"].Rows[0]["pv_pago_publicidad"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_sueldo", OracleDbType.NVarchar2, 200)).Value = dsD.Tables["DatosDestino"].Rows[0]["pv_sueldo"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_bonificaciones", OracleDbType.NVarchar2, 200)).Value = dsD.Tables["DatosDestino"].Rows[0]["pv_bonificaciones"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_decimo_xiii", OracleDbType.NVarchar2, 200)).Value = dsD.Tables["DatosDestino"].Rows[0]["pv_decimo_xiii"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_decimo_xiv", OracleDbType.NVarchar2, 200)).Value = dsD.Tables["DatosDestino"].Rows[0]["pv_decimo_xiv"].ToString();

                        OracleParameter paramterErrorDes = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                        paramterErrorDes.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramterErrorDes.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorDes.Value.ToString();
                        if (!r || sPVError.Trim().Length != 0)
                        {
                            sPVError = "Error Guardar Licitud Fondos¨Orige :  " + sError + " BBDD" + sPVError;
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }

                    myTrans.Commit();
                    cn.Close();
                    return r;
                }
            }
        }

        public bool ModificarLicitudes(string sSecuencia, string sCuenNumeroCuenta, string sCodUsuario, string sCodSucursal, string sCodOrigen,
                                     DataSet dt, out string sPVError, out string sError)
        {

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;

            myCMD.CommandText = "PK_ADMIN_LICITUD.P_GRABA_LICITUD_ORI_MOD";
            myCMD.CommandType = CommandType.StoredProcedure;


            myCMD.Parameters.Add(new OracleParameter("Pn_secuencia", OracleDbType.Decimal)).Value = sSecuencia;
            myCMD.Parameters.Add(new OracleParameter("Pn_cuen_numero_cuenta", OracleDbType.Decimal)).Value = sCuenNumeroCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_origen_fondos", OracleDbType.Decimal)).Value = sCodOrigen;
            myCMD.Parameters.Add(new OracleParameter("Pv_VVplaca", OracleDbType.NVarchar2, 200)).Value = dt.Tables["DatosOrigen"].Rows[0]["Pv_VVplaca"].ToString();
            myCMD.Parameters.Add(new OracleParameter("Pv_VVmarca", OracleDbType.NVarchar2, 200)).Value = dt.Tables["DatosOrigen"].Rows[0]["Pv_VVmarca"].ToString();
            myCMD.Parameters.Add(new OracleParameter("Pv_VVmodelo", OracleDbType.NVarchar2, 300)).Value = dt.Tables["DatosOrigen"].Rows[0]["Pv_VVmodelo"].ToString();
            myCMD.Parameters.Add(new OracleParameter("Pv_VVanio", OracleDbType.NVarchar2, 200)).Value = dt.Tables["DatosOrigen"].Rows[0]["Pv_VVanio"].ToString();
            myCMD.Parameters.Add(new OracleParameter("Pv_VItipo", OracleDbType.NVarchar2, 200)).Value = dt.Tables["DatosOrigen"].Rows[0]["Pv_VItipo"].ToString();
            myCMD.Parameters.Add(new OracleParameter("Pv_VIdireccion", OracleDbType.NVarchar2, 200)).Value = dt.Tables["DatosOrigen"].Rows[0]["Pv_VIdireccion"].ToString();
            myCMD.Parameters.Add(new OracleParameter("Pv_VIduenio", OracleDbType.NVarchar2, 200)).Value = dt.Tables["DatosOrigen"].Rows[0]["Pv_VIduenio"].ToString();
            myCMD.Parameters.Add(new OracleParameter("Pv_Gremesadora", OracleDbType.NVarchar2, 200)).Value = dt.Tables["DatosOrigen"].Rows[0]["Pv_Gremesadora"].ToString();
            myCMD.Parameters.Add(new OracleParameter("Pv_Gpais_proc", OracleDbType.NVarchar2, 200)).Value = dt.Tables["DatosOrigen"].Rows[0]["Pv_Gpais_proc"].ToString();
            myCMD.Parameters.Add(new OracleParameter("Pv_Gnombre_remi", OracleDbType.NVarchar2, 200)).Value = dt.Tables["DatosOrigen"].Rows[0]["Pv_Gnombre_remi"].ToString();
            myCMD.Parameters.Add(new OracleParameter("Pv_Llugar_trabajo", OracleDbType.NVarchar2, 200)).Value = dt.Tables["DatosOrigen"].Rows[0]["Pv_Llugar_trabajo"].ToString();
            myCMD.Parameters.Add(new OracleParameter("Pv_Ltiempo_aho", OracleDbType.NVarchar2, 200)).Value = dt.Tables["DatosOrigen"].Rows[0]["Pv_Ltiempo_aho"].ToString();
            myCMD.Parameters.Add(new OracleParameter("Pv_Lubicacion_aho", OracleDbType.NVarchar2, 200)).Value = dt.Tables["DatosOrigen"].Rows[0]["Pv_Lubicacion_aho"].ToString();
            myCMD.Parameters.Add(new OracleParameter("Pv_Hantecesor", OracleDbType.NVarchar2, 200)).Value = dt.Tables["DatosOrigen"].Rows[0]["Pv_Hantecesor"].ToString();
            myCMD.Parameters.Add(new OracleParameter("Pv_Potorgante", OracleDbType.NVarchar2, 200)).Value = dt.Tables["DatosOrigen"].Rows[0]["Pv_Potorgante"].ToString();
            myCMD.Parameters.Add(new OracleParameter("Pv_Ddeudor", OracleDbType.NVarchar2, 200)).Value = dt.Tables["DatosOrigen"].Rows[0]["Pv_Ddeudor"].ToString();
            myCMD.Parameters.Add(new OracleParameter("Pv_COMPRADOR", OracleDbType.NVarchar2, 200)).Value = dt.Tables["DatosOrigen"].Rows[0]["Pv_COMPRADOR"].ToString();
            myCMD.Parameters.Add(new OracleParameter("Pv_PARENTESCO", OracleDbType.NVarchar2, 200)).Value = dt.Tables["DatosOrigen"].Rows[0]["Pv_PARENTESCO"].ToString();
            myCMD.Parameters.Add(new OracleParameter("Pv_MOTIVO", OracleDbType.NVarchar2, 5000)).Value = dt.Tables["DatosOrigen"].Rows[0]["Pv_MOTIVO"].ToString();
            
            myCMD.Parameters.Add(new OracleParameter("pv_actividad_eco_nego", OracleDbType.NVarchar2, 5000)).Value = dt.Tables["DatosOrigen"].Rows[0]["pv_actividad_eco_nego"].ToString();
            myCMD.Parameters.Add(new OracleParameter("pv_lugar_negocio", OracleDbType.NVarchar2, 5000)).Value = dt.Tables["DatosOrigen"].Rows[0]["pv_lugar_negocio"].ToString();
            myCMD.Parameters.Add(new OracleParameter("pv_periodo_venta", OracleDbType.NVarchar2, 5000)).Value = dt.Tables["DatosOrigen"].Rows[0]["pv_periodo_venta"].ToString();
            myCMD.Parameters.Add(new OracleParameter("pv_ins_mant_inversion", OracleDbType.NVarchar2, 5000)).Value = dt.Tables["DatosOrigen"].Rows[0]["pv_ins_mant_inversion"].ToString();
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_prestamista", OracleDbType.NVarchar2, 5000)).Value = dt.Tables["DatosOrigen"].Rows[0]["pv_nombre_prestamista"].ToString();

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
            if (!r || sPVError.Trim().Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }


            myTrans.Commit();
            cn.Close();
            return r;
        }


        public DataSet _ImpresionLicitudes(string sTipoBusqueda, string sFiltro, string sFechaInicial, string sFechaFinal, string sEstado, string sCodigoSucursal, string sTipoSucursal, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMIN_LICITUD.P_REPORTE_LICITUD", cn);
            myCMD.CommandType = CommandType.StoredProcedure;


            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pv_filtro", OracleDbType.NVarchar2)).Value = sFiltro;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2)).Value = sEstado;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_tipo_agencia", OracleDbType.NVarchar2)).Value = sTipoSucursal;

            myCMD.Parameters.Add("c_datos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public DataSet CargarDatos_ReporteLicitudes(string sCodigoUsuario, string sCodigoSucursal, string sFecha_Inicial, string sFecha_Final, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_REPORTES.P_REPORTE_CONCILACION_DIARIA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pd_FecInicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(sFecha_Inicial));//new OracleDate(Convert.ToDateTime(sFecha_Inicial).ToString("dd/MM/yyyy"));
            myCMD.Parameters.Add(new OracleParameter("Pd_FecFinal", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(sFecha_Final));//new OracleDate(Convert.ToDateTime(sFecha_Final).ToString("dd/MM/yyyy"));

            myCMD.Parameters.Add("C_DATOS_SOCIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;

        }

        public DataSet _PermisosLicitudesUsuarios(string sCodigoEmpresa, string sCodigoUsuario, string sCodigoRol, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMIN_LICITUD.P_PERMISOS_LICITUD_USU", cn);
            myCMD.CommandType = CommandType.StoredProcedure;


            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_rol", OracleDbType.NVarchar2)).Value = sCodigoRol;

            myCMD.Parameters.Add("c_datos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public Boolean GuardarInformacionSocioExcentosLicitudes(string sCodigoUsuario, string codigoSocio,
                                                                  string cupoMensual,
                                                                  string fechaDesde,
                                                                  string fechaHasta,
                                                                  string sCodigoEstado,
                                                                  string sNumRegistro,
                                                                  out string mensajeError,
                                                                  out string error)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_MANTENIMIENTO_SOC_LICITUD.P_GUARDAR_SOCIOS_EXENTOS_LICITUDES", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_cupo_mensual", OracleDbType.Varchar2)).Value = cupoMensual;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_desde", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaDesde).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_hasta", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaHasta).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2)).Value = sCodigoEstado;
            myCMD.Parameters.Add(new OracleParameter("pn_num_resgitro", OracleDbType.Decimal)).Value = sNumRegistro;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;
            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out error);
            mensajeError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();

            if (!r || error.Trim().Length != 0 || mensajeError.Trim().Length != 0)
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


        public DataSet listarInformacionSociosExentosLicitudes(string filtoBusqueda, string sFiltro, string fechaDesde, string fechaHasta, out string sError)
        {//ingresosocios.aspx
            OracleCommand myCMD = new OracleCommand("PK_MANTENIMIENTO_SOC_LICITUD.P_OBTIENE_INFO_SOCIOS_EXENTOS_LICITUDES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.Varchar2)).Value = filtoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pv_filtro", OracleDbType.Varchar2)).Value = sFiltro;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaDesde).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaHasta).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add("c_datos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet r = DevolverDataSet(myCMD, out sError);
            return r;
        }

        //--14/05/2025
        //--Caja/CajaImpresionReporteLicitud.aspx
        public DataSet datosImpresionLicitudes(string tipoBusqueda, string fechaInicial, string fechaFinal, string codigoSucursal, string codigoUsuario,
                                               out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ADMIN_LICITUD.P_REPORTE_LICITUD_FONDOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2, 200)).Value = tipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaInicial).ToString("dd/MM/yyyy"))); ;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;

            myCMD.Parameters.Add("C_LICITUDES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            return dt;
        }
    }

}
