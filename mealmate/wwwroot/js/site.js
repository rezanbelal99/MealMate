// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification

// ---------- Global state (idempotent; safe if script loads twice) ----------
window.settingsState = window.settingsState || { selectedAvatar: null };
window.__settingsInitDone = window.__settingsInitDone || false;

// ---------- One-time init wrapper ----------
function initSettingsScripts() {
    if (window.__settingsInitDone) return;
    window.__settingsInitDone = true;

    // Tabs
    const tabButtons = document.querySelectorAll('.tab-btn');
    const tabContents = document.querySelectorAll('.tab-content');

    tabButtons.forEach(button => {
        button.addEventListener('click', function () {
            const targetTab = this.getAttribute('data-tab');

            tabButtons.forEach(btn => btn.classList.remove('active'));
            tabContents.forEach(content => content.classList.remove('active'));

            this.classList.add('active');
            const target = document.getElementById(`${targetTab}-tab`);
            if (target) target.classList.add('active');
        });
    });

    // Dietary preferences init
    initializeDietaryPreferences();

    // Enter-to-add tags
    const allergyInput = document.getElementById('allergy-input');
    const dislikeInput = document.getElementById('dislike-input');

    if (allergyInput) {
        allergyInput.addEventListener('keypress', function (e) {
            if (e.key === 'Enter') {
                e.preventDefault();
                addAllergy();
            }
        });
    }

    if (dislikeInput) {
        dislikeInput.addEventListener('keypress', function (e) {
            if (e.key === 'Enter') {
                e.preventDefault();
                addDislike();
            }
        });
    }

    // Auto-dismiss alerts
    const alerts = document.querySelectorAll('.alert');
    alerts.forEach(alert => {
        setTimeout(() => {
            alert.style.transition = 'opacity 0.5s';
            alert.style.opacity = '0';
            setTimeout(() => alert.remove(), 500);
        }, 5000);
    });

    // Simple required-field validation
    const forms = document.querySelectorAll('form');
    forms.forEach(form => {
        form.addEventListener('submit', function (e) {
            const requiredInputs = form.querySelectorAll('[required]');
            let isValid = true;

            requiredInputs.forEach(input => {
                if (!input.value.trim()) {
                    isValid = false;
                    input.style.borderColor = '#ef4444';
                } else {
                    input.style.borderColor = '#d1d5db';
                }
            });

            if (!isValid) {
                e.preventDefault();
                alert('Please fill in all required fields.');
            }
        });
    });
}

document.addEventListener('DOMContentLoaded', initSettingsScripts);

// ---------- Avatar selection ----------
function showAvatarModal() {
    const modal = document.getElementById('avatarModal');
    if (!modal) return;
    modal.classList.add('show');
    modal.style.display = 'flex';
}

function closeAvatarModal() {
    const modal = document.getElementById('avatarModal');
    if (!modal) return;
    modal.classList.remove('show');
    modal.style.display = 'none';
}

function selectAvatar(avatarName) {
    document.querySelectorAll('.avatar-option').forEach(option => {
        option.classList.remove('selected');
    });

    const avatarOption = document.querySelector(`[data-avatar="${avatarName}"]`);
    if (avatarOption) avatarOption.classList.add('selected');

    window.settingsState.selectedAvatar = avatarName;
}

function confirmAvatar() {
    const chosen = window.settingsState.selectedAvatar;
    if (!chosen) return;

    const hidden = document.getElementById('selected-avatar');
    if (hidden) hidden.value = chosen;

    const avatarDisplay = document.getElementById('current-avatar-display');
    if (avatarDisplay) {
        avatarDisplay.innerHTML = `<img src="/lib/${chosen}.png" alt="Profile" />`;
    }

    closeAvatarModal();
}

window.addEventListener('click', function (event) {
    const modal = document.getElementById('avatarModal');
    if (modal && event.target === modal) closeAvatarModal();
});

