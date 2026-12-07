using System.Collections.Generic;

namespace RptExtractor.Core.Model {
 public sealed class ReportSpec {
  public string SchemaVersion { get; set; } = "0.3";
  public SourceSpec Source { get; set; } = new SourceSpec();
  public PageSpec Page { get; set; } = new PageSpec();
  public List<SectionSpec> Sections { get; set; } = new List<SectionSpec>();
  public DataDefinitionSpec DataDefinition { get; set; } = new DataDefinitionSpec();
 }
 public sealed class SourceSpec { public string File {get;set;} public string Name {get;set;} public string Engine {get;set;} = "Crystal Reports XI R2"; }
 public sealed class PageSpec { public string PaperSize {get;set;} public string Orientation {get;set;} public int ContentWidth {get;set;} public int ContentHeight {get;set;} public int MarginLeft {get;set;} public int MarginRight {get;set;} public int MarginTop {get;set;} public int MarginBottom {get;set;} }
 public sealed class SectionSpec { public string Name {get;set;} public string Kind {get;set;} public int Height {get;set;} public SectionBehaviorSpec Behavior {get;set;} = new SectionBehaviorSpec(); public ColorSpec Background {get;set;} public List<ObjectSpec> Objects {get;set;} = new List<ObjectSpec>(); }
 public sealed class SectionBehaviorSpec { public bool KeepTogether {get;set;} public bool NewPageAfter {get;set;} public bool NewPageBefore {get;set;} public bool PrintAtBottomOfPage {get;set;} public bool ResetPageNumberAfter {get;set;} public bool Suppress {get;set;} public bool SuppressIfBlank {get;set;} public bool UnderlaySection {get;set;} }
 public sealed class ObjectSpec { public string Name {get;set;} public string Type {get;set;} public BoundsSpec Bounds {get;set;} = new BoundsSpec(); public BindingSpec Binding {get;set;} public string Text {get;set;} public StyleSpec Style {get;set;} = new StyleSpec(); public ObjectBehaviorSpec Behavior {get;set;} = new ObjectBehaviorSpec(); public ValueFormatSpec ValueFormat {get;set;} public IncludeSpec Include {get;set;} public Dictionary<string, object> Extra {get;set;} }
 public sealed class BoundsSpec { public int Left {get;set;} public int Top {get;set;} public int Width {get;set;} public int Height {get;set;} }
 public sealed class BindingSpec { public string Kind {get;set;} public string Name {get;set;} }
 public sealed class StyleSpec { public FontSpec Font {get;set;} public ColorSpec Foreground {get;set;} public BorderSpec Border {get;set;} public string HorizontalAlignment {get;set;} }
 public sealed class FontSpec { public string Family {get;set;} public float SizePt {get;set;} public bool Bold {get;set;} public bool Italic {get;set;} public bool Underline {get;set;} public bool Strikeout {get;set;} }
 public sealed class ColorSpec { public string Hex {get;set;} public int Argb {get;set;} }
 public sealed class BorderSpec { public ColorSpec Background {get;set;} public ColorSpec Color {get;set;} public string Top {get;set;} public string Bottom {get;set;} public string Left {get;set;} public string Right {get;set;} public bool DropShadow {get;set;} }
 public sealed class ObjectBehaviorSpec { public bool CanGrow {get;set;} public bool CloseAtPageBreak {get;set;} public bool KeepTogether {get;set;} public bool Suppress {get;set;} }
 public sealed class ValueFormatSpec { public BooleanFormatSpec Boolean {get;set;} public CommonFormatSpec Common {get;set;} public DateFormatSpec Date {get;set;} public DateTimeFormatSpec DateTime {get;set;} public NumericFormatSpec Numeric {get;set;} public TimeFormatSpec Time {get;set;} }
 public sealed class BooleanFormatSpec { public string OutputType {get;set;} }
 public sealed class CommonFormatSpec { public bool SuppressIfDuplicated {get;set;} public bool UseSystemDefaults {get;set;} }
 public sealed class DateFormatSpec { public string Day {get;set;} public string Month {get;set;} public string Year {get;set;} }
 public sealed class DateTimeFormatSpec { public string Separator {get;set;} }
 public sealed class NumericFormatSpec { public string CurrencySymbolFormat {get;set;} public int DecimalPlaces {get;set;} public bool UseLeadingZero {get;set;} public string NegativeFormat {get;set;} public string RoundingFormat {get;set;} }
 public sealed class TimeFormatSpec { public string AmPmFormat {get;set;} public string AmString {get;set;} public string HourFormat {get;set;} public string HourMinuteSeparator {get;set;} public string MinuteFormat {get;set;} public string MinuteSecondSeparator {get;set;} public string PmString {get;set;} public string SecondFormat {get;set;} public string TimeBase {get;set;} }
 public sealed class IncludeSpec { public string CrystalSubreportName {get;set;} public string Template {get;set;} public string Jinja {get;set;} }
 public sealed class DataDefinitionSpec { public List<FormulaSpec> Formulas {get;set;} = new List<FormulaSpec>(); public List<ParameterSpec> Parameters {get;set;} = new List<ParameterSpec>(); public List<NamedDefinitionSpec> Groups {get;set;} = new List<NamedDefinitionSpec>(); public List<NamedDefinitionSpec> Sorts {get;set;} = new List<NamedDefinitionSpec>(); }
 public sealed class FormulaSpec { public string Name {get;set;} public string Expression {get;set;} }
 public sealed class ParameterSpec { public string Name {get;set;} public string ParameterType {get;set;} public bool AllowMultipleValues {get;set;} }
 public sealed class NamedDefinitionSpec { public string Name {get;set;} public Dictionary<string, object> Properties {get;set;} }
}
