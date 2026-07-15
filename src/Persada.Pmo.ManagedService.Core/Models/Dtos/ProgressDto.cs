namespace Persada.Pmo.ManagedService.Core.Models.Dtos;

public sealed class ProgressDto
{
    public int ItemTotal { get; set; }
    public int ItemCompleted { get; set; }
    public bool IsForcedCompletion  { get; set; }

    public ProgressDto(int itemTotal, int itemCompleted, bool isForcedCompletion = false)
    {
        ItemTotal = itemTotal;
        ItemCompleted = itemCompleted;
        IsForcedCompletion = isForcedCompletion;
    }

    public decimal GetPercentage()
    {
        if (IsForcedCompletion)
            return 100m;

        return ItemTotal == 0
            ? 0m
            : Math.Round((decimal)ItemCompleted / ItemTotal * 100m, 2);
    }
}