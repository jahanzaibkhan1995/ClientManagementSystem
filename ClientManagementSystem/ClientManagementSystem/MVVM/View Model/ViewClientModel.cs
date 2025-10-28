using ClientManagementSystem.MVVM.Class;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ClientManagementSystem.MVVM.View_Model
{
    public class ViewClientModel : INotifyPropertyChanged
    {
        #region Constructor
        public ViewClientModel()
        {
            // Constructor logic can be added here if needed
        }
        #endregion

        #region Boiler Plate
        public event PropertyChangedEventHandler? PropertyChanged;
        #endregion
        //private void ListofClients() 
        //{
        //    if(!File.Exists($"E:\\Technical_Stuff\\Programming\\C sharp\\Client Management system\\ClientHistory.xml"))
            
        //    XDocument doc = XDocument.Load("ClientsHistory.xml");

        //    var clients = doc.Descendants("Client")
        //        .Select(x => new Client
        //        {
        //            Name = (string)x.Element("Name"),
        //            Mobile = (string)x.Element("Mobile")
        //        })
        //        .ToList();

        //}
    }
}
