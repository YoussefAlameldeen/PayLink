namespace PayLink.Api.Dtos;

public class CreateBillerRequest
{
    public string Name { get; set; } = "";
}

public class UpdateBillerRequest
{
    public string Name { get; set; } = "";
    public bool IsActive { get; set; }
}
