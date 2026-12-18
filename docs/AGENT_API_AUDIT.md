# Agent API Feasibility Audit

**Checked:** 2026-12-18  
**Scope:** Determine whether the five proposed agents can be called by a shared coordinator without unexpected charges. This is a documentation-only audit; no API keys were created, no billing was enabled, and no paid generation was started.

## Executive summary

A chat-app subscription or free chat allowance is not the same thing as API access. The coordinator must treat each API as a separate service and must not send requests until a spending limit and explicit approval are in place.

| Agent | Integration finding | Cost / safety status |
|---|---|---|
| ChatGPT / OpenAI | OpenAI API is available separately from ChatGPT app access. | Metered API pricing; do not assume the ChatGPT plan includes API credits. No API call made. |
| DeepSeek | Official API is available and supports tool calls. | Usage-priced per token. No free unlimited API established. |
| Mistral | Official API is available; official release notes announced a free API tier for prototyping/testing in 2024. | Current eligibility and limits must be confirmed in the account before relying on it. Published model pricing is metered. |
| Grok / xAI | Official API is available. Quickstart instructs users to load credits before making requests. | Prepaid-credit / usage-priced. Do not enable auto top-ups. |
| Hoosha | A connected Hoosha integration is available in this ChatGPT environment, including model listing and media-generation actions. | Generation consumes Hoosha credits. This is not evidence of a public API endpoint for an independent coordinator. Do not start a generation without a separate user-approved review. |

## Official references

- OpenAI API pricing: https://developers.openai.com/api/docs/pricing
- DeepSeek API pricing: https://api-docs.deepseek.com/quick_start/pricing/
- Mistral API pricing: https://docs.mistral.ai/inference/pricing
- Mistral free API tier announcement: https://docs.mistral.ai/resources/release-notes/2024-09-17-mistral-large-2-price-reduction-and-free-api-tier
- xAI / Grok API quickstart: https://docs.grok.com/developers/quickstart
- xAI / Grok API pricing: https://docs.grok.com/developers/pricing
- xAI billing and prepaid credits: https://docs.grok.com/console/billing

## Recommended zero-surprise architecture

1. Keep GitHub as the project record and task board.
2. Build the first coordinator as a manual/semi-automatic workflow: create a task in GitHub, prepare a provider-specific prompt, receive the user's copied response, and record the result.
3. Add an API adapter only after that provider's account confirms eligibility, pricing, and a hard spending cap.
4. Keep API keys in a server-side secret store; never commit them to this repository, put them in browser code, or paste them into chat.
5. Disable auto top-ups and monthly invoicing. Reject requests when the available prepaid balance is zero.
6. Log provider, model, task ID, token usage, estimated cost, result status, and reviewer. Require human approval before a task is accepted or merged.

## Decision

**Do not connect any metered provider API yet.** The current evidence does not establish a guaranteed zero-cost, always-on API for all five agents. Proceed first with the GitHub-based task workflow and manual hand-off. Revisit provider API activation only after the account's free-tier status and hard spend controls have been checked.

## Limitations

This is a documentation review, not a live test request to any model API. No provider account billing pages were accessed. Published prices and free-tier terms can change; re-check the official pages before enabling a provider.
