using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Reflection;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using RptExtractor.Core.Model;

namespace RptExtractor.Crystal {
 public sealed class CrystalReportReader {
  public ReportSpec Extract(string path) {
   if (!File.Exists(path)) throw new FileNotFoundException("RPT not found", path);
   var spec = new ReportSpec();
   spec.Source.File = Path.GetFullPath(path); spec.Source.Name = Path.GetFileNameWithoutExtension(path);
   using (var report = new ReportDocument()) {
    report.Load(path, OpenReportMethod.OpenReportByTempCopy);
    ExtractPage(report, spec.Page);
    ExtractDataDefinition(report, spec.DataDefinition);
    foreach (Section section in report.ReportDefinition.Sections) spec.Sections.Add(ExtractSection(section));
    report.Close();
   }
   return spec;
  }

  private static void ExtractPage(ReportDocument report, PageSpec page) {
   var po = report.PrintOptions;
   page.PaperSize = Get(po, "PaperSize", ""); page.Orientation = Get(po, "PaperOrientation", "");
   page.ContentWidth = Get(po, "PageContentWidth", 0); page.ContentHeight = Get(po, "PageContentHeight", 0);
   var margins = TryGet(po, "PageMargins");
   if (margins != null) { page.MarginLeft=Get(margins,"leftMargin",Get(margins,"LeftMargin",0)); page.MarginRight=Get(margins,"rightMargin",Get(margins,"RightMargin",0)); page.MarginTop=Get(margins,"topMargin",Get(margins,"TopMargin",0)); page.MarginBottom=Get(margins,"bottomMargin",Get(margins,"BottomMargin",0)); }
  }

  private static SectionSpec ExtractSection(Section section) {
   var sf = section.SectionFormat;
   var s = new SectionSpec { Name=section.Name, Kind=section.Kind.ToString(), Height=section.Height,
    Background=ColorOf(TryGet(sf,"BackgroundColor")), Behavior = new SectionBehaviorSpec {
     KeepTogether=Get(sf,"EnableKeepTogether",false), NewPageAfter=Get(sf,"EnableNewPageAfter",false), NewPageBefore=Get(sf,"EnableNewPageBefore",false),
     PrintAtBottomOfPage=Get(sf,"EnablePrintAtBottomOfPage",false), ResetPageNumberAfter=Get(sf,"EnableResetPageNumberAfter",false), Suppress=Get(sf,"EnableSuppress",false),
     SuppressIfBlank=Get(sf,"EnableSuppressIfBlank",false), UnderlaySection=Get(sf,"EnableUnderlaySection",false) } };
   foreach (ReportObject obj in section.ReportObjects) s.Objects.Add(ExtractObject(obj));
   return s;
  }

  private static ObjectSpec ExtractObject(ReportObject obj) {
   var o = new ObjectSpec { Name=obj.Name, Type=obj.Kind.ToString(), Bounds=new BoundsSpec {Left=obj.Left,Top=obj.Top,Width=obj.Width,Height=obj.Height} };
   o.Style.Foreground = ColorOf(TryGet(obj,"Color")); o.Style.Font = FontOf(TryGet(obj,"Font")); o.Style.Border = BorderOf(TryGet(obj,"Border"));
   var of = obj.ObjectFormat; o.Style.HorizontalAlignment=Get(of,"HorizontalAlignment","");
   o.Behavior = new ObjectBehaviorSpec { CanGrow=Get(of,"EnableCanGrow",false), CloseAtPageBreak=Get(of,"EnableCloseAtPageBreak",false), KeepTogether=Get(of,"EnableKeepTogether",false), Suppress=Get(of,"EnableSuppress",false) };
   if (obj is TextObject t) o.Text=t.Text;
   if (obj is FieldObject f) { o.Binding=BindingOf(f); o.ValueFormat=ValueFormatOf(f.FieldFormat); }
   if (obj is SubreportObject sr) { var b=Path.GetFileNameWithoutExtension(sr.SubreportName); o.Include=new IncludeSpec {CrystalSubreportName=sr.SubreportName,Template=b+".docx",Jinja="{% include \""+b+".docx\" %}"}; }
   if (obj is PictureObject || obj is LineObject || obj is BoxObject) o.Extra = ExtractSimpleExtra(obj);
   return o;
  }

