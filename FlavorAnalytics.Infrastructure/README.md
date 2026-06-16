# 💾 FlavorAnalytics.Infrastructure Layer

This layer manages all external data concerns, communication, and persistence mechanisms:
* **Data Persistence:** Implements repository abstractions using **Dapper** and raw SQL syntax tuned against explicit `FA.*` schemas.
* **Resilience:** Integrates decoupled asynchronous retry blocks (`RetryHelper`) to handle network interruptions or target locking securely.
* **Cloud Storage:** Implements `IImageService` via `Azure.Storage.Blobs` to isolate file uploading assets smoothly from the domain layer.