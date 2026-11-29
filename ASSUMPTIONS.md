# Assumptions

## Step 1 Assumptions

1. A parcel is a box with three dimensions as Length, Width and Height. All are in centimetres. Decimals are allowed.
2. The largest dimension is what decides the size type. For example, if the parcel size is 5x5x51, then the parcel still belongs to "large" category.
3. Size limits are strictly less than. So if a dimension is exactly on a limit, it goes up a size. 
4. Every dimension must be non-zero and positive. If any dimension is zero or negative it is an invalid case. 
5. An empty order is acceptable and returns a total cost of $0.
6. If the order has even one invalid parcel the whole order fails. 
7. All costs are in one currency (dollars). They are exact amounts so no rounding is needed.

## Step 2 Assumptions
1. Speedy shipping is chosen for the whole order not per parcel.
2. Its cost equals the total of the parcel costs so the order total doubles.
3. It appears as its own item, and the parcel costs don't change.
