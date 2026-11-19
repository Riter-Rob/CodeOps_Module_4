# Day 04 Exercises: Framework Foundations

## Swagger URL
- Swagger UI Endpoint: `http://localhost:5217/swagger`

## Exercise Answers and Observations

### Exercise 4: Service Lifetimes Experiment
- **Transient (`AddTransient`):** A new instance is created every time the service is requested. Each injection receives a newly allocated object.
- **Scoped (`AddScoped`):** One instance is created per HTTP request lifecycle. Any controller or helper resolving the service during the same request shares the exact same instance, but a subsequent request receives a fresh instance.
- **Singleton (`AddSingleton`):** A single instance is created once when first requested and kept for the lifetime of the application. All requests and callers share the exact same instance across the entire application lifecycle.

### Exercise 5: Payment Provider Switch
Switched from `TeleBirrProvider` to `CbeBirrProvider` by updating a single registration line in `Program.cs`:
```csharp
builder.Services.AddScoped<IPaymentProvider, CbeBirrProvider>();
```
No controller or consumer classes were modified, demonstrating the Dependency Inversion Principle.

### Exercise 7: Missing Service Registration Exception
Removing `builder.Services.AddScoped<IClock, UtcClock>()` produces:
```text
System.InvalidOperationException: Unable to resolve service for type 'AddisEats.Api.Services.IClock' while attempting to activate 'AddisEats.Api.Controllers.HealthController'.
```
**Meaning:** The ASP.NET Core dependency injection container detected that `HealthController` requires `IClock` in its constructor, but no registration for `IClock` exists in `IServiceCollection`.

### Exercise 8: Middleware Order (Authentication vs Authorization)
Placing `app.UseAuthorization()` before `app.UseAuthentication()` breaks security. Authorization checks whether a user has permissions before Authentication has inspected the request token to determine who the user is. Consequently, every protected endpoint rejects requests with `401 Unauthorized` because the user identity remains unknown when authorization runs.
