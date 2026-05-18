using System.Linq;

namespace LifeSim;

public class Plant : Organism
{
    private const int MatureAge = 6;
    private const double SpreadChance = 0.18;
    private const int MaxAge = 250;

    public Plant(World world, Point2 pos, Gender? gender = null)
        : base(world, pos, gender)
    {
    }

    public override void Tick()
    {
        base.Tick();
        TrySpread();
        CheckDeath();
    }

    private void TrySpread()
    {
        if (Age >= MatureAge && Rand.Chance(SpreadChance))
        {
            var spots = World.EmptyNeighbors8(Pos).ToList();
            if (spots.Count > 0)
            {
                World.Add(new Plant(World, spots.Pick()!));
            }
        }
    }

    private void CheckDeath()
    {
        if (Age > MaxAge && Rand.Chance(0.01))
        {
            World.Remove(this);
        }
    }
}
