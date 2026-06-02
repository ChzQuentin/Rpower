using System.Runtime.Serialization;
using RPower.Lib.Model;
using System.Xml;

Game g = new Game(["Axel","Quentin"], false);

string xmlFile = Path.Combine("XML", "rpower.xml");

var serializer = new DataContractSerializer(typeof(Game));

using (Stream s = File.Create(xmlFile))
{
    serializer.WriteObject(s, g);
}
