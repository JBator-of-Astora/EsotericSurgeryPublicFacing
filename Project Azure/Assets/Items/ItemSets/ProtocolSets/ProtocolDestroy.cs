using Sets;

public class ProtocolDestroy : ItemSet
{

    public ProtocolDestroy(PlayerCharacter owner, Damageable[] playerUnits, Damageable[] enemyUnits)
    {

        setName = Set.ProtocolDestroy;
        base_constructor(owner, playerUnits, enemyUnits);
    }

    public override void AfterBaseStatsSetup()
    {

        if (setPieces == 2 || setPieces == 3)
        {

            owner.destruction += (int)((float)owner.destruction * 0.20f);
        }
        else if (setPieces == 4 || setPieces == 5)
        {

            owner.destruction += (int)((float)owner.destruction * 0.30f);
        }
        else if (setPieces == 6)
        {

            owner.destruction += (int)((float)owner.destruction * 0.60f);
        }
    }

    public override string GetDescriptionAtLevel(int level)
    {

        switch (level)
        {

            case 2:
                return "+ 10% Attack";
            case 4:
                return "+ 20% Attack";
            case 6:
                return "+ 30% Attack";
        }

        return "";
    }

    public override string GetSetNameAsString()
    {

        return "Protocol Destroy";
    }
}