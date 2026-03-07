# Use official Python slim image
FROM python:3.12-slim

# Set working directory
WORKDIR /app

# Copy application code
COPY monitor.py .

# Run the monitor (no web server, just CLI output)
CMD ["python", "-u", "monitor.py"]
