# GastroFlow – Business Rules

## Category Rules

- Category IDs must be unique and positive.
- Category names cannot be empty.
- Duplicate category names are not allowed.
- Categories referenced by products or orders cannot be deleted.

## Menu Item Rules

- Product IDs must be unique and positive.
- Product names cannot be empty.
- Product prices must be greater than zero.
- Every product must belong to an existing category.
- Unavailable products cannot be added to orders.
- Products referenced by existing orders cannot be deleted.

## Order Rules

- Order IDs must be unique and positive.
- Table numbers must be positive.
- Product quantities must be greater than zero.
- Empty orders cannot enter the Preparing status.
- Completed and cancelled orders cannot be modified.
- Product prices are preserved when added to an order.

## Discount Rules

- Discount percentages must be between 0 and 100.
- Category discounts apply only to matching products.
- Discount amounts cannot exceed the subtotal.
- Adding or removing products resets the applied discount.

## Reporting Rules

- Only completed orders contribute to revenue.
- Cancelled orders are excluded from revenue.
- Product sales are calculated using sold quantities.
- Net revenue equals gross revenue minus discounts.

## Data Integrity Rules

- Duplicate record IDs are rejected.
- Invalid record relationships are rejected.
- Corrupted JSON files must not be silently overwritten.
- Existing data files are backed up before replacement.
