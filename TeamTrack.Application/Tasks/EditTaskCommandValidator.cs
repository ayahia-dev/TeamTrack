using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;

namespace TeamTrack.Application.Tasks
{
    public class EditTaskCommandValidator : AbstractValidator<EditTaskCommand>
    {
        public EditTaskCommandValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required")
                .MaximumLength(1000);

            RuleFor(x => x.Description)
                .MaximumLength(2000);

            RuleFor(x => x.AssignedUserId)
                .NotEmpty().WithMessage("Assigned user is required");

            RuleFor(x => x.StartDate)
                .LessThan(x => x.FinishDate).WithMessage("Finish Date must be after Start Date");

            RuleFor(x => x.PercentComplete)
                .InclusiveBetween(0, 100);
        }
    }
}
