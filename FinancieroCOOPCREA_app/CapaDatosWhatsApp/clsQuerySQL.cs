using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDatosWhatsApp
{
    public class clsQuerySQL
    {
        /*public static string info_socio = " SELECT socios.mcli_numero_id cedula, "
                                                + "case when socios.sing_tipopersona = 1 then "
                                                + "   mcli_nombres "
                                                + "ELSE socios.mcli_razon_social "
                                                + "end nombre_socio, "
                                                + "snc.NUMERO celular, "
                                                + "snc.COMPANIA operadora "
                                                + "FROM SOCIOS socios "
                                                + "INNER JOIN SOCIOS_NUMEROS_CEL snc ON "
                                                + "snc.CODIGO_SOCIO = socios.CODIGO_SOCIO "
                                                + "AND snc.NUM_REG = 1 "
                                                + "WHERE  socios.CODIGO_SOCIO = {0}" ;*/

        public static string info_socio = @"select mcli_numero_id cedula, nombres_socio, numero_celular_socio celular,
                                            (select om.nombre COMPANIA
                                                from  VIMACOOP.pers_telefonos_movil tm
                                                inner join vimacoop.sifv_operadoras_movil om on tm.codigo_operadora = om.codigo_operadora
                                                where tm.codigo_persona = vs.CODIGO_SOCIO
                                                and tm.numero_registro  = (select max(numero_registro)
                                                                            from VIMACOOP.pers_telefonos_movil 
                                                                            where codigo_persona = vs.CODIGO_SOCIO)) COMPANIA
                                            from v_datos_socios vs where codigo_socio = {0}";
    }
}
