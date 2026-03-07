from flask import Flask, render_template, request, jsonify
import uuid
from datetime import datetime

app = Flask(__name__)

# In-memory task storage
tasks = []


@app.route("/")
def index():
    return render_template("index.html")


@app.route("/api/tasks", methods=["GET"])
def get_tasks():
    return jsonify(tasks)


@app.route("/api/tasks", methods=["POST"])
def add_task():
    data = request.get_json()
    task = {
        "id": str(uuid.uuid4()),
        "title": data.get("title", ""),
        "completed": False,
        "created_at": datetime.now().strftime("%b %d, %Y %I:%M %p"),
    }
    tasks.append(task)
    return jsonify(task), 201


@app.route("/api/tasks/<task_id>", methods=["PUT"])
def toggle_task(task_id):
    for task in tasks:
        if task["id"] == task_id:
            task["completed"] = not task["completed"]
            return jsonify(task)
    return jsonify({"error": "Task not found"}), 404


@app.route("/api/tasks/<task_id>", methods=["DELETE"])
def delete_task(task_id):
    global tasks
    tasks = [t for t in tasks if t["id"] != task_id]
    return jsonify({"success": True})


if __name__ == "__main__":
    app.run(host="0.0.0.0", port=5000, debug=False)
