# 🤖 Hello Agent — Week 1

Your first AI agent with **tool-calling** and visible **ReAct loop** logging.

## What This Demonstrates

The core agent pattern (ReAct — Reasoning + Acting):

```
User Question → LLM Thinks → Selects Tool → Tool Executes → LLM Reasons → Answer
                (Thought)      (Action)       (Observation)   (Thought)
```

## Tools Registered

| Tool | Description |
|------|-------------|
| `FileReader.read_file` | Reads file contents from disk |
| `FileReader.list_files` | Lists files in a directory |
| `Calculator.calculate` | Evaluates math expressions |
| `Calculator.unit_convert` | Converts between units (km/miles, kg/lbs, °C/°F) |

## Setup

```bash
# Set your OpenAI API key
export OPENAI_API_KEY="sk-..."

# Optional: change model (default: gpt-4o-mini)
export OPENAI_MODEL="gpt-4o"

# Run the agent
dotnet run
```

## Try These Prompts

```
You > Read the sample.txt file and tell me what project I'm working on
You > What's 42 * 17 + the square root of 144?
You > Convert 100 kilometers to miles, then calculate how long it would take at 60 mph
You > List the files in the current directory and read any .txt files you find
```

## What To Observe

Watch the console output between `ReAct Loop Starting` and `ReAct Loop Complete`:

- 🔧 **Tool Call** = the LLM chose an Action
- 📤 **Result** = the Observation returned to the LLM
- The LLM may call multiple tools in sequence (multi-step reasoning)
- The LLM may decide NO tool is needed (direct answer)

## Key Learning Points

1. **Tools are functions with descriptions** — the LLM reads the `[Description]` attributes to decide when/how to use them
2. **The LLM chooses autonomously** — you don't hardcode which tool to call
3. **Parameters are inferred** — the LLM extracts parameter values from natural language
4. **Multi-step is emergent** — complex questions trigger multiple tool calls automatically

## Next Steps (Week 1, Thursday)

- [ ] Add a 3rd tool (e.g., web search, GitHub API, or database query)
- [ ] Observe how the LLM selects between 3+ tools
- [ ] Try prompts that require combining multiple tools in sequence
- [ ] Break it: give ambiguous prompts and observe tool selection errors

## Phase 2 Preview

In Week 9, you'll swap `AddOpenAIChatCompletion` for **AWS Bedrock** (Claude) with a provider abstraction layer. The agent patterns remain identical — only the LLM backend changes.
