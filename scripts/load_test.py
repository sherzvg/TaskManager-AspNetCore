"""
Простой нагрузочный тест GET /api/Tasks при разной конкурентности.
Замеряет латентности p50/p95/p99 и пропускную способность (RPS).
Сохраняет результаты в perf_results.csv.
"""
import time, csv, statistics, urllib3, requests
from concurrent.futures import ThreadPoolExecutor, as_completed
urllib3.disable_warnings(urllib3.exceptions.InsecureRequestWarning)

BASE = "https://localhost:7195"
USERNAME, PASSWORD = "perfuser", "perfpass1"

# 1) Логинимся
token = requests.post(f"{BASE}/api/Auth/login", verify=False,
    json={"username": USERNAME, "password": PASSWORD}).json()["token"]
HEADERS = {"Authorization": f"Bearer {token}"}

def single_request():
    t0 = time.perf_counter()
    r = requests.get(f"{BASE}/api/Tasks", headers=HEADERS, verify=False, timeout=30)
    t1 = time.perf_counter()
    return (t1 - t0) * 1000.0, r.status_code  # ms

def run_load(concurrency: int, total_requests: int = 500):
    latencies, errors = [], 0
    t_start = time.perf_counter()
    with ThreadPoolExecutor(max_workers=concurrency) as pool:
        futures = [pool.submit(single_request) for _ in range(total_requests)]
        for f in as_completed(futures):
            lat, code = f.result()
            if code != 200: errors += 1
            else: latencies.append(lat)
    duration = time.perf_counter() - t_start
    latencies.sort()
    return {
        "concurrency": concurrency,
        "total":       total_requests,
        "errors":      errors,
        "mean_ms":     round(statistics.mean(latencies), 2),
        "p50_ms":      round(statistics.median(latencies), 2),
        "p95_ms":      round(latencies[int(len(latencies)*0.95)], 2),
        "p99_ms":      round(latencies[int(len(latencies)*0.99)], 2),
        "rps":         round(total_requests / duration, 2)
    }

if __name__ == "__main__":
    rows = []
    for c in [1, 5, 10, 25, 50, 100]:
        print(f"Running concurrency={c} ...")
        rows.append(run_load(c, total_requests=500))

    keys = ["concurrency", "total", "errors", "mean_ms", "p50_ms", "p95_ms", "p99_ms", "rps"]
    with open("perf_results.csv", "w", newline="") as f:
        w = csv.DictWriter(f, fieldnames=keys); w.writeheader(); w.writerows(rows)

    print("\n=== Результаты ===")
    for r in rows:
        print(r)
    print("\nСохранено: perf_results.csv")