-- Populate test data for user: itsrezanbelal@gmail.com
-- User ID: ff1daffb-5320-4092-953d-bc9878b7b48c
-- Created: 2025-12-02
-- Purpose: Add 39 diverse ingredients (17 fridge + 22 pantry) for testing the recommendation system

-- FRIDGE ITEMS (Type = 0) - 17 perishable items with expiry dates
INSERT INTO PantryItems (UserId, Name, Quantity, Unit, Type, CreatedAt, ExpiryDate) VALUES
('ff1daffb-5320-4092-953d-bc9878b7b48c', 'Salmon fillet', 400, 'grams', 0, '2025-12-02 12:00:00', '2025-12-09 00:00:00'),
('ff1daffb-5320-4092-953d-bc9878b7b48c', 'Ground pork', 500, 'grams', 0, '2025-12-02 12:00:00', '2025-12-09 00:00:00'),
('ff1daffb-5320-4092-953d-bc9878b7b48c', 'Tofu', 400, 'grams', 0, '2025-12-02 12:00:00', '2025-12-09 00:00:00'),
('ff1daffb-5320-4092-953d-bc9878b7b48c', 'Turkey breast', 500, 'grams', 0, '2025-12-02 12:00:00', '2025-12-09 00:00:00'),
('ff1daffb-5320-4092-953d-bc9878b7b48c', 'Greek yogurt', 500, 'grams', 0, '2025-12-02 12:00:00', '2025-12-09 00:00:00'),
('ff1daffb-5320-4092-953d-bc9878b7b48c', 'Mozzarella cheese', 250, 'grams', 0, '2025-12-02 12:00:00', '2025-12-09 00:00:00'),
('ff1daffb-5320-4092-953d-bc9878b7b48c', 'Parmesan cheese', 200, 'grams', 0, '2025-12-02 12:00:00', '2025-12-09 00:00:00'),
('ff1daffb-5320-4092-953d-bc9878b7b48c', 'Feta cheese', 200, 'grams', 0, '2025-12-02 12:00:00', '2025-12-09 00:00:00'),
('ff1daffb-5320-4092-953d-bc9878b7b48c', 'Heavy cream', 500, 'milliliters', 0, '2025-12-02 12:00:00', '2025-12-09 00:00:00'),
('ff1daffb-5320-4092-953d-bc9878b7b48c', 'Bell peppers', 300, 'grams', 0, '2025-12-02 12:00:00', '2025-12-09 00:00:00'),
('ff1daffb-5320-4092-953d-bc9878b7b48c', 'Carrots', 400, 'grams', 0, '2025-12-02 12:00:00', '2025-12-09 00:00:00'),
('ff1daffb-5320-4092-953d-bc9878b7b48c', 'Spinach', 200, 'grams', 0, '2025-12-02 12:00:00', '2025-12-09 00:00:00'),
('ff1daffb-5320-4092-953d-bc9878b7b48c', 'Mushrooms', 250, 'grams', 0, '2025-12-02 12:00:00', '2025-12-09 00:00:00'),
('ff1daffb-5320-4092-953d-bc9878b7b48c', 'Broccoli', 300, 'grams', 0, '2025-12-02 12:00:00', '2025-12-09 00:00:00'),
('ff1daffb-5320-4092-953d-bc9878b7b48c', 'Ginger root', 100, 'grams', 0, '2025-12-02 12:00:00', '2025-12-09 00:00:00'),
('ff1daffb-5320-4092-953d-bc9878b7b48c', 'Lemon', 3, 'pieces', 0, '2025-12-02 12:00:00', '2025-12-09 00:00:00'),
('ff1daffb-5320-4092-953d-bc9878b7b48c', 'Tomatoes', 500, 'grams', 0, '2025-12-02 12:00:00', '2025-12-09 00:00:00');

