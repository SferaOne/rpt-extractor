using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection;

namespace RptExtractor.Crystal {
 internal static class SafeReflection {
  public static object DumpValue(object target, int depth = 0, int maxDepth = 5, HashSet<object> visited = null) {
   if (target == null) return null;
   var t = target.GetType();
   if (IsScalar(t, target)) return Scalar(target);
   if (depth >= maxDepth) return $"<{t.FullName}:max-depth>";
   visited = visited ?? new HashSet<object>(ReferenceEqualityComparer.Instance);
   if (!t.IsValueType && !visited.Add(target)) return $"<{t.FullName}:cycle>";

   if (target is Font f) return new Dictionary<string, object> {
    ["family"] = f.FontFamily.Name, ["sizePt"] = f.SizeInPoints,
    ["bold"] = f.Bold, ["italic"] = f.Italic, ["underline"] = f.Underline,
    ["strikeout"] = f.Strikeout, ["style"] = f.Style.ToString(), ["unit"] = f.Unit.ToString()
   };
   if (target is Color c) return ColorValue(c);
   if (target is IEnumerable enumerable && !(target is string)) {
    var list = new List<object>(); var n = 0;
    foreach (var item in enumerable) { if (n++ >= 500) { list.Add("<truncated>"); break; } list.Add(DumpValue(item, depth+1, maxDepth, visited)); }
    return list;
   }

   var result = new Dictionary<string, object>();
   result["$type"] = t.FullName;
   foreach (var p in t.GetProperties(BindingFlags.Instance | BindingFlags.Public)) {
    if (!p.CanRead || p.GetIndexParameters().Length != 0) continue;
    try { result[p.Name] = DumpValue(p.GetValue(target, null), depth+1, maxDepth, visited); }
    catch (Exception ex) { result[p.Name] = $"<error: {ex.GetBaseException().Message}>"; }
   }
   return result;
  }

  public static Dictionary<string, object> Dump(object target, int maxDepth = 5) {
   var v = DumpValue(target, 0, maxDepth) as Dictionary<string, object>;
   return v ?? new Dictionary<string, object> { ["value"] = DumpValue(target, 0, maxDepth) };
  }

  private static bool IsScalar(Type t, object v) => t.IsPrimitive || t.IsEnum || v is string || v is decimal || v is DateTime || v is TimeSpan || v is Guid;
  private static object Scalar(object v) { if (v == null) return null; var t=v.GetType(); return t.IsEnum ? v.ToString() : v; }
  private static object ColorValue(Color c) => new Dictionary<string, object> { ["hex"]=$"#{c.R:X2}{c.G:X2}{c.B:X2}", ["argb"]=c.ToArgb(), ["name"]=c.IsNamedColor ? c.Name : null };

  private sealed class ReferenceEqualityComparer : IEqualityComparer<object> {
   public static readonly ReferenceEqualityComparer Instance = new ReferenceEqualityComparer();
   public new bool Equals(object x, object y) => ReferenceEquals(x,y);
   public int GetHashCode(object obj) => System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(obj);
  }
 }
}
