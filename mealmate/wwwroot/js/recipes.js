// Recipes Page JavaScript

let currentRecipeId = null;
let includeIngredients = [];
let excludeIngredients = [];
let currentFilters = {};
const basicSeasonings = ['salt', 'black pepper', 'chili powder'];

// Initialize filters with user preferences
function initializeFiltersWithUserPreferences() {
    // Set calories slider to user's meal calorie goal
    const mealCalories = Math.floor(userCalories / 3);
    document.getElementById('caloriesRange').value = mealCalories + 200;
    document.getElementById('caloriesValue').textContent = (mealCalories + 200) + ' cal';

    // Check dietary preference checkboxes
    const checkboxes = document.querySelectorAll('.dietary-checkbox');
    checkboxes.forEach(checkbox => {
        const value = checkbox.value.toLowerCase();
        if (userDietaryPreferences.some(pref => pref.toLowerCase() === value)) {
            checkbox.checked = true;
        }
    });

    // Add user allergies to exclude ingredients
    if (userAllergies && userAllergies.length > 0) {
        excludeIngredients = [...userAllergies];
        renderExcludeIngredientsTags();
    }

    // Add user disliked ingredients to exclude
    if (userDislikedIngredients && userDislikedIngredients.length > 0) {
        excludeIngredients = [...new Set([...excludeIngredients, ...userDislikedIngredients])];
        renderExcludeIngredientsTags();
    }

    // Update filter badge count
    updateFilterBadgeCount();
}

// Range slider updates
document.getElementById('caloriesRange').addEventListener('input', function(e) {
    const value = e.target.value;
    document.getElementById('caloriesValue').textContent = value + ' cal';

    // Update slider background
    const percentage = (value - e.target.min) / (e.target.max - e.target.min) * 100;
    e.target.style.background = `linear-gradient(to right, #4CAF50 0%, #4CAF50 ${percentage}%, #e0e0e0 ${percentage}%, #e0e0e0 100%)`;
});

document.getElementById('cookingTimeRange').addEventListener('input', function(e) {
    const value = e.target.value;
    document.getElementById('cookingTimeValue').textContent = value + ' min';

    // Update slider background
    const percentage = (value - e.target.min) / (e.target.max - e.target.min) * 100;
    e.target.style.background = `linear-gradient(to right, #4CAF50 0%, #4CAF50 ${percentage}%, #e0e0e0 ${percentage}%, #e0e0e0 100%)`;
});

// Toggle filters sidebar
document.getElementById('toggleFilters').addEventListener('click', function() {
    const sidebar = document.getElementById('filtersSidebar');
    sidebar.classList.toggle('hidden');

    if (sidebar.classList.contains('hidden')) {
        this.innerHTML = '<i class="fas fa-sliders-h"></i> Show Filters <span class="filter-badge">' + getActiveFiltersCount() + '</span>';
    } else {
        this.innerHTML = '<i class="fas fa-sliders-h"></i> Hide Filters <span class="filter-badge">' + getActiveFiltersCount() + '</span>';
    }
});

// Add include ingredient
function addIncludeIngredient() {
    const input = document.getElementById('includeIngredientInput');
    const value = input.value.trim();

    if (value && !includeIngredients.includes(value)) {
        includeIngredients.push(value);
        renderIncludeIngredientsTags();
        input.value = '';
        applyFilters();
    }
}

// Add exclude ingredient
function addExcludeIngredient() {
    const input = document.getElementById('excludeIngredientInput');
    const value = input.value.trim();

    if (value && !excludeIngredients.includes(value)) {
        excludeIngredients.push(value);
        renderExcludeIngredientsTags();
        input.value = '';
        applyFilters();
    }
}

// Allow Enter key to add ingredients
document.getElementById('includeIngredientInput').addEventListener('keypress', function(e) {
    if (e.key === 'Enter') {
        e.preventDefault();
        addIncludeIngredient();
    }
});

document.getElementById('excludeIngredientInput').addEventListener('keypress', function(e) {
    if (e.key === 'Enter') {
        e.preventDefault();
        addExcludeIngredient();
    }
});