-- PANTRY ITEMS (Type = 1) - 22 shelf-stable items without expiry dates
INSERT INTO PantryItems (UserId, Name, Quantity, Unit, Type, CreatedAt, ExpiryDate) VALUES
('ff1daffb-5320-4092-953d-bc9878b7b48c', 'Rice', 1000, 'grams', 1, '2025-12-02 12:00:00', NULL),
('ff1daffb-5320-4092-953d-bc9878b7b48c', 'Quinoa', 500, 'grams', 1, '2025-12-02 12:00:00', NULL),
('ff1daffb-5320-4092-953d-bc9878b7b48c', 'All-purpose flour', 1000, 'grams', 1, '2025-12-02 12:00:00', NULL),
('ff1daffb-5320-4092-953d-bc9878b7b48c', 'Breadcrumbs', 200, 'grams', 1, '2025-12-02 12:00:00', NULL),
('ff1daffb-5320-4092-953d-bc9878b7b48c', 'Chickpeas', 400, 'grams', 1, '2025-12-02 12:00:00', NULL),
('ff1daffb-5320-4092-953d-bc9878b7b48c', 'Diced tomatoes', 400, 'grams', 1, '2025-12-02 12:00:00', NULL),
('ff1daffb-5320-4092-953d-bc9878b7b48c', 'Coconut milk', 400, 'milliliters', 1, '2025-12-02 12:00:00', NULL),
('ff1daffb-5320-4092-953d-bc9878b7b48c', 'Sesame oil', 250, 'milliliters', 1, '2025-12-02 12:00:00', NULL),
('ff1daffb-5320-4092-953d-bc9878b7b48c', 'Soy sauce', 250, 'milliliters', 1, '2025-12-02 12:00:00', NULL),
('ff1daffb-5320-4092-953d-bc9878b7b48c', 'Rice vinegar', 250, 'milliliters', 1, '2025-12-02 12:00:00', NULL),
('ff1daffb-5320-4092-953d-bc9878b7b48c', 'Fish sauce', 200, 'milliliters', 1, '2025-12-02 12:00:00', NULL),
('ff1daffb-5320-4092-953d-bc9878b7b48c', 'Balsamic vinegar', 250, 'milliliters', 1, '2025-12-02 12:00:00', NULL),
('ff1daffb-5320-4092-953d-bc9878b7b48c', 'Tahini', 300, 'grams', 1, '2025-12-02 12:00:00', NULL),
('ff1daffb-5320-4092-953d-bc9878b7b48c', 'Honey', 500, 'grams', 1, '2025-12-02 12:00:00', NULL),
('ff1daffb-5320-4092-953d-bc9878b7b48c', 'Sugar', 1000, 'grams', 1, '2025-12-02 12:00:00', NULL),
('ff1daffb-5320-4092-953d-bc9878b7b48c', 'Baking powder', 200, 'grams', 1, '2025-12-02 12:00:00', NULL),
('ff1daffb-5320-4092-953d-bc9878b7b48c', 'Basil', 50, 'grams', 1, '2025-12-02 12:00:00', NULL),
('ff1daffb-5320-4092-953d-bc9878b7b48c', 'Turmeric', 50, 'grams', 1, '2025-12-02 12:00:00', NULL),
('ff1daffb-5320-4092-953d-bc9878b7b48c', 'Cayenne pepper', 50, 'grams', 1, '2025-12-02 12:00:00', NULL),
('ff1daffb-5320-4092-953d-bc9878b7b48c', 'Thyme', 50, 'grams', 1, '2025-12-02 12:00:00', NULL),
('ff1daffb-5320-4092-953d-bc9878b7b48c', 'Bay leaves', 20, 'grams', 1, '2025-12-02 12:00:00', NULL),
('ff1daffb-5320-4092-953d-bc9878b7b48c', 'Cornstarch', 400, 'grams', 1, '2025-12-02 12:00:00', NULL);

-- Summary:
-- Total new items: 39 (17 fridge + 22 pantry)
-- Combined with existing 19 items = 58 total items for user
-- Expected counts: Type 0 (Fridge) = 24 items, Type 1 (Pantry) = 34 items
