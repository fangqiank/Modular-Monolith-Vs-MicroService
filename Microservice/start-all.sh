#!/bin/bash
# 启动所有微服务（后台运行）
# 用法: bash start-all.sh
# 停止: bash stop-all.sh

cd "$(dirname "$0")"

echo "Starting Inventory.Api (:5002)..."
dotnet run --project Services/Inventory.Api &
PID_INV=$!

echo "Starting Shipping.Api (:5003)..."
dotnet run --project Services/Shipping.Api &
PID_SHIP=$!

echo "Starting Orders.Api (:5001)..."
dotnet run --project Services/Orders.Api &
PID_ORDER=$!

echo "Waiting for services to be ready..."
sleep 8

echo "Starting ApiGateway (:5000)..."
dotnet run --project ApiGateway &
PID_GW=$!

echo ""
echo "All services running:"
echo "  Gateway:       http://localhost:5000"
echo "  Orders.Api:    http://localhost:5001"
echo "  Inventory.Api: http://localhost:5002"
echo "  Shipping.Api:  http://localhost:5003"
echo ""
echo "PIDs: Inventory=$PID_INV, Shipping=$PID_SHIP, Orders=$PID_ORDER, Gateway=$PID_GW"
echo "Press Ctrl+C to stop all services"

# 保存 PID 到文件供 stop 脚本使用
echo "$PID_INV $PID_SHIP $PID_ORDER $PID_GW" > .pids

# 等待任一进程退出
wait
