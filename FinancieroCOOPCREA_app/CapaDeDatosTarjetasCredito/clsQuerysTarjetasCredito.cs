using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosTarjetasCredito
{
    public class clsQuerysTarjetasCredito
    {
        public static string SQL_FECHAS_TC = @"SELECT
                                                to_char(tcic_fechacorte, 'dd/mm/yyyy') AS fecha_corte_actual,
                                                (
                                                    SELECT
                                                        to_char(tcic_fechacorte, 'dd/mm/yyyy')
                                                    FROM
                                                        coopcrea.tc_ciclo_facturacion a
                                                    WHERE
                                                            a.tcic_aniocierre = CASE
                                                                                    WHEN EXTRACT(MONTH FROM :fecha) = 1 THEN
                                                                                        TO_CHAR(EXTRACT(YEAR FROM :fecha) - 1)
                                                                                    ELSE
                                                                                        TO_CHAR(EXTRACT(YEAR FROM :fecha))
                                                                                END
                                                        AND a.tcic_mescierre = CASE
                                                                                    WHEN EXTRACT(MONTH FROM :fecha) = 1 THEN
                                                                                        12
                                                                                    ELSE
                                                                                        EXTRACT(MONTH FROM :fecha) - 1
                                                                                END
                                                ) AS fecha_corte_anterior,
                                                CASE
                                                    WHEN :fecha <= a.tcic_fechacorte THEN
                                                        (
                                                            SELECT
                                                                to_char(tcic_proximopago, 'dd/mm/yyyy')
                                                            FROM
                                                                coopcrea.tc_ciclo_facturacion
                                                            WHERE
                                                                    tcic_aniocierre = CASE
                                                                                          WHEN EXTRACT(MONTH FROM :fecha) = 1 THEN
                                                                                              TO_CHAR(EXTRACT(YEAR FROM :fecha) - 1)
                                                                                          ELSE
                                                                                              TO_CHAR(EXTRACT(YEAR FROM :fecha))
                                                                                      END
                                                                AND tcic_mescierre = CASE
                                                                                          WHEN EXTRACT(MONTH FROM :fecha) = 1 THEN
                                                                                              12
                                                                                          ELSE
                                                                                              EXTRACT(MONTH FROM :fecha) - 1
                                                                                      END
                                                        )
                                                    ELSE
                                                        to_char(tcic_proximopago, 'dd/mm/yyyy')
                                                END AS fecha_pago
                                            FROM
                                                coopcrea.tc_ciclo_facturacion a
                                            WHERE
                                                    a.tcic_aniocierre = TO_CHAR(:fecha, 'YYYY')
                                                AND a.tcic_mescierre = EXTRACT(MONTH FROM :fecha)";

    }
}
