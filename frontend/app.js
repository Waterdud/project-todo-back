// API Configuration
const API_BASE_URL = 'http://localhost:5249';

// State Management
let currentUser = null;
let authToken = null;
let allTasks = [];
let currentEditingTask = null;

// DOM Elements
const authSection = document.getElementById('authSection');
const appSection = document.getElementById('appSection');
const loginForm = document.getElementById('loginFormElement');
const registerForm = document.getElementById('registerFormElement');
const showRegisterLink = document.getElementById('showRegister');
const showLoginLink = document.getElementById('showLogin');
const logoutBtn = document.getElementById('logoutBtn');
const userEmailSpan = document.getElementById('userEmail');
const tasksContainer = document.getElementById('tasksContainer');
const addTaskBtn = document.getElementById('addTaskBtn');
const taskModal = document.getElementById('taskModal');
const taskForm = document.getElementById('taskForm');
const searchInput = document.getElementById('searchInput');
const filterStatus = document.getElementById('filterStatus');
const sortBy = document.getElementById('sortBy');
const sortOrder = document.getElementById('sortOrder');
const emptyState = document.getElementById('emptyState');
const loadingState = document.getElementById('loadingState');

// ==================== Initialization ====================
document.addEventListener('DOMContentLoaded', () => {
    checkAuth();
    setupEventListeners();
});

function setupEventListeners() {
    // Auth form switching
    showRegisterLink.addEventListener('click', (e) => {
        e.preventDefault();
        document.getElementById('loginForm').style.display = 'none';
        document.getElementById('registerForm').style.display = 'block';
    });

    showLoginLink.addEventListener('click', (e) => {
        e.preventDefault();
        document.getElementById('registerForm').style.display = 'none';
        document.getElementById('loginForm').style.display = 'block';
    });

    // Auth forms
    loginForm.addEventListener('submit', handleLogin);
    registerForm.addEventListener('submit', handleRegister);
    logoutBtn.addEventListener('click', handleLogout);

    // Task management
    addTaskBtn.addEventListener('click', () => openTaskModal());
    taskForm.addEventListener('submit', handleTaskSubmit);

    // Modal close
    document.querySelectorAll('.close-modal, .cancel-modal').forEach(btn => {
        btn.addEventListener('click', closeTaskModal);
    });

    // Click outside modal to close
    taskModal.addEventListener('click', (e) => {
        if (e.target === taskModal) closeTaskModal();
    });

    // Search and filters
    searchInput.addEventListener('input', debounce(handleSearch, 300));
    filterStatus.addEventListener('change', loadTasks);
    sortBy.addEventListener('change', loadTasks);
    sortOrder.addEventListener('change', loadTasks);
}

// ==================== Authentication ====================
function checkAuth() {
    const token = localStorage.getItem('authToken');
    const user = localStorage.getItem('currentUser');

    if (token && user) {
        authToken = token;
        currentUser = JSON.parse(user);
        showApp();
        loadTasks();
    } else {
        showAuth();
    }
}

async function handleLogin(e) {
    e.preventDefault();
    
    const email = document.getElementById('loginEmail').value;
    const password = document.getElementById('loginPassword').value;

    try {
        const response = await fetch(`${API_BASE_URL}/auth/login`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ email, password })
        });

        if (!response.ok) {
            throw new Error('Vale e-post või parool');
        }

        const data = await response.json();
        authToken = data.token;
        currentUser = data.user;

        localStorage.setItem('authToken', authToken);
        localStorage.setItem('currentUser', JSON.stringify(currentUser));

        showToast('Sisselogimine õnnestus!', 'success');
        showApp();
        loadTasks();
    } catch (error) {
        showToast(error.message, 'error');
    }
}

async function handleRegister(e) {
    e.preventDefault();
    
    const email = document.getElementById('registerEmail').value;
    const password = document.getElementById('registerPassword').value;
    const passwordConfirm = document.getElementById('registerPasswordConfirm').value;

    if (password !== passwordConfirm) {
        showToast('Paroolid ei kattu!', 'error');
        return;
    }

    try {
        const response = await fetch(`${API_BASE_URL}/auth/register`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ email, password })
        });

        if (!response.ok) {
            const error = await response.json();
            throw new Error(error.message || 'E-post on juba kasutusel');
        }

        const data = await response.json();
        authToken = data.token;
        currentUser = data.user;

        localStorage.setItem('authToken', authToken);
        localStorage.setItem('currentUser', JSON.stringify(currentUser));

        showToast('Registreerimine õnnestus!', 'success');
        showApp();
        loadTasks();
    } catch (error) {
        showToast(error.message, 'error');
    }
}

function handleLogout() {
    localStorage.removeItem('authToken');
    localStorage.removeItem('currentUser');
    authToken = null;
    currentUser = null;
    allTasks = [];
    showAuth();
    showToast('Oled välja loginud', 'info');
}

function showAuth() {
    authSection.style.display = 'flex';
    appSection.style.display = 'none';
    loginForm.reset();
    registerForm.reset();
}

