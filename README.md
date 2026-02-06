# 🧾 Monk Coupons Backend – Take-Home Assignment

## Overview

This project implements a **coupon management and evaluation system** supporting multiple coupon strategies with strong validation, clean architecture, and extensible design.

The system allows:

* Creating and managing coupons
* Validating coupons at creation time
* Evaluating applicable coupons for a cart
* Applying a selected coupon to a cart

The focus of this implementation is **correctness, extensibility, and clarity**, rather than only feature completion.

---

## ✅ Implemented Features

### Supported Coupon Types

The system supports **three coupon strategies**, each implemented using the Strategy pattern.

#### 🔹 CartWise Coupon

* Applies discount based on **total cart value**
* Supports:

  * Percentage discount
  * Flat discount
  * Optional maximum discount cap
  * Minimum cart value threshold

#### 🔹 ProductWise Coupon

* Applies discount only to a **specific product**
* Supports:

  * Percentage discount
  * Flat discount
  * Optional maximum discount cap

#### 🔹 BxGy (Buy X Get Y) Coupon

* Buy certain quantities of products to get other products free
* Supports:

  * Multiple buy products
  * Multiple get products
  * Repetition limit
  * Cheapest-item-first free item selection

---

## 🔐 Coupon Creation Validation

Coupons are **validated at creation time**, ensuring invalid coupons never enter the system.

Validation includes:

* JSON structure correctness
* Enum correctness (string-based enums supported)
* Discount bounds and caps
* Threshold constraints
* Product ID and quantity validation
* BxGy overlap prevention
* Repetition limit enforcement

This guarantees that **runtime strategies always operate on valid, trusted data**.

---

## ⚙️ Coupon Evaluation & Application

* `POST /coupons/applicable` evaluates all active coupons for a given cart
* `POST /coupons/apply/{id}` applies a selected coupon and returns:

  * Total price
  * Total discount
  * Final price
  * Per-item discount breakdown

Discount calculation is **deterministic, idempotent, and side-effect free**.

---

## 🧠 Architectural Design

### Strategy Pattern

Each coupon type is implemented as a separate strategy, resolved dynamically at runtime.

```
CouponType → StrategyResolver → CouponStrategy
```

This enables:

* Easy addition of new coupon types
* Isolation of business logic
* No conditional branching in services

---

### PrepareContext Optimization

Each strategy follows a unified flow:

```
PrepareContext → CalculateDiscount → Apply
```

Key optimizations:

* Coupon `detailsJson` is deserialized **only once**
* Shared context reused across operations
* No repeated JSON parsing
* Clear separation between applicability and mutation

---

### Shared Deserialization Layer

A centralized deserializer ensures:

* Consistent enum handling
* Shared `JsonSerializerOptions`
* No duplication across validators and strategies

This avoids subtle serialization bugs and keeps behavior consistent across the system.

---

### Clean Layered Architecture

```
Controllers
  ↓
Application Services
  ↓
Validators / Strategies
  ↓
Repositories
  ↓
Database
```

Responsibilities are clearly separated:

* Controllers → HTTP orchestration
* Services → business flow
* Validators → invariant enforcement
* Strategies → runtime discount logic
* Repositories → persistence only

---

## 🔁 Coupon Lifecycle APIs

In addition to coupon evaluation APIs, lifecycle management is supported:

* `PUT /coupons/{id}`

  * Updates coupon activation status or expiry date
  * Coupon structure (type & details) is immutable

* `DELETE /coupons/{id}`

  * Soft-deactivates a coupon
  * Prevents future application while preserving data integrity

---

## ⚖️ Assumptions Made

To keep the system deterministic and maintainable, the following assumptions were made:

* Coupons do **not stack**
* Only one coupon can be applied at a time
* Coupons are **immutable after creation**
* DELETE performs a **soft delete**
* BxGy coupons **do not allow overlap** between buy and get products
* Product existence is not validated at creation time
* Inventory and stock availability are out of scope
* Prices are assumed to be non-negative
* Expiry handling is minimal and future-ready

All assumptions are explicit and can be relaxed without refactoring the core architecture.

---

## 🚧 Considered but Not Implemented (Intentionally)

The following features were considered but deferred to avoid over-engineering:

* Coupon stacking and prioritization
* Per-user coupon usage limits
* Time-window-based coupons
* Category-based coupons
* Inventory-aware BxGy coupons
* Coupon audit logs and history
* Partial coupon application across multiple carts

The current architecture allows these features to be added cleanly in future iterations.

---

## 🧪 Test Coverage

### Positive Coupon Creation Tests

* CartWise: percentage & flat discounts with caps
* ProductWise: valid product-specific discounts
* BxGy: buy-get logic with repetition limits

### Negative Coupon Creation Tests

* Invalid thresholds and discount values
* Percentage > 100
* Flat discount exceeding cap
* Invalid product IDs
* Empty buy/get lists
* Negative quantities
* Overlapping buy & get products
* Invalid repetition limits

All invalid coupons fail **at creation time**.

---

### Happy-Path Apply Tests

* CartWise: proportional discount distribution with caps
* ProductWise: discount applied only to target product
* BxGy: correct repetition calculation and cheapest-item selection

---

## 📌 API Summary

| Method   | Endpoint              | Description                                   |
| -------- |-----------------------| --------------------------------------------- |
| `POST`   | `/coupons`            | Create a new coupon                           |
| `GET`    | `/coupons`            | Fetch all coupons                             |
| `GET`    | `/coupons/{id}`       | Fetch coupon by ID                            |
| `PUT`    | `/coupons/{id}`       | Update coupon lifecycle (activation / expiry) |
| `DELETE` | `/coupons/{id}`       | Soft-deactivate coupon                        |
| `POST`   | `/applicable-coupons` | Get applicable coupons for a cart             |
| `POST`   | `/apply-coupon/{id}`  | Apply a coupon to a cart                      |

---

## 🏁 Final Notes

This implementation emphasizes:

* **Correctness over shortcuts**
* **Explicit validation**
* **Clear extensibility**
* **Readable, testable code**

The system is designed to scale naturally with new coupon types and rules while maintaining strict correctness guarantees.
