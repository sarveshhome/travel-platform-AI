#!/usr/bin/env bash
set -e

ROOT="$(cd "$(dirname "$0")" && pwd)"
PIDS=()
PYTHON=/opt/homebrew/bin/python3.13

cleanup() {
  echo "\nStopping all services..."
  for pid in "${PIDS[@]}"; do kill "$pid" 2>/dev/null; done
  wait
}
trap cleanup EXIT INT TERM

# --- Backend (.NET) ---
echo "[backend] Starting..."
cd "$ROOT/backend/Travel.Api"
dotnet run &
PIDS+=($!)

# --- MCP Servers (Python) ---
for server in flight hotel car payment notification knowledge; do
  dir="$ROOT/mcp_servers/${server}_server"
  echo "[mcp/$server] Starting..."
  cd "$dir"
  [ ! -d .venv ] && $PYTHON -m venv .venv
  .venv/bin/pip install -q --upgrade pip -r requirements.txt
  .venv/bin/python -m src.server &
  PIDS+=($!)
done

# --- Orchestrator ---
echo "[orchestrator] Starting..."
cd "$ROOT/orchestrator"
[ ! -d .venv ] && $PYTHON -m venv .venv
.venv/bin/pip install -q --upgrade pip -r requirements.txt
.venv/bin/python src/main.py &
PIDS+=($!)

# --- Frontend ---
echo "[frontend] Starting..."
cd "$ROOT/frontend"
[ ! -d node_modules ] && npm install --silent
npm run dev &
PIDS+=($!)

echo ""
echo "All services started:"
echo "  Backend   → http://localhost:5080/swagger"
echo "  Frontend  → http://localhost:5173"
echo ""
echo "Press Ctrl+C to stop all."
wait
