namespace organizadorUsuario;

    public class Usuario
{
    public string name {get; set;}
    public string email {get; set;}
    public Address address {get; set;}
}

public class Address
{
    public string street {set; get;}
    public string suite{get; set;}
    public string city{get; set;}
    public string zipcode{get; set;}
}