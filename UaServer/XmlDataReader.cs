using System.Xml;

public class XmlDataReader

{
    public static (double, double, double) ReadValues(string filePath)

    {
        var doc = new XmlDocument();

        doc.Load(filePath);

        double value1 = double.Parse(doc.SelectSingleNode("/Values/Value1").InnerText);

        double value2 = double.Parse(doc.SelectSingleNode("/Values/Value2").InnerText);

        double value3 = double.Parse(doc.SelectSingleNode("/Values/Value3").InnerText);

        return (value1, value2, value3);

    }

}