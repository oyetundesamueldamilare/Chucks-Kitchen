TECHNICAL DESIGN DOCUMENT: 



CHUKS KITCHEN BACKEND MVP



To: TrueMinds Innovations

By: Oyetunde Samuel Damilare

Date: February 16, 2026

Subject: Backend API Delivery for Chuks Kitchen Ordering System





Executive Summary



This document outlines the technical implementation of the Chuks Kitchen Backend API. Built using C# and .NET 10, the system provides a scalable solution for user registration, menu management, and order processing. The architecture follows a "Safety-First" engineering approach, ensuring data integrity and system reliability during peak hours.



System Architecture



The application is built as a RESTful Web API utilizing the following stack:

•	Language: C# 12 / .NET 10

•	Data Layer: Entity Framework Core (In-Memory Persistence)

•	Documentation: Swagger / OpenAPI 3.0

•	Design Pattern: Controller-Service-Repository (Simplified for MVP)



Functional Specifications



User Authentication \& Referrals

•	Logic: Users register with an email and an optional referral code.

•	Validation: The system performs a duplicate check to prevent multiple accounts per email.

•	Security: Passwords are processed via the API and a 6-digit OTP is generated for account verification.



Food Menu Management

•	Inventory Control: Admins can add items with specific price points.

•	Availability Toggle: Items can be marked as "Unavailable" (e.g., out of stock), which automatically hides them from the customer’s view without deleting the record.



Order Processing \& Price Locking

•	The Problem: Menu prices often change, but historical receipts must remain accurate.

•	The Solution: At the moment of order placement, the API "snapshots" the current price and saves it into the OrderItem table.

•	Validation: Orders are rejected if any requested item is currently marked as "Unavailable."



Logic Diagrams (Sequence of Operations)



A. Registration Flow

1\.	User Input (Email, Pass, Referral) → API Validation.

2\.	Duplicate Check: IF Email exists → Return 400 Error.

3\.	Success Path: Save User → Return 200 OK + OTP.



B. Ordering Flow

1\.	Input: Food IDs \& Quantities.

2\.	Verify: Check if all IDs exist and IsAvailable == true.

3\.	Calculation: $Total = sum(Price \\times Quantity)$.

4\.	Finalize: Create Order → Set Status to Pending → Return Total Bill.



Instructions for Reviewers



1\.	Launch: Open the .sln file in Visual Studio 2022 and press F5.

2\.	Explore: The Swagger UI will launch in the browser.

3\.	Test: Use the POST /api/Food endpoint to add items before attempting to place an order.



ASSUMPTION

For this MVP, the OTP is returned in the API response instead of being sent via real email (to save time).

