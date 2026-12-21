classDiagram
direction TB

class MenuItem {
<<abstract>>
+int Id
+string Name
+decimal Price
+int CategoryId
+bool IsAvailable
+UpdateName(string name)
+UpdatePrice(decimal price)
+UpdateCategory(int categoryId)
+SetAvailability(bool available)
+GetDescription() string
}

class Food {
+bool IsVegetarian
+SetVegetarian(bool value)
+GetDescription() string
}

class Drink {
+int VolumeMl
+UpdateVolume(int volumeMl)
+GetDescription() string
}

class Dessert {
+bool ContainsSugar
+SetSugarContent(bool value)
+GetDescription() string
}

class Category {
+int Id
+string Name
+UpdateName(string name)
}

class Order {
+int Id
+int TableNumber
+DateTime CreatedAt
+OrderStatus Status
+decimal Subtotal
+decimal DiscountAmount
+decimal Total
+AddItem(MenuItem item, int quantity)
+RemoveItem(int menuItemId)
+ApplyDiscount(string name, decimal amount)
+StartPreparing()
+Complete()
+Cancel()
}

class OrderItem {
+int MenuItemId
+int CategoryId
+string Name
+decimal UnitPrice
+int Quantity
+decimal TotalPrice
}

class IDiscountStrategy {
<<interface>>
+string Name
+CalculateDiscount(Order order) decimal
}

class NoDiscount
class PercentageDiscount {
+decimal Percentage
}
class CategoryDiscount {
+int CategoryId
+decimal Percentage
}

class OrderPricingService {
+CalculateDiscount()
+CalculateTotal()
+ApplyDiscount()
}

class IRepository~T~ {
<<interface>>
+GetAll()
+GetById(int id)
+Add(T entity)
+Update(T entity)
+Delete(int id)
}

class JsonRepository~T~
class MappedRepository~TDomain,TDto~

class CategoryService
class MenuService
class OrderService
class ReportService
class DataIntegrityService

MenuItem <|-- Food
MenuItem <|-- Drink
MenuItem <|-- Dessert

Category "1" -- "0.._" MenuItem : categorizes
Order "1" _-- "0.._" OrderItem : contains
MenuItem "1" -- "0.._" OrderItem : references

IDiscountStrategy <|.. NoDiscount
IDiscountStrategy <|.. PercentageDiscount
IDiscountStrategy <|.. CategoryDiscount

OrderPricingService ..> IDiscountStrategy
OrderPricingService ..> Order

IRepository <|.. JsonRepository
IRepository <|.. MappedRepository
MappedRepository --> IRepository : wraps

CategoryService --> IRepository
MenuService --> IRepository
OrderService --> IRepository
ReportService --> IRepository
DataIntegrityService --> IRepository

OrderService --> OrderPricingService
