import os
from dataclasses import dataclass, field


@dataclass
class Settings:
    backend_url: str = field(default_factory=lambda: os.getenv("BACKEND_URL", "http://localhost:5080"))
    redis_url: str = field(default_factory=lambda: os.getenv("REDIS_URL", "redis://localhost:6379"))
    max_budget: float = field(default_factory=lambda: float(os.getenv("MAX_BUDGET", "5000")))
    max_iterations: int = field(default_factory=lambda: int(os.getenv("MAX_ITERATIONS", "20")))

    @staticmethod
    def build_host():
        from ..host.mcp_host import McpHost
        from ..agents.flight_agent import FlightAgent
        from ..agents.hotel_agent import HotelAgent
        from ..agents.car_agent import CarAgent
        from ..agents.payment_agent import PaymentAgent
        from ..agents.notification_agent import NotificationAgent
        from ..validation.function_validator import FunctionValidator
        from ..saga.coordinator import SagaCoordinator
        from ..governor.budget import BudgetGovernor
        from ..memory.short_term import ShortTermMemory

        cfg = Settings()
        agents = {
            "flight":       FlightAgent(cfg.backend_url),
            "hotel":        HotelAgent(cfg.backend_url),
            "car":          CarAgent(cfg.backend_url),
            "payment":      PaymentAgent(cfg.backend_url),
            "notification": NotificationAgent(cfg.backend_url),
        }
        return McpHost(
            agents=agents,
            validator=FunctionValidator(),
            saga=SagaCoordinator(),
            governor=BudgetGovernor(cfg.max_budget, cfg.max_iterations),
            memory=ShortTermMemory(),
        )
