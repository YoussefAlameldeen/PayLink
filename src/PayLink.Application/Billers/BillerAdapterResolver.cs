namespace PayLink.Application.Billers;

// Same trick as FeeService: all adapters are injected, then picked by name.
public class BillerAdapterResolver : IBillerAdapterResolver
{
    private readonly Dictionary<string, IBillerAdapter> _adaptersByName;

    public BillerAdapterResolver(IEnumerable<IBillerAdapter> adapters)
    {
        _adaptersByName = adapters.ToDictionary(a => a.BillerName, StringComparer.OrdinalIgnoreCase);
    }

    public IBillerAdapter Resolve(string billerName)
    {
        if (!_adaptersByName.TryGetValue(billerName, out var adapter))
        {
            throw new InvalidOperationException($"No adapter registered for biller '{billerName}'.");
        }

        return adapter;
    }
}