// Render include ingredients tags
function renderIncludeIngredientsTags() {
    const container = document.getElementById('includeIngredientsTags');
    container.innerHTML = '';

    includeIngredients.forEach(ingredient => {
        const tag = document.createElement('span');
        tag.className = 'ingredient-tag';
        tag.innerHTML = `
            ${ingredient}
            <button class="btn-remove-tag" onclick="removeIncludeIngredient('${ingredient}')">×</button>
        `;
        container.appendChild(tag);
    });
}

// Render exclude ingredients tags
function renderExcludeIngredientsTags() {
    const container = document.getElementById('excludeIngredientsTags');
    container.innerHTML = '';

    excludeIngredients.forEach(ingredient => {
        const tag = document.createElement('span');
        tag.className = 'ingredient-tag exclude-tag';
        tag.innerHTML = `
            ${ingredient}
            <button class="btn-remove-tag" onclick="removeExcludeIngredient('${ingredient}')">×</button>
        `;
        container.appendChild(tag);
    });
}

// Remove include ingredient
function removeIncludeIngredient(ingredient) {
    includeIngredients = includeIngredients.filter(i => i !== ingredient);
    renderIncludeIngredientsTags();
    applyFilters();
}

// Remove exclude ingredient
function removeExcludeIngredient(ingredient) {
    excludeIngredients = excludeIngredients.filter(i => i !== ingredient);
    renderExcludeIngredientsTags();
    applyFilters();
}

// Import ingredients from pantry
async function importFromPantry() {
    try {
        const button = event.target.closest('.btn-import-pantry');
        const originalContent = button.innerHTML;

        // Show loading state
        button.disabled = true;
        button.innerHTML = '<i class="fas fa-spinner fa-spin"></i> Loading...';

        const response = await fetch('/Recipes/GetPantryItems');
        const result = await response.json();

        if (result.success && result.data) {
            // Add pantry items to include ingredients (avoid duplicates)
            result.data.forEach(ingredient => {
                if (!includeIngredients.includes(ingredient)) {
                    includeIngredients.push(ingredient);
                }
            });

            renderIncludeIngredientsTags();
            applyFilters();

            // Show success message briefly
            button.innerHTML = '<i class="fas fa-check"></i> Imported!';
            button.style.background = '#2e7d32';

            setTimeout(() => {
                button.innerHTML = originalContent;
                button.style.background = '';
                button.disabled = false;
            }, 2000);
        } else {
            alert('Error loading pantry items. Please try again.');
            button.innerHTML = originalContent;
            button.disabled = false;
        }
    } catch (error) {
        console.error('Error importing pantry items:', error);
        alert('Error loading pantry items. Please try again.');

        const button = event.target.closest('.btn-import-pantry');
        button.innerHTML = '<i class="fas fa-box"></i> Pantry';
        button.disabled = false;
    }
}

// Clear all filters
function clearAllFilters() {
    // Reset search
    document.getElementById('searchQuery').value = '';

    // Reset sliders
    document.getElementById('caloriesRange').value = 1000;
    document.getElementById('caloriesValue').textContent = '1000 cal';
    document.getElementById('cookingTimeRange').value = 55;
    document.getElementById('cookingTimeValue').textContent = '55 min';

    // Reset difficulty
    document.getElementById('difficultyLevel').value = '';

    // Uncheck all dietary restrictions
    document.querySelectorAll('.dietary-checkbox').forEach(checkbox => {
        checkbox.checked = false;
    });

    // Clear ingredients
    includeIngredients = [];
    excludeIngredients = [];
    renderIncludeIngredientsTags();
    renderExcludeIngredientsTags();

    // Reset sort
    document.getElementById('sortBy').value = 'popularity';

    // Apply filters
    applyFilters();
}

// Get active filters count
function getActiveFiltersCount() {
    let count = 0;

    // Count dietary restrictions
    document.querySelectorAll('.dietary-checkbox:checked').forEach(() => count++);

    // Count ingredients
    count += includeIngredients.length;
    count += excludeIngredients.length;

    // Count if search is active
    if (document.getElementById('searchQuery').value.trim()) count++;

    return count;
}

