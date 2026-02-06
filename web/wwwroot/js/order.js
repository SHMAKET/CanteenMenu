// ===== DATA =====
let meals = [];
const selectedMeals = new Map();

// ===== ELEMENTS =====
const form = document.querySelector("form");
const personnelNumberInput = document.getElementById("personnelNumber");
const fioInput = document.getElementById("FIO");

const mealSelect = document.getElementById("mealSelect");
const tableBody = document.getElementById("mealTableBody");
const totalSumEl = document.getElementById("totalSum");
const addMealBtn = document.getElementById("addMealBtn");

// ===== API =====
async function loadMeals() {
    const res = await fetch('/OrderPage?handler=Meals');
    if (!res.ok) throw new Error("Meals loading failed");
    return res.json();
}

// ===== INIT =====
async function init() {
    meals = await loadMeals();
    renderSelect();
}

init();

// ===== QUERY =====
function buildQuery() {
    const params = new URLSearchParams();

    if (personnelNumberInput.value)
        params.append("personnelNumber", personnelNumberInput.value);

    if (fioInput.value)
        params.append("FIO", fioInput.value);

    let index = 0;
    for (const meal of selectedMeals.values()) {
        params.append(`meals[${index}].Id`, meal.id);
        params.append(`meals[${index}].Qty`, meal.qty);
        index++;
    }

    return params.toString();
}

// ===== RENDER =====
function renderSelect() {
    mealSelect.innerHTML = `<option value="">Выберите блюдо</option>`;

    meals
        .filter(m => !selectedMeals.has(m.id))
        .forEach(m => {
            const option = document.createElement("option");
            option.value = m.id;
            option.textContent = `${m.name} — ${m.price}`;
            mealSelect.appendChild(option);
        });
}

function renderRow(meal) {
    const row = document.createElement("tr");
    row.dataset.id = meal.id;

    row.innerHTML = `
        <td>${meal.name}</td>
        <td class="text-end">${meal.price}</td>
        <td class="text-center">
            <input type="number" min="1" value="${meal.qty}"
                   class="form-control form-control-sm text-center qty">
        </td>
        <td class="text-end sum">${meal.price * meal.qty}</td>
        <td class="text-center">
            <button type="button" class="btn btn-sm btn-danger remove">✕</button>
        </td>
    `;

    return row;
}

// ===== LOGIC =====
function recalcTotal() {
    let total = 0;
    for (const m of selectedMeals.values()) {
        total += m.price * m.qty;
    }
    totalSumEl.textContent = total;
}

function addMeal() {
    const id = Number(mealSelect.value);
    if (!id) return;

    const meal = meals.find(m => m.id === id);
    const mealData = { ...meal, qty: 1 };

    selectedMeals.set(id, mealData);
    tableBody.appendChild(renderRow(mealData));

    renderSelect();
    recalcTotal();
}

// ===== EVENTS =====
addMealBtn.addEventListener("click", addMeal);

tableBody.addEventListener("input", e => {
    if (!e.target.classList.contains("qty")) return;

    const row = e.target.closest("tr");
    const id = Number(row.dataset.id);
    const qty = Math.max(1, Number(e.target.value));

    const meal = selectedMeals.get(id);
    meal.qty = qty;

    row.querySelector(".sum").textContent = meal.price * qty;
    recalcTotal();
});

tableBody.addEventListener("click", e => {
    if (!e.target.classList.contains("remove")) return;

    const row = e.target.closest("tr");
    const id = Number(row.dataset.id);

    selectedMeals.delete(id);
    row.remove();

    renderSelect();
    recalcTotal();
});

form.addEventListener("submit", e => {
    e.preventDefault();
    window.location.href =
        `${window.location.pathname}?handler=Order&${buildQuery()}`;
});
