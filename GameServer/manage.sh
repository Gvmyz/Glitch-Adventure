#!/bin/bash

if [ "$#" -ne 1 ]; then
    echo "Usage: ./manage.sh [dcu|dcd]"
    exit 1
fi

case "$1" in
    dcu)
        echo "Starting Docker Compose in detached mode..."
        docker-compose up -d --build
        ;;
    dcd)
        echo "Stopping Docker Compose..."
        docker-compose down
        ;;
    *)
        echo "Invalid argument! Use 'dcu' to start or 'dcd' to stop."
        exit 1
        ;;
esac