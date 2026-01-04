using PetaPoco;

namespace practicepetapoco.Data.Interface
{
    public interface IDatabaseFactory
    {
        
        Database Create();
    }
}
