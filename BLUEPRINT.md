# Senior Engineer AI Upskilling Strategy

## Problem Statement
Upskill as a senior C#/AWS/React/Kafka engineer to deeply understand and build agentic AI systems — from theory through SDKs to production architecture. Anchor learning to certifications and a capstone project that combines all skills.

## Current State
- Already vibe-coding tools with Copilot CLI and Cursor (strong practical AI user)
- Uses agentic workflows but lacks deep understanding of internals
- AWS Solutions Architect Associate (completed or nearly)
- Stack: C#/.NET, AWS, React, Kafka

## Strategy: "Build to Learn, Certify to Prove"

The core principle: **every learning block produces a working artifact** (not just notes). Certifications provide external deadlines and validation. The capstone project grows incrementally as you learn each layer.

---

## Phase 1: Agentic AI Foundations (Weeks 1–6)

### Goal
Understand how AI agents work internally: tool use, planning loops, memory, orchestration patterns.

### Learning Path
1. **How LLMs become agents** — understand the ReAct pattern, tool-calling protocols, function calling, chain-of-thought
2. **Agent architectures** — single-agent vs multi-agent, supervisor/worker patterns, event-driven agents
3. **Memory systems** — short-term (context window), long-term (vector stores, knowledge graphs), episodic
4. **Planning & reasoning** — tree-of-thought, plan-then-execute, reflection loops

