# Controlled fault-injection check (IHD-77)

## Purpose

To check that the automated tests detect a mistake in an important business rule.

## Rule

SR-26: a Normal ticket returns to its holder after at most 2 "Not solved" answers. On the 3rd answer it goes to the IT Manager and is flagged.

## Injected fault

In `HelpDesk.Core/Tickets/Ticket.cs`, the limit for Normal tickets was changed from 2 to 3:

```diff
-    private const int MaxReopensWithSameHolder = 2;
+    private const int MaxReopensWithSameHolder = 3;
```

With this fault, a Normal ticket reaches the IT Manager only on the 4th "Not solved" answer.

- Branch (never merged): [IHD-77-fault-injection-experiment](https://github.com/sumeyyecomertt/it-helpdesk/tree/IHD-77-fault-injection-experiment)
- Commit: [cf2fbbd](https://github.com/sumeyyecomertt/it-helpdesk/commit/cf2fbbd)

## Result with the fault

The fault was detected: 3 tests failed.

```text
Failed HelpDesk.Tests.Tickets.TicketReopenTests.NormalTicketReopenedTwice_ThirdNotSolved_IsAcceptedAndGoesToItManagerFlagged
  Assert.Null() Failure: Value is not null
  Expected: null
  Actual:   "Selin"
Failed HelpDesk.Tests.Tickets.TicketHolderPermissionTests.EscalatedNormalTicket_ItManagerMovesToResolved_ChangesStatusToResolvedAndRecordsHistory
  Assert.True() Failure
  Expected: True
  Actual:   False
Failed HelpDesk.Tests.Tickets.TicketReassignTests.EscalatedTicket_ReassignedByItManager_IsNoLongerWithTheItManager
  Assert.True() Failure
  Expected: True
  Actual:   False

Failed!  - Failed:     3, Passed:   209, Skipped:     0, Total:   212 - HelpDesk.Tests.dll (net8.0)
```

## Restored result

The correct code was tested again on `main`, which does not contain the fault:

```text
Passed!  - Failed:     0, Passed:   212, Skipped:     0, Total:   212 - HelpDesk.Tests.dll (net8.0)
```

## Conclusion

The tests detect a wrong reopen limit for Normal tickets. This check covers only this fault; it does not show that every possible fault would be detected.
