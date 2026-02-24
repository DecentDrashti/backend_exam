using FluentValidation;
using Support_Ticket_Management_Api.Models;
namespace Support_Ticket_Management_Api.Validators
{
    public class TicketValidators : AbstractValidator<Ticket>
    {
        public TicketValidators()
        {

            RuleFor(c => c.Title)
                .MinimumLength(5).WithMessage("Title Should be minimum of 5 character");
            RuleFor(c => c.Description)
                .MinimumLength(10).WithMessage("description Should be minimum of 10 character");

            //status should be 'OPEN','IN_PROGRESS','RESOLVED','CLOSED'
            RuleFor(c => c.Status)
                .Must(status => new[]
                {
                    "OPEN",
                    "IN_PROGRESS",
                    "RESOLVED",
                    "CLOSED"
                }.Contains(status, StringComparer.OrdinalIgnoreCase))
                .WithMessage("Invalid status value.");
            RuleFor(c => c.Priority)
                .Must(Priority=> new[]
                {
                    "LOW",
                    "MEDIUM",
                    "HIGH"
                }
                .Contains(Priority, StringComparer.OrdinalIgnoreCase))
                .WithMessage("Invalid priority value.");

        }
        }

    }