// ---------- Auto-calculate nutrition ----------
async function autoCalculateNutrition() {
    const weight = parseFloat(document.getElementById('weight-input')?.value);
    const height = parseFloat(document.getElementById('height-input')?.value);
    const activityLevel = document.getElementById('activity-input')?.value;

    const genderSelect = document.querySelector('select[name="PersonalInfo.Gender"]');
    const gender = genderSelect?.value || 'Male';

    const dobInput = document.querySelector('input[name="PersonalInfo.DateOfBirth"]');
    const dob = dobInput?.value;

    let age = 30;
    if (dob) {
        const birthDate = new Date(dob);
        const today = new Date();
        age = today.getFullYear() - birthDate.getFullYear();
        const monthDiff = today.getMonth() - birthDate.getMonth();
        if (monthDiff < 0 || (monthDiff === 0 && today.getDate() < birthDate.getDate())) age--;
    }

    if (!weight || !height || weight <= 0 || height <= 0) {
        alert('Please enter valid weight and height values first.');
        return;
    }

    try {
        const response = await fetch('/Settings/CalculateCalories', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({
                Weight: weight,
                Height: height,
                ActivityLevel: activityLevel,
                Gender: gender,
                Age: age
            })
        });

        if (!response.ok) {
            alert('Error calculating nutrition goals. Please try again.');
            return;
        }

        const data = await response.json();

        const caloriesEl = document.getElementById('calories-input');
        const proteinEl  = document.getElementById('protein-input');
        const carbsEl    = document.getElementById('carbs-input');
        const fatEl      = document.getElementById('fat-input');

        if (caloriesEl) caloriesEl.value = data.dailyCalories ?? '';
        if (proteinEl)  proteinEl.value  = data.protein ?? '';
        if (carbsEl)    carbsEl.value    = data.carbs ?? '';
        if (fatEl)      fatEl.value      = data.fat ?? '';

        [caloriesEl, proteinEl, carbsEl, fatEl].forEach(input => {
            if (!input) return;
            input.style.transition = 'all 0.3s';
            input.style.background = '#d1fae5';
            setTimeout(() => { input.style.background = '#f9fafb'; }, 1000);
        });
    } catch (error) {
        console.error('Error:', error);
        alert('Error calculating nutrition goals. Please try again.');
    }
}

// ---------- Dietary preferences ----------
function initializeDietaryPreferences() {
    const dietaryOptions = document.querySelectorAll('.dietary-option');
    const hiddenContainer = document.getElementById('dietary-preferences-hidden');

    function updateDietaryPreferencesInput() {
        if (!hiddenContainer) return;
        hiddenContainer.innerHTML = '';

        const selectedOptions = document.querySelectorAll('.dietary-option.selected');
        selectedOptions.forEach(option => {
            const value = option.getAttribute('data-value');
            const input = document.createElement('input');
            input.type = 'hidden';
            input.name = 'DietaryPrefs.SelectedPreferences';
            input.value = value;
            hiddenContainer.appendChild(input);
        });
    }

    dietaryOptions.forEach(option => {
        option.addEventListener('click', function () {
            this.classList.toggle('selected');
            updateDietaryPreferencesInput();
        });
    });
}

// ---------- Tags: allergies / dislikes ----------
function addAllergy() {
    const input = document.getElementById('allergy-input');
    const value = input?.value.trim();
    if (!value) return;

    const tagsList = document.getElementById('allergies-list');
    const tag = createTag(value, 'allergy-tag', 'DietaryPrefs.Allergies');
    if (tagsList) tagsList.appendChild(tag);
    input.value = '';
}

function addDislike() {
    const input = document.getElementById('dislike-input');
    const value = input?.value.trim();
    if (!value) return;

    const tagsList = document.getElementById('dislikes-list');
    const tag = createTag(value, 'dislike-tag', 'DietaryPrefs.DislikedIngredients');
    if (tagsList) tagsList.appendChild(tag);
    input.value = '';
}

function createTag(value, className, inputName) {
    const tag = document.createElement('span');
    tag.className = `tag ${className}`;

    if (className === 'allergy-tag') {
        tag.innerHTML = `
            <i class="fas fa-circle-exclamation"></i> ${value}
            <button type="button" class="remove-tag" onclick="removeTag(this)">×</button>
            <input type="hidden" name="${inputName}" value="${value}" />
        `;
    } else {
        tag.innerHTML = `
            ${value}
            <button type="button" class="remove-tag" onclick="removeTag(this)">×</button>
            <input type="hidden" name="${inputName}" value="${value}" />
        `;
    }

    return tag;
}

function removeTag(button) {
    const tag = button.closest('.tag');
    if (tag) tag.remove();
}

// ---------- Dangerous action ----------
function confirmDelete() {
    if (confirm('Are you sure you want to delete your account? This action cannot be undone and all your data will be permanently deleted.')) {
        if (confirm('This is your last chance. Are you absolutely sure you want to delete your account?')) {
            window.location.href = '/Settings/DeleteAccount';
        }
    }
}