// Update filter badge count
function updateFilterBadgeCount() {
    const count = getActiveFiltersCount();
    const badge = document.querySelector('.filter-badge');
    if (badge) {
        badge.textContent = count;
    }
}

// Apply filters
function applyFilters() {
    const filters = {
        searchQuery: document.getElementById('searchQuery').value.trim(),
        maxCalories: parseInt(document.getElementById('caloriesRange').value),
        maxTime: parseInt(document.getElementById('cookingTimeRange').value),
        difficulty: document.getElementById('difficultyLevel').value,
        dietaryRestrictions: [],
        includeIngredients: includeIngredients,
        excludeIngredients: excludeIngredients,
        sortBy: document.getElementById('sortBy').value
    };

    // Get selected dietary restrictions
    document.querySelectorAll('.dietary-checkbox:checked').forEach(checkbox => {
        filters.dietaryRestrictions.push(checkbox.value);
    });

    currentFilters = filters;
    searchRecipes(filters);
    updateFilterBadgeCount();
}

// Debounce function for search input
let searchTimeout;
document.getElementById('searchQuery').addEventListener('input', function() {
    clearTimeout(searchTimeout);
    searchTimeout = setTimeout(() => {
        applyFilters();
    }, 500);
});

// Apply filters when checkboxes change
document.querySelectorAll('.dietary-checkbox').forEach(checkbox => {
    checkbox.addEventListener('change', applyFilters);
});

// Apply filters when sliders change (on release)
document.getElementById('caloriesRange').addEventListener('change', applyFilters);
document.getElementById('cookingTimeRange').addEventListener('change', applyFilters);

// Apply filters when dropdowns change
document.getElementById('difficultyLevel').addEventListener('change', applyFilters);
document.getElementById('sortBy').addEventListener('change', applyFilters);

// Search recipes
async function searchRecipes(filters) {
    const loadingSpinner = document.getElementById('loadingSpinner');
    const recipesGrid = document.getElementById('recipesGrid');
    const noResults = document.getElementById('noResults');

    // Show loading
    loadingSpinner.style.display = 'flex';
    recipesGrid.style.display = 'none';
    noResults.style.display = 'none';

    try {
        const response = await fetch('/Recipes/Search', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify(filters)
        });

        const result = await response.json();

        if (result.success && result.data) {
            displayRecipes(result.data);
        } else {
            showNoResults();
        }
    } catch (error) {
        console.error('Error searching recipes:', error);
        showNoResults();
    } finally {
        loadingSpinner.style.display = 'none';
    }
}

// Display recipes
function displayRecipes(data) {
    const recipesGrid = document.getElementById('recipesGrid');
    const noResults = document.getElementById('noResults');
    const resultsCount = document.getElementById('resultsCount');

    resultsCount.textContent = data.totalResults;

    if (!data.recipes || data.recipes.length === 0) {
        showNoResults();
        return;
    }

    recipesGrid.innerHTML = '';
    recipesGrid.style.display = 'grid';
    noResults.style.display = 'none';

    data.recipes.forEach(recipe => {
        const card = createRecipeCard(recipe);
        recipesGrid.appendChild(card);
    });
}

