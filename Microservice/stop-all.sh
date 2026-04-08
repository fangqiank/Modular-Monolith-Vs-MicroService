#!/bin/bash
# 停止所有微服务
# 用法: bash stop-all.sh

cd "$(dirname "$0")"

if [ -f .pids ]; then
    PIDS=$(cat .pids)
    echo "Stopping services: $PIDS"
    for pid in $PIDS; do
        kill "$pid" 2>/dev/null
    done
    rm .pids
    echo "All services stopped."
else
    echo "No .pids file found. Killing by port..."
    for port in 5000 5001 5002 5003; do
        pid=$(lsof -ti:$port 2>/dev/null || true)
        if [ -n "$pid" ]; then
            kill $pid 2>/dev/null
            echo "  Killed process on :$port (PID: $pid)"
        fi
    done
fi
