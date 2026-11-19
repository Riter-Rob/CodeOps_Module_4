# Day 01 Exercises: Backend Fundamentals

**Track:** Shared — Backend Fundamentals (CodeOps Module 4, Day 51)  
**Target:** Conceptual understanding of HTTP, Client/Server architecture, and Status Codes.

---

### Exercise 1
**Question:** Write a paragraph explaining what a server is to someone who has never programmed, without using the words "computer" or "machine". Keep it under 120 words.

**Answer:**
> Think of a server like a clerk working at a busy order desk. The clerk never walks up to you first; instead, the clerk stands patiently and waits for someone to ask a question or place an order. When you walk up and hand over a written request, the clerk reads it, checks the records in the back room, prepares what you asked for, and hands you back a direct answer. Once that exchange is finished, the clerk immediately goes back to waiting for the next request. If nobody asks for anything, the clerk simply stays ready at the desk without leaving.

*(Word count: 98 words)*

---

### Exercise 2
**Question:** Open any website with the browser network tab visible. Pick three requests and record, for each: the method, the full path, the status code, and whether it carried a request body.

**Answer:**
Testing with an e-commerce / food delivery application (Addis Eats flow):

1. **Request 1:**
   - **Method:** `GET`
   - **Full Path:** `/api/v1/restaurants?area=Bole&page=1`
   - **Status Code:** `200 OK`
   - **Carried Request Body:** No (GET requests retrieve data using URL parameters and do not send a request body).

2. **Request 2:**
   - **Method:** `POST`
   - **Full Path:** `/api/v1/orders`
   - **Status Code:** `201 Created`
   - **Carried Request Body:** Yes (carried JSON body containing `restaurantId`, delivery `area`, and array of `items` with `menuItemId` and `qty`).

3. **Request 3:**
   - **Method:** `DELETE`
   - **Full Path:** `/api/v1/orders/91`
   - **Status Code:** `204 No Content`
   - **Carried Request Body:** No (DELETE identifies the target resource directly in the URL path and removes it).

---

### Exercise 3
**Question:** For one of those three requests, list four request headers and four response headers, and write one line on what each is doing.

**Answer:**
Examining **Request 2 (`POST /api/v1/orders`)**:

#### 4 Request Headers
1. `Host: api.addiseats.et`  
   Tells the receiving server network infrastructure which specific domain name this request is addressed to.
2. `Content-Type: application/json`  
   Informs the backend server that the request body is formatted as a JSON string.
3. `Accept: application/json`  
   Informs the server that the client expects the response body returned in JSON format.
4. `Authorization: Bearer eyJhbGciOi...`  
   Carries the security token proving who the caller is so the server can authenticate and authorize the order.

#### 4 Response Headers
1. `Status: 201 Created`  
   Confirms to the client that the server successfully processed the request and created a new order resource.
2. `Content-Type: application/json; charset=utf-8`  
   Tells the client that the returning response payload is encoded in UTF-8 JSON.
3. `Location: /api/v1/orders/91`  
   Gives the exact URL path where the newly created order can now be viewed or queried.
4. `Content-Length: 58`  
   Specifies the exact size of the returned response body in bytes.

---

### Exercise 4
**Question:** Write out a full HTTP request, by hand, that would create an order for two portions of menu item 7 at restaurant 14 in Bole, paid by TeleBirr. Include the method line, four headers, and a JSON body.

**Answer:**
```http
POST /api/v1/orders HTTP/1.1
Host: api.addiseats.et
Content-Type: application/json
Accept: application/json
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.e30.t-ae75_298457

{
  "restaurantId": 14,
  "area": "Bole",
  "paymentMethod": "TeleBirr",
  "items": [
    {
      "menuItemId": 7,
      "quantity": 2
    }
  ]
}
```

---

### Exercise 5
**Question:** Choose the correct status code for each of these eight outcomes and justify each in one line:
- (a) a list of restaurants is returned
- (b) an order is created
- (c) an order is cancelled and nothing is returned
- (d) the qty field arrives as "two"
- (e) the auth token has expired
- (f) a courier attempts to edit a menu
- (g) someone requests order 99999, which does not exist
- (h) your code throws an unhandled exception

**Answer:**
- **(a) `200 OK`** — The read operation succeeded and the requested list of restaurants is returned in the response body.
- **(b) `201 Created`** — A new order resource was successfully created on the server and is assigned its own URI.
- **(c) `204 No Content`** — The cancellation succeeded and the server has no response body to send back.
- **(d) `400 Bad Request`** — The client sent malformed input by providing string text `"two"` where an integer was required.
- **(e) `401 Unauthorized`** — The client lacks valid authentication credentials because the token has expired, so they must log in again.
- **(f) `403 Forbidden`** — The server recognized who the courier is, but couriers do not have permission to modify restaurant menus.
- **(g) `404 Not Found`** — The server could not locate any order matching the specified ID `99999`.
- **(h) `500 Internal Server Error`** — An unexpected server-side code failure occurred that was not handled by application logic.

---

### Exercise 6
**Question:** Find an API you use — any public one — and write down three things its contract promises you. Then name one thing it does not document that you would want to know before depending on it.

**Answer:**
**Target API:** GitHub REST API (`https://api.github.com`)

**Three Things Its Contract Promises:**
1. **Endpoint Paths & HTTP Verbs:** `GET /users/{username}` returns the user profile, and `GET /users/{username}/repos` returns their public repositories in JSON format.
2. **Standard HTTP Error Statuses:** Invalid input or missing required fields will return `422 Unprocessable Entity` or `400 Bad Request` with a structured JSON error object; missing items return `404 Not Found`.
3. **Explicit Rate Limiting Headers:** Every response includes `X-RateLimit-Limit`, `X-RateLimit-Remaining`, and `X-RateLimit-Reset` indicating exact remaining request allowances.

**One Thing It Does Not Document (or Leaves Ambiguous):**
- **Internal Service Latency SLAs Under Peak Load:** The documentation does not promise maximum response time guarantees (e.g. whether a search query will complete within 200ms or 2500ms when GitHub is under heavy global traffic), which is critical to know before setting client-side network timeouts.
