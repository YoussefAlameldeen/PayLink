namespace PayLink.Application.Billers;

public interface IBillerAdapterResolver
{
    IBillerAdapter Resolve(string billerName);
}
