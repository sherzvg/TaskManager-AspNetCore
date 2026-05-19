"""Парсит Summary.json от ReportGenerator и сохраняет coverage_by_layer.csv"""
import json, csv

with open("../TestResults/CoverageReport/Summary.json") as f:
    data = json.load(f)

rows = []
for asm in data.get("coverage", {}).get("assemblies", []):
    rows.append({
        "layer": asm["name"],
        "lines_covered": asm["coveredlines"],
        "lines_total":   asm["coverablelines"],
        "line_pct":      round(asm["coveredlines"] / asm["coverablelines"] * 100, 1)
                          if asm["coverablelines"] > 0 else 0.0,
        "branch_pct":    asm.get("branchcoverage", 0.0)
    })

with open("coverage_by_layer.csv", "w", newline="") as f:
    w = csv.DictWriter(f, fieldnames=["layer","lines_covered","lines_total","line_pct","branch_pct"])
    w.writeheader(); w.writerows(rows)

print("\nПокрытие по сборкам:")
for r in rows: print(r)