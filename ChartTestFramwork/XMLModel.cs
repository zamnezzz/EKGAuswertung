using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace ChartTestFramwork
{
    internal class XMLModel : IModelLocalData
    {
        private XDocument xmlDoc = new XDocument(new XElement("EKGDaten"));

        private IViewECG viewEKG;
        private IModelECGDevice modelECGDevice;
        private IControllerECG controllerECG;

        public IViewECG ViewEKG { set => viewEKG = value; }
        public IModelECGDevice ModelECGDevice { set => modelECGDevice = value; }
        public IControllerECG ControllerECG { set => controllerECG = value; }

        public List<double> get24hData()
        {
            throw new NotImplementedException();
        }

        public void set24hData(ECGValue aktuellerWert)
        {
            throw new NotImplementedException();
        }

        public void saveLiveData(ECGValue aktuellerWert)
        {
            xmlDoc.Root.Add(new XElement("Messung",
                new XElement("Zeitstempel", aktuellerWert.TimeStamp),
                new XElement("Wert", aktuellerWert.Value)));
            xmlDoc.Save("EKG_Data.xml");
        }
    }
}