### Key Resources
- [Anthropic's "Building effective agents" guide](https://docs.anthropic.com/en/docs/build-with-claude/prompt-engineering/building-effective-agents)
- [Microsoft AutoGen documentation](https://microsoft.github.io/autogen/) — multi-agent patterns
- [Semantic Kernel docs](https://learn.microsoft.com/en-us/semantic-kernel/) — C# native agent SDK
- DeepLearning.AI short courses: "AI Agents in LangGraph", "Multi AI Agent Systems with crewAI"
- Andrew Ng's agentic AI design patterns (free talks/articles)

### Artifact to Build
**Mini-project: "Agent Anatomy Explorer"** — Build a simple C# console app using Semantic Kernel that demonstrates each agent pattern (ReAct loop, tool use, memory retrieval, multi-step planning). This becomes your reference implementation.

### Certification Target
- **GitHub Copilot Certification** (target: end of Week 6)
  - Validates your AI-assisted development skills
  - Directly relevant to your daily workflow
  - Study: [GitHub Copilot certification prep](https://resources.github.com/learn/certifications/)

---

## Phase 2: SDK Mastery & Custom Agent Building (Weeks 7–12)

### Goal
Build custom agents and tools using production SDKs, specifically Semantic Kernel (C# native) and understand the broader ecosystem.

### Learning Path
1. **Semantic Kernel deep dive** — plugins, planners, kernel functions, AI connectors
2. **Tool/Function design** — how to expose your existing services as agent tools
3. **Agent orchestration** — Semantic Kernel Agents framework, process framework
4. **Prompt engineering for agents** — system prompts, few-shot for tool selection, structured outputs
5. **AWS Bedrock integration** — using Claude/Titan models via AWS SDK in C#

### Key Resources
- [Semantic Kernel GitHub samples](https://github.com/microsoft/semantic-kernel/tree/main/dotnet/samples)
- [AWS Bedrock .NET SDK docs](https://docs.aws.amazon.com/bedrock/latest/userguide/what-is-bedrock.html)
- Microsoft Learn path: "Develop AI agents using Azure OpenAI and Semantic Kernel"
- Book: "Building AI Applications with Microsoft Semantic Kernel" (O'Reilly)

### Artifact to Build
**Project: "DevOps AI Agent"** — An agent that can:
- Read your PR diffs and suggest improvements
- Run and interpret test results
- Generate deployment plans from infrastructure changes
- Coordinate with sub-agents for specialized tasks (security review, performance analysis)

### Certification Target
- **AWS Developer Associate** (target: end of Week 12 / Month 3)
  - Builds on your SA Associate knowledge
  - Covers Lambda, API Gateway, DynamoDB, SQS — all relevant to agent deployment
  - Study: Tutorials Dojo practice exams + hands-on labs

---

## Phase 3: Production AI Architecture (Weeks 13–20)

### Goal
Learn how to architect AI agents into production systems with proper guardrails, evaluation, observability, and event-driven coordination.

### Learning Path
1. **Evaluation & testing** — how to measure agent quality (accuracy, hallucination rate, task completion)
2. **Guardrails & safety** — input/output validation, content filtering, cost controls, rate limiting
3. **Observability** — tracing agent decisions, token usage monitoring, latency tracking
4. **Event-driven AI patterns** — Kafka as agent message bus, CQRS with AI decision-making
5. **Deployment patterns** — containerized agents on ECS, serverless agents on Lambda, scaling strategies

### Key Resources
- [Confluent Kafka + AI patterns](https://developer.confluent.io/) — event-driven AI architectures
- [AWS Well-Architected AI/ML Lens](https://docs.aws.amazon.com/wellarchitected/latest/machine-learning-lens/)
- Book: "Designing Machine Learning Systems" by Chip Huyen (production patterns)
- [LangSmith](https://docs.smith.langchain.com/) / [Semantic Kernel telemetry](https://learn.microsoft.com/en-us/semantic-kernel/concepts/enterprise-readiness/observability/) — observability patterns

### Artifact to Build
**Project: "Agent Orchestration Platform"** — Extend the DevOps AI Agent into a multi-agent platform:
- Kafka-based event bus for agent communication
- React dashboard showing agent decisions, traces, and metrics
- Evaluation pipeline that tests agents against golden datasets
- Cost tracking and circuit breakers

### Certification Target
- **Confluent Certified Developer for Apache Kafka (CCDAK)** (target: end of Week 20)
  - Validates your event-streaming architecture skills
  - Directly relevant to agent coordination patterns
  - Study: Confluent training + Kafka Streams hands-on

---

## Phase 4: Capstone Integration & Advanced Certs (Weeks 21–30)

### Goal
Combine everything into a production-grade capstone project. Pursue advanced certifications.

### Capstone Project: "Autonomous Engineering Platform"

A full-stack AI-powered engineering automation platform:

```
┌─────────────────────────────────────────────────────────┐
│                    React Dashboard                        │
│  (Agent monitoring, configuration, manual overrides)     │
└─────────────────────┬───────────────────────────────────┘
                      │
┌─────────────────────▼───────────────────────────────────┐
│              C# / .NET 8 API Gateway                     │
│         (Semantic Kernel Agent Orchestrator)              │
└──────┬──────────────┬──────────────────┬────────────────┘
       │              │                  │
┌──────▼──────┐ ┌────▼────────┐ ┌──────▼──────────┐
│ Code Review │ │  Deployment │ │  Incident       │
│ Agent       │ │  Agent      │ │  Response Agent │
└──────┬──────┘ └────┬────────┘ └──────┬──────────┘
       │              │                  │
┌──────▼──────────────▼──────────────────▼────────────────┐
│                   Apache Kafka                            │
│  (Event bus: PR events, deploy events, alerts)           │
└──────┬──────────────┬──────────────────┬────────────────┘
       │              │                  │
┌──────▼──────┐ ┌────▼────────┐ ┌──────▼──────────┐
│ GitHub      │ │  AWS ECS/   │ │  CloudWatch/    │
│ Webhooks    │ │  Lambda     │ │  PagerDuty      │
└─────────────┘ └─────────────┘ └─────────────────┘
```

**Key features:**
- **Code Review Agent**: Receives PR webhook → analyzes diff → posts review comments → learns from feedback
- **Deployment Agent**: Listens for merge events → generates deployment plan → executes with approval gates → monitors rollout
- **Incident Response Agent**: Receives alerts → correlates with recent deployments → suggests/executes rollback → creates post-mortem draft
- **Human-in-the-loop**: React UI for approvals, overrides, and configuration
- **Evaluation suite**: Golden test cases, regression detection, cost monitoring

**Tech stack:**
- C# / .NET 8 with Semantic Kernel for agent logic
- Apache Kafka for event streaming and agent coordination
- React + TypeScript for monitoring dashboard
- AWS (ECS for agents, Lambda for webhooks, Bedrock for LLM, S3 for artifacts, CloudWatch for observability)
- GitHub Actions for CI/CD of the platform itself

### Certification Targets
- **AWS Solutions Architect Professional** (target: Week 26)
  - Validates advanced architecture skills
  - Covers the complex patterns in your capstone (multi-service, event-driven, security)
- **AWS AI Practitioner (AIF-C01)** (target: Week 30)
  - Validates AI/ML foundations on AWS — directly relevant to Bedrock agents
  - Covers responsible AI, prompt engineering, model selection, AI services

---

## Phase 5: Thought Leadership & Continuous Growth (Ongoing)

### Goal
Solidify expertise through teaching and community contribution.

### Activities
1. **Write technical articles** — "Building Production AI Agents with C# and Semantic Kernel"
2. **Open-source contributions** — contribute to Semantic Kernel, AutoGen, or create your own agent framework
3. **Internal advocacy** — run workshops at work, propose AI-powered workflows
4. **Conference talks** — target .NET Conf, AWS re:Invent, or Kafka Summit

### Future Certifications (12+ months)
- AWS Machine Learning Specialty (MLS-C01)
- Azure AI Engineer Associate (AI-102) — cross-cloud diversification
- Kubernetes certifications (CKA/CKAD) if deploying agents at scale

---

## Weekly Time Allocation (5-8 hours/week)

| Day | Activity | Hours |
|-----|----------|-------|
| Mon-Tue | Focused learning (courses, docs, reading) | 2-3h |
| Wed-Thu | Hands-on building (artifacts, capstone increments) | 2-3h |
| Sat | Certification study + practice exams | 1-2h |

**Key principle:** Every learning session ends with code committed. No passive consumption without application.

---

## Certification Timeline Summary

| Cert | Target | Value |
|------|--------|-------|
| GitHub Copilot | Month 1.5 (Week 6) | Validates AI-assisted dev skills |
| AWS Developer Associate | Month 3 (Week 12) | Validates cloud development for agent deployment |
| Confluent Kafka (CCDAK) | Month 5 (Week 20) | Validates event-driven architecture |
| AWS SA Professional | Month 6.5 (Week 26) | Advanced architecture validation |
| AWS AI Practitioner (AIF-C01) | Month 7.5 (Week 30) | AWS-native AI/ML foundations + Bedrock expertise |

---

## How This Makes You "AI-Efficient"

By the end of this plan, you'll have shifted from:
- ❌ "I use AI to generate code faster" → ✅ "I architect systems where AI agents do the work autonomously"
- ❌ "I vibe-code one-off tools" → ✅ "I build production agent platforms with guardrails and evaluation"
- ❌ "I use Copilot in my IDE" → ✅ "I design end-to-end automations where AI handles the entire workflow"
- ❌ "I know agents exist" → ✅ "I can build, deploy, evaluate, and operate multi-agent systems"

---

## Immediate Next Actions (This Week)

1. **Enroll** in GitHub Copilot certification prep
2. **Set up** a new .NET 8 project with Semantic Kernel NuGet package
3. **Build** your first "Hello World" agent: a C# console app that uses Semantic Kernel to call a tool (e.g., read a file and summarize it)
4. **Bookmark** the Anthropic "Building effective agents" guide and read it end-to-end
5. **Schedule** recurring calendar blocks for your 5-8 hours/week

---

## Course Recommendations by Phase

> **Platform Key:** 🟣 = Coursera (use before mid-Aug subscription expires) | 🟠 = Udemy Business | 📘 = Free (Microsoft Learn / DeepLearning.AI)
>
> **Strategy:** Front-load Coursera courses in Phases 1-2 (before mid-August expiry). Udemy Business is available indefinitely — use it for cert prep, Kafka, and React which fall in later phases.

---

### Phase 1: Agentic AI Foundations (Weeks 1–6)

> ⏰ **Coursera Priority — complete these before mid-August!**

#### Core Learning (pick in this order)

| # | Course | Platform | Duration | Why |
|---|--------|----------|----------|-----|
| 1 | **AI Agentic Design Patterns with AutoGen** — Chi Wang (Microsoft) | 🟣 Coursera Project | ~2 hrs | Multi-agent patterns, tool use, code agents — Microsoft ecosystem, closest to your C# world |
| 2 | **AI Agents in LangGraph** — Harrison Chase (LangChain) | 🟣 Coursera Project | ~3 hrs | Build agent from scratch, ReAct pattern, persistence, human-in-the-loop |
| 3 | **Multi AI Agent Systems with crewAI** — João Moura (CEO, crewAI) | 🟣 Coursera Project | ~2 hrs | Role-playing, memory types (short/long/shared), guardrails, cooperation models |
| 4 | **LLMs as Operating Systems: Agent Memory** — Letta/MemGPT team | 📘 DeepLearning.AI | ~2 hrs | Two-tier memory architecture, self-editing memory, multi-agent memory sharing |
| 5 | **Intro to Model Context Protocol (MCP)** — Scrimba | 🟣 Coursera | ~2 hrs | MCP is the emerging standard for agent tool-calling — directly relevant to Copilot CLI/Cursor |
| 6 | **Evaluating AI Agents** — Arize AI | 📘 DeepLearning.AI | ~2 hrs | Traces, observability, LLM-as-judge, convergence scoring |

#### Prompt Engineering Foundation

| # | Course | Platform | Duration | Why |
|---|--------|----------|----------|-----|
| 7 | **Prompt Engineering for ChatGPT** — Jules White (Vanderbilt) | 🟣 Coursera | ~18 hrs | Canonical prompt engineering course; patterns, personas, automation |
| 8 | **ChatGPT Prompt Engineering for Developers** — Andrew Ng + Isa Fulford | 📘 DeepLearning.AI | ~2 hrs | Developer-focused, system prompts, structured outputs |

#### Broader Context

| # | Course | Platform | Duration | Why |
|---|--------|----------|----------|-----|
| 9 | **Generative AI with Large Language Models** — DeepLearning.AI + AWS | 🟣 Coursera | 3 weeks | LLM lifecycle, transformers, fine-tuning, RLHF — foundational understanding |
| 10 | **Agentic AI Engineering Specialization** | 🟣 Coursera | Multi-week | LangChain, LangGraph, MCP, stateful agents, multi-agent systems — comprehensive if time permits |

#### Certification Prep

| # | Course | Platform | Duration | Why |
|---|--------|----------|----------|-----|
| 11 | **GitHub Copilot** (comprehensive, updated June 2026) | 🟠 Udemy | Ongoing ref | Covers MCP, agent modes (Plan/Agent/Ask), agent orchestration, CLI, skills |

---

### 🗓️ Phase 1: Week-by-Week Schedule (5-8 hrs/week)

> Start date: Week of **June 23, 2026** | Coursera expires: ~mid-August 2026
> Each week has a **Learn** block (theory/courses) and a **Build** block (hands-on artifact).
> Saturday is cert study. Sunday is rest.

#### Week 1 — "How Agents Think" (June 23–29)

| Day | Block | Activity | Hours |
|-----|-------|----------|-------|
| Mon | Learn | 🟣 **AI Agentic Design Patterns with AutoGen** (full course, ~2 hrs) — understand 2-agent chat, nested chat, tool use, code agents | 2.0 |
| Tue | Learn | 📘 Read Anthropic's ["Building effective agents"](https://docs.anthropic.com/en/docs/build-with-claude/prompt-engineering/building-effective-agents) guide end-to-end. Take notes on: augmented LLM, workflows vs agents, orchestrator-workers pattern | 1.0 |
| Wed | Build | Set up .NET 8 project with `Microsoft.SemanticKernel` NuGet. Build "Hello Agent" — a console app that takes a user question, uses a tool (file reader), and returns an answer. Commit to personal GitHub repo. | 1.5 |
| Thu | Build | Extend Hello Agent: add a second tool (web search or calculator). Observe how the LLM selects between tools. Log the ReAct loop (Thought → Action → Observation). | 1.0 |
| Sat | Cert | 🟠 Start GitHub Copilot Udemy course — first 2 sections. Register for GitHub Copilot certification exam slot. | 1.5 |
| | | **Week total** | **7.0** |

**Week 1 artifact:** `hello-agent/` — C# console app with 2 tools, visible ReAct loop logging

---

#### Week 2 — "Multi-Agent Coordination" (June 30–July 6)

| Day | Block | Activity | Hours |
|-----|-------|----------|-------|
| Mon | Learn | 🟣 **Multi AI Agent Systems with crewAI** (full course, ~2 hrs) — role-playing, memory types, guardrails, sequential/parallel/hierarchical cooperation | 2.0 |
| Tue | Learn | 🟣 **AI Agents in LangGraph** (first half, ~1.5 hrs) — build agent from scratch, agentic search, persistence | 1.5 |
| Wed | Build | Design a 2-agent system in C#/Semantic Kernel: "Researcher" agent finds information, "Writer" agent drafts a summary. Implement hand-off between them. | 1.5 |
| Thu | Build | Add supervisor logic: an orchestrator that decides which agent to call based on the task. Log the full conversation flow. | 1.0 |
| Sat | Cert | 🟠 GitHub Copilot course — agent modes section (Plan/Agent/Ask). Practice using agent mode in your IDE on a real task. | 1.5 |
| | | **Week total** | **7.5** |

**Week 2 artifact:** `multi-agent-demo/` — 2-agent system with supervisor orchestration in C#

---

#### Week 3 — "Memory & State" (July 7–13)

| Day | Block | Activity | Hours |
|-----|-------|----------|-------|
| Mon | Learn | 🟣 **AI Agents in LangGraph** (second half) — human-in-the-loop, state management, persistence | 1.5 |
| Tue | Learn | 📘 **LLMs as Operating Systems: Agent Memory** (DeepLearning.AI, ~2 hrs) — two-tier memory, self-editing, multi-agent shared memory | 2.0 |
| Wed | Build | Add memory to your multi-agent system: implement short-term (conversation context) and long-term (vector store or file-based) memory. Agent should recall prior interactions. | 1.5 |
| Thu | Build | Implement human-in-the-loop: agent pauses for approval before taking "risky" actions (e.g., writing files). Add a simple approval flow in the console app. | 1.0 |
| Sat | Cert | 🟠 GitHub Copilot course — MCP section + CLI features. Experiment: build a simple MCP server that wraps one of your existing tools. | 1.5 |
| | | **Week total** | **7.5** |

**Week 3 artifact:** Multi-agent system now has memory persistence + human-in-the-loop approval gates

---

#### Week 4 — "Tool Calling & MCP" (July 14–20)

| Day | Block | Activity | Hours |
|-----|-------|----------|-------|
| Mon | Learn | 🟣 **Intro to Model Context Protocol (MCP)** (Scrimba on Coursera, ~2 hrs) — MCP standard, Tools/Resources/Prompts, build Weather MCP Server | 2.0 |
| Tue | Learn | 📘 **ChatGPT Prompt Engineering for Developers** (DeepLearning.AI, ~2 hrs) — system prompts, structured outputs, iterative refinement | 2.0 |
| Wed | Build | Build an MCP server in C# that exposes your dev tools (e.g., run tests, check build status, read logs) as MCP tools. Connect it to your agent system. | 1.5 |
| Thu | Build | Write 3 different system prompts for your agents optimized for: (a) code review, (b) documentation, (c) debugging. Compare outputs. | 1.0 |
| Sat | Cert | 🟠 GitHub Copilot course — advanced sections. Take practice quiz. Review weak areas. | 1.5 |
| | | **Week total** | **8.0** |

**Week 4 artifact:** MCP server in C# exposing dev tools + optimized system prompts per task type

---

#### Week 5 — "Evaluation & Guardrails" (July 21–27)

| Day | Block | Activity | Hours |
|-----|-------|----------|-------|
| Mon | Learn | 📘 **Evaluating AI Agents** (DeepLearning.AI + Arize AI, ~2 hrs) — traces, code-based evals, LLM-as-judge, convergence scoring, monitoring | 2.0 |
| Tue | Learn | 🟣 **Prompt Engineering for ChatGPT** — Jules White, Vanderbilt (first half, ~4 hrs over 2 sessions) — prompt patterns, automation patterns | 2.0 |
| Wed | Build | Add evaluation to your agent system: create 10 "golden" test cases (input → expected output). Build a simple eval harness that scores agent responses. | 1.5 |
| Thu | Build | Add guardrails: input validation (reject prompt injection attempts), output validation (check for hallucinated file paths), cost tracking (log token usage per request). | 1.0 |
| Sat | Cert | 🟠 GitHub Copilot — final review + take the certification exam (if ready), otherwise schedule for next week. | 1.5 |
| | | **Week total** | **8.0** |

**Week 5 artifact:** Eval harness with 10 golden test cases + input/output guardrails + cost tracker

---

#### Week 6 — "Consolidation & Certification" (July 28–Aug 3)

| Day | Block | Activity | Hours |
|-----|-------|----------|-------|
| Mon | Learn | 🟣 **Prompt Engineering for ChatGPT** — Vanderbilt (second half) — advanced patterns, exoskeleton paradigm | 2.0 |
| Tue | Learn | 🟣 **Generative AI with Large Language Models** — DeepLearning.AI + AWS (start Week 1 of 3) — LLM lifecycle, transformers | 1.5 |
| Wed | Build | **Consolidation project:** Combine all artifacts into "Agent Anatomy Explorer" — a documented C# project with: ReAct loop demo, multi-agent orchestration, memory, MCP tools, eval harness, guardrails. Write a README explaining each pattern. | 2.0 |
| Thu | Build | Record a 5-min walkthrough video or write a blog post explaining what you built and what you learned. This becomes your portfolio piece. | 1.0 |
| Sat | Cert | **🎯 Take GitHub Copilot Certification** (if not done in Week 5). Celebrate! | 1.5 |
| | | **Week total** | **8.0** |

**Week 6 artifact:** Complete "Agent Anatomy Explorer" repo with README + walkthrough. **GitHub Copilot Certified! ✅**

---

#### Phase 1 Deliverables Checklist

- [ ] `hello-agent/` — basic tool-calling agent (Week 1)
- [ ] `multi-agent-demo/` — supervisor + worker agents (Week 2)
- [ ] Memory system — short-term + long-term persistence (Week 3)
- [ ] Human-in-the-loop approval gates (Week 3)
- [ ] MCP server in C# — dev tools exposed as MCP (Week 4)
- [ ] Optimized system prompts per task type (Week 4)
- [ ] Eval harness with golden test cases (Week 5)
- [ ] Guardrails — input/output validation + cost tracking (Week 5)
- [ ] "Agent Anatomy Explorer" — consolidated repo with README (Week 6)
- [ ] GitHub Copilot Certification ✅ (Week 5-6)
- [ ] 6 Coursera short courses completed ✅
- [ ] Blog post or walkthrough video ✅

---

### Phase 2: SDK Mastery & Custom Agent Building (Weeks 7–12)

> ⏰ **Last chance for Coursera — subscription ends mid-August (~Week 8)**

#### Semantic Kernel / Microsoft AI (START THESE ON COURSERA BEFORE EXPIRY)

| # | Course | Platform | Duration | Why |
|---|--------|----------|----------|-----|
| 1 | ⭐ **Microsoft AI Agents Professional Certificate** | 🟣 Coursera | Multi-week | **#1 priority before Coursera expires.** Covers Semantic Kernel, AutoGen, Azure AI Foundry, Bot Framework, multi-agent systems, Responsible AI |
| 2 | **Operationalizing LLMs on Azure** | 🟣 Coursera | 4 weeks | Semantic Kernel implementation on Azure, RAG with Azure services, GitHub Actions deployment |
| 3 | **Develop AI agents with Semantic Kernel** — official MS path | 📘 Microsoft Learn | Self-paced | Free, always available — use as ongoing reference after Coursera expires |

#### Supplementary Agent Building

| # | Course | Platform | Duration | Why |
|---|--------|----------|----------|-----|
| 4 | **Practical Multi AI Agents with crewAI** — João Moura | 📘 DeepLearning.AI | ~3 hrs | Advanced: guardrails, caching, parallel crews, training with human feedback |
| 5 | **Building Agentic RAG with LlamaIndex** — Jerry Liu | 🟣 Coursera Project | ~2 hrs | Router agents, multi-step reasoning, debugging agentic loops |
| 6 | **Event-Driven Agentic Document Workflows** — LlamaIndex | 📘 DeepLearning.AI | ~2 hrs | Event-driven agent architecture, async/parallel workflows |
| 7 | **LLM Engineering: Master AI, Large Language Models & Agents** — Ed Donner | 🟠 Udemy | 8 weeks | Comprehensive: 20+ models, RAG, agents, fine-tuning, production deployment |

#### AWS Developer Associate Cert Prep

| # | Course | Platform | Duration | Why |
|---|--------|----------|----------|-----|
| 8 | ⭐ **Ultimate AWS Certified Developer Associate DVA-C02** — Stéphane Maarek | 🟠 Udemy | ~32 hrs | Gold standard. Maarek scored 984/1000. 1.5M+ students |
| 9 | **AWS Certified Developer Associate Training DVA-C02** — Neal Davis | 🟠 Udemy | ~16 hrs | Hands-on labs, students avg 850+ scores |
| 10 | **Practice Exams DVA-C02** — Maarek & Abhishek Singh | 🟠 Udemy | Practice | Human-crafted, students passing 914–959/1000 |
| 11 | **AWS Certified Developer Associate Practice Exams** — Digital Cloud Training | 🟠 Udemy | 390 Qs | 6 exam sets, 65 questions each |

---

### 🗓️ Phase 2: Week-by-Week Schedule (5-8 hrs/week)

> Start date: Week of **August 4, 2026** | ⚠️ Coursera expires mid-August — front-load Coursera content in Weeks 7-8!
> Phase 2 runs two parallel tracks: **(A) Semantic Kernel SDK mastery** and **(B) AWS Developer Associate cert prep**.
> The "DevOps AI Agent" project grows incrementally each week.

#### Week 7 — "Semantic Kernel Deep Dive" (Aug 4–10)

> 🚨 **Coursera urgency — start the Microsoft AI Agents cert this week!**

| Day | Block | Activity | Hours |
|-----|-------|----------|-------|
| Mon | Learn | 🟣 **Microsoft AI Agents Professional Certificate** — Course 1: Azure AI Foundry foundations, AI agent concepts, enterprise security patterns | 2.0 |
| Tue | Learn | 🟣 **Microsoft AI Agents Professional Certificate** — Course 2: Semantic Kernel — plugins, kernel functions, AI connectors, planners | 2.0 |
| Wed | Build | Refactor your Phase 1 "Agent Anatomy Explorer" to use Semantic Kernel's proper plugin architecture. Convert your ad-hoc tools into `KernelFunction` plugins with proper descriptions and parameter metadata. | 1.5 |
| Thu | Build | Build your first Semantic Kernel "DevOps AI Agent" skeleton: a C# agent that can read a git diff (tool 1) and generate a review comment (tool 2). Test against a real PR in your personal repo. | 1.0 |
| Sat | Cert | 🟠 **AWS DVA-C02** — Start Maarek's course: IAM deep dive, EC2 fundamentals, Elastic Beanstalk. This is review from SA Associate but with a developer lens. | 1.5 |
| | | **Week total** | **8.0** |

**Week 7 artifact:** `devops-ai-agent/` skeleton — SK plugin architecture + git diff reader tool

---

#### Week 8 — "AutoGen & Multi-Agent SDK" (Aug 11–17)

> 🚨 **Last week of Coursera! Finish as much as possible.**

| Day | Block | Activity | Hours |
|-----|-------|----------|-------|
| Mon | Learn | 🟣 **Microsoft AI Agents Professional Certificate** — Course 3: AutoGen framework — multi-agent systems, agent communication protocols, conversation patterns | 2.0 |
| Tue | Learn | 🟣 **Operationalizing LLMs on Azure** (start) — Semantic Kernel implementation on Azure, Azure OpenAI integration, RAG patterns. Download all materials before Coursera expires! | 2.0 |
| Wed | Build | Add a "Test Interpreter" sub-agent to your DevOps AI Agent: given test output (pass/fail), it explains failures and suggests fixes. Implement agent-to-agent communication via Semantic Kernel's agent framework. | 1.5 |
| Thu | Build | Add a "Security Scanner" sub-agent: analyzes code changes for common vulnerabilities (SQL injection, XSS, secrets in code). The main orchestrator delegates to it when reviewing PRs. | 1.0 |
| Sat | Cert | 🟠 **AWS DVA-C02** — Lambda deep dive: deployment packages, layers, versions, aliases, event source mappings. Build a Lambda function that triggers on S3 events. | 1.5 |
| | | **Week total** | **8.0** |

**Week 8 artifact:** DevOps AI Agent now has 3 sub-agents: Code Reviewer, Test Interpreter, Security Scanner. Coursera materials downloaded.

---

#### Week 9 — "AWS Bedrock Integration" (Aug 18–24)

> Coursera expired. Shift to Udemy Business + Microsoft Learn (free).

| Day | Block | Activity | Hours |
|-----|-------|----------|-------|
| Mon | Learn | 📘 **Microsoft Learn: Develop AI agents with Semantic Kernel** — AI connectors for different providers (OpenAI, Azure OpenAI, AWS Bedrock), model selection strategies | 1.5 |
| Tue | Learn | 📘 AWS Bedrock documentation — .NET SDK integration, model invocation API, Converse API, guardrails API. Focus on Claude/Titan model access patterns. | 1.5 |
| Wed | Build | Swap your DevOps AI Agent's LLM backend from OpenAI to **AWS Bedrock** (Claude via Bedrock). Implement a model connector abstraction so you can switch providers with config. | 2.0 |
| Thu | Build | Add Bedrock Guardrails API integration: configure content filters, denied topics, and PII redaction for your agent's inputs and outputs. | 1.0 |
| Sat | Cert | 🟠 **AWS DVA-C02** — API Gateway + DynamoDB deep dive. Build a serverless REST API (API Gateway + Lambda + DynamoDB). | 1.5 |
| | | **Week total** | **7.5** |

**Week 9 artifact:** DevOps AI Agent running on AWS Bedrock with provider abstraction + Bedrock Guardrails

---

#### Week 10 — "RAG & Knowledge" (Aug 25–31)

| Day | Block | Activity | Hours |
|-----|-------|----------|-------|
| Mon | Learn | 🟣/📘 **Building Agentic RAG with LlamaIndex** (if you saved it) or 📘 **Building and Evaluating Advanced RAG** (DeepLearning.AI) — router agents, multi-document retrieval, RAG evaluation triad | 2.0 |
| Tue | Learn | 📘 **Event-Driven Agentic Document Workflows** (DeepLearning.AI, ~2 hrs) — event-driven architecture for agents, async workflows, human-in-the-loop | 2.0 |
| Wed | Build | Add a RAG pipeline to your DevOps AI Agent: index your team's coding standards, architecture docs, and past PR reviews into a vector store. Agent consults these when reviewing code. | 1.5 |
| Thu | Build | Implement "codebase knowledge" — agent can search your repo's code to understand context before reviewing a PR. Use Semantic Kernel's text search plugin or a simple embedding-based search. | 1.0 |
| Sat | Cert | 🟠 **AWS DVA-C02** — SQS, SNS, Kinesis, Step Functions. Focus on event-driven patterns (directly relevant to your agent architecture). | 1.5 |
| | | **Week total** | **8.0** |

**Week 10 artifact:** DevOps AI Agent with RAG pipeline — consults coding standards + codebase context during reviews

---

#### Week 11 — "Deployment & API" (Sep 1–7)

| Day | Block | Activity | Hours |
|-----|-------|----------|-------|
| Mon | Learn | 🟠 **LLM Engineering: Master AI & Agents** — Ed Donner (start sections on production deployment, model optimization, cost management) | 2.0 |
| Tue | Learn | 📘 **Practical Multi AI Agents with crewAI** (DeepLearning.AI, ~3 hrs) — advanced guardrails, caching strategies, deployment patterns, training with human feedback | 1.5 |
| Wed | Build | Containerize your DevOps AI Agent as a Docker image. Create a minimal ASP.NET Web API that exposes endpoints: `POST /review` (submit PR for review), `GET /review/{id}` (get results), `POST /webhook` (GitHub webhook receiver). | 2.0 |
| Thu | Build | Deploy to AWS ECS (Fargate). Set up a GitHub webhook that triggers your agent on PR creation. Test end-to-end: create PR → webhook fires → agent reviews → posts comment. | 1.0 |
| Sat | Cert | 🟠 **AWS DVA-C02** — CloudFormation, SAM, CDK. Deploy your agent infrastructure as IaC (SAM template or CDK). | 1.5 |
| | | **Week total** | **8.0** |

**Week 11 artifact:** DevOps AI Agent deployed on ECS, triggered by GitHub webhooks, reviewing real PRs

---

#### Week 12 — "Polish & Certify" (Sep 8–14)

| Day | Block | Activity | Hours |
|-----|-------|----------|-------|
| Mon | Learn | 🟠 **AWS DVA-C02** — Final review: X-Ray, CloudWatch, CodeDeploy, CodePipeline. Complete remaining Maarek sections. | 2.0 |
| Tue | Learn | 🟠 **DVA-C02 Practice Exams** — Take first full practice exam (Maarek). Identify weak areas. | 1.5 |
| Wed | Build | **DevOps AI Agent polish:** Add structured logging (X-Ray traces), error handling, retry logic, cost tracking dashboard. Write comprehensive README with architecture diagram. | 2.0 |
| Thu | Build | Record a demo: show the full flow from PR creation → agent review → comment posted. Write a blog post or create a portfolio page for this project. | 1.0 |
| Sat | Cert | 🟠 Take remaining practice exams (Neal Davis set). **🎯 Schedule AWS DVA-C02 exam for next week.** | 1.5 |
| | | **Week total** | **8.0** |

**Week 12 artifact:** Production-ready DevOps AI Agent on AWS + **AWS Developer Associate Certified! ✅**

---

#### Phase 2 Deliverables Checklist

- [ ] Semantic Kernel plugin architecture — proper `KernelFunction` plugins (Week 7)
- [ ] DevOps AI Agent skeleton with git diff reader (Week 7)
- [ ] 3 sub-agents: Code Reviewer, Test Interpreter, Security Scanner (Week 8)
- [ ] Microsoft AI Agents Professional Certificate completed 🟣 (Weeks 7-8)
- [ ] AWS Bedrock integration with provider abstraction (Week 9)
- [ ] Bedrock Guardrails API — content filtering + PII redaction (Week 9)
- [ ] RAG pipeline — coding standards + codebase knowledge (Week 10)
- [ ] Containerized + deployed on ECS with GitHub webhook (Week 11)
- [ ] IaC for agent infrastructure (SAM/CDK) (Week 11)
- [ ] Structured logging, error handling, cost tracking (Week 12)
- [ ] Demo recording + portfolio write-up (Week 12)
- [ ] AWS Developer Associate Certification ✅ (Week 12-13)
- [ ] Microsoft AI Agents Professional Certificate ✅ (Coursera)
- [ ] Blog post or demo video ✅

---

### Phase 3: Production AI Architecture (Weeks 13–20)

> All Udemy Business + free resources — Coursera expired by now

#### Production AI / MLOps / Guardrails

| # | Course | Platform | Duration | Why |
|---|--------|----------|----------|-----|
| 1 | **AI Agents Masterclass** | 🟠 Udemy | Varies | Reasoning, memory, tool usage, planning, guardrails, multi-agent teams, tracing & observability |
| 2 | **Mastering AI Agents with Advanced Tools** | 🟠 Udemy | Varies | CrewAI, AutoGen, Swarm, multi-framework practical experience |
| 3 | **Responsible AI Specialization** | 🟣 Coursera* | Multi-week | *Bookmark now for potential future re-subscription.* Fairness, explainability, EU AI Act, NIST RMF |

#### Apache Kafka & Event-Driven Architecture (CCDAK Cert Path)

> ⚠️ Per Maarek's own CCDAK guide: "There is no single CCDAK course. You must study the full Apache Kafka Series."

| # | Course | Platform | Duration | Why |
|---|--------|----------|----------|-----|
| 4 | ⭐ **Apache Kafka for Beginners v3** — Stéphane Maarek | 🟠 Udemy | Updated Aug 2025 | Foundation — Kafka 4.0, 130K+ students. Start here. |
| 5 | **Kafka Connect Hands-on Learning** — Stéphane Maarek | 🟠 Udemy | Varies | Connectors, source/sink, transforms |
| 6 | **Kafka Streams Real-time Stream Processing** — Stéphane Maarek | 🟠 Udemy | Varies | Stream processing, KTables, joins |
| 7 | **Confluent Schema Registry & REST Proxy** — Stéphane Maarek | 🟠 Udemy | Varies | Avro, Schema Registry, REST Proxy |
| 8 | **CCDAK Practice Tests** — Stéphane Maarek | 🟠 Udemy | 60 Qs | Final step before the exam |

> 💡 **Kafka + .NET gap:** No English Kafka+C# course exists on Udemy. Maarek's Java series transfers directly — `Confluent.Kafka` NuGet mirrors the Java API 1:1 for Producers/Consumers.

---

### 🗓️ Phase 3: Week-by-Week Schedule (5-8 hrs/week)

> Start date: Week of **September 15, 2026**
> Phase 3 runs two parallel tracks: **(A) Production AI patterns** and **(B) Kafka + CCDAK cert prep**.
> The "Agent Orchestration Platform" evolves your Phase 2 DevOps AI Agent into a multi-agent event-driven system.

#### Week 13 — "Kafka Foundations" (Sep 15–21)

| Day | Block | Activity | Hours |
|-----|-------|----------|-------|
| Mon | Learn | 🟠 **Apache Kafka for Beginners v3** — Maarek (first half): Kafka theory, brokers, topics, partitions, producers, consumers, consumer groups | 2.0 |
| Tue | Learn | 🟠 **Apache Kafka for Beginners v3** — Maarek (second half): Kafka CLI, Java producer/consumer code, real-time streaming concepts | 2.0 |
| Wed | Build | Set up local Kafka (Docker Compose: Kafka + Zookeeper + Schema Registry). Create `agent-events` topic. Write a C# producer using `Confluent.Kafka` NuGet that publishes "PR Created" events. | 1.5 |
| Thu | Build | Write a C# consumer that subscribes to `agent-events` and triggers your DevOps AI Agent on "PR Created" events. Replace the HTTP webhook with Kafka-based event triggering. | 1.0 |
| Sat | Cert | 🟠 **Kafka for Beginners** — Complete all quizzes. Review partition assignment, rebalancing, offset management. | 1.5 |
| | | **Week total** | **8.0** |

**Week 13 artifact:** Local Kafka running + C# producer/consumer + DevOps AI Agent triggered by Kafka events

---

#### Week 14 — "Event-Driven Agent Architecture" (Sep 22–28)

| Day | Block | Activity | Hours |
|-----|-------|----------|-------|
| Mon | Learn | 🟠 **AI Agents Masterclass** — Sections on: multi-agent teams, tracing & observability, production deployment patterns | 2.0 |
| Tue | Learn | 🟠 **Kafka Connect Hands-on Learning** — Maarek: Source/Sink connectors, transforms, dead letter queues, exactly-once semantics | 2.0 |
| Wed | Build | Design the event schema for your Agent Orchestration Platform. Define Avro schemas for: `AgentTaskRequested`, `AgentTaskCompleted`, `AgentDecisionMade`, `HumanApprovalRequired`. Register in Schema Registry. | 1.5 |
| Thu | Build | Implement the **event bus abstraction** in C#: `IEventBus` interface with Kafka implementation. Agents publish decisions; orchestrator subscribes and routes. | 1.0 |
| Sat | Cert | 🟠 **Kafka Connect** — Complete course + quiz. Focus on: connectors config, transforms, error handling strategies. | 1.5 |
| | | **Week total** | **8.0** |

**Week 14 artifact:** Avro event schemas + Schema Registry + `IEventBus` abstraction + agent-to-agent communication via Kafka

---

#### Week 15 — "Observability & Tracing" (Sep 29–Oct 5)

| Day | Block | Activity | Hours |
|-----|-------|----------|-------|
| Mon | Learn | 🟠 **AI Agents Masterclass** — Sections on: agent tracing, decision logging, debugging agent failures, observability best practices | 2.0 |
| Tue | Learn | 📘 **AWS X-Ray + CloudWatch** documentation — distributed tracing for microservices, custom metrics, log insights, dashboards | 1.5 |
| Wed | Build | Add **OpenTelemetry tracing** to your agent system. Every agent decision (tool call, LLM invocation, event publish) gets a trace span. Export to AWS X-Ray. | 2.0 |
| Thu | Build | Create a **CloudWatch dashboard** showing: agent response times, token usage per agent, error rates, Kafka consumer lag, cost per review. Set up alarms for anomalies. | 1.0 |
| Sat | Cert | 🟠 **Kafka Streams** — Maarek (first half): KStream, KTable, joins, windowing, exactly-once processing. | 1.5 |
| | | **Week total** | **8.0** |

**Week 15 artifact:** Full observability: OpenTelemetry traces → X-Ray + CloudWatch dashboard with cost/performance metrics

---

#### Week 16 — "Stream Processing & Agent Coordination" (Oct 6–12)

| Day | Block | Activity | Hours |
|-----|-------|----------|-------|
| Mon | Learn | 🟠 **Kafka Streams** — Maarek (second half): stateful processing, interactive queries, testing, deployment patterns | 2.0 |
| Tue | Learn | 🟠 **Mastering AI Agents with Advanced Tools** — Multi-framework comparison: when to use CrewAI vs AutoGen vs custom orchestration | 1.5 |
| Wed | Build | Implement a **Kafka Streams processor** (or equivalent C# stream consumer) that: detects "deployment event" followed by "alert event" within 5 minutes → triggers Incident Response Agent. This is your first complex event processing rule. | 2.0 |
| Thu | Build | Add the **Deployment Agent**: listens for merge events on main branch → generates deployment plan → publishes `DeploymentPlanCreated` event → waits for human approval via `HumanApprovalRequired`. | 1.0 |
| Sat | Cert | 🟠 **Kafka Streams** — Complete all exercises. Focus on: windowed aggregations, session windows, grace periods. | 1.5 |
| | | **Week total** | **8.0** |

**Week 16 artifact:** Deployment Agent + complex event processing (deploy → alert correlation) + Kafka Streams windowing

---

#### Week 17 — "Guardrails & Safety at Scale" (Oct 13–19)

| Day | Block | Activity | Hours |
|-----|-------|----------|-------|
| Mon | Learn | 🟠 **AI Agents Masterclass** — Guardrails deep dive: input validation, output filtering, cost controls, circuit breakers, rate limiting for LLM calls | 2.0 |
| Tue | Learn | 📘 AWS Bedrock Guardrails documentation — advanced: content filters, denied topics, word filters, contextual grounding checks, ApplyGuardrail API | 1.5 |
| Wed | Build | Implement **production guardrails layer**: (a) Token budget per agent per hour with circuit breaker (b) Content safety filter on all agent outputs (c) PII detection and redaction (d) Prompt injection detection on incoming events | 2.0 |
| Thu | Build | Add **dead letter queue** pattern: when an agent fails or exceeds budget, events go to DLQ with full context. Build a simple DLQ viewer that shows failed events and allows retry. | 1.0 |
| Sat | Cert | 🟠 **Confluent Schema Registry & REST Proxy** — Maarek: Avro deep dive, schema evolution (backward/forward/full compatibility), REST Proxy usage. | 1.5 |
| | | **Week total** | **8.0** |

**Week 17 artifact:** Production guardrails: token budgets, circuit breakers, PII redaction, prompt injection detection, DLQ with retry

---

#### Week 18 — "Evaluation Pipeline" (Oct 20–26)

| Day | Block | Activity | Hours |
|-----|-------|----------|-------|
| Mon | Learn | 📘 Revisit **Evaluating AI Agents** (Arize AI) — now apply concepts to your real system. Focus on: building golden datasets, regression detection, A/B testing agents | 1.5 |
| Tue | Learn | 🟠 **LLM Engineering** — Ed Donner (evaluation & testing sections): measuring agent quality, human preference alignment, automated scoring | 1.5 |
| Wed | Build | Create an **evaluation pipeline**: 50 "golden" PR reviews (human-written ideal reviews). Run your agent against them. Score with: (a) LLM-as-judge (b) BLEU/ROUGE against golden (c) Developer satisfaction rubric. | 2.0 |
| Thu | Build | Add **regression detection**: every deployment runs the eval suite. If scores drop >5% from baseline, block the deployment and alert. Store results in DynamoDB for trend analysis. | 1.5 |
| Sat | Cert | 🟠 **Schema Registry & REST Proxy** — Complete course. Focus on: when to use Avro vs JSON Schema vs Protobuf. | 1.0 |
| | | **Week total** | **7.5** |

**Week 18 artifact:** Eval pipeline with 50 golden tests + LLM-as-judge scoring + regression detection + deployment gate

---

#### Week 19 — "Incident Response Agent" (Oct 27–Nov 2)

| Day | Block | Activity | Hours |
|-----|-------|----------|-------|
| Mon | Learn | 📘 AWS CloudWatch Alarms + EventBridge documentation — alarm actions, event patterns, cross-service orchestration | 1.5 |
| Tue | Learn | 🟠 **Mastering AI Agents with Advanced Tools** — Sections on: autonomous agents, recovery patterns, self-healing systems | 1.5 |
| Wed | Build | Build the **Incident Response Agent**: subscribes to CloudWatch alarms via EventBridge → Kafka. When triggered: (a) queries recent deployments (b) correlates with error patterns (c) suggests rollback or hotfix (d) publishes `RollbackRequested` event for human approval. | 2.0 |
| Thu | Build | Add **auto-generated post-mortem**: after an incident is resolved, agent generates a post-mortem document (timeline, root cause hypothesis, impact, action items) and creates a GitHub issue. | 1.5 |
| Sat | Cert | 🟠 **CCDAK Practice Tests** — Maarek (first set). Identify weak areas across all 4 courses. Review gaps. | 1.0 |
| | | **Week total** | **7.5** |

**Week 19 artifact:** Incident Response Agent: alarm → correlation → rollback suggestion → post-mortem generation

---

#### Week 20 — "Platform Consolidation & CCDAK" (Nov 3–9)

| Day | Block | Activity | Hours |
|-----|-------|----------|-------|
| Mon | Learn | 🟠 **CCDAK Practice Tests** — Second full exam. Review all weak areas. Focus on: exactly-once semantics, Kafka Streams topology, Schema Registry compatibility levels. | 2.0 |
| Tue | Learn | 🟠 Review Maarek's series: re-watch any sections where practice test score < 80%. | 1.5 |
| Wed | Build | **Platform consolidation:** Ensure all 3 agents (Code Review, Deployment, Incident Response) work end-to-end via Kafka. Write integration tests: PR → Review → Merge → Deploy → Alert → Incident Response. Run the full flow. | 2.0 |
| Thu | Build | Write comprehensive **ARCHITECTURE.md**: system diagram, event flow, agent responsibilities, deployment topology, scaling strategy. This becomes your portfolio centerpiece. | 1.0 |
| Sat | Cert | **🎯 Take Confluent CCDAK Certification.** | 2.0 |
| | | **Week total** | **8.5** |

**Week 20 artifact:** Fully integrated Agent Orchestration Platform + ARCHITECTURE.md + **CCDAK Certified! ✅**

---

#### Phase 3 Deliverables Checklist

- [ ] Local Kafka + C# producer/consumer (Week 13)
- [ ] Avro event schemas + Schema Registry (Week 14)
- [ ] `IEventBus` abstraction with Kafka implementation (Week 14)
- [ ] OpenTelemetry tracing → AWS X-Ray (Week 15)
- [ ] CloudWatch dashboard with cost/performance metrics (Week 15)
- [ ] Complex event processing — deploy + alert correlation (Week 16)
- [ ] Deployment Agent with human-in-the-loop approval (Week 16)
- [ ] Production guardrails: token budgets, circuit breakers, PII redaction (Week 17)
- [ ] Dead letter queue with retry viewer (Week 17)
- [ ] Evaluation pipeline: 50 golden tests + regression detection (Week 18)
- [ ] Incident Response Agent: alarm → correlation → rollback → post-mortem (Week 19)
- [ ] Full E2E integration test: PR → Review → Deploy → Alert → Response (Week 20)
- [ ] ARCHITECTURE.md system documentation (Week 20)
- [ ] Confluent CCDAK Certification ✅ (Week 20)

---

### Phase 4: Capstone & Advanced Certs (Weeks 21–30)

#### AWS Solutions Architect Professional

| # | Course | Platform | Duration | Why |
|---|--------|----------|----------|-----|
| 1 | ⭐ **Ultimate AWS Certified SA Professional SAP-C02** — Stéphane Maarek | 🟠 Udemy | Expert | Concept depth, slides-based, all SAP-C02 domains |
| 2 | **AWS Certified SA Professional Training SAP-C02** — Neal Davis | 🟠 Udemy | 21 hrs | Hands-on labs, practice exam included, 30-day study plan |

> 💡 **Combo strategy:** Maarek for theory depth + Neal Davis for hands-on labs & practice exams

#### AWS AI Practitioner (AIF-C01)

| # | Course | Platform | Duration | Why |
|---|--------|----------|----------|-----|
| 3 | **AWS AI Practitioner (AIF-C01) prep** — Stéphane Maarek or Neal Davis | 🟠 Udemy | Varies | Search Udemy Business for "AWS AI Practitioner" — cert launched 2024, courses available |
| 4 | **AWS AI Practitioner official learning path** | 📘 AWS Skill Builder | Free | Authoritative, complete, includes Bedrock labs and AI service walkthroughs |

#### React + TypeScript (for Capstone Dashboard)

| # | Course | Platform | Duration | Why |
|---|--------|----------|----------|-----|
| 5 | ⭐ **React & TypeScript — The Practical Guide** — Maximilian Schwarzmüller | 🟠 Udemy | Focused | Type-safe from day 1, polymorphic components, Redux, Context API |
| 6 | **React — The Complete Guide (React 19)** — Maximilian Schwarzmüller | 🟠 Udemy | 1M+ students | Comprehensive: Hooks, Router, Redux Toolkit, Next.js, Server Components, Testing |

---

### 🗓️ Phase 4: Week-by-Week Schedule (5-8 hrs/week)

> Start date: Week of **November 10, 2026**
> Phase 4 is the **capstone integration** — assembling the "Autonomous Engineering Platform" with a React dashboard, pursuing AWS SA Professional and AWS AI Practitioner certs.
> Runs three parallel tracks: **(A) React dashboard build**, **(B) AWS SA Pro cert**, **(C) AWS AI Practitioner prep (final weeks)**.

#### Week 21 — "React + TypeScript Foundations" (Nov 10–16)

| Day | Block | Activity | Hours |
|-----|-------|----------|-------|
| Mon | Learn | 🟠 **React & TypeScript — The Practical Guide** — Schwarzmüller (first 4 sections): project setup, components, props, state, event handling — all with TypeScript | 2.0 |
| Tue | Learn | 🟠 **React & TypeScript** — continue: Context API, useReducer, generic components, polymorphic components | 2.0 |
| Wed | Build | Scaffold the **Agent Dashboard** React app: Create React + TypeScript + Vite project. Set up: routing (React Router), state management (Zustand or Redux Toolkit), TailwindCSS for styling. | 1.5 |
| Thu | Build | Build the **Agent Overview page**: fetches agent status from your API, shows cards for each agent (Code Review, Deployment, Incident Response) with status indicators (running/idle/error). | 1.0 |
| Sat | Cert | 🟠 **AWS SA Professional** — Start Maarek's course: organizational complexity, multi-account strategies, identity federation, cross-account access. | 1.5 |
| | | **Week total** | **8.0** |

**Week 21 artifact:** React + TS dashboard scaffold with Agent Overview page showing live agent statuses

---

#### Week 22 — "Real-Time Agent Monitoring" (Nov 17–23)

| Day | Block | Activity | Hours |
|-----|-------|----------|-------|
| Mon | Learn | 🟠 **React Complete Guide** — Sections on: WebSockets/SSE, real-time updates, React Query for server state, optimistic updates | 2.0 |
| Tue | Learn | 🟠 **AWS SA Professional** — Maarek: advanced networking (Transit Gateway, PrivateLink, Direct Connect), data migration strategies | 1.5 |
| Wed | Build | Add **real-time event feed** to dashboard: connect to backend via Server-Sent Events (SSE). Show live stream of agent events (task started, decision made, approval requested) with timestamps. | 2.0 |
| Thu | Build | Build **Agent Decision Timeline** view: for a selected agent, show its full decision trace — each step (LLM call, tool use, event publish) with duration, tokens used, and outcome. Powered by your OpenTelemetry traces. | 1.0 |
| Sat | Cert | 🟠 **AWS SA Professional** — Maarek: compute & storage at scale (Auto Scaling patterns, EBS/EFS optimization, S3 advanced patterns). | 1.5 |
| | | **Week total** | **8.0** |

**Week 22 artifact:** Real-time event feed + Agent Decision Timeline view with trace visualization

---

#### Week 23 — "Human-in-the-Loop UI" (Nov 24–30)

| Day | Block | Activity | Hours |
|-----|-------|----------|-------|
| Mon | Learn | 🟠 **React & TypeScript** — Forms, validation, authentication patterns, protected routes | 1.5 |
| Tue | Learn | 🟠 **AWS SA Professional** — Maarek: database strategies (Aurora Global, DynamoDB Global Tables, ElastiCache patterns, Redshift) | 1.5 |
| Wed | Build | Build the **Approval Queue** page: shows pending `HumanApprovalRequired` events. For each: display the agent's proposed action, confidence score, risk assessment. Approve/Reject buttons that publish events back to Kafka. | 2.0 |
| Thu | Build | Add **Agent Configuration** page: enable/disable agents, set token budgets, configure alert thresholds, manage allowed repositories. Persisted to DynamoDB. | 1.5 |
| Sat | Cert | 🟠 **AWS SA Professional** — Maarek: serverless at scale (Step Functions patterns, EventBridge, AppSync, Lambda@Edge). | 1.5 |
| | | **Week total** | **8.0** |

**Week 23 artifact:** Approval Queue with approve/reject + Agent Configuration page with DynamoDB persistence

---

#### Week 24 — "Cost & Performance Dashboard" (Dec 1–7)

| Day | Block | Activity | Hours |
|-----|-------|----------|-------|
| Mon | Learn | 🟠 **React Complete Guide** — Charts/data visualization libraries (Recharts or Chart.js), responsive layouts, performance optimization | 1.5 |
| Tue | Learn | 🟠 **AWS SA Professional** — Maarek: cost optimization strategies, Well-Architected Framework review, disaster recovery patterns (RPO/RTO) | 1.5 |
| Wed | Build | Build **Cost Analytics** page: charts showing daily/weekly token spend per agent, cost per PR review, cost trends over time. Pull data from your DynamoDB cost tracking table. Add budget alerts visualization. | 2.0 |
| Thu | Build | Build **Performance Metrics** page: agent response time distribution, success/failure rates, evaluation score trends, Kafka consumer lag. Connect to CloudWatch metrics API. | 1.5 |
| Sat | Cert | 🟠 **AWS SA Professional** — Maarek: security deep dive (Organizations SCPs, IAM advanced policies, encryption strategies, compliance frameworks). | 1.5 |
| | | **Week total** | **8.0** |

**Week 24 artifact:** Cost Analytics + Performance Metrics pages with charts and CloudWatch integration

---

#### Week 25 — "Platform Integration & Testing" (Dec 8–14)

| Day | Block | Activity | Hours |
|-----|-------|----------|-------|
| Mon | Learn | 🟠 **AWS SA Professional** — Maarek: migration strategies, hybrid architectures, application modernization patterns | 1.5 |
| Tue | Learn | 🟠 **AWS SA Professional** — Neal Davis: hands-on labs for SAP-C02 scenarios (multi-account, cross-region, disaster recovery) | 1.5 |
| Wed | Build | **Full platform integration**: connect React dashboard to all backend APIs. Ensure: agent status updates in real-time, approvals flow through Kafka, cost data refreshes, configuration changes propagate to running agents. | 2.0 |
| Thu | Build | Write **end-to-end tests**: Playwright tests for the dashboard (agent overview loads, approval flow works, config saves correctly). Integration tests for the full pipeline (PR → agent review → dashboard shows result). | 1.5 |
| Sat | Cert | 🟠 **AWS SA Professional Practice Exams** — Neal Davis set. First full exam. Identify weak domains. | 1.5 |
| | | **Week total** | **8.0** |

**Week 25 artifact:** Fully integrated platform with E2E tests passing. Ready for production deployment.

---

#### Week 26 — "Production Deployment & AWS SA Pro" (Dec 15–21)

| Day | Block | Activity | Hours |
|-----|-------|----------|-------|
| Mon | Learn | 🟠 **AWS SA Professional** — Final review of weak areas from practice exams. Re-watch relevant Maarek sections. | 2.0 |
| Tue | Learn | 🟠 **AWS SA Professional Practice Exams** — Second full exam + review all incorrect answers. Target: 80%+ before sitting real exam. | 1.5 |
| Wed | Build | **Production deployment**: Deploy full platform to AWS — ECS for agents + API, CloudFront + S3 for React dashboard, MSK (Managed Kafka) for event bus, RDS/DynamoDB for persistence. Set up CI/CD with GitHub Actions. | 2.0 |
| Thu | Build | **Security hardening**: VPC configuration, security groups, IAM roles (least privilege), secrets in Secrets Manager, HTTPS everywhere, WAF for dashboard. Document security architecture. | 1.0 |
| Sat | Cert | **🎯 Take AWS Solutions Architect Professional exam.** | 2.0 |
| | | **Week total** | **8.5** |

**Week 26 artifact:** Platform deployed to production on AWS + **AWS SA Professional Certified! ✅**

---

#### Week 27 — "AWS AI Services Deep Dive" (Dec 22–28)

| Day | Block | Activity | Hours |
|-----|-------|----------|-------|
| Mon | Learn | 📘 **AWS Skill Builder: AWS AI Practitioner learning path** — Start: AI/ML fundamentals, AWS AI service landscape (Bedrock, SageMaker, Comprehend, Rekognition, Textract, Polly, Transcribe) | 2.0 |
| Tue | Learn | 🟠 **AWS AI Practitioner prep** (Udemy) — Stéphane Maarek or Neal Davis: exam format, domain breakdown, responsible AI on AWS, prompt engineering best practices | 1.5 |
| Wed | Build | **AWS AI services experiment**: Add **Amazon Comprehend** to your platform for sentiment analysis on PR review comments — measure "reviewer tone" and flag overly negative reviews. Compare with Bedrock-based sentiment analysis. | 1.5 |
| Thu | Build | Add **Amazon Bedrock Knowledge Bases** as a managed RAG backend for your agent. Compare retrieval quality vs your custom vector store approach from Phase 3. Document trade-offs (cost, latency, accuracy). | 1.0 |
| Sat | Cert | 📘 **AWS AI Practitioner** — Bedrock deep dive: model selection (Claude, Titan, Llama), guardrails configuration, fine-tuning, model evaluation | 1.5 |
| | | **Week total** | **7.5** |

**Week 27 artifact:** Amazon Comprehend integration + Bedrock Knowledge Bases as managed RAG backend

---

#### Week 28 — "Advanced Bedrock & Responsible AI" (Dec 29–Jan 4)

| Day | Block | Activity | Hours |
|-----|-------|----------|-------|
| Mon | Learn | 📘 **AWS Skill Builder** — Bedrock Agents: action groups, knowledge bases, guardrails, agent orchestration. Compare AWS-native agents vs your Semantic Kernel agents. | 2.0 |
| Tue | Learn | 📘 **AWS Skill Builder** — Responsible AI on AWS: bias detection, model explainability, content filtering, AI governance frameworks, SageMaker Clarify | 1.5 |
| Wed | Build | Implement **Bedrock Agents** as an alternative orchestration layer: create a Bedrock Agent with action groups that mirror your Semantic Kernel agent's tools. Compare: control, cost, latency, flexibility. | 1.5 |
| Thu | Build | Add **advanced Bedrock Guardrails**: contextual grounding checks (detect hallucinations), denied topics, word filters, PII entity types. Strengthen your existing guardrail layer with AWS-native controls. | 1.0 |
| Sat | Cert | 📘 **AWS AI Practitioner** — SageMaker overview: training, hosting, feature store, model monitor. Focus on when to use SageMaker vs Bedrock for different AI workloads. | 1.5 |
| | | **Week total** | **7.5** |

**Week 28 artifact:** Bedrock Agents comparison + advanced Bedrock Guardrails (contextual grounding, hallucination detection)

---

#### Week 29 — "Platform Polish & Documentation" (Jan 5–11)

| Day | Block | Activity | Hours |
|-----|-------|----------|-------|
| Mon | Learn | 🟠 **AWS AI Practitioner prep** — Udemy: practice exams, focus on Bedrock model selection, SageMaker use cases, AI service decision matrix | 2.0 |
| Tue | Learn | 📘 **AWS Skill Builder** — Final topics: Kendra enterprise search, Lex chatbots, Personalize recommendations, Forecast. Understand the full AWS AI service portfolio. | 1.5 |
| Wed | Build | **Capstone documentation sprint**: Write comprehensive README, architecture decision records (ADRs), deployment guide, API documentation. Create system architecture diagram (draw.io or Mermaid). | 2.0 |
| Thu | Build | **Portfolio preparation**: Create a polished GitHub repo with: professional README with screenshots, architecture diagram, demo video link, tech stack badges, deployment instructions, contribution guide. | 1.5 |
| Sat | Cert | 📘 **AWS AI Practitioner Practice Tests** — Full practice exam. Review weak areas. Target: 80%+ before real exam. | 1.5 |
| | | **Week total** | **8.5** |

**Week 29 artifact:** Complete documentation suite + portfolio-ready GitHub repository

---

#### Week 30 — "Ship & Certify" (Jan 12–18)

| Day | Block | Activity | Hours |
|-----|-------|----------|-------|
| Mon | Learn | 📘 **AWS AI Practitioner** — Final review: re-read notes on weak areas, review AWS AI service decision matrix (when Bedrock vs SageMaker vs purpose-built AI services) | 1.5 |
| Tue | Learn | 📘 **AWS AI Practitioner Practice Tests** — Final practice exam + review. Confirm confidence level. | 1.5 |
| Wed | Build | **Launch day**: Write a detailed blog post / LinkedIn article: "How I Built an Autonomous Engineering Platform" — architecture, decisions, lessons learned, metrics. Publish to dev.to / Medium / personal blog. | 2.0 |
| Thu | Build | **Record final demo video** (10-15 min): Walk through the full platform end-to-end. Show: PR → AI review → merge → deployment → incident → auto-response → dashboard. Upload to YouTube. | 1.5 |
| Sat | Cert | **🎯 Take AWS AI Practitioner (AIF-C01) exam.** | 2.0 |
| | | **Week total** | **8.5** |

**Week 30 artifact:** Published blog post + demo video + **AWS AI Practitioner Certified! ✅**

---

#### Phase 4 Deliverables Checklist

- [ ] React + TypeScript dashboard with Agent Overview (Week 21)
- [ ] Real-time event feed + Decision Timeline view (Week 22)
- [ ] Human-in-the-loop Approval Queue (Week 23)
- [ ] Agent Configuration page (Week 23)
- [ ] Cost Analytics + Performance Metrics charts (Week 24)
- [ ] End-to-end Playwright + integration tests (Week 25)
- [ ] Production deployment on AWS (ECS + CloudFront + MSK) (Week 26)
- [ ] Security hardening + CI/CD pipeline (Week 26)
- [ ] AWS Solutions Architect Professional Certification ✅ (Week 26)
- [ ] AWS AI services integration (Comprehend + Bedrock Knowledge Bases) (Week 27)
- [ ] Bedrock Agents comparison + advanced Bedrock Guardrails (Week 28)
- [ ] Complete documentation + portfolio repo (Week 29)
- [ ] Published blog post + demo video (Week 30)
- [ ] AWS AI Practitioner (AIF-C01) Certification ✅ (Week 30)

---

#### 🏆 30-Week Journey Complete — Final Achievement Summary

```
CERTIFICATIONS EARNED:
✅ GitHub Copilot Certification (Week 6)
✅ AWS Developer Associate — DVA-C02 (Week 12)
✅ Confluent CCDAK — Kafka Developer (Week 20)
✅ AWS Solutions Architect Professional — SAP-C02 (Week 26)
✅ AWS AI Practitioner — AIF-C01 (Week 30)

CAPSTONE PROJECT DELIVERED:
🚀 "Autonomous Engineering Platform"
   ├── 3 AI agents (Code Review, Deployment, Incident Response)
   ├── Event-driven architecture (Kafka)
   ├── React + TypeScript monitoring dashboard
   ├── AWS production deployment (ECS, MSK, CloudFront)
   ├── AWS AI services (Bedrock, Comprehend, Knowledge Bases)
   ├── Production guardrails, evaluation pipeline, observability
   └── Published blog post + demo video

SKILLS TRANSFORMED:
❌ "I use AI to generate code faster"
✅ "I architect autonomous engineering systems"
```

---

### Summary: Optimal Platform Sequencing

```
Weeks 1–8 (Coursera alive):
├── 🟣 DeepLearning.AI agent short courses (6 × 2-3 hrs)
├── 🟣 Microsoft AI Agents Professional Certificate ← TOP PRIORITY
├── 🟣 Operationalizing LLMs on Azure
├── 🟣 Vanderbilt Prompt Engineering
├── 🟣 Generative AI with LLMs (DeepLearning.AI + AWS)
└── 🟣 Agentic AI Engineering Specialization (if time)

Weeks 8–30 (Udemy Business):
├── 🟠 Maarek — AWS Developer Associate + practice exams
├── 🟠 Maarek — Kafka full series (4 courses) + CCDAK practice
├── 🟠 Maarek + Neal Davis — AWS SA Professional
├── 🟠 Ed Donner — LLM Engineering (agents deep dive)
├── 🟠 Schwarzmüller — React + TypeScript
├── 🟠 GitHub Copilot comprehensive course
└── 🟠 AWS AI Practitioner (AIF-C01) prep

Always available (free):
├── 📘 AWS Skill Builder — AI Practitioner path + Bedrock labs
├── 📘 Microsoft Learn — Semantic Kernel path
├── 📘 DeepLearning.AI — agent short courses (free audit)
└── 📘 Anthropic docs — "Building effective agents"
```

---

## Day Job Integration Strategy

> **Principle:** Every work task is a learning opportunity. Apply weekly learning immediately to real problems.

### Quick Wins (This Week)
1. Use Copilot Agent mode for all tasks — track time saved
2. Identify team's #1 repetitive task — propose automating it
3. Pitch "10% innovation time" to build AI-powered internal tools

### Work Task ↔ Learning Phase Mapping
| Phase | Seek These Work Tasks |
|---|---|
| 1 (Agents) | Automate repetitive dev tasks (PR descriptions, release notes, test gen) |
| 2 (SK) | Propose internal AI tool (Slack bot, code review bot, doc generator) |
| 3 (Kafka) | Event-driven features, consumer improvements, observability |
| 4 (React) | Dashboard/monitoring tasks, infrastructure improvements |

### Lunch & Learn Schedule
- Week 3: "How AI Agents Actually Work"
- Week 8: "Building Custom AI Agents with Semantic Kernel in C#"
- Week 15: "Event-Driven AI: Kafka + Agents in Production"
- Week 22: "Live Demo: Our AI Code Review Bot"

### Career Milestone Actions
- Week 6: Get Copilot cert → run first lunch & learn → propose AI Engineering Guild
- Week 12: Get DVA-C02 → propose serverless refactoring
- Week 20: Get CCDAK → improve team's Kafka error handling
- Week 26: Get SA Pro → lead architecture review
- Week 30: Get AWS AI Practitioner → present capstone to engineering leadership
