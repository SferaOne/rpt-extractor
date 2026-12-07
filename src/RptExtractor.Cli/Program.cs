using System;
using System.IO;
using RptExtractor.Core.Serialization;
using RptExtractor.Crystal;
namespace RptExtractor.Cli {
 internal static class Program {
  private static int Main(string[] args) {
   if (args.Length == 0 || args[0] == "--help" || args[0] == "-h") { Help(); return 0; }
   try {
    if (args[0] == "extract" && args.Length >= 2) return Extract(args);
    if (args[0] == "extract-dir" && args.Length >= 2) return ExtractDir(args);
    Help(); return 2;
   } catch (Exception ex) { Console.Error.WriteLine(ex); return 1; }
  }
  static int Extract(string[] args) {
   var input=args[1]; var output=Option(args,"-o") ?? Path.ChangeExtension(input,".spec.yaml");
   var spec=new CrystalReportReader().Extract(input); YamlWriter.Write(spec,output); Console.WriteLine("Written: "+Path.GetFullPath(output)); return 0;
  }
  static int ExtractDir(string[] args) {
   var dir=args[1]; var outDir=Option(args,"-o") ?? Path.Combine(dir,"extracted"); Directory.CreateDirectory(outDir);
   foreach(var f in Directory.GetFiles(dir,"*.rpt")) { var o=Path.Combine(outDir,Path.GetFileNameWithoutExtension(f)+".spec.yaml"); try { YamlWriter.Write(new CrystalReportReader().Extract(f),o); Console.WriteLine("OK  "+f); } catch(Exception e){Console.Error.WriteLine("ERR "+f+": "+e.Message);} } return 0;
  }
  static string Option(string[] a,string n){for(int i=0;i<a.Length-1;i++)if(a[i]==n)return a[i+1];return null;}
  static void Help(){Console.WriteLine("RptExtractor extract <file.rpt> [-o output.yaml]\nRptExtractor extract-dir <directory> [-o output-directory]");}
 }
}
