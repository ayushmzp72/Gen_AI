# Gen_AI

![Unity](https://img.shields.io/badge/Unity-6000.3.15f1-000000?logo=unity&logoColor=white)
![Local LLM](https://img.shields.io/badge/Ollama-qwen3.5%3A4b-16A34A)
![Architecture](https://img.shields.io/badge/AI-State--Grounded%20LLM-3B82F6)

> **A Unity 6 project exploring grounded, state-aware Generative AI using a local LLM — where the model reasons strictly over verified runtime data while C# owns every rule and action.**

## GenAI Implementation

Instead of using a static prompt or standalone chatbot, this project implements practical GenAI architecture inside a real-time game loop:

- **Local LLM Integration** — Connects Unity to **`qwen3.5:4b`** via **Ollama** (`OllamaClient.cs`), managing multi-turn conversation history (`system`, `user`, `assistant`) locally without cloud API dependencies.
- **Event-Driven Context Injection** — Pushes structured entity telemetry into conversation history once via `AddSystemNote` when triggered at runtime, keeping undiscovered state invisible to the model.
- **Grounded State & Guardrails** — Stores literal facts inside deterministic C# components (`LabEntity`) rather than stuffing secrets into system prompts; the LLM handles reasoning and dialogue while C# enforces world state and execution.
- **Validated Tool Loop *(Planned)*** — Extends the pipeline with structured tool calls (`list_devices`, `inspect_device`, `request_operation`), rule-based refusals (`ProtocolGate`), and human-in-the-loop approval (**Allow / Deny**).

```text
Runtime Event (C#)
  └─► Push Entity Telemetry (AddSystemNote)
        └─► Local LLM (Ollama / qwen3.5:4b)
              └─► Grounded Reply ─► [Planned] Rule Gate & Approval ─► Action
```

## Tech Stack

**Unity 6 (`6000.3.15f1`, URP)** · **C#** · **Ollama (`qwen3.5:4b`)**

## Quick Start

1. **Install Ollama and pull the local model:**
   ```bash
   ollama pull qwen3.5:4b
   ```
2. **Clone the repository:**
   ```bash
   git clone [https://github.com/ayushmzp72/Gen_AI.git](https://github.com/ayushmzp72/Gen_AI.git)
   cd Gen_AI
   ```
3. **Open in Unity 6:**
   Open **Unity Hub** → **Projects** → **Add**, select the cloned folder, and launch it with Editor version **`6000.3.15f1`** *(skip any prompt to upgrade to a newer patch)*.
4. **Run:**
   Ensure Ollama is running in the background, open your scene in Unity, and press **Play**.