// Create recipe card
function createRecipeCard(recipe) {
    const card = document.createElement('div');
    card.className = 'recipe-card';
    card.setAttribute('data-recipe-id', recipe.id);

    let dietBadge = '';
    if (recipe.vegan) {
        dietBadge = '<span class="recipe-badge badge-diet">Vegan</span>';
    } else if (recipe.vegetarian) {
        dietBadge = '<span class="recipe-badge badge-diet">Vegetarian</span>';
    }

    let glutenBadge = '';
    if (recipe.glutenFree) {
        glutenBadge = '<span class="recipe-badge badge-gluten">Gluten-Free</span>';
    }

    const summary = recipe.summary.length > 80 ? recipe.summary.substring(0, 80) + '...' : recipe.summary;

    card.innerHTML = `
        <div class="recipe-image-container">
            <img src="${recipe.image}" alt="${recipe.title}" class="recipe-image" />
            <button class="btn-favorite" onclick="toggleFavorite(this)">
                <i class="far fa-heart"></i>
            </button>
            ${dietBadge}
            ${glutenBadge}
        </div>
        <div class="recipe-content">
            <h3 class="recipe-title">${recipe.title}</h3>
            <p class="recipe-description">${summary}</p>

            <div class="recipe-stats">
                <div class="stat">
                    <i class="fas fa-fire"></i>
                    <div class="stat-info">
                        <strong>${recipe.calories}</strong>
                        <span>cal</span>
                    </div>
                </div>
                <div class="stat">
                    <i class="fas fa-clock"></i>
                    <div class="stat-info">
                        <strong>${recipe.readyInMinutes}</strong>
                        <span>min</span>
                    </div>
                </div>
                <div class="stat">
                    <i class="fas fa-utensils"></i>
                    <div class="stat-info">
                        <strong>${recipe.servings}</strong>
                        <span>servings</span>
                    </div>
                </div>
            </div>

            <div class="recipe-footer">
                <span class="difficulty-badge difficulty-${recipe.difficulty.toLowerCase()}">${recipe.difficulty}</span>
                <button class="btn-view-recipe" onclick="viewRecipeDetails(${recipe.id})">
                    View Recipe
                </button>
            </div>
        </div>
    `;

    return card;
}

// Show no results
function showNoResults() {
    const recipesGrid = document.getElementById('recipesGrid');
    const noResults = document.getElementById('noResults');
    const resultsCount = document.getElementById('resultsCount');

    recipesGrid.style.display = 'none';
    noResults.style.display = 'block';
    resultsCount.textContent = '0';
}

// Toggle favorite
function toggleFavorite(button) {
    const icon = button.querySelector('i');

    if (icon.classList.contains('far')) {
        icon.classList.remove('far');
        icon.classList.add('fas');
        button.classList.add('active');
    } else {
        icon.classList.remove('fas');
        icon.classList.add('far');
        button.classList.remove('active');
    }
}

// View recipe details
async function viewRecipeDetails(recipeId) {
    currentRecipeId = recipeId;
    const modal = document.getElementById('recipeDetailModal');
    const modalBody = document.getElementById('modalRecipeBody');

    // Show modal with loading spinner
    modal.classList.add('show');
    modalBody.innerHTML = `
        <div class="loading-spinner">
            <div class="spinner"></div>
            <p>Loading recipe details...</p>
        </div>
    `;

    try {
        const response = await fetch(`/Recipes/GetRecipeDetails?id=${recipeId}`);
        const result = await response.json();

        if (result.success && result.data) {
            displayRecipeDetails(result.data);
        } else {
            modalBody.innerHTML = '<p>Error loading recipe details. Please try again.</p>';
        }
    } catch (error) {
        console.error('Error loading recipe details:', error);
        modalBody.innerHTML = '<p>Error loading recipe details. Please try again.</p>';
    }
}

