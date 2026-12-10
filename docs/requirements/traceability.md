[# Requirements Traceability – IT Help Desk

Links each requirement implemented in Sprint 1 to its user story, tests and pull request. Requirement IDs refer to [requirements.md](requirements.md).

**Status:** *Implemented* – the whole requirement is in the code and tested. *Partial* – only the part named in the row is in the code or tested.

| Requirement ID | User story (Jira ID) | Test name | PR link | Status |
| --- | --- | --- | --- | --- |
| SR-06 | TODO-CREATE | `TicketValidationTests.Ticket_without_what_happened_is_rejected`<br>`TicketValidationTests.Ticket_without_where_is_rejected` | [#19](https://github.com/sumeyyecomertt/it-helpdesk/pull/19) (IHD-22) | Implemented |
| SR-08 | TODO-CREATE | `TicketCreationTests.NewTicket_StartsWithStatusNew`<br>`TicketCreationTests.NewTicket_StoresCreationTimeFromClock` | [#17](https://github.com/sumeyyecomertt/it-helpdesk/pull/17) (IHD-23) | Partial – unique ticket number not implemented yet |
| SR-13 | TODO-ASSIGN | `TicketAssignmentTests.NewTicket_AssignWithoutTechnician_IsRejectedAndStaysNew`<br>`TicketAssignmentTests.NewTicket_AssignWithTechnician_SetsTechnicianAndStaysNew` | [#22](https://github.com/sumeyyecomertt/it-helpdesk/pull/22) (IHD-26)<br>[#26](https://github.com/sumeyyecomertt/it-helpdesk/pull/26) (IHD-29) | Partial – a technician can be set; taking a ticket that is already held is not rejected yet |
| SR-18 | TODO-STATUS | `TicketStartWorkTests.AssignedTicket_StartWorkByAssignedTechnician_MovesToInProgress`<br>`TicketCloseTests.ResolvedTicket_Close_ChangesStatusToClosed` | [#26](https://github.com/sumeyyecomertt/it-helpdesk/pull/26) (IHD-29)<br>[#25](https://github.com/sumeyyecomertt/it-helpdesk/pull/25) (IHD-30) | Partial – New → In Progress and Resolved → Closed are tested |
| SR-19 | TODO-STATUS | `ClosedTicketTests.ClosedTicket_ChangeToInProgress_IsRejectedAndStaysClosed` | [#18](https://github.com/sumeyyecomertt/it-helpdesk/pull/18) (IHD-38) | Partial – only Closed → In Progress is tested |
| SR-20 | TODO-STATUS | `ClosedTicketTests.ClosedTicket_ChangeToInProgress_IsRejectedAndStaysClosed` | [#18](https://github.com/sumeyyecomertt/it-helpdesk/pull/18) (IHD-38) | Partial – `ChangeStatus` rejects a Closed ticket; `Assign` and `StartWork` do not check it yet |
| SR-21 | TODO-STATUS | `TicketStartWorkTests.AssignedTicket_StartWorkByAssignedTechnician_MovesToInProgress`<br>`TicketStartWorkTests.AssignedTicket_StartWorkByOtherTechnician_IsRejectedAndStaysNew`<br>`TicketStartWorkTests.UnassignedTicket_StartWork_IsRejectedAndStaysNew` | [#26](https://github.com/sumeyyecomertt/it-helpdesk/pull/26) (IHD-29) | Partial – In Progress only; On Hold and Resolved not implemented yet |
| SR-32 | TODO-CREATE | `TicketCreationTests.NewTicket_StoresCreationTimeFromClock` | [#17](https://github.com/sumeyyecomertt/it-helpdesk/pull/17) (IHD-23) | Partial – used for the creation time; deadlines not implemented yet |
](https://github.com/sumeyyecomertt/it-helpdesk/edit/main/docs/requirements/traceability.md)
