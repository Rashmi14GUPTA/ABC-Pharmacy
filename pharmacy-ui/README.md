ABC Pharmacy Application

Technology Stack:

* ASP.NET Core Web API (.NET 8)
* React (Vite)
* JSON File Storage
* 4-Layer Architecture

Features Implemented:

1. View list of medicines
2. Add medicine details
3. Search medicine by name
4. Color indication:

   * Red for medicines expiring within 30 days
   * Yellow for low stock (<10)
5. Medicine sale record maintenance
6. Sales API to reduce stock and maintain sales history

Project Setup Steps:

Backend:

1. Open ABCPharmacy.API in Visual Studio
2. Run the project using Ctrl + F5
3. Swagger will open automatically

Frontend:

1. Open terminal inside pharmacy-ui
2. Run:
   npm install
3. Run:
   npm run dev
4. Open:
   http://localhost:5173

Notes:

* Data is stored in JSON files under Data folder.
* Medicines and sales are maintained in medicines.json and sales.json.
