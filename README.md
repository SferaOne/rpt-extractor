# RPT Extractor v0.3

Typed migration extractor for Crystal Reports XI R2 SP6. The output is a compact migration specification intended for subsequent DOCX/XLSX template construction, not a reflection dump of the Crystal object graph.

## Runtime
- Windows
- .NET Framework 4.8, x86
- Crystal Reports XI R2 SP6 runtime
- Visual Studio 2022 or JetBrains Rider

Place the Crystal XI R2 assemblies in `libs/crystal/` as described there.

## Usage
```powershell
RptExtractor.Cli.exe extract .\samples\policy_315_new_blank_092012.rpt -o .\samples\policy.spec.yaml
RptExtractor.Cli.exe extract-dir C:\LegacyReports -o C:\Extracted
```

## v0.3 output
The YAML contains only migration-relevant data:
- page size/orientation/content dimensions/margins;
- sections and section behavior;
- object bounds;
- font, foreground/background, borders, alignment;
- can-grow/keep-together/suppress flags;
- field bindings and number/date/time formats;
- Crystal formulas and parameters;
- subreports mapped to Jinja/DOCX includes.

`SubreportObject` is intentionally not expanded. It becomes an include such as:
```yaml
include:
  crystalSubreportName: insureDocumentInsuredC.rpt
  template: insureDocumentInsuredC.docx
  jinja: '{% include "insureDocumentInsuredC.docx" %}'
```

Generic reflection metadata was removed. This eliminates the `:max-depth`, `:cycle`, `<error: ...>` and duplicated Crystal object graph noise present in v0.2.

## Conditional formatting
XI R2 exposes static `ObjectFormat`/`SectionFormat` values through the Engine API used here. Formula-driven formatting is deliberately not guessed. A later RAS-specific extractor can add explicit conditional expressions when they can be obtained reliably from `ReportClientDocument`.
