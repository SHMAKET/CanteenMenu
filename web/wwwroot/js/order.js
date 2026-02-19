// ===== STATE =====
let meals = [];
const selectedMeals = new Map();

// ===== DOM ELEMENTS =====
const form = document.getElementById("orderForm");
const personnelNumberInput = document.getElementById("personnelNumber");
const fioInput = document.getElementById("FIO");
const mealSelect = document.getElementById("mealSelect");
const tableBody = document.getElementById("mealTableBody");
const totalSumEl = document.getElementById("totalSum");
const addMealBtn = document.getElementById("addMealBtn");
const submitBtn = document.getElementById("submitBtn");
const clearBtn = document.getElementById("clearBtn");
const noMealsWarning = document.getElementById("noMealsWarning");
const successAlert = document.getElementById("successAlert");
const errorAlert = document.getElementById("errorAlert");
const errorMessage = document.getElementById("errorMessage");
const alertDiv = document.getElementById("Alert");

// ===== API CALLS =====

/**
 * Load available meals from server
 */
async function loadMeals() {
    try {
        const response = await fetch('/OrderPage?handler=Meals');

        if (!response.ok) {
            throw new Error(`HTTP error! status: ${response.status}`);
        }

        return await response.json();
    } catch (error) {
        console.error('Failed to load meals:', error);
        showError('Не удалось загрузить список блюд. Попробуйте обновить страницу.');
        return [];
    }
}

/**
 * Submit order to server
 */
async function submitOrder(orderData) {
    console.log('=== FETCH REQUEST ===');
    console.log('URL:', '/OrderPage?handler=CreateOrder');
    console.log('Body:', JSON.stringify(orderData));
    console.log('=====================');
    
    const token = document.querySelector('input[name="__RequestVerificationToken"]').value;

    const response = await fetch('/OrderPage?handler=CreateOrder', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
            'RequestVerificationToken': token
        },
        body: JSON.stringify(orderData)
    });

    // Защита от пустого response (важно!)
    const text = await response.text();
    const result = text ? JSON.parse(text) : {};

    if (!response.ok) {
        throw new Error(result.error || 'Неизвестная ошибка сервера');
    }

    return result;
}

// ===== INITIALIZATION =====

async function init() {
    meals = await loadMeals();
    renderSelect();
    setupEventListeners();
}

// Initialize on page load
document.addEventListener('DOMContentLoaded', init);

// ===== RENDERING =====

/**
 * Render meal select dropdown
 */
function renderSelect() {
    mealSelect.innerHTML = '<option value="">Выберите блюдо</option>';

    const availableMeals = meals.filter(m => !selectedMeals.has(m.id));

    if (availableMeals.length === 0) {
        mealSelect.innerHTML = '<option value="">Все блюда добавлены</option>';
        addMealBtn.disabled = true;
        return;
    }

    addMealBtn.disabled = false;

    availableMeals.forEach(meal => {
        const option = document.createElement("option");
        option.value = meal.id;
        option.textContent = `${meal.name} — ${meal.price}`;
        mealSelect.appendChild(option);
    });
}

/**
 * Render single table row for a meal
 */
function renderRow(meal) {
    const row = document.createElement("tr");
    row.dataset.id = meal.id;

    row.innerHTML = `
        <td>${escapeHtml(meal.name)}</td>
        <td class="text-end">${meal.price}</td>
        <td class="text-center">
            <input 
                type="number" 
                min="1" 
                max="99"
                value="${meal.qty}"
                class="form-control form-control-sm text-center qty-input"
                data-id="${meal.id}">
        </td>
        <td class="text-end sum">${(meal.price * meal.qty).toFixed(2)}</td>
        <td class="text-center">
            <button 
                type="button" 
                class="btn btn-sm btn-danger remove-btn" 
                data-id="${meal.id}"
                title="Удалить">
                ✕
            </button>
        </td>
    `;

    return row;
}

/**
 * Render entire table body
 */
function renderTable() {
    tableBody.innerHTML = '';

    if (selectedMeals.size === 0) {
        tableBody.innerHTML = `
            <tr class="text-muted">
                <td colspan="5" class="text-center py-4">
                    Блюда не выбраны. Добавьте блюда из списка выше.
                </td>
            </tr>
        `;
        noMealsWarning.classList.add('d-none');
        return;
    }

    selectedMeals.forEach(meal => {
        tableBody.appendChild(renderRow(meal));
    });

    noMealsWarning.classList.add('d-none');
}

// ===== BUSINESS LOGIC =====

/**
 * Recalculate total sum
 */
function recalcTotal() {
    let total = 0;

    selectedMeals.forEach(meal => {
        total += meal.price * meal.qty;
    });

    totalSumEl.textContent = total.toFixed(2);
}

/**
 * Add selected meal to order
 */
