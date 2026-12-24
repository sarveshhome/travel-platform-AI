from dataclasses import dataclass


@dataclass
class IterationResult:
    allowed: bool
    reason: str


class IterationGovernor:
    def __init__(self, limit: int):
        self.limit = limit
        self._count = 0

    def next(self) -> IterationResult:
        if self._count >= self.limit:
            return IterationResult(allowed=False, reason="iteration_limit")
        self._count += 1
        return IterationResult(allowed=True, reason="ok")
