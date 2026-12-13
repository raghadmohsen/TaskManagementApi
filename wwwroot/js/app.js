const API = "/api/tasks";

const form = document.querySelector("#task-form");
const list = document.querySelector("#task-list");
const titleInput = document.querySelector("#title");
const message = document.querySelector("#message");

// GET - Load Tasks
async function loadTasks() {
    const response = await fetch(API);
    const tasks = await response.json();

    renderTasks(tasks);
}

// Render Tasks
function renderTasks(tasks) {

    list.innerHTML = "";

    // Calculate statistics
    const total = tasks.length;

    const completed = tasks.filter(
        task => task.isCompleted
    ).length;

    const active = total - completed;

    // Update statistics
    document.querySelector("#total-count")
        .textContent = total;

    document.querySelector("#active-count")
        .textContent = active;

    document.querySelector("#completed-count")
        .textContent = completed;

    document.querySelector("#task-count")
        .textContent = `${total} tasks`;

    // Render task list
    for (const task of tasks) {

        const li = document.createElement("li");

        const indicator = document.createElement("button");
        indicator.type = "button";
        indicator.className = "task-indicator";
        indicator.textContent = task.isCompleted ? "✓" : "";
        indicator.addEventListener("click", () => {
            updateTask(task);
        });

        const title = document.createElement("span");
        title.className = "task-title";
        title.textContent = task.title;

        const status = document.createElement("span");
        status.className = "task-status";
        status.textContent = task.isCompleted
            ? "Completed"
            : "In progress";

        if (task.isCompleted) {
            li.classList.add("done");
        }

        const del = document.createElement("button");
        del.type = "button";
        del.className = "delete-button";
        del.textContent = "Delete";
        del.addEventListener("click", () => {
            deleteTask(task.id);
        });

        li.appendChild(indicator);
        li.appendChild(title);
        li.appendChild(status);
        li.appendChild(del);
        list.appendChild(li);
    }
}

// POST - Add Task
async function addTask(title) {
    await fetch(API, {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify({ title })
    });

    await loadTasks();
}
//JSON.stringify() : JavaScript Object → JSON Text
// response.json()  : JSON Text → JavaScript Object

// PUT - Update Task
async function updateTask(task) {
    await fetch(`${API}/${task.id}`, {
        method: "PUT",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify({
            title: task.title,
            isCompleted: !task.isCompleted,
            priority: task.priority,
            categoryId: task.categoryId,
            dueDate: task.dueDate
        })
    });

    await loadTasks();
}

// DELETE - Delete Task
async function deleteTask(id) {

    if (!confirm("Delete this task?")) return;

    await fetch(`${API}/${id}`, {
        method: "DELETE"
    });

    await loadTasks();
}

// Handle Form Submission
form.addEventListener("submit", async (event) => {
    event.preventDefault();

    await addTask(titleInput.value);

    form.reset();
});

// Load Tasks on Page Load
document.addEventListener("DOMContentLoaded", loadTasks);
