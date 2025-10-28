using System;
using System.Xml.Serialization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClientManagementSystem.MVVM.Class
{
        [Serializable]
        public class Client
        {
            [XmlElement("ID")]
            public string ID { get; set; }
            
            [XmlElement("Name")]
            public string Name { get; set; }

            [XmlElement("FatherName")]
            public string FatherName { get; set; }

            [XmlElement("Address")]
            public string Address { get; set; }

            [XmlElement("Gender")]
            public string Gender { get; set; }

            [XmlElement("Mobile")]
            public double Mobile { get; set; }

            [XmlElement("DateOfBirth")]
            public string DateOfBirth { get; set; }

            [XmlElement("Age")]
            public int Age { get; set; }



    }
   

}
