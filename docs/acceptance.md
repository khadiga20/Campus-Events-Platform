# Acceptance workflow checklist

These are **verification instructions, not claims that the workflows have been executed**.
Run the extracted solution on Windows using SQL Server Express and the seeded fictional accounts. No Replit-hosted or cloud database is required.

## Prerequisites

- [ ] Confirm `RANIA\SQLEXPRESS` is running and Windows Authentication succeeds in SSMS.
- [ ] Use `appsettings.Development.json` or local .NET User Secrets to configure `ConnectionStrings:DefaultConnection` and `Seed:Password`.
- [ ] Apply migrations and seed.
- [ ] Start the application and confirm the homepage lists actual published database events.
- [ ] Run xUnit tests; opt in to the SQL concurrency test on a dedicated test database.

## A. Student

- [ ] Register a new student; confirm no public role selector exists.
- [ ] Log out and log in again.
- [ ] Search title, description and venue; combine category, date and availability filters.
- [ ] Open a published event and register.
- [ ] Confirm a success message and correct remaining seats after reload.
- [ ] Submit again; ensure duplicate registration is rejected.
- [ ] Open My Registrations and find the event.
- [ ] Cancel before start; confirm cancellation and released seat.
- [ ] Re-register; verify only the original registration row exists.
- [ ] Try a full, started, cancelled and unpublished event; registration must fail.

## B. Organizer

- [ ] Log in as the first organizer and create a draft with valid future dates.
- [ ] Test invalid dates, missing required fields and nonpositive capacity.
- [ ] Edit the draft and submit for review.
- [ ] Log in as administrator; review and approve.
- [ ] Confirm the event appears on public discovery.
- [ ] Register as student; verify organizer attendee list and remaining capacity.
- [ ] Attempt to reduce capacity below active registrations; reject.
- [ ] Edit a published event; confirm it returns to review.
- [ ] Cancel an event; confirm students see the cancellation in their own dashboard.
- [ ] For a started published event, mark attendance; the occupied seat count stays unchanged.

## C. Administrator

- [ ] Compare dashboard statistics with database records.
- [ ] Review pending events and exercise approval and rejection separately.
- [ ] Grant Organizer to a Student, deactivate/reactivate them, and verify session invalidation.
- [ ] Add/edit/deactivate a category.
- [ ] Try deleting a used category; reject and preserve history.
- [ ] Delete an unused category.
- [ ] View all registrations and inspect recent registrations.

## D. Authorization and safeguards

- [ ] Unauthenticated register action redirects to login.
- [ ] Student requests to Organizer and Admin actions return access denied.
- [ ] Second organizer cannot read/modify the first organizer's event/attendee pages, including forged POST IDs.
- [ ] A student cannot cancel another student's registration; the server derives the owner from the cookie.
- [ ] Forged form POST without a valid antiforgery token returns 400.
- [ ] Public signup cannot overpost a role or activation state.
- [ ] Deactivated users cannot keep using an existing authenticated session.
- [ ] Concurrent requests for the last seat yield at most one successful registration.
- [ ] Event cancellation and deletion require confirmation; drafts with registration history cannot be deleted.

## Verification boundary

The Replit environment cannot exercise the user's Windows-authenticated SQL Express instance. Only compilation, unit tests, public page rendering and failure states can be verified here. All checkboxes remain unchecked until the corresponding SQL-backed workflow is actually executed on Windows.
