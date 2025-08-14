using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CapaDeDatosScoringCrediticio
{
    public class JsonHelper
    {
        /**
         * Metodo que genera el JSON a partir de las consultas Equifax360 y Socios
         * Retorna un JObject
         */
        public static JObject ConvertDataSetsToJson(DataSet dataSet1, DataSet dataSet2)
        {
            JArray detailsArray = new JArray();

            // Convertir el primer DataSet a JSON y agregarlo al array "details"
            if (dataSet1.Tables[0].Rows.Count > 0)
            {
                DataRow row1 = dataSet1.Tables[0].Rows[0];
                JObject json1 = new JObject();
                foreach (DataColumn column in dataSet1.Tables[0].Columns)
                {
                    json1[column.ColumnName] = JToken.FromObject(row1[column]);
                }
                detailsArray.Add(json1);
            }

            // Convertir el segundo DataSet a JSON y combinarlo con el primer objeto en "details"
            if (dataSet2.Tables[0].Rows.Count > 0)
            {
                DataRow row2 = dataSet2.Tables[0].Rows[0];
                JObject json2 = new JObject();
                foreach (DataColumn column in dataSet2.Tables[0].Columns)
                {
                    json2[column.ColumnName] = JToken.FromObject(row2[column]);
                }

                // Combinar json2 con el último objeto en detailsArray
                foreach (var property in json2.Properties())
                {
                    ((JObject)detailsArray.Last)[property.Name] = property.Value;
                }
            }

            // Crear el objeto principal que contenga "details"
            JObject finalJson = new JObject
            {
                ["details"] = detailsArray,
                ["with_model_explainer"] = false
            };


            return finalJson;
        }

        private static JObject ConvertDataSetToJson(DataSet dataSet)
        {
            var jsonObject = new JObject();

            foreach (DataTable table in dataSet.Tables)
            {
                var tableObject = new JArray();

                foreach (DataRow row in table.Rows)
                {
                    var rowObject = new JObject();

                    foreach (DataColumn column in table.Columns)
                    {
                        rowObject[column.ColumnName] = JToken.FromObject(row[column]);
                    }

                    tableObject.Add(rowObject);
                }

                jsonObject[table.TableName] = tableObject;
            }

            return jsonObject;
        }
    }
}
