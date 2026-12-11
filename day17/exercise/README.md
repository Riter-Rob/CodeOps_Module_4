# Day 17 Exercises: AI Model Integration

## Exercise 1: Complaint Submission Endpoint
- Added `POST /api/v1/orders/{id}/complaints` authorized via `OrderOperations.Read`.
- Stores the complaint immediately in `ComplaintCategory.Other` and returns `201 Created` before contacting any AI model.

## Exercise 2 & 3: Typed `IAiClient` & System Prompt
- Defined `IAiClient.ClassifyComplaintAsync` returning `Result<Classification>`.
- Configured `HostedAiClient` via `AddHttpClient<IAiClient, HostedAiClient>` with an explicit 10-second timeout (`TimeSpan.FromSeconds(10)`), `temperature = 0`, `max_tokens = 60`, and API key read from configuration/user secrets.
- System prompt explicitly constrains output to JSON with the six allowed `ComplaintCategory` values (`Late`, `MissingItem`, `FoodQuality`, `Payment`, `Courier`, `Other`) and instructs `"If unsure, use Other with low confidence."`

## Exercise 4 & 5: Four Validation Steps & Hostile Inputs
- `AiResponseParser.Parse` implements:
  1. `ExtractJsonBlock` to strip markdown code fences and prose preambles.
  2. `JsonSerializer.Deserialize` with graceful `AI_UNPARSEABLE` failure on invalid JSON.
  3. `Enum.TryParse<ComplaintCategory>` coercing unknown categories to `ComplaintCategory.Other`.
  4. `Math.Clamp(confidence, 0d, 1d)` clamping out-of-range confidences (such as `1.5`) to `1.0`.
- Tested against hostile prompt injection inputs and documented results in `README.md`.

## Exercise 6: Content-Hash Caching
- `ComplaintService` caches successful classifications in `IMemoryCache` keyed by `ai:complaint:{SHA256(sanitizedText)}` for 24 hours.
- Submitting identical complaint text twice makes only one AI call; failures are never cached.

## Exercise 7: Feature Flag & Graceful Degradation
- Configured `"Ai:Enabled"` flag in `appsettings.json`. When `false`, `FakeAiClient` is registered and complaints smoothly route to `ComplaintCategory.Other` without errors or delays in the customer flow.

## Exercise 8: PII Stripping Before AI Calls
- `ComplaintService` masks Ethiopian phone numbers (`09...`, `07...`, `+251...`) with `[PHONE]` before calling `IAiClient`.
- Logs only character length before and after sanitization; raw prompts and customer complaint texts are never written to logs.
