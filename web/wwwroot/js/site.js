const html = document.documentElement;
const btn = document.getElementById("theme-toggle");

const savedTheme = localStorage.getItem("theme");
if (savedTheme) {
    html.setAttribute("data-bs-theme", savedTheme);
} else {
    const prefersDark = window.matchMedia("(prefers-color-scheme: dark)").matches;
    html.setAttribute("data-bs-theme", prefersDark ? "dark" : "light");
}

btn.addEventListener("click", () => {
    const currentTheme = html.getAttribute("data-bs-theme");
    const newTheme = currentTheme === "dark" ? "light" : "dark";
    html.setAttribute("data-bs-theme", newTheme);
    localStorage.setItem("theme", newTheme);
});



// meal
const meals = [
    { id: 1, name: "Борщ", price: 120 },
    { id: 2, name: "Пюре с котлетой", price: 180 },
    { id: 3, name: "Плов", price: 200 },
    { id: 4, name: "Салат овощной", price: 80 }
];

const personnelNumberInput = document.getElementById("personnelNumber");
const fioInput = document.getElementById("FIO");


function buildQuery() {
    const params = new URLSearchParams();

    // обычные поля
    if (personnelNumberInput.value) {
        params.append("personnelNumber", personnelNumberInput.value);
    }

    if (fioInput.value) {
        params.append("FIO", fioInput.value);
    }

    // блюда
    let index = 0;
    selectedMeals.forEach(m => {
        params.append(`meals[${index}].Id`, m.id);
        params.append(`meals[${index}].Qty`, m.qty);
        index++;
    });

    return params.toString();
}


document.querySelector("form").addEventListener("submit", e => {
    e.preventDefault();

    const baseUrl = window.location.pathname;
    const query = buildQuery();

    window.location.href = `${baseUrl}?${query}`;
});


const selectedMeals = new Map();

const mealSelect = document.getElementById("mealSelect");
const tableBody = document.getElementById("mealTableBody");
const totalSumEl = document.getElementById("totalSum");

function renderSelect() {
    mealSelect.innerHTML = `<option value="">Выберите блюдо</option>`;
    meals.forEach(m => {
        if (!selectedMeals.has(m.id)) {
            mealSelect.innerHTML +=
            `<option value="${m.id}">${m.name} — ${m.price}</option>`;
        }
    });
}

function recalcTotal() {
    let total = 0;
    selectedMeals.forEach(m => total += m.price * m.qty);
    totalSumEl.textContent = total;
}

function addMeal() {
    const id = Number(mealSelect.value);
    if (!id) return;

    const meal = meals.find(m => m.id === id);
    selectedMeals.set(id, { ...meal, qty: 1 });

    const row = document.createElement("tr");
    row.dataset.id = id;
    row.innerHTML = `
        <td>${meal.name}</td>
        <td class="text-end">${meal.price}</td>
        <td class="text-center">
            <input type="number" min="1" value="1"
                   class="form-control form-control-sm text-center qty">
        </td>
        <td class="text-end sum">${meal.price}</td>
        <td class="text-center">
            <button type="button" class="btn btn-sm btn-danger remove">✕</button>
        </td>
    `;

    tableBody.appendChild(row);
    renderSelect();
    recalcTotal();
}

tableBody.addEventListener("input", e => {
    if (!e.target.classList.contains("qty")) return;
    
    const row = e.target.closest("tr");
    const id = Number(row.dataset.id);
    const qty = Math.max(1, Number(e.target.value));
    
    selectedMeals.get(id).qty = qty;
    row.querySelector(".sum").textContent =
    selectedMeals.get(id).price * qty;
    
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

document.getElementById("addMealBtn").addEventListener("click", addMeal);

renderSelect();
// meal