  private static BindingSpec BindingOf(FieldObject f) {
   try { var ds=f.DataSource; if(ds==null)return null; var name=Get(ds,"FormulaName",""); var kind=ds.GetType().Name; return new BindingSpec {Kind=kind,Name=name}; } catch { return null; }
  }
  private static FontSpec FontOf(object v) { var f=v as Font; return f==null?null:new FontSpec {Family=f.FontFamily.Name,SizePt=f.SizeInPoints,Bold=f.Bold,Italic=f.Italic,Underline=f.Underline,Strikeout=f.Strikeout}; }
  private static ColorSpec ColorOf(object v) { if(!(v is Color))return null; var c=(Color)v; return new ColorSpec {Hex=$"#{c.R:X2}{c.G:X2}{c.B:X2}",Argb=c.ToArgb()}; }
  private static BorderSpec BorderOf(object b) { if(b==null)return null; return new BorderSpec {Background=ColorOf(TryGet(b,"BackgroundColor")),Color=ColorOf(TryGet(b,"BorderColor")),Top=Get(b,"TopLineStyle",""),Bottom=Get(b,"BottomLineStyle",""),Left=Get(b,"LeftLineStyle",""),Right=Get(b,"RightLineStyle",""),DropShadow=Get(b,"HasDropShadow",false)}; }
  private static ValueFormatSpec ValueFormatOf(object ff) { if(ff==null)return null; var v=new ValueFormatSpec(); var b=TryGet(ff,"BooleanFormat"); if(b!=null)v.Boolean=new BooleanFormatSpec{OutputType=Get(b,"OutputType","")}; var c=TryGet(ff,"CommonFormat"); if(c!=null)v.Common=new CommonFormatSpec{SuppressIfDuplicated=Get(c,"EnableSuppressIfDuplicated",false),UseSystemDefaults=Get(c,"EnableUseSystemDefaults",false)}; var d=TryGet(ff,"DateFormat"); if(d!=null)v.Date=new DateFormatSpec{Day=Get(d,"DayFormat",""),Month=Get(d,"MonthFormat",""),Year=Get(d,"YearFormat","")}; var dt=TryGet(ff,"DateTimeFormat"); if(dt!=null)v.DateTime=new DateTimeFormatSpec{Separator=Get(dt,"DateTimeSeparator","")}; var n=TryGet(ff,"NumericFormat"); if(n!=null)v.Numeric=new NumericFormatSpec{CurrencySymbolFormat=Get(n,"CurrencySymbolFormat",""),DecimalPlaces=Get(n,"DecimalPlaces",0),UseLeadingZero=Get(n,"EnableUseLeadingZero",false),NegativeFormat=Get(n,"NegativeFormat",""),RoundingFormat=Get(n,"RoundingFormat","")}; var t=TryGet(ff,"TimeFormat"); if(t!=null)v.Time=new TimeFormatSpec{AmPmFormat=Get(t,"AMPMFormat",""),AmString=Get(t,"AMString",""),HourFormat=Get(t,"HourFormat",""),HourMinuteSeparator=Get(t,"HourMinuteSeparator",""),MinuteFormat=Get(t,"MinuteFormat",""),MinuteSecondSeparator=Get(t,"MinuteSecondSeparator",""),PmString=Get(t,"PMString",""),SecondFormat=Get(t,"SecondFormat",""),TimeBase=Get(t,"TimeBase","")}; return v; }
  private static Dictionary<string,object> ExtractSimpleExtra(object obj) { var d=new Dictionary<string,object>(); foreach(var n in new[]{"LineStyle","LineThickness","ExtendToBottomOfSection","GraphicLocationFormula"}) {var v=TryGet(obj,n);if(v!=null)d[n]=v.GetType().IsEnum?v.ToString():v;} return d.Count==0?null:d; }

  private static void ExtractDataDefinition(ReportDocument report, DataDefinitionSpec d) {
   foreach(FormulaFieldDefinition x in report.DataDefinition.FormulaFields)d.Formulas.Add(new FormulaSpec{Name=x.Name,Expression=x.Text});
   foreach(ParameterFieldDefinition x in report.DataDefinition.ParameterFields)d.Parameters.Add(new ParameterSpec{Name=x.Name,ParameterType=Get(x,"ParameterValueType",""),AllowMultipleValues=Get(x,"EnableAllowMultipleValue",Get(x,"EnableAllowMultipleValues",false))});
   foreach(Group x in report.DataDefinition.Groups)d.Groups.Add(new NamedDefinitionSpec{Name=Get(x,"Name",x.ToString()),Properties=Pick(x,"ConditionField","GroupOptions")});
   foreach(SortField x in report.DataDefinition.SortFields)d.Sorts.Add(new NamedDefinitionSpec{Name=Get(x,"Name",x.ToString()),Properties=Pick(x,"Field","SortDirection")});
  }
  private static Dictionary<string,object> Pick(object x, params string[] names) { var d=new Dictionary<string,object>(); foreach(var n in names){var v=TryGet(x,n);if(v!=null)d[n]=v.GetType().IsEnum?v.ToString():v.ToString();} return d.Count==0?null:d; }
  private static object TryGet(object target,string name) { if(target==null)return null; try {var p=target.GetType().GetProperty(name,BindingFlags.Public|BindingFlags.Instance|BindingFlags.IgnoreCase);return p==null?null:p.GetValue(target,null);} catch{return null;} }
  private static T Get<T>(object target,string name,T fallback) { var v=TryGet(target,name); if(v==null)return fallback; try {if(typeof(T)==typeof(string))return (T)(object)v.ToString(); return (T)Convert.ChangeType(v,typeof(T));} catch{return fallback;} }
 }
}
