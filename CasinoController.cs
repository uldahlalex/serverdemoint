using Microsoft.AspNetCore.Mvc;

public class CasinoController : ControllerBase
{
    [HttpGet(nameof(GetCasinos))]
    public List<Casino> GetCasinos()
    {
        return CasinoDB.Casinos;
    }

    [HttpPost(nameof(CreateCasino))]
    public void CreateCasino([FromQuery]string name)
    {
        CasinoDB.Casinos.Add(new Casino()
        {   
            CasinoName = name,
            WillILoseMoney = true
        });
    }

    
    [HttpPost(nameof(DeleteCasinoById))]
    public void DeleteCasinoById(string id)
    {
        
    }

    [HttpPost(nameof(UpdateCasinoById))]
    public void UpdateCasinoById(string id, string newName)
    {
        
    }
    
}

public static class CasinoDB
{
    public static List<Casino> Casinos = new List<Casino>();
}