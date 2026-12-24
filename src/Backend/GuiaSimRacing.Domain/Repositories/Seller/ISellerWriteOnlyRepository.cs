namespace GuiaSimRacing.Domain.Repositories.Seller;

public interface ISellerWriteOnlyRepository
{
    Task Add(Entities.Seller seller);
}
