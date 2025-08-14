using CapaDatosObjetos;
using CapaDeDatos;
using Oracle.DataAccess.Client;
using System;
using System.Data;
using System.Diagnostics;

namespace CapaDeDatosCobranzas
{

    public class clsProcedimientosCobranzas : clsConectar
    {
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public clsProcedimientosCobranzas(objGeneral obj) : base(obj) { }

        public DataSet ObtenerDatosSocioTC(string tipoFiltro, string filtro, out string sError)
        {
            log.Info("***** Ingresa a consultar datos del socio con TC *****\n");
            log.Info(String.Format("Llega tipo de filtro:{0}, con el filtro {1} \n", tipoFiltro, filtro));
            DataSet ds = null;
            sError = "";
            string sqlNombres = "";
            string whereConsulta = "";

            if (tipoFiltro.Equals("NOM"))
            {
                sqlNombres = String.Format(@"SELECT  tab.nombres, 
                                            tab.codigo_persona        as codigo_socio, 
                                            tab.numero_identificacion as mcli_numero_id, 
                                            tab.codigo_tipo_persona   as sing_tipopersona ,
                                            tab.id_numero_tarjeta,
                                            tab.secuencia_tarjeta_coop,
                                            tab.fecha_sistema,
                                            tab.cupo
                                    FROM (
                                            select p.codigo_persona, p.codigo_tipo_persona, p.numero_identificacion, 
                                                   case when p.codigo_tipo_persona = 1 then pn.apellido_paterno|| ' ' ||pn.apellido_materno|| ' ' ||pn.nombres
                                                   else pnn.razon_social end nombres,
                                                    ta.id_numero_tarjeta,
                                                    ta.secuencia_tarjeta_coop,
                                                    ta.fecha_sistema,
                                                    ta.cupo
                                            from VIMACOOP.pers_personas p
                                                left  join VIMACOOP.pers_personas_naturales pn on pn.codigo_persona=p.codigo_persona
                                                left  join VIMACOOP.pers_personas_no_naturales pnn on pnn.codigo_persona=p.codigo_persona 
                                                LEFT JOIN COOPCREA.tc_tarjetas_activas ta ON ta.codigo_socio = p.codigo_persona
                                                AND ta.codigo_empresa = 1
                                               INNER JOIN (
                                            SELECT 
                                                MAX(secuencia_tarjeta_coop) AS max_secuencia_tarjeta_coop, 
                                                codigo_socio 
                                            FROM 
                                                COOPCREA.tc_tarjetas_activas 
                                            WHERE 
                                                codigo_empresa = 1 
                                            GROUP BY 
                                                codigo_socio
                                        ) tar ON tar.codigo_socio = ta.codigo_socio AND tar.max_secuencia_tarjeta_coop = ta.secuencia_tarjeta_coop
                                         ) tab 
                                    WHERE UPPER(nombres) like UPPER(('{0}'||'%'))", filtro);
            }
            else if (tipoFiltro.Equals("CED"))
            {
                whereConsulta = String.Format(@"WHERE TRIM(numero_identificacion) = '{0}'", filtro);
            }
            else
            {
                whereConsulta = String.Format(@"WHERE trim(p.codigo_persona) = {0}", filtro);
            }

            string sqlCodSocioCedula = String.Format(@"SELECT 
                                        CASE 
                                            WHEN p.codigo_tipo_persona = 1 THEN pn.apellido_paterno || ' ' || pn.apellido_materno || ' ' || pn.nombres 
                                            ELSE op.razon_social 
                                        END AS nombres,
                                        p.codigo_persona AS codigo_socio, 
                                        p.numero_identificacion AS mcli_numero_id, 
                                        p.codigo_tipo_persona AS sing_tipopersona,
                                        ta.id_numero_tarjeta,
                                        ta.secuencia_tarjeta_coop,
                                        ta.fecha_sistema,
                                        ta.cupo
                                    FROM 
                                        VIMACOOP.pers_personas p
                                        LEFT JOIN VIMACOOP.pers_personas_naturales pn ON pn.codigo_persona = p.codigo_persona
                                        LEFT JOIN VIMACOOP.pers_personas_no_naturales op ON op.codigo_persona = p.codigo_persona
                                        LEFT JOIN COOPCREA.tc_tarjetas_activas ta ON ta.codigo_socio = p.codigo_persona
                                        AND ta.codigo_empresa = 1
                                        INNER JOIN (
                                            SELECT 
                                                MAX(secuencia_tarjeta_coop) AS max_secuencia_tarjeta_coop, 
                                                codigo_socio 
                                            FROM 
                                                COOPCREA.tc_tarjetas_activas 
                                            WHERE 
                                                codigo_empresa = 1 
                                            GROUP BY 
                                                codigo_socio
                                        ) tar ON tar.codigo_socio = ta.codigo_socio AND tar.max_secuencia_tarjeta_coop = ta.secuencia_tarjeta_coop
                                        {0}", whereConsulta);

            //log.Info(String.Format("Nuevo SQL datos socio TC: {0} \n", sql));
            try
            {
                OracleCommand myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = tipoFiltro.Trim().Equals("NOM") ? sqlNombres : sqlCodSocioCedula,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                ds = DevolverDataSet(myCMD, out sError);

                if (sError.Length == 0)
                {
                    if (ds.Tables[0].Rows.Count == 0)
                    {
                        sError = "No existe datos para el filtro de búsqueda.";
                    }
                }

                return ds;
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError;

                return ds;
            }
        }

        public DataSet ObtenerInformacionSocio(string idTarjeta, string codigoUsuario, out string sError)
        {
            log.Info("***** Ingresa a consultar información del Socio *****\n");
            log.Info(String.Format("EL parametro de búsqueda es: {0}. Codigo usuario: {1} \n", idTarjeta, codigoUsuario));
            DataSet ds = null;
            sError = "";

            try
            {
                OracleCommand myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = clsQueryCobranzas.SQL_INFO_SOCIO_TC,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":codigo_usuario", OracleDbType.Decimal, codigoUsuario, ParameterDirection.Input);
                myCMD.Parameters.Add(":id_tarjeta", OracleDbType.NVarchar2, idTarjeta, ParameterDirection.Input);

                ds = DevolverDataSet(myCMD, out sError);

                return ds;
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError;

                return ds;
            }
        }

        public DataSet GetNotificacionesCobTC(string idTarjeta, out string sError)
        {
            log.Info("***** Ingresa a consultar gestiones de cobranzas TC *****\n");
            log.Info(String.Format("EL parametro de búsqueda es: {0}.\n", idTarjeta));
            DataSet ds = null;
            sError = "";

            try
            {
                OracleCommand myCMD = new OracleCommand
                {
                    Connection = cn,
                    CommandText = clsQueryCobranzas.SQL_GET_GESTIONES_COB_TC_BY_ID_TARJETA,
                    CommandType = CommandType.Text,
                    BindByName = true
                };

                myCMD.Parameters.Add(":id_tarjeta", OracleDbType.NVarchar2, idTarjeta, ParameterDirection.Input);

                ds = DevolverDataSet(myCMD, out sError);

                return ds;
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

                sError = "Exception CAPA : " + ex.Message + " linea: " + linea + " -- " + sError;

                return ds;
            }
        }
    }
}
