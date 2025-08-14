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
using System.Collections;
using System.Diagnostics;

namespace CapaDeDatosCaja
{
    public class clsCaja : clsConectar
    {
        public clsCaja(objGeneral obj)
            : base(obj)
        { }

        public Boolean AnularCartificadoPoliza(string sCodigoPlazo, string sCodigoUsuario, out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("P_ELIMINA_CERTIFICADO_POLIZA", cn);
            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PLAZO", OracleDbType.Decimal)).Value = sCodigoPlazo;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_USUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_CODIGO_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPV_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sPV_Error.Trim().Length != 0 || sError.Trim().Length != 0)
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

        //**26/10/2017
        //****LicitudFondosPendientes.aspx
        public DataSet ListaLicitud(string sCodigoEmpresa, string sMes, string sPeriodo, string sCodSucursal, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_LICITUD_FONDOS.P_LICITUD_FONDO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_mes", OracleDbType.Decimal)).Value = sMes;
            myCMD.Parameters.Add(new OracleParameter("Pn_periodo", OracleDbType.Decimal)).Value = sPeriodo;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = sCodSucursal;

            myCMD.Parameters.Add("C_LICITUD", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //**26/10/2017
        //****LicitudFondosPendientes.aspx
        public Boolean Licitud(string sCodSocio, string sCodigoProducto, string scodigoMoneda, string sNumCuenta,
                               string sCodEmpresa, string sCodUsuario, string sCodSucursal, string sCodAgencia,
                               string sMes, string sPeriodo, out string sLicitud, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "P_LICITUD_FONDOS_ACUMULADA";

            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = scodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Cuenta", OracleDbType.Decimal)).Value = sNumCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_mes", OracleDbType.Decimal)).Value = sMes;
            myCMD.Parameters.Add(new OracleParameter("Pn_periodo", OracleDbType.Decimal)).Value = sPeriodo;

            OracleParameter paramter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sLicitud = Convert.ToString(paramter1.Value);


            if (r && sError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }

        //**26/10/2017
        //****Caja/PrecancelacionCertificadoDep.aspx
        public Boolean PrecancelacionCerDep( string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigoUsuario,
                                             string sCodigoPlazo, string sCodigoSocio, string sFechaVence, string sRazonPrecacelacion, string sClasePoliza,
                                             string sObservaciones, string sEstadoBandeja, out string codigoPrecancelacion, out string mensajeAlerta, 
                                             out string sPV_Error, out string sError)
        {
            codigoPrecancelacion = "";
            mensajeAlerta = "";
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_CERTIFICADO_DEPOSITO.P_PRECANCELACION_CERTDEP";

            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_plazo", OracleDbType.Decimal)).Value = sCodigoPlazo;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_vence_nue", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaVence).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pv_razon_precancela", OracleDbType.NVarchar2, 5000)).Value = sRazonPrecacelacion;
            myCMD.Parameters.Add(new OracleParameter("pv_clase_poliza", OracleDbType.NVarchar2)).Value = sClasePoliza;
            
            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();


            if (r && sError.Trim().Length == 0 && sPV_Error.Trim().Length == 0)
            {
                //-- ACTUALIZACION DE BANDEJA PRECANCELACION // 23-04-2025
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_CERTIFICADO_DEPOSITO.P_BANDEJA_PRECANCELACIONES";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_plazo", OracleDbType.Decimal)).Value = sCodigoPlazo;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
                myCMD.Parameters.Add(new OracleParameter("pd_fecha_precancelacion", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaVence).ToString("dd/MM/yyyy")));
                myCMD.Parameters.Add(new OracleParameter("pv_razon_precancela", OracleDbType.NVarchar2, 1000)).Value = sRazonPrecacelacion;
                myCMD.Parameters.Add(new OracleParameter("pv_clase_poliza", OracleDbType.NVarchar2, 2)).Value = sClasePoliza;
                myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 1000)).Value = sObservaciones;
                myCMD.Parameters.Add(new OracleParameter("pv_estado_bandeja", OracleDbType.NVarchar2, 2)).Value = sEstadoBandeja;

                OracleParameter paramterCodigoPrecancelacion = myCMD.Parameters.Add("LN_SECUECIA_BANDEJA", OracleDbType.NVarchar2, 200);
                paramterCodigoPrecancelacion.Direction = ParameterDirection.Output;

                OracleParameter paramterMensaje = myCMD.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 200);
                paramterMensaje.Direction = ParameterDirection.Output;

                OracleParameter paramterErrorVal = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterErrorVal.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPV_Error = Convert.ToString(paramterErrorVal.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterErrorVal.Value);

                codigoPrecancelacion = paramterCodigoPrecancelacion.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCodigoPrecancelacion.Value.ToString();
                mensajeAlerta = paramterMensaje.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterMensaje.Value.ToString();
                

                if (!r || sPV_Error.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                myTrans.Commit();
            }
            else 
            { 
                myTrans.Rollback(); 
            }


            cn.Close();
            return r;
        }

        /// <summary>
        /// Obtiene informacion de los creditos vigentes que han usado la poliza indicada como garantia.
        /// </summary>
        /// <param name="sCodigoSocio"></param>
        /// <param name="sCodigoPlazo"></param>
        /// <param name="sError"></param>
        /// <returns></returns>
        public DataSet ObtenerCreditosVigentesPoliza(string sCodigoSocio, string sCodigoPlazo, out string sError)
        {
            OracleCommand myCMD = new OracleCommand();
            myCMD.Connection = cn;
            //myCMD.CommandText = @"select cgp.codigo_plazo, 
            //                               cgp.numero_credito, 
            //                               s.codigo_socio, 
            //                               case when s.sing_tipopersona=1 
            //                                 then s.mcli_apellido_pat || ' ' || s.mcli_apellido_mat || ' ' || s.mcli_nombres 
            //                                 else s.mcli_razon_social 
            //                               end NOMBRES_SOCIO 
            //                        from cred_garantias_polizas cgp 
            //                        inner join capta_certificados_deposito ccd 
            //                        on ccd.codigo_plazo=cgp.codigo_plazo 
            //                        inner join cred_creditos cc 
            //                        on cc.numero_credito=cgp.numero_credito 
            //                        inner join socios s 
            //                        on s.codigo_socio=ccd.codigo_socio  
            //                        where ccd.codigo_plazo=:COD_PLAZO 
            //                        and ccd.codigo_socio=:COD_SOCIO 
            //                        and cc.estado_cred='L'";
            myCMD.CommandText = @"SELECT cgp.codigo_plazo, 
                                         cgp.numero_credito, 
                                         p.codigo_persona as codigo_socio, 
                                         case when p.codigo_tipo_persona=1 then pn.apellido_paterno|| ' ' ||pn.apellido_materno|| ' ' ||pn.nombres
                                         else pnn.razon_social end NOMBRES_SOCIO
                                  FROM cred_garantias_polizas cgp 
                                      inner join capta_certificados_deposito ccd on ccd.codigo_plazo=cgp.codigo_plazo 
                                      inner join cred_creditos cc on cc.numero_credito=cgp.numero_credito 
                                      inner join VIMACOOP.pers_personas p on p.codigo_persona = ccd.codigo_socio  
                                      left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona = p.codigo_persona
                                      left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona = p.codigo_persona
                                  WHERE ccd.codigo_plazo = :COD_PLAZO 
                                  AND   ccd.codigo_socio = :COD_SOCIO 
                                  AND   cc.estado_cred   = 'L'";

            myCMD.CommandType = CommandType.Text;

            myCMD.Parameters.Add("COD_PLAZO", sCodigoPlazo);
            myCMD.Parameters.Add("COD_SOCIO", sCodigoSocio);

            return DevolverDataSet(myCMD, out sError);
        }

        //**19/02/2018
        //****CertificadoSocios.aspx
        public DataSet CertificadoPromedio(string sCodigoEmpresa, string sPeriodo, string sCodigoSocio,
                                           out string sOutMeses, out string sOutDias, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CERTIFICACIONES.P_OBTIENE_PROMEDIOS_CTA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;


            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_EMPRESA", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_PERIODO", OracleDbType.NVarchar2, 100)).Value = sPeriodo;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodigoSocio;

            OracleParameter paramterMeses = myCMD.Parameters.Add("PN_MESES", OracleDbType.Decimal);
            paramterMeses.Direction = ParameterDirection.Output;

            OracleParameter paramterDias = myCMD.Parameters.Add("PN_DIAS", OracleDbType.Decimal);
            paramterDias.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_DATOS_SOCIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_SALDOS_PROMEDIOS_CTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_SAL_PROM_PLAZOSFIJOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sOutMeses = paramterMeses.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterMeses.Value.ToString();
            sOutDias = paramterDias.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterDias.Value.ToString();

            return dt;
        }


        //**19/02/2018
        //****CertificadoSocios.aspx
        public DataSet CertificadoCuentaActiva(string sCodigoSocio, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CERTIFICACIONES.P_CUENTA_ACTIVA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;

            myCMD.Parameters.Add("C_CUENTA_ACTIVA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //**19/02/2018
        //****CertificadoSocios.aspx
        public DataSet CertificadoCuentaCreditos(string sCodigoSocio, out string sExisteCred, out string sExisteCredIndirecto, /*out string sExisteCredIndirectoCony, */ out string sMoroso, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CERTIFICACIONES.P_CUENTA_ACTIVA_CREDITOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;

            myCMD.Parameters.Add("C_CUENTA_ACTIVA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterExisteCred = myCMD.Parameters.Add("pn_existe_cred", OracleDbType.Decimal);
            paramterExisteCred.Direction = ParameterDirection.Output;

            OracleParameter paramterExisteCredIndirecto = myCMD.Parameters.Add("pn_existe_cred_indi", OracleDbType.Decimal);
            paramterExisteCredIndirecto.Direction = ParameterDirection.Output;

            //OracleParameter paramterExisteCredIndirectoCony = myCMD.Parameters.Add("pn_existe_cred_indi_cony", OracleDbType.Decimal);
            //paramterExisteCredIndirectoCony.Direction = ParameterDirection.Output; //PENDIENTE DE ACTUALIZAR A PRODUCCION

            OracleParameter paramterMoroso = myCMD.Parameters.Add("pv_moroso", OracleDbType.NVarchar2, 200);
            paramterMoroso.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sExisteCred = paramterExisteCred.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterExisteCred.Value.ToString();
            sExisteCredIndirecto = paramterExisteCredIndirecto.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterExisteCredIndirecto.Value.ToString();
            //sExisteCredIndirectoCony = paramterExisteCredIndirectoCony.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterExisteCredIndirectoCony.Value.ToString(); //PENDIENTE DE ACTUALIZAR A PRODUCCION
            sMoroso = paramterMoroso.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterMoroso.Value.ToString();

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //**19/02/2018
        //****CertificadoSocios.aspx
        public DataSet DatosSocioCetificaciones(string sCodigoSocio, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CERTIFICACIONES.P_OBTIENE_DATOS_SOCIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;

            myCMD.Parameters.Add("C_DATOS_SOCIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //**12/06/2018
        //****TRANSACCIONES.aspx
        public DataSet VerificaRegSerieBilletes(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoProducto,
                                                string sCodigoTransaccion, string sCodigoConcepto, out string sOmiteRegBillete, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.P_VERIFICA_REG_SERIES_BILL", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodigoConcepto;

            OracleParameter paramterOmiteReg = myCMD.Parameters.Add("pv_omite_registro", OracleDbType.NVarchar2, 200);
            paramterOmiteReg.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sOmiteRegBillete = paramterOmiteReg.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterOmiteReg.Value.ToString();
            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //**26/10/2017
        //****entregaCheques.aspx
        //****CetificadosPlazoFijo.aspx
        public DataSet LicitudFondos(string sCodigoSocio, string sCodigoProducto, string sCodigoMoneda, string sNumeroCuenta,
                                     string sCodigoEmpresa, string sCodigoUsuario, string sCodigoSucursal, string sCodigoAgencia,
                                     string sMes, string sPeriodo, string sConcepto, out string sMensaje, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("P_LICITUD_FONDOS_ACUMULADA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_Cuenta", OracleDbType.Decimal)).Value = sNumeroCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("Pv_mes", OracleDbType.NVarchar2, 10)).Value = sMes;
            myCMD.Parameters.Add(new OracleParameter("Pv_Periodo", OracleDbType.NVarchar2, 10)).Value = sPeriodo;
            myCMD.Parameters.Add(new OracleParameter("Pv_concepto", OracleDbType.NVarchar2, 200)).Value = sConcepto;

            OracleParameter paramterMensaje = myCMD.Parameters.Add("Pv_Mensaje", OracleDbType.NVarchar2, 200);
            paramterMensaje.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sMensaje = paramterMensaje.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterMensaje.Value.ToString();
            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //***25/09/2018
        //***TRANSACCIONES.aspx
        public DataSet TransaccionesAutorizadas(string sNumeroAutorizacion, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_BUSCA_TRANSA_AUTORIZADA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pv_numero_autorizacion", OracleDbType.NVarchar2, 50)).Value = sNumeroAutorizacion;

            myCMD.Parameters.Add("C_CONSULTAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 200);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //***09/010/2018
        //***TRANSACCIONES.aspx
        public DataSet ValidaConsIngresoSocios(string sCodigoSocio, string sCuenNumeroCuenta, string sCodigoProducto, string sCodigoTransaccion, string sCodigoConcepto, string sTotalTransa,
                                               string sCodigoUsuario, string sCodigoSucursal, string sModulo, out string sIngresoNeto, out string sMensaje, out string sPV_Error, out string sError)
        {
            Decimal sDecimal;

            OracleCommand myCMD = new OracleCommand("P_CONS_INGRESOS_SOCIO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_cuen_numero_cuenta", OracleDbType.Decimal)).Value = sCuenNumeroCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_concepto", OracleDbType.Decimal)).Value = sCodigoConcepto;
            myCMD.Parameters.Add(new OracleParameter("Pn_total_transa", OracleDbType.Decimal)).Value = Decimal.TryParse(sTotalTransa, out sDecimal) ? sDecimal : 0;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pv_modulo", OracleDbType.NVarchar2, 200)).Value = sModulo;

            OracleParameter paramterIngresoNeto = myCMD.Parameters.Add("PN_INGRESOS_NETO", OracleDbType.Decimal);
            paramterIngresoNeto.Direction = ParameterDirection.Output;

            OracleParameter paramterMensaje = myCMD.Parameters.Add("Pv_mensaje", OracleDbType.NVarchar2, 5000);
            paramterMensaje.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sIngresoNeto = paramterIngresoNeto.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterIngresoNeto.Value.ToString();

            sMensaje = paramterMensaje.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterMensaje.Value.ToString();

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //***09/010/2018
        //***TRANSACCIONES.aspx
        public DataSet ValidaLugarTransacciones(string sCodigoEmpresa, string sCodigoSocio, string sNumeroCuenta, string sCodigoAgencia,
                                                string sCodigoSucursal, string sModulo, string sCodigoUsuairo, out string sMensaje,
                                                out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("P_VALIDA_LUGAR_TRANSA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("PN_CUEN_NUMERO_CUENTA", OracleDbType.Decimal)).Value = sNumeroCuenta;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_AGENCIA", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("PV_MODULO", OracleDbType.NVarchar2, 200)).Value = sModulo;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuairo;

            OracleParameter paramterMensaje = myCMD.Parameters.Add("Pv_mensaje", OracleDbType.NVarchar2, 5000);
            paramterMensaje.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sMensaje = paramterMensaje.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterMensaje.Value.ToString();

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        public DataSet CargarDatos_ReconciliacionCertificados(string sCodigoUsuario, string sCodigoSucursal, string sFecha_Inicial, string sFecha_Final, out string sError)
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

        //--31/10/2018
        //---CERTIFICADOSPLAZOFIJO.aspx
        public DataSet BandejaExceptionPlazoFijo(string sCodigoEmpresa, string sCodigoUsuario, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CERTIFICADO_DEPOSITO_GEN.P_BANDEJA_EXCEPCION_PF", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            myCMD.Parameters.Add("C_CONS_EXCEPCION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;

        }

        //--31/10/2018
        //---CERTIFICADOSPLAZOFIJO.aspx
        public Boolean GrabarExceptionPF(string sCodigoEmpresa, string sCodigoUsuarioAutoriza, string sPlataforma, DataTable dt,
                                         out string sPV_Error, out string sError)
        {
            sPV_Error = "";
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            Boolean r = true;
            sError = "";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_CERTIFICADO_DEPOSITO_GEN.P_ACTUALIZA_EXCEPCION_PF";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usu_autoriza", OracleDbType.Decimal)).Value = sCodigoUsuarioAutoriza;
                myCMD.Parameters.Add(new OracleParameter("Pv_estado_autoriza", OracleDbType.NVarchar2)).Value = dt.Rows[i]["Pv_estado_autoriza"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_plazo", OracleDbType.Decimal)).Value = dt.Rows[i]["Pn_codigo_plazo"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pv_plataforma", OracleDbType.NVarchar2)).Value = sPlataforma;
                myCMD.Parameters.Add(new OracleParameter("Pv_observac_autoriza", OracleDbType.NVarchar2)).Value = dt.Rows[i]["Pv_observac_autoriza"].ToString();

                OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                if (!r || sPV_Error.Trim().Length != 0 || sError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }

        //--15/11/2018
        //---Transacciones.aspx
        public DataSet VerifcaAsientoContable(string sCodigoUsuario, string sCodigoMoneda, string sCodigoProducto, string sCodigoTransaccion, string sCodigoConcepto, string sCodigoEmpresa,
                                              out string sEligeCuentaContable, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("pk_transacciones.p_verifica_asiento_conta_tn", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccion;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_concepto", OracleDbType.Decimal)).Value = sCodigoConcepto;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            OracleParameter paramterCtaContable = myCMD.Parameters.Add("pv_elige_cta_contable", OracleDbType.NVarchar2, 5000);
            paramterCtaContable.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sEligeCuentaContable = paramterCtaContable.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCtaContable.Value.ToString();
            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;

        }

        //--25/02/2019
        //---CERTIFICADOSPLAZOFIJO.aspx
        public DataSet ListaTipoExcepciones(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CERTIFICADO_DEPOSITO_GEN.P_LISTA_TIPO_EXCEPCION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_TIPO_EXCEPCION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;

        }

        //--25/02/2019
        //---CERTIFICADOSPLAZOFIJO.aspx
        public DataSet ListaTipoPoliza(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CERTIFICADO_DEPOSITO_GEN.P_LISTA_TIPO_POLIZA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("C_TIPO_POLIZA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;

        }

        //--26/02/2019
        //---CERTIFICADOSPLAZOFIJO.aspx
        public DataSet ListaPolizasCanceladas(string sCodigoEmpresa, string sCodigoSocio, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CERTIFICADO_DEPOSITO_GEN.P_LISTA_POLIZAS_CANCELADAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;

            myCMD.Parameters.Add("C_LISTA_CERTIFICADOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;

        }

        //--26/02/2019
        //---CERTIFICADOSPLAZOFIJO.aspx
        public DataSet ListaAsesoresPoliza(string sCodigoEmpresa, string sCodigoSucural, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CERTIFICADO_DEPOSITO_GEN.P_LISTA_ASESORES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucural;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_LISTA_ASESORES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;

        }

        //--26/02/2019
        //---Caja/BandejaPoliza.aspx
        public DataSet ListaPolizas(string sCodigoEmpresa, string sCodigoSucural, string sFecha_Inicial, string sFecha_Final,
                                    out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CERTIFICADO_DEPOSITO_GEN.P_LISTA_POLIZAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucural;
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_ini", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecha_Inicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_fin", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFecha_Final).ToString("dd/MM/yyyy")));

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_NUEVAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_RENOVADAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_INCREMENTO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DECREMENTO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;

        }

        //--26/02/2019
        //---Caja/BandejaPoliza.aspx
        public DataSet PolizasException(string sCodigoEmpresa, string sCodigoSucural, string sCodigoPlazo, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CERTIFICADO_DEPOSITO_GEN.P_POLIZA_EXCEPCION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucural;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_plazo", OracleDbType.Decimal)).Value = sCodigoPlazo;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_POLIZA_EXCEPCION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;

        }

        //--28/02/2019
        //---Caja/PopupPolizasRonovadas.aspx
        public DataSet ListaPolizasRenovadas(string sCodigoEmpresa, string sCodigoPlazo, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CERTIFICADO_DEPOSITO_GEN.P_LISTA_PF_RENOVADOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PLAZO", OracleDbType.Decimal)).Value = sCodigoPlazo;

            myCMD.Parameters.Add("C_CONSULTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;

        }

        //--29/03/2019
        //---Impresiones/rptImprConcep.aspx
        public DataSet ListaTiposFondos(string sCodigoFondo, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_SOCIOS.P_CONSULTA_FONDOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_COD_FONDO", OracleDbType.Decimal)).Value = sCodigoFondo;

            myCMD.Parameters.Add("C_FONDOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;

        }

        //***12/08/2019
        //***Credito/CredExcepcionesCalculoSeguro.aspx
        public DataSet CuatosCreditoMora(string sCodigoEmpresa, string sCodigoMoneda, string sNumeroCredito, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CREDITO.P_CUOTAS_CREDITO_MORA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Numero_credito", OracleDbType.Decimal)).Value = sNumeroCredito;

            myCMD.Parameters.Add("C_CUOTAS_TABLA_VARIABLE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //***12/08/2019
        //***Credito/CredExcepcionesCalculoSeguro.aspx
        public Boolean GrabarExceptionSeguro(string sAccion, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoMoneda, string sNumeroCredito,
                                             string sCodigoUsuario, string sNombreMaquina, DataTable dt,
                                             out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            Boolean r = true;
            sPV_Error = "";
            sError = "";

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_CREDITO.P_GRABA_EXCEPCION_SEGURO";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2)).Value = sAccion;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                myCMD.Parameters.Add(new OracleParameter("Pn_Numero_credito", OracleDbType.Decimal)).Value = sNumeroCredito;
                myCMD.Parameters.Add(new OracleParameter("Pn_ordencal", OracleDbType.Decimal)).Value = dt.Rows[i]["Pn_ordencal"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_dias_mora", OracleDbType.Decimal)).Value = dt.Rows[i]["Pn_dias_mora"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("Pv_terminal", OracleDbType.NVarchar2)).Value = sNombreMaquina;
                myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 500)).Value = dt.Rows[i]["pv_observaciones"].ToString();

                OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                if (!r || sError.Trim().Length != 0 || sPV_Error.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }

        //***13/08/2019
        //***Credito/CredExcepcionesCalculoSeguro.aspx
        public DataSet BusquedaCalculoSeguro(string sTipoBusqueda, string sNumeroCredito, string sFechaInicial, string sFechaFinal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CREDITO.P_LISTA_EXCEPCION_CAL_SEGURO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2, 200)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_credito", OracleDbType.Decimal)).Value = sNumeroCredito;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CUOTAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //***25/10/2019
        //***Credito/CastigoCarteMasvo.aspx
        public DataSet ListaCarteraMasivo(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CASTIGO_CARTERA.P_LISTA_CASTIGO_CARTERA_MASIVO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add("LISTADO_CREDITOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //***25/04/2018
        //*****~/Credito/ModificarTablaAmortizacion.aspx
        public Boolean GuardarCarteraCastigada(string sCodigoEmpresa, DataTable dt, out string sPV_Error, out string sError)
        {
            Boolean r = true;
            sPV_Error = "";
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            sError = "";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_CASTIGO_CARTERA.P_GRABA_CASTIGO_CARTERA_MASIVO";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_NumeroCredito", OracleDbType.Decimal)).Value = dt.Rows[i]["NUMERO_CREDITO"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = dt.Rows[i]["CODIGO_SOCIO"].ToString();
                myCMD.Parameters.Add(new OracleParameter("Pn_CodigoUsuario", OracleDbType.Decimal)).Value = dt.Rows[i]["USUARIO"].ToString();

                OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPV_Error = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

                if (!r || sPV_Error.Trim().Length != 0 || sError.Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }

        //**26/10/2017
        //****Caja/PrecancelacionCertificadoDep.aspx
        public Boolean PagarCreditoTransacciones(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoProducto, string sCoditgoTransaccion,
                                                 string sCuenta, string sCodigoSucursal, string sCodigoUsuario,
                                                 out string sBloqueo, out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_GENERA_MOVIMIENTOS.P_PAGCRE_TRANSAC";

            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoTrx", OracleDbType.Decimal)).Value = sCoditgoTransaccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cuenta", OracleDbType.Decimal)).Value = sCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigoUsuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter paramterBloqueo = myCMD.Parameters.Add("Pv_Bloqueo", OracleDbType.NVarchar2, 200);
            paramterBloqueo.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sBloqueo = paramterBloqueo.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterBloqueo.Value.ToString();
            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();


            if (r && sError.Trim().Length == 0 && sPV_Error.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }


        //**26/10/2017
        //****ASIGNACIONCUENTASNUMEROLIBRETA.aspx
        public Boolean EliminarFirmantes(string sFimanteNumeroID, string sCodigoProducto, string sNumeroCuenta, string sCodigoUsuario,
                                         string sCodigoSucursal, string sCodigoAgencia, string sCodigoTerminal,
                                         out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_ASIGNACION_CUENTAS.P_ELIMINA_FIRMANTE";

            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pv_firm_numero_id", OracleDbType.NVarchar2)).Value = sFimanteNumeroID;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("pn_cuen_numero_cuenta", OracleDbType.Decimal)).Value = sNumeroCuenta;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_terminal", OracleDbType.NVarchar2)).Value = sCodigoTerminal;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();


            if (r && sError.Trim().Length == 0 && sPV_Error.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }

        public Boolean GuardarCastigos(string sCodEmpresa, string sNumCredito, string sCodSocio, string sCodUsuario, out string sPv_Error, out string sError)
        {//ingresosocios.aspx

            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CASTIGO_CARTERA.P_DATOS_CASTIGO", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_NumeroCredito", OracleDbType.Decimal)).Value = sNumCredito;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoUsuario", OracleDbType.Decimal)).Value = sCodUsuario;

            OracleParameter paramter4 = myCMD.Parameters.Add("Pv_CodigoError", OracleDbType.NVarchar2, 5000);
            paramter4.Direction = ParameterDirection.Output;


            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPv_Error = paramter4.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter4.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPv_Error.Trim().Length != 0)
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

        public DataSet CargarP_Certificados_Parametros(string sCodigoMoneda, string sCodigoActFina, string sCodigoEmpresa,
                           string sCodigoProdCert, string sCodigoTipoCli, string sCodigoUsuario, string dCapital,
                           string dDiasPlazo, string sTipoFormaPago, string sPorcentajeImpRenta, string sCodigoSocio, string sClasePoliza, out ArrayList Arr, 
                           out string sPv_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CERTIFICADO_DEPOSITO_GEN.P_CARGA_PARAMETROS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_act_financiera", OracleDbType.Decimal)).Value = sCodigoActFina;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Prod_Certificado", OracleDbType.Decimal)).Value = sCodigoProdCert;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Tipo_cli", OracleDbType.Decimal)).Value = sCodigoTipoCli;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Capital", OracleDbType.Decimal)).Value = dCapital;
            myCMD.Parameters.Add(new OracleParameter("Pn_Diasplazo", OracleDbType.Decimal)).Value = dDiasPlazo;
            myCMD.Parameters.Add(new OracleParameter("Pv_Forma_pago_Interes", OracleDbType.NVarchar2, 100)).Value = sTipoFormaPago;
            myCMD.Parameters.Add(new OracleParameter("Pn_Porcentaje_Imp_Renta", OracleDbType.Decimal)).Value = sPorcentajeImpRenta;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pv_clase_poliza", OracleDbType.NVarchar2)).Value = sClasePoliza;

            myCMD.Parameters.Add("C_PARAMETROS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            OracleParameter paramter0 = myCMD.Parameters.Add("Pn_Permiso_Cambia_Int", OracleDbType.Decimal);
            paramter0.Direction = ParameterDirection.Output;
            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Tiene_Retencion", OracleDbType.NVarchar2, 100);
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = myCMD.Parameters.Add("Pn_Tasa_Interes", OracleDbType.Decimal);
            paramter2.Direction = ParameterDirection.Output;
            OracleParameter paramter3 = myCMD.Parameters.Add("Pn_Interes", OracleDbType.Decimal);
            paramter3.Direction = ParameterDirection.Output;
            OracleParameter paramter4 = myCMD.Parameters.Add("Pn_Interes_Mensual", OracleDbType.Decimal);
            paramter4.Direction = ParameterDirection.Output;
            OracleParameter paramter5 = myCMD.Parameters.Add("Pn_ret_impuestos", OracleDbType.Decimal);
            paramter5.Direction = ParameterDirection.Output;
            OracleParameter paramter6 = myCMD.Parameters.Add("Pn_total", OracleDbType.Decimal);
            paramter6.Direction = ParameterDirection.Output;
            OracleParameter paramter7 = myCMD.Parameters.Add("Pd_fecha_Vencimiento", OracleDbType.Date);
            paramter7.Direction = ParameterDirection.Output;

            OracleParameter paramter8 = myCMD.Parameters.Add("pv_dia_vencimiento", OracleDbType.NVarchar2, 200);
            paramter8.Direction = ParameterDirection.Output;

            OracleParameter paramter9 = myCMD.Parameters.Add("Pn_Cert_Aportacion", OracleDbType.Decimal);
            paramter9.Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);
            Arr = new ArrayList();
            Arr.Add(Convert.ToString(paramter0.Value));
            Arr.Add(Convert.ToString(paramter1.Value));
            Arr.Add(Convert.ToString(paramter2.Value));
            Arr.Add(Convert.ToString(paramter3.Value));
            Arr.Add(Convert.ToString(paramter4.Value));
            Arr.Add(Convert.ToString(paramter5.Value));
            Arr.Add(Convert.ToString(paramter6.Value));
            Arr.Add(Convert.ToString(paramter7.Value));
            Arr.Add(Convert.ToString(paramter8.Value));
            Arr.Add(Convert.ToString(paramter9.Value));

            sPv_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;

        }


        public DataSet CargarP_Certificados_ParamCambiaTasaInt(string sCodigoMoneda, string sCodigoActFina, string sCodigoEmpresa,
                                   string sCodigoProdCert, string sCodigoTipoCli, string sCodigoUsuario, string dCapital,
                                   string dDiasPlazo, string sTipoFormaPago, string sPorcentajeImpRenta, string sTasaInteres, string sCodSocio,
                                   string sClasePoliza, out ArrayList Arr, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CERTIFICADO_DEPOSITO_GEN.P_CARGA_PARAM_CAMBIA_TASA_INT", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_act_financiera", OracleDbType.Decimal)).Value = sCodigoActFina;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Prod_Certificado", OracleDbType.Decimal)).Value = sCodigoProdCert;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Tipo_cli", OracleDbType.Decimal)).Value = sCodigoTipoCli;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Capital", OracleDbType.Decimal)).Value = dCapital;
            myCMD.Parameters.Add(new OracleParameter("Pn_Diasplazo", OracleDbType.Decimal)).Value = dDiasPlazo;
            myCMD.Parameters.Add(new OracleParameter("Pv_Forma_pago_Interes", OracleDbType.NVarchar2, 100)).Value = sTipoFormaPago;
            myCMD.Parameters.Add(new OracleParameter("Pn_Porcentaje_Imp_Renta", OracleDbType.Decimal)).Value = sPorcentajeImpRenta;
            myCMD.Parameters.Add(new OracleParameter("Pv_Tasa_Interes", OracleDbType.Decimal)).Value = sTasaInteres;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_socio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("pv_clase_poliza", OracleDbType.NVarchar2)).Value = sClasePoliza;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Tiene_Retencion", OracleDbType.NVarchar2, 100);
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = myCMD.Parameters.Add("Pn_Interes", OracleDbType.Decimal);
            paramter2.Direction = ParameterDirection.Output;
            OracleParameter paramter3 = myCMD.Parameters.Add("Pn_Interes_Mensual", OracleDbType.Decimal);
            paramter3.Direction = ParameterDirection.Output;
            OracleParameter paramter4 = myCMD.Parameters.Add("Pn_ret_impuestos", OracleDbType.Decimal);
            paramter4.Direction = ParameterDirection.Output;
            OracleParameter paramter5 = myCMD.Parameters.Add("Pn_total", OracleDbType.Decimal);
            paramter5.Direction = ParameterDirection.Output;
            OracleParameter paramter6 = myCMD.Parameters.Add("Pd_fecha_Vencimiento", OracleDbType.Date);
            paramter6.Direction = ParameterDirection.Output;
            OracleParameter paramter7 = myCMD.Parameters.Add("pn_cert_aportacion", OracleDbType.Decimal);
            paramter7.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);
            Arr = new ArrayList();
            Arr.Add(Convert.ToString(paramter1.Value));
            Arr.Add(Convert.ToString(paramter2.Value));
            Arr.Add(Convert.ToString(paramter3.Value));
            Arr.Add(Convert.ToString(paramter4.Value));
            Arr.Add(Convert.ToString(paramter5.Value));
            Arr.Add(Convert.ToString(paramter6.Value));
            Arr.Add(Convert.ToString(paramter7.Value));

            return dt;
        }

        //***01/12/2020
        //***~/TRANSACCIONES.aspx
        public DataSet DatosTransacciones(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoProducto, string sCuenNumeroCuenta, 
                                          string sNumeroTransaccion,string sFechaTransaccion, out string sPv_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.P_OBTIENE_TRANSACCION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_Numero_cuenta", OracleDbType.Decimal)).Value = sCuenNumeroCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pn_NumeroTrx", OracleDbType.Decimal)).Value = sNumeroTransaccion;
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_transa", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaTransaccion).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add("C_TRANSACCION_TN", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter4 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter4.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPv_Error = paramter4.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter4.Value.ToString();

            return dt;
        }

       

        public Boolean CargarDeArchivos(DataTable dt, string sCodigoUsuairo, out string sMensaje, out string sPV_Error, out string sError)
        {
            string sQl = "select max(num_rep) from CAPTA_DATOS_ACRED_GRUPORG";
            OracleCommand myCMD1 = new OracleCommand(sQl, cn);
            myCMD1.CommandType = CommandType.Text;
            DataSet dt1 = DevolverDatasetFunciones(myCMD1, out sError);
            string sNumArc = "";
            if (dt1.Tables[0].Rows.Count > 0)
                if (dt1.Tables[0].Rows[0][0].ToString().Trim().Length != 0)
                    sNumArc = (Convert.ToDecimal(dt1.Tables[0].Rows[0][0].ToString()) + 1).ToString();
                else
                    sNumArc = "1";
            else
                sNumArc = "1";

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            Boolean r = true;
            sMensaje = "";
            sPV_Error = "";
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_CARGA_AUTOMATICA";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("pn_numero_archivo", OracleDbType.Decimal)).Value = sNumArc;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuairo;

                myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N1"].ToString());
                myCMD.Parameters.Add(new OracleParameter("pn_mcli_numero_id", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["N2"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_cuen_numero_cuenta", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N3"].ToString());
                myCMD.Parameters.Add(new OracleParameter("pn_valor", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N4"].ToString());
                myCMD.Parameters.Add(new OracleParameter("pn_concepto", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["N5"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_fecha_pago", OracleDbType.Date)).Value = Convert.ToDateTime(dt.Rows[i]["N6"].ToString());
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N7"].ToString());
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_transaccion", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N8"].ToString());
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_concepto", OracleDbType.Decimal)).Value = Convert.ToDecimal(dt.Rows[i]["N9"].ToString());
                myCMD.Parameters.Add(new OracleParameter("pn_check_permanente", OracleDbType.NVarchar2, 200)).Value = dt.Rows[i]["N10"].ToString();

                OracleParameter paramter1 = myCMD.Parameters.Add("pn_mensaje", OracleDbType.NVarchar2, 200);
                paramter1.Direction = ParameterDirection.Output;

                OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sMensaje = Convert.ToString(paramter1.Value);
                sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

                if (sMensaje.Trim().Length != 0 || sPV_Error.Trim().Length != 0)
                {
                    sMensaje += " en la Fila: " + (i + 1).ToString();
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
            }
            myTrans.Commit();
            cn.Close();
            return r;
        }

        public DataSet CargarP_Archivos(out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_CARGADAPROCESOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add("C_CARGADATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public DataSet CargarP_Archivos(string sCodigo, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_CARGADAPROCESOSDETALLE", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_numero_archivo", OracleDbType.Decimal)).Value = sCodigo;
            myCMD.Parameters.Add("C_CARGADATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        public Boolean GeneraTransacciones(string sCodigoUsuario, string sFechaSistema, string sCodigoEmpresa, string sCodigoSucursal, out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("P_GENERA_TRANSACCIONES_AUTO", cn);
            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoUsuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = 0;
            myCMD.Parameters.Add(new OracleParameter("Pn_FechaGenera", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaSistema).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodSucursalElabora", OracleDbType.Decimal)).Value = sCodigoSucursal;

            OracleParameter paramter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            paramter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPV_Error = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();

            if (!r || sPV_Error.Trim().Length != 0 || sError.Trim().Length != 0)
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

        public Boolean DatosEliminarCarga(string sCodigo, string sCodigoUsuario, out string sPV_Error, out string sMensaje, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_ELIMINARCARGADAPROCESOS", cn);
            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_numero_archivo", OracleDbType.Decimal)).Value = sCodigo;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            OracleParameter paramterMensaje = myCMD.Parameters.Add("pn_mensaje", OracleDbType.NVarchar2, 1000);
            paramterMensaje.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
            sMensaje = paramterMensaje.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterMensaje.Value.ToString();

            if (!r || sPV_Error.Trim().Length != 0 || sError.Trim().Length != 0)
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

        //--23/03/2021
        //--OTRASTRANSACCIONES.aspx
        public Boolean SolicitaReversoOT(string sCodigoEmpresa, string sCodigoTransaccion,string sObservaciones, out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_GENERA_MOVIMIENTOS.P_PARA_REVERSAR_TRANSAC", cn);
            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoTrx", OracleDbType.Decimal)).Value = sCodigoTransaccion;
            myCMD.Parameters.Add(new OracleParameter("Pv_Observacion_Reversa", OracleDbType.NVarchar2, 500)).Value = sObservaciones;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();            

            if (!r || sPV_Error.Trim().Length != 0 || sError.Trim().Length != 0)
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

        //***23/03/2021
        //***~/OTRATRANSACCION.aspx
        public DataSet _DatosReverso(string sCodigoEmpresa,string sNumeroTransaccion, string sCodigoTransaccion, string sCodigoConcepto, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_GENERA_MOVIMIENTOS.P_MUESTRA_CAMPOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_NumeroTrx", OracleDbType.Decimal)).Value = sNumeroTransaccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoTrx", OracleDbType.Decimal)).Value = sCodigoTransaccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoConceptoTrx", OracleDbType.Decimal)).Value = sCodigoConcepto;

            myCMD.Parameters.Add("C_mostrar_campos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //***24/03/2021
        //***Caja/CajaAutorizacionReversos.aspx
        public DataSet _ListaTransaReversos(string sCodigoEmpresa,string sCodigoSucursal, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_GENERA_MOVIMIENTOS.P_LISTADO_PARA_REVERSAR", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            
            myCMD.Parameters.Add("C_TRANSAC_PARA_REVERSAR", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            return dt;
        }

        //--24/03/2021
        //--Caja/CajaAutorizacionReversos.aspx
        public Boolean _AprobacionReverso(string sCodigoEmpresa, string sCodigoTransaccion, string sEstado, string sCodigoUsuario, string sNombreMaquina, out string sPV_Error, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_GENERA_MOVIMIENTOS.P_APROBACION_REVERSO", cn);
            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoEmpresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoTrx", OracleDbType.Decimal)).Value = sCodigoTransaccion;
            myCMD.Parameters.Add(new OracleParameter("Pv_Estado", OracleDbType.NVarchar2)).Value = sEstado;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.NVarchar2)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pv_Maquina", OracleDbType.NVarchar2)).Value = sNombreMaquina;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            if (!r || sPV_Error.Trim().Length != 0 || sError.Trim().Length != 0)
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

        //**22/04/2021
        //****CertificadoSocios.aspx
        public DataSet ListaUsuariosAperturaCaja(string sTipoBusqueda,string sFiltro, string sCodigoSucursal, string sCodigoRol, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.P_LISTA_USUARIOS_TRANSA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pv_filtro", OracleDbType.NVarchar2)).Value = sFiltro;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_rol", OracleDbType.NVarchar2)).Value = sCodigoRol;

            myCMD.Parameters.Add("C_USUARIOS_TRANSA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //**22/04/2021
        //****CertificadoSocios.aspx
        public DataSet ListaTransaccionesUsuario(string sCodigoUsuario, string sCodigoProducto, string sCodigoEmpresa, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.P_OBTIENE_TRANSA_USUARIOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;

            myCMD.Parameters.Add("C_TRANSACCION_TN", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //--23/04/2021
        //--
        public Boolean GuardarReversosTN(string sTipoTransaccion,string sCodigoEmpresa, string sCodigoMoneda, string sCodigoTipoCliente, string sCodigoSucursalTRX,
                                       string sCodigoAgenciaTRX, string sCodigoProductoTN, string sCodigoTransaccionTN, string sCodigoConceptoTN,
                                       string sCuentaBancos, string sNumeroCuenta, string sIdentificacion, string sNumeroComprobante,
                                       string sValorEfectivo, string sValorCheque, string sObservaciones, string sNombreMaquina, string sCodigoUsuarioTRX,
                                       string sCedulaPersonaRealizaTransa, string sNombrePersonaRealizaTransa, string sCuentaContable,
                                       DataTable dtDinero, DataTable dtSeries, string sValorTransaCodDesglose,
                                       out string sDevFechaTN, out string sDevConcepTN, out string sDevNumeTransaccionTN,

                                       //---DATOS TRANSFERENCIA
                                       string sCodigoProductoOrigen, string sCodigoTransaccionOrigen, string sCodigoConceptoOrigen, string sNumeroCuentaOrigen,
                                       string sCodigoProductoDestino, string sCodigoTransaccionDestino, string sCodigoConceptoDestino, string sNumeroCuentaDestino,
                                       string sIdentificacionOrigen, string sIdentificacionDestino, string sNumeroComprobanteTranfer, string sValorTransfer,
                                       out string sOutNumeroTRXORI, out string sOutNUmeroTRXDES,
                                       //--DATOS REVERSO
                                       string sCodigoMovimiento, string sCodigoAgencia, string sCodigoSucursal, string sCodigoUsuario, string sObservacionesRev,
                                       out string sPVError, out string sError)
        {
            Boolean r = false;
            Decimal sDecimal;

            sDevFechaTN = "";
            sDevConcepTN = "";
            sDevNumeTransaccionTN = "";
            sOutNumeroTRXORI = "";
            sOutNUmeroTRXDES = "";

            sPVError = "";
            sError = "";

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            sError = "";
            sPVError = "";

            try
            {
                if (sTipoTransaccion == "D")
                {
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_TRANSACCIONES.P_GRABA_TRANSACCION_TN";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_cliente", OracleDbType.Decimal)).Value = sCodigoTipoCliente;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursalTRX;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgenciaTRX;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProductoTN;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccionTN;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodigoConceptoTN;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Cuenta_Bancos", OracleDbType.NVarchar2)).Value = sCuentaBancos;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_Numero_Cuenta", OracleDbType.Decimal)).Value = sNumeroCuenta;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Identificacion", OracleDbType.NVarchar2)).Value = sIdentificacion;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Comprobante", OracleDbType.NVarchar2)).Value = sNumeroComprobante;
                    myCMD.Parameters.Add(new OracleParameter("Pn_ValorEfectivo", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorEfectivo, out sDecimal) ? sDecimal : 0;
                    myCMD.Parameters.Add(new OracleParameter("Pn_ValorCheque", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorCheque, out sDecimal) ? sDecimal : 0; ;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2)).Value = sObservaciones;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Maquina", OracleDbType.NVarchar2)).Value = sNombreMaquina;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuarioTRX;

                    myCMD.Parameters.Add(new OracleParameter("pv_ced_realiza_transa", OracleDbType.NVarchar2, 200)).Value = sCedulaPersonaRealizaTransa;
                    myCMD.Parameters.Add(new OracleParameter("pv_nom_realiza_transa", OracleDbType.NVarchar2, 200)).Value = sNombrePersonaRealizaTransa;

                    myCMD.Parameters.Add(new OracleParameter("Pv_cuenta_contable", OracleDbType.NVarchar2, 200)).Value = sCuentaContable;

                    OracleParameter paramter0 = myCMD.Parameters.Add("Pv_fecha_transaccion", OracleDbType.NVarchar2, 100);
                    paramter0.Direction = ParameterDirection.Output;

                    OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Consep", OracleDbType.NVarchar2, 200);

                    paramter1.Direction = ParameterDirection.Output;
                    OracleParameter paramter2 = myCMD.Parameters.Add("Pn_NumeroTrx", OracleDbType.Decimal);

                    paramter2.Direction = ParameterDirection.Output;
                    OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);

                    paramter3.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sDevFechaTN = paramter0.Value.ToString();

                    sDevConcepTN = Convert.ToString(paramter1.Value);

                    sDevNumeTransaccionTN = Convert.ToString(paramter2.Value);

                    sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();
                    if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }

                    if (dtDinero != null)
                    {
                        for (int i = 0; i < dtDinero.Rows.Count; i++)
                        {
                            myCMD = new OracleCommand();
                            myCMD.Transaction = myTrans;
                            myCMD.Connection = cn;
                            myCMD.CommandText = "PK_TRANSACCIONES.P_COMPLETA_DESGLOSE_EFECTIVO";
                            myCMD.CommandType = CommandType.StoredProcedure;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Desglose", OracleDbType.Decimal)).Value = dtDinero.Rows[i]["codigo"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("Pn_Cantidad", OracleDbType.Decimal)).Value = dtDinero.Rows[i]["cantidad"].ToString(); ;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_cliente", OracleDbType.Decimal)).Value = sCodigoTipoCliente;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProductoTN;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccionTN;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodigoConceptoTN;
                            myCMD.Parameters.Add(new OracleParameter("Pn_NumeroTrx", OracleDbType.Decimal)).Value = sDevNumeTransaccionTN;

                            paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                            paramter2.Direction = ParameterDirection.Output;

                            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                            if (!r || sPVError.Trim().Length != 0)
                            {
                                myTrans.Rollback();
                                cn.Close();
                                return r;
                            }
                        }
                    }

                    if (dtSeries != null)
                    {
                        for (int i = 0; i < dtSeries.Rows.Count; i++)
                        {
                            myCMD = new OracleCommand();
                            myCMD.Transaction = myTrans;
                            myCMD.Connection = cn;
                            myCMD.CommandText = "PK_TRANSACCIONES.P_GRABA_SERIES_BILLETES";
                            myCMD.CommandType = CommandType.StoredProcedure;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Desglose", OracleDbType.Decimal)).Value = dtSeries.Rows[i]["Pn_codigo_Desglose"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProductoTN;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccionTN;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodigoConceptoTN;
                            myCMD.Parameters.Add(new OracleParameter("Pn_NumeroTrx", OracleDbType.Decimal)).Value = sDevNumeTransaccionTN;
                            myCMD.Parameters.Add(new OracleParameter("pv_serie_billete", OracleDbType.NVarchar2, 200)).Value = dtSeries.Rows[i]["pv_serie_billete"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("Pn_val_transa_cod_desg", OracleDbType.Decimal)).Value = sValorTransaCodDesglose;

                            paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                            paramter2.Direction = ParameterDirection.Output;

                            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                            if (!r || sPVError.Trim().Length != 0)
                            {
                                myTrans.Rollback();
                                cn.Close();
                                return r;
                            }
                        }
                    }
                }

                if (sTipoTransaccion == "T")
                {
                    //************REVERSO TRANSFERENCIAS******
                    myCMD = new OracleCommand();
                    myCMD.Transaction = myTrans;
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_TRANSACCIONES.P_GUARDA_REV_TRANS_INTERNAS";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_cliente", OracleDbType.Decimal)).Value = sCodigoTipoCliente;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursalTRX;
                    myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgenciaTRX;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto_Origen", OracleDbType.Decimal)).Value = sCodigoProductoOrigen;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion_Origen", OracleDbType.Decimal)).Value = sCodigoTransaccionOrigen;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto_Origen", OracleDbType.Decimal)).Value = sCodigoConceptoOrigen;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_Numero_Cuenta_Origen", OracleDbType.Decimal)).Value = sNumeroCuentaOrigen;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto_Dest", OracleDbType.Decimal)).Value = sCodigoProductoDestino;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion_Dest", OracleDbType.Decimal)).Value = sCodigoTransaccionDestino;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto_Dest", OracleDbType.Decimal)).Value = sCodigoConceptoDestino;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_Numero_Cuenta_Dest", OracleDbType.Decimal)).Value = sNumeroCuentaDestino;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Identificacion_Origen", OracleDbType.NVarchar2, 200)).Value = sIdentificacionOrigen;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Identificacion_dest", OracleDbType.NVarchar2, 200)).Value = sIdentificacionDestino;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Comprobante", OracleDbType.NVarchar2, 1000)).Value = sNumeroComprobanteTranfer;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Valor_Transferido", OracleDbType.Decimal)).Value = sValorTransfer;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2, 1000)).Value = sObservacionesRev;
                    myCMD.Parameters.Add(new OracleParameter("Pv_Host", OracleDbType.NVarchar2, 200)).Value = sNombreMaquina;
                    myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuarioTRX;

                    OracleParameter paramterNumeroTRXORI = myCMD.Parameters.Add("Pn_NumeroTrx_Origen", OracleDbType.Decimal);
                    paramterNumeroTRXORI.Direction = ParameterDirection.Output;

                    OracleParameter paramterNumeroTRXDES = myCMD.Parameters.Add("Pn_NumeroTrx_Destino", OracleDbType.Decimal);
                    paramterNumeroTRXDES.Direction = ParameterDirection.Output;

                    OracleParameter paramterErrorTRXTRANS = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                    paramterErrorTRXTRANS.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sOutNumeroTRXORI = paramterNumeroTRXORI.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterNumeroTRXORI.Value.ToString();
                    sOutNUmeroTRXDES = paramterNumeroTRXDES.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterNumeroTRXDES.Value.ToString();
                    sPVError = paramterErrorTRXTRANS.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorTRXTRANS.Value.ToString();
                    if (!r || sError.Length != 0 || sPVError.Length != 0)
                    {
                        myTrans.Rollback();
                        cn.Close();
                        return r;
                    }

                    sDevNumeTransaccionTN = sOutNumeroTRXORI;
                }

                //************GUARDAR DATOS TRANSACCIONES REVERSO******
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_TRANSACCIONES.P_GUARDA_TRANSA_REVERSOS";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_codigo_movimiento", OracleDbType.Decimal)).Value = sCodigoMovimiento;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_movi_rev", OracleDbType.Decimal)).Value = sDevNumeTransaccionTN;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_movi_rev_des", OracleDbType.Decimal)).Value = sOutNUmeroTRXDES.Length == 0 ? "0" : sOutNUmeroTRXDES;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2, 200)).Value = sNombreMaquina;
                myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 1000)).Value = sObservacionesRev;

                OracleParameter paramterErrorTransa = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramterErrorTransa.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterErrorTransa.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterErrorTransa.Value.ToString();
                if (!r || sError.Length != 0 || sPVError.Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                myTrans.Commit();
                cn.Close();
                return r;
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea;

                myTrans.Rollback();
                cn.Close();
                return r;
            }
        }

        //**24/05/2021
        //****Caja/CajaRegistroBilletes.aspx
        public DataSet ListaTipoServicio(string sCodigoTabla, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.P_TIPO_SERVICIO_REG_BILLETES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_tabla", OracleDbType.Decimal)).Value = sCodigoTabla;
            
            myCMD.Parameters.Add("C_TIPO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //--24/05/2021
        //--Caja/CajaRegistroBilletes.aspx
        public Boolean GuardarRegistroBilletes(string sAccion, string sCodigoServicio, string sTipoIndetificacion,
                                               string sNumeroIdentificacion, string sNombreCliente, string sApellidosCliente, string sDenominacion50, string sDenominacion100,
                                               string sMonToTal, string sObservaciones, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigoUsuario,
                                               string sNombreMaquina, DataTable dtDinero,out string sOUTSecuencia,
                                               out string sPVError, out string sError)
        {
            Boolean r = false;

            sOUTSecuencia = "";
            sPVError = "";
            sError = "";

            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            sError = "";
            sPVError = "";

            try
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_TRANSACCIONES.P_GUARDA_BILLETES_CAB";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2)).Value = sAccion;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_servicio", OracleDbType.Decimal)).Value = sCodigoServicio;
                myCMD.Parameters.Add(new OracleParameter("pv_tipo_identificacion", OracleDbType.NVarchar2)).Value = sTipoIndetificacion;
                myCMD.Parameters.Add(new OracleParameter("pv_numero_identificacion", OracleDbType.NVarchar2)).Value = sNumeroIdentificacion;
                myCMD.Parameters.Add(new OracleParameter("pv_nombre_cliente", OracleDbType.NVarchar2)).Value = sNombreCliente;
                myCMD.Parameters.Add(new OracleParameter("pv_apellidos_cliente", OracleDbType.NVarchar2)).Value = sApellidosCliente;
                myCMD.Parameters.Add(new OracleParameter("pn_denominacion_50", OracleDbType.Decimal)).Value = sDenominacion50;
                myCMD.Parameters.Add(new OracleParameter("pn_denominacion_100", OracleDbType.Decimal)).Value = sDenominacion100;
                myCMD.Parameters.Add(new OracleParameter("pn_monto_total", OracleDbType.Decimal)).Value = sMonToTal;
                myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 1000)).Value = sObservaciones;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2)).Value = sNombreMaquina;

                OracleParameter paramterSecuencia = myCMD.Parameters.Add("pn_secuencia", OracleDbType.Decimal);
                paramterSecuencia.Direction = ParameterDirection.Output;

                OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sOUTSecuencia = paramterSecuencia.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterSecuencia.Value.ToString();
                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                if (dtDinero != null)
                {
                    for (int i = 0; i < dtDinero.Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_TRANSACCIONES.P_GUARDA_BILLETES_DET";
                        myCMD.CommandType = CommandType.StoredProcedure;

                        myCMD.Parameters.Add(new OracleParameter("pn_secuencia", OracleDbType.Decimal)).Value = sOUTSecuencia;
                        myCMD.Parameters.Add(new OracleParameter("pn_codigo_desglose", OracleDbType.Decimal)).Value = dtDinero.Rows[i]["CODIGO_DESGLOSE"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_numero_serie_billetes", OracleDbType.NVarchar2)).Value = dtDinero.Rows[i]["NUMERO_SERIE_BILLETES"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pn_valor", OracleDbType.Decimal)).Value = dtDinero.Rows[i]["VALOR"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("pv_denominacion", OracleDbType.NVarchar2)).Value = dtDinero.Rows[i]["DENOMINACION"].ToString();
                                         
                        paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                        paramterError.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                        if (!r || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                }

                myTrans.Commit();
                cn.Close();
                return r;
            }
            catch (Exception ex)
            {
                r = false;
                StackTrace st = new StackTrace(ex, true);
                StackFrame frame = st.GetFrame(st.FrameCount - 1);

                string fileName = frame.GetFileName();
                string nombreMetodo = frame.GetMethod().DeclaringType.Name;
                int linea = frame.GetFileLineNumber();
                int columna = frame.GetFileColumnNumber();
                int codigo = frame.GetHashCode();

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea;

                myTrans.Rollback();
                cn.Close();
                return r;
            }
        }


        //**24/05/2021
        //****Caja/CajaRegistroBilletes.aspx
        public DataSet BusquedaRegBilletes(string sTipoBusqueda, string sSecuenccia, string sFechaInicial, string sFechaFinal, string sCodigoUsuario, 
                                           string sCodigoSucursal, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.P_BUSCA_REGISTRO_BILLETES", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pn_secuencia", OracleDbType.Decimal)).Value = sSecuenccia;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_ini", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_fin", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;

            myCMD.Parameters.Add("C_CABECERA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DETALLE", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        //---06/03/2019
        //---~/AsignacionCuentasNumeroLibreta.aspx
        public Boolean GrabarCuentasAPPWEB(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoActFinanciera,
                                           string sCodigoTipoCliente, string sCodigoProducto, string sNumCuenta, string sCodigoID,
                                           string sIDFirmanteNuevo, string sIDFirmanteAnterior, string sApellidoMat, string sApellidoPat,
                                           string sNombres, string sDireccion, string sCallePrincipal, string sCalleSecundaria,
                                           string sSector, string sNumeroCasa, string sTelefonos, string sFirmaPrincipal,
                                           string sSexo, string sCodigoUsuario, string sTerminal, string sEsSocio,
                                           string sCodigoSocio, string sEmail, string sCodigoSocioTitular, string sEjecutar,
                                           string sTipoUsuario, string sUsuarioWeb, string sClaveWeb, string sCodigoSucursal, string sCodigoAgencia, string sEstado,
                                           out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_ASIGNACION_CUENTAS.P_GUARDA_CUENTAS_APP_WEB";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cod_Act_Finan", OracleDbType.Decimal)).Value = sCodigoActFinanciera;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Tipo_Cli", OracleDbType.Decimal)).Value = sCodigoTipoCliente;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_CuenNumeroCuenta", OracleDbType.Decimal)).Value = sNumCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pv_iden_codigo", OracleDbType.NVarchar2, 200)).Value = sCodigoID;
            myCMD.Parameters.Add(new OracleParameter("Pv_firm_numero_id_nue", OracleDbType.NVarchar2, 200)).Value = sIDFirmanteNuevo;
            myCMD.Parameters.Add(new OracleParameter("Pv_firm_numero_id_ant", OracleDbType.NVarchar2, 200)).Value = sIDFirmanteAnterior;
            myCMD.Parameters.Add(new OracleParameter("Pv_firm_apellido_mat", OracleDbType.NVarchar2, 200)).Value = sApellidoMat;
            myCMD.Parameters.Add(new OracleParameter("Pv_firm_apellido_pat", OracleDbType.NVarchar2, 200)).Value = sApellidoPat;
            myCMD.Parameters.Add(new OracleParameter("Pv_firm_nombres", OracleDbType.NVarchar2, 200)).Value = sNombres;
            myCMD.Parameters.Add(new OracleParameter("Pv_firm_lugar_dir", OracleDbType.NVarchar2, 200)).Value = sDireccion;
            myCMD.Parameters.Add(new OracleParameter("Pv_firm_calle_prin", OracleDbType.NVarchar2, 200)).Value = sCallePrincipal;
            myCMD.Parameters.Add(new OracleParameter("Pv_firm_calle_secu", OracleDbType.NVarchar2, 200)).Value = sCalleSecundaria;
            myCMD.Parameters.Add(new OracleParameter("Pv_firm_sector", OracleDbType.NVarchar2, 200)).Value = sSector;
            myCMD.Parameters.Add(new OracleParameter("Pv_firm_numerocasa", OracleDbType.NVarchar2, 200)).Value = sNumeroCasa;
            myCMD.Parameters.Add(new OracleParameter("Pv_firm_telefonos", OracleDbType.NVarchar2, 200)).Value = sTelefonos;
            myCMD.Parameters.Add(new OracleParameter("Pn_firm_principal", OracleDbType.Decimal)).Value = sFirmaPrincipal;
            myCMD.Parameters.Add(new OracleParameter("Pv_firm_sexo", OracleDbType.NVarchar2, 200)).Value = sSexo;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_terminal", OracleDbType.NVarchar2, 200)).Value = sTerminal;
            myCMD.Parameters.Add(new OracleParameter("pv_es_socio", OracleDbType.NVarchar2, 10)).Value = sEsSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pv_e_mail", OracleDbType.NVarchar2, 200)).Value = sEmail;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio_titular", OracleDbType.Decimal)).Value = sCodigoSocioTitular;
            myCMD.Parameters.Add(new OracleParameter("Pv_Ejecutar", OracleDbType.NVarchar2, 200)).Value = sEjecutar;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_usuario", OracleDbType.NVarchar2, 200)).Value = sTipoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_usuario", OracleDbType.NVarchar2, 200)).Value = sUsuarioWeb;
            myCMD.Parameters.Add(new OracleParameter("pv_clave", OracleDbType.NVarchar2, 200)).Value = sClaveWeb;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2)).Value = sEstado;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            if (r && sPVError.Trim().Length == 0)
            {
                myTrans.Commit();
            }
            else
            {
                myTrans.Rollback();
            }

            cn.Close();
            return r;
        }

        public DataSet sGeneraClaveUsuario(string sCodigoSocio, out string sUsuarioWeb, out string sClaveWeb, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SERVICIOS_WEB.P_GENERA_USUARIO_CLAVE", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodigoSocio;

            OracleParameter paramterUsuario = myCMD.Parameters.Add("PV_USUARIO", OracleDbType.NVarchar2, 2000);
            paramterUsuario.Direction = ParameterDirection.Output;

            OracleParameter paramterClave = myCMD.Parameters.Add("PV_CLAVE", OracleDbType.NVarchar2, 2000);
            paramterClave.Direction = ParameterDirection.Output;

            DataSet d = DevolverDataSet(myCMD, out sError);

            sUsuarioWeb = paramterUsuario.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterUsuario.Value.ToString();
            sClaveWeb = paramterClave.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterClave.Value.ToString();

            return d;
        }

        //---06/03/2019
        //---~/AsignacionCuentasNumeroLibreta.aspx
        public DataSet ListaCuentasAPPWEB(string sCodigoNumeroCuenta, string sCodigoProducto, string sCodigoCodigoMoneda,
                                          string sCodigoTipoCliente, string sCodigoEmpresa, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ASIGNACION_CUENTAS.P_LISTA_CUENTAS_APP_WEB", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_CuenNumeroCuenta", OracleDbType.Decimal)).Value = sCodigoNumeroCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_cliente", OracleDbType.Decimal)).Value = sCodigoTipoCliente;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add("C_FIRMANTES", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        //--18/06/2021--
        //--Credito/CredAdministradorUsuariosBandeja.aspx
        public DataSet _ListaUsuariosBandejas(string sCodigoEmpresa,string sCodigoUsuario, string sOpcion, string sUsuarioBandejaActual, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SOLICITUD_CREDITO.P_ADMIN_BANDEJA_REVISION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pv_opcion", OracleDbType.NVarchar2)).Value = sOpcion;
            myCMD.Parameters.Add(new OracleParameter("Pn_usuario_band_actual", OracleDbType.Decimal)).Value = sUsuarioBandejaActual;

            myCMD.Parameters.Add("C_USUARIOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            return dt;
        }

        //--18/06/2021--
        //--Credito/CredAdministradorUsuariosBandeja.aspx
        public Boolean _GrabarAsignacion(string sCodigoEmpresa, string sCodigoUsuario, string sOpcion, string sUsuarioBandejaActual, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_SOLICITUD_CREDITO.P_ADMIN_BANDEJA_REVISION";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pv_opcion", OracleDbType.NVarchar2)).Value = sOpcion;
            myCMD.Parameters.Add(new OracleParameter("Pn_usuario_band_actual", OracleDbType.Decimal)).Value = sUsuarioBandejaActual;

            myCMD.Parameters.Add("C_USUARIOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            if (r && sPVError.Trim().Length == 0)
            {
                myTrans.Commit();
            }
            else
            {
                myTrans.Rollback();
            }

            cn.Close();
            return r;
        }

        //***27/07/2021
        //**********************Mantenimiento/CertificadoSocios.aspx
        public Boolean GrabarNDCertificacion(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoTipoCliente, string sCodigoSucursal,
                                                string sCodigoAgencia, string sCodigoProducto, string sCodigoTransaccion, string sCodigoConcepto,
                                                string sCuentaBancos, string sNumeroCuenta, string sIdentificacion, string sNumeroComprobante,
                                                string sValorEfectivo, string sValorCheque, string sObservaciones, string sMaquina, string sCodigoUsuario,
                                                DataTable dtDinero, DataTable dtCheques,string sCedulaPersonaRealizaTransa, string sNombrePersonaRealizaTransa, 
                                                string sValorTransaCodDesglose,DataTable dtSeries, out string sDevNumeTransaccion, 
                                                out string sPVError, out string sDevFecha, out string sDevConcep, out string sError)
        {
            string sCuentaContable = "";
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_TRANSACCIONES.P_GRABA_TRANSACCION_TN";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_cliente", OracleDbType.Decimal)).Value = sCodigoTipoCliente;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccion;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodigoConcepto;
            myCMD.Parameters.Add(new OracleParameter("Pv_Cuenta_Bancos", OracleDbType.NVarchar2)).Value = sCuentaBancos;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_Numero_Cuenta", OracleDbType.Decimal)).Value = sNumeroCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pv_Identificacion", OracleDbType.NVarchar2)).Value = sIdentificacion;
            myCMD.Parameters.Add(new OracleParameter("Pv_Numero_Comprobante", OracleDbType.NVarchar2)).Value = sNumeroComprobante;
            myCMD.Parameters.Add(new OracleParameter("Pn_ValorEfectivo", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorEfectivo, out sDecimal) ? sDecimal : 0;
            myCMD.Parameters.Add(new OracleParameter("Pn_ValorCheque", OracleDbType.Decimal)).Value = Decimal.TryParse(sValorCheque, out sDecimal) ? sDecimal : 0; ;
            myCMD.Parameters.Add(new OracleParameter("Pv_Observaciones", OracleDbType.NVarchar2)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("Pv_Maquina", OracleDbType.NVarchar2)).Value = sMaquina;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;

            myCMD.Parameters.Add(new OracleParameter("pv_ced_realiza_transa", OracleDbType.NVarchar2, 200)).Value = sCedulaPersonaRealizaTransa;
            myCMD.Parameters.Add(new OracleParameter("pv_nom_realiza_transa", OracleDbType.NVarchar2, 200)).Value = sNombrePersonaRealizaTransa;

            myCMD.Parameters.Add(new OracleParameter("Pv_cuenta_contable", OracleDbType.NVarchar2, 200)).Value = sCuentaContable;

            OracleParameter paramter0 = myCMD.Parameters.Add("Pv_fecha_transaccion", OracleDbType.NVarchar2, 100);
            paramter0.Direction = ParameterDirection.Output;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Consep", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            OracleParameter paramter2 = myCMD.Parameters.Add("Pn_NumeroTrx", OracleDbType.Decimal);
            paramter2.Direction = ParameterDirection.Output;

            OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            paramter3.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sDevFecha = Convert.ToString(paramter0.Value);
            sDevConcep = Convert.ToString(paramter1.Value);
            sDevNumeTransaccion = Convert.ToString(paramter2.Value);

            sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();
            if (r && sPVError.Trim().Length == 0)
            {
                if (dtDinero != null)
                    for (int i = 0; i < dtDinero.Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_TRANSACCIONES.P_COMPLETA_DESGLOSE_EFECTIVO";
                        myCMD.CommandType = CommandType.StoredProcedure;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                        myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Desglose", OracleDbType.Decimal)).Value = dtDinero.Rows[i]["codigo"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_Cantidad", OracleDbType.Decimal)).Value = dtDinero.Rows[i]["cantidad"].ToString(); ;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_cliente", OracleDbType.Decimal)).Value = sCodigoTipoCliente;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccion;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodigoConcepto;
                        myCMD.Parameters.Add(new OracleParameter("Pn_NumeroTrx", OracleDbType.Decimal)).Value = sDevNumeTransaccion;
                        paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter2.Direction = ParameterDirection.Output;
                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                        if (!r || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }

                if (dtSeries != null)
                {
                    for (int i = 0; i < dtSeries.Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_TRANSACCIONES.P_GRABA_SERIES_BILLETES";
                        myCMD.CommandType = CommandType.StoredProcedure;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
                        myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Desglose", OracleDbType.Decimal)).Value = dtSeries.Rows[i]["Pn_codigo_Desglose"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Transaccion", OracleDbType.Decimal)).Value = sCodigoTransaccion;
                        myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Concepto", OracleDbType.Decimal)).Value = sCodigoConcepto;
                        myCMD.Parameters.Add(new OracleParameter("Pn_NumeroTrx", OracleDbType.Decimal)).Value = sDevNumeTransaccion;
                        myCMD.Parameters.Add(new OracleParameter("pv_serie_billete", OracleDbType.NVarchar2, 200)).Value = dtSeries.Rows[i]["pv_serie_billete"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("Pn_val_transa_cod_desg", OracleDbType.Decimal)).Value = sValorTransaCodDesglose;

                        paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
                        paramter2.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                        if (!r || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                }

                myTrans.Commit();
            }
            else
            {
                myTrans.Rollback();
            }
            cn.Close();
            return r;
        }

        //**23/09/2021
        //****CertificadoSocios.aspx
        public DataSet DatosCertificadosImpresos(string sCodigoSocio, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CERTIFICACIONES.P_OBTIENE_DATOS_REIMPRESION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_SOCIO", OracleDbType.Decimal)).Value = sCodigoSocio;

            myCMD.Parameters.Add("C_DATOS_CERTIFICADO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }

        
        //**23/12/2021
        //****.aspx //ControlEspecie.aspx
        public DataSet ListaEspecieMonetaria(string sCodigoUsuario, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.P_LISTA_ESPECIE_MONETARIA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_UUSUARIO", OracleDbType.Decimal)).Value = sCodigoUsuario;

            OracleParameter parameter1 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;


            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            return dt;
        }


        public Boolean GuardarEliminarEspecie(string sAccion, string sTipo, string sSerie, string sDenominacion, string sObservaciones, string sCodEmpresa,
                                                     string sCodigoAgencia, string sCodigoSucursal, string sCodigoUsuarioSession, string sCodigoCargo, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.P_GUARDA_ESPECIE_MONETARIA", cn);
            myCMD.Transaction = myTrans;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2, 200)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo", OracleDbType.NVarchar2, 200)).Value = sTipo;
            myCMD.Parameters.Add(new OracleParameter("pv_serie", OracleDbType.NVarchar2, 200)).Value = sSerie;
            myCMD.Parameters.Add(new OracleParameter("pn_denominacion", OracleDbType.Decimal)).Value = sDenominacion;
            myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 200)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuarioSession;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_cargo", OracleDbType.NVarchar2)).Value = sCodigoCargo;
            //
            OracleParameter parameter2 = myCMD.Parameters.Add("PV_ERROR", OracleDbType.NVarchar2, 5000);
            parameter2.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sPVError = parameter2.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter2.Value.ToString();

            if (!r || sError.Trim().Length != 0 || sPVError.Length != 0)
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }
            else
            {
                myTrans.Commit();
                cn.Close();
                return r;
            }
        }

        public Boolean GrabarAsignarCuentas(string sCodigoEmpresa, string sCodigoMoneda, string sCodigoActFinanciera,
                                    string sCodigoTipoCliente, string sCodigoProducto, string sCodigoSocio, string sNumCuenta,
                                    string sSinonimo, string sIdentificacion, string sBeneficiario, string sTipoFirma,
                                    string sCodigoUsuario, string sHost, string sEjecutar, string sTipoCuenta, string sCodMenorEdad, string sCodAgencia,
                                    string sObservaciones, string sCanal, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_ASIGNACION_CUENTAS.P_ASIGNA_CUENTA";
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cod_Act_Finan", OracleDbType.Decimal)).Value = sCodigoActFinanciera;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Tipo_Cli", OracleDbType.Decimal)).Value = sCodigoTipoCliente;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_CodigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_CuenNumeroCuenta", OracleDbType.Decimal)).Value = sNumCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pv_SinonimoCuen", OracleDbType.NVarchar2, 200)).Value = sSinonimo;
            myCMD.Parameters.Add(new OracleParameter("Pv_IdentificaCuen", OracleDbType.NVarchar2, 200)).Value = sIdentificacion;
            myCMD.Parameters.Add(new OracleParameter("Pv_BeneficiarioCuen", OracleDbType.NVarchar2, 200)).Value = sBeneficiario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tipo_firm_codigo", OracleDbType.Decimal)).Value = sTipoFirma;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pv_Host", OracleDbType.NVarchar2, 200)).Value = sHost;
            myCMD.Parameters.Add(new OracleParameter("Pv_Ejecutar", OracleDbType.NVarchar2, 200)).Value = sEjecutar;
            myCMD.Parameters.Add(new OracleParameter("Pv_Tipo_cuenta", OracleDbType.NVarchar2, 2)).Value = sTipoCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pv_Cod_menor_edad", OracleDbType.Decimal)).Value = sCodMenorEdad;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodAgencia;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("pv_canal", OracleDbType.NVarchar2)).Value = sCanal;
            

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            
            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            if (r && sPVError.Trim().Length == 0)
            {
                myTrans.Commit();
            }
            else
            {
                myTrans.Rollback();
            }
            cn.Close();
            return r;
        }

        public ArrayList CargarCambio_Retencion(string sCodigoActFina, string sCodigoEmpresa, string sCodigoProdCert,
                                    string sCodigoTipoCli, string dCapital, string dDiasPlazo, string dTasaInt, string sTieneRetencion,
                                    string sTipoFormaPago, string sPorcentajeImpRenta,string sCodigoSocio, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CERTIFICADO_DEPOSITO_GEN.P_CAMBIA_RETENCION", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_act_financiera", OracleDbType.Decimal)).Value = sCodigoActFina;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Prod_Certificado", OracleDbType.Decimal)).Value = sCodigoProdCert;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Tipo_cli", OracleDbType.Decimal)).Value = sCodigoTipoCli;
            myCMD.Parameters.Add(new OracleParameter("Pn_Capital", OracleDbType.Decimal)).Value = dCapital;
            myCMD.Parameters.Add(new OracleParameter("Pn_Diasplazo", OracleDbType.Decimal)).Value = dDiasPlazo;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tasa_Interes", OracleDbType.Decimal)).Value = dTasaInt;
            myCMD.Parameters.Add(new OracleParameter("Pv_Tiene_Retencion", OracleDbType.NVarchar2, 100)).Value = sTieneRetencion;
            myCMD.Parameters.Add(new OracleParameter("Pv_Forma_pago_Interes", OracleDbType.NVarchar2, 100)).Value = sTipoFormaPago;
            myCMD.Parameters.Add(new OracleParameter("Pn_Porcentaje_Imp_Renta", OracleDbType.Decimal)).Value = sPorcentajeImpRenta;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;

            OracleParameter paramter0 = myCMD.Parameters.Add("Pn_Interes", OracleDbType.Decimal);
            paramter0.Direction = ParameterDirection.Output;
            OracleParameter paramter1 = myCMD.Parameters.Add("Pn_Interes_Mensual", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.Output;
            OracleParameter paramter2 = myCMD.Parameters.Add("Pn_ret_impuestos", OracleDbType.Decimal);
            paramter2.Direction = ParameterDirection.Output;
            OracleParameter paramter3 = myCMD.Parameters.Add("Pn_total", OracleDbType.Decimal);
            paramter3.Direction = ParameterDirection.Output;
            DataSet dt = DevolverDataSet(myCMD, out sError);
            ArrayList Arr = new ArrayList();
            Arr.Add(Convert.ToString(paramter0.Value));
            Arr.Add(Convert.ToString(paramter1.Value));
            Arr.Add(Convert.ToString(paramter2.Value));
            Arr.Add(Convert.ToString(paramter3.Value));
            return Arr;
        }

        //--28/01/2022
        //---
        public Boolean GrabarDPFDesmaterializadoTEMP(string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigoMoneda,
                                                    string sCodigoActFinan, string sCodigoProductoCert, string sCodigoTipoCliente, string sCodigoSocio,
                                                    string sCodigoProducto, string sNumCuenta, string sCodigoUsuario, string sCapital, string sDiasPlazo,
                                                    string sTazaInt, string sTasaInteresParametro, string sTieneRet, string sRenovacion, string sFormaPago,
                                                    string sHost, string sUsuario_asesor, string sPorcentajeImpRenta, string sCodigoException,
                                                    string sObservacionesException, string sTipoPoliza, string sPolizaRenovada, DataTable dtBen, DataTable dtPolizas,
                                                    string sCodigoPlazoInput, string sNumeroCertificadoInput, string stipoBeneficiario, string sClasePoliza,
                                                    out string sDevCodigoPlazo, out string sDevNumCert, out string sPVError, out string sError)
        {
            Decimal sDecimal;
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_CERTIFICADO_DEPOSITO_GEN.P_GRABAR_DPF_TEMP_DESM";
            myCMD.CommandType = CommandType.StoredProcedure;
           
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_act_financiera", OracleDbType.Decimal)).Value = sCodigoActFinan;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Prod_Certificado", OracleDbType.Decimal)).Value = sCodigoProductoCert;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Tipo_cli", OracleDbType.Decimal)).Value = sCodigoTipoCliente;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_numero_Cuenta", OracleDbType.Decimal)).Value = sNumCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("Pn_Capital", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCapital, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("Pn_Diasplazo", OracleDbType.Decimal)).Value = sDiasPlazo;
            myCMD.Parameters.Add(new OracleParameter("Pn_Tasa_Interes", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sTazaInt, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("Pn_tasa_int_parametro", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sTasaInteresParametro, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("Pv_Tiene_Retencion", OracleDbType.NVarchar2, 100)).Value = sTieneRet;
            myCMD.Parameters.Add(new OracleParameter("Pv_renovacion", OracleDbType.NVarchar2, 100)).Value = sRenovacion;
            myCMD.Parameters.Add(new OracleParameter("Pv_Forma_pago_Interes", OracleDbType.NVarchar2, 100)).Value = sFormaPago;
            myCMD.Parameters.Add(new OracleParameter("Pv_Host", OracleDbType.NVarchar2, 100)).Value = sHost;
            myCMD.Parameters.Add(new OracleParameter("pn_usuario_asesor", OracleDbType.Decimal)).Value = sUsuario_asesor;
            myCMD.Parameters.Add(new OracleParameter("Pn_Porcentaje_Imp_Renta", OracleDbType.Decimal)).Value = sPorcentajeImpRenta;
            myCMD.Parameters.Add(new OracleParameter("Pv_tipo_beneficiario", OracleDbType.Decimal)).Value = stipoBeneficiario;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_excepcion", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sCodigoException, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("Pv_observaciones_excepcion", OracleDbType.NVarchar2)).Value = sObservacionesException;
            myCMD.Parameters.Add(new OracleParameter("Pn_tipo_poliza", OracleDbType.Decimal)).Value = sTipoPoliza;
            myCMD.Parameters.Add(new OracleParameter("pn_poliza_renovada", OracleDbType.Decimal)).Value = new OracleDecimal(Decimal.TryParse(sPolizaRenovada, out sDecimal) ? sDecimal : 0);
            myCMD.Parameters.Add(new OracleParameter("pv_clase_poliza", OracleDbType.NVarchar2)).Value = sClasePoliza;

            OracleParameter paramter1 = myCMD.Parameters.Add("Pn_Codigo_Plazo", OracleDbType.Decimal);
            paramter1.Direction = ParameterDirection.InputOutput;
            paramter1.Value = new OracleDecimal(Decimal.TryParse(sCodigoPlazoInput, out sDecimal) ? sDecimal : 0);

            OracleParameter paramter2 = myCMD.Parameters.Add("Pn_numero_certificado", OracleDbType.Decimal);
            paramter2.Direction = ParameterDirection.InputOutput;
            paramter2.Value = new OracleDecimal(Decimal.TryParse(sNumeroCertificadoInput, out sDecimal) ? sDecimal : 0);

            OracleParameter paramter3 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 2000);
            paramter3.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sDevCodigoPlazo = Convert.ToString(paramter1.Value);

            sDevNumCert = Convert.ToString(paramter2.Value);
            sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();
            if (r && sPVError.Trim().Length == 0)
            {
                if (dtBen != null)
                    for (int i = 0; i < dtBen.Rows.Count; i++)
                    {
                        if (dtBen.Rows[i]["nombres"].ToString().Trim().Length == 0 && dtBen.Rows[i]["cedula"].ToString().Trim().Length == 0 &&
                                    dtBen.Rows[i]["parentesco"].ToString().Trim().Length == 0 &&
                                    dtBen.Rows[i]["cod_parentesco"].ToString().Trim().Length == 0)
                        { }
                        else
                        {
                            myCMD = new OracleCommand();
                            myCMD.Transaction = myTrans;
                            myCMD.Connection = cn;
                            myCMD.CommandText = "PK_CERTIFICADO_DEPOSITO_GEN.P_GRABA_BENEFICIARIOS";
                            myCMD.CommandType = CommandType.StoredProcedure;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Plazo", OracleDbType.Decimal)).Value = sDevCodigoPlazo;
                            myCMD.Parameters.Add(new OracleParameter("Pv_nombres", OracleDbType.NVarchar2, 200)).Value = dtBen.Rows[i]["nombres"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("Pv_Cedula", OracleDbType.NVarchar2, 200)).Value = dtBen.Rows[i]["cedula"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("Pv_Parentesco", OracleDbType.NVarchar2, 200)).Value = dtBen.Rows[i]["parentesco"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("Pn_Cod_Parentesco", OracleDbType.Decimal)).Value = dtBen.Rows[i]["cod_parentesco"].ToString();
                            myCMD.Parameters.Add(new OracleParameter("pv_clase_poliza", OracleDbType.NVarchar2)).Value = sClasePoliza;

                            paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 200);
                            paramter2.Direction = ParameterDirection.Output;
                            r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
                            //sPVError = Convert.ToString(paramter2.Value);
                            sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                            if (!r || sPVError.Trim().Length != 0)
                            {
                                myTrans.Rollback();
                                cn.Close();
                                return r;
                            }
                        }
                    }


                if (dtPolizas != null)
                {
                    for (int i = 0; i < dtPolizas.Rows.Count; i++)
                    {
                        myCMD = new OracleCommand();
                        myCMD.Transaction = myTrans;
                        myCMD.Connection = cn;
                        myCMD.CommandText = "PK_CERTIFICADO_DEPOSITO_GEN.P_GRABA_POLIZAS_RENOVA";
                        myCMD.CommandType = CommandType.StoredProcedure;
                        myCMD.Parameters.Add(new OracleParameter("PN_CODIGO_PLAZO", OracleDbType.Decimal)).Value = sDevCodigoPlazo;
                        myCMD.Parameters.Add(new OracleParameter("PN_POLIZA_RENOVADA", OracleDbType.Decimal)).Value = dtPolizas.Rows[i]["PN_POLIZA_RENOVADA"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("PN_CAPITAL_POLIZA_RENOVA", OracleDbType.Decimal)).Value = dtPolizas.Rows[i]["PN_CAPITAL_POLIZA_RENOVA"].ToString();
                        myCMD.Parameters.Add(new OracleParameter("PN_TIPO_RENOVACION", OracleDbType.Decimal)).Value = sTipoPoliza;
                        myCMD.Parameters.Add(new OracleParameter("PV_CLASE_POLIZA", OracleDbType.NVarchar2)).Value = sClasePoliza;

                        paramter2 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
                        paramter2.Direction = ParameterDirection.Output;

                        r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                        sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                        if (!r || sPVError.Trim().Length != 0)
                        {
                            myTrans.Rollback();
                            cn.Close();
                            return r;
                        }
                    }
                }
                
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_CERTIFICADO_DEPOSITO_GEN.P_TABLA_PAGOS_INTERES";
                myCMD.CommandType = CommandType.StoredProcedure;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Plazo", OracleDbType.Decimal)).Value = sDevCodigoPlazo;
                myCMD.Parameters.Add(new OracleParameter("pv_clase_poliza", OracleDbType.NVarchar2)).Value = sClasePoliza;

                paramter2 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 200);
                paramter2.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramter2.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter2.Value.ToString();
                if (!r || sPVError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }

                myTrans.Commit();
            }
            else
            {
                myTrans.Rollback();
            }
            cn.Close();
            return r;
        }

        //**28/01/2022
        //****.aspx //ControlEspecie.aspx
        public DataSet listaDPFDematerializado(string sCodigoEmpresa, string sTipoBusqueda, string sParamVarchar, string sParamNumeric, 
                                               string sFechaInicial,string sFechaFinal, string sEstado, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CERTIFICADO_DEPOSITO_GEN.P_LISTA_DPF_DESMATERIALIZADO", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pv_param_varchar", OracleDbType.NVarchar2)).Value = sParamVarchar;
            myCMD.Parameters.Add(new OracleParameter("pn_param_numeric", OracleDbType.Decimal)).Value = sParamNumeric;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2)).Value = sEstado;
            
            myCMD.Parameters.Add("C_LISTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            return dt;
        }

        public Boolean confirmaNegarDPFDesma(string sCodigoPlazo, string sObservaciones, string sCodigoSucursal, string sCodigoAgencia, string sCodigoEmpresa, 
                                            string sCodigoMaquina, string sCodigoUsuario, string sEstado, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_CERTIFICADO_DEPOSITO_GEN.P_CONFIRMAR_NEGAR_DPF_DESMA";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_plazo", OracleDbType.Decimal)).Value = sCodigoPlazo;
            myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 500)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_maquina", OracleDbType.NVarchar2)).Value = sCodigoMaquina;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2, 10)).Value = sEstado;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            if (r && sPVError.Trim().Length == 0)
            {
                myTrans.Commit();
                cn.Close();
                return r;
            }
            else
            {
                myTrans.Rollback();
                cn.Close();
                return r;
            }
        }

        //**10/02/2022
        //****Caja/CajaConfirmacionDPFDesmaterializado.aspx
        public DataSet datosImpresionDPFDesmaDoc(string sCodigoSocio, string sCodigoEmpresa, string sCodigoPlazo, string sCodigoUsuFirma, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CERTIFICADO_DEPOSITO_GEN.P_DATOS_IMPRESION_DFP_DESMA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_plazo", OracleDbType.Decimal)).Value = sCodigoPlazo;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usu_firma", OracleDbType.Decimal)).Value = sCodigoUsuFirma;

            myCMD.Parameters.Add("C_DATOS_SOCIO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            myCMD.Parameters.Add("C_DATOS_COOP", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            return dt;
        }

        //**10/02/2022
        //****Caja/CajaConfirmacionDPFDesmaterializado.aspx
        public DataSet ReportesDPFDesmaterializado(string sTipoReporte, string sCodigoEmpresa, string sFechaInicial, string sFechaFinal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CERTIFICADO_DEPOSITO_GEN.P_GENERA_REP_DFP_DESMA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_reporte", OracleDbType.NVarchar2)).Value = sTipoReporte;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            return dt;
        }

        //**17/03/2022
        //****Caja/CajaConfirmacionDPFDesmaterializado.aspx
        public DataSet listaUsuariosCertificados(string sTipoBusqueda, string sCodigoUsuario, string sCodigoOpcion, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CERTIFICADO_DEPOSITO_GEN.P_LISTA_USUARIOS_FIRMAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_opcion", OracleDbType.NVarchar2)).Value = sCodigoOpcion;

            myCMD.Parameters.Add("C_LISTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            return dt;
        }

        //--16/09/2021--
        //--Credito/ImpresionActaCredito.aspx
        public Boolean guardarDocumentosDPFFirmados(string sClasePoliza, string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigoUsuario, 
                                     string sNombreMaquina, string sObservaciones, DataSet ds, out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            Boolean r = true;
            sPVError = "";
            sError = "";

            for (int i = 0; i < ds.Tables["DOCUMENTOS_FIRMAS"].Rows.Count; i++)
            {
                myCMD = new OracleCommand();
                myCMD.Transaction = myTrans;
                myCMD.Connection = cn;
                myCMD.CommandText = "PK_CERTIFICADO_DEPOSITO_GEN.P_GUARDA_DOC_FIRMADOS_DPF";
                myCMD.CommandType = CommandType.StoredProcedure;

                myCMD.Parameters.Add(new OracleParameter("pn_codigo_plazo", OracleDbType.Decimal)).Value = ds.Tables["DOCUMENTOS_FIRMAS"].Rows[i]["CODIGO_PLAZO"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pv_clase_poliza", OracleDbType.NVarchar2)).Value = sClasePoliza;
                myCMD.Parameters.Add(new OracleParameter("pc_documento", OracleDbType.Clob)).Value = ds.Tables["DOCUMENTOS_FIRMAS"].Rows[i]["DOCUMENTO"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_usu_firma", OracleDbType.Decimal)).Value = ds.Tables["DOCUMENTOS_FIRMAS"].Rows[i]["USU_FIRMA"].ToString();
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
                myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
                myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2)).Value = sNombreMaquina;
                myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 5000)).Value = sObservaciones;

                OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                paramterError.Direction = ParameterDirection.Output;

                r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                sPVError = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();
                if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                {
                    myTrans.Rollback();
                    cn.Close();
                    return r;
                }
            }

            myTrans.Commit();
            cn.Close();
            return r;
        }

        //**17/03/2022
        //****Caja/CajaConfirmacionDPFDesmaterializado.aspx
        public DataSet documentosFirmados(string sCodigoPlazo, string sClasePoliza, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CERTIFICADO_DEPOSITO_GEN.P_RECUPERA_DPF_FIRMADOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_plazo", OracleDbType.Decimal)).Value = sCodigoPlazo;
            myCMD.Parameters.Add(new OracleParameter("pv_clase_poliza", OracleDbType.NVarchar2)).Value = sClasePoliza;

            myCMD.Parameters.Add("C_DOCUMENTO", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            return dt;
        }

        //**18/03/2022
        //****Caja/CajaConfirmacionDPFDesmaterializado.aspx
        public bool GuardaReportesFirmados(string sAccion, string sCodigoReporte, string DescripcionReporte, string sCodigoUsuarioFirma, string sObservaciones,
                                           string sCodigoEmpresa, string sCodigoSucursal, string sCodigoAgencia, string sCodigoUsuario, string sNombreMaquina, 
                                           string sEstado, string sDocumento, string sInputSecuenciaRep,out string sOutSecuenciaRep, DataSet ds, 
                                           out string sPVError, out string sError)
        {
            cn.Open();
            OracleTransaction myTrans1;
            myTrans1 = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            OracleCommand myCMD = new OracleCommand("PK_CERTIFICADO_DEPOSITO_GEN.P_GUARDA_REP_CAB_FIRMADOS_DPF", cn);

            myCMD.Transaction = myTrans1;
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_accion", OracleDbType.NVarchar2)).Value = sAccion;
            myCMD.Parameters.Add(new OracleParameter("pv_codigo_reporte", OracleDbType.NVarchar2)).Value = sCodigoReporte;
            myCMD.Parameters.Add(new OracleParameter("pv_descripcion_reporte", OracleDbType.NVarchar2)).Value = DescripcionReporte;
            myCMD.Parameters.Add(new OracleParameter("pn_usu_firma", OracleDbType.Decimal)).Value = sCodigoUsuarioFirma;
            myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 5000)).Value = sObservaciones;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = sCodigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia", OracleDbType.Decimal)).Value = sCodigoAgencia;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_maquina", OracleDbType.NVarchar2, 10)).Value = sNombreMaquina;
            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2, 10)).Value = sEstado;
            myCMD.Parameters.Add(new OracleParameter("pc_documento", OracleDbType.Clob)).Value = sDocumento;

            OracleParameter paramterSecuenciaRep = myCMD.Parameters.Add("pn_secuencia_rep", OracleDbType.Decimal);
            paramterSecuenciaRep.Direction = ParameterDirection.InputOutput;
            paramterSecuenciaRep.Value = sInputSecuenciaRep.Length ==0 ? "-1" : sInputSecuenciaRep;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            bool r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            sOutSecuenciaRep = Convert.ToString(paramterSecuenciaRep.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterSecuenciaRep.Value);
            sPVError = Convert.ToString(paramterError.Value).ToUpper().Equals("NULL") ? "" : Convert.ToString(paramterError.Value);

            if (r && sError.Trim().Length == 0 && sPVError.Trim().Length == 0)
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    myCMD = new OracleCommand();
                    myCMD.Connection = cn;
                    myCMD.CommandText = "PK_CERTIFICADO_DEPOSITO_GEN.P_GUARDA_REP_DET_FIRMADOS_DPF";
                    myCMD.CommandType = CommandType.StoredProcedure;

                    myCMD.Parameters.Add(new OracleParameter("pn_secuencia_rep", OracleDbType.Decimal)).Value = sOutSecuenciaRep;
                    myCMD.Parameters.Add(new OracleParameter("pn_codigo_plazo", OracleDbType.Decimal)).Value = ds.Tables[0].Rows[i]["CODIGO_PLAZO"].ToString();
                    myCMD.Parameters.Add(new OracleParameter("pv_clase_poliza", OracleDbType.NVarchar2)).Value = ds.Tables[0].Rows[i]["CLASE_POLIZA"].ToString();

                    OracleParameter paramter3 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
                    paramter3.Direction = ParameterDirection.Output;

                    r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

                    sPVError = paramter3.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter3.Value.ToString();

                    if (!r || sError.Trim().Length != 0 || sPVError.Trim().Length != 0)
                    {
                        myTrans1.Rollback();
                        cn.Close();
                        return r;
                    }
                }
            }
            else
            {
                myTrans1.Rollback();
                cn.Close();
                return r;
            }

            myTrans1.Commit();
            cn.Close();
            return r;
        }

        //**17/03/2022
        //****Caja/CajaConfirmacionDPFDesmaterializado.aspx
        public DataSet listaReportesFirmados(string sTipoBusqueda, string sSecuenciaReporte, string sFechaIncial,string sFechaFinal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CERTIFICADO_DEPOSITO_GEN.P_LISTA_REP_FIRMADOS_DPF", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_tipo_busqueda", OracleDbType.NVarchar2)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("pn_secuencia_rep", OracleDbType.Decimal)).Value = sSecuenciaReporte;
            myCMD.Parameters.Add(new OracleParameter("pd_fehca_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIncial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));

            myCMD.Parameters.Add("C_LISTA", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            return dt;
        }

        public DataSet CargarP_LISTA_TRANSACCIONES_OT(string sCodigoEmpresa, string scodigoMoneda,
                                                        string sFechaInicio, string sFechaFinal, string sCodigosucursal, string sCodigoUsuario, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.P_LISTA_TRANSACCIONES_OT", cn);
            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = scodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_Inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicio).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_Final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_Sucursal", OracleDbType.Decimal)).Value = sCodigosucursal;
            myCMD.Parameters.Add(new OracleParameter("Pn_codigo_usuario", OracleDbType.Decimal)).Value = sCodigoUsuario;
            myCMD.Parameters.Add("C_LISTA_TRANSACCIONES_OT", OracleDbType.RefCursor).Direction = ParameterDirection.Output;
            return DevolverDataSet(myCMD, out sError);
        }

        //**04/04/2022
        //****../ASIGNACIONCUENTASNUMEROSLIBRETAS.aspx
        public DataSet listaCuentasSocio(string sCodigoSocio, string sCodigoEmpresa, string sFechaIncial, string sFechaFinal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_ASIGNACION_CUENTAS.P_LISTA_CUENTAS_X_FECHA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("pd_fehca_inicial", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaIncial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_final", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));

            OracleParameter parameter1 = myCMD.Parameters.Add("Pv_Error", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_CUENTAS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            return dt;
        }

        /**
         *Datos para sentinel 02/05/23
         */
        public DataSet datosSentine(string sCodigoSocio, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_SENTINEL.p_datos_sentinel", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigoSocio", OracleDbType.Decimal)).Value = sCodigoSocio;

            myCMD.Parameters.Add("c_datos", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            return dt;
        }

        public Boolean registroPagoTotalChequesTransa(string spEstado, string sNumCheq, string sCuentBanc, string sCodBanc, string sCodigoEmpresa, string sCodSucDest,
           string sCodAgenDest, string sCodSocio, string sNumCuenta, string sValor, string sNomDueno, string sNomBenef, string sCeduRuc, string sCodUsuarioReg, string sCodProd,
           string sCodigoMoneda, string sNumComp, string sObservacion, out string sPVError, out string sError)
        {//retirochequestransa.aspx
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "pk_modulo_retiro_cheques.p_transacciones";
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pv_estado", OracleDbType.NVarchar2, 200)).Value = spEstado;
            myCMD.Parameters.Add(new OracleParameter("pv_numero_cheque", OracleDbType.NVarchar2, 200)).Value = sNumCheq;
            //myCMD.Parameters.Add(new OracleParameter("pv_cuenta_banco", OracleDbType.NVarchar2, 200)).Value = sCuentBanc;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_banco", OracleDbType.Decimal)).Value = sCodBanc;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            //myCMD.Parameters.Add(new OracleParameter("pn_codigo_agencia_dest", OracleDbType.Decimal)).Value = sCodAgenDest;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = sCodSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_cuen_numero_cuenta", OracleDbType.Decimal)).Value = sNumCuenta;
            myCMD.Parameters.Add(new OracleParameter("pn_valor", OracleDbType.Decimal)).Value = new OracleDecimal(Convert.ToDecimal(sValor));
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_dueno", OracleDbType.NVarchar2, 200)).Value = sNomDueno;
            myCMD.Parameters.Add(new OracleParameter("pv_nombre_beneficiario_ch", OracleDbType.NVarchar2, 200)).Value = sNomBenef;
            myCMD.Parameters.Add(new OracleParameter("pv_cedula_ruc", OracleDbType.NVarchar2, 200)).Value = sCeduRuc;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario_registra", OracleDbType.Decimal)).Value = sCodUsuarioReg;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = sCodProd;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_moneda", OracleDbType.Decimal)).Value = sCodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("pv_numcomprobante", OracleDbType.NVarchar2, 200)).Value = sNumComp;
            myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2, 800)).Value = sObservacion;

            OracleParameter paramter1 = myCMD.Parameters.Add("pv_codigoerror", OracleDbType.NVarchar2, 200);
            paramter1.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);
            //sPVError = Convert.ToString(paramter1.Value);
            sPVError = paramter1.Value.ToString().ToUpper().Equals("NULL") ? "" : paramter1.Value.ToString();
            if (r && sPVError.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }


        public Boolean solicitudPrecancelacion(string codigoSucursal, 
                                               string codigoUsuario, 
                                               string codigoPlazo, 
                                               string codigoSocio,
                                               string fechaPrecancelacion, 
                                               string razonPrecancela,
                                               string clasePoliza, 
                                               string observaciones, 
                                               string estadoBanjeda,
                                               out string codigoPrecancelacion,
                                               out string mensajeAlerta, 
                                               out string sPV_Error, 
                                               out string sError)
        {
            cn.Open();
            OracleTransaction myTrans;
            OracleCommand myCMD = new OracleCommand();
            myTrans = cn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            myCMD.Transaction = myTrans;
            myCMD.Connection = cn;
            myCMD.CommandText = "PK_CERTIFICADO_DEPOSITO.P_BANDEJA_PRECANCELACIONES";

            myCMD.CommandType = CommandType.StoredProcedure;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_sucursal", OracleDbType.Decimal)).Value = codigoSucursal;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_usuario", OracleDbType.Decimal)).Value = codigoUsuario;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_plazo", OracleDbType.Decimal)).Value = codigoPlazo;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pd_fecha_precancelacion", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(fechaPrecancelacion).ToString("dd/MM/yyyy"))); 
            myCMD.Parameters.Add(new OracleParameter("pv_razon_precancela", OracleDbType.NVarchar2)).Value = razonPrecancela;
            myCMD.Parameters.Add(new OracleParameter("pv_clase_poliza", OracleDbType.NVarchar2)).Value = clasePoliza;
            myCMD.Parameters.Add(new OracleParameter("pv_observaciones", OracleDbType.NVarchar2)).Value = observaciones;
            myCMD.Parameters.Add(new OracleParameter("pv_estado_bandeja", OracleDbType.NVarchar2)).Value = estadoBanjeda;

            OracleParameter paramterCodigoPrecancelacion = myCMD.Parameters.Add("LN_SECUECIA_BANDEJA", OracleDbType.NVarchar2, 200);
            paramterCodigoPrecancelacion.Direction = ParameterDirection.Output;



            OracleParameter paramterMensaje = myCMD.Parameters.Add("pv_mensaje", OracleDbType.NVarchar2, 200);
            paramterMensaje.Direction = ParameterDirection.Output;


            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 200);
            paramterError.Direction = ParameterDirection.Output;

            Boolean r = GrabarActualizarEliminarTransaccion(myCMD, out sError);

            if (!r && sError.Trim().Length > 0)
            {
                myTrans.Rollback();
                codigoPrecancelacion = "";
                mensajeAlerta = "";
                sPV_Error = "";
                return r;
            }

            codigoPrecancelacion = paramterCodigoPrecancelacion.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterCodigoPrecancelacion.Value.ToString();
            mensajeAlerta = paramterMensaje.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterMensaje.Value.ToString();
            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();


            if (sPV_Error.Trim().Length == 0 && mensajeAlerta.Trim().Length == 0)
                myTrans.Commit();
            else
                myTrans.Rollback();

            cn.Close();
            return r;
        }

        //22-04-2025 BandejaPrecancelacionPolizas.aspx.cs
        public DataSet devuelveSolicitudesPrecancelPoliza(string sTipoBusqueda, string sCodigoEmpresa, string sCodSucursal, string sFechaInicial, string sFechaFinal, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_CERTIFICADO_DEPOSITO_GEN.P_BNDJA_PRECANCELCION_POLIZAS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pv_Tipo_Busqueda", OracleDbType.NVarchar2)).Value = sTipoBusqueda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Sucursal", OracleDbType.Decimal)).Value = sCodSucursal;
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_ini", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaInicial).ToString("dd/MM/yyyy")));
            myCMD.Parameters.Add(new OracleParameter("Pd_fecha_fin", OracleDbType.Date)).Value = new OracleDate(Convert.ToDateTime(Convert.ToDateTime(sFechaFinal).ToString("dd/MM/yyyy")));

            OracleParameter parameter1 = myCMD.Parameters.Add("Pv_error", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_BNDJA_PRECANCELACION", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            return dt;
        }

        //--08/05/2025
        //--../TRANSACCIONES.ASPX
        public DataSet datosPersonaRealizaTransa(string codigoSocio, string codigoProducto, string cuenNumeroCuenta, string numeroIndentificacion, 
                                                 out string tipoPersona, out string sPVError, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.P_BUSCA_PERSONA_REALIZA_TRANSA", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("pn_codigo_socio", OracleDbType.Decimal)).Value = codigoSocio;
            myCMD.Parameters.Add(new OracleParameter("pn_codigo_producto", OracleDbType.Decimal)).Value = codigoProducto;
            myCMD.Parameters.Add(new OracleParameter("pn_cuen_numero_cuenta", OracleDbType.Decimal)).Value = cuenNumeroCuenta;
            myCMD.Parameters.Add(new OracleParameter("pv_numero_identificacion", OracleDbType.NVarchar2, 200)).Value = numeroIndentificacion;

            OracleParameter parameterTipoPersona = myCMD.Parameters.Add("pv_tipo_persona", OracleDbType.NVarchar2, 5000);
            parameterTipoPersona.Direction = ParameterDirection.Output;

            myCMD.Parameters.Add("C_DATOS", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter parameter1 = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            parameter1.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            tipoPersona = parameterTipoPersona.Value.ToString().ToUpper().Equals("NULL") ? "" : parameterTipoPersona.Value.ToString();
            sPVError = parameter1.Value.ToString().ToUpper().Equals("NULL") ? "" : parameter1.Value.ToString();

            return dt;
        }

        public DataSet CargarP_DATOS_LICITUD_FONDOS(string sNumCuenta, string sCodigoProducto, string scodigoMoneda, string sCodigoEmpresa, string sSecuencia, out string sPV_Error, out string sError)
        {
            OracleCommand myCMD = new OracleCommand("PK_TRANSACCIONES.P_DATOS_LICITUD_FONDOS", cn);
            myCMD.CommandType = CommandType.StoredProcedure;

            myCMD.Parameters.Add(new OracleParameter("Pn_Cuen_Numero_Cuenta", OracleDbType.Decimal)).Value = sNumCuenta;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Producto", OracleDbType.Decimal)).Value = sCodigoProducto;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Moneda", OracleDbType.Decimal)).Value = scodigoMoneda;
            myCMD.Parameters.Add(new OracleParameter("Pn_Codigo_Empresa", OracleDbType.Decimal)).Value = sCodigoEmpresa;
            myCMD.Parameters.Add(new OracleParameter("Pn_secuencia", OracleDbType.Decimal)).Value = sSecuencia;

            myCMD.Parameters.Add("C_LICITUD", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleParameter paramterError = myCMD.Parameters.Add("pv_error", OracleDbType.NVarchar2, 5000);
            paramterError.Direction = ParameterDirection.Output;

            DataSet dt = DevolverDataSet(myCMD, out sError);

            sPV_Error = paramterError.Value.ToString().ToUpper().Equals("NULL") ? "" : paramterError.Value.ToString();

            return dt;
        }
    }
}