function showApp() {
    authSection.style.display = 'none';
    appSection.style.display = 'flex';
    userEmailSpan.textContent = currentUser.email;
}

// ==================== Tasks Management ====================
async function loadTasks() {
    showLoading();

    try {
        const status = filterStatus.value;
        const sort = sortBy.value;
        const order = sortOrder.value;
        
        const params = new URLSearchParams({
            sortBy: sort,
            order: order
        });

        const response = await fetch(`${API_BASE_URL}/tasks?${params}`, {
            headers: { 'Authorization': `Bearer ${authToken}` }
        });

        if (!response.ok) throw new Error('Viga ülesannete laadimisel');

        allTasks = await response.json();
        
        // Apply status filter
        let filteredTasks = allTasks;
        if (status) {
            filteredTasks = allTasks.filter(task => task.status === status);
        }

        renderTasks(filteredTasks);
        updateStatistics();
    } catch (error) {
        showToast('Viga ülesannete laadimisel: ' + error.message, 'error');
        hideLoading();
    }
}

function renderTasks(tasks) {
    hideLoading();
    
    if (tasks.length === 0) {
        tasksContainer.innerHTML = '';
        emptyState.style.display = 'flex';
        return;
    }

    emptyState.style.display = 'none';
    tasksContainer.innerHTML = tasks.map(task => createTaskCard(task)).join('');
}

function createTaskCard(task) {
    const deadline = new Date(task.deadline);
    const isOverdue = deadline < new Date() && task.status !== 'completed';
    const formattedDeadline = formatDate(deadline);
    
    const typeLabels = {
        'homework': 'Kodutöö',
        'essay': 'Essee',
        'practical': 'Praktiline töö',
        'exam': 'Eksam',
        'project': 'Projekt',
        'presentation': 'Esitlus',
        'lab': 'Laborant'
    };

    const statusLabels = {
        'pending': 'Ootel',
        'in-progress': 'Pooleli',
        'completed': 'Valmis'
    };

    return `
        <div class="task-card status-${task.status}" data-id="${task.id}">
            <div class="task-header">
                <div>
                    <div class="task-title">${escapeHtml(task.title)}</div>
                    <div class="task-subject">${escapeHtml(task.subject)}</div>
                </div>
                <div class="task-actions">
                    <button class="task-action-btn edit" onclick="editTask(${task.id})" title="Muuda">
                        <i class="fas fa-edit"></i>
                    </button>
                    <button class="task-action-btn delete" onclick="deleteTask(${task.id})" title="Kustuta">
                        <i class="fas fa-trash"></i>
                    </button>
                </div>
            </div>
            <div class="task-meta">
                <span class="task-badge type">
                    <i class="fas fa-book"></i> ${typeLabels[task.type] || task.type}
                </span>
                <span class="task-badge status status-${task.status}">
                    <i class="fas fa-circle"></i> ${statusLabels[task.status] || task.status}
                </span>
            </div>
            ${task.description ? `<div class="task-description">${escapeHtml(task.description)}</div>` : ''}
            <div class="task-deadline ${isOverdue ? 'overdue' : ''}">
                <i class="fas fa-clock"></i>
                <span>${formattedDeadline}</span>
                ${isOverdue ? '<strong>(Tähtaeg möödas!)</strong>' : ''}
            </div>
        </div>
    `;
}

async function handleTaskSubmit(e) {
    e.preventDefault();

    const taskData = {
        title: document.getElementById('taskTitle').value,
        description: document.getElementById('taskDescription').value,
        deadline: new Date(document.getElementById('taskDeadline').value).toISOString(),
        subject: document.getElementById('taskSubject').value,
        type: document.getElementById('taskType').value,
        status: document.getElementById('taskStatus').value,
        comments: document.getElementById('taskComments').value
    };

    try {
        const taskId = document.getElementById('taskId').value;
        const url = taskId 
            ? `${API_BASE_URL}/tasks/${taskId}` 
            : `${API_BASE_URL}/tasks`;
        const method = taskId ? 'PUT' : 'POST';

        const response = await fetch(url, {
            method: method,
            headers: {
                'Content-Type': 'application/json',
                'Authorization': `Bearer ${authToken}`
            },
            body: JSON.stringify(taskData)
        });

        if (!response.ok) throw new Error('Viga ülesande salvestamisel');

        showToast(taskId ? 'Ülesanne uuendatud!' : 'Ülesanne loodud!', 'success');
        closeTaskModal();
        loadTasks();
    } catch (error) {
        showToast(error.message, 'error');
    }
}

