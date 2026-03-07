"""
System Monitor CLI — A non-web Python app that runs inside Docker.
Periodically logs system information to the console.
View output with: docker logs sysmonitor-app
"""

import platform
import time
import os
import random
from datetime import datetime


def get_system_info():
    """Gather system information."""
    return {
        "hostname": platform.node(),
        "os": platform.system(),
        "os_version": platform.version(),
        "architecture": platform.machine(),
        "python_version": platform.python_version(),
        "processor": platform.processor() or "N/A",
    }


def get_container_info():
    """Gather Docker container environment info."""
    return {
        "container_id": os.environ.get("HOSTNAME", "unknown"),
        "user": os.environ.get("USER", os.environ.get("USERNAME", "unknown")),
        "working_dir": os.getcwd(),
        "path": os.environ.get("PATH", "N/A")[:80] + "...",
    }


def simulate_cpu_usage():
    """Simulate a CPU usage reading."""
    return round(random.uniform(5.0, 65.0), 1)


def simulate_memory_usage():
    """Simulate memory usage readings."""
    total = 512  # MB (simulated container memory)
    used = round(random.uniform(80, 350), 1)
    return {"total_mb": total, "used_mb": used, "percent": round(used / total * 100, 1)}


def print_banner():
    """Display the app banner."""
    banner = """
╔══════════════════════════════════════════════════════╗
║             SYSTEM MONITOR CLI                       ║
║          Running inside Docker Container             ║
╚══════════════════════════════════════════════════════╝
    """
    print(banner)


def print_separator():
    print("─" * 55)


def print_system_report():
    """Print a full system report."""
    now = datetime.now().strftime("%Y-%m-%d %H:%M:%S")
    sys_info = get_system_info()
    container_info = get_container_info()
    cpu = simulate_cpu_usage()
    mem = simulate_memory_usage()

    print_separator()
    print(f"Report Time: {now}")
    print_separator()

    print("\nSystem Information:")
    print(f"   Hostname     : {sys_info['hostname']}")
    print(f"   OS           : {sys_info['os']}")
    print(f"   Architecture : {sys_info['architecture']}")
    print(f"   Python       : {sys_info['python_version']}")

    print("\nContainer Info:")
    print(f"   Container ID : {container_info['container_id']}")
    print(f"   User         : {container_info['user']}")
    print(f"   Working Dir  : {container_info['working_dir']}")

    print("\nResource Usage:")

    # CPU bar
    cpu_bar_len = int(cpu / 100 * 30)
    cpu_bar = "█" * cpu_bar_len + "░" * (30 - cpu_bar_len)
    print(f"   CPU    [{cpu_bar}] {cpu}%")

    # Memory bar
    mem_bar_len = int(mem["percent"] / 100 * 30)
    mem_bar = "█" * mem_bar_len + "░" * (30 - mem_bar_len)
    print(f"   Memory [{mem_bar}] {mem['percent']}%")
    print(f"           {mem['used_mb']}MB / {mem['total_mb']}MB")

    print()


def main():
    """Main loop — prints system report every 10 seconds."""
    print_banner()

    info = get_system_info()
    print(f"Monitor started on {info['os']} ({info['architecture']})")
    print(f"   Python {info['python_version']}")
    print(f"   Reporting interval: 10 seconds\n")

    report_count = 0
    try:
        while True:
            report_count += 1
            print(f"[Report #{report_count}]")
            print_system_report()
            time.sleep(10)
    except KeyboardInterrupt:
        print("\nMonitor stopped. Goodbye!")


if __name__ == "__main__":
    main()
