using System.IO;
using RptExtractor.Core.Model;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;
namespace RptExtractor.Core.Serialization {
 public static class YamlWriter {
  public static void Write(ReportSpec spec, string path) {
   var serializer = new SerializerBuilder().WithNamingConvention(CamelCaseNamingConvention.Instance).Build();
   File.WriteAllText(path, serializer.Serialize(spec));
  }
 }
}
