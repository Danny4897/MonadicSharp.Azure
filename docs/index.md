---
layout: home

hero:
  name: "MonadicSharp.Azure"
  text: "Railway-Oriented Programming for Azure"
  tagline: "Every SDK call wrapped in Result<T> or Option<T>. No scattered try/catch, no null checks — just composable pipelines."
  actions:
    - theme: brand
      text: Get Started
      link: /getting-started
    - theme: alt
      text: Packages
      link: /packages/core
    - theme: alt
      text: GitHub
      link: https://github.com/Danny4897/MonadicSharp.Azure

features:
  - icon: ⚡
    title: Azure Functions
    details: v4 Isolated Worker integration. Handlers return Result<IActionResult> — HTTP status codes map automatically from your typed errors. No try/catch at the function boundary.
    link: /packages/functions
    linkText: Functions docs

  - icon: 🌌
    title: CosmosDb
    details: Container operation extensions — read, upsert, delete, query. NotFound becomes Option<T>, conflicts become typed errors. Cosmos exceptions never escape your service layer.
    link: /packages/cosmosdb
    linkText: CosmosDb docs

  - icon: 📨
    title: Service Bus
    details: Sender and receiver wrappers that return Result<T>. Dead-letter and poison message handling as first-class typed errors — no unhandled MessageLockLostException.
    link: /packages/messaging
    linkText: Messaging docs

  - icon: 📦
    title: Blob Storage
    details: Upload, download, and delete as Result<T>. Blob not found returns Option<T>. Quota and access errors are typed — catch them exactly where they matter.
    link: /packages/storage
    linkText: Storage docs

  - icon: 🔑
    title: Key Vault
    details: Secret access as Result<string>. Missing secrets become typed SecretError, not KeyVaultErrorException. Compose secret retrieval directly in your initialization pipelines.
    link: /packages/keyvault
    linkText: KeyVault docs

  - icon: 🤖
    title: Azure OpenAI
    details: Chat completions and embeddings as Result<T>. Rate limits, token exhaustion, and content filtering all surface as typed AzureAiError — composable with MonadicSharp.AI.
    link: /packages/openai
    linkText: OpenAI docs
---

<div class="vp-doc" style="max-width: 1152px; margin: 0 auto; padding: 0 clamp(24px, 5vw, 64px) 48px;">

## What's new in v1.1.0

- Adds .NET 10 and .NET 11 targets for all seven Azure packages while retaining .NET 8, and updates the core dependency to MonadicSharp 1.6.0.
- Adds a [runnable .NET 11 isolated-worker Functions sample](https://github.com/Danny4897/MonadicSharp.Azure/tree/v1.1.0/samples/Net11.FunctionApp) that maps a successful `Result<T>` to HTTP 200 and a validation error to HTTP 400. See [SDK, hosting and local run instructions](./packages/functions#net-11-isolated-worker-sample).

[GitHub release](https://github.com/Danny4897/MonadicSharp.Azure/releases/tag/v1.1.0) · [NuGet (Core)](https://www.nuget.org/packages/MonadicSharp.Azure.Core/1.1.0) · [MonadicSharp Core](https://danny4897.github.io/MonadicSharp/)

</div>
