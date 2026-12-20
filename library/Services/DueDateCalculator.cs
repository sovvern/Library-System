using library.Settings;
using Microsoft.Extensions.Options;

namespace library.Services;

public class DueDateCalculator(IClock clock, IOptions<LibrarySettings> LibOptions): IDueDateCalculator
{
    public DateTime GetDueDateUtc()
    {
        return clock.UtcNow.AddDays(LibOptions.Value.LoanDays);
    }
}