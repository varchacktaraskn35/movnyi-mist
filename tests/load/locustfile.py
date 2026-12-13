"""Стрес-тест «Мовного мосту» (ПЗ 24).

Запускати ТІЛЬКИ на власному локальному стеку (docker compose up), не на Render:
    locust -f tests/load/locustfile.py --host http://localhost:8080
і відкрити http://localhost:8089.
"""
import os
import random

from locust import HttpUser, between, task

# Front-end (nginx) працює на іншому порту, ніж API
WEB_URL = os.getenv("WEB_URL", "http://localhost:5173")
LEVELS = ["A1", "A2"]


class Learner(HttpUser):
    """Гість: відкриває головну сторінку, потім завантажує рівні й модулі через API."""

    wait_time = between(1, 2)

    def on_start(self):
        # Головна сторінка (index.html від nginx)
        self.client.get(f"{WEB_URL}/", name="WEB /")

    @task(3)
    def situations(self):
        self.client.get(f"/api/situations?level={random.choice(LEVELS)}", name="/api/situations?level=[code]")

    @task(1)
    def levels(self):
        self.client.get("/api/levels", name="/api/levels")

    @task(1)
    def home_page(self):
        self.client.get(f"{WEB_URL}/", name="WEB /")
