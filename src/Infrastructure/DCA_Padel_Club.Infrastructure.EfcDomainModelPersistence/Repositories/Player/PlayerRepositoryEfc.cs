using Microsoft.EntityFrameworkCore;

namespace DCA_Padel_Club.Infrastructure.EfcDomainModelPersistence.Repositories.Player;

using DCA_Padel_Club.Core.Domain.Aggregates.Players;
using DCA_Padel_Club.Core.Domain.Common.Contracts;

public class PlayerRepositoryEfc : RepositoryEfcBase<Player, ViaId>, IPlayerRepository
{
    public PlayerRepositoryEfc(EfcDbContext context) : base(context)
    {
    }

    public override async Task<Player?> GetAsync(ViaId id)
    {
        return await Context.Players
            .SingleOrDefaultAsync(x => x.Id == id);
    }
}
