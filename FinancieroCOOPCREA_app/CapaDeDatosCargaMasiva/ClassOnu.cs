using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;
namespace CapaDeDatosCargaMasiva
{

    [XmlRoot(ElementName = "DESIGNATION")]
    public class DESIGNATION
    {
        [XmlElement(ElementName = "VALUE")]
        public List<string> VALUE { get; set; }
    }

    [XmlRoot(ElementName = "INDIVIDUAL")]
    public class INDIVIDUAL
    {
        [XmlElement(ElementName = "COMMENTS1")]
        public string COMMENTS1 { get; set; }
        [XmlElement(ElementName = "DATAID")]
        public string DATAID { get; set; }
        [XmlElement(ElementName = "DESIGNATION")]
        public DESIGNATION DESIGNATION { get; set; }
        [XmlElement(ElementName = "FIRST_NAME")]
        public string FIRST_NAME { get; set; }
        [XmlElement(ElementName = "FOURTH_NAME")]
        public string FOURTH_NAME { get; set; }
        [XmlElement(ElementName = "GENDER")]
        public string GENDER { get; set; }
        [XmlElement(ElementName = "INDIVIDUAL_ADDRESS")]
        public List<INDIVIDUAL_ADDRESS> INDIVIDUAL_ADDRESS { get; set; }
        [XmlElement(ElementName = "INDIVIDUAL_ALIAS")]
        public List<INDIVIDUAL_ALIAS> INDIVIDUAL_ALIAS { get; set; }
        [XmlElement(ElementName = "INDIVIDUAL_DATE_OF_BIRTH")]
        public List<INDIVIDUAL_DATE_OF_BIRTH> INDIVIDUAL_DATE_OF_BIRTH { get; set; }
        [XmlElement(ElementName = "INDIVIDUAL_DOCUMENT")]
        public List<INDIVIDUAL_DOCUMENT> INDIVIDUAL_DOCUMENT { get; set; }
        [XmlElement(ElementName = "INDIVIDUAL_PLACE_OF_BIRTH")]
        public List<INDIVIDUAL_PLACE_OF_BIRTH> INDIVIDUAL_PLACE_OF_BIRTH { get; set; }
        [XmlElement(ElementName = "LAST_DAY_UPDATED")]
        public LAST_DAY_UPDATED LAST_DAY_UPDATED { get; set; }
        [XmlElement(ElementName = "LIST_TYPE")]
        public LIST_TYPE LIST_TYPE { get; set; }
        [XmlElement(ElementName = "LISTED_ON")]
        public string LISTED_ON { get; set; }
        [XmlElement(ElementName = "NAME_ORIGINAL_SCRIPT")]
        public string NAME_ORIGINAL_SCRIPT { get; set; }
        [XmlElement(ElementName = "NATIONALITY")]
        public NATIONALITY NATIONALITY { get; set; }
        [XmlElement(ElementName = "REFERENCE_NUMBER")]
        public string REFERENCE_NUMBER { get; set; }
        [XmlElement(ElementName = "SECOND_NAME")]
        public string SECOND_NAME { get; set; }
        [XmlElement(ElementName = "SORT_KEY")]
        public string SORT_KEY { get; set; }
        [XmlElement(ElementName = "SORT_KEY_LAST_MOD")]
        public string SORT_KEY_LAST_MOD { get; set; }
        [XmlElement(ElementName = "SUBMITTED_BY")]
        public string SUBMITTED_BY { get; set; }
        [XmlElement(ElementName = "THIRD_NAME")]
        public string THIRD_NAME { get; set; }
        [XmlElement(ElementName = "TITLE")]
        public TITLE TITLE { get; set; }
        [XmlElement(ElementName = "UN_LIST_TYPE")]
        public string UN_LIST_TYPE { get; set; }
        [XmlElement(ElementName = "VERSIONNUM")]
        public string VERSIONNUM { get; set; }
    }

    [XmlRoot(ElementName = "INDIVIDUAL_ADDRESS")]
    public class INDIVIDUAL_ADDRESS
    {
        [XmlElement(ElementName = "CITY")]
        public string CITY { get; set; }
        [XmlElement(ElementName = "COUNTRY")]
        public string COUNTRY { get; set; }
        [XmlElement(ElementName = "NOTE")]
        public string NOTE { get; set; }
        [XmlElement(ElementName = "STATE_PROVINCE")]
        public string STATE_PROVINCE { get; set; }
        [XmlElement(ElementName = "STREET")]
        public string STREET { get; set; }
        [XmlElement(ElementName = "ZIP_CODE")]
        public string ZIP_CODE { get; set; }
    }

