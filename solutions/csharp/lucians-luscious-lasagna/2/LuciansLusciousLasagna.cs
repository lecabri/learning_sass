class Lasagna
{
    public int ExpectedMinutesInOven()
    {
        return 40;
    }

       public int RemainingMinutesInOven(int ecoulees)
    {
        return (ExpectedMinutesInOven()-ecoulees);
    }

          public int PreparationTimeInMinutes(int couches)
    {
        return (couches * 2);
    }

            public int ElapsedTimeInMinutes(int couches,int ecoulees)
    {
        return (PreparationTimeInMinutes(couches) + ecoulees);
    }
}
