"""Сидинг тестовых данных для нагрузочного теста."""
import requests, urllib3
urllib3.disable_warnings(urllib3.exceptions.InsecureRequestWarning)

BASE = "https://localhost:7195"  

# Регистрация (если уже есть — игнорируем)
requests.post(f"{BASE}/api/Auth/register", verify=False,
              json={"username": "perfuser", "email": "p@l",
                    "password": "perfpass1", "role": "User"})

login = requests.post(f"{BASE}/api/Auth/login", verify=False,
                     json={"username": "perfuser", "password": "perfpass1"})
token = login.json()["token"]
H = {"Authorization": f"Bearer {token}"}

for i in range(20):
    requests.post(f"{BASE}/api/Tasks", verify=False, headers=H,
        json={"title": f"Task {i}", "description": "perf seed",
              "dueDate": None, "assignedUserId": None})

print("Seed done.")