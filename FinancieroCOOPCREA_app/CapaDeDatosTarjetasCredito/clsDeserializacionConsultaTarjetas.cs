using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace CapaDeDatosTarjetasCredito
{
    public class clsDeserializacionConsultaTarjetas
    {
        //XmlSerializer serializer = new XmlSerializer(typeof(Envelope));
        //using (StringReader reader = new StringReader(xml))
        //{
        //   var test = (Envelope)serializer.Deserialize(reader);
        //}

        public Root DeserializeData(string sXML)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(Root));

            using (StringReader reader = new StringReader(sXML))
            {
                return (Root)serializer.Deserialize(reader);
            }
        }

        // using System.Xml.Serialization;
        // XmlSerializer serializer = new XmlSerializer(typeof(Root));
        // using (StringReader reader = new StringReader(xml))
        // {
        //    var test = (Root)serializer.Deserialize(reader);
        // }

        [XmlRoot(ElementName = "return")]
        public class Return
        {

            [XmlAttribute(AttributeName = "type")]
            public string Type { get; set; }

            [XmlText]
            public string Text { get; set; }
        }

        [XmlRoot(ElementName = "ConsultaTarjetasResponse")]
        public class ConsultaTarjetasResponse
        {

            [XmlElement(ElementName = "return")]
            public Return Return { get; set; }
        }

        [XmlRoot(ElementName = "Body")]
        public class Body
        {

            [XmlElement(ElementName = "ConsultaTarjetasResponse")]
            public ConsultaTarjetasResponse ConsultaTarjetasResponse { get; set; }
        }

        [XmlRoot(ElementName = "Root")]
        public class Root
        {

            [XmlElement(ElementName = "Body")]
            public Body Body { get; set; }

            /*[XmlAttribute(AttributeName = "xsi")]
            public string Xsi { get; set; }

            [XmlText]
            public string Text { get; set; }*/
        }


    }
}