    [XmlRoot(ElementName = "INDIVIDUAL_ALIAS")]
    public class INDIVIDUAL_ALIAS
    {
        [XmlElement(ElementName = "ALIAS_NAME")]
        public string ALIAS_NAME { get; set; }
        [XmlElement(ElementName = "CITY_OF_BIRTH")]
        public string CITY_OF_BIRTH { get; set; }
        [XmlElement(ElementName = "COUNTRY_OF_BIRTH")]
        public string COUNTRY_OF_BIRTH { get; set; }
        [XmlElement(ElementName = "DATE_OF_BIRTH")]
        public string DATE_OF_BIRTH { get; set; }
        [XmlElement(ElementName = "NOTE")]
        public string NOTE { get; set; }
        [XmlElement(ElementName = "QUALITY")]
        public string QUALITY { get; set; }
    }

    [XmlRoot(ElementName = "INDIVIDUAL_DATE_OF_BIRTH")]
    public class INDIVIDUAL_DATE_OF_BIRTH
    {
        [XmlElement(ElementName = "DATE")]
        public string DATE { get; set; }
        [XmlElement(ElementName = "FROM_YEAR")]
        public string FROM_YEAR { get; set; }
        [XmlElement(ElementName = "NOTE")]
        public string NOTE { get; set; }
        [XmlElement(ElementName = "TO_YEAR")]
        public string TO_YEAR { get; set; }
        [XmlElement(ElementName = "TYPE_OF_DATE")]
        public string TYPE_OF_DATE { get; set; }
        [XmlElement(ElementName = "YEAR")]
        public string YEAR { get; set; }
    }

    [XmlRoot(ElementName = "INDIVIDUAL_DOCUMENT")]
    public class INDIVIDUAL_DOCUMENT
    {
        [XmlElement(ElementName = "CITY_OF_ISSUE")]
        public string CITY_OF_ISSUE { get; set; }
        [XmlElement(ElementName = "COUNTRY_OF_ISSUE")]
        public string COUNTRY_OF_ISSUE { get; set; }
        [XmlElement(ElementName = "DATE_OF_ISSUE")]
        public string DATE_OF_ISSUE { get; set; }
        [XmlElement(ElementName = "ISSUING_COUNTRY")]
        public string ISSUING_COUNTRY { get; set; }
        [XmlElement(ElementName = "NOTE")]
        public string NOTE { get; set; }
        [XmlElement(ElementName = "NUMBER")]
        public string NUMBER { get; set; }
        [XmlElement(ElementName = "TYPE_OF_DOCUMENT")]
        public string TYPE_OF_DOCUMENT { get; set; }
        [XmlElement(ElementName = "TYPE_OF_DOCUMENT2")]
        public string TYPE_OF_DOCUMENT2 { get; set; }
    }

    [XmlRoot(ElementName = "INDIVIDUAL_PLACE_OF_BIRTH")]
    public class INDIVIDUAL_PLACE_OF_BIRTH
    {
        [XmlElement(ElementName = "CITY")]
        public string CITY { get; set; }
        [XmlElement(ElementName = "COUNTRY")]
        public string COUNTRY { get; set; }
        [XmlElement(ElementName = "NOTE")]
        public string NOTE { get; set; }
        [XmlElement(ElementName = "STATE_PROVINCE")]
        public string STATE_PROVINCE { get; set; }
    }

    [XmlRoot(ElementName = "INDIVIDUALS")]
    public class CargaMasivaOnu
    {
        [XmlElement(ElementName = "INDIVIDUAL")]
        public List<INDIVIDUAL> listaCargaMasivaOnu { get; set; }
    }

    [XmlRoot(ElementName = "LAST_DAY_UPDATED")]
    public class LAST_DAY_UPDATED
    {
        [XmlElement(ElementName = "VALUE")]
        public List<string> VALUE { get; set; }
    }

    [XmlRoot(ElementName = "LIST_TYPE")]
    public class LIST_TYPE
    {
        [XmlElement(ElementName = "VALUE")]
        public string VALUE { get; set; }
    }

    [XmlRoot(ElementName = "NATIONALITY")]
    public class NATIONALITY
    {
        [XmlElement(ElementName = "VALUE")]
        public List<string> VALUE { get; set; }
    }

    [XmlRoot(ElementName = "TITLE")]
    public class TITLE
    {
        [XmlElement(ElementName = "VALUE")]
        public List<string> VALUE { get; set; }
    }



}
