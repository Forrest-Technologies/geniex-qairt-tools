namespace QairtTui.Repositories;


/// <summary>
/// Stores benchmark and compute-shootout history (data/benchmarks.json).
/// </summary>
public interface IBenchmarkRepository
{
    #region Public Methods

    Task<IReadOnlyList<BenchmarkRecord>> Load(CancellationToken cancellationToken = default);

    Task Append(BenchmarkRecord record, CancellationToken cancellationToken = default);

    Task Save(IReadOnlyList<BenchmarkRecord> records, CancellationToken cancellationToken = default);

    #endregion
}
