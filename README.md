# PropertySearch AI

## Visit https://propertysearch.azurewebsites.net/

AI-powered natural language property search built with **.NET, Blazor, and Azure**.

Instead of using traditional filter forms, users can search for properties using **natural language queries**, such as:


The system interprets the query, extracts structured parameters, and retrieves relevant property listings.

---

# Demo Queries

Try searching with examples like:

- `2 bedroom apartment in Rondebosch under 2 million`
- `student apartments near UCT`
- `sea view apartments in Camps Bay`
- `houses in Claremont with 3 bedrooms`


# Tech Stack

## Frontend
- **Blazor Server**
- C#
- CSS
- Infinite scroll UI
- Query history sidebar

## Backend
- **ASP.NET Core Web API**
- REST API endpoints
- AI query parsing
- Web scraping services

## AI
- **OpenAI**
- Natural language → structured search parameters

## Data Processing
- CSV suburb mapping
- Property listing normalization

## Infrastructure
- **Azure App Services**
- Azure publish profiles

---

# Features

## Natural Language Search
Users can search properties conversationally instead of using complex filters.

Example:
3 bedroom house in Claremont under 5 million


The AI extracts:


Bedrooms: 3
Suburb: Claremont
MaxPrice: 5000000
PropertyType: House


---

## Infinite Scroll
Results load progressively while scrolling to improve performance and UX.

---

## Property Cards
Each listing displays:

- Property image
- Price
- Title
- Suburb
- Bedrooms
- Bathrooms
- Link to the original listing

---

## Query History Sidebar
Searches are automatically stored in the sidebar and can be clicked to reload results.

---

## AI Suggestions
Quick query suggestions appear below the search bar.

---

## Cancel Search
Search can be interrupted using a **Stop button**, which cancels the active API request.


# API Endpoint

Search endpoint:


GET /api/property/intent?query={natural_language_query}


Example:


GET /api/property/intent?query=2 bedroom apartment in rondebosch under 2 million


Response example:

```json
{
  "listings": [
    {
      "title": "Modern Apartment",
      "price": "R1 850 000",
      "suburb": "Rondebosch",
      "image": "...",
      "bedrooms": 2,
      "bathrooms": 1,
      "link": "..."
    }
  ]
}