function openTaskModal(task = null) {
    currentEditingTask = task;
    
    if (task) {
        document.getElementById('modalTitle').textContent = 'Muuda ülesannet';
        document.getElementById('taskId').value = task.id;
        document.getElementById('taskTitle').value = task.title;
        document.getElementById('taskDescription').value = task.description;
        document.getElementById('taskSubject').value = task.subject;
        document.getElementById('taskType').value = task.type;
        document.getElementById('taskStatus').value = task.status;
        document.getElementById('taskComments').value = task.comments;
        
        // Format datetime-local
        const deadline = new Date(task.deadline);
        const offset = deadline.getTimezoneOffset() * 60000;
        const localDeadline = new Date(deadline - offset).toISOString().slice(0, 16);
        document.getElementById('taskDeadline').value = localDeadline;
    } else {
        document.getElementById('modalTitle').textContent = 'Uus ülesanne';
        taskForm.reset();
        document.getElementById('taskId').value = '';
    }

    taskModal.classList.add('active');
}

function closeTaskModal() {
    taskModal.classList.remove('active');
    taskForm.reset();
    currentEditingTask = null;
}

async function editTask(id) {
    const task = allTasks.find(t => t.id === id);
    if (task) {
        openTaskModal(task);
    }
}

async function deleteTask(id) {
    if (!confirm('Kas oled kindel, et soovid selle ülesande kustutada?')) {
        return;
    }

    try {
        const response = await fetch(`${API_BASE_URL}/tasks/${id}`, {
            method: 'DELETE',
            headers: { 'Authorization': `Bearer ${authToken}` }
        });

        if (!response.ok) throw new Error('Viga ülesande kustutamisel');

        showToast('Ülesanne kustutatud!', 'success');
        loadTasks();
    } catch (error) {
        showToast(error.message, 'error');
    }
}

async function handleSearch(e) {
    const query = e.target.value.trim();

    if (query.length === 0) {
        loadTasks();
        return;
    }

    if (query.length < 2) {
        return; // Vähemalt 2 tähemärki otsinguks
    }

    showLoading();

    try {
        const response = await fetch(`${API_BASE_URL}/tasks/search?q=${encodeURIComponent(query)}`, {
            headers: { 'Authorization': `Bearer ${authToken}` }
        });

        if (!response.ok) throw new Error('Viga otsimisel');

        const tasks = await response.json();
        renderTasks(tasks);
    } catch (error) {
        showToast('Viga otsimisel: ' + error.message, 'error');
        hideLoading();
    }
}

// ==================== Statistics ====================
function updateStatistics() {
    const total = allTasks.length;
    const pending = allTasks.filter(t => t.status === 'pending').length;
    const inProgress = allTasks.filter(t => t.status === 'in-progress').length;
    const completed = allTasks.filter(t => t.status === 'completed').length;

    document.getElementById('totalTasks').textContent = total;
    document.getElementById('pendingTasks').textContent = pending;
    document.getElementById('inProgressTasks').textContent = inProgress;
    document.getElementById('completedTasks').textContent = completed;
}

// ==================== UI Helpers ====================
function showLoading() {
    loadingState.style.display = 'block';
    tasksContainer.innerHTML = '';
    emptyState.style.display = 'none';
}

function hideLoading() {
    loadingState.style.display = 'none';
}

function showToast(message, type = 'info') {
    const toast = document.createElement('div');
    toast.className = `toast ${type}`;
    
    const icon = type === 'success' ? 'fa-check-circle' : 
                 type === 'error' ? 'fa-exclamation-circle' : 
                 'fa-info-circle';
    
    toast.innerHTML = `
        <i class="fas ${icon}"></i>
        <span class="toast-message">${escapeHtml(message)}</span>
    `;

    document.getElementById('toastContainer').appendChild(toast);

    setTimeout(() => {
        toast.style.animation = 'slideInRight 0.3s ease reverse';
        setTimeout(() => toast.remove(), 300);
    }, 3000);
}

// ==================== Utility Functions ====================
function formatDate(date) {
    const now = new Date();
    const diff = date - now;
    const days = Math.floor(diff / (1000 * 60 * 60 * 24));

    const options = {
        year: 'numeric',
        month: 'long',
        day: 'numeric',
        hour: '2-digit',
        minute: '2-digit'
    };

    const formatted = date.toLocaleDateString('et-EE', options);

    if (days === 0) return `Täna, ${date.toLocaleTimeString('et-EE', { hour: '2-digit', minute: '2-digit' })}`;
    if (days === 1) return `Homme, ${date.toLocaleTimeString('et-EE', { hour: '2-digit', minute: '2-digit' })}`;
    if (days === -1) return `Eile, ${date.toLocaleTimeString('et-EE', { hour: '2-digit', minute: '2-digit' })}`;
    if (days > 0 && days <= 7) return `${days} päeva pärast`;
    if (days < 0) return formatted + ' (tähtaeg möödas)';
    
    return formatted;
}

function getDayWord(days) {
    if (days === 1) return 'päev';
    return 'päeva';
}

function escapeHtml(text) {
    const div = document.createElement('div');
    div.textContent = text;
    return div.innerHTML;
}

function debounce(func, wait) {
    let timeout;
    return function executedFunction(...args) {
        const later = () => {
            clearTimeout(timeout);
            func(...args);
        };
        clearTimeout(timeout);
        timeout = setTimeout(later, wait);
    };
}
