// Shared Recipe Card Functionality

/**
 * Toggles save/unsave state for a recipe
 * @param {HTMLElement} button - The save button element
 * @param {Event} event - The click event
 */
async function toggleSaveRecipe(button, event) {
    event.stopPropagation(); // Prevent card click events
    event.preventDefault();

    const recipeId = parseInt(button.dataset.recipeId);
    const recipeName = button.dataset.recipeName;
    const recipeImage = button.dataset.recipeImage;
    const isSaved = button.classList.contains('saved');

    try {
        const endpoint = isSaved ? '/SavedRecipes/Unsave' : '/SavedRecipes/Save';
        const body = isSaved
            ? { spoonacularRecipeId: recipeId }
            : {
                  spoonacularRecipeId: recipeId,
                  recipeName: recipeName,
                  recipeImageUrl: recipeImage
              };

        const response = await fetch(endpoint, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]')?.value || ''
            },
            body: JSON.stringify(body)
        });

        const result = await response.json();

        if (result.success) {
            // Toggle UI state
            button.classList.toggle('saved');
            const icon = button.querySelector('i');
            icon.classList.toggle('far');
            icon.classList.toggle('fas');

            // Update title
            button.title = result.isSaved ? 'Remove from saved' : 'Save recipe';

            // Show toast notification
            showToast(result.message, 'success');
        } else {
            showToast(result.message || 'Error saving recipe', 'error');
        }
    } catch (error) {
        console.error('Error toggling save:', error);
        showToast('Error saving recipe', 'error');
    }
}

/**
 * Creates recipe card HTML dynamically (for client-side rendering)
 * @param {Object} recipe - Recipe data object
 * @param {Object} options - Optional configuration { showMissingInfo: boolean }
 * @returns {string} HTML string for recipe card
 */
function createRecipeCardHtml(recipe, options = {}) {
    const showMissingInfo = options.showMissingInfo || false;
    const isSaved = recipe.isSaved || false;

    // Strip HTML from summary
    const summaryText = (recipe.summary || '')
        .replace(/<.*?>/g, '')
        .substring(0, 80);
    const summary = summaryText.length >= 80 ? summaryText + '...' : summaryText;

    // Diet badges
    let dietBadges = '';
    if (recipe.vegan || recipe.vegetarian) {
        const dietLabel = recipe.vegan ? 'Vegan' : 'Vegetarian';
        dietBadges += `<span class="recipe-badge badge-diet">${dietLabel}</span>`;
    }
    if (recipe.glutenFree) {
        dietBadges += `<span class="recipe-badge badge-gluten">Gluten-Free</span>`;
    }

    // Missing ingredients section
    let missingIngredientsHtml = '';
    if (recipe.missingIngredients && recipe.missingIngredients.length > 0) {
        const displayIngredients = recipe.missingIngredients.slice(0, 3).join(', ');
        const moreCount = recipe.missingIngredients.length > 3 ? ` +${recipe.missingIngredients.length - 3} more` : '';
        missingIngredientsHtml = `
            <div class="missing-ingredients">
                <span class="missing-label">Missing:</span>
                <span class="missing-items">${displayIngredients}${moreCount}</span>
            </div>
        `;
    } else if (recipe.missingIngredientsCount === 0 && showMissingInfo) {
        missingIngredientsHtml = `
            <div class="all-ingredients">
                <i class="fas fa-check-circle"></i> All ingredients available!
            </div>
        `;
    }

    return `
        <div class="recipe-card" data-recipe-id="${recipe.id}">
            <div class="recipe-image-container">
                <img src="${recipe.image}" alt="${recipe.title}" class="recipe-image" />

                <button class="btn-save-recipe ${isSaved ? 'saved' : ''}"
                        data-recipe-id="${recipe.id}"
                        data-recipe-name="${recipe.title}"
                        data-recipe-image="${recipe.image}"
                        onclick="toggleSaveRecipe(this, event)"
                        title="${isSaved ? 'Remove from saved' : 'Save recipe'}">
                    <i class="${isSaved ? 'fas' : 'far'} fa-heart"></i>
                </button>

                ${dietBadges}
            </div>

            <div class="recipe-content">
                <h3 class="recipe-title">${recipe.title}</h3>
                <p class="recipe-description">${summary}</p>

                ${missingIngredientsHtml}

                <div class="recipe-stats">
                    <div class="stat">
                        <i class="fas fa-fire"></i>
                        <div class="stat-info">
                            <strong>${recipe.calories || 0}</strong>
                            <span>cal</span>
                        </div>
                    </div>
                    <div class="stat">
                        <i class="fas fa-clock"></i>
                        <div class="stat-info">
                            <strong>${recipe.readyInMinutes || 0}</strong>
                            <span>min</span>
                        </div>
                    </div>
                    <div class="stat">
                        <i class="fas fa-utensils"></i>
                        <div class="stat-info">
                            <strong>${recipe.servings || 0}</strong>
                            <span>servings</span>
                        </div>
                    </div>
                </div>

                <div class="recipe-footer">
                    <span class="difficulty-badge difficulty-${(recipe.difficulty || 'medium').toLowerCase()}">${recipe.difficulty || 'Medium'}</span>
                    <button class="btn-view-recipe" data-recipe-id="${recipe.id}">
                        <i class="fas fa-eye"></i> View Recipe
                    </button>
                </div>
            </div>
        </div>
    `;
}

/**
 * Shows a toast notification
 * @param {string} message - The message to display
 * @param {string} type - Toast type: 'success' or 'error'
 */
function showToast(message, type = 'success') {
    // Remove any existing toasts
    const existingToast = document.querySelector('.toast');
    if (existingToast) {
        existingToast.remove();
    }

    // Create toast element
    const toast = document.createElement('div');
    toast.className = `toast ${type}`;
    toast.innerHTML = `
        <i class="fas fa-${type === 'success' ? 'check-circle' : 'exclamation-circle'}"></i>
        <span>${message}</span>
    `;

    // Add to document
    document.body.appendChild(toast);

    // Auto-dismiss after 3 seconds
    setTimeout(() => {
        toast.style.animation = 'slideOut 0.3s ease';
        setTimeout(() => toast.remove(), 300);
    }, 3000);
}
