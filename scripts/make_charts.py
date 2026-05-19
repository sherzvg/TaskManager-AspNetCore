"""Делает 2 графика для документа КТ 5П: латентность и покрытие."""
import csv
import matplotlib.pyplot as plt

# === График 1: латентности от concurrency ===
conc, p50, p95, p99 = [], [], [], []
with open("perf_results.csv") as f:
    for row in csv.DictReader(f):
        conc.append(int(row["concurrency"]))
        p50.append(float(row["p50_ms"]))
        p95.append(float(row["p95_ms"]))
        p99.append(float(row["p99_ms"]))

plt.figure(figsize=(8, 5))
plt.plot(conc, p50, marker="o", label="p50")
plt.plot(conc, p95, marker="s", label="p95")
plt.plot(conc, p99, marker="^", label="p99")
plt.xlabel("Конкурентность (одновременных клиентов)")
plt.ylabel("Латентность, мс")
plt.title("Рисунок 1 — Латентность GET /api/Tasks при росте конкурентности")
plt.legend(title="Перцентиль")
plt.grid(True, alpha=0.3)
plt.tight_layout()
plt.savefig("chart_latency.png", dpi=150)
plt.close()
print("Сохранено: chart_latency.png")

# === График 2: покрытие тестами по слоям ===
layers, pcts = [], []
with open("coverage_by_layer.csv") as f:
    for row in csv.DictReader(f):
        # Сокращаем имена для оси (убираем общий префикс)
        name = row["layer"].replace("TaskManager.", "")
        layers.append(name)
        pcts.append(float(row["line_pct"]))

plt.figure(figsize=(8, 5))
bars = plt.bar(layers, pcts, color=["#4a90d9", "#7bc77b", "#e8a23e", "#c75450"])
plt.axhline(y=70, color="red", linestyle="--", label="Целевое покрытие 70% (гипотеза)")
for bar, v in zip(bars, pcts):
    plt.text(bar.get_x() + bar.get_width()/2, v + 1, f"{v:.1f}%",
             ha="center", fontsize=10)
plt.xlabel("Слой Clean Architecture")
plt.ylabel("Покрытие строк, %")
plt.title("Рисунок 2 — Покрытие кода модульными тестами по слоям")
plt.ylim(0, 105)
plt.legend()
plt.grid(True, alpha=0.3, axis="y")
plt.tight_layout()
plt.savefig("chart_coverage.png", dpi=150)
plt.close()
print("Сохранено: chart_coverage.png")