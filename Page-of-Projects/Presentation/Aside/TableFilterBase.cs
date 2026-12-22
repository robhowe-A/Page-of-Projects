// --Copyright (c) 2026 Robert A. Howell

using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;

namespace  ProjectsPage.Components.Secondary;

public abstract class TableFilterBase<TRow>
    : ComponentBase, IDisposable
{

    [Parameter] public uint QueryLimit { get; set; } = 1000;
    [Parameter] public string H3ElemText { get; set; } = string.Empty;
    [Parameter] public EventCallback<(List<TRow> rows, bool isLimitReached)> OnFilterFind { get; set; }

    protected bool IsSubmitting { get; private set; }
    protected string? ErrorMessage { get; private set; }
    protected List<TRow> Rows { get; private set; } = new();
    protected int TotalCount { get; private set; }

    private CancellationTokenSource? _filterCancellationTokenSource;

    protected sealed record Result(
            List<TRow> Rows,
            int TotalCount,
            bool IsLimitReached
        );

    protected abstract Task<Result> LoadAsync(int limit, CancellationToken token);

    protected static async Task<(List<TRow> Rows, bool IsLimitReached)> ReadRowsAsync<TEntity>(
        IQueryable<TEntity> orderedQuery, int limit, Func<TEntity, TRow> project,
        CancellationToken token)
    {
        var entities = await orderedQuery.Take(limit + 1).ToListAsync(token);
        var exceeded = entities.Count > limit;
        if (exceeded) entities.RemoveAt(limit);
        return (entities.ConvertAll(x => project(x)), exceeded);
    }

    public async Task HandleFilterSubmit()
    {
        if (IsSubmitting) 
        {
            _filterCancellationTokenSource?.Cancel();
        }

        _filterCancellationTokenSource?.Dispose();
        _filterCancellationTokenSource = new CancellationTokenSource();

        var cancellationToken = _filterCancellationTokenSource;

        ErrorMessage = null;
        await SetIsSubmittingAsync(true);

        try
        {
            if (QueryLimit > int.MaxValue - 1u)
                throw new ArgumentOutOfRangeException(nameof(QueryLimit));
            var result = await LoadAsync((int)QueryLimit, cancellationToken.Token);

            Rows = result.Rows;
            TotalCount = result.TotalCount;

            await OnFilterFind.InvokeAsync((Rows, result.IsLimitReached));
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
            Rows = [];
            await OnFilterFind.InvokeAsync((Rows, true));
        }
        finally
        {
            if (!cancellationToken.IsCancellationRequested)
            {
                await SetIsSubmittingAsync(false);
            }
        }
    }

    public void Dispose()
    {
        _filterCancellationTokenSource?.Cancel();
        _filterCancellationTokenSource?.Dispose();
    }

    [Parameter] public EventCallback<bool> OnSubmittingChanged { get; set; }

    protected async Task SetIsSubmittingAsync(bool isSubmitting)
    {
        IsSubmitting = isSubmitting;
        await OnSubmittingChanged.InvokeAsync(isSubmitting);
    }
}