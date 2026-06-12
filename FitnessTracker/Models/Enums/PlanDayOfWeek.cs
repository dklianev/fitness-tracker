using System.ComponentModel.DataAnnotations;

namespace FitnessTracker.Models.Enums;

public enum PlanDayOfWeek
{
    [Display(Name = "Понеделник")]
    Monday = 1,

    [Display(Name = "Вторник")]
    Tuesday = 2,

    [Display(Name = "Сряда")]
    Wednesday = 3,

    [Display(Name = "Четвъртък")]
    Thursday = 4,

    [Display(Name = "Петък")]
    Friday = 5,

    [Display(Name = "Събота")]
    Saturday = 6,

    [Display(Name = "Неделя")]
    Sunday = 7
}