function addMeal() {
    const selectedId = Number(mealSelect.value);

    if (!selectedId) {
        return;
    }

    const meal = meals.find(m => m.id === selectedId);

    if (!meal) {
        console.error('Meal not found:', selectedId);
        return;
    }

    const mealData = {
        id: meal.id,
        name: meal.name,
        price: meal.price,
        qty: 1
    };

    selectedMeals.set(selectedId, mealData);
    renderTable();
    renderSelect();
    recalcTotal();

    // Reset select
    mealSelect.value = '';
}

/**
 * Update meal quantity
 */
function updateQuantity(mealId, newQty) {
    const qty = Math.max(1, Math.min(99, Number(newQty)));
    const meal = selectedMeals.get(mealId);

    if (!meal) {
        return;
    }

    meal.qty = qty;

    // Update row
    const row = tableBody.querySelector(`tr[data-id="${mealId}"]`);
    if (row) {
        row.querySelector('.sum').textContent = `${(meal.price * qty).toFixed(2)}`;
        row.querySelector('.qty-input').value = qty;
    }

    recalcTotal();
}

/**
 * Remove meal from order
 */
function removeMeal(mealId) {
    selectedMeals.delete(mealId);
    renderTable();
    renderSelect();
    recalcTotal();
}

/**
 * Clear entire form
 */
function clearForm() {
    selectedMeals.clear();
    personnelNumberInput.value = '';
    fioInput.value = '';
    form.classList.remove('was-validated');

    renderTable();
    renderSelect();
    recalcTotal();
}

/**
 * Validate form before submission
 */
function validateForm() {
    let isValid = true;

    // Check HTML5 validation
    if (!form.checkValidity()) {
        isValid = false;
    }

    // Check if meals selected
    if (selectedMeals.size === 0) {
        noMealsWarning.classList.remove('d-none');
        isValid = false;
    } else {
        noMealsWarning.classList.add('d-none');
    }

    return isValid;
}

/**
 * Handle form submission
 */
async function handleSubmit(e) {
    e.preventDefault();

    // Add Bootstrap validation classes
    form.classList.add('was-validated');

    if (!validateForm()) {
        return;
    }

    // Build order data
    const orderData = {
        PersonnelNumber: personnelNumberInput.value.trim(),
        FullName: fioInput.value.trim(),
        Items: Array.from(selectedMeals.values()).map(meal => ({
            DishId: meal.id,
            Quantity: meal.qty
        }))
    };

    // DEBUG: Проверяем данные ДО отправки
    console.log('=== ORDER DATA ===');
    console.log('orderData:', orderData);
    console.log('JSON:', JSON.stringify(orderData));
    console.log('==================');


    // Disable submit button
    submitBtn.disabled = true;
    const originalText = submitBtn.textContent;
    submitBtn.innerHTML = '<span class="spinner-border spinner-border-sm me-2"></span>Отправка...';

    try {
        const result = await submitOrder(orderData);

        if (result.success) {
            showSuccess();
            clearForm();
        } else {
            showError(result.error || 'Неизвестная ошибка');
        }
    } catch (error) {
        console.error('Order submission failed:', error);
        showError(error.message || 'Ошибка при отправке заказа. Проверьте соединение и попробуйте снова.');
    } finally {
        // Re-enable submit button
        submitBtn.disabled = false;
        submitBtn.textContent = originalText;
    }
}

// ===== UI FEEDBACK =====

/**
 * Show success message
 */
function showSuccess() {
    successAlert.classList.add('show');
    alertDiv.classList.remove('d-none');

    setTimeout(() => {
        successAlert.classList.remove('show');
        alertDiv.classList.add('d-none');
    }, 5000);
}

/**
 * Show error message
 */
function showError(message) {
    errorMessage.textContent = message;
    alertDiv.classList.remove('d-none');
    errorAlert.classList.add('show');

    setTimeout(() => {
        errorAlert.classList.remove('show');
        alertDiv.classList.add('d-none');
    }, 70000);
}

// ===== EVENT LISTENERS =====

function setupEventListeners() {
    // Add meal button
    addMealBtn.addEventListener('click', addMeal);

    // Enter key on select
    mealSelect.addEventListener('keypress', (e) => {
        if (e.key === 'Enter') {
            e.preventDefault();
            addMeal();
        }
    });

    // Table event delegation for quantity changes
    tableBody.addEventListener('input', (e) => {
        if (e.target.classList.contains('qty-input')) {
            const mealId = Number(e.target.dataset.id);
            const newQty = e.target.value;
            updateQuantity(mealId, newQty);
        }
    });

    // Table event delegation for remove buttons
    tableBody.addEventListener('click', (e) => {
        if (e.target.classList.contains('remove-btn')) {
            const mealId = Number(e.target.dataset.id);
            removeMeal(mealId);
        }
    });

    // Clear form button
    clearBtn.addEventListener('click', clearForm);

    // Form submission
    form.addEventListener('submit', handleSubmit);
}

// ===== UTILITIES =====

/**
 * Escape HTML to prevent XSS
 */
function escapeHtml(text) {
    const map = {
        '&': '&amp;',
        '<': '&lt;',
        '>': '&gt;',
        '"': '&quot;',
        "'": '&#039;'
    };
    return text.replace(/[&<>"']/g, m => map[m]);
}