// Display recipe details
function displayRecipeDetails(recipe) {
    const modalTitle = document.getElementById('modalRecipeTitle');
    const modalBody = document.getElementById('modalRecipeBody');

    modalTitle.textContent = recipe.title;

    let dietsHtml = '';
    if (recipe.diets && recipe.diets.length > 0) {
        dietsHtml = recipe.diets.map(diet =>
            `<span class="recipe-badge badge-diet" style="margin-right: 0.5rem;">${diet}</span>`
        ).join('');
    }

    let ingredientsHtml = '';
    if (recipe.ingredients && recipe.ingredients.length > 0) {
        ingredientsHtml = recipe.ingredients.map(ingredient => `
            <div class="ingredient-item">
                <img src="${ingredient.image}" alt="${ingredient.name}" class="ingredient-icon" />
                <div class="ingredient-info">
                    <div class="ingredient-name">${ingredient.name}</div>
                    <div class="ingredient-amount">${ingredient.amount} ${ingredient.unit}</div>
                </div>
            </div>
        `).join('');
    }

    let instructionsHtml = '';
    if (recipe.instructions && recipe.instructions.length > 0) {
        instructionsHtml = recipe.instructions.map(step => `
            <div class="instruction-step">
                <div class="instruction-text">${step.step}</div>
            </div>
        `).join('');
    } else {
        instructionsHtml = '<p>No instructions available. Please visit the source website for full recipe instructions.</p>';
    }

    modalBody.innerHTML = `
        <div class="recipe-detail-container">
            <div class="recipe-detail-header">
                <img src="${recipe.image}" alt="${recipe.title}" class="recipe-detail-image" />
                ${dietsHtml}
                <p class="recipe-detail-summary">${recipe.summary}</p>
            </div>

            <div class="recipe-detail-stats">
                <div class="detail-stat">
                    <i class="fas fa-fire"></i>
                    <strong>${recipe.calories}</strong>
                    <span>calories</span>
                </div>
                <div class="detail-stat">
                    <i class="fas fa-drumstick-bite"></i>
                    <strong>${recipe.protein}g</strong>
                    <span>protein</span>
                </div>
                <div class="detail-stat">
                    <i class="fas fa-bread-slice"></i>
                    <strong>${recipe.carbs}g</strong>
                    <span>carbs</span>
                </div>
                <div class="detail-stat">
                    <i class="fas fa-cheese"></i>
                    <strong>${recipe.fat}g</strong>
                    <span>fat</span>
                </div>
                <div class="detail-stat">
                    <i class="fas fa-clock"></i>
                    <strong>${recipe.readyInMinutes}</strong>
                    <span>minutes</span>
                </div>
                <div class="detail-stat">
                    <i class="fas fa-utensils"></i>
                    <strong>${recipe.servings}</strong>
                    <span>servings</span>
                </div>
            </div>

            <div class="recipe-detail-section">
                <h3><i class="fas fa-shopping-basket"></i> Ingredients</h3>
                <div class="ingredients-list">
                    ${ingredientsHtml}
                </div>
            </div>

            <div class="recipe-detail-section">
                <h3><i class="fas fa-list-ol"></i> Instructions</h3>
                <div class="instructions-list">
                    ${instructionsHtml}
                </div>
            </div>

            <div class="recipe-detail-actions">
                <button class="btn-add-to-meal" onclick="openAddToMealModal()">
                    <i class="fas fa-calendar-plus"></i>
                    Add to Meal Plan
                </button>
                ${recipe.sourceUrl ? `<a href="${recipe.sourceUrl}" target="_blank" class="btn-view-source">
                    <i class="fas fa-external-link-alt"></i>
                    View Original Recipe
                </a>` : ''}
            </div>
        </div>
    `;
}

// Close recipe modal
function closeRecipeModal() {
    const modal = document.getElementById('recipeDetailModal');
    modal.classList.remove('show');
    currentRecipeId = null;
}

// Open add to meal modal
function openAddToMealModal() {
    const modal = document.getElementById('addToMealModal');
    modal.classList.add('show');
}

// Close add to meal modal
function closeAddToMealModal() {
    const modal = document.getElementById('addToMealModal');
    modal.classList.remove('show');
}

// Add to meal type
async function addToMealType(mealType) {
    if (!currentRecipeId) return;

    try {
        const response = await fetch('/Recipes/AddToMeal', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify({
                recipeId: currentRecipeId,
                mealType: mealType,
                date: new Date().toISOString()
            })
        });

        const result = await response.json();

        if (result.success) {
            // Show success message
            alert(result.message);
            closeAddToMealModal();
            closeRecipeModal();
        } else {
            alert('Error adding recipe to meal plan. Please try again.');
        }
    } catch (error) {
        console.error('Error adding recipe to meal:', error);
        alert('Error adding recipe to meal plan. Please try again.');
    }
}

// Close modals when clicking outside
window.onclick = function(event) {
    const recipeModal = document.getElementById('recipeDetailModal');
    const mealModal = document.getElementById('addToMealModal');

    if (event.target === recipeModal) {
        closeRecipeModal();
    }

    if (event.target === mealModal) {
        closeAddToMealModal();
    }
}
