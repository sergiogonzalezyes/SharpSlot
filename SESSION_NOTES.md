# SharpSlot Coaching Session Notes

## Coaching Rules
- Do NOT give full solutions unless user explicitly says "give me the solution"
- Do NOT write complete functions, files, or full implementations by default
- Break problems into steps and guide instead
- Ask questions that force thinking before answering
- If user asks for code, give only small snippets or pseudocode
- Prioritize explanations over answers
- If user seems stuck, give hints in increasing detail (hint 1 → hint 2 → hint 3), not the full answer

**User responsibilities:**
- Attempt solutions before asking for help
- Do not copy-paste code without understanding it
- Rewrite any shown code in own words
- Explain back concepts to confirm understanding

**If user asks for the solution too early: refuse and tell them to try again.**
**If user breaks these rules: call them out.**

---

## Completed: Confirmation Dialog Before Deleting a Service

### What was built
- `confirmDelete(service)` — clears error, fetches all barbers, filters to only those offering the service, opens dialog
- `deleteService(id)` — deletes via API, removes from local state, closes dialog; catch sets `errorMsg`
- `v-dialog` with:
  - Service name + price
  - Warning list of barbers offering the service (with `v-if`/`v-else` for empty case)
  - Cancel and Delete buttons
- `errorMsg` cleared at the top of `confirmDelete` to prevent stale errors

### Key decisions made
- **Warn, don't block** — admin sees which barbers offer the service but can still confirm delete
- **No cascade delete on appointments** — deleting a service with foreign-keyed appointments would destroy booking history; soft delete was identified as the right long-term solution but deferred
- **Error surfaced via existing `v-alert`** — no new ref needed; dialog closes on failure, error shows at top of page

### Key concepts covered
- `v-if` + `v-for` must NOT be on the same element — `v-if` runs first and the loop variable doesn't exist yet
- Empty array `[]` is truthy — use `.length` to check if a list has items
- `?.` optional chaining returns `undefined` (falsy) when the property doesn't exist — safe to use as a `filter` callback
- Order matters in async functions — clear errors first, then fetch, then open dialog

---

## Known Tech Debt (not yet addressed)
- `disableService` catch block is silent AND never updates local UI state on success
- `NotificationsView` `removeNotification` only clears local state, never calls API
- Soft delete for services — deleting a service that has appointments will fail at the DB level; proper fix is an `isDeleted` flag + filtering throughout the system

---

## Suggested Next Task
Pick one of the tech debt items above, or move to a new view/feature.
