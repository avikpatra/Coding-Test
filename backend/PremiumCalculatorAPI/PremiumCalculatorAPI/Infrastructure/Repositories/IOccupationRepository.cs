
namespace Infrastructure.Repositories
{
    public interface IOccupationRepository
    {
        List<Occupation> GetOccupations();
        OccupationRating GetRatingByOccupation(string occupation);
    